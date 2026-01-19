namespace TVShop.Helpers
{
    public static class DateHelper
    {
        // Bron tugash sanasini hisoblash
        public static DateTime CalculateExpiryDate(int days)
        {
            return DateTime.Now.AddDays(days);
        }

        // Sana formatini o'zgartirish
        public static string FormatDate(DateTime date)
        {
            return date.ToString("dd.MM.yyyy");
        }

        // Sana va vaqtni formatlash
        public static string FormatDateTime(DateTime dateTime)
        {
            return dateTime.ToString("dd.MM.yyyy HH:mm");
        }

        // Qancha vaqt o'tganini hisoblash
        public static string TimeAgo(DateTime dateTime)
        {
            var timeSpan = DateTime.Now - dateTime;

            if (timeSpan.TotalMinutes < 1)
                return "Hozir";
            if (timeSpan.TotalMinutes < 60)
                return $"{(int)timeSpan.TotalMinutes} daqiqa oldin";
            if (timeSpan.TotalHours < 24)
                return $"{(int)timeSpan.TotalHours} soat oldin";
            if (timeSpan.TotalDays < 7)
                return $"{(int)timeSpan.TotalDays} kun oldin";
            if (timeSpan.TotalDays < 30)
                return $"{(int)(timeSpan.TotalDays / 7)} hafta oldin";
            if (timeSpan.TotalDays < 365)
                return $"{(int)(timeSpan.TotalDays / 30)} oy oldin";

            return $"{(int)(timeSpan.TotalDays / 365)} yil oldin";
        }
    }
}
