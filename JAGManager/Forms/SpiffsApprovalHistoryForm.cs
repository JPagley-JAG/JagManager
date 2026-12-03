using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Text;
using System.Windows.Forms;

namespace JAGManager.Forms
{
    public partial class SpiffsApprovalHistoryForm : MicroFour.StrataFrame.UI.Windows.Forms.StandardForm
    {
        public SpiffsApprovalHistoryForm()
        {
            InitializeComponent();
            this.uctlSpiffsViewGrid1.Init();
            this.uctlSpiffsViewGrid1.FillByUserPermissionsIsApproved();
        }
    }
}