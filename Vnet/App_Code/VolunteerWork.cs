using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

/// <summary>
/// Summary description for VolunteerWork
/// </summary>
public class VolunteerWork
{
    private string title;
    private string description;
    private int type;
    private int minAge;
    private string associationNum;
    private string image;
    private bool requiresTraining;
    private int authorId;

    public VolunteerWork()
    {
        this.title = "";
        this.description = "";
        this.type = 1;
        this.minAge = 1;
        this.associationNum = "";
        this.image = "";
        this.requiresTraining = false;
        this.authorId = 0;
    }

    public VolunteerWork(string title, string description, int type, int minAge, string associationNum, string image, bool requiresTraining, int authorId)
    {
        this.title = title;
        this.description = description;
        this.type = type;
        this.minAge = minAge;
        this.associationNum = associationNum;
        this.image = image;
        this.requiresTraining = requiresTraining;
        this.authorId = authorId;
    }

    public void insertIntoDB()
    {
        //connect to DB
        //insert current volunteering data into Volunteer table
        VolunteerWorkService vs = new VolunteerWorkService();
        vs.insertIntoDB(this.title, this.description, this.type, this.minAge, this.associationNum, this.image, this.requiresTraining, this.authorId);
    }
}