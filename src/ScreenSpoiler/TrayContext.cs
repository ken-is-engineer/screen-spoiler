using System.ComponentModel;
using System.Runtime.InteropServices;

namespace ScreenSpoiler;

/// <summary>Owns the tray icon and copies the color under each Ctrl+Alt+click.</summary>
internal sealed class TrayContext : ApplicationContext
{
    private readonly NotifyIcon _trayIcon;
    private readonly ClickHook _hook;

    public TrayContext()
    {
        var menu = new ContextMenuStrip();
        menu.Items.Add("終了", null, (_, _) => ExitThread());

        _trayIcon = new NotifyIcon
        {
            Icon = SystemIcons.Application,
            Text = "screen-spoiler: Ctrl+Alt+クリックで色をコピー",
            ContextMenuStrip = menu,
            Visible = true,
        };

        _hook = new ClickHook(CopyColorAt);
    }

    protected override void Dispose(bool disposing)
    {
        if (disposing)
        {
            _hook.Dispose();
            _trayIcon.ContextMenuStrip?.Dispose();
            _trayIcon.Dispose();
        }

        base.Dispose(disposing);
    }

    private void CopyColorAt(Point point)
    {
        try
        {
            string code = HexColor.Format(ScreenPixel.Read(point));
            // Another app can hold the clipboard open for a moment, so retry briefly.
            Clipboard.SetDataObject(code, copy: true, retryTimes: 10, retryDelay: 50);
            _trayIcon.Text = $"screen-spoiler: {code} をコピーしました";
        }
        catch (Exception e) when (e is ExternalException or Win32Exception)
        {
            _trayIcon.ShowBalloonTip(3000, "色をコピーできませんでした", e.Message, ToolTipIcon.Warning);
        }
    }
}
