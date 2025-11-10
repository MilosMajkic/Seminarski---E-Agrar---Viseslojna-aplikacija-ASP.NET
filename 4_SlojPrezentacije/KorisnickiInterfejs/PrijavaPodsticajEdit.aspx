<%@ Page Language="C#" AutoEventWireup="true" CodeBehind="PrijavaPodsticajEdit.aspx.cs" Inherits="KorisnickiInterfejs.PrijavaPodsticajEdit" MasterPageFile="~/Site.master" %>

<asp:Content ID="Content1" ContentPlaceHolderID="MainContent" runat="server">
    <h2>Prijave za podsticaj - izmena i brisanje</h2>

    <asp:Label ID="lblPoruka" runat="server" ForeColor="Red" /><br /><br />

    <asp:GridView ID="gvPrijave" runat="server" AutoGenerateColumns="False" CssClass="table table-bordered"
                  OnRowCommand="gvPrijave_RowCommand" DataKeyNames="PrijavaId">
        <Columns>
            <asp:BoundField DataField="PrijavaId" HeaderText="ID" />
            <asp:BoundField DataField="NazivParcele" HeaderText="Parcela" />
            <asp:BoundField DataField="NazivMere" HeaderText="Mera" />
            <asp:BoundField DataField="PrijavljenaPovrsina" HeaderText="Površina (ha)" />
            <asp:BoundField DataField="CenaPoHa" HeaderText="Cena po ha" />
            <asp:BoundField DataField="DatumPrijave" HeaderText="Datum" DataFormatString="{0:dd.MM.yyyy}" />

            <asp:ButtonField Text="Izmeni" CommandName="Izmeni" ButtonType="Button" />
            <asp:ButtonField Text="Obriši" CommandName="Obrisi" ButtonType="Button" />
        </Columns>
    </asp:GridView>
</asp:Content>
