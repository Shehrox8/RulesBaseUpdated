using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;


namespace Utility.Blazor.Models
{

    public enum SubViewModesTicketEdit
    {
        information = 0,

    }

    public enum SubViewNavTabs
    {
        Rss = 0,
        PrayerTiming = 1,
        Masjid = 2,
        Event = 3,
        Rental = 4,
        Organization = 5,

    }
    public enum SubViewTickets
    {
        Information = 0,
        Notes = 1,
        Documents = 2
    }
    public enum SubViewNavMenu
    {
        Personal = 0,
        Admin = 1
    }
    public enum SubViewProfile
    {
        Profile = 0,
        Themes = 1,
        PrayerTimings = 2,
        Prefrences = 3
    }

    public enum SubViewAdminUsers
    {
        organizations = 0,
        masjids = 1
    }

    public enum SubViewOrgAdmin
    {
        Approved = 0,
        Pending = 1
    }

    public enum SubViewMasjidAdmin
    {
        Approved = 0,
        Pending = 1
    }

    public enum SubViewModesUserAccess
    {
        RoleWiseAccess = 0,
        ModuleWiseAccess = 1
    }
    public enum SubViewModesMasjidEdit
    {
        information = 0,
        address = 1,
        ammenities = 2
    }
    public enum SubViewModes
    {
        Default = 0,
        Select = 1,
        Details = 2
    }

    public enum SubViewModesCreateAccount
    {
        EmailValidation = 0,
        UserNameValidation = 1,
        Details = 2,
        SendEmail = 3,
    }
    public enum SubViewJobs
    {
        All = 0,
        My = 1
    }

    public enum SubViewRentals
    {
        AllRentals = 0,
        MyRentals = 1,
        SavedRentals = 2
    }

    public enum SubViewEvents
    {
        Future = 0,
        Registered = 1,
        Saved = 2,
        Past = 3,
        Host = 4
    }

    public enum SubViewMasjid
    {
       
        mymasjids = 0,
        allmasjids = 1,
        adminmasjids = 2,
    }

    public enum SubViewTimings
    {
        myprayertiming = 0,
        allprayertiming = 1,
       
    }
    public enum SubViewMasjidDetails
    {
        About = 0,
        Prayer = 1,
        Events = 2,
        Announcments = 3
    }
    public enum SubViewMasjidDetailsPrayer
    {
        Daily = 0,
        Weekly = 1,
        Jummah = 2,
        Preferences = 3,
        Iqama = 4,
        Yearly = 5
    }
    public enum ChatTabs
    {
        Contacts = 0,
        Single = 1,
        Group = 2,
        Rental = 3,
        Event = 4
    }
    public enum SubViewAccEditModes
    {
        Default = 0,
        Select = 1,
        Details = 2
    }

    public enum SubViewEventEditModes
    {
        Default = 0,
        Select = 1,
        Details = 2
    }

    public enum SubViewMasjidEditModes
    {
        Default = 0,
        Select = 1,
        Details = 2
    }

    public enum SubViewStudentEditModes
    {
        Default = 0,
        Select = 1,
        Details = 2
    }


    public enum SubViewTeacherEditModes
    {
        Default = 0,
        Select = 1,
        Details = 2
    }

    public enum SubViewCourseEditModes
    {
        Default = 0,
        Select = 1,
        Details = 2
    }

    public enum SubViewTermEditModes
    {
        Default = 0,
        Select = 1,
        Details = 2
    }

    public enum SubViewSectionEditModes
    {
        Default = 0,
        Select = 1,
        Details = 2
    }

    public enum SubViewTimeslotEditModes
    {
        Default = 0,
        Select = 1,
        Details = 2
    }

    public enum SubViewClassroomEditModes
    {
        Default = 0,
        Select = 1,
        Details = 2
    }

    public enum SubViewAsignmentEditModes
    {
        Default = 0,
        Select = 1,
        Details = 2
    }

    public enum SubViewAttendanceEditModes
    {
        Default = 0,
        Select = 1,
        Details = 2
    }
}
