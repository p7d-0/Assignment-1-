<%@ Page Language="C#" MasterPageFile="~/Site.master" Title="Sufra – Sign up" CodeFile="signup.aspx.cs" Inherits="SignupPage" %>
<asp:Content ContentPlaceHolderID="Main" runat="server">

<section class="card narrow"><h1>Create an account</h1>
<form id="signupForm" method="post" novalidate><input type="hidden" name="csrf" value="<%: CsrfToken %>">
<fieldset><legend>Your details</legend>
<label for="sname">Full name</label><input type="text" id="sname" value="<%: Field("name") %>" name="name" required onblur="blurField('sname', 'serr')">
<label for="semail">Email</label><input type="email" id="semail" value="<%: Field("email") %>" name="email" required onblur="blurField('semail', 'serr')">
<label for="sphone">Mobile</label><input type="tel" id="sphone" value="<%: Field("phone") %>" name="phone" pattern="05[0-9]{8}" placeholder="05XXXXXXXX" onblur="blurField('sphone', 'serr')">
<label for="spass">Password</label><input type="password" id="spass" name="password" minlength="6" required oninput="showStrength()" onblur="blurField('spass', 'serr')"><span class="strength" id="strength"></span>
<label for="spass2">Confirm password</label><input type="password" id="spass2" name="confirm" required onblur="blurField('spass2', 'serr')"></fieldset>
<fieldset data-value="<%: Field("role") %>"><legend>I want to</legend>
<label class="inline"><input type="radio" name="role" value="donor" checked onclick="showHint('donor')"> Share food</label>
<label class="inline"><input type="radio" name="role" value="receiver" onclick="showHint('receiver')"> Receive food</label>
<label for="city">City</label><select data-value="<%: Field("city") %>" id="city" name="city"><option>Jeddah</option><option>Makkah</option><option>Riyadh</option></select>
<p class="note" id="roleHint"></p></fieldset>
<p class="error" id="serr" role="alert"><%: Error %></p>
<button type="submit">Sign up</button></form></section>
</asp:Content>
