using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

/// <summary>
/// Summary description for VolunteerSession
/// </summary>
public class VolunteerSession
{
    private int volunteerId;
    private int cityId;
    private string address;
    private int maxParticipants;
    private string message;
    private DateTime sessionStartDate;
    private DateTime sessionEndsDate;
    private bool active;

    public VolunteerSession()
    {
        this.volunteerId = 0;
        this.cityId = 1;
        this.address = "";
        this.maxParticipants = 0;
        this.message = "";
        this.sessionStartDate = DateTime.Now;
        this.sessionEndsDate = DateTime.Now;
        this.active = true;
    }

    public VolunteerSession(int volunteerId, int cityId, string address, int maxParticipants, string message, DateTime sessionStartDate, DateTime sessionEndsDate, bool active)
    {
        this.volunteerId = volunteerId;
        this.cityId = cityId;
        this.address = address;
        this.maxParticipants = maxParticipants;
        this.message = message;
        this.sessionStartDate = sessionStartDate;
        this.sessionEndsDate = sessionEndsDate;
        this.active = active;
    }

    public void insertIntoDB()
    {
        //connect to DB
        //insert current session data into VolunteerSession table
        VolunteerSessionService vss = new VolunteerSessionService();
        vss.insertIntoDB(this.volunteerId, this.cityId, this.address, this.maxParticipants, this.message, this.sessionStartDate, this.sessionEndsDate, this.active);
    }
}