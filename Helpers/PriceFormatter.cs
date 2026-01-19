namespace TVShop.Helpers
{
    public static class PriceFormatter
    {
        // Narxni formatlash: 8500000 -> 8,500,000 so'm
        public static string FormatPrice(decimal price)
        {
            return string.Format("{0:N0} so'm", price);
        }

        // Chegirmani hisoblash
        public static decimal CalculateDiscount(decimal originalPrice, decimal discountPrice)
        {
            if (originalPrice <= 0 || discountPrice <= 0 || discountPrice >= originalPrice)
                return 0;

            return Math.Round(((originalPrice - discountPrice) / originalPrice) * 100, 0);
        }

        // Bo'lib-bo'lib to'lash oylik to'lovini hisoblash
        public static decimal CalculateMonthlyPayment(decimal totalAmount, int months)
        {
            if (months <= 0) return totalAmount;
            return Math.Round(totalAmount / months, 2);
        }
    }

}
