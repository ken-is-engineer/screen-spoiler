using System.ComponentModel;

namespace ScreenSpoiler;

internal static class ScreenPixel
{
    /// <summary>Reads one pixel at a physical screen position, on any monitor.</summary>
    public static Color Read(Point point)
    {
        nint screen = NativeMethods.GetDC(0);
        if (screen == 0)
        {
            throw new Win32Exception("画面を読み取れませんでした。");
        }

        try
        {
            uint pixel = NativeMethods.GetPixel(screen, point.X, point.Y);
            if (pixel == NativeMethods.CLR_INVALID)
            {
                throw new Win32Exception("この位置の色を読み取れませんでした。");
            }

            return ColorTranslator.FromWin32((int)pixel);
        }
        finally
        {
            _ = NativeMethods.ReleaseDC(0, screen);
        }
    }
}
