using System;
using System.Data;
using System.Web;
public partial class ContactPage : SufraPage
{
    protected string NameValue = "";
    protected void Page_Load(object sender, EventArgs e)
    {
        NameValue = IsPost ? Field("name") : Session["UserName"] as string;
        if (!IsPost) { return; }
        CheckPost("contact.aspx");
        string email = Field("email"), details = Field("details");
        if (!Check.Length(NameValue, 2, 100) || !Check.Email(email) || !Check.Length(details, 10, 500)) { Error = "Enter your name, a valid email and 10 to 500 characters of details."; return; }
        Db.Execute("INSERT INTO Messages (Name, Email, Details, CreatedAt) VALUES (@n, @e, @d, GETDATE())", "n", NameValue, "e", email, "d", details);
        Flash("Thank you, " + NameValue + "! We will reply to " + email + ".", true);
        Response.Redirect("contact.aspx");
    }
}
