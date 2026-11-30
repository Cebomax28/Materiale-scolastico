using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Web;


public class TeamController
{
    public List<Team> TeamList = new List<Team>();

    public TeamController()
    {
        ClsSQLServer ado = new ClsSQLServer("(LocalDB)\\MSSQLLocalDB",
                    HttpContext.Current.Server.MapPath("~/App_Data/DB_MotoGP.mdf"));
        string sql = "SELECT * FROM Team ORDER BY Nome;";

        DataTable dtSquadre = ado.ExecuteQuery(sql);
        if(dtSquadre.Rows.Count > 0)
        {
            foreach(DataRow row in dtSquadre.Rows)
            {
                //Team sq = new Team();
                //sq.Id = Convert.ToInt32(....);
                //sq.Nome = ....;
                //sq.Nazionalita = ...; 
                Team sq = new Team {
                    Id = Convert.ToInt32(row["id"]),
                    Nome = row["nome"].ToString(),
                    Nazionalita = row["nazionalita"].ToString()
                };
                TeamList.Add(sq);
            }
        }
    }
}
