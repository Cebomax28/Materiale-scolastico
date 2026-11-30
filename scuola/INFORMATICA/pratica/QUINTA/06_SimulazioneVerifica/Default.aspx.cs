using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.SessionState;
using System.Web.UI;
using System.Web.UI.WebControls;

namespace _06_SimulazioneWebForm
{
    public partial class _Default : Page
    {
        protected void Page_Load(object sender, EventArgs e)
        {
            if (Session["utente"] != null)
                Response.Redirect("VisualizzaPrenotazione.aspx");
        }
        protected void btnLogin_Click(object sender, EventArgs e)
        {
            UtenteController controller = new UtenteController();
            Utente u = controller.Login(txtUsername.Text, txtPassword.Text);

            if (u != null) 
            {
                Session["utente"] = u;
                Response.Redirect("VisualizzaPrenotazione.aspx");
            }
            else
            {
                lblMessage.Text = "Username o password errati";
                lblMessage.CssClass = "text-danger";
            }
        }
    }
}