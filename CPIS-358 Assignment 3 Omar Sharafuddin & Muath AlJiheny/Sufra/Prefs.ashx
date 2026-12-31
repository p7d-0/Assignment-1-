<%@ WebHandler Language="C#" Class="Prefs" %>
using System;
using System.Web;
public class Prefs : IHttpHandler
{
    public bool IsReusable { get { return true; } }
    public void ProcessRequest(HttpContext context)
    {
        string size = context.Request.QueryString["size"];
        if (size == "large" || size == "normal")
        {
            HttpCookie c = new HttpCookie("TextSize", size);
            c.Expires = DateTime.Now.AddYears(1); c.HttpOnly = true;
            context.Response.Cookies.Add(c);
        }
        context.Response.StatusCode = 204;
    }
}
