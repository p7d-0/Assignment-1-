using System;
using System.Data;
using System.Web;
public partial class SearchPage : SufraPage
{
    protected string Query = "";
    protected DataTable Meals;
    protected void Page_Load(object sender, EventArgs e)
    {
        Query = (Request.QueryString["q"] ?? "").Trim();
        if (Query.Length > 50) { Query = Query.Substring(0, 50); }
        if (IsPost) { Act(); }
        Meals = Db.Query("SELECT * FROM Meals WHERE Dish LIKE @q OR Area LIKE @q ORDER BY Id DESC", "q", "%" + Query + "%");
    }
    private void Act()
    {
        CheckPost("search.aspx");
        RequireLogin();
        string action = Field("action");
        int id;
        if (action == "post")
        {
            string dish = Field("dish"), area = Field("area");
            if (!Check.Length(dish, 3, 100) || !Check.Length(area, 3, 100)) { Error = "Dish and neighbourhood must be 3 to 100 characters."; return; }
            Db.Execute("INSERT INTO Meals (Dish, Area, DonorId, Status, CreatedAt) VALUES (@d, @a, @u, 'Available', GETDATE())", "d", dish, "a", area, "u", UserId);
            Flash("Meal posted – thank you for sharing!", true);
        }
        else if (action == "claim" && int.TryParse(Field("id"), out id))
        {
            bool ok = Db.Execute("UPDATE Meals SET Status = 'Claimed', ClaimedBy = @u WHERE Id = @id AND Status = 'Available' AND (DonorId IS NULL OR DonorId <> @u)", "u", UserId, "id", id) > 0;
            Flash(ok ? "Meal claimed. Contact the donor to arrange pickup." : "This meal cannot be claimed.", ok);
        }
        else if (action == "delete" && int.TryParse(Field("id"), out id))
        {
            bool ok = Db.Execute("DELETE FROM Meals WHERE Id = @id AND DonorId = @u", "id", id, "u", UserId) > 0;
            Flash(ok ? "Your meal post was deleted." : "You can only delete your own posts.", ok);
        }
        Response.Redirect("search.aspx");
    }
}
