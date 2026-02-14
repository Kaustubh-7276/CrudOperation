using System.Web;
using System.Web.Security;

public static class AuthHelper
{
    public static string GetRole()
    {
        var cookie = HttpContext.Current.Request.Cookies[FormsAuthentication.FormsCookieName];
        if (cookie == null) return null;

        var ticket = FormsAuthentication.Decrypt(cookie.Value);
        return ticket?.UserData;
    }

    public static string GetUsername()
    {
        return HttpContext.Current.User.Identity.Name;
    }
}