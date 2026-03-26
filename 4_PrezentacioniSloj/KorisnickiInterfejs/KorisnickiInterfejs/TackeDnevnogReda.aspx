<%@ Page Language="C#" AutoEventWireup="true" CodeBehind="TackeDnevnogReda.aspx.cs" Inherits="KorisnickiInterfejs.TackeDnevnogReda"  EnableEventValidation="false" %>

<!DOCTYPE html>
<html xmlns="http://www.w3.org/1999/xhtml" lang="sr">
<head runat="server">
    <meta charset="utf-8" />
    <meta name="viewport" content="width=device-width, initial-scale=1" />
    <link rel="stylesheet" href="Content/site.css?v=20260324-final" />
    <title>Evidencija tačaka dnevnog reda</title>
</head>
<body class="app-body admin-work-body">
    <form id="form1" runat="server">
        <asp:ScriptManager ID="sm1" runat="server" />
        <asp:UpdatePanel ID="upMain" runat="server">
            <ContentTemplate>
        <div class="app-shell">
            <div class="app-header auth-hero">
                <div class="brand auth-brand">
                    <div class="brand-mark auth-brand-mark">
                        <span class="auth-brand-mark-text">KS</span>
                    </div>
                    <div class="auth-brand-copy">
                        <span class="brand-kicker">Stambena zajednica</span>
                        <h1>Kućni savet</h1>
                        <p>Evidencija sastanaka, odluka i glasanja stanara</p>
                    </div>
                </div>
                <div class="auth-header-meta">
                    <span class="auth-header-pill">Modul: Dnevni red</span>
                    <span class="auth-header-pill auth-header-pill-muted">Web aplikacija</span>
                </div>
            </div>
            <main class="page-card admin-work-page">
                <h2>Evidencija tačaka dnevnog reda</h2>

                <asp:Label ID="lblPoruka" runat="server" ForeColor="Red" CssClass="form-message" EnableViewState="false"></asp:Label>
                <asp:ValidationSummary ID="vsTacke" runat="server" ForeColor="Red" CssClass="validation-list" />

                <asp:HiddenField ID="hfIDTacka" runat="server" />
                <asp:HiddenField ID="hfRedniBroj" runat="server" />

                <div class="admin-work-grid">
                    <section class="admin-form-panel">
                        <div class="form-field">
                            <asp:Label ID="lblSastanak" runat="server" Text="Sastanak:"></asp:Label>
                            <asp:DropDownList ID="ddlSastanak" runat="server"
                                AutoPostBack="true"
                                OnSelectedIndexChanged="DdlSastanak_SelectedIndexChanged">
                            </asp:DropDownList>
                        </div>

                        <div class="form-field">
                            <asp:Label ID="lblRedniBroj" runat="server" Text="Redni broj:"></asp:Label>
                            <asp:TextBox ID="txtRedniBroj" runat="server" ReadOnly="true"></asp:TextBox>
                        </div>

                        <div class="form-field">
                            <asp:Label ID="lblNaziv" runat="server" Text="Naziv tačke:"></asp:Label>
                            <asp:TextBox ID="txtNaziv" runat="server" MaxLength="100"></asp:TextBox>
                            <asp:RequiredFieldValidator ID="rfvNaziv" runat="server"
                                ControlToValidate="txtNaziv"
                                ErrorMessage="Unesite naziv tačke."
                                ForeColor="Red">
                            </asp:RequiredFieldValidator>
                        </div>

                        <div class="form-field">
                            <asp:Label ID="lblOpis" runat="server" Text="Opis:"></asp:Label>
                            <asp:TextBox ID="txtOpis" runat="server" TextMode="MultiLine" Rows="3" MaxLength="200"></asp:TextBox>
                        </div>

                        <div class="admin-action-row">
                            <asp:Button ID="btnDodaj" runat="server" Text="Dodaj tačku" OnClick="BtnDodaj_Click" />
                            <asp:Button ID="btnIzmeni" runat="server" Text="Izmeni selektovanu tačku" OnClick="BtnIzmeni_Click" />
                            <asp:Button ID="btnObrisi" runat="server" Text="Obriši selektovanu tačku" OnClick="BtnObrisi_Click" CausesValidation="false" />
                            <asp:Button ID="btnOcisti" runat="server" Text="Očisti polja" OnClick="BtnOcisti_Click" CausesValidation="false" />
                        </div>

                        <div class="admin-filter-row">
                            <asp:Button ID="btnStampaj" runat="server" Text="Štampaj" OnClientClick="window.print(); return false;" CausesValidation="false" />
                        </div>
                    </section>

                    <section class="admin-table-panel">
                        <div class="table-scroll">
                            <asp:GridView ID="gvTacke" runat="server" AutoGenerateColumns="false" DataKeyNames="IDTacka" Width="100%"
                                EmptyDataText="Nema tačaka dnevnog reda za prikaz."
                                ShowHeaderWhenEmpty="true"
                                OnSelectedIndexChanged="GvTacke_SelectedIndexChanged"
                                OnRowDataBound="GvTacke_RowDataBound">
                                <Columns>
                                    <asp:BoundField DataField="RedniBroj" HeaderText="Redni broj" />
                                    <asp:BoundField DataField="Naziv" HeaderText="Naziv" />
                                    <asp:BoundField DataField="Opis" HeaderText="Opis" />
                                </Columns>
                                <SelectedRowStyle BackColor="LightBlue" Font-Bold="true" />
                            </asp:GridView>
                        </div>
                    </section>
                </div>
            </main>
            <footer class="app-footer no-print">
                <strong>Kućni savet</strong>
                <span>Organizacija sastanaka i evidencija odluka stanara</span>
            </footer>
        </div>
    
            </ContentTemplate>
        </asp:UpdatePanel>
    </form>
</body>
</html>









