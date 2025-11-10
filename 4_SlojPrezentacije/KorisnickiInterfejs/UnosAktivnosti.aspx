<%@ Page Language="C#" AutoEventWireup="true" CodeBehind="UnosAktivnosti.aspx.cs" Inherits="KorisnickiInterfejs.UnosAktivnosti" MasterPageFile="~/Site.Master" %>

<asp:Content ID="Content1" ContentPlaceHolderID="MainContent" runat="server">
    <h2>Unos aktivnosti na parceli</h2>

    <asp:Label ID="lblPoruka" runat="server" ForeColor="Red"></asp:Label><br /><br />

    <div style="max-width: 400px; margin: auto;">
        <asp:Label runat="server" Text="Parcela:"></asp:Label><br />
        <asp:DropDownList ID="ddlParcele" runat="server" Width="100%" /><br /><br />

        <asp:Label runat="server" Text="Tip aktivnosti:"></asp:Label><br />
        <asp:DropDownList ID="ddlTipovi" runat="server" Width="100%" /><br /><br />

        <asp:Label runat="server" Text="Opis:"></asp:Label><br />
        <asp:TextBox ID="txtOpis" runat="server" Width="100%"></asp:TextBox><br /><br />

        <asp:Label runat="server" Text="Datum:"></asp:Label><br />
        <asp:TextBox ID="txtDatum" runat="server" Width="100%" TextMode="Date"></asp:TextBox><br /><br />

        <asp:Button ID="btnSacuvaj" runat="server" Text="Sačuvaj" CssClass="btn btn-primary" OnClick="btnSacuvaj_Click" />
    </div>
</asp:Content>
