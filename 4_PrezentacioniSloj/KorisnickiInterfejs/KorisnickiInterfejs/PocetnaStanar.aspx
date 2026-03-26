<%@ Page Language="C#" AutoEventWireup="true" CodeBehind="PocetnaStanar.aspx.cs" Inherits="KorisnickiInterfejs.PocetnaStanar" %>

<!DOCTYPE html>

<html xmlns="http://www.w3.org/1999/xhtml" lang="sr">
<head runat="server">
    <meta charset="utf-8" />
    <meta name="viewport" content="width=device-width, initial-scale=1" />
    <link rel="stylesheet" href="Content/site.css?v=20260324-final" />
    <title>Početna stranica stanara</title>
</head>
<body class="app-body user-home-body">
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
                            <span class="auth-header-pill">Modul: Stanar</span>
                            <span class="auth-header-pill auth-header-pill-muted">Web aplikacija</span>
                        </div>
                    </div>
                    <main class="page-card user-dashboard">
                        <h2>Početna stranica stanara</h2>
                        <p class="lead">
                            <asp:Label ID="lblStanar" runat="server"></asp:Label>
                        </p>

                        <div class="nav-grid">
                            <asp:HyperLink ID="hlPregledSastanaka" runat="server" NavigateUrl="~/PregledSastankaStanar.aspx" CssClass="nav-card">
                                <span class="nav-title">Pregled sastanaka</span>
                            </asp:HyperLink>

                            <asp:HyperLink ID="hlGlasanje" runat="server" NavigateUrl="~/Glasanje.aspx" CssClass="nav-card">
                                <span class="nav-title">Glasanje o odlukama</span>
                            </asp:HyperLink>

                            <asp:HyperLink ID="hlOdjava" runat="server" NavigateUrl="~/Odjava.aspx" CssClass="nav-card nav-card-exit">
                                <span class="nav-title">Odjava</span>
                            </asp:HyperLink>
                        </div>

                        <section class="dashboard-panel dashboard-panel-spaced">
                            <div class="dashboard-panel-header">
                                <h3>Vaša obaveštenja</h3>
                            </div>
                            <asp:Label ID="lblPraznaStanarObavestenja" runat="server" CssClass="dashboard-empty"></asp:Label>
                            <asp:Repeater ID="rptStanarObavestenja" runat="server">
                                <ItemTemplate>
                                    <div class='dashboard-note dashboard-note-<%# Eval("Tip") %>'>
                                        <strong><%# Eval("Naslov") %></strong>
                                        <span><%# Eval("Opis") %></span>
                                    </div>
                                </ItemTemplate>
                            </asp:Repeater>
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

