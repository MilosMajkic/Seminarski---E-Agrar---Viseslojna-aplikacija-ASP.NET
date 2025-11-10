<%@ Page Language="C#" AutoEventWireup="true" CodeBehind="PrijavaPodsticajUnos.aspx.cs" Inherits="KorisnickiInterfejs.PrijavaPodsticajUnos" MasterPageFile="~/Site.master" %>

<asp:Content ID="Content1" ContentPlaceHolderID="MainContent" runat="server">
    <h2>Unos prijave za podsticaj</h2>

    <asp:Label ID="lblPoruka" runat="server" ForeColor="Red" /><br /><br />

    <asp:Label runat="server" Text="Parcela:" /><br />
    <asp:DropDownList ID="ddlParcele" runat="server" AutoPostBack="true" OnSelectedIndexChanged="ddlParcele_SelectedIndexChanged" Width="300px" /><br /><br />

    <asp:Label runat="server" Text="Površina (ha):" /><br />
    <asp:TextBox ID="txtPovrsina" runat="server" Width="300px" ReadOnly="true" /><br /><br />

    <asp:Label runat="server" Text="Podsticajna mera:" /><br />
    <asp:DropDownList ID="ddlMere" runat="server" Width="300px" /><br /><br />

    <asp:Label runat="server" Text="Datum:" /><br />
    <asp:TextBox ID="txtDatum" runat="server" TextMode="Date" Width="300px" /><br /><br />

    <asp:Button ID="btnSnimi" runat="server" Text="Snimi prijavu" OnClick="btnSnimi_Click" CssClass="btn btn-primary" />
</asp:Content>
