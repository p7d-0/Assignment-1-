<%@ Page Language="C#" MasterPageFile="~/Site.master" Title="Sufra – Log in" CodeFile="login.aspx.cs" Inherits="LoginPage" %>
<asp:Content ContentPlaceHolderID="Main" runat="server">

<section class="card narrow"><h1>Log in</h1>
<form id="loginForm" method="post" novalidate><input type="hidden" name="csrf" value="<%: CsrfToken %>">
<label for="lemail">Email</label><input type="email" id="lemail" value="<%: EmailValue %>" name="email" required autocomplete="email" onblur="blurField('lemail', 'lerr')">
<label for="lpass">Password</label><input type="password" id="lpass" name="password" minlength="6" required autocomplete="current-password" onblur="blurField('lpass', 'lerr')">
<label class="inline"><input type="checkbox" id="lremember" name="remember" value="1" <%= Remember ? "checked" : "" %>> Remember me</label>
<p class="error" id="lerr" role="alert"><%: Error %></p>
<button type="submit">Log in</button></form>
<p>No account? <a href="signup.aspx">Sign up</a></p></section>
</asp:Content>
