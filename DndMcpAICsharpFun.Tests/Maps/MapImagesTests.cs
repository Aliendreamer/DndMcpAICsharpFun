using System.Buffers.Binary;
using System.Text;

using AwesomeAssertions;

using DndMcpAICsharpFun.Features.Maps;

using SkiaSharp;

namespace DndMcpAICsharpFun.Tests.Maps;

public sealed class MapImagesTests
{
    private readonly MapImages _images = new();

    private Task<PictureResult> ReadAsync(byte[] file) => _images.ReadAsync(file, TestContext.Current.CancellationToken);

    private async Task<MapPicture> PictureAsync(byte[] file)
    {
        var result = await ReadAsync(file);
        return result is MapPicture picture
            ? picture
            : throw new InvalidOperationException($"refused: {(result is PictureRefused r ? r.Reason : "?")}");
    }

    private async Task ShouldRefuseAsync(byte[] file, string reason)
    {
        var result = await ReadAsync(file);
        (result is PictureRefused refused ? refused.Reason : "accepted").Should().Be(reason);
    }

    [Theory]
    [InlineData(SKEncodedImageFormat.Png)]
    [InlineData(SKEncodedImageFormat.Jpeg)]
    [InlineData(SKEncodedImageFormat.Webp)]
    public async Task An_accepted_picture_becomes_two_webp_pictures(SKEncodedImageFormat format)
    {
        var picture = await PictureAsync(Make(1000, 600, format));

        IsWebp(picture.Full).Should().BeTrue();
        IsWebp(picture.Thumb).Should().BeTrue();
        (picture.Width, picture.Height).Should().Be((1000, 600));
        SizeOf(picture.Full).Should().Be((1000, 600));
        SizeOf(picture.Thumb).Should().Be((480, 288));
    }

    [Fact]
    public async Task The_longer_side_of_a_tall_thumbnail_is_480()
    {
        var picture = await PictureAsync(Make(600, 1200, SKEncodedImageFormat.Png));

        SizeOf(picture.Thumb).Should().Be((240, 480));
    }

    [Fact]
    public async Task A_small_picture_is_not_enlarged()
    {
        var picture = await PictureAsync(Make(200, 100, SKEncodedImageFormat.Png));

        SizeOf(picture.Thumb).Should().Be((200, 100));
    }

    [Fact]
    public Task A_text_file_is_not_a_picture() =>
        ShouldRefuseAsync(Encoding.UTF8.GetBytes("<svg xmlns='http://www.w3.org/2000/svg'/>"), MapImages.NotAPicture);

    [Fact]
    public Task A_gif_is_not_accepted() =>
        ShouldRefuseAsync(Convert.FromBase64String("R0lGODlhAQABAIAAAP///wAAACwAAAAAAQABAAACAkQBADs="), MapImages.NotAPicture);

    [Fact]
    public Task An_empty_file_is_not_a_picture() => ShouldRefuseAsync([], MapImages.NotAPicture);

    [Theory]
    [InlineData(SKEncodedImageFormat.Png)]
    [InlineData(SKEncodedImageFormat.Jpeg)]
    [InlineData(SKEncodedImageFormat.Webp)]
    public Task A_picture_cut_in_half_is_refused(SKEncodedImageFormat format)
    {
        var whole = Noise(200, 200, format);

        return ShouldRefuseAsync(whole[..(whole.Length / 2)], MapImages.NotAPicture);
    }

    [Fact]
    public Task A_file_over_10_MB_is_refused() =>
        ShouldRefuseAsync(new byte[MapImages.MaxBytes + 1], MapImages.TooManyBytes);

    [Fact]
    public async Task A_file_of_exactly_10_MB_is_accepted()
    {
        var file = new byte[MapImages.MaxBytes];
        Make(20, 10, SKEncodedImageFormat.Png).CopyTo(file, 0);

        (await PictureAsync(file)).Width.Should().Be(20);
    }

    [Theory]
    [InlineData(12_001, 10)]
    [InlineData(10, 12_001)]
    [InlineData(9_000, 9_000)]
    public Task A_header_over_the_limits_is_refused_without_decoding(int width, int height) =>
        ShouldRefuseAsync(PngHeaderOnly(width, height), MapImages.TooManyPixels);

    // The same broken body at the limits gets as far as decoding, so the sizes above were refused from the header.
    [Theory]
    [InlineData(12_000, 10)]
    [InlineData(8_000, 5_000)]
    public Task A_header_at_the_limits_is_not_refused_for_its_size(int width, int height) =>
        ShouldRefuseAsync(PngHeaderOnly(width, height), MapImages.NotAPicture);

    [Fact]
    public async Task Hidden_data_of_a_photo_is_left_behind()
    {
        var file = WithExif(Make(600, 400, SKEncodedImageFormat.Jpeg), orientation: 1);
        Contains(file, "Exif").Should().BeTrue();
        Contains(file, "GPSLatitude").Should().BeTrue();

        var picture = await PictureAsync(file);

        foreach (var output in new[] { picture.Full, picture.Thumb })
        {
            Contains(output, "Exif").Should().BeFalse();
            Contains(output, "EXIF").Should().BeFalse();
            Contains(output, "XMP ").Should().BeFalse();
            Contains(output, "GPSLatitude").Should().BeFalse();
        }
    }

    // Corners of the upright picture (top left, top right, bottom left, bottom right) for a stored picture with
    // red, green, blue and white in those corners, per the EXIF orientation values 1 to 8.
    [Theory]
    [InlineData(1, "RGBW")]
    [InlineData(2, "GRWB")]
    [InlineData(3, "WBGR")]
    [InlineData(4, "BWRG")]
    [InlineData(5, "RBGW")]
    [InlineData(6, "BRWG")]
    [InlineData(7, "WGBR")]
    [InlineData(8, "GWRB")]
    public async Task A_turned_photo_comes_out_upright(int orientation, string corners)
    {
        var picture = await PictureAsync(WithExif(Quadrants(64, 32), (ushort)orientation));

        var (width, height) = orientation >= 5 ? (32, 64) : (64, 32);
        (picture.Width, picture.Height).Should().Be((width, height));
        using var full = SKBitmap.Decode(picture.Full);
        (full.Width, full.Height).Should().Be((width, height));
        var found = string.Concat(
            Letter(full.GetPixel(4, 4)),
            Letter(full.GetPixel(width - 5, 4)),
            Letter(full.GetPixel(4, height - 5)),
            Letter(full.GetPixel(width - 5, height - 5)));
        found.Should().Be(corners);
    }

    [Fact]
    public async Task A_transparent_png_stays_transparent()
    {
        using var bitmap = new SKBitmap(600, 600, SKColorType.Rgba8888, SKAlphaType.Premul);
        bitmap.Erase(SKColors.Transparent);
        using (var canvas = new SKCanvas(bitmap))
        using (var paint = new SKPaint { Color = SKColors.Red })
            canvas.DrawRect(0, 0, 300, 600, paint);

        var picture = await PictureAsync(Encode(bitmap, SKEncodedImageFormat.Png));

        foreach (var output in new[] { picture.Full, picture.Thumb })
        {
            using var decoded = SKBitmap.Decode(output);
            decoded.GetPixel(decoded.Width - 10, 10).Alpha.Should().Be(0);
            decoded.GetPixel(10, 10).Alpha.Should().Be(255);
        }
    }

    private static char Letter(SKColor c) => (c.Red > 128, c.Green > 128, c.Blue > 128) switch
    {
        (true, false, false) => 'R',
        (false, true, false) => 'G',
        (false, false, true) => 'B',
        (true, true, true) => 'W',
        _ => '?',
    };

    private static byte[] Encode(SKBitmap bitmap, SKEncodedImageFormat format)
    {
        using var data = bitmap.Encode(format, 95);
        return data.ToArray();
    }

    private static byte[] Make(int width, int height, SKEncodedImageFormat format)
    {
        using var bitmap = new SKBitmap(width, height);
        bitmap.Erase(SKColors.SeaGreen);
        return Encode(bitmap, format);
    }

    private static byte[] Noise(int width, int height, SKEncodedImageFormat format)
    {
        var random = new Random(1);
        using var bitmap = new SKBitmap(width, height);
        for (var y = 0; y < height; y++)
            for (var x = 0; x < width; x++)
                bitmap.SetPixel(x, y, new SKColor((uint)random.Next() | 0xFF000000));
        return Encode(bitmap, format);
    }

    private static byte[] Quadrants(int width, int height)
    {
        using var bitmap = new SKBitmap(width, height);
        using (var canvas = new SKCanvas(bitmap))
        {
            void Fill(int x, int y, SKColor color)
            {
                using var paint = new SKPaint { Color = color };
                canvas.DrawRect(x, y, width / 2, height / 2, paint);
            }

            Fill(0, 0, new SKColor(255, 0, 0));
            Fill(width / 2, 0, new SKColor(0, 255, 0));
            Fill(0, height / 2, new SKColor(0, 0, 255));
            Fill(width / 2, height / 2, new SKColor(255, 255, 255));
        }

        return Encode(bitmap, SKEncodedImageFormat.Jpeg);
    }

    // An APP1 segment right after the start of the JPEG: IFD0 with the orientation and a pointer to a GPS IFD that
    // holds GPSLatitude (tag 2), followed by that name as text so a byte search can find it.
    private static byte[] WithExif(byte[] jpeg, ushort orientation)
    {
        using var tiff = new MemoryStream();
        using (var w = new BinaryWriter(tiff, Encoding.ASCII, leaveOpen: true))
        {
            void Entry(ushort tag, ushort type, uint count, uint value)
            {
                w.Write(tag);
                w.Write(type);
                w.Write(count);
                w.Write(value);
            }

            w.Write("II"u8);
            w.Write((ushort)42);
            w.Write(8u);
            w.Write((ushort)2);
            Entry(0x0112, 3, 1, orientation);
            Entry(0x8825, 4, 1, 38);
            w.Write(0u);
            w.Write((ushort)1);
            Entry(0x0002, 5, 3, 56);
            w.Write(0u);
            foreach (var part in new uint[] { 42, 30, 15 })
            {
                w.Write(part);
                w.Write(1u);
            }

            w.Write("GPSLatitude"u8);
        }

        var body = "Exif\0\0"u8.ToArray().Concat(tiff.ToArray()).ToArray();
        var header = new byte[] { 0xFF, 0xE1, 0, 0 };
        BinaryPrimitives.WriteUInt16BigEndian(header.AsSpan(2), (ushort)(body.Length + 2));
        return [.. jpeg[..2], .. header, .. body, .. jpeg[2..]];
    }

    private static byte[] PngHeaderOnly(int width, int height)
    {
        var header = new byte[13];
        BinaryPrimitives.WriteInt32BigEndian(header, width);
        BinaryPrimitives.WriteInt32BigEndian(header.AsSpan(4), height);
        header[8] = 8;
        header[9] = 2;
        return
        [
            0x89, (byte)'P', (byte)'N', (byte)'G', 0x0D, 0x0A, 0x1A, 0x0A,
            .. Chunk("IHDR", header),
            .. Chunk("IDAT", [0x78, 0x9C, 0x00]),
            .. Chunk("IEND", []),
        ];
    }

    private static byte[] Chunk(string type, byte[] data)
    {
        var typed = Encoding.ASCII.GetBytes(type).Concat(data).ToArray();
        var length = new byte[4];
        var crc = new byte[4];
        BinaryPrimitives.WriteInt32BigEndian(length, data.Length);
        BinaryPrimitives.WriteUInt32BigEndian(crc, Crc32(typed));
        return [.. length, .. typed, .. crc];
    }

    private static uint Crc32(byte[] data)
    {
        var crc = 0xFFFFFFFFu;
        foreach (var b in data)
        {
            crc ^= b;
            for (var i = 0; i < 8; i++)
                crc = (crc & 1) != 0 ? (crc >> 1) ^ 0xEDB88320u : crc >> 1;
        }

        return ~crc;
    }

    private static bool Contains(byte[] bytes, string text) => bytes.AsSpan().IndexOf(Encoding.ASCII.GetBytes(text)) >= 0;

    private static bool IsWebp(byte[] bytes) =>
        bytes.Length > 12 && bytes.AsSpan(0, 4).SequenceEqual("RIFF"u8) && bytes.AsSpan(8, 4).SequenceEqual("WEBP"u8);

    private static (int Width, int Height) SizeOf(byte[] picture)
    {
        using var bitmap = SKBitmap.Decode(picture);
        return (bitmap.Width, bitmap.Height);
    }
}
