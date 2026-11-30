using System;
using System.Collections.Generic;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Timers;
using System.Web;

public class PilotaController
{
    public List<Pilota> PilotiList = new List<Pilota>();
    ClsSQLServer ado = new ClsSQLServer("(LocalDB)\\MSSQLLocalDB",
                    HttpContext.Current.Server.MapPath("~/App_Data/DB_MotoGP.mdf"));
    public PilotaController()
    {
        string sql = "SELECT * FROM Piloti ORDER BY cognome;";

        DataTable dtPiloti = ado.ExecuteQuery(sql);
        if (dtPiloti.Rows.Count > 0)
        {
            foreach (DataRow row in dtPiloti.Rows)
            {
                Pilota pil = new Pilota
                {
                    Id = Convert.ToInt32(row["id"]),
                    Cod_Team = Convert.ToInt32(row["cod_team"]),
                    NGara = Convert.ToInt32(row["n_gara"]),
                    Cognome = row["cognome"].ToString(),
                    Nome = row["nome"].ToString(),
                    Nazionalita = row["nazionalita"].ToString(),
                    DataNascita = Convert.ToDateTime(row["data_nascita"]).ToString("dd/MM/yyyy"),
                    LuogoNascita = row["luogo_nascita"].ToString(),
                    Altezza = Convert.ToDouble(row["altezza"]),
                    Peso = Convert.ToDouble(row["peso"]),
                    TitoliMondiali = Convert.ToInt32(row["titoli_mondiali"]),
                    Vittorie = Convert.ToInt32(row["vittorie"]),
                    Podi = Convert.ToInt32(row["podi"]),
                    Pole = Convert.ToInt32(row["pole"]),
                    Gare = Convert.ToInt32(row["gare"]),
                };
                PilotiList.Add(pil);
            }
        }
    }

    public Pilota GetPilota(int id)
    {
        Pilota pil; 
        string sql = "SELECT * FROM Piloti WHERE id = @ID;";
        Dictionary<string, object> param = new Dictionary<string, object>
        {
            { "@ID", id }
        };
        DataTable dt = ado.ExecuteQuery(sql, param); 
        if (dt.Rows.Count != 0)
        {
            foreach (DataRow row in dt.Rows)
            {
                pil = new Pilota
                {
                    Id = Convert.ToInt32(row["id"]),
                    Cod_Team = Convert.ToInt32(row["cod_team"]),
                    NGara = Convert.ToInt32(row["n_gara"]),
                    Cognome = row["cognome"].ToString(),
                    Nome = row["nome"].ToString(),
                    Nazionalita = row["nazionalita"].ToString(),
                    DataNascita = Convert.ToDateTime(row["data_nascita"]).ToString("dd/MM/yyyy"),
                    LuogoNascita = row["luogo_nascita"].ToString(),
                    Altezza = Convert.ToDouble(row["altezza"]),
                    Peso = Convert.ToDouble(row["peso"]),
                    TitoliMondiali = Convert.ToInt32(row["titoli_mondiali"]),
                    Vittorie = Convert.ToInt32(row["vittorie"]),
                    Podi = Convert.ToInt32(row["podi"]),
                    Pole = Convert.ToInt32(row["pole"]),
                    Gare = Convert.ToInt32(row["gare"]),
                };
                return pil;
            }
        }
        return null;
    }
    public string GetTeam(int cod_team)
    {
        string sql = "SELECT nome, nazionalita FROM Team WHERE id = @ID;";
        string ret = "";
        Dictionary<string, object> param = new Dictionary<string, object>
        {
            { "@ID", cod_team }
        };
        DataTable dt = ado.ExecuteQuery(sql, param);
        if (dt.Rows.Count != 0)
        {
            foreach(DataRow row in dt.Rows) 
            {
                ret = row["nome"].ToString() + " (" + row["nazionalita"].ToString() + ")";
            }
        }
        return ret;
    }
}
