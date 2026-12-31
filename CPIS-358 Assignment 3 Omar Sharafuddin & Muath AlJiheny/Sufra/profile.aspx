<%@ Page Language="C#" MasterPageFile="~/Site.master" Title="Sufra – My profile" CodeFile="profile.aspx.cs" Inherits="ProfilePage" %>
<asp:Content ContentPlaceHolderID="Main" runat="server">

<section class="card"><h1>My profile</h1>
<ul class="jump"><li><a href="#personal">Personal info</a></li><li><a href="#payment">Payment info</a></li><li><a href="#meals">My meals</a></li></ul>
<article id="personal"><h2>Personal info</h2>
<table><tbody>
<tr><th>Name</th><td><%: V("Name") %></td></tr>
<tr><th>Email</th><td><%: V("Email") %></td></tr>
<tr><th>Mobile</th><td><%: V("Phone") %></td></tr>
<tr><th>City</th><td><%: V("City") %></td></tr>
<tr><th>Role</th><td><%: V("Role") %></td></tr>
<tr><th>Member since</th><td><%: V("Since") %></td></tr></tbody></table>
<h3>Update my details</h3>
<form id="profileForm" method="post" novalidate><input type="hidden" name="csrf" value="<%: CsrfToken %>">
<label for="pname">Full name</label><input type="text" id="pname" value="<%: V("Name") %>" name="name" required>
<label for="pphone">Mobile</label><input type="tel" id="pphone" value="<%: V("Phone") %>" name="phone" pattern="05[0-9]{8}" placeholder="05XXXXXXXX">
<label for="pcity">City</label><select data-value="<%: V("City") %>" id="pcity" name="city"><option>Jeddah</option><option>Makkah</option><option>Riyadh</option></select>
<p class="error" id="perr" role="alert"><%: Error %></p>
<button type="submit">Save changes</button></form></article>
<article id="payment"><h2>Payment info</h2><p>Used only for optional delivery fees. No card saved.</p></article>
<article id="meals"><h2>Meals I posted</h2>
<p class="note" <%= Posted.Rows.Count > 0 ? "hidden" : "" %>>You have not posted a meal yet. <a href="search.aspx#mealForm">Share one</a>.</p>
<ul class="entries"><% foreach (System.Data.DataRow r in Posted.Rows) { %><li><%: r["Dish"] %> – <%: r["Area"] %> <span class="meta"><%: r["Status"] %></span>
<form method="post" class="inline-form"><input type="hidden" name="csrf" value="<%: CsrfToken %>"><input type="hidden" name="id" value="<%: r["Id"] %>"><button name="action" value="delete" class="secondary small">Delete</button></form></li><% } %></ul>
<h2>Meals I claimed</h2>
<p class="note" <%= Claimed.Rows.Count > 0 ? "hidden" : "" %>>You have not claimed a meal yet. <a href="search.aspx">Find one</a>.</p>
<ul class="entries"><% foreach (System.Data.DataRow r in Claimed.Rows) { %><li><%: r["Dish"] %> – <%: r["Area"] %> <span class="meta"><%: r["Status"] %></span>
<form method="post" class="inline-form"><input type="hidden" name="csrf" value="<%: CsrfToken %>"><input type="hidden" name="id" value="<%: r["Id"] %>"><button name="action" value="unclaim" class="secondary small">Cancel claim</button></form></li><% } %></ul></article></section>
</asp:Content>
