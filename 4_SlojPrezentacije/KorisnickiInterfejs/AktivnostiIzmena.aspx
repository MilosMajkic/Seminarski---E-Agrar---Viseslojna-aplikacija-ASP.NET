<%@ Page Language="C#" AutoEventWireup="true" CodeBehind="AktivnostiIzmena.aspx.cs" Inherits="KorisnickiInterfejs.AktivnostEdit" MasterPageFile="~/Site.master" %>

<asp:Content ID="Content1" ContentPlaceHolderID="MainContent" runat="server">
    <h2>Tabelarni prikaz aktivnosti</h2>

    <asp:GridView ID="gvAktivnosti" runat="server" AutoGenerateColumns="False" DataKeyNames="AktivnostId"
        OnRowCommand="gvAktivnosti_RowCommand" CssClass="table table-bordered">
        <Columns>
            <asp:BoundField DataField="AktivnostId" HeaderText="ID" ReadOnly="true" />
            <asp:BoundField DataField="Opis" HeaderText="Opis" />
            <asp:BoundField DataField="Datum" HeaderText="Datum" DataFormatString="{0:dd.MM.yyyy}" />
            <asp:BoundField DataField="TipNaziv" HeaderText="Tip aktivnosti" />
            <asp:BoundField DataField="NazivParcele" HeaderText="Parcela" />

            <asp:TemplateField HeaderText="Opcije">
                <ItemTemplate>
                    <asp:Button ID="btnIzmeni" runat="server" CommandName="Izmeni" CommandArgument='<%# Eval("AktivnostId") %>'
                        Text="Izmeni" CssClass="btn btn-warning btn-sm" />
                    <asp:Button ID="btnObrisi" runat="server" CommandName="Obrisi" CommandArgument='<%# Eval("AktivnostId") %>'
                        Text="Obriši" CssClass="btn btn-danger btn-sm" OnClientClick="return confirm('Da li ste sigurni?');" />
                </ItemTemplate>
            </asp:TemplateField>
        </Columns>
    </asp:GridView>

    <asp:Label ID="lblPoruka" runat="server" ForeColor="Red"></asp:Label>
</asp:Content>
