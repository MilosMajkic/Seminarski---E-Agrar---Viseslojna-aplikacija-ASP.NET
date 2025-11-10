<%@ Page Language="C#" AutoEventWireup="true" CodeBehind="AktivnostDetaljiIzmena.aspx.cs" Inherits="KorisnickiInterfejs.AktivnostDetaljiIzmena" MasterPageFile="~/Site.master" %>

<asp:Content ID="Content1" ContentPlaceHolderID="MainContent" runat="server">
    <h2>Izmena aktivnosti</h2>

    <asp:Label ID="lblPoruka" runat="server" ForeColor="Red" /><br /><br />

    <asp:Label runat="server" Text="Parcela:" /><br />
    <asp:DropDownList ID="ddlParcele" runat="server" Width="300px" /><br /><br />

    <asp:Label runat="server" Text="Tip aktivnosti:" /><br />
    <asp:DropDownList ID="ddlTipovi" runat="server" Width="300px" /><br /><br />

    <asp:Label runat="server" Text="Opis:" /><br />
    <asp:TextBox ID="txtOpis" runat="server" Width="300px" /><br /><br />

    <asp:Label runat="server" Text="Datum:" /><br />
    <asp:TextBox ID="txtDatum" runat="server" TextMode="Date" Width="300px" /><br /><br />

    <asp:HiddenField ID="hfId" runat="server" />

    <asp:Button ID="btnIzmeni" runat="server" Text="Sačuvaj izmene" OnClick="btnIzmeni_Click" CssClass="btn btn-primary" />
</asp:Content>
