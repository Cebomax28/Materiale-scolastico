using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;

namespace _05_MotoGP_20232024
{
    public partial class VisualizzaPiloti : System.Web.UI.Page
    {
        protected void Page_Load(object sender, EventArgs e)
        {
            if(!IsPostBack)
            {
                PilotaController pController = new PilotaController();
                if (pController.PilotiList.Count > 0)
                {
                    dgvPiloti.DataSource = pController.PilotiList;
                    dgvPiloti.DataBind();
                }
            }
        }
    }
}