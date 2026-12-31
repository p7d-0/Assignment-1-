using System;
using System.Data;
using System.Web;
public partial class LoginPage : SufraPage
{
    protected string EmailValue = ""; protected bool Remember;
    protected void Page_Load(object sender, EventArgs e)
    {
        if (!IsPost)
        {
            HttpCookie saved = Request.Cookies["SufraEmail"];
            if (saved != null) { EmailValue = Server.UrlDecode(saved.Value); Remember = true; }
            return;
        }
        CheckPost("login.aspx");
        EmailValue = Field("email").ToLower(); Remember = Field("remember") == "1";
        int fails = Session["Fails"] == null ? 0 : (int)Session["Fails"];
        if (fails >= 5) { Error = "Too many wrong attempts. Please try again later."; return; }
        DataTable t = Db.Query("SELECT Id, Name, PasswordHash FROM Users WHERE Email = @email", "email", EmailValue);
        if (t.Rows.Count == 0 || !Security.VerifyPassword(Request.Form["password"] ?? "", (string)t.Rows[0]["PasswordHash"]))
        {
            Session["Fails"] = fails + 1; Error = "Email or password is not correct."; return;
        }
        LogIn((int)t.Rows[0]["Id"], (string)t.Rows[0]["Name"]);
        HttpCookie c = new HttpCookie("SufraEmail", Remember ? Server.UrlEncode(EmailValue) : "");
        c.Expires = DateTime.Now.AddDays(Remember ? 30 : -1); c.HttpOnly = true;
        Response.Cookies.Add(c);
        Flash("Welcome back, " + Session["UserName"] + "!", true);
        string back = Request.QueryString["returnUrl"] ?? "";
        Response.Redirect(System.Text.RegularExpressions.Regex.IsMatch(back, @"^[A-Za-z]+\.aspx$") ? back : "profile.aspx");
    }
}
