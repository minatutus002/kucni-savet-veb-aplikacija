<%@ Page Language="C#" %>
<!DOCTYPE html>
<html xmlns="http://www.w3.org/1999/xhtml" lang="sr">
<head runat="server">
    <meta charset="utf-8" />
    <title>Servis kuænog saveta</title>
    <meta http-equiv="refresh" content="2;url=https://localhost:44389/Login.aspx" />
    <style>
        body { font-family: Segoe UI, Arial, sans-serif; margin: 40px; color: #173042; }
        .card { max-width: 720px; padding: 24px; border: 1px solid #cfe0e7; border-radius: 14px; background: #f8fcfd; }
        a { color: #0b5b6f; }
    </style>
</head>
<body>
    <form id="form1" runat="server">
        <div class="card">
            <h1>SOAP servis je pokrenut.</h1>
            <p>Preusmeravanje na prijavu aplikacije je u toku.</p>
            <p>
                Ako se prijava ne otvori automatski, idi na
                <a href="https://localhost:44389/Login.aspx">Login.aspx</a>.
            </p>
            <p>
                Direktan pristup servisu:
                <a href="KucniSavetServis.asmx">KucniSavetServis.asmx</a>
            </p>
        </div>
    </form>
</body>
</html>
