namespace TVShop.Helpers
{
    public static class SessionHelper
    {
        // Session ga qiymat qo'shish
        public static void SetSession(ISession session, string key, string value)
        {
            session.SetString(key, value);
        }

        // Session dan qiymat olish
        public static string? GetSession(ISession session, string key)
        {
            return session.GetString(key);
        }

        // Session dan o'chirish
        public static void RemoveSession(ISession session, string key)
        {
            session.Remove(key);
        }

        // Sessionni tozalash
        public static void ClearSession(ISession session)
        {
            session.Clear();
        }
    }
}
