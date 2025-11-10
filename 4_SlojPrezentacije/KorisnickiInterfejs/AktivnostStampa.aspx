<%@ Page Language="C#" AutoEventWireup="true" CodeBehind="AktivnostStampa.aspx.cs" Inherits="KorisnickiInterfejs.AktivnostStampa" MasterPageFile="~/Site.master" %>

<asp:Content ID="Content1" ContentPlaceHolderID="MainContent" runat="server">
    <h2>Štampa aktivnosti</h2>

    <asp:Label ID="lblPoruka" runat="server" ForeColor="Red" /><br /><br />

    <asp:TextBox ID="txtPretraga" runat="server" Placeholder="Pretraži po opisu" Width="300px" />
    <asp:Button ID="btnPretrazi" runat="server" Text="Pretraži" OnClick="btnPretrazi_Click" CssClass="btn btn-secondary" /><br /><br />

    <asp:GridView ID="gvAktivnosti" runat="server" AutoGenerateColumns="False" CssClass="table" EmptyDataText="Nema aktivnosti.">
        <Columns>
            <asp:BoundField DataField="AktivnostId" HeaderText="ID" />
            <asp:BoundField DataField="Opis" HeaderText="Opis" />
            <asp:BoundField DataField="Datum" HeaderText="Datum" DataFormatString="{0:dd.MM.yyyy}" />
            <asp:BoundField DataField="TipNaziv" HeaderText="Tip aktivnosti" />
            <asp:BoundField DataField="NazivParcele" HeaderText="Parcela" />
            <asp:BoundField DataField="Povrsina" HeaderText="Površina (ha)" />
            <asp:BoundField DataField="Ime" HeaderText="Ime korisnika" />
            <asp:BoundField DataField="Prezime" HeaderText="Prezime korisnika" />
        </Columns>
    </asp:GridView>
</asp:Content>
