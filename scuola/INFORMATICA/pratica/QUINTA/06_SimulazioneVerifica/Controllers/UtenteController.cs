using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Web;
using System.Web.UI.WebControls;


public class UtenteController
{
    ClsSQLServer ado = new ClsSQLServer("(LocalDB)\\MSSQLLocalDB", 
            HttpContext.Current.Server.MapPath("~/App_Data/verifica.mdf"));

    public Utente Login(string username, string password)
    {
        string sql = "SELECT id, email, username, admin " +
            "FROM Utenti WHERE username = @usr AND password = @psw;";
        var param = new Dictionary<string, object>
        {
            { "@usr", username },
            { "@psw", password },
        };
        DataTable dt = ado.ExecuteQuery(sql, param);
        if(dt.Rows.Count == 1)
        {
            DataRow row = dt.Rows[0];
            Utente ut = new Utente
            {
                id = Convert.ToInt32(row["id"]),
                Email = row["email"].ToString(),
                Username = row["username"].ToString(),
                Admin = Convert.ToBoolean(row["admin"])
            };
            return ut;
        }
        return null;
    }
}
