<%@ Page Language="C#" AutoEventWireup="true" CodeBehind="Login.aspx.cs" Inherits="KorisnickiInterfejs.Login" %>

<!DOCTYPE html>
<html xmlns="http://www.w3.org/1999/xhtml">
<head runat="server">
    <title>Prijava korisnika</title>
</head>
<body>
    <form id="form1" runat="server">
        <div style="width: 400px; margin: 100px auto;">
            <h2>Prijava</h2>
            <asp:Label ID="lblStatus" runat="server" ForeColor="Red"></asp:Label><br /><br />
            <asp:Label Text="Email:" runat="server" /><br />
            <asp:TextBox ID="KorisnickoImeTextBox" runat="server" Width="100%" /><br /><br />
            <asp:Label Text="Lozinka:" runat="server" /><br />
            <asp:TextBox ID="SifraTextBox" runat="server" TextMode="Password" Width="100%" /><br /><br />
            <asp:Button ID="PrijavaButton" runat="server" Text="Prijavi se" OnClick="PrijavaButton_Click" />
        </div>
    </form>
</body>
</html>
