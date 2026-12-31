using System;
public partial class SiteMaster : System.Web.UI.MasterPage
{
    protected string FlashText; protected bool FlashOk, Large;
    protected SufraPage P { get { return (SufraPage)Page; } }
    protected string Active(string page) { return Request.Path.EndsWith("/" + page + ".aspx", StringComparison.OrdinalIgnoreCase) ? "active" : ""; }
    protected void Page_PreRender(object sender, EventArgs e)
    {
        Large = Request.Cookies["TextSize"] != null && Request.Cookies["TextSize"].Value == "large";
        FlashText = Session["Flash"] as string;
        if (FlashText != null) { FlashOk = (bool)Session["FlashOk"]; Session.Remove("Flash"); }
    }
}
