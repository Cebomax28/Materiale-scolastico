using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;

namespace _06_SimulazioneWebForm
{
    public partial class VisualizzaPrenotazione : System.Web.UI.Page
    {
        protected void Page_Load(object sender, EventArgs e)
        {
            if (Session["utente"] == null)
                Response.Redirect("Default.aspx");

            if (!IsPostBack)
                CaricaPrenotazioni();
        }

        private void CaricaPrenotazioni()
        {
            Utente u = (Utente)Session["utente"];
            PrenotazioneController controller = new PrenotazioneController();
            gv.DataSource = controller.GetPrenotazioni(u.id, u.Admin);
            gv.DataBind();
        }

        protected void gv_RowCommand(object sender, GridViewCommandEventArgs e)
        {
            if(e.CommandName == "del")
            {
                PrenotazioneController controller = new PrenotazioneController();
                controller.Elimina(Convert.ToInt32(e.CommandArgument));
                CaricaPrenotazioni();
            }

        }
        protected void gv_RowDataBound(object sender, GridViewRowEventArgs e)
        {
            if(e.Row.RowType == DataControlRowType.DataRow)
            {
                Utente u = (Utente)Session["utente"];
                if(!u.Admin)
                {
                    LinkButton btn = (LinkButton)e.Row.FindControl("lnkDelete");
                    if (btn != null) btn.Visible = false;
                    gv.Columns[3].Visible = false;
                }
            }
        }
    }
}