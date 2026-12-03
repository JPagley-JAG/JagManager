using DevExpress.XtraGrid.Columns;
using DevExpress.XtraGrid.Views.Grid;
using JAGManager.BusinessObjects;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Text;
using System.Windows.Forms;

namespace JAGManager.Forms
{
    public partial class SpiffsApprovalForm : MicroFour.StrataFrame.UI.Windows.Forms.StandardForm
    {
        public SpiffsApprovalForm()
        {
            InitializeComponent();
            this.uctlSpiffsEditGrid1.Init();
            this.uctlSpiffsEditGrid1.FillByUserPermissionsIsNotApproved();
        }

        private void SpiffsApprovalForm_FormClosing(object sender, FormClosingEventArgs e)
        {
            //this.uctlSpiffsApprovalEdit1.SendBonusCheckApprovedEmails();
        }

        private void SpiffsApprovalForm_Load(object sender, EventArgs e)
        {

        }

    }
}