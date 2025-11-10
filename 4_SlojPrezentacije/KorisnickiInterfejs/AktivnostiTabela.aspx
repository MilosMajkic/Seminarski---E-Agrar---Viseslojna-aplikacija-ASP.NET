<%@ Page Language="C#" AutoEventWireup="true" CodeBehind="AktivnostiTabela.aspx.cs" Inherits="KorisnickiInterfejs.AktivnostiTabela" MasterPageFile="~/Site.master" %>

<asp:Content ID="Content1" ContentPlaceHolderID="MainContent" runat="server">
    <h2>Pregled aktivnosti</h2>

    <asp:Label ID="lblPoruka" runat="server" ForeColor="Red"></asp:Label><br /><br />

    <asp:GridView ID="gvAktivnosti" runat="server" AutoGenerateColumns="False" CssClass="table table-bordered table-hover">
        <Columns>
            <asp:BoundField DataField="AktivnostId" HeaderText="ID Aktivnosti" />
            <asp:BoundField DataField="NazivParcele" HeaderText="Parcela" />
            <asp:BoundField DataField="TipNaziv" HeaderText="Tip aktivnosti" />
            <asp:BoundField DataField="Opis" HeaderText="Opis" />
            <asp:BoundField DataField="Datum" HeaderText="Datum" DataFormatString="{0:dd.MM.yyyy}" />
        </Columns>
    </asp:GridView>
</asp:Content>
