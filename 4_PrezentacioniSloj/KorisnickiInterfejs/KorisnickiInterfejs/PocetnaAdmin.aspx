<%@ Page Language="C#" AutoEventWireup="true" CodeBehind="PocetnaAdmin.aspx.cs" Inherits="KorisnickiInterfejs.PocetnaAdmin" %>

<!DOCTYPE html>

<html xmlns="http://www.w3.org/1999/xhtml" lang="sr">
<head runat="server">
    <meta charset="utf-8" />
    <meta name="viewport" content="width=device-width, initial-scale=1" />
    <link rel="stylesheet" href="Content/site.css?v=20260324-final" />
    <style>
        body.admin-home-body .app-shell {
            margin: 18px auto 26px !important;
        }

        body.admin-home-body .app-header {
            width: 100% !important;
            margin: 0 auto !important;
            max-width: 1100px !important;
            box-sizing: border-box !important;
        }

        body.admin-home-body .page-card.admin-dashboard {
            width: 100% !important;
            max-width: 1100px !important;
            margin: 14px auto 0 !important;
            padding: 20px 24px !important;
            box-sizing: border-box !important;
        }

        body.admin-home-body .app-footer {
            width: 100% !important;
            max-width: 1100px !important;
            box-sizing: border-box !important;
        }

        .admin-dashboard h2 {
            margin: 0 0 6px !important;
            text-align: center !important;
            font-size: 1.7rem !important;
            letter-spacing: 0.2px !important;
        }

        .admin-dashboard .lead {
            margin: 0 0 14px !important;
            text-align: center !important;
            color: #5b6770 !important;
            font-weight: 600 !important;
        }

        .admin-dashboard .dashboard-stats-grid,
        .admin-dashboard .dashboard-panels,
        .admin-dashboard .nav-grid {
            max-width: 1012px !important;
            margin-left: auto !important;
            margin-right: auto !important;
            box-sizing: border-box !important;
        }

        .admin-dashboard .dashboard-stats-grid {
            margin-top: 10px !important;
            margin-bottom: 14px !important;
            display: grid !important;
            grid-template-columns: repeat(6, minmax(0, 1fr)) !important;
            gap: 12px !important;
        }

        .admin-dashboard .dashboard-stat-card {
            min-height: 92px !important;
            display: flex !important;
            flex-direction: column !important;
            justify-content: space-between !important;
            padding: 14px 14px 12px !important;
        }

        .admin-dashboard .dashboard-stat-label {
            min-height: 32px !important;
            line-height: 1.2 !important;
        }

        .admin-dashboard .dashboard-stat-value {
            margin-top: 8px !important;
            font-size: 1.5rem !important;
            line-height: 1 !important;
        }

        .admin-dashboard .dashboard-panels {
            display: grid !important;
            grid-template-columns: minmax(280px, 0.95fr) minmax(0, 1.7fr) !important;
            gap: 14px !important;
            align-items: stretch !important;
            margin-bottom: 16px !important;
        }

        .admin-dashboard .dashboard-panel {
            min-height: 100% !important;
            height: 100% !important;
            align-self: stretch !important;
        }

        .admin-dashboard .dashboard-panel .dashboard-empty {
            margin-bottom: 0 !important;
        }

        .admin-dashboard .nav-grid {
            display: grid !important;
            grid-template-columns: repeat(3, minmax(0, 1fr)) !important;
            justify-content: stretch !important;
            gap: 12px !important;
            margin-top: 0 !important;
            width: 100% !important;
        }

        .admin-dashboard .nav-grid .nav-card {
            position: relative !important;
            display: flex !important;
            align-items: flex-end !important;
            justify-content: flex-start !important;
            width: 100% !important;
            min-height: 94px !important;
            height: 94px !important;
            margin: 0 !important;
            padding: 12px !important;
            border-radius: 10px !important;
            border: none !important;
            box-shadow: 0 12px 20px rgba(25, 33, 38, 0.2) !important;
            color: #ffffff !important;
            text-decoration: none !important;
            overflow: hidden !important;
            transition: transform 0.18s ease, box-shadow 0.18s ease !important;
            background: #3a4d5f !important;
        }

        .admin-dashboard .nav-grid .nav-card:hover {
            transform: translateY(-2px) !important;
            box-shadow: 0 16px 24px rgba(25, 33, 38, 0.24) !important;
        }

        .admin-dashboard .nav-grid .nav-card::before {
            content: "" !important;
            position: absolute !important;
            top: 10px !important;
            left: 12px !important;
            width: 8px !important;
            height: 8px !important;
            border-radius: 50% !important;
            background: rgba(255, 255, 255, 0.95) !important;
            box-shadow: 13px 0 0 rgba(255, 255, 255, 0.55) !important;
        }

        .admin-dashboard .nav-grid .nav-title {
            margin: 0 !important;
            color: #ffffff !important;
            font-size: 0.8rem !important;
            font-weight: 700 !important;
            line-height: 1.2 !important;
            letter-spacing: 0.15px !important;
            text-align: left !important;
        }

        .admin-dashboard .nav-grid .nav-card:nth-child(1) { background: linear-gradient(140deg, #5e3a8a 0%, #4a2d70 100%) !important; }
        .admin-dashboard .nav-grid .nav-card:nth-child(2) { background: linear-gradient(140deg, #5ba8bd 0%, #448da1 100%) !important; }
        .admin-dashboard .nav-grid .nav-card:nth-child(3) { background: linear-gradient(140deg, #ff8c5b 0%, #f46e3f 100%) !important; }
        .admin-dashboard .nav-grid .nav-card:nth-child(4) { background: linear-gradient(140deg, #2f8f98 0%, #23717a 100%) !important; }
        .admin-dashboard .nav-grid .nav-card:nth-child(5) { background: linear-gradient(140deg, #4a6ea9 0%, #385b95 100%) !important; }
        .admin-dashboard .nav-grid .nav-card:nth-child(6) { background: linear-gradient(140deg, #8f4343 0%, #703131 100%) !important; }

        @media (max-width: 900px) {
            .admin-dashboard .dashboard-stats-grid {
                grid-template-columns: repeat(2, minmax(0, 1fr)) !important;
            }

            .admin-dashboard .dashboard-panels {
                grid-template-columns: 1fr !important;
            }

            .admin-dashboard .nav-grid {
                grid-template-columns: 1fr !important;
            }

            .admin-dashboard .nav-grid .nav-card {
                width: 100% !important;
                min-height: 68px !important;
                height: 68px !important;
            }
        }
    </style>
    <title>Početna stranica administratora</title>
</head>
<body class="app-body admin-home-body">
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
                            <span class="auth-header-pill">Modul: Administracija</span>
                            <span class="auth-header-pill auth-header-pill-muted">Web aplikacija</span>
                        </div>
                    </div>
                    <main class="page-card admin-dashboard">
                        <h2>Početna stranica administratora</h2>
                        <p class="lead">
                            <asp:Label ID="lblAdmin" runat="server"></asp:Label>
                        </p>
                        <asp:Label ID="lblIzvorDashboarda" runat="server" CssClass="dashboard-source-note"></asp:Label>

                        <div class="dashboard-stats-grid">
                            <div class="dashboard-stat-card">
                                <span class="dashboard-stat-label">Stanovi</span>
                                <asp:Label ID="lblBrojStanova" runat="server" CssClass="dashboard-stat-value"></asp:Label>
                            </div>
                            <div class="dashboard-stat-card">
                                <span class="dashboard-stat-label">Korisnici</span>
                                <asp:Label ID="lblBrojKorisnika" runat="server" CssClass="dashboard-stat-value"></asp:Label>
                            </div>
                            <div class="dashboard-stat-card">
                                <span class="dashboard-stat-label">Sastanci</span>
                                <asp:Label ID="lblBrojSastanaka" runat="server" CssClass="dashboard-stat-value"></asp:Label>
                            </div>
                            <div class="dashboard-stat-card">
                                <span class="dashboard-stat-label">Odluke</span>
                                <asp:Label ID="lblBrojOdluka" runat="server" CssClass="dashboard-stat-value"></asp:Label>
                            </div>
                            <div class="dashboard-stat-card">
                                <span class="dashboard-stat-label">Aktivna glasanja</span>
                                <asp:Label ID="lblBrojAktivnihGlasanja" runat="server" CssClass="dashboard-stat-value"></asp:Label>
                            </div>
                            <div class="dashboard-stat-card">
                                <span class="dashboard-stat-label">Evidentirana prisustva</span>
                                <asp:Label ID="lblBrojPrisustava" runat="server" CssClass="dashboard-stat-value"></asp:Label>
                            </div>
                        </div>

                        <div class="dashboard-panels">
                            <section class="dashboard-panel">
                                <div class="dashboard-panel-header">
                                    <h3>Sistemska upozorenja</h3>
                                </div>
                                <asp:Label ID="lblPraznaAdminObavestenja" runat="server" CssClass="dashboard-empty"></asp:Label>
                                <asp:Repeater ID="rptAdminObavestenja" runat="server">
                                    <ItemTemplate>
                                        <div class='dashboard-note dashboard-note-<%# Eval("Tip") %>'>
                                            <strong><%# Eval("Naslov") %></strong>
                                            <span><%# Eval("Opis") %></span>
                                        </div>
                                    </ItemTemplate>
                                </asp:Repeater>
                            </section>

                            <section class="dashboard-panel">
                                <div class="dashboard-panel-header">
                                    <h3>Poslednje aktivnosti</h3>
                                </div>
                                <asp:GridView ID="gvAktivnosti" runat="server" AutoGenerateColumns="false" Width="100%" ShowHeaderWhenEmpty="true" EmptyDataText="Još nema evidentiranih aktivnosti.">
                                    <Columns>
                                        <asp:BoundField DataField="DatumVreme" HeaderText="Datum" DataFormatString="{0:dd.MM.yyyy. HH:mm}" HtmlEncode="false" />
                                        <asp:BoundField DataField="Entitet" HeaderText="Entitet" />
                                        <asp:BoundField DataField="Akcija" HeaderText="Akcija" />
                                        <asp:BoundField DataField="Opis" HeaderText="Opis" />
                                        <asp:BoundField DataField="KorisnikPrikaz" HeaderText="Korisnik" />
                                    </Columns>
                                </asp:GridView>
                            </section>
                        </div>

                        <div class="nav-grid">
                            <asp:HyperLink ID="hlStanovi" runat="server" NavigateUrl="~/Stanovi.aspx" CssClass="nav-card">
                                <span class="nav-title">Upravljanje stanovima</span>
                            </asp:HyperLink>

                            <asp:HyperLink ID="hlKorisnici" runat="server" NavigateUrl="~/Korisnici.aspx" CssClass="nav-card">
                                <span class="nav-title">Upravljanje korisnicima</span>
                            </asp:HyperLink>

                            <asp:HyperLink ID="hlSastanci" runat="server" NavigateUrl="~/Sastanci.aspx" CssClass="nav-card">
                                <span class="nav-title">Upravljanje sastancima</span>
                            </asp:HyperLink>

                            <asp:HyperLink ID="hlTacke" runat="server" NavigateUrl="~/TackeDnevnogReda.aspx" CssClass="nav-card">
                                <span class="nav-title">Tačke dnevnog reda</span>
                            </asp:HyperLink>

                            <asp:HyperLink ID="hlOdluke" runat="server" NavigateUrl="~/Odluke.aspx" CssClass="nav-card">
                                <span class="nav-title">Odluke i usvajanja</span>
                            </asp:HyperLink>

                            <asp:HyperLink ID="hlOdjava" runat="server" NavigateUrl="~/Odjava.aspx" CssClass="nav-card nav-card-exit">
                                <span class="nav-title">Odjava</span>
                            </asp:HyperLink>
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

