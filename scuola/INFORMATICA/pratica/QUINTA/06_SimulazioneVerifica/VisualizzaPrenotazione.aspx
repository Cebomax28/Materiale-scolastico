<%@ Page Language="C#" MasterPageFile="~/Site.Master" AutoEventWireup="true" CodeBehind="VisualizzaPrenotazione.aspx.cs" Inherits="_06_SimulazioneWebForm.VisualizzaPrenotazione" %>

<asp:Content ID="BodyContent" ContentPlaceHolderID="MainContent" runat="server">
    <div class="container mt-5">
        <div class="row justify-content-center">
            <div class="col-md-10">

                <div class="card shadow">
                    <div class="card-header bg-primary text-white">
                        <h4 class="mb-0">Le tue prenotazioni</h4>
                    </div>

                    <div class="card-body">
                        <div class="table-responsive">
                            <asp:GridView ID="gv" runat="server"
                                CssClass="table table-bordered table-striped table-hover"
                                HeaderStyle-CssClass="table-dark"
                                AutoGenerateColumns="false"
                                OnRowCommand="gv_RowCommand"
                                OnRowDataBound="gv_RowDataBound">

                                <Columns>
                                    <asp:BoundField DataField="dataIngresso" HeaderText="Ingresso"
                                        DataFormatString="{0:dd/MM/yyyy}" />

                                    <asp:BoundField DataField="dataUscita" HeaderText="Uscita"
                                        DataFormatString="{0:dd/MM/yyyy}" />

                                    <asp:BoundField DataField="postiLetto" HeaderText="Posti" />

                                    <asp:BoundField DataField="email" HeaderText="Email" />

                                    <asp:TemplateField HeaderText="Azioni">
                                        <ItemTemplate>
                                            <asp:LinkButton
                                                ID="lnkDelete"
                                                runat="server"
                                                Text="Elimina"
                                                CssClass="btn btn-sm btn-danger"
                                                CommandName="del"
                                                CommandArgument='<%# Eval("id") %>'
                                                OnClientClick="return confirm('Sei sicuro di voler eliminare la prenotazione?');" />
                                        </ItemTemplate>
                                    </asp:TemplateField>
                                </Columns>

                            </asp:GridView>
                        </div>
                    </div>
                </div>

            </div>
        </div>
    </div>
</asp:Content>