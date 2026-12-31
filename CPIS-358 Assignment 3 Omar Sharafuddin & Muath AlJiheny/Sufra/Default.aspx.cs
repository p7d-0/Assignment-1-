using System;
using System.Data;
using System.Web;
public partial class DefaultPage : SufraPage
{
    protected string WelcomeBack = "";
    protected int Total, Avail, Claimed, Members;
    protected void Page_Load(object sender, EventArgs e)
    {
        HttpCookie last = Request.Cookies["LastVisit"];
        DateTime when;
        if (last != null && DateTime.TryParse(Server.UrlDecode(last.Value), out when)) { WelcomeBack = "Welcome back! Your last visit was on " + when.ToString("d MMM yyyy, HH:mm") + "."; }
        HttpCookie stamp = new HttpCookie("LastVisit", Server.UrlEncode(DateTime.Now.ToString("yyyy-MM-dd HH:mm")));
        stamp.Expires = DateTime.Now.AddDays(365); stamp.HttpOnly = true;
        Response.Cookies.Add(stamp);
        Total = Db.Count("SELECT COUNT(*) FROM Meals");
        Avail = Db.Count("SELECT COUNT(*) FROM Meals WHERE Status = 'Available'");
        Claimed = Total - Avail;
        Members = Db.Count("SELECT COUNT(*) FROM Users");
    }
}
