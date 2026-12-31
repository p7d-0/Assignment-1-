<%@ Page Language="C#" MasterPageFile="~/Site.master" Title="Sufra – Search" CodeFile="search.aspx.cs" Inherits="SearchPage" %>
<asp:Content ContentPlaceHolderID="Main" runat="server">

<section class="card"><h1>Search meals</h1>
<form id="searchForm" method="get"><label for="q">Search</label><input type="search" id="q" name="q" placeholder="rice, bread, dates..." oninput="filterMeals()" value="<%: Query %>"><button type="submit">Search</button></form>
<p class="note" id="mealCount" role="status"></p>
<ul id="results"><% foreach (System.Data.DataRow r in Meals.Rows) { bool free = (string)r["Status"] == "Available"; bool mine = IsLoggedIn && r["DonorId"].Equals(UserId); %>
<li data-name="<%: r["Dish"] %> – <%: r["Area"] %>" class="<%= free ? "" : "taken" %>"><span><%: r["Dish"] %> – <%: r["Area"] %></span>
<form method="post" class="inline-form"><input type="hidden" name="csrf" value="<%: CsrfToken %>"><input type="hidden" name="id" value="<%: r["Id"] %>">
<% if (mine) { %><button name="action" value="delete" class="secondary" data-confirm="Delete this meal post?">Delete</button><% } else if (free) { %><button name="action" value="claim">Claim</button><% } else { %><em>Claimed</em><% } %></form></li><% } %></ul>
<p class="note" id="loginNote" <%= IsLoggedIn ? "hidden" : "" %>><a href="login.aspx?returnUrl=search.aspx">Log in</a> to claim or share a meal.</p></section>
<section class="card"><h2>Share a meal</h2>
<form id="mealForm" method="post" novalidate><input type="hidden" name="csrf" value="<%: CsrfToken %>">
<label for="mdish">Dish</label><input type="text" id="mdish" value="<%: Field("dish") %>" name="dish" onblur="blurField('mdish', 'mok')"><label for="marea">Neighbourhood</label><input type="text" id="marea" value="<%: Field("area") %>" name="area" onblur="blurField('marea', 'mok')"><p class="error" id="mok" role="status"><%: Error %></p><button type="submit">Post meal</button></form></section>
</asp:Content>
