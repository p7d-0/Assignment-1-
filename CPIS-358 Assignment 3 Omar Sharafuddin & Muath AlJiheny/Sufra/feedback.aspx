<%@ Page Language="C#" MasterPageFile="~/Site.master" Title="Sufra – Feedback" CodeFile="feedback.aspx.cs" Inherits="FeedbackPage" %>
<asp:Content ContentPlaceHolderID="Main" runat="server">

<section class="card narrow"><h1>Feedback</h1>
<form id="fbForm" method="post" novalidate><input type="hidden" name="csrf" value="<%: CsrfToken %>">
<label for="fname">Name</label><input id="fname" value="<%: NameValue %>" name="name" type="text" onblur="blurField('fname', 'fbok')">
<label for="rate">Rating</label><select data-value="<%: Field("rating") %>" id="rate" name="rating"><option value="5">5 – Excellent</option><option value="4">4 – Good</option><option value="3">3 – Fair</option><option value="2">2 – Poor</option></select>
<label for="msg">Comments</label><textarea id="msg" name="comment" rows="4" maxlength="200" oninput="countCharacters()" onblur="blurField('msg', 'fbok')"><%: Field("comment") %></textarea>
<span class="note" id="count">0 / 200</span>
<p class="error" id="fbok" role="status"><%: Error %></p><button type="submit">Send feedback</button></form></section>
<section class="card"><h2>What members say</h2>
<p class="note"><%: Summary %></p>
<ul class="entries"><% foreach (System.Data.DataRow r in Items.Rows) { %>
<li><strong><%: r["Name"] %></strong> – <%: r["Rating"] %>/5<br><%: r["Comment"] %>
<% if (IsLoggedIn && r["UserId"].Equals(UserId)) { %><form method="post" class="inline-form"><input type="hidden" name="csrf" value="<%: CsrfToken %>"><input type="hidden" name="id" value="<%: r["Id"] %>"><button name="action" value="delete" class="small">Delete mine</button></form><% } %></li><% } %></ul></section>
</asp:Content>
