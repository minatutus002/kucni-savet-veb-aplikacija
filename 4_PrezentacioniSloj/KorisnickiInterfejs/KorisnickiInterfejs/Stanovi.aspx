<%@ Page Language="C#" AutoEventWireup="true" CodeBehind="Stanovi.aspx.cs" Inherits="KorisnickiInterfejs.Stanovi"  EnableEventValidation="false" %>

<!DOCTYPE html>

<html xmlns="http://www.w3.org/1999/xhtml" lang="sr">
<head runat="server">
    <meta charset="utf-8" />
    <meta name="viewport" content="width=device-width, initial-scale=1" />
    <link rel="stylesheet" href="Content/site.css?v=20260324-final" />
    <title>Evidencija stanova</title>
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
                    <span class="auth-header-pill">Modul: Stanovi</span>
                    <span class="auth-header-pill auth-header-pill-muted">Web aplikacija</span>
                </div>
            </div>
            <main class="page-card admin-work-page">
                <h2>Evidencija stanova</h2>

                <asp:Label ID="lblPoruka" runat="server" ForeColor="Red" CssClass="form-message" EnableViewState="false"></asp:Label>
                <asp:ValidationSummary ID="vsStanovi" runat="server" ForeColor="Red" CssClass="validation-list" />
                <asp:HiddenField ID="hfIDStan" runat="server" />

                <div class="admin-work-grid">
                    <section class="admin-form-panel">
                        <div class="form-field">
                            <asp:Label ID="lblBrojStana" runat="server" Text="Broj stana:"></asp:Label>
                            <asp:TextBox ID="txtBrojStana" runat="server" MaxLength="6"></asp:TextBox>
                            <asp:RequiredFieldValidator ID="rfvBrojStana" runat="server"
                                ControlToValidate="txtBrojStana"
                                ErrorMessage="Unesite broj stana."
                                ForeColor="Red">
                            </asp:RequiredFieldValidator>
                            <asp:RegularExpressionValidator ID="revBrojStana" runat="server"
                                ControlToValidate="txtBrojStana"
                                ValidationExpression="^\d+$"
                                ErrorMessage="Broj stana mora biti broj."
                                ForeColor="Red">
                            </asp:RegularExpressionValidator>
                            <asp:RangeValidator ID="rvBrojStana" runat="server"
                                ControlToValidate="txtBrojStana"
                                MinimumValue="1"
                                MaximumValue="10000"
                                Type="Integer"
                                ErrorMessage="Broj stana mora biti između 1 i 10000."
                                ForeColor="Red">
                            </asp:RangeValidator>
                        </div>

                        <div class="form-field">
                            <asp:Label ID="lblSprat" runat="server" Text="Sprat:"></asp:Label>
                            <asp:TextBox ID="txtSprat" runat="server" MaxLength="3"></asp:TextBox>
                            <asp:RequiredFieldValidator ID="rfvSprat" runat="server"
                                ControlToValidate="txtSprat"
                                ErrorMessage="Unesite sprat."
                                ForeColor="Red">
                            </asp:RequiredFieldValidator>
                            <asp:RegularExpressionValidator ID="revSprat" runat="server"
                                ControlToValidate="txtSprat"
                                ValidationExpression="^\d+$"
                                ErrorMessage="Sprat mora biti broj."
                                ForeColor="Red">
                            </asp:RegularExpressionValidator>
                            <asp:RangeValidator ID="rvSprat" runat="server"
                                ControlToValidate="txtSprat"
                                MinimumValue="0"
                                MaximumValue="100"
                                Type="Integer"
                                ErrorMessage="Sprat mora biti između 0 i 100."
                                ForeColor="Red">
                            </asp:RangeValidator>
                        </div>

                        <div class="admin-action-row">
                            <asp:Button ID="btnDodaj" runat="server" Text="Dodaj stan" OnClick="BtnDodaj_Click" />
                            <asp:Button ID="btnIzmeni" runat="server" Text="Izmeni selektovani stan" OnClick="BtnIzmeni_Click" />
                            <asp:Button ID="btnObrisi" runat="server" Text="Obriši selektovani stan" OnClick="BtnObrisi_Click" CausesValidation="false" />
                            <asp:Button ID="btnOcisti" runat="server" Text="Očisti polja" OnClick="BtnOcisti_Click" CausesValidation="false" />
                        </div>

                        <div class="form-field form-filter">
                            <asp:Label ID="lblFilter" runat="server" Text="Filter (broj/sprat):"></asp:Label>
                            <asp:TextBox ID="txtFilter" runat="server"></asp:TextBox>
                        </div>

                        <div class="admin-filter-row">
                            <asp:Button ID="btnFiltriraj" runat="server" Text="Filtriraj" OnClick="BtnFiltriraj_Click" CausesValidation="false" />
                            <asp:Button ID="btnPrikaziSve" runat="server" Text="Prikaži sve" OnClick="BtnPrikaziSve_Click" CausesValidation="false" />
                            <asp:Button ID="btnStampaj" runat="server" Text="Štampaj" OnClientClick="window.print(); return false;" CausesValidation="false" />
                        </div>
                    </section>

                    <section class="admin-table-panel">
                        <div class="table-scroll">
                            <asp:GridView ID="gvStanovi" runat="server" AutoGenerateColumns="false" DataKeyNames="IDStan" Width="100%"
                                EmptyDataText="Nema stanova za prikaz."
                                ShowHeaderWhenEmpty="true"
                                OnSelectedIndexChanged="GvStanovi_SelectedIndexChanged"
                                OnRowDataBound="GvStanovi_RowDataBound">
                                <Columns>
                                    <asp:BoundField DataField="BrojStana" HeaderText="Broj stana" />
                                    <asp:BoundField DataField="Sprat" HeaderText="Sprat" />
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









