using bengkel.Models;

namespace bengkel.Helpers
{
    public static class SessionManager
    {
        public static User? CurrentUser { get; set; }

        public static bool IsLoggedIn => CurrentUser != null;

        public static bool IsAdmin => CurrentUser?.Role == UserRole.Admin;

        public static bool IsKasir => CurrentUser?.Role == UserRole.Kasir;

        public static bool IsOwner => CurrentUser?.Role == UserRole.Owner;

        public static void ClearSession()
        {
            CurrentUser = null;
        }
    }
}
