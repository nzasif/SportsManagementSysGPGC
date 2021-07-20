using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace SportsManagementSysGPGC.utils
{
    public static class Constants
    {
        public static string css_error = "alert alert-danger alert-dismissible fade show";
        public static string css_success = "alert alert-success alert-dismissible fade show";

        public static string[] extentions = new string[]
        {
            ".jpg",
            ".JPG",
            ".png",
            ".PNG",
            ".jpeg",
            ".JPEG"
        };
    }
    public static class ViewModels
    {
        public static List<string> GameTypes = new List<string>
        {
            "",
            "Cricket",
            "Football",
            "Hockey",
            "Vollyball",
            "Badminton",
            "Boxing",
            "Tennis",
            "Judo",
            "Karate",
            "Swimming",
            "Table Tennis",
            "Squash",
            "Rugby",
            "Basketball",
            "Bodybuilding",
            "Chess",
            "Kabaddi"
        };

        public static List<string> MatchStatus = new List<string>
        {
            "",
            "Won",
            "Lost",
            "Draw"
        };
    }

    public class MatchesDropDownList
    {
        public int MatchId { get; set; }
        public string TextViewField { get; set; }
    }

    public class PlayersDropDownList
    {
        public int PlayerId { get; set; }
        public string TextViewField { get; set; }
    }

    public class AssetsAssignmentModel
    {
        public int assetId { get; set; }
        public string TextViewField { get; set; }
    }
}