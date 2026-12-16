using System.Globalization;
using Avalonia;
using Avalonia.Controls;
using Avalonia.Media;
using Avalonia.Media.Immutable;

namespace IndustrialControls.Avalonia.Controls;

/// <summary>Template renderer: PV and SP share a process scale; OUT uses its own scale.</summary>
public sealed class PidFaceplateBars : Control
{
    public static readonly StyledProperty<PidSnapshot> DataProperty = AvaloniaProperty.Register<PidFaceplateBars, PidSnapshot>(nameof(Data), PidSnapshot.Empty, validate: v => v is not null);
    public static readonly StyledProperty<PidFaceplateConfiguration> ConfigurationProperty = AvaloniaProperty.Register<PidFaceplateBars, PidFaceplateConfiguration>(nameof(Configuration), PidFaceplateConfiguration.Default, validate: v => v is not null);
    public PidSnapshot Data { get => GetValue(DataProperty); set => SetValue(DataProperty, value); }
    public PidFaceplateConfiguration Configuration { get => GetValue(ConfigurationProperty); set => SetValue(ConfigurationProperty, value); }
    static PidFaceplateBars() => AffectsRender<PidFaceplateBars>(DataProperty, ConfigurationProperty);
    private static IImmutableBrush Brush(string hex) => new ImmutableSolidColorBrush(Color.Parse(hex));
    private static readonly IImmutableBrush Interior = Brush("#111416"), Off = Brush("#29322D"), Text = Brush("#E5E7DE"),
        Green = Brush("#58D46C"), Red = Brush("#F14C4C"), Blue = Brush("#57A8E8"), Amber = Brush("#E3C83B");
    private static readonly ImmutablePen Rim = new(Brush("#969DA1"), 1), Invalid = new(Amber, 1.4);
    protected override Size MeasureOverride(Size availableSize) => new(Math.Min(118, availableSize.Width), Math.Min(190, availableSize.Height));
    public override void Render(DrawingContext context)
    {
        base.Render(context);
        var scale = Math.Min(Bounds.Width / 118, Bounds.Height / 190);
        if (!double.IsFinite(scale) || scale <= 0) return;
        using var clip = context.PushClip(new Rect(Bounds.Size));
        using var fit = context.PushTransform(new Matrix(scale, 0, 0, scale, (Bounds.Width - 118 * scale) / 2, (Bounds.Height - 190 * scale) / 2));
        var pv = PidFaceplateModel.Read(Data.ProcessValue, Configuration.ProcessScale);
        var sp = PidFaceplateModel.Read(Data.Setpoint, Configuration.ProcessScale);
        var output = PidFaceplateModel.Read(Data.Output, Configuration.OutputScale);
        var process = new Rect(11, 25, 33, 127);
        var actuator = new Rect(73, 25, 33, 127);
        DrawBar(context, process, pv, Green);
        DrawBar(context, actuator, output, Blue);
        if (sp.Fraction is double fraction)
        {
            var y = process.Bottom - 3 - (process.Height - 6) * fraction;
            var brush = sp.State == PidReadingState.Uncertain ? Amber : Red;
            context.DrawLine(new Pen(brush, 2), new Point(process.Right + 1, y), new Point(process.Right + 10, y));
        }
        ScaleLabels(context, Configuration.ProcessScale, 27.5);
        ScaleLabels(context, Configuration.OutputScale, 89.5);
        Label(context, "PV/SP", 27.5, 173, Text);
        Label(context, "OUT", 89.5, 173, Text);
    }
    private static void DrawBar(DrawingContext context, Rect rect, PidReadingView reading, IBrush active)
    {
        context.DrawRectangle(Interior, Rim, rect);
        var height = (rect.Height - 6) / 25;
        for (var i = 0; i < 25; i++)
        {
            var lit = reading.Fraction is double f && f >= (i + 1) / 25d;
            var brush = lit ? reading.State == PidReadingState.Uncertain ? Amber : active : Off;
            context.DrawRectangle(brush, null, new Rect(rect.X + 4, rect.Bottom - 3 - (i + 1) * height, rect.Width - 8, height - 1.4));
        }
        if (reading.Fraction is null)
        {
            context.DrawLine(Invalid, new Point(rect.X + 4, rect.Y + 4), new Point(rect.Right - 4, rect.Bottom - 4));
            context.DrawLine(Invalid, new Point(rect.Right - 4, rect.Y + 4), new Point(rect.X + 4, rect.Bottom - 4));
        }
    }
    private static void ScaleLabels(DrawingContext context, PidRange range, double x)
    {
        Label(context, range.IsScale ? range.Maximum.ToString("G5", CultureInfo.InvariantCulture) : "ERR", x, 12, Text);
        Label(context, range.IsScale ? range.Minimum.ToString("G5", CultureInfo.InvariantCulture) : "ERR", x, 161, Text);
    }
    private static void Label(DrawingContext context, string value, double x, double y, IBrush brush, double width = 54)
    {
        var area = new Rect(x - width / 2, y - 7, width, 14);
        using var clip = context.PushClip(area);
        var text = new FormattedText(value, CultureInfo.InvariantCulture, FlowDirection.LeftToRight, Typeface.Default, 9, brush);
        context.DrawText(text, new Point(x - text.Width / 2, y - text.Height / 2));
    }
}
