namespace TVShop.Helpers
{
    public static class FileUploadHelper
    {
        private static readonly string[] AllowedExtensions = { ".jpg", ".jpeg", ".png", ".gif", ".webp" };
        private static readonly long MaxFileSize = 5 * 1024 * 1024; // 5 MB

        // Rasm yuklash
        public static async Task<string> UploadImageAsync(IFormFile file, string folderPath)
        {
            if (file == null || file.Length == 0)
                throw new Exception("Fayl tanlanmagan");

            // Kengaytmani tekshirish
            var extension = Path.GetExtension(file.FileName).ToLowerInvariant();
            if (!AllowedExtensions.Contains(extension))
                throw new Exception("Faqat rasm fayllari yuklash mumkin (jpg, jpeg, png, gif, webp)");

            // Fayl hajmini tekshirish
            if (file.Length > MaxFileSize)
                throw new Exception("Fayl hajmi 5 MB dan oshmasligi kerak");

            // Unikal fayl nomi yaratish
            var fileName = $"{Guid.NewGuid()}{extension}";
            var fullPath = Path.Combine(folderPath, fileName);

            // Papkani yaratish (agar mavjud bo'lmasa)
            Directory.CreateDirectory(folderPath);

            // Faylni saqlash
            using (var stream = new FileStream(fullPath, FileMode.Create))
            {
                await file.CopyToAsync(stream);
            }

            return fileName;
        }

        // Rasm o'chirish
        public static void DeleteImage(string imagePath)
        {
            if (File.Exists(imagePath))
            {
                File.Delete(imagePath);
            }
        }
    }
}
