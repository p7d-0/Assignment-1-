using System;
using System.Data;
using System.Web;
public partial class SignupPage : SufraPage
{
    protected void Page_Load(object sender, EventArgs e)
    {
        if (!IsPost) { return; }
        CheckPost("signup.aspx");
        string name = Field("name"), email = Field("email").ToLower(), phone = Field("phone"), role = Field("role"), city = Field("city");
        string password = Request.Form["password"] ?? "";
        if (!Check.Length(name, 3, 100)) { Error = "Please enter your full name (at least 3 characters)."; }
        else if (!Check.Email(email)) { Error = "Enter a valid email such as name@example.com."; }
        else if (!Check.Phone(phone)) { Error = "Mobile must look like 05XXXXXXXX."; }
        else if (password.Length < 6) { Error = "Password must be at least 6 characters."; }
        else if (password != (Request.Form["confirm"] ?? "")) { Error = "Passwords do not match."; }
        else if (!Check.Role(role) || !Check.City(city)) { Error = "Please choose a role and a city from the lists."; }
        else if (Db.Count("SELECT COUNT(*) FROM Users WHERE Email = @email", "email", email) > 0) { Error = "This email is already registered. Try logging in."; }
        if (Error != "") { return; }
        Db.Execute("INSERT INTO Users (Name, Email, Phone, PasswordHash, Role, City, CreatedAt) VALUES (@n, @e, @p, @h, @r, @c, GETDATE())",
            "n", name, "e", email, "p", phone == "" ? null : phone, "h", Security.HashPassword(password), "r", role, "c", city);
        Flash("Account created. You can log in now.", true);
        Response.Redirect("login.aspx");
    }
}
