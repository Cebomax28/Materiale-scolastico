using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using System.Windows.Forms;

namespace _05_MotoGP_20232024
{
    public partial class DettagliPilota : System.Web.UI.Page
    {
        protected void Page_Load(object sender, EventArgs e)
        {
            if (!IsPostBack)
            {
                if(Request.QueryString.AllKeys.Contains("id"))
                {
                    int id = Convert.ToInt32(Request.QueryString["id"]);
                    PilotaController controller = new PilotaController();
                    Pilota p = controller.GetPilota(id);
                    PopolaInformazioniPilota(p, controller);
                    MessageBox.Show(p.Altezza.ToString());
                }
            }
        }
        private void PopolaInformazioniPilota(Pilota p, PilotaController c)
        {
            lblTeam.Text = c.GetTeam(p.Cod_Team);
            lblCognome.Text = p.Cognome;
            lblNome.Text = p.Nome;
            imgPilota.ImageUrl = $"~/Images/Piloti/{p.Nome} {p.Cognome}.png";
            lblAltezza.Text = p.Altezza.ToString();
            lblDataNascita.Text = p.DataNascita.ToString();
            lblLuogoNascita.Text = p.LuogoNascita.ToString();
            lblNazionalita.Text = p.Nazionalita.ToString();
            lblGare.Text = p.Gare.ToString();
            lblPeso.Text = p.Peso.ToString();
            lblPodi.Text = p.Podi.ToString();
            lblPole.Text = p.Pole.ToString();
            lblTitoliMondiali.Text = p.TitoliMondiali.ToString();
            lblVittorie.Text = p.Vittorie.ToString();
        }
    }
}