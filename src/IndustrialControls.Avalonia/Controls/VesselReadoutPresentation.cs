namespace IndustrialControls.Avalonia.Controls;

// Presentation only: preserve the domain's complete status strings in public properties and automation.
// The current tank/valve vocabulary fits two rows without dropping any word.
internal static class VesselReadoutPresentation
{
    internal static (string Primary, string Secondary) Lines(string? text, int cells)
    {
        var parts = (text ?? "").Split(" / ", 2, StringSplitOptions.None);
        var primary = parts[0];
        var secondary = parts.Length == 2 ? parts[1] : "";
        if (primary.Length > cells)
        {
            var split = primary.LastIndexOf(' ', cells);
            if (split > 0)
            {
                secondary = primary[(split + 1)..] + (secondary.Length == 0 ? "" : " / " + secondary);
                primary = primary[..split];
            }
        }
        return (primary.PadRight(cells), secondary.PadRight(cells));
    }
}
