using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Drawing;
using System.Data;
using System.Text;
using System.Windows.Forms;
using JAGManager.BusinessObjects;

namespace JAGManager.UserControls
{
    public partial class uctlSalesCompensationDetailsViewGrid : MicroFour.StrataFrame.UI.Windows.Forms.UserControl
    {
        public uctlSalesCompensationDetailsViewGrid()
        {
            InitializeComponent();


            //using (SalesCompensationDetailsViewBO loBO = new SalesCompensationDetailsViewBO())
            //{
            //    foreach (SalesCompensationDetailsBO loItemBO in scDetailsBO.GetEnumerable())
            //    {
            //        //WHERE     (scd_PK <> 13) AND (sc_sp_PK = 4) AND (scd_DealNumber = N'12345')
            //        // Frosty Snowman
            //        //loBO.FillBySalesPersonDuplicateDealNumber(13, 4, "12345");
            //        Console.WriteLine(string.Format("{0} {1} {2}", loItemBO.scd_PK, sc_sp_PK, loItemBO.scd_DealNumber));
            //        loBO.FillBySalesPersonDuplicateDealNumber(loItemBO.scd_PK, sc_sp_PK, loItemBO.scd_DealNumber);
            //        if (loBO.Count > 0)
            //            .loBO.CurrentDa
            //            Queries.DisplayGridView(loBO.CurrentDataTable, "Duplicate Deal Numbers");
            //        //MessageBox.Show("Duplicate Deal Number");
            //    }
            //}

        }

        public void Init()
        {
            // Method added for consistency across all user controls
        }

        public void FillByDataTable(DataTable dt)
        {
            this.gridControl1.DataSource = dt;
        }

        private void bbtnPrintPreview_ItemClick(object sender, DevExpress.XtraBars.ItemClickEventArgs e)
        {
            this.gridControl1.ShowPrintPreview();
        }
    }
}
