using SkiaSharp;

namespace DndMcpAICsharpFun.Features.Maps;

/// <summary>An accepted picture, written again as WebP: the full size and the thumbnail.</summary>
public sealed record MapPicture(byte[] Full, byte[] Thumb, int Width, int Height);

public sealed record PictureRefused(string Reason);

public readonly union PictureResult(MapPicture, PictureRefused);

/// <summary>Turns an uploaded file into a <see cref="MapPicture"/>. Only the pixels survive: no metadata, no other content.</summary>
public sealed class MapImages
{
    public const int MaxBytes = 10 * 1024 * 1024;
    public const int MaxSide = 12_000;
    public const int MaxPixels = 40_000_000;
    public const int ThumbSide = 480;

    public const string NotAPicture = "That file is not a PNG, JPEG or WebP picture.";
    public const string TooManyBytes = "Keep the picture to 10 MB.";
    public const string TooManyPixels = "That picture is too large. Keep it to 12,000 pixels a side and 40 megapixels.";

    private const int FullQuality = 90;
    private const int ThumbQuality = 80;

    // A decoded picture takes four bytes a pixel, so one at a time.
    private readonly SemaphoreSlim _decoding = new(1);

    public async Task<PictureResult> ReadAsync(byte[] file, CancellationToken ct)
    {
        if (file.Length > MaxBytes)
            return new PictureRefused(TooManyBytes);

        await _decoding.WaitAsync(ct);
        try
        {
            return await Task.Run(() => Read(file), ct);
        }
        finally
        {
            _decoding.Release();
        }
    }

    private static PictureResult Read(byte[] file)
    {
        using var data = SKData.CreateCopy(file);
        using var codec = SKCodec.Create(data);
        if (codec is null || codec.EncodedFormat is not (SKEncodedImageFormat.Png or SKEncodedImageFormat.Jpeg or SKEncodedImageFormat.Webp))
            return new PictureRefused(NotAPicture);

        var info = codec.Info;
        if (info.Width > MaxSide || info.Height > MaxSide || (long)info.Width * info.Height > MaxPixels)
            return new PictureRefused(TooManyPixels);

        // Decoding into sRGB converts a picture with its own colour profile, which is then not needed any more.
        using var srgb = SKColorSpace.CreateSrgb();
        var alpha = info.AlphaType == SKAlphaType.Opaque ? SKAlphaType.Opaque : SKAlphaType.Premul;
        using var decoded = new SKBitmap(new SKImageInfo(info.Width, info.Height, SKImageInfo.PlatformColorType, alpha, srgb));
        if (codec.GetPixels(decoded.Info, decoded.GetPixels()) != SKCodecResult.Success)
            return new PictureRefused(NotAPicture);

        using var turned = codec.EncodedOrigin == SKEncodedOrigin.TopLeft ? null : Upright(decoded, codec.EncodedOrigin);
        var full = turned ?? decoded;

        var longer = Math.Max(full.Width, full.Height);
        using var small = longer <= ThumbSide ? null : Shrink(full, (double)ThumbSide / longer);

        return new MapPicture(Webp(full, FullQuality), Webp(small ?? full, ThumbQuality), full.Width, full.Height);
    }

    private static SKBitmap Upright(SKBitmap source, SKEncodedOrigin origin)
    {
        float w = source.Width;
        float h = source.Height;
        // Where a stored pixel (x, y) belongs: (scaleX x + skewX y + transX, skewY x + scaleY y + transY).
        var matrix = origin switch
        {
            SKEncodedOrigin.TopRight => new SKMatrix(-1, 0, w, 0, 1, 0, 0, 0, 1),
            SKEncodedOrigin.BottomRight => new SKMatrix(-1, 0, w, 0, -1, h, 0, 0, 1),
            SKEncodedOrigin.BottomLeft => new SKMatrix(1, 0, 0, 0, -1, h, 0, 0, 1),
            SKEncodedOrigin.LeftTop => new SKMatrix(0, 1, 0, 1, 0, 0, 0, 0, 1),
            SKEncodedOrigin.RightTop => new SKMatrix(0, -1, h, 1, 0, 0, 0, 0, 1),
            SKEncodedOrigin.RightBottom => new SKMatrix(0, -1, h, -1, 0, w, 0, 0, 1),
            SKEncodedOrigin.LeftBottom => new SKMatrix(0, 1, 0, -1, 0, w, 0, 0, 1),
            _ => SKMatrix.Identity,
        };

        var swapped = origin is SKEncodedOrigin.LeftTop or SKEncodedOrigin.RightTop
            or SKEncodedOrigin.RightBottom or SKEncodedOrigin.LeftBottom;
        var target = new SKBitmap(swapped ? source.Info.WithSize(source.Height, source.Width) : source.Info);
        using var canvas = new SKCanvas(target);
        using var image = SKImage.FromPixels(source.PeekPixels());
        canvas.Clear(SKColors.Transparent);
        canvas.SetMatrix(matrix);
        canvas.DrawImage(image, 0, 0, new SKSamplingOptions(SKFilterMode.Nearest));
        return target;
    }

    private static SKBitmap Shrink(SKBitmap source, double scale)
    {
        var size = source.Info.WithSize(
            Math.Max(1, (int)Math.Round(source.Width * scale)),
            Math.Max(1, (int)Math.Round(source.Height * scale)));
        return source.Resize(size, new SKSamplingOptions(SKFilterMode.Linear, SKMipmapMode.Linear))
            ?? throw new InvalidOperationException("The thumbnail could not be made.");
    }

    private static byte[] Webp(SKBitmap bitmap, int quality)
    {
        using var encoded = bitmap.Encode(SKEncodedImageFormat.Webp, quality)
            ?? throw new InvalidOperationException("The picture could not be written.");
        return encoded.ToArray();
    }
}
