using Umbraco.Cms.Core.Models;
using Umbraco.Extensions;

namespace umbraco_webapp.Models;

/// <summary>
/// Image URLs resized by Umbraco (ImageSharp) instead of the original upload (FOX-27).
/// Images are never made wider than the uploaded file, because that only makes them bigger.
/// </summary>
public static class ImageUrls
{
    private const string WebP = "&format=webp&quality=80";

    /// <summary>Widths offered to the browser for full-width hero images.</summary>
    public static readonly int[] HeroWidths = [640, 800, 1024, 1600, 2400];

    /// <summary>The image at the given width (and height, to crop), as WebP, but no wider than the original.</summary>
    public static string? Resized(this MediaWithCrops? image, int width, int? height = null)
    {
        if (image == null)
        {
            return null;
        }

        var original = OriginalWidth(image);

        if (original is > 0 && width > original)
        {
            // Keep the crop's shape when the requested size is larger than the upload.
            height = height * original / width;
            width = original.Value;
        }

        return image.GetCropUrl(width: width, height: height, furtherOptions: WebP);
    }

    /// <summary>A srcset value, so phones download a small file and large screens a sharp one.</summary>
    public static string? SrcSet(this MediaWithCrops? image, IEnumerable<int> widths)
    {
        if (image == null)
        {
            return null;
        }

        var original = OriginalWidth(image);
        var usable = widths.Where(width => original is not > 0 || width < original).ToList();

        if (original is > 0)
        {
            usable.Add(original.Value);
        }

        return string.Join(", ", usable.Distinct().Select(width => $"{image.Resized(width)} {width}w"));
    }

    private static int? OriginalWidth(MediaWithCrops image) => image.Value<int?>(Umbraco.Cms.Core.Constants.Conventions.Media.Width);
}
