using SkiaSharp;

namespace pxdWatermark.Imaging;

/// <summary>
/// The free text watermark: a line of text ("© 2026 Your name") drawn in one bold font, light or dark, turned into a
/// transparent image so it is placed, sized, turned and batched exactly like a logo.
/// </summary>
public static class TextMark
{
    public static string DefaultText => $"© {DateTime.Now.Year} Your name";

    /// <summary>The text as a transparent picture, about 160 px tall so it stays sharp at any size on the photo.</summary>
    public static SKBitmap Render(string text, bool dark)
    {
        text = string.IsNullOrWhiteSpace(text) ? DefaultText : text.Trim();
        using var typeface = SKTypeface.FromFamilyName("Segoe UI", SKFontStyle.Bold) ?? SKTypeface.Default;
        using var font = new SKFont(typeface, 160) { Subpixel = true, Edging = SKFontEdging.Antialias };
        using var paint = new SKPaint { IsAntialias = true, Color = dark ? new SKColor(0x14, 0x16, 0x1C) : SKColors.White };
        var width = font.MeasureText(text, out var bounds, paint);
        var pad = 24;
        var w = (int)Math.Ceiling(Math.Max(width, bounds.Width)) + pad * 2;
        var h = (int)Math.Ceiling(font.Metrics.Descent - font.Metrics.Ascent) + pad * 2;
        var bmp = new SKBitmap(new SKImageInfo(Math.Max(1, w), Math.Max(1, h), SKColorType.Bgra8888, SKAlphaType.Premul));
        using var canvas = new SKCanvas(bmp);
        canvas.Clear(SKColors.Transparent);
        canvas.DrawText(text, pad - Math.Min(0, bounds.Left), pad - font.Metrics.Ascent, SKTextAlign.Left, font, paint);
        return bmp;
    }
}
