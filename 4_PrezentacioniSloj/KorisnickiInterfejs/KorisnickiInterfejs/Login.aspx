<%@ Page Language="C#" AutoEventWireup="true" CodeBehind="Login.aspx.cs" Inherits="KorisnickiInterfejs.Login" %>

<!DOCTYPE html>

<html xmlns="http://www.w3.org/1999/xhtml" lang="sr">
<head runat="server">
    <meta charset="utf-8" />
    <meta name="viewport" content="width=device-width, initial-scale=1" />
    <link rel="stylesheet" href="Content/site.css?v=20260324-final" />
    <title>Prijava</title>
    <script type="text/javascript">
        function validirajPrijavuNaKlijentu(sender, args) {
            var korisnickoIme = document.getElementById("<%= txtKorisnickoIme.ClientID %>").value.trim();
            var sifra = document.getElementById("<%= txtSifra.ClientID %>").value;

            if (korisnickoIme.length < 3) {
                sender.errormessage = "Korisničko ime mora imati najmanje 3 karaktera.";
                args.IsValid = false;
                return;
            }

            if (sifra.length < 6) {
                sender.errormessage = "Šifra mora imati najmanje 6 karaktera.";
                args.IsValid = false;
                return;
            }

            args.IsValid = true;
        }
    </script>
</head>
<body class="app-body user-auth-body">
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
                    <span class="auth-header-pill">Modul: Prijava</span>
                    <span class="auth-header-pill auth-header-pill-muted">Web aplikacija</span>
                </div>
            </div>
            <main class="page-card auth-page">
            <h2>Prijava na sistem</h2>

            <asp:Label ID="lblPoruka" runat="server" ForeColor="Red" CssClass="form-message" EnableViewState="false"></asp:Label>
            <asp:ValidationSummary ID="vsLogin" runat="server" ForeColor="Red" CssClass="validation-list" />

            <div class="form-field">
                <asp:Label ID="lblKorisnickoIme" runat="server" Text="Korisničko ime:"></asp:Label>
                <asp:TextBox ID="txtKorisnickoIme" runat="server" MaxLength="30"></asp:TextBox>
                <asp:RequiredFieldValidator ID="rfvKorisnickoIme" runat="server"
                    ControlToValidate="txtKorisnickoIme"
                    ErrorMessage="Unesite korisničko ime."
                    ForeColor="Red">
                </asp:RequiredFieldValidator>
            </div>

            <div class="form-field">
                <asp:Label ID="lblSifra" runat="server" Text="Šifra:"></asp:Label>
                <asp:TextBox ID="txtSifra" runat="server" TextMode="Password" MaxLength="30"></asp:TextBox>
                <asp:RequiredFieldValidator ID="rfvSifra" runat="server"
                    ControlToValidate="txtSifra"
                    ErrorMessage="Unesite šifru."
                    ForeColor="Red">
                </asp:RequiredFieldValidator>
            </div>

            <asp:CustomValidator ID="cvLoginKlijent" runat="server"
                ClientValidationFunction="validirajPrijavuNaKlijentu"
                ErrorMessage="Klijentska validacija prijave nije prošla."
                ForeColor="Red"
                Display="None">
            </asp:CustomValidator>

            <div class="auth-action-row">
                <asp:Button ID="btnPrijava" runat="server" Text="Prijavi se" OnClick="BtnPrijava_Click" />
            </div>
            <div class="auth-secondary-row no-print">
                <a class="auth-secondary-link" href="PregledSastankaStanar.aspx">Javni pregled sastanaka</a>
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






