using System;
using System.Data;
using System.Web;
public partial class FeedbackPage : SufraPage
{
    protected string NameValue = "", Summary = "No feedback yet. Be the first!";
    protected DataTable Items;
    protected void Page_Load(object sender, EventArgs e)
    {
        NameValue = IsPost ? Field("name") : Session["UserName"] as string;
        if (IsPost)
        {
            CheckPost("feedback.aspx");
            if (Field("action") == "delete") { Delete(); } else { Add(); }
        }
        Items = Db.Query("SELECT TOP 8 * FROM Feedback ORDER BY Id DESC");
        DataRow s = Db.Query("SELECT COUNT(*), AVG(CAST(Rating AS FLOAT)) FROM Feedback").Rows[0];
        if ((int)s[0] > 0) { Summary = "Average rating " + ((double)s[1]).ToString("0.0") + "/5 from " + s[0] + " reviews."; }
    }
    private void Add()
    {
        int rating;
        string comment = Field("comment");
        if (!Check.Length(NameValue, 2, 100) || !int.TryParse(Field("rating"), out rating) || rating < 2 || rating > 5 || !Check.Length(comment, 10, 200)) { Error = "Enter your name, a rating and 10 to 200 characters of comments."; return; }
        Db.Execute("INSERT INTO Feedback (UserId, Name, Rating, Comment, CreatedAt) VALUES (@u, @n, @r, @c, GETDATE())", "u", IsLoggedIn ? (object)UserId : null, "n", NameValue, "r", rating, "c", comment);
        Flash("Thank you, " + NameValue + "! You rated us " + rating + "/5. Feedback received.", true);
        Response.Redirect("feedback.aspx");
    }
    private void Delete()
    {
        RequireLogin();
        int id;
        if (int.TryParse(Field("id"), out id) && Db.Execute("DELETE FROM Feedback WHERE Id = @id AND UserId = @u", "id", id, "u", UserId) > 0) { Flash("Your feedback was deleted.", true); }
        Response.Redirect("feedback.aspx");
    }
}
