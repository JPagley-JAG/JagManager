using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using MicroFour.StrataFrame.Tools;

namespace JAGManager.Classes
{
    public class GlobalEnums
    {
        
        /// <summary>
        /// Every grid in the system has an enumerator assigned to it
        /// to be able to identify it when querying info about it on a form 
        /// or data stored about it in the database.
        /// </summary>
        public enum FormGridID
        {
            None = 0,
            uctlSpiffsViewGrid = 1
        }

        public enum GridViewColumnItemType
        {
            itToday,
            itThisMonth,
            itDateRange,
            itLast4Weeks
        }

        public enum SalesPersonDepartment
        {
            [EnumDisplayValue("BDC")]
                BDC = 0,
            [EnumDisplayValue("Parts")]
                Parts = 1,
            [EnumDisplayValue("Service")]
                Service = 2,
            [EnumDisplayValue("Finance")]
                Finance = 3,
            [EnumDisplayValue("Sales")]
                Sales = 4
        }

    }
}
