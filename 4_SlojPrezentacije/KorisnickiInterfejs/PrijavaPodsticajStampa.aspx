<%@ Page Language="C#" AutoEventWireup="true" CodeBehind="PrijavaPodsticajStampa.aspx.cs" Inherits="KorisnickiInterfejs.PrijavaPodsticajStampa" MasterPageFile="~/Site.master" %>

<asp:Content ID="Content1" ContentPlaceHolderID="MainContent" runat="server">
    <h2>Štampa prijava za podsticaj</h2>

    <asp:Label ID="lblPoruka" runat="server" ForeColor="Red" /><br /><br />

<asp:Label ID="lblOpis" runat="server" Text="Pretraga po nazivu parcele: " />
    <asp:TextBox ID="txtOpis" runat="server" />
    <asp:Button ID="btnPretrazi" runat="server" Text="Pretraži" OnClick="btnPretrazi_Click" /><br /><br />

 <asp:GridView ID="gvPrijave" runat="server" AutoGenerateColumns="False" CssClass="table table-bordered" HeaderStyle-BackColor="#eeeeee">
    <Columns>
        <asp:BoundField DataField="PrijavaId" HeaderText="ID" />
        <asp:BoundField DataField="NazivParcele" HeaderText="Parcela" />
        <asp:BoundField DataField="NazivMere" HeaderText="Mera" />
        <asp:BoundField DataField="PrijavljenaPovrsina" HeaderText="Površina (ha)" />
        <asp:BoundField DataField="CenaPoHa" HeaderText="Cena po ha" />
     
        <asp:BoundField DataField="Koeficijent" HeaderText="K" DataFormatString="{0:P0}" HtmlEncode="false" />
        <asp:BoundField DataField="DatumPrijave" HeaderText="Datum" DataFormatString="{0:dd.MM.yyyy}" />
        <asp:BoundField DataField="UkupanIznos" HeaderText="Ukupan iznos" DataFormatString="{0:N2}" />
    </Columns>
</asp:GridView>

</asp:Content>
