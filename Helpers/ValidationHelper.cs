namespace TVShop.Helpers
{
    public static class ValidationHelper
    {
        // Email validatsiya
        public static bool IsValidEmail(string email)
        {
            try
            {
                var addr = new System.Net.Mail.MailAddress(email);
                return addr.Address == email;
            }
            catch
            {
                return false;
            }
        }

        // Telefon raqam validatsiya (Uzbekistan format)
        public static bool IsValidPhoneNumber(string phoneNumber)
        {
            // +998XXXXXXXXX format
            if (string.IsNullOrWhiteSpace(phoneNumber))
                return false;

            phoneNumber = phoneNumber.Replace(" ", "").Replace("-", "").Replace("(", "").Replace(")", "");
            return phoneNumber.Length == 13 && phoneNumber.StartsWith("+998");
        }

        // Parol kuchliligini tekshirish
        public static bool IsStrongPassword(string password)
        {
            if (string.IsNullOrWhiteSpace(password) || password.Length < 8)
                return false;

            bool hasUpperCase = password.Any(char.IsUpper);
            bool hasLowerCase = password.Any(char.IsLower);
            bool hasDigit = password.Any(char.IsDigit);
            bool hasSpecialChar = password.Any(c => !char.IsLetterOrDigit(c));

            return hasUpperCase && hasLowerCase && hasDigit;
        }

        // Oddiy parol validatsiya (AdminController uchun)
        public static bool IsValidPassword(string password)
        {
            // Kamida 6 belgidan iborat bo'lishi kerak
            return !string.IsNullOrWhiteSpace(password) && password.Length >= 6;
        }
    }
}