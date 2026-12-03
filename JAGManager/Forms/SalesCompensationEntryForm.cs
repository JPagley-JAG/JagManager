using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Text;
using System.Windows.Forms;

namespace JAGManager.Forms
{
    public partial class SalesCompensationEntryForm : MicroFour.StrataFrame.UI.Windows.Forms.StandardForm
    {
        #region Constructors

        public SalesCompensationEntryForm()
        {
            InitializeComponent();
        }

        public SalesCompensationEntryForm(int primaryKeyValue)
        {
            InitializeComponent();

            this._PrimaryKeyValue = primaryKeyValue;
        }

        #endregion
 
        #region Private Fields

        int _PrimaryKeyValue = 0;

        #endregion

        private void SalesCompensatoinEntryForm_Load(object sender, EventArgs e)
        {
            // Initialize user controls
            this.uctlSalesCompensationEdit1.Init();
            this.uctlSalesCompensationGrid1.Init();
            this.uctlSpiffsViewGrid1.Init();
            this.uctlSpiffsViewGrid1.FillByUserLocationsPermissionsApprovedSpiffsNotImported();
            //this.Text = String.Format("{0} - Job Number {1}", this.Text, _ProjectPK);
            //this.uctlSalesCompensationGrid1.FillByUserLocationsPermissions();
            
            //if (this._PrimaryKeyValue != 0)
            //{
            //    this.uctlSalesCompensationEdit1.FillByPrimaryKeyValue(this._PrimaryKeyValue); //, this._ProjectPK);
            //}
        }

        private void uctlSalesCompensationGrid1_Navigated(object sender, UserControls.uctlSalesCompensationGrid.GridEventArgs e)
        {
            this.uctlSalesCompensationEdit1.FillByPrimaryKeyValue(e.PK);
        }

        private void uctlSalesCompensationEdit1_BOEditing(object sender, EventArgs e)
        {
            this.uctlSalesCompensationGrid1.Enabled = false;
        }

        private void uctlSalesCompensationEdit1_BOSaved(object sender, UserControls.uctlSalesCompensationEdit.BOEventArgs e)
        {
            this.uctlSalesCompensationGrid1.FillByUserLocationsPermissionsAndPayrollDateRange();
            this.uctlSalesCompensationGrid1.Enabled = true;
            this.uctlSalesCompensationGrid1.ResetRowFocus(e.PK);
        }

        private void uctlSalesCompensationEdit1_BOUndo(object sender, EventArgs e)
        {
            this.uctlSalesCompensationGrid1.Enabled = true;
        }

        private void uctlSalesCompensationGrid1_ImportSpiffStart(object sender, EventArgs e)
        {
            this.Cursor = Cursors.WaitCursor;
        }

        private void uctlSalesCompensationGrid1_ImportSpiffEnd(object sender, EventArgs e)
        {
            this.Cursor = Cursors.Default;
        }

        private void uctlSalesCompensationGrid1_EmailReportStart(object sender, EventArgs e)
        {
            this.Cursor = Cursors.WaitCursor;
        }

        private void uctlSalesCompensationGrid1_EmailReportEnd(object sender, EventArgs e)
        {
            this.Cursor = Cursors.Default;
        }

        private void uctlSalesCompensationGrid1_FillByDateRange(object sender, EventArgs e)
        {

        }

        private void uctlSalesCompensationGrid1_GridEditing(object sender, EventArgs e)
        {
            this.uctlSalesCompensationEdit1.Enabled = false;
        }

        private void uctlSalesCompensationGrid1_GridSave(object sender, EventArgs e)
        {
            this.uctlSalesCompensationEdit1.Enabled = true;
        }


    }
}