using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace JAGManager.Classes
{
    class SpiffItem
    {
        public SpiffItem(object pk, object cashAmount, object amount, object customerName, object stockNumber, object note)
        {
            this.PK = pk;
            this.CashAmount = cashAmount;
            this.Amount = amount;
            this.CustomerName = customerName;
            this.StockNumber = stockNumber;
            this.Note = note;
        }
        
        #region Properties

        public object PK { get; set; }
        public object CashAmount { get; set; }
        public object Amount { get; set; }
        public object CustomerName { get; set; }
        public object StockNumber { get; set; }
        public object Note { get; set; }

        #endregion
    }
}