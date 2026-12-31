using System;
using System.Data;
using System.Web;
public partial class LogoutPage : SufraPage
{
    protected void Page_Load(object sender, EventArgs e)
    {
        Session.Clear(); Session.Abandon();
        Response.Redirect("Default.aspx");
    }
}
