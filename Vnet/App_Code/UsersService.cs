using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Data;
using System.Data.OleDb;

/// <summary>
/// Summary description for UsersService
/// </summary>
public class UsersService
{
    static OleDbConnection myConnection;
    public UsersService()
    {
        string connectionString = Connect.GetConnectionString();
        myConnection = new OleDbConnection(connectionString);
    }

    public void insertIntoDB(string firstName, string lastName, string identification, string phoneNumber, bool gender, string password, int points, int cityId)
    {
        try
        {
            myConnection.Open();
            // (gender ? "True" : "False") --- If gender is true, then use the string "True"; otherwise, use "False".
            string sSql = "INSERT INTO Users (FirstName, LastName, Identification, PhoneNumber, Gender, [Password], Points, CityId) " +
                          "VALUES ('" + firstName + "', '" + lastName + "', '" + identification + "', '" + phoneNumber + "', " +
                          (gender ? "True" : "False") + ", '" + password + "', " + points + ", " + cityId + ")";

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

    // used by the manage users page: update the user with this id (the id itself is not changed)
    public void updateDB(string firstName, string lastName, string identification, string phoneNumber, bool gender, string password, int points, int cityId)
    {
        try
        {
            myConnection.Open();
            string sSql = "UPDATE Users SET FirstName = '" + firstName + "', LastName = '" + lastName + "', PhoneNumber = '" + phoneNumber + "', Gender = " +
                          (gender ? "True" : "False") + ", [Password] = '" + password + "', Points = " + points + ", CityId = " + cityId +
                          " WHERE Identification = '" + identification + "';";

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

    // used by the login page: does a user with this id AND password exist?
    public bool IsExist(string identification, string password)
    {
        DataSet dataset = new DataSet();
        try
        {
            myConnection.Open();
            string sSql = "SELECT * FROM Users WHERE Identification = '" + identification + "' AND [Password] = '" + password + "';";
            OleDbCommand myCmd = new OleDbCommand(sSql, myConnection);
            OleDbDataAdapter adapter = new OleDbDataAdapter();
            adapter.SelectCommand = myCmd;
            adapter.Fill(dataset, "Users");
        }
        catch (Exception ex)
        {
            throw ex;
        }
        finally
        {
            myConnection.Close();
        }

        return dataset.Tables[0].Rows.Count > 0;
    }

    // used by the sign up page: is this id already registered?
    public bool IsIdExist(string identification)
    {
        DataSet dataset = new DataSet();
        try
        {
            myConnection.Open();
            string sSql = "SELECT * FROM Users WHERE Identification = '" + identification + "';";
            OleDbCommand myCmd = new OleDbCommand(sSql, myConnection);
            OleDbDataAdapter adapter = new OleDbDataAdapter();
            adapter.SelectCommand = myCmd;
            adapter.Fill(dataset, "Users");
        }
        catch (Exception ex)
        {
            throw ex;
        }
        finally
        {
            myConnection.Close();
        }

        return dataset.Tables[0].Rows.Count > 0;
    }

    // used after a successful login: get the first name of the user with this id
    public string GetFirstName(string identification)
    {
        DataSet dataset = new DataSet();
        try
        {
            myConnection.Open();
            string sSql = "SELECT FirstName FROM Users WHERE Identification = '" + identification + "';";
            OleDbCommand myCmd = new OleDbCommand(sSql, myConnection);
            OleDbDataAdapter adapter = new OleDbDataAdapter();
            adapter.SelectCommand = myCmd;
            adapter.Fill(dataset, "Users");
        }
        catch (Exception ex)
        {
            throw ex;
        }
        finally
        {
            myConnection.Close();
        }

        return dataset.Tables[0].Rows[0]["FirstName"].ToString();
    }

    // used after login and sign up: get the ID (the key) of the user with this identification
    public int GetUserId(string identification)
    {
        DataSet dataset = new DataSet();
        try
        {
            myConnection.Open();
            string sSql = "SELECT ID FROM Users WHERE Identification = '" + identification + "';";
            OleDbCommand myCmd = new OleDbCommand(sSql, myConnection);
            OleDbDataAdapter adapter = new OleDbDataAdapter();
            adapter.SelectCommand = myCmd;
            adapter.Fill(dataset, "Users");
        }
        catch (Exception ex)
        {
            throw ex;
        }
        finally
        {
            myConnection.Close();
        }

        return (int)dataset.Tables[0].Rows[0]["ID"];
    }

    public DataSet GetAllUsers()
    {
        DataSet data = new DataSet();
        try
        {
            myConnection.Open();
            string sSql = "SELECT FirstName, Points, CityId, LastName, Password, Identification, PhoneNumber, Gender FROM Users;";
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

    // used by the manage users page: the users that match the filters, an empty filter is ignored (all empty = all users)
    public DataSet GetFilteredUsers(string identification, string points, string cityId)
    {
        DataSet data = new DataSet();
        try
        {
            myConnection.Open();
            string sSql = "SELECT FirstName, Points, CityId, LastName, Password, Identification, PhoneNumber, Gender FROM Users WHERE 1=1";

            if (!string.IsNullOrEmpty(identification))
            {
                sSql += " AND Identification LIKE '%" + identification + "%'";
            }

            if (!string.IsNullOrEmpty(points))
            {
                sSql += " AND Points = " + points;
            }

            if (!string.IsNullOrEmpty(cityId))
            {
                sSql += " AND CityId = " + cityId;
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

    // used by the sign up page: all cities for the dropdown list, in the order of the cities table
    public DataSet GetAllCities()
    {
        DataSet data = new DataSet();
        try
        {
            myConnection.Open();
            string sSql = "SELECT id, city FROM cities ORDER BY id;";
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