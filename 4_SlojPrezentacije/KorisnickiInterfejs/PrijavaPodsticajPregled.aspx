<%@ Page Language="C#" AutoEventWireup="true" CodeBehind="PrijavaPodsticajPregled.aspx.cs" Inherits="KorisnickiInterfejs.PrijavaPodsticajPregled" MasterPageFile="~/Site.master" %>

<asp:Content ID="Content1" ContentPlaceHolderID="MainContent" runat="server">
    <h2>Pregled prijava za podsticaj</h2>

   <asp:GridView ID="gvPrijave" runat="server" AutoGenerateColumns="False" CssClass="table table-striped" Width="100%"
    HeaderStyle-BackColor="#d9edf7" HeaderStyle-Font-Bold="true">
    <Columns>
        <asp:BoundField DataField="PrijavaId" HeaderText="ID Prijave" />
        <asp:BoundField DataField="DatumPrijave" HeaderText="Datum" DataFormatString="{0:dd.MM.yyyy}" />
        <asp:BoundField DataField="NazivParcele" HeaderText="Parcela" />
        <asp:BoundField DataField="NazivMere" HeaderText="Podsticajna mera" />
        <asp:BoundField DataField="PrijavljenaPovrsina" HeaderText="Površina (ha)" />
        <asp:BoundField DataField="CenaPoHa" HeaderText="Cena po ha (€)" />
        <asp:BoundField DataField="Koeficijent" HeaderText="K" DataFormatString="{0:P0}" HtmlEncode="false" />
        <asp:BoundField DataField="UkupanIznos" HeaderText="Ukupan iznos (€)" DataFormatString="{0:N2}" HtmlEncode="false" />
    </Columns>
</asp:GridView>

</asp:Content>
