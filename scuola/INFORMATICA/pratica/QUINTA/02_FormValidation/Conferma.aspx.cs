using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;

namespace _02_FormValidation
{
    public partial class Conferma : System.Web.UI.Page
    {
        protected void Page_Load(object sender, EventArgs e)
        {
            if (!IsPostBack)
            {
                string nome = Server.HtmlEncode(Request.QueryString["nome"] ?? "");
                string cognome = Server.HtmlEncode(Request.QueryString["cognome"] ?? "");
                string eta = Server.HtmlEncode(Request.QueryString["eta"] ?? "");
                string email = Server.HtmlEncode(Request.QueryString["email"] ?? "");
                string telefono = Server.HtmlEncode(Request.QueryString["telefono"] ?? "");
                string cf = Server.HtmlEncode(Request.QueryString["cf"] ?? "");

                if (string.IsNullOrEmpty(nome))
                {
                    Response.Redirect("Iscrizione.aspx");
                    return;
                }
                lblNome.Text = nome;
                lblCognome.Text = cognome;
                lblEta.Text = eta + " anni";
                lblEmail.Text = email;
                lblTelefono.Text = string.IsNullOrEmpty(telefono) ? "Non fornito" : telefono;
                lblCodiceFiscale.Text = string.IsNullOrEmpty(cf) ? "Non fornito" : cf;
            }
        }
        protected void btnTornaIndietro_Click(object sender, EventArgs e)
        {
            Response.Redirect("Iscrizione.aspx");
        }
    }
}