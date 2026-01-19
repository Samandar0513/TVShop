using System.Security.Cryptography;

namespace TVShop.Helpers
{
    public static class CodeGenerator
    {
        // Booking Code: BK-20241201-001
        public static string GenerateBookingCode()
        {
            string date = DateTime.Now.ToString("yyyyMMdd");
            string random = RandomNumberGenerator.GetInt32(100, 999).ToString();
            return $"BK-{date}-{random}";
        }

        // Order Number: ORD-20241201-001
        public static string GenerateOrderNumber()
        {
            string date = DateTime.Now.ToString("yyyyMMdd");
            string random = RandomNumberGenerator.GetInt32(1000, 9999).ToString();
            return $"ORD-{date}-{random}";
        }

        // Payment Number: PAY-20241201-001
        public static string GeneratePaymentNumber()
        {
            string date = DateTime.Now.ToString("yyyyMMdd");
            string random = RandomNumberGenerator.GetInt32(1000, 9999).ToString();
            return $"PAY-{date}-{random}";
        }
    }
}
