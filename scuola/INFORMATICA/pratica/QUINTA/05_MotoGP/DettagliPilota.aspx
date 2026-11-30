<%@ Page Language="C#" MasterPageFile="~/Site.Master" AutoEventWireup="true" CodeBehind="DettagliPilota.aspx.cs" Inherits="_05_MotoGP_20232024.DettagliPilota" %>

<asp:Content ID="ContentDettaglioPilota" runat="server" ContentPlaceHolderID="MainContent">
    <div class="container mt-5">
        <div class="row">
            <div class="col-md-5">
                <!-- IMMAGINE PILOTA -->
                <asp:Image runat="server" ID="imgPilota"
                    CssClass="img-fluid rounded"
                    AlternateText="Immagine Pilota" />
            </div>
            <div class="col-md-7">
                <h2>Dettagli Pilota</h2>
                <table class="table table-bordered">
                    <!-- DETTAGLI PILOTA -->
                    <tbody>
                        <tr>
                            <th>Team</th>
                            <td>
                                <asp:Label ID="lblTeam" runat="server" /></td>
                        </tr>
                        <tr>
                            <th>Cognome</th>
                            <td>
                                <asp:Label ID="lblCognome" runat="server" /></td>
                        </tr>
                        <tr>
                            <th>Nome</th>
                            <td>
                                <asp:Label ID="lblNome" runat="server" /></td>
                        </tr>
                        <tr>
                            <th>Altezza</th>
                            <td>
                                <asp:Label ID="lblAltezza" runat="server" /></td>
                        </tr>
                        <th>Data Nascita</th>
                        <td>
                            <asp:Label ID="lblDataNascita" runat="server" /></td>
                        </tr>
                        <tr>
                            <th>Luogo Nascita</th>
                            <td>
                                <asp:Label ID="lblLuogoNascita" runat="server" /></td>
                        </tr>
                        <tr>
                            <th>Nazionalità</th>
                            <td>
                                <asp:Label ID="lblNazionalita" runat="server" /></td>
                        </tr>
                        <tr>
                            <th>Gare</th>
                            <td>
                                <asp:Label ID="lblGare" runat="server" /></td>
                        </tr>
                        <tr>
                            <th>Peso</th>
                            <td>
                                <asp:Label ID="lblPeso" runat="server" /></td>
                        </tr>
                        <tr>
                            <th>Podi</th>
                            <td>
                                <asp:Label ID="lblPodi" runat="server" /></td>
                        </tr>
                        <tr>
                            <th>Pole</th>
                            <td>
                                <asp:Label ID="lblPole" runat="server" /></td>
                        </tr>
                        <tr>
                            <th>Titoli Mondiali</th>
                            <td>
                                <asp:Label ID="lblTitoliMondiali" runat="server" /></td>
                        </tr>
                        <tr>
                            <th>Vittorie</th>
                            <td>
                                <asp:Label ID="lblVittorie" runat="server" /></td>
                        </tr>
                    </tbody>
                </table>
            </div>
        </div>
    </div>
</asp:Content>
