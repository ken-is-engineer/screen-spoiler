namespace ScreenSpoiler;

internal static class HexColor
{
    public static string Format(Color color) => $"#{color.R:X2}{color.G:X2}{color.B:X2}";
}
