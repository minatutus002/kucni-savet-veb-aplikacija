<%@ Page Language="C#" AutoEventWireup="true" CodeBehind="Korisnici.aspx.cs" Inherits="KorisnickiInterfejs.Korisnici"  EnableEventValidation="false" %>

<!DOCTYPE html>

<html xmlns="http://www.w3.org/1999/xhtml" lang="sr">
<head runat="server">
    <meta charset="utf-8" />
    <meta name="viewport" content="width=device-width, initial-scale=1" />
    <link rel="stylesheet" href="Content/site.css?v=20260324-final" />
    <title>Evidencija korisnika</title>
    <script type="text/javascript">
        function validirajKorisnikaNaKlijentu(sender, args) {
            var ime = document.getElementById("<%= txtIme.ClientID %>").value.trim();
            var prezime = document.getElementById("<%= txtPrezime.ClientID %>").value.trim();
            var korisnickoIme = document.getElementById("<%= txtKorisnickoIme.ClientID %>").value.trim();
            var sifra = document.getElementById("<%= txtSifra.ClientID %>").value;

            if (ime.length > 0 && ime.length < 2) {
                sender.errormessage = "Ime mora imati najmanje 2 karaktera.";
                args.IsValid = false;
                return;
            }

            if (prezime.length > 0 && prezime.length < 2) {
                sender.errormessage = "Prezime mora imati najmanje 2 karaktera.";
                args.IsValid = false;
                return;
            }

            if (korisnickoIme.length > 0 && sifra.length > 0 && korisnickoIme.toLowerCase() === sifra.toLowerCase()) {
                sender.errormessage = "Šifra ne sme biti ista kao korisničko ime.";
                args.IsValid = false;
                return;
            }

            args.IsValid = true;
        }
    </script>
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
                    <span class="auth-header-pill">Modul: Korisnici</span>
                    <span class="auth-header-pill auth-header-pill-muted">Web aplikacija</span>
                </div>
            </div>
            <main class="page-card admin-work-page">
                <h2>Evidencija korisnika</h2>

                <asp:Label ID="lblPoruka" runat="server" ForeColor="Red" CssClass="form-message" EnableViewState="false"></asp:Label>
                <asp:ValidationSummary ID="vsKorisnici" runat="server" ForeColor="Red" CssClass="validation-list" />
                <asp:HiddenField ID="hfIDKorisnik" runat="server" />

                <div class="admin-work-grid">
                    <section class="admin-form-panel">
                        <div class="form-field">
                            <asp:Label ID="lblIme" runat="server" Text="Ime:"></asp:Label>
                            <asp:TextBox ID="txtIme" runat="server" MaxLength="30"></asp:TextBox>
                            <asp:RequiredFieldValidator ID="rfvIme" runat="server" ControlToValidate="txtIme" ErrorMessage="Unesite ime." ForeColor="Red"></asp:RequiredFieldValidator>
                        </div>

                        <div class="form-field">
                            <asp:Label ID="lblPrezime" runat="server" Text="Prezime:"></asp:Label>
                            <asp:TextBox ID="txtPrezime" runat="server" MaxLength="40"></asp:TextBox>
                            <asp:RequiredFieldValidator ID="rfvPrezime" runat="server" ControlToValidate="txtPrezime" ErrorMessage="Unesite prezime." ForeColor="Red"></asp:RequiredFieldValidator>
                        </div>

                        <div class="form-field">
                            <asp:Label ID="lblKorisnickoIme" runat="server" Text="Korisničko ime:"></asp:Label>
                            <asp:TextBox ID="txtKorisnickoIme" runat="server" MaxLength="30"></asp:TextBox>
                            <asp:RequiredFieldValidator ID="rfvKorisnickoIme" runat="server" ControlToValidate="txtKorisnickoIme" ErrorMessage="Unesite korisničko ime." ForeColor="Red"></asp:RequiredFieldValidator>
                            <asp:RegularExpressionValidator ID="revKorisnickoIme" runat="server" ControlToValidate="txtKorisnickoIme" ValidationExpression="^[a-zA-Z0-9_.-]{3,30}$" ErrorMessage="Korisničko ime može sadržati slova, brojeve i ._-" ForeColor="Red"></asp:RegularExpressionValidator>
                        </div>

                        <div class="form-field">
                            <asp:Label ID="lblSifra" runat="server" Text="Šifra:"></asp:Label>
                            <asp:TextBox ID="txtSifra" runat="server" MaxLength="30" TextMode="Password"></asp:TextBox>
                            <asp:RequiredFieldValidator ID="rfvSifra" runat="server" ControlToValidate="txtSifra" ErrorMessage="Unesite šifru." ForeColor="Red"></asp:RequiredFieldValidator>
                            <asp:RegularExpressionValidator ID="revSifra" runat="server" ControlToValidate="txtSifra" ValidationExpression="^.{6,30}$" ErrorMessage="Šifra mora imati najmanje 6 karaktera." ForeColor="Red"></asp:RegularExpressionValidator>
                        </div>

                        <div class="form-field">
                            <asp:Label ID="lblTelefon" runat="server" Text="Telefon:"></asp:Label>
                            <asp:TextBox ID="txtTelefon" runat="server" MaxLength="20"></asp:TextBox>
                            <asp:RequiredFieldValidator ID="rfvTelefon" runat="server" ControlToValidate="txtTelefon" ErrorMessage="Unesite telefon." ForeColor="Red"></asp:RequiredFieldValidator>
                            <asp:RegularExpressionValidator ID="revTelefon" runat="server" ControlToValidate="txtTelefon" ValidationExpression="^[0-9+\-\s/]{6,20}$" ErrorMessage="Telefon nije u ispravnom formatu." ForeColor="Red"></asp:RegularExpressionValidator>
                        </div>

                        <div class="form-field">
                            <asp:Label ID="lblEmail" runat="server" Text="Email:"></asp:Label>
                            <asp:TextBox ID="txtEmail" runat="server" MaxLength="50"></asp:TextBox>
                            <asp:RequiredFieldValidator ID="rfvEmail" runat="server" ControlToValidate="txtEmail" ErrorMessage="Unesite email." ForeColor="Red"></asp:RequiredFieldValidator>
                            <asp:RegularExpressionValidator ID="revEmail" runat="server" ControlToValidate="txtEmail" ValidationExpression="^[^@\s]+@[^@\s]+\.[^@\s]+$" ErrorMessage="Email nije u ispravnom formatu." ForeColor="Red"></asp:RegularExpressionValidator>
                        </div>

                        <div class="form-field">
                            <asp:Label ID="lblUloga" runat="server" Text="Uloga:"></asp:Label>
                            <asp:DropDownList ID="ddlUloga" runat="server"></asp:DropDownList>
                        </div>

                        <div class="form-field">
                            <asp:Label ID="lblStan" runat="server" Text="Stan:"></asp:Label>
                            <asp:DropDownList ID="ddlStan" runat="server"></asp:DropDownList>
                            <asp:RequiredFieldValidator ID="rfvStan" runat="server" ControlToValidate="ddlStan" InitialValue="" ErrorMessage="Izaberite stan." ForeColor="Red"></asp:RequiredFieldValidator>
                        </div>

                        <asp:CustomValidator ID="cvKorisnikKlijent" runat="server"
                            ClientValidationFunction="validirajKorisnikaNaKlijentu"
                            ErrorMessage="Klijentska validacija korisnika nije prošla."
                            ForeColor="Red"
                            Display="None">
                        </asp:CustomValidator>

                        <div class="admin-action-row">
                            <asp:Button ID="btnDodaj" runat="server" Text="Dodaj korisnika" OnClick="BtnDodaj_Click" />
                            <asp:Button ID="btnIzmeni" runat="server" Text="Izmeni selektovanog korisnika" OnClick="BtnIzmeni_Click" />
                            <asp:Button ID="btnObrisi" runat="server" Text="Obriši selektovanog korisnika" OnClick="BtnObrisi_Click" CausesValidation="false" />
                            <asp:Button ID="btnOcisti" runat="server" Text="Očisti polja" OnClick="BtnOcisti_Click" CausesValidation="false" />
                        </div>

                        <div class="form-field form-filter">
                            <asp:Label ID="lblFilter" runat="server" Text="Filter (ime, prezime, korisničko ime):"></asp:Label>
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
                            <asp:GridView ID="gvKorisnici" runat="server" AutoGenerateColumns="false" DataKeyNames="IDKorisnik" Width="100%"
                                EmptyDataText="Nema korisnika za prikaz."
                                ShowHeaderWhenEmpty="true"
                                OnSelectedIndexChanged="GvKorisnici_SelectedIndexChanged"
                                OnRowDataBound="GvKorisnici_RowDataBound">
                                <Columns>
                                    <asp:BoundField DataField="Ime" HeaderText="Ime" />
                                    <asp:BoundField DataField="Prezime" HeaderText="Prezime" />
                                    <asp:BoundField DataField="KorisnickoIme" HeaderText="Korisničko ime" />
                                    <asp:BoundField DataField="Telefon" HeaderText="Telefon" />
                                    <asp:BoundField DataField="Email" HeaderText="Email" />
                                    <asp:BoundField DataField="Uloga" HeaderText="Uloga" />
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









