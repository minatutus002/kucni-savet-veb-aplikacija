<%@ Page Language="C#" AutoEventWireup="true" CodeBehind="PregledSastankaStanar.aspx.cs" Inherits="KorisnickiInterfejs.PregledSastanakaStanar" %>

<!DOCTYPE html>
<html xmlns="http://www.w3.org/1999/xhtml" lang="sr">
<head runat="server">
    <meta charset="utf-8" />
    <meta name="viewport" content="width=device-width, initial-scale=1" />
    <link rel="stylesheet" href="Content/site.css?v=20260324-final" />
    <title>Pregled sastanaka</title>
</head>
<body class="app-body user-work-body">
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
                            <span class="auth-header-pill">Modul: Pregled sastanaka</span>
                            <span class="auth-header-pill auth-header-pill-muted">Web aplikacija</span>
                        </div>
                    </div>
                    <main class="page-card user-work-page">
                        <h2>Pregled sastanaka</h2>
                        <p class="lead">Javni pregled i pretraga sastanaka dostupni su i bez prijave.</p>

                        <asp:Label ID="lblPoruka" runat="server" ForeColor="Red" CssClass="form-message" EnableViewState="false"></asp:Label>

                        <div class="user-work-grid">
                            <section class="user-form-panel">
                                <div class="form-field">
                                    <asp:Label ID="lblFilter" runat="server" Text="Pretraga po temi, mestu ili opisu:"></asp:Label>
                                    <asp:TextBox ID="txtFilter" runat="server" MaxLength="100"></asp:TextBox>
                                </div>

                                <div class="form-field">
                                    <asp:Label ID="lblDatumOd" runat="server" Text="Datum od:"></asp:Label>
                                    <asp:TextBox ID="txtDatumOd" runat="server" TextMode="Date"></asp:TextBox>
                                </div>

                                <div class="form-field">
                                    <asp:Label ID="lblDatumDo" runat="server" Text="Datum do:"></asp:Label>
                                    <asp:TextBox ID="txtDatumDo" runat="server" TextMode="Date"></asp:TextBox>
                                </div>

                                <div class="user-action-row">
                                    <asp:Button ID="btnFiltriraj" runat="server" Text="Filtriraj" OnClick="BtnFiltriraj_Click" />
                                    <asp:Button ID="btnPrikaziSve" runat="server" Text="Prikaži sve" OnClick="BtnPrikaziSve_Click" CausesValidation="false" />
                                    <asp:Button ID="btnStampaj" runat="server" Text="Štampaj" OnClientClick="window.print(); return false;" CausesValidation="false" />
                                </div>
                            </section>

                            <section class="user-table-panel">
                                <div class="table-scroll">
                                    <asp:GridView ID="gvSastanci" runat="server" AutoGenerateColumns="false" Width="100%" ShowHeaderWhenEmpty="true" EmptyDataText="Nema sastanaka za prikaz.">
                                        <Columns>
                                            <asp:BoundField DataField="DatumVreme" HeaderText="Datum i vreme" DataFormatString="{0:dd.MM.yyyy. HH:mm}" HtmlEncode="false" />
                                            <asp:BoundField DataField="Mesto" HeaderText="Mesto" />
                                            <asp:BoundField DataField="Tema" HeaderText="Tema" />
                                            <asp:BoundField DataField="Opis" HeaderText="Opis" />
                                            <asp:BoundField DataField="StatusSastanka" HeaderText="Status" />
                                        </Columns>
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

