using JAGManager.Classes;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Text;
using System.Windows.Forms;

namespace JAGManager.Forms
{
    public partial class SalesCompensationExportForm : MicroFour.StrataFrame.UI.Windows.Forms.StandardForm
    {
        public SalesCompensationExportForm()
        {
            InitializeComponent();
        }

        private void bbtnFillByDateRange_ItemClick(object sender, DevExpress.XtraBars.ItemClickEventArgs e)
        {
             if (this.bedtStartDate.EditValue == null || this.bedtEndDate.EditValue == null)
            {
                DevExpress.XtraEditors.XtraMessageBox.Show("Invalid dates for Date Range!", GlobalVariablesConstants.MSG_MESSAGE_BOX_TITLE, MessageBoxButtons.OK, MessageBoxIcon.Stop);
                return;
            }

            try
            {  

                // Fill the BO datatable and assigned it to the grid control
                this.salesCompensationExportViewBO1.FillByPayrollDateRange((DateTime)this.bedtStartDate.EditValue, (DateTime)this.bedtEndDate.EditValue);

                if (this.salesCompensationExportViewBO1.Count == 0)
                {
                    DevExpress.XtraEditors.XtraMessageBox.Show("No records to be found!", GlobalVariablesConstants.MSG_MESSAGE_BOX_TITLE, MessageBoxButtons.OK, MessageBoxIcon.Stop);
                    return;
                }

                //MessageBox.Show(string.Format("Records = {0}", this.salesCompensationExportViewBO1.Count));
                DevExpress.XtraEditors.XtraMessageBox.Show(string.Format("You are about to load {0} records.  This may take a few moments.", this.salesCompensationExportViewBO1.Count), GlobalVariablesConstants.MSG_MESSAGE_BOX_TITLE, MessageBoxButtons.OK, MessageBoxIcon.Information);
 
                this.Cursor = Cursors.WaitCursor;

                this.salesCompensationExportViewBO1.FillUnboundDataTable();

                //this.salesCompensationViewBO1.FillByUserLocationsPermissionsAndPayrollDateRange((DateTime)this.bedtStartDate.EditValue, (DateTime)this.bedtEndDate.EditValue);
                this.gridControl1.DataSource = this.salesCompensationExportViewBO1.UnboundDataTable;

                this.Cursor = Cursors.Default;
            }
            catch
            {
                this.Cursor = Cursors.Default;
            }

            // Raise event
            //this.OnFillByDateRange(this, new System.EventArgs());
        }

        private void bbtnPrintPreview_ItemClick(object sender, DevExpress.XtraBars.ItemClickEventArgs e)
        {
            this.gridControl1.ShowPrintPreview();
        }
    }
}