<%@ Page Language="C#" AutoEventWireup="true" CodeBehind="Odjava.aspx.cs" Inherits="KorisnickiInterfejs.Odjava" %>

<!DOCTYPE html>

<html xmlns="http://www.w3.org/1999/xhtml" lang="sr">
<head runat="server">
    <meta charset="utf-8" />
    <meta name="viewport" content="width=device-width, initial-scale=1" />
    <link rel="stylesheet" href="Content/site.css?v=20260324-final" />
    <title>Odjava</title>
</head>
<body class="app-body">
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
                    <span class="auth-header-pill">Modul: Odjava</span>
                    <span class="auth-header-pill auth-header-pill-muted">Web aplikacija</span>
                </div>
            </div>
            <main class="page-card">
                <h2>Odjava sa sistema</h2>
                <asp:Label ID="lblPoruka" runat="server" Text="Odjavljujem vas, sačekajte..."></asp:Label>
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







