<%@ Page Language="C#" MasterPageFile="~/Site.Master" AutoEventWireup="true" CodeBehind="VisualizzaPiloti.aspx.cs" Inherits="_05_MotoGP_20232024.VisualizzaPiloti" %>



<asp:Content ID="VisPilotiContent" runat="server" ContentPlaceHolderID="MainContent">
<!-- VISUALIZZA PILOTI -->
    <h2>ELENCO Piloti</h2>
    <asp:GridView ID="dgvPiloti" runat="server" CssClass="table table-bordered table-striped"
               AutoGenerateColumns="false" DataKeyNames="ID" >
        <Columns>
            <asp:BoundField DataField="id" HeaderText="ID" Visible="false" />
            <asp:BoundField DataField="nome" HeaderText="Nome" />
            <asp:TemplateField HeaderText="Cognome">
                <ItemTemplate>
                    <asp:HyperLink
                    ID="lnkCognome"
                    runat="server"
                    NavigateUrl='<%# "DettagliPilota.aspx?id=" + Eval("id") %>'
                    Text = '<%# Eval("cognome") %>' >
                    </asp:HyperLink>
                </ItemTemplate>
            </asp:TemplateField>
            <asp:TemplateField HeaderText="Nazionalità">
                <ItemTemplate>
                    <asp:Image
                        ID="imgBandiera"
                        runat="server"
                        ImageUrl='<%# "~/Images/Nazioni/" + Eval("nazionalita") + ".svg" %>'
                        Width="30px"
                        Height="20px"
                        AlternateText = '<%# Eval("nazionalita") %>'
                        />
                </ItemTemplate>
            </asp:TemplateField>
            <asp:BoundField DataField="DataNascita" HeaderText="Data di Nascita"  />
            <asp:BoundField DataField="LuogoNascita" HeaderText="Luogo di Nascita" />
        </Columns>
    </asp:GridView>
</asp:Content>