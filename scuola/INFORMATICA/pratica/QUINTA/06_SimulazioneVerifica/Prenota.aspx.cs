using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;

namespace _06_SimulazioneWebForm
{
    public partial class Prenota : System.Web.UI.Page
    {
        protected void Page_Load(object sender, EventArgs e)
        {
            Utente u = (Utente)Session["utente"];

            if (u == null)
                Response.Redirect("Default.aspx");

            if (u.Admin)
                Response.Redirect("VisualizzaPrenotazione.aspx");
        }
        protected void btn_Click(object sender, EventArgs e)
        {
            Utente u = (Utente)Session["utente"];

            Prenotazione p = new Prenotazione
            {
                CodUtente = u.id,
                DataIngresso = DateTime.Parse(txtIngresso.Text),
                DataUscita = DateTime.Parse(txtUscita.Text),
                PostiLetto = int.Parse(txtPosti.Text)
            };

            PrenotazioneController pc = new PrenotazioneController();
            pc.Inserisci(p);

            Response.Redirect("VisualizzaPrenotazione.aspx");
        }
    }
}