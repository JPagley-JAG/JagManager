using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace JAGManager.Classes
{
    class SalesCompensationItem
    {
        public SalesCompensationItem(object pk, object payrollHours)
        {
            this.PK = pk;
            this.PayrollHours = payrollHours;            
        }
        
        #region Properties

        public object PK { get; set; }
        public object PayrollHours { get; set; }
     
        #endregion
    }
}
