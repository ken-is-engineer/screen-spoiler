namespace ScreenSpoiler;

/// <summary>
/// Decides which left-button events belong to a pick. Once a press is taken, its release is
/// taken too, even if the keys were let go first, so the app underneath never sees half a click.
/// </summary>
internal sealed class ClickGate
{
    private bool _picking;

    /// <returns>True when the press starts a pick and must be hidden from other apps.</returns>
    public bool Press(bool shortcutHeld)
    {
        _picking = shortcutHeld;
        return _picking;
    }

    /// <returns>True when the release ends a pick and must be hidden from other apps.</returns>
    public bool Release()
    {
        bool wasPicking = _picking;
        _picking = false;
        return wasPicking;
    }
}
