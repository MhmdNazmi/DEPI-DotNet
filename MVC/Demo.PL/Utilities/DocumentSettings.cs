namespace Demo.PL.Utilities
{
    public static class DocumentSettings
    {
        #region Image Validation
        private const long MaximumImageSize = 5 * 1024 * 1024;
        private static readonly HashSet<string> AllowedImageExtensions = new(StringComparer.OrdinalIgnoreCase)
        {
            ".jpg", ".jpeg", ".png", ".gif", ".webp"
        };

        public static bool IsValidImage(IFormFile file)
        {
            var extension = Path.GetExtension(Path.GetFileName(file.FileName));
            return file.Length > 0
                && file.Length <= MaximumImageSize
                && AllowedImageExtensions.Contains(extension);
        }
        #endregion

        #region Image Upload and Removal
        public static string UploadFile(IFormFile file, string folderName)
        {
            if (!IsValidImage(file))
                throw new InvalidDataException("The uploaded file is not a supported image or exceeds the size limit.");

            var folderPath = GetFolderPath(folderName);
            Directory.CreateDirectory(folderPath);

            var extension = Path.GetExtension(Path.GetFileName(file.FileName));
            var fileName = $"{Guid.NewGuid():N}{extension.ToLowerInvariant()}";
            var filePath = Path.Combine(folderPath, fileName);

            using var stream = new FileStream(filePath, FileMode.CreateNew, FileAccess.Write, FileShare.None);
            file.CopyTo(stream);
            return fileName;
        }

        public static void DeleteFile(string fileName, string folderName)
        {
            var safeFileName = Path.GetFileName(fileName);
            if (string.IsNullOrWhiteSpace(safeFileName))
                return;

            var filePath = Path.Combine(GetFolderPath(folderName), safeFileName);
            if (File.Exists(filePath))
                File.Delete(filePath);
        }

        private static string GetFolderPath(string folderName)
        {
            var safeFolderName = Path.GetFileName(folderName);
            if (string.IsNullOrWhiteSpace(safeFolderName))
                throw new ArgumentException("A file folder name is required.", nameof(folderName));

            return Path.Combine(Directory.GetCurrentDirectory(), "wwwroot", "Files", safeFolderName);
        }
        #endregion
    }
}

