using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

/// <summary>
/// Summary description for VolunteerWork
/// </summary>
public class VolunteerWork
{
    private int id;
    private string title;
    private string description;
    private int type;
    private int minAge;
    private string associationNum;
    private string image;
    private bool requiresTraining;
    private int authorId;
    private bool active;

    public VolunteerWork()
    {
        this.id = 0;
        this.title = "";
        this.description = "";
        this.type = 1;
        this.minAge = 1;
        this.associationNum = "";
        this.image = "";
        this.requiresTraining = false;
        this.authorId = 0;
        this.active = true;
    }

    public VolunteerWork(string title, string description, int type, int minAge, string associationNum, string image, bool requiresTraining, int authorId)
    {
        this.id = 0;
        this.title = title;
        this.description = description;
        this.type = type;
        this.minAge = minAge;
        this.associationNum = associationNum;
        this.image = image;
        this.requiresTraining = requiresTraining;
        this.authorId = authorId;
        this.active = true;
    }

    // used by the manage volunteering page: update an existing work (the id identifies it)
    public VolunteerWork(int id, string title, string description, int type, int minAge, string associationNum, bool requiresTraining, bool active)
    {
        this.id = id;
        this.title = title;
        this.description = description;
        this.type = type;
        this.minAge = minAge;
        this.associationNum = associationNum;
        this.image = "";
        this.requiresTraining = requiresTraining;
        this.authorId = 0;
        this.active = active;
    }

    public void insertIntoDB()
    {
        //connect to DB
        //insert current volunteering data into Volunteer table
        VolunteerWorkService vs = new VolunteerWorkService();
        vs.insertIntoDB(this.title, this.description, this.type, this.minAge, this.associationNum, this.image, this.requiresTraining, this.authorId);
    }

    public void updateDB()
    {
        //connect to DB
        //update the volunteer work with this id in the Volunteer table
        VolunteerWorkService vs = new VolunteerWorkService();
        vs.updateDB(this.id, this.title, this.description, this.type, this.minAge, this.associationNum, this.requiresTraining, this.active);
    }
}