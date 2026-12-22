namespace Bariwala.API.Auth
{
    public static class AuthConstants
    {
        // Must be the same in AddAuthentication, AddCookie, SignInAsync and SignOutAsync
        public const string Scheme = "MyCookieAuth";
        public const string CookieName = "UserLoginCookie";
    }

    // Keys for the small extras kept in server-side session
    public static class SessionKeys
    {
        public const string UserId = "UserId";
        public const string UserRole = "UserRole";
        public const string UserName = "UserName";
        public const string LoggedInAt = "LoggedInAt";
    }
}
