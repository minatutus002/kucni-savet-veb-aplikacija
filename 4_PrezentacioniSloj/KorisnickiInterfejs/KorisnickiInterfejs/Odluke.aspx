<%@ Page Language="C#" AutoEventWireup="true" CodeBehind="Odluke.aspx.cs" Inherits="KorisnickiInterfejs.Odluke" EnableEventValidation="false" %>

<!DOCTYPE html>
<html xmlns="http://www.w3.org/1999/xhtml" lang="sr">
<head runat="server">
    <meta charset="utf-8" />
    <meta name="viewport" content="width=device-width, initial-scale=1" />
    <link rel="stylesheet" href="Content/site.css?v=20260324-final" />
    <title>Evidencija odluka</title>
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
                            <span class="auth-header-pill">Modul: Odluke</span>
                            <span class="auth-header-pill auth-header-pill-muted">Web aplikacija</span>
                        </div>
                    </div>
                    <main class="page-card admin-work-page">
                        <h2>Evidencija odluka</h2>

                        <asp:Label ID="lblPoruka" runat="server" ForeColor="Red" CssClass="form-message" EnableViewState="false"></asp:Label>
                        <asp:ValidationSummary ID="vsOdluke" runat="server" ForeColor="Red" CssClass="validation-list" />
                        <asp:HiddenField ID="hfIDOdluka" runat="server" />

                        <div class="admin-work-grid">
                            <section class="admin-form-panel">
                                <div class="form-field">
                                    <asp:Label ID="lblTacka" runat="server" Text="Tačka dnevnog reda:"></asp:Label>
                                    <asp:DropDownList ID="ddlTacka" runat="server" AutoPostBack="true" OnSelectedIndexChanged="DdlTacka_SelectedIndexChanged"></asp:DropDownList>
                                    <asp:RequiredFieldValidator ID="rfvTacka" runat="server"
                                        ControlToValidate="ddlTacka"
                                        InitialValue=""
                                        ErrorMessage="Izaberite tačku dnevnog reda."
                                        ForeColor="Red">
                                    </asp:RequiredFieldValidator>
                                </div>

                                <div class="form-field">
                                    <asp:Label ID="lblDatum" runat="server" Text="Datum donošenja:"></asp:Label>
                                    <asp:TextBox ID="txtDatum" runat="server" TextMode="Date"></asp:TextBox>
                                    <asp:RequiredFieldValidator ID="rfvDatum" runat="server"
                                        ControlToValidate="txtDatum"
                                        ErrorMessage="Unesite datum."
                                        ForeColor="Red">
                                    </asp:RequiredFieldValidator>
                                </div>

                                <div class="form-field">
                                    <asp:Label ID="lblTekstOdluke" runat="server" Text="Tekst odluke:"></asp:Label>
                                    <asp:TextBox ID="txtTekstOdluke" runat="server" TextMode="MultiLine" Rows="4" MaxLength="300"></asp:TextBox>
                                    <asp:RequiredFieldValidator ID="rfvTekstOdluke" runat="server"
                                        ControlToValidate="txtTekstOdluke"
                                        ErrorMessage="Unesite tekst odluke."
                                        ForeColor="Red">
                                    </asp:RequiredFieldValidator>
                                </div>

                                <div class="status-chip-row">
                                    <span class="status-chip-caption">Status odluke</span>
                                    <asp:Label ID="lblStatusOdluke" runat="server" CssClass="status-chip status-chip-neutral" Text="Nije izabrana"></asp:Label>
                                </div>

                                <div class="admin-action-row">
                                    <asp:Button ID="btnDodaj" runat="server" Text="Dodaj odluku" OnClick="BtnDodaj_Click" />
                                    <asp:Button ID="btnIzmeni" runat="server" Text="Izmeni selektovanu odluku" OnClick="BtnIzmeni_Click" />
                                    <asp:Button ID="btnObrisi" runat="server" Text="Obriši selektovanu odluku" OnClick="BtnObrisi_Click" CausesValidation="false" />
                                    <asp:Button ID="btnOcisti" runat="server" Text="Očisti polja" OnClick="BtnOcisti_Click" CausesValidation="false" />
                                </div>

                                <div class="admin-filter-row">
                                    <asp:Button ID="btnStampaj" runat="server" Text="Štampaj" OnClientClick="window.print(); return false;" CausesValidation="false" />
                                </div>
                            </section>

                            <section class="admin-table-panel">
                                <div class="table-scroll">
                                    <asp:GridView ID="gvOdluke" runat="server" AutoGenerateColumns="false" DataKeyNames="IDOdluka" Width="100%"
                                        EmptyDataText="Nema odluka za prikaz."
                                        ShowHeaderWhenEmpty="true"
                                        OnSelectedIndexChanged="GvOdluke_SelectedIndexChanged"
                                        OnRowDataBound="GvOdluke_RowDataBound">
                                        <Columns>
                                            <asp:BoundField DataField="DatumDonosenja" HeaderText="Datum donošenja" DataFormatString="{0:dd.MM.yyyy.}" HtmlEncode="false" />
                                            <asp:BoundField DataField="TemaSastanka" HeaderText="Sastanak" />
                                            <asp:BoundField DataField="TekstOdluke" HeaderText="Tekst odluke" />
                                            <asp:BoundField DataField="StatusOdluke" HeaderText="Status" />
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

