using HeyRed.Mime;
using MyBudget.Application.Exceptions.File;

namespace MyBudget.Application.Helpers
{
    public static class FileValidation
    {
        private static readonly string[] AllowedImageExtensions = [".jpg", ".jpeg", ".png", ".webp"];
        private static readonly string[] AllowedImageMimeTypes = ["image/jpeg", "image/png", "image/webp"];
        private const long DefaultMaxFileSizeInBytes = 5 * 1024 * 1024; // 5MB

        public static void ValidateImage(Stream stream, string fileName, long length, long maxFileSizeInBytes = DefaultMaxFileSizeInBytes)
        {
            ValidateFileExistence(stream, length);
            ValidateFileSize(length, maxFileSizeInBytes);
            ValidateExtension(fileName);
            ValidateMimeType(stream);
        }

        private static void ValidateFileExistence(Stream stream, long length)
        {
            if (stream == null || length == 0)
            {
                throw new FileNotInformedException();
            }
        }

        private static void ValidateFileSize(long length, long maxFileSizeInBytes)
        {
            if (length > maxFileSizeInBytes)
            {
                var maxMb = maxFileSizeInBytes / (1024 * 1024);
                throw new FileSizeExceededException(maxMb);
            }
        }

        private static void ValidateExtension(string fileName)
        {
            var extension = Path.GetExtension(fileName)?.ToLowerInvariant();

            if (string.IsNullOrEmpty(extension) || !AllowedImageExtensions.Contains(extension))
            {
                throw new InvalidFileExtensionException(extension);
            }
        }

        private static void ValidateMimeType(Stream stream)
        {
            var mimeType = MimeGuesser.GuessMimeType(stream);

            if (stream.CanSeek)
            {
                stream.Position = 0;
            }

            if (!AllowedImageMimeTypes.Contains(mimeType, StringComparer.OrdinalIgnoreCase))
            {
                throw new InvalidMimeTypeException(mimeType);
            }
        }
    }
}