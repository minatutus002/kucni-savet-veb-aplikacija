<%@ Page Language="C#" AutoEventWireup="true" CodeBehind="Glasanje.aspx.cs" Inherits="KorisnickiInterfejs.Glasanje" %>

<!DOCTYPE html>
<html xmlns="http://www.w3.org/1999/xhtml" lang="sr">
<head runat="server">
    <meta charset="utf-8" />
    <meta name="viewport" content="width=device-width, initial-scale=1" />
    <link rel="stylesheet" href="Content/site.css?v=20260324-final" />
    <title>Glasanje</title>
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
                            <span class="auth-header-pill">Modul: Glasanje</span>
                            <span class="auth-header-pill auth-header-pill-muted">Web aplikacija</span>
                        </div>
                    </div>
                    <main class="page-card user-work-page user-vote-page">
                        <h2>Glasanje o odlukama</h2>

                        <asp:HiddenField ID="hfIDGlas" runat="server" />

                        <div class="user-form-panel vote-form-panel no-print">
                        <asp:Label ID="lblPoruka" runat="server" ForeColor="Red" CssClass="form-message" EnableViewState="false"></asp:Label>
                            <asp:ValidationSummary ID="vsGlasanje" runat="server" ForeColor="Red" CssClass="validation-list" />

                            <div class="form-field">
                                <asp:Label ID="lblOdluka" runat="server" Text="Odluka:"></asp:Label>
                                <asp:DropDownList ID="ddlOdluka" runat="server" AutoPostBack="true" OnSelectedIndexChanged="DdlOdluka_SelectedIndexChanged"></asp:DropDownList>
                                <asp:RequiredFieldValidator ID="rfvOdluka" runat="server"
                                    ControlToValidate="ddlOdluka"
                                    InitialValue=""
                                    ErrorMessage="Izaberite odluku."
                                    ForeColor="Red">
                                </asp:RequiredFieldValidator>
                            </div>

                            <div class="form-field">
                                <asp:Label ID="lblTipGlasa" runat="server" Text="Vaš glas:"></asp:Label>
                                <asp:DropDownList ID="ddlTipGlasa" runat="server"></asp:DropDownList>
                            </div>

                            <asp:Label ID="lblMojGlas" runat="server" CssClass="vote-note"></asp:Label>
                            <asp:Label ID="lblNapomenaGlasanja" runat="server" CssClass="vote-lock-note"></asp:Label>

                            <div class="user-action-row">
                                <asp:Button ID="btnGlasaj" runat="server" Text="Glasaj" OnClick="BtnGlasaj_Click" />
                                <asp:Button ID="btnStampaj" runat="server" Text="Štampaj" OnClientClick="window.print(); return false;" CausesValidation="false" />
                            </div>
                        </div>

                        <div class="print-report print-only">
                            <div class="print-header">
                                <div class="print-title">Izveštaj o glasanju</div>
                                <div class="print-meta">
                                    <div><span class="meta-label">Odluka:</span> <asp:Label ID="lblOdlukaStampa" runat="server"></asp:Label></div>
                                    <div><span class="meta-label">Datum izveštaja:</span> <asp:Label ID="lblDatumStampanja" runat="server"></asp:Label></div>
                                </div>
                            </div>
                        </div>

                        <div class="summary-grid">
                            <div class="summary-card">
                                <div class="summary-title">ZA</div>
                                <asp:Label ID="lblZa" runat="server" CssClass="summary-value"></asp:Label>
                                <asp:Label ID="lblZaPct" runat="server" CssClass="summary-meta"></asp:Label>
                            </div>
                            <div class="summary-card">
                                <div class="summary-title">PROTIV</div>
                                <asp:Label ID="lblProtiv" runat="server" CssClass="summary-value"></asp:Label>
                                <asp:Label ID="lblProtivPct" runat="server" CssClass="summary-meta"></asp:Label>
                            </div>
                            <div class="summary-card">
                                <div class="summary-title">UZDRŽAN</div>
                                <asp:Label ID="lblUzdrzan" runat="server" CssClass="summary-value"></asp:Label>
                                <asp:Label ID="lblUzdrzanPct" runat="server" CssClass="summary-meta"></asp:Label>
                            </div>
                        </div>

                        <div class="status-bar">
                            <div class="status-item">
                                <div class="status-label">Broj glasova</div>
                                <asp:Label ID="lblBrojGlasova" runat="server" CssClass="status-value"></asp:Label>
                            </div>
                            <div class="status-item">
                                <div class="status-label">Minimalni broj glasova</div>
                                <asp:Label ID="lblMinimalniBrojGlasova" runat="server" CssClass="status-value"></asp:Label>
                            </div>
                            <div class="status-item">
                                <div class="status-label">Status</div>
                                <asp:Label ID="lblStatus" runat="server" CssClass="status-value"></asp:Label>
                            </div>
                        </div>
                        <div class="print-conclusion print-only">
                            <asp:Label ID="lblZakljucak" runat="server"></asp:Label>
                        </div>
                        <div class="user-table-panel vote-table-panel">
                            <div class="table-scroll">
                                <asp:GridView ID="gvGlasovi" runat="server" AutoGenerateColumns="false" DataKeyNames="IDGlas" Width="100%"
                                    EmptyDataText="Nema glasova za prikaz."
                                    ShowHeaderWhenEmpty="true">
                                    <Columns>
                                        <asp:TemplateField HeaderText="Rb.">
                                            <ItemTemplate>
                                                <%# Container.DataItemIndex + 1 %>
                                            </ItemTemplate>
                                        </asp:TemplateField>
                                        <asp:BoundField DataField="TipGlasa" HeaderText="Tip glasa" />
                                        <asp:BoundField DataField="DatumGlasanja" HeaderText="Datum glasanja" DataFormatString="{0:dd.MM.yyyy. HH:mm}" HtmlEncode="false" />
                                        <asp:BoundField DataField="KorisnikPrikaz" HeaderText="Korisnik" />
                                    </Columns>
                                </asp:GridView>
                            </div>
                        </div>
                        <div class="print-footer print-only">
                            <span>Datum štampe: </span><asp:Label ID="lblDatumStampanjaFooter" runat="server"></asp:Label>
                            <span class="page-count">Strana <span class="page-number"></span></span>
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

