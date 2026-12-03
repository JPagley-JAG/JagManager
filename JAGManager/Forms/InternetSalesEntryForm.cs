using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Text;
using System.Windows.Forms;

namespace JAGManager.Forms
{
    public partial class InternetSalesEntryForm : MicroFour.StrataFrame.UI.Windows.Forms.StandardForm
    {
        public InternetSalesEntryForm(DateTime startDateValue, DateTime endDateValue)
        {
            InitializeComponent();

            this._StartDateValue = startDateValue;
            this._EndDateValue = endDateValue;
        }

        private DateTime _StartDateValue;
        private DateTime _EndDateValue;


        private void InternetSalesEntryForm_Load(object sender, EventArgs e)
        {
            this.uctlInternetSalesEdit1.Init();
            //this.uctlInternetSalesEdit1.FillByPrimaryKeyValue(1);
            this.uctlInternetSalesGrid1.Init();
            this.uctlInternetSalesGrid1.FillByUserLocationsPermissions(this._StartDateValue, this._EndDateValue);
        }

        private void uctlInternetSalesGrid1_Navigated(object sender, UserControls.uctlInternetSalesGrid.GridEventArgs e)
        {
            using (BusinessObjects.InternetSalesBO loBO = new BusinessObjects.InternetSalesBO())
            {
                loBO.FillByPrimaryKey(e.PK);
                if (loBO.Count > 0)
                {
                    DateTime loFirstDayOfMonth = new DateTime(loBO.is_MonthDate.Year, loBO.is_MonthDate.Month, 1);
                    DateTime loLastDayOfMonth = loFirstDayOfMonth.AddMonths(1).AddDays(-1);
                    this.uctlInternetSalesEdit1.FillByPrimaryKeyValueAndSetCalculationDateRange(e.PK, loFirstDayOfMonth, loLastDayOfMonth);
                }
            }
        }

        private void uctlInternetSalesEdit1_BOEditing(object sender, EventArgs e)
        {
            this.uctlInternetSalesGrid1.Enabled = false;
        }

        private void uctlInternetSalesEdit1_BOSaved(object sender, UserControls.uctlInternetSalesEdit.BOEventArgs e)
        {
            this.uctlInternetSalesGrid1.FillByUserLocationsPermissions(this._StartDateValue, this._EndDateValue);
            this.uctlInternetSalesGrid1.Enabled = true;
            this.uctlInternetSalesGrid1.ResetRowFocus(e.PK);
        }

        private void uctlInternetSalesEdit1_BOUndo(object sender, EventArgs e)
        {
            this.uctlInternetSalesGrid1.Enabled = true;
        }

 
    }
}