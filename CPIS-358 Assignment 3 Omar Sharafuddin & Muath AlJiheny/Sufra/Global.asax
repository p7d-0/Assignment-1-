<%@ Application Language="C#" %>
<script runat="server">
    void Application_Start(object sender, EventArgs e) { Db.EnsureCreated(); }
    void Application_Error(object sender, EventArgs e)
    {
        if (Server.GetLastError() is HttpRequestValidationException)
        {
            Server.ClearError();
            Response.Write("Sorry, HTML tags are not allowed. Please go back and try again.");
        }
    }
</script>
