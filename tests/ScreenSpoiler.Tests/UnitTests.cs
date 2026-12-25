using System.Drawing;
using Xunit;

namespace ScreenSpoiler.Tests;

public class UnitTests
{
    [Theory]
    [InlineData(0, 0, 0, "#000000")]
    [InlineData(255, 255, 255, "#FFFFFF")]
    [InlineData(1, 171, 16, "#01AB10")]
    public void Formats_as_rrggbb(int r, int g, int b, string expected) =>
        Assert.Equal(expected, HexColor.Format(Color.FromArgb(r, g, b)));

    [Fact]
    public void Leaves_ordinary_clicks_alone()
    {
        var gate = new ClickGate();
        Assert.False(gate.Press(shortcutHeld: false));
        Assert.False(gate.Release());
    }

    [Fact]
    public void Takes_the_press_and_only_its_own_release()
    {
        var gate = new ClickGate();
        Assert.True(gate.Press(shortcutHeld: true));
        Assert.True(gate.Release());
        Assert.False(gate.Release());
    }
}
