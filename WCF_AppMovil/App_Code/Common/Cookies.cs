using System.Web;

public class Cookies
{
    public const string RefreshTokenCookieName = "RefreshToken";
    public static HttpCookie GetRefreshTokenCookie(string refreshToken)
    {
        var cookie = new HttpCookie(RefreshTokenCookieName);
        cookie.HttpOnly = true;
        cookie.Secure = true;
        cookie.Value = refreshToken;

        return cookie;
    }
}