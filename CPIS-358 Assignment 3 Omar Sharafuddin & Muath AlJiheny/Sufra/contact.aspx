<%@ Page Language="C#" MasterPageFile="~/Site.master" Title="Sufra – Contact us" CodeFile="contact.aspx.cs" Inherits="ContactPage" %>
<asp:Content ContentPlaceHolderID="Main" runat="server">

<section class="card"><h1>Contact us</h1>
<ul class="jump"><li><a href="#share">Food shared</a></li>
<li><a href="#giving">Add or share food</a></li></ul>
<article id="share"><h2>Food shared</h2><p>Tell us about a meal you received or shared.</p>
<form id="contactForm" method="post" novalidate><input type="hidden" name="csrf" value="<%: CsrfToken %>">
<label for="c1">Name</label>
<input id="c1" value="<%: NameValue %>" name="name" type="text" onblur="blurField('c1', 'cok')"><label for="c3">Email</label>
<input id="c3" value="<%: Field("email") %>" name="email" type="email" onblur="blurField('c3', 'cok')"><label for="c2">Details</label>
<textarea id="c2" name="details" rows="3" onblur="blurField('c2', 'cok')"><%: Field("details") %></textarea>
<p class="error" id="cok" role="status"><%: Error %></p><button type="submit">Send</button></form></article>
<article id="giving"><h2>Add or share food</h2><p>Email: hello@sufra.example &nbsp;|&nbsp; Phone: 012 000 0000</p></article></section>
</asp:Content>
