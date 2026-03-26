<%@ Page Language="C#" AutoEventWireup="true" CodeBehind="Sastanci.aspx.cs" Inherits="KorisnickiInterfejs.Sastanci" EnableEventValidation="false" %>

<!DOCTYPE html>

<html xmlns="http://www.w3.org/1999/xhtml" lang="sr">
<head runat="server">
    <meta charset="utf-8" />
    <meta name="viewport" content="width=device-width, initial-scale=1" />
    <link rel="stylesheet" href="Content/site.css?v=20260324-printlist" />
    <title>Evidencija sastanaka</title>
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
                            <span class="auth-header-pill">Modul: Sastanci</span>
                            <span class="auth-header-pill auth-header-pill-muted">Web aplikacija</span>
                        </div>
                    </div>
                    <main class="page-card admin-work-page">
                        <h2>Evidencija sastanaka</h2>

                        <asp:Label ID="lblPoruka" runat="server" ForeColor="Red" CssClass="form-message" EnableViewState="false"></asp:Label>
                        <asp:ValidationSummary ID="vsSastanci" runat="server" ForeColor="Red" CssClass="validation-list" />
                        <asp:HiddenField ID="hfIDSastanak" runat="server" />

                        <div class="print-only print-list-header">
                            <h3>Lista sastanaka</h3>
                            <p>Štampani pregled evidencije sastanaka kućnog saveta.</p>
                        </div>

                        <div class="admin-work-grid print-list-layout">
                            <section class="admin-form-panel no-print">
                                <div class="form-field">
                                    <asp:Label ID="lblDatumVreme" runat="server" Text="Datum i vreme:"></asp:Label>
                                    <asp:TextBox ID="txtDatumVreme" runat="server" TextMode="DateTimeLocal"></asp:TextBox>
                                    <asp:RequiredFieldValidator ID="rfvDatumVreme" runat="server"
                                        ControlToValidate="txtDatumVreme"
                                        ErrorMessage="Unesite datum i vreme."
                                        ForeColor="Red">
                                    </asp:RequiredFieldValidator>
                                </div>

                                <div class="form-field">
                                    <asp:Label ID="lblMesto" runat="server" Text="Mesto:"></asp:Label>
                                    <asp:TextBox ID="txtMesto" runat="server" MaxLength="100"></asp:TextBox>
                                    <asp:RequiredFieldValidator ID="rfvMesto" runat="server"
                                        ControlToValidate="txtMesto"
                                        ErrorMessage="Unesite mesto."
                                        ForeColor="Red">
                                    </asp:RequiredFieldValidator>
                                </div>

                                <div class="form-field">
                                    <asp:Label ID="lblTema" runat="server" Text="Tema:"></asp:Label>
                                    <asp:TextBox ID="txtTema" runat="server" MaxLength="100"></asp:TextBox>
                                    <asp:RequiredFieldValidator ID="rfvTema" runat="server"
                                        ControlToValidate="txtTema"
                                        ErrorMessage="Unesite temu."
                                        ForeColor="Red">
                                    </asp:RequiredFieldValidator>
                                </div>

                                <div class="form-field">
                                    <asp:Label ID="lblOpis" runat="server" Text="Opis:"></asp:Label>
                                    <asp:TextBox ID="txtOpis" runat="server" TextMode="MultiLine" Rows="3" MaxLength="200"></asp:TextBox>
                                </div>

                                <div class="status-chip-row">
                                    <span class="status-chip-caption">Status sastanka</span>
                                    <asp:Label ID="lblStatusSastanka" runat="server" CssClass="status-chip status-chip-neutral" Text="Nije izabran"></asp:Label>
                                </div>

                                <div class="admin-action-row">
                                    <asp:Button ID="btnDodaj" runat="server" Text="Dodaj sastanak" OnClick="BtnDodaj_Click" />
                                    <asp:Button ID="btnIzmeni" runat="server" Text="Izmeni selektovani sastanak" OnClick="BtnIzmeni_Click" />
                                    <asp:Button ID="btnObrisi" runat="server" Text="Obriši selektovani sastanak" OnClick="BtnObrisi_Click" CausesValidation="false" />
                                    <asp:Button ID="btnOtkazi" runat="server" Text="Otkaži sastanak" OnClick="BtnOtkazi_Click" CausesValidation="false" />
                                    <asp:Button ID="btnOcisti" runat="server" Text="Očisti polja" OnClick="BtnOcisti_Click" CausesValidation="false" />
                                </div>

                                <div class="form-field form-filter">
                                    <asp:Label ID="lblFilterTekst" runat="server" Text="Filter (tema/mesto/opis):"></asp:Label>
                                    <asp:TextBox ID="txtFilter" runat="server"></asp:TextBox>
                                </div>

                                <div class="form-field">
                                    <asp:Label ID="lblDatumOd" runat="server" Text="Datum od:"></asp:Label>
                                    <asp:TextBox ID="txtDatumOd" runat="server" TextMode="Date"></asp:TextBox>
                                </div>

                                <div class="form-field">
                                    <asp:Label ID="lblDatumDo" runat="server" Text="Datum do:"></asp:Label>
                                    <asp:TextBox ID="txtDatumDo" runat="server" TextMode="Date"></asp:TextBox>
                                </div>

                                <div class="admin-filter-row admin-filter-row-wide">
                                    <asp:Button ID="btnFiltriraj" runat="server" Text="Filtriraj" OnClick="BtnFiltriraj_Click" CausesValidation="false" />
                                    <asp:Button ID="btnPrikaziSve" runat="server" Text="Prikaži sve" OnClick="BtnPrikaziSve_Click" CausesValidation="false" />
                                    <asp:Button ID="btnStampajListu" runat="server" Text="Štampaj listu" OnClientClick="window.print(); return false;" CausesValidation="false" />
                                    <asp:Button ID="btnStampajSastanak" runat="server" Text="Štampaj izveštaj" OnClick="BtnStampajSastanak_Click" CausesValidation="false" />
                                </div>
                            </section>

                            <section class="admin-table-panel print-table-panel">
                                <div class="table-scroll">
                                    <asp:GridView ID="gvSastanci" runat="server" AutoGenerateColumns="false" DataKeyNames="IDSastanak" Width="100%"
                                        EmptyDataText="Nema sastanaka za prikaz."
                                        ShowHeaderWhenEmpty="true"
                                        OnSelectedIndexChanged="GvSastanci_SelectedIndexChanged"
                                        OnRowDataBound="GvSastanci_RowDataBound">
                                        <Columns>
                                            <asp:BoundField DataField="DatumVreme" HeaderText="Datum i vreme" DataFormatString="{0:dd.MM.yyyy. HH:mm}" HtmlEncode="false" />
                                            <asp:BoundField DataField="Mesto" HeaderText="Mesto" />
                                            <asp:BoundField DataField="Tema" HeaderText="Tema" />
                                            <asp:BoundField DataField="Opis" HeaderText="Opis" />
                                            <asp:BoundField DataField="BrojTacakaDnevnogReda" HeaderText="Broj tačaka" />
                                            <asp:BoundField DataField="BrojOdluka" HeaderText="Broj odluka" />
                                            <asp:BoundField DataField="BrojGlasova" HeaderText="Broj glasova" />
                                            <asp:BoundField DataField="StatusSastanka" HeaderText="Status" />
                                        </Columns>
                                        <SelectedRowStyle BackColor="LightBlue" Font-Bold="true" />
                                    </asp:GridView>
                                </div>
                            </section>
                        </div>

                        <section class="detail-card detail-card-spaced no-print">
                            <div class="detail-card-header">
                                <div>
                                    <h3>Prisustvo za selektovani sastanak</h3>
                                    <asp:Label ID="lblPrisustvoInfo" runat="server" CssClass="detail-help"></asp:Label>
                                </div>
                            </div>

                            <div class="attendance-grid">
                                <div class="form-field">
                                    <asp:Label ID="lblKorisnikPrisustvo" runat="server" Text="Stanar za evidenciju:"></asp:Label>
                                    <asp:DropDownList ID="ddlKorisnikPrisustvo" runat="server"></asp:DropDownList>
                                </div>

                                <div class="form-field checkbox-field">
                                    <asp:CheckBox ID="chkPrisutan" runat="server" Text="Prisutan" />
                                </div>

                                <div class="form-field inline-button-field">
                                    <asp:Button ID="btnSacuvajPrisustvo" runat="server" Text="Sačuvaj prisustvo" OnClick="BtnSacuvajPrisustvo_Click" CausesValidation="false" />
                                </div>
                            </div>

                            <div class="table-scroll detail-table-scroll">
                                <asp:GridView ID="gvPrisustva" runat="server" AutoGenerateColumns="false" Width="100%"
                                    EmptyDataText="Nema evidentiranih prisustava za prikaz."
                                    ShowHeaderWhenEmpty="true">
                                    <Columns>
                                        <asp:BoundField DataField="DatumEvidencije" HeaderText="Evidentirano" DataFormatString="{0:dd.MM.yyyy. HH:mm}" HtmlEncode="false" />
                                        <asp:BoundField DataField="KorisnikPrikaz" HeaderText="Stanar" />
                                        <asp:BoundField DataField="PrisutanTekst" HeaderText="Prisustvo" />
                                    </Columns>
                                </asp:GridView>
                            </div>
                        </section>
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

