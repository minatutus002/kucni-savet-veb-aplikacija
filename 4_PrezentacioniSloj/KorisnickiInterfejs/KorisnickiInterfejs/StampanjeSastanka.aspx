<%@ Page Language="C#" AutoEventWireup="true" MasterPageFile="~/StampaZaglavlje.master" CodeBehind="StampanjeSastanka.aspx.cs" Inherits="KorisnickiInterfejs.StampanjeSastanka" %>

<asp:Content ID="Content1" ContentPlaceHolderID="MainContent" runat="server">
    <main class="page-card print-page-card">
        <h2>Izvestaj sastanka</h2>

        <asp:Label ID="lblPoruka" runat="server" ForeColor="Red" CssClass="form-message" EnableViewState="false"></asp:Label>
        <br /><br />

        <asp:Label ID="lblTema" runat="server" Font-Bold="true"></asp:Label>
        <br />
        <asp:Label ID="lblDatumVreme" runat="server"></asp:Label>
        <br />
        <asp:Label ID="lblMesto" runat="server"></asp:Label>
        <br />
        <asp:Label ID="lblOpis" runat="server"></asp:Label>
        <br /><br />

        <asp:Button ID="btnStampaj" runat="server" Text="Stampaj" OnClientClick="window.print(); return false;" CausesValidation="false" />
        <asp:Button ID="btnNazad" runat="server" Text="Nazad" OnClick="BtnNazad_Click" CausesValidation="false" />
        <br /><br />

        <asp:GridView ID="gvIzvestaj" runat="server" AutoGenerateColumns="false" Width="100%"
            EmptyDataText="Nema podataka za izvestaj."
            ShowHeaderWhenEmpty="true">
            <Columns>
                <asp:BoundField DataField="RedniBroj" HeaderText="Redni broj" />
                <asp:BoundField DataField="NazivTacke" HeaderText="Tacka dnevnog reda" />
                <asp:BoundField DataField="OpisTacke" HeaderText="Opis tacke" />
                <asp:BoundField DataField="TekstOdluke" HeaderText="Odluka" />
                <asp:BoundField DataField="DatumDonosenja" HeaderText="Datum donosenja" DataFormatString="{0:dd.MM.yyyy.}" HtmlEncode="false" />
            </Columns>
        </asp:GridView>
    </main>
</asp:Content>
