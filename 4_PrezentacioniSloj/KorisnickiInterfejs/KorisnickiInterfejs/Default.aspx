<%@ Page Title="Početna" Language="C#" MasterPageFile="~/Site.master" AutoEventWireup="true" CodeBehind="Default.aspx.cs" Inherits="KorisnickiInterfejs.DefaultPage" %>
<asp:Content ID="Content1" ContentPlaceHolderID="MainContent" runat="server">
    <section class="template-home-grid">
        <div>
            <h2>Početni ekran</h2>
            <p class="template-home-text">Početna stranica sadrži link ka prijavi korisnika, stranicu o autoru i javni pregled sastanaka.</p>
            <div class="template-home-actions">
                <a class="auth-secondary-link" href="Login.aspx">Prijava korisnika</a>
                <a class="auth-secondary-link" href="About.aspx">Podaci o autoru</a>
                <a class="auth-secondary-link" href="PregledSastankaStanar.aspx">Javni pregled sastanaka</a>
            </div>
        </div>
        <div class="template-status-card">
            <h3>Status aplikacije</h3>
            <asp:Label ID="lblStatusKonekcije" runat="server" CssClass="template-status-text"></asp:Label>
        </div>
    </section>
</asp:Content>
