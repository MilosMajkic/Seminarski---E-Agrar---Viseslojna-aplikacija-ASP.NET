<%@ Page Language="C#" AutoEventWireup="true" CodeBehind="PrijavaPodsticajDetaljiIzmena.aspx.cs" Inherits="KorisnickiInterfejs.PrijavaPodsticajDetaljiIzmena" MasterPageFile="~/Site.master" %>

<asp:Content ID="Content1" ContentPlaceHolderID="MainContent" runat="server">
    <h2>Izmena prijave za podsticaj</h2>

    <asp:Label ID="lblPoruka" runat="server" ForeColor="Red" /><br /><br />

    <asp:Label runat="server" Text="Parcela:" /><br />
    <asp:DropDownList ID="ddlParcele" runat="server" Width="300px" AutoPostBack="true" OnSelectedIndexChanged="ddlParcele_SelectedIndexChanged" /><br /><br />

    <asp:Label runat="server" Text="Podsticajna mera:" /><br />
    <asp:DropDownList ID="ddlMere" runat="server" Width="300px" /><br /><br />

    <asp:Label runat="server" Text="Površina (ha):" /><br />
    <asp:TextBox ID="txtPovrsina" runat="server" Width="300px" /><br /><br />

    <asp:Label runat="server" Text="Datum:" /><br />
    <asp:TextBox ID="txtDatum" runat="server" TextMode="Date" Width="300px" /><br /><br />

    <asp:HiddenField ID="hfId" runat="server" />

    <asp:Button ID="btnIzmeni" runat="server" Text="Sačuvaj izmene" OnClick="btnIzmeni_Click" CssClass="btn btn-primary" />
</asp:Content>
