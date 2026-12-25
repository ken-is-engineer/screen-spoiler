using System.ComponentModel;
using System.Runtime.InteropServices;

namespace ScreenSpoiler;

/// <summary>Watches the mouse system-wide and reports Ctrl+Alt+left clicks.</summary>
internal sealed class ClickHook : IDisposable
{
    private readonly Action<Point> _onPick;
    private readonly SynchronizationContext _uiContext;
    private readonly ClickGate _gate = new();
    // Kept in a field so the garbage collector does not free the callback while Windows uses it.
    private readonly NativeMethods.HookProc _callback;
    private readonly nint _handle;

    /// <param name="onPick">Called on the current thread's message loop with the clicked point.</param>
    public ClickHook(Action<Point> onPick)
    {
        _onPick = onPick;
        _uiContext = SynchronizationContext.Current
            ?? throw new InvalidOperationException("ClickHook needs a thread with a message loop.");
        _callback = OnMouseEvent;
        _handle = NativeMethods.SetWindowsHookEx(
            NativeMethods.WH_MOUSE_LL, _callback, NativeMethods.GetModuleHandle(null), 0);
        if (_handle == 0)
        {
            throw new Win32Exception();
        }
    }

    public void Dispose() => NativeMethods.UnhookWindowsHookEx(_handle);

    private nint OnMouseEvent(int code, nint message, nint data)
    {
        if (code >= 0 && Handle((int)message, data))
        {
            return 1;
        }

        return NativeMethods.CallNextHookEx(_handle, code, message, data);
    }

    private bool Handle(int message, nint data)
    {
        switch (message)
        {
            case NativeMethods.WM_LBUTTONDOWN when _gate.Press(IsShortcutHeld()):
                Point point = Marshal.PtrToStructure<NativeMethods.MouseHookData>(data).Point;
                // Windows stalls the mouse until this callback returns, so do the work afterwards.
                _uiContext.Post(_ => _onPick(point), null);
                return true;
            case NativeMethods.WM_LBUTTONUP:
                return _gate.Release();
            default:
                return false;
        }
    }

    private static bool IsShortcutHeld() =>
        IsDown(Keys.ControlKey) && IsDown(Keys.Menu)
        && !IsDown(Keys.ShiftKey) && !IsDown(Keys.LWin) && !IsDown(Keys.RWin);

    private static bool IsDown(Keys key) => NativeMethods.GetAsyncKeyState((int)key) < 0;
}
