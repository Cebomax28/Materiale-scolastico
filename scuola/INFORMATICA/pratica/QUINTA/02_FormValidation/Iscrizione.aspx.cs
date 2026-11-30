using System;
using System.Collections.Generic;
using System.Linq;
using System.Text.RegularExpressions;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;

namespace _02_FormValidation
{
    public partial class Iscrizione : System.Web.UI.Page
    {
        protected void Page_Load(object sender, EventArgs e)
        {

        }
        protected void cvValidaCF_ServerValidate(object sender, ServerValidateEventArgs args)
        {
            string valore = args.Value.Trim();
            if (string.IsNullOrEmpty(valore))
            {
                args.IsValid = true;
                return;
            }
            args.IsValid = Regex.IsMatch(valore, @"^[A-Z0-9]{16}$");
        }
        protected void cvValidaTermini_ServerValidate(object sender, ServerValidateEventArgs args)
        {
            args.IsValid = chkTermini.Checked;
        }
        protected void btnIscrivi_Click(object sender, EventArgs e)
        {
            if (Page.IsValid)
            {
                string nome = txtNome.Text;
                string cognome = txtCognome.Text;
                string eta = txtEta.Text;
                string email = txtEmail.Text;
                string telefono = txtTelefono.Text;
                string cf = txtCodiceFiscale.Text;

                string url = "Conferma.aspx" +
                        "?nome=" + Server.UrlEncode(nome) +
                        "&cognome=" + Server.UrlEncode(cognome) +
                        "&eta=" + Server.UrlEncode(eta) +
                        "&email=" + Server.UrlEncode(email) +
                        "&telefono=" + Server.UrlEncode(telefono) +
                        "&cf=" + Server.UrlEncode(cf);
                Response.Redirect(url);
            }
        }
    }
}