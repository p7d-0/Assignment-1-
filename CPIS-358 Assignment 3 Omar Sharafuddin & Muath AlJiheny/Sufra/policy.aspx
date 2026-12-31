<%@ Page Language="C#" MasterPageFile="~/Site.master" Title="Sufra – Policy" CodeFile="policy.aspx.cs" Inherits="PolicyPage" %>
<asp:Content ContentPlaceHolderID="Main" runat="server">

<section class="card"><h1>Policy</h1>
<ul class="jump"><li><a href="#return">Return</a></li>
<li><a href="#refund">Refund</a></li></ul>
<article id="return"><h2>Return policy</h2><p>Food cannot be returned once collected. Report any safety issue within two hours.</p></article>
<article id="refund"><h2>Refund policy</h2><p>Sufra meals are free. Optional delivery fees are refunded within 5 days if a pickup is cancelled by the donor.</p></article>
<article id="privacy"><h2>Cookies and sessions</h2><p>A session cookie keeps you logged in; it ends after 20 minutes without activity or when you log out. Optional cookies remember your email, text size and last visit. No password is stored in a cookie.</p></article></section>
</asp:Content>
