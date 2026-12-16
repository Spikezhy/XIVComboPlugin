namespace XIVCombo;

/// <summary>
/// A hotbar icon tint: color plus optional coloring-method override.
/// </summary>
internal readonly struct ComboTint
{
    /// <summary>Gets the tint color (0xAARRGGBB, alpha = intensity).</summary>
    public readonly uint Color;

    /// <summary>Gets the coloring method override, or null to use the global setting.</summary>
    public readonly IconColoringMethod? Method;

    public ComboTint(uint color, IconColoringMethod? method)
    {
        Color = color;
        Method = method;
    }
}

/// <summary>
/// Return type for <see cref="Combos.CustomCombo.Invoke"/>.
/// Implicitly convertible from <c>uint</c> (action ID only) or a <c>(uint, ComboTint?)</c>
/// tuple (action ID + tint) so that combos can write either:
/// <code>return OriginalHook(SAM.Hakaze);</code>
/// or:
/// <code>return (OriginalHook(SAM.Hakaze), this.Tint);</code>
/// Display-only icon override (positional arrows) uses the full constructor /
/// <see cref="WithDisplay"/> so execution keeps the real action ID.
/// </summary>
internal readonly struct ComboAction
{
    /// <summary>Gets the replacement action ID. 0 or equal to the original = no replacement.</summary>
    public readonly uint ActionID;

    /// <summary>Gets the optional hotbar icon tint, or null for no tint.</summary>
    public readonly ComboTint? Tint;

    /// <summary>
    /// Gets an optional display-only icon ID (e.g. game icon 66301 = ←).
    /// 0 = no override. Does not affect which action is executed.
    /// </summary>
    public readonly uint DisplayIcon;

    private ComboAction(uint actionID, ComboTint? tint, uint displayIcon)
    {
        ActionID = actionID;
        Tint = tint;
        DisplayIcon = displayIcon;
    }

    public static implicit operator ComboAction(uint actionID)
        => new(actionID, null, 0);

    public static implicit operator ComboAction((uint actionID, ComboTint? tint) tuple)
        => new(tuple.actionID, tuple.tint, 0);

    /// <summary>Creates an action with a display-only icon override.</summary>
    public static ComboAction WithDisplay(uint actionID, ComboTint? tint, uint displayIcon)
        => new(actionID, tint, displayIcon);
}
