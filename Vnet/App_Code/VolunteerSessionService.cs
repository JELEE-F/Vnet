using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Data;
using System.Data.OleDb;

/// <summary>
/// Summary description for VolunteerSessionService
/// </summary>
public class VolunteerSessionService
{
    static OleDbConnection myConnection;
    public VolunteerSessionService()
    {
        string connectionString = Connect.GetConnectionString();
        myConnection = new OleDbConnection(connectionString);
    }

    public void insertIntoDB(int volunteerId, int cityId, string address, int maxParticipants, string message, DateTime sessionStartDate, DateTime sessionEndsDate, bool active)
    {
        try
        {
            myConnection.Open();
            // a ' inside the text would break the sql, writing it twice fixes that
            address = address.Replace("'", "''");
            message = message.Replace("'", "''");

            // access wants dates in #...# and in the US format
            string startStr = sessionStartDate.ToString("MM/dd/yyyy HH:mm:ss");
            string endStr = sessionEndsDate.ToString("MM/dd/yyyy HH:mm:ss");

            string sSql = "INSERT INTO VolunteerSession (VolunteerId, CityId, Address, MaxParticipants, Message, SessionStartDate, SessionEndsDate, Active) " +
                          "VALUES (" + volunteerId + ", " + cityId + ", '" + address + "', " + maxParticipants + ", '" + message + "', " +
                          "#" + startStr + "#, #" + endStr + "#, " + (active ? "True" : "False") + ")";

            OleDbCommand myCmd = new OleDbCommand(sSql, myConnection);
            myCmd.ExecuteNonQuery();
        }
        catch (Exception ex)
        {
            throw ex;
        }
        finally
        {
            myConnection.Close();
        }
    }

    // used by the sessions page: all sessions of one volunteer work
    // the city name is joined in so the DataList can show it instead of the city id
    public DataSet GetSessionsByVolunteerWork(int volunteerId)
    {
        DataSet data = new DataSet();
        try
        {
            myConnection.Open();
            string sSql = "SELECT VolunteerSession.ID, VolunteerSession.Address, VolunteerSession.MaxParticipants, VolunteerSession.Message, " +
                          "VolunteerSession.SessionStartDate, VolunteerSession.SessionEndsDate, VolunteerSession.Active, " +
                          "cities.city AS CityName " +
                          "FROM VolunteerSession INNER JOIN cities ON VolunteerSession.CityId = cities.id " +
                          "WHERE VolunteerSession.VolunteerId = " + volunteerId + " " +
                          "ORDER BY VolunteerSession.SessionStartDate;";

            OleDbCommand myCmd = new OleDbCommand(sSql, myConnection);
            OleDbDataAdapter adapter = new OleDbDataAdapter();
            adapter.SelectCommand = myCmd;
            adapter.Fill(data);
        }
        catch (Exception ex)
        {
            throw ex;
        }
        finally
        {
            myConnection.Close();
        }
        return data;
    }
}