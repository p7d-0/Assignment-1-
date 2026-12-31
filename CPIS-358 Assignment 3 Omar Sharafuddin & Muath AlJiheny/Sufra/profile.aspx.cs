using System;
using System.Data;
using System.Web;
public partial class ProfilePage : SufraPage
{
    protected DataTable Posted, Claimed;
    private DataRow me;
    protected string V(string key)
    {
        if (key == "Since") { return ((DateTime)me["CreatedAt"]).ToString("d MMM yyyy"); }
        if (key == "Role") { return (string)me["Role"] == "donor" ? "Shares food" : "Receives food"; }
        return Convert.ToString(me[key]);
    }
    protected void Page_Load(object sender, EventArgs e)
    {
        RequireLogin();
        if (IsPost) { Act(); }
        DataTable t = Db.Query("SELECT * FROM Users WHERE Id = @u", "u", UserId);
        if (t.Rows.Count == 0) { Response.Redirect("logout.aspx"); }
        me = t.Rows[0];
        Posted = Db.Query("SELECT * FROM Meals WHERE DonorId = @u ORDER BY Id DESC", "u", UserId);
        Claimed = Db.Query("SELECT * FROM Meals WHERE ClaimedBy = @u ORDER BY Id DESC", "u", UserId);
    }
    private void Act()
    {
        CheckPost("profile.aspx");
        int id;
        if (int.TryParse(Field("id"), out id))
        {
            if (Field("action") == "delete") { Db.Execute("DELETE FROM Meals WHERE Id = @id AND DonorId = @u", "id", id, "u", UserId); }
            else { Db.Execute("UPDATE Meals SET Status = 'Available', ClaimedBy = NULL WHERE Id = @id AND ClaimedBy = @u", "id", id, "u", UserId); }
            Flash("Your meals were updated.", true);
        }
        else
        {
            string name = Field("name"), phone = Field("phone"), city = Field("city");
            if (!Check.Length(name, 3, 100) || !Check.Phone(phone) || !Check.City(city)) { Error = "Check your name, mobile (05XXXXXXXX) and city."; return; }
            Db.Execute("UPDATE Users SET Name = @n, Phone = @p, City = @c WHERE Id = @u", "n", name, "p", phone == "" ? null : phone, "c", city, "u", UserId);
            Session["UserName"] = name;
            Flash("Your details were updated.", true);
        }
        Response.Redirect("profile.aspx");
    }
}
