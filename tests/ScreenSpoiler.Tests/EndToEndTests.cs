using System.Diagnostics;
using System.Drawing;
using System.Runtime.InteropServices;
using System.Windows.Forms;
using Xunit;

namespace ScreenSpoiler.Tests;

/// <summary>Runs the real exe and clicks on a real window, so it needs an unlocked desktop.</summary>
public class EndToEndTests
{
    private const uint MouseLeftDown = 0x0002;
    private const uint MouseLeftUp = 0x0004;
    private const uint KeyUp = 0x0002;

    [Fact]
    public void Shortcut_click_copies_the_color_and_hides_the_click() => OnStaThread(() =>
    {
        using var app = Process.Start(Path.Combine(AppContext.BaseDirectory, "ScreenSpoiler.exe"));
        using var window = new Form
        {
            BackColor = Color.FromArgb(0x12, 0xAB, 0xEF),
            FormBorderStyle = FormBorderStyle.None,
            StartPosition = FormStartPosition.Manual,
            Bounds = new Rectangle(100, 100, 300, 300),
            TopMost = true,
        };
        int presses = 0;
        window.MouseDown += (_, _) => presses++;

        try
        {
            Clipboard.SetText("untouched");
            window.Show();
            Pump(TimeSpan.FromSeconds(3));
            Assert.False(app.HasExited);
            SetCursorPos(250, 250);

            Click();
            Pump(TimeSpan.FromSeconds(1));
            Assert.Equal(1, presses);
            Assert.Equal("untouched", Clipboard.GetText());

            keybd_event((byte)Keys.ControlKey, 0, 0, 0);
            keybd_event((byte)Keys.Menu, 0, 0, 0);
            Click();
            keybd_event((byte)Keys.Menu, 0, KeyUp, 0);
            keybd_event((byte)Keys.ControlKey, 0, KeyUp, 0);
            Pump(TimeSpan.FromSeconds(2));

            Assert.Equal("#12ABEF", Clipboard.GetText());
            Assert.Equal(1, presses);
        }
        finally
        {
            app.Kill();
        }
    });

    private static void Click()
    {
        mouse_event(MouseLeftDown, 0, 0, 0, 0);
        Pump(TimeSpan.FromMilliseconds(100));
        mouse_event(MouseLeftUp, 0, 0, 0, 0);
        Pump(TimeSpan.FromMilliseconds(100));
    }

    private static void Pump(TimeSpan duration)
    {
        var clock = Stopwatch.StartNew();
        while (clock.Elapsed < duration)
        {
            Application.DoEvents();
            Thread.Sleep(10);
        }
    }

    private static void OnStaThread(Action test)
    {
        Exception? failure = null;
        var thread = new Thread(() => failure = Record.Exception(test));
        thread.SetApartmentState(ApartmentState.STA);
        thread.Start();
        thread.Join();
        if (failure is not null)
        {
            System.Runtime.ExceptionServices.ExceptionDispatchInfo.Throw(failure);
        }
    }

    [DllImport("user32.dll")]
    private static extern bool SetCursorPos(int x, int y);

    [DllImport("user32.dll")]
    private static extern void mouse_event(uint flags, uint x, uint y, uint data, nuint extraInfo);

    [DllImport("user32.dll")]
    private static extern void keybd_event(byte key, byte scanCode, uint flags, nuint extraInfo);
}
