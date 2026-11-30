using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Web;

public class CircuitoController
{
    ClsSQLServer ado = new ClsSQLServer("(LocalDB)\\MSSQLLocalDB",
                    HttpContext.Current.Server.MapPath("~/App_Data/DB_MotoGP.mdf"));
    public List<Circuito> circuitoList = new List<Circuito>();

    public CircuitoController()
    {
        string sql = "SELECT * FROM circuiti ORDER BY nome;";
        DataTable dt = ado.ExecuteQuery(sql);

        if(dt.Rows.Count>0)
        {
            foreach (DataRow row in dt.Rows)
            {
                Circuito c = new Circuito { 
                    Id = Convert.ToInt32(row["id"]),
                    Nome = row["nome"].ToString(),
                    //... da finire
                };
            }
        }
    }
    // public Circuito GetCircuito(int id) { }
}
