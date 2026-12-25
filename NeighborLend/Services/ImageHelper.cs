#if ANDROID || IOS || MACCATALYST
using Microsoft.Maui.Graphics.Platform;
#endif

namespace NeighborLend.Services
{
    /// <summary>
    /// Tool photos are stored inside the Firebase record itself as a small JPEG data URI
    /// ("data:image/jpeg;base64,..."), so every device can display them. (Local file paths
    /// only exist on the phone that took the photo.)
    /// </summary>
    public static class ImageHelper
    {
        private const string DataUriPrefix = "data:image/jpeg;base64,";
        private const float MaxDimension = 800f;
        private const float JpegQuality = 0.7f;

        /// <summary>Reads the picked/captured photo, shrinks it and returns a data URI string.</summary>
        public static async Task<string> ToDataUriAsync(FileResult photo)
        {
            using var input = await photo.OpenReadAsync();
            using var buffer = new MemoryStream();
            await input.CopyToAsync(buffer);
            buffer.Position = 0;

            byte[] bytes;
#if ANDROID || IOS || MACCATALYST
            using (var image = PlatformImage.FromStream(buffer))
            {
                using var resized = image.Downsize(MaxDimension, true);
                bytes = resized.AsBytes(ImageFormat.Jpeg, JpegQuality);
            }
#else
            bytes = buffer.ToArray();
#endif
            return DataUriPrefix + Convert.ToBase64String(bytes);
        }

        /// <summary>Turns a stored ImageUrl value into something an Image control can show.</summary>
        public static ImageSource? ToImageSource(string? value)
        {
            if (string.IsNullOrWhiteSpace(value))
                return null;

            if (value.StartsWith("data:image", StringComparison.OrdinalIgnoreCase))
            {
                int comma = value.IndexOf(',');
                if (comma < 0) return null;
                try
                {
                    byte[] bytes = Convert.FromBase64String(value[(comma + 1)..]);
                    return ImageSource.FromStream(() => new MemoryStream(bytes));
                }
                catch (FormatException)
                {
                    return null;
                }
            }

            if (value.StartsWith("http://", StringComparison.OrdinalIgnoreCase) ||
                value.StartsWith("https://", StringComparison.OrdinalIgnoreCase))
            {
                return ImageSource.FromUri(new Uri(value));
            }

            // Bundled resource name (e.g. "app_logo.png") or an old device-local path.
            // An old local path from another device doesn't exist here, so show nothing.
            if (Path.IsPathRooted(value))
                return File.Exists(value) ? ImageSource.FromFile(value) : null;

            return ImageSource.FromFile(value);
        }
    }
}
