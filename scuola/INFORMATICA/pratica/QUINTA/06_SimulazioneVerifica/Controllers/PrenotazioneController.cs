using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Web;


public class PrenotazioneController
{
    ClsSQLServer ado = new ClsSQLServer("(LocalDB)\\MSSQLLocalDB",
            HttpContext.Current.Server.MapPath("~/App_Data/verifica.mdf"));

    public DataTable GetPrenotazioni(int userId, bool admin) 
    {
        string sql = admin ?
        @"SELECT P.id, P.dataIngresso, P.dataUscita, P.postiLetto, U.email 
          FROM Prenotazioni P
          JOIN Utenti U ON P.cod_utente = U.id" :
        @"SELECT P.id, P.dataIngresso, P.dataUscita, P.postiLetto, U.email
          FROM Prenotazioni P
          JOIN Utenti U ON P.cod_utente = U.id
          WHERE P.cod_utente=@id";

        var par = new Dictionary<string, object> { { "@id", userId } };
        return admin ? ado.ExecuteQuery(sql) : ado.ExecuteQuery(sql, par);
    }
    public void Elimina(int id)
    {
        ado.ExecuteNonQuery(
            "DELETE FROM Prenotazioni WHERE id=@id",
            new Dictionary<string, object> { { "@id", id } }
        );
    }

    public void Inserisci(Prenotazione p)
    {
        string sql = @"INSERT INTO Prenotazioni
        (cod_utente, dataIngresso, dataUscita, postiLetto)
        VALUES (@u,@di,@du,@pl)";

        ado.ExecuteNonQuery(sql, new Dictionary<string, object>
        {
            {"@u", p.CodUtente},
            {"@di", p.DataIngresso},
            {"@du", p.DataUscita},
            {"@pl", p.PostiLetto}
        });
    }
}
