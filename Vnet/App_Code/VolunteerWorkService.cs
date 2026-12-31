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

    // used by the manage volunteering page: update an existing volunteer work (the id identifies it)
    public void updateDB(int id, string title, string description, int type, int minAge, string associationNum, bool requiresTraining, bool active)
    {
        try
        {
            myConnection.Open();
            // a ' inside the text would break the sql, writing it twice fixes that
            title = title.Replace("'", "''");
            description = description.Replace("'", "''");
            associationNum = associationNum.Replace("'", "''");

            string sSql = "UPDATE Volunteer SET Title = '" + title + "', [Description] = '" + description + "', [Type] = " + type +
                          ", MinAge = " + minAge + ", AssociationNum = '" + associationNum + "', RequiresTraining = " + (requiresTraining ? "True" : "False") +
                          ", [Active] = " + (active ? "True" : "False") +
                          " WHERE ID = " + id + ";";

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

    // used by the volunteering page: volunteer works that match the filters
    // an empty filter is ignored (all empty = all works)
    // by default only active works are shown, includeInactive = true shows inactive too
    // hideTraining = true hides works that require training (default shows all)
    // the type name is joined in so the DataList can show it instead of the type id
    public DataSet GetFilteredVolunteerWorks(string title, string minAge, string rating, bool hideTraining, bool includeInactive)
    {
        DataSet data = new DataSet();
        try
        {
            myConnection.Open();
            string sSql = "SELECT Volunteer.ID, Volunteer.Title, Volunteer.[Description], Volunteer.MinAge, Volunteer.RequiresTraining, Volunteer.[Active], Volunteer.Rating, Volunteer.Votes, Volunteer.[Image], Volunteer.AssociationNum, VolunteerType.[Type] AS TypeName " +
                          "FROM Volunteer INNER JOIN VolunteerType ON Volunteer.[Type] = VolunteerType.ID " +
                          "WHERE 1=1";

            // default: only active works
            if (!includeInactive)
            {
                sSql += " AND Volunteer.[Active] = True";
            }

            if (!string.IsNullOrEmpty(title))
            {
                sSql += " AND Volunteer.Title LIKE '%" + title + "%'";
            }

            // minimum age filter: the user enters their age, works they can join (min age <= entered)
            if (!string.IsNullOrEmpty(minAge))
            {
                sSql += " AND Volunteer.MinAge <= " + minAge;
            }

            // rating filter: show works rated at least this value
            if (!string.IsNullOrEmpty(rating))
            {
                sSql += " AND Volunteer.Rating >= " + rating;
            }

            // hide the works that require training
            if (hideTraining)
            {
                sSql += " AND Volunteer.RequiresTraining = False";
            }

            sSql += ";";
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

    // used by the manage volunteering page: only the works that this author created
    // the type id and name are both selected (id to preselect the edit dropdown, name to show in the card)
    public DataSet GetVolunteerWorksByAuthor(int authorId)
    {
        DataSet data = new DataSet();
        try
        {
            myConnection.Open();
            string sSql = "SELECT Volunteer.ID, Volunteer.Title, Volunteer.[Description], Volunteer.[Type], Volunteer.MinAge, Volunteer.AssociationNum, Volunteer.RequiresTraining, Volunteer.[Active], Volunteer.Rating, Volunteer.Votes, Volunteer.[Image], VolunteerType.[Type] AS TypeName " +
                          "FROM Volunteer INNER JOIN VolunteerType ON Volunteer.[Type] = VolunteerType.ID " +
                          "WHERE Volunteer.AuthorId = " + authorId + " " +
                          "ORDER BY Volunteer.ID;";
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