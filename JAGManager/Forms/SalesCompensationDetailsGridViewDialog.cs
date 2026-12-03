using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Text;
using System.Windows.Forms;

namespace JAGManager.Forms
{
    public partial class SalesCompensationDetailsGridViewDialog : MicroFour.StrataFrame.UI.Windows.Forms.StandardForm
    {
        public SalesCompensationDetailsGridViewDialog(string titleCaption, DataTable dt)
        {
            InitializeComponent();

            this.Text = titleCaption;
            this.uctlSalesCompensationDetailsViewGrid1.Init();
            this.uctlSalesCompensationDetailsViewGrid1.FillByDataTable(dt);
        }
    }
}