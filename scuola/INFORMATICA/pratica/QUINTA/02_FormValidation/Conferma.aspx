<%@ Page Language="C#" AutoEventWireup="true" CodeBehind="Conferma.aspx.cs" Inherits="_02_FormValidation.Conferma" %>

<!DOCTYPE html>
<html xmlns="http://www.w3.org/1999/xhtml">
<head runat="server">
    <meta http-equiv="Content-Type" content="text/html; charset=utf-8" />
    <meta name="viewport" content="width=device-width, initial-scale=1" />
    <title>Iscrizione Confermata</title>
    <link rel="stylesheet"
          href="https://cdn.jsdelivr.net/npm/bootstrap@5.3.0/dist/css/bootstrap.min.css" />
</head>
<body class="bg-light">
<form id="form1" runat="server">
<div class="container py-5" style="max-width:600px;">

    <div class="text-center mb-4">
        <span style="font-size:4rem;">✅</span>
        <h1 class="h3 fw-bold mt-2">Iscrizione Completata!</h1>
        <p class="text-muted">Riepilogo dei dati inseriti.</p>
    </div>
    
    <div class="card shadow-sm mb-4">
        <div class="card-header bg-success text-white fw-semibold">
            Dati Iscrizione
        </div>
        <div class="card-body">
            <table class="table table-borderless mb-0">
                <tr>
                    <th class="text-muted" style="width:35%">Nome</th>
                    <td><asp:Label ID="lblNome" runat="server" CssClass="fw-semibold" /></td>
                </tr>
                <tr>
                    <th class="text-muted">Cognome</th>
                    <td><asp:Label ID="lblCognome" runat="server" CssClass="fw-semibold" /></td>
                </tr>
                <tr>
                    <th class="text-muted">Età</th>
                    <td><asp:Label ID="lblEta" runat="server" /></td>
                </tr>
                <tr>
                    <th class="text-muted">Email</th>
                    <td><asp:Label ID="lblEmail" runat="server" /></td>
                </tr>
                <tr>
                    <th class="text-muted">Telefono</th>
                    <td><asp:Label ID="lblTelefono" runat="server" /></td>
                </tr>
                <tr>
                    <th class="text-muted">Codice Fiscale</th>
                    <td><asp:Label ID="lblCodiceFiscale" runat="server" /></td>
                </tr>
            </table>
        </div>
    </div>

    <asp:Button ID="btnTornaIndietro"
                runat="server"
                Text="Nuova Iscrizione"
                CssClass="btn btn-outline-primary w-100"
                CausesValidation="false"
                OnClick="btnTornaIndietro_Click" />

</div>
</form>
</body>
</html>
