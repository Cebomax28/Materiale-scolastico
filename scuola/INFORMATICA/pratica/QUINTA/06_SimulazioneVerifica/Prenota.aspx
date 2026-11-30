<%@ Page Language="C#" MasterPageFile="~/Site.Master" AutoEventWireup="true" CodeBehind="Prenota.aspx.cs" Inherits="_06_SimulazioneWebForm.Prenota" %>

<asp:Content ID="BodyContent"
    ContentPlaceHolderID="MainContent"
    runat="server">

    <div class="container mt-5">
        <div class="row justify-content-center">
            <div class="col-md-6">

                <div class="card shadow">
                    <div class="card-header bg-success text-white">
                        <h4 class="mb-0">Nuova Prenotazione</h4>
                    </div>

                    <div class="card-body">

                        <!-- Data ingresso -->
                        <div class="mb-3">
                            <label class="form-label">Data di ingresso</label>
                            <asp:TextBox
                                ID="txtIngresso"
                                runat="server"
                                TextMode="Date"
                                CssClass="form-control" />
                        </div>

                        <!-- Data uscita -->
                        <div class="mb-3">
                            <label class="form-label">Data di uscita</label>
                            <asp:TextBox
                                ID="txtUscita"
                                runat="server"
                                TextMode="Date"
                                CssClass="form-control" />
                        </div>

                        <!-- Posti letto -->
                        <div class="mb-3">
                            <label class="form-label">Numero posti letto</label>
                            <asp:TextBox
                                ID="txtPosti"
                                runat="server"
                                CssClass="form-control"
                                TextMode="Number"
                                Min="1" />
                        </div>

                        <!-- Bottone -->
                        <div class="d-grid">
                            <asp:Button
                                Text="Prenota"
                                runat="server"
                                CssClass="btn btn-success"
                                OnClick="btn_Click" />
                        </div>

                    </div>

                    <div class="card-footer text-muted text-center">
                        Compila tutti i campi per confermare la prenotazione
                    </div>
                </div>

            </div>
        </div>
    </div>

</asp:Content>

