<%@ Page Title="" Language="C#" AutoEventWireup="false" MasterPageFile="~/Site.Master" CodeBehind="Login.aspx.cs" Inherits="WebformsAuthExposed.Login" OnLoad="Page_Load" %>
<asp:Content ID="Content1" ContentPlaceHolderID="MainContent" runat="server">
    User name: <asp:TextBox ID="tbUserName" runat="server"></asp:TextBox><br />
    Password: <asp:TextBox ID="tbPassword" runat="server" TextMode="Password"></asp:TextBox>
    <asp:Button ID="btnSubmit" runat="server" Text="Submit" OnClick="btnSubmit_Click" /><br />
    <asp:Label ID="lblMessage" runat="server"></asp:Label>
    <% foreach (String key in Request.QueryString.AllKeys) { %>
    <p>Key: <%: key %></p>
    <% } %>
    <p>It ain't pretty, but it works.</p>
</asp:Content>
