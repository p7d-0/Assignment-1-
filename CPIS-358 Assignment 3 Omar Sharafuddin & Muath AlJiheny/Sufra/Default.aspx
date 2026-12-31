<%@ Page Language="C#" MasterPageFile="~/Site.master" Title="Sufra – Home" CodeFile="Default.aspx.cs" Inherits="DefaultPage" %>
<asp:Content ContentPlaceHolderID="Main" runat="server">


<section class="hero card">
<h1>Sufra: food that gets eaten, not thrown away</h1>
<p>Every week Jeddah's restaurants, weddings and households discard edible food while families nearby go without. Sufra lets anyone post a surplus meal and lets nearby people claim it for free.</p>
<p id="greeting" class="note"></p>
<p class="note"><%: WelcomeBack %></p>
<ul class="jump"><li><a href="#problem">The problem</a></li>
<li><a href="#gallery">Gallery</a></li>
<li><a href="#how">How it works</a></li>
<li><a href="#benefits">Benefits</a></li>
<li><a href="#stats">Impact table</a></li></ul>
</section>
<article id="problem" class="card"><h2>The problem</h2>
<p>Large events and busy kitchens routinely over-prepare. The extra food has no easy route to people who need it, so it is binned.</p></article>
<section id="gallery" class="card"><h2>Meals shared this week</h2>
<figure class="slider" id="slideBox" ondblclick="showSlide(slide + 1)"><img id="slideImg" src="images/slide1.svg" alt="Fresh bread shared in Al Rawdah" width="600" height="300"><figcaption id="slideCap">Fresh bread shared in Al Rawdah</figcaption></figure>
<div class="slider-controls"><button type="button" id="prevSlide" onclick="showSlide(slide - 1)">&#8249; Previous</button><button type="button" id="nextSlide" onclick="showSlide(slide + 1)">Next &#8250;</button></div></section>
<section id="how" class="card"><h2>How it works</h2>
<ol><li>A donor posts what they have, the quantity, and a pickup time.</li>
<li>Nearby members see the post and claim it.</li>
<li>The two meet at the pickup point and the post closes.</li>
</ol></section>
<section id="benefits" class="card"><h2>Benefits</h2>
<ul><li>Less food waste in the Kingdom</li>
<li>Free meals for families in need</li>
<li>Donors get a simple, trusted way to give</li>
</ul></section>
<section id="stats" class="card"><h2>Live numbers</h2>
<table><caption>Read from the Sufra data stored in the database</caption><thead><tr><th>Measure</th><th>Value</th></tr></thead>
<tbody><tr><td>Meals posted</td><td id="statTotal"><%: Total %></td></tr>
<tr><td>Meals available to claim</td><td id="statAvail"><%: Avail %></td></tr>
<tr><td>Meals already claimed</td><td id="statClaimed"><%: Claimed %></td></tr>
<tr><td>Registered members</td><td id="statMembers"><%: Members %></td></tr></tbody></table>
<p class="note"><a href="search.aspx">Find a meal near you</a></p></section>
<div class="badge" style="cursor:pointer">New posts daily</div>
<script>/* Embedded JavaScript */ document.querySelector(".badge").addEventListener("click",function(){this.textContent="Thanks for visiting!";});</script>
</asp:Content>
