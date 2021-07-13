using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace SportsManagementSysGPGC.utils
{
    public static class ViewModels
    {
        public static List<string> GameTypes = new List<string>
        {
            "",
            "Cricket",
            "Football",
            "Hockey",
            "Vollyball",
            "Bandmenton",
            "Boxing"
        };

        public static List<string> MatchStatus = new List<string>
        {
            "",
            "Won",
            "Lost",
            "Draw"
        };
    }

    public class PlayersDropDownList
    {
        public int PlayerId { get; set; }
        public string TextViewField { get; set; }
    }
}