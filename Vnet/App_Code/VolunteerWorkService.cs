using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Data;
using System.Data.OleDb;

/// <summary>
/// Summary description for VolunteerWorkService
/// </summary>
public class VolunteerWorkService
{
    static OleDbConnection myConnection;
    public VolunteerWorkService()
    {
        string connectionString = Connect.GetConnectionString();
        myConnection = new OleDbConnection(connectionString);
    }

    public void insertIntoDB(string title, string description, int type, int minAge, string associationNum, string image, bool requiresTraining, int authorId)
    {
        try
        {
            myConnection.Open();
            // a ' inside the text would break the sql, writing it twice fixes that
            title = title.Replace("'", "''");
            description = description.Replace("'", "''");

            // a new volunteering is active, uploaded now, and has no rating or votes yet
            string sSql = "INSERT INTO Volunteer (Title, [Description], [Type], MinAge, AssociationNum, [Image], RequiresTraining, AuthorId, [Active], UploadDate, Rating, Votes) " +
                          "VALUES ('" + title + "', '" + description + "', " + type + ", " + minAge + ", '" + associationNum + "', '" + image + "', " +
                          (requiresTraining ? "True" : "False") + ", " + authorId + ", True, Now(), 0, 0)";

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

    // used by the create volunteering page: all types for the dropdown list
    public DataSet GetAllTypes()
    {
        DataSet data = new DataSet();
        try
        {
            myConnection.Open();
            string sSql = "SELECT ID, [Type] FROM VolunteerType ORDER BY ID;";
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