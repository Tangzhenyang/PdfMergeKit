using SixLabors.ImageSharp;
using SixLabors.ImageSharp.Formats.Jpeg;

namespace PdfMergeKit.Core.Helpers;

public static class ImageLoader
{
    private static readonly HashSet<string> CommonExtensions = new(StringComparer.OrdinalIgnoreCase)
    {
        ".jpg", ".jpeg", ".png", ".bmp", ".gif", ".tiff", ".tif", ".webp"
    };

    public static byte[] LoadForPdfEmbedding(string filePath)
    {
        var ext = Path.GetExtension(filePath);

        if (CommonExtensions.Contains(ext))
        {
            using var image = Image.Load(filePath);
            using var ms = new MemoryStream();
            image.Save(ms, new JpegEncoder());
            return ms.ToArray();
        }

        // HEIC, SVG, and other formats via Magick.NET
        using var magickImage = new ImageMagick.MagickImage(filePath);
        magickImage.Format = ImageMagick.MagickFormat.Jpeg;
        return magickImage.ToByteArray();
    }

    public static (int Width, int Height) GetDimensions(byte[] jpegBytes)
    {
        using var image = Image.Load(jpegBytes);
        return (image.Width, image.Height);
    }
}
