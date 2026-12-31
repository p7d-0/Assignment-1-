using System;
public class SufraPage : System.Web.UI.Page
{
    protected string Error = "";
    public bool IsLoggedIn { get { return Session["UserId"] != null; } }
    protected int UserId { get { return IsLoggedIn ? (int)Session["UserId"] : 0; } }
    protected bool IsPost { get { return Request.HttpMethod == "POST"; } }
    protected string Field(string name) { return (Request.Form[name] ?? "").Trim(); }
    public string CsrfToken
    {
        get { if (Session["Csrf"] == null) { Session["Csrf"] = Guid.NewGuid().ToString("N"); } return (string)Session["Csrf"]; }
    }
    protected bool CsrfValid() { return Field("csrf") == CsrfToken; }
    protected void Flash(string text, bool ok) { Session["Flash"] = text; Session["FlashOk"] = ok; }
    protected void LogIn(int id, string name) { Session.Clear(); Session["UserId"] = id; Session["UserName"] = name; }
    protected void RequireLogin()
    {
        if (IsLoggedIn) { return; }
        Flash("Please log in first.", false);
        Response.Redirect("login.aspx?returnUrl=" + Server.UrlEncode(System.IO.Path.GetFileName(Request.Path)));
    }
    // Rejects a POST that does not carry the session's anti-forgery token
    protected void CheckPost(string page)
    {
        if (!CsrfValid()) { Flash("Your session expired. Please try again.", false); Response.Redirect(page); }
    }
}
