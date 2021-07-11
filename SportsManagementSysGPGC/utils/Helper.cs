using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace SportsManagementSysGPGC.utils
{
    public class Helper
    {
        public static DateTime parseDate(string date)
        {
            try
            {
                string[] darray = date.Split('/');

                int d = int.Parse(darray[0]);
                int m = int.Parse(darray[1]);
                int y = int.Parse(darray[2]);

                return new DateTime(y, m, d).Date;
            }
            catch (Exception e)
            {
                return DateTime.Now.Date;
            }
        }
    }
}