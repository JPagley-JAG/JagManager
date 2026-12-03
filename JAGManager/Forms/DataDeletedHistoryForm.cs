using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Text;
using System.Windows.Forms;

namespace JAGManager.Forms
{
    public partial class DataDeletedHistoryForm : MicroFour.StrataFrame.UI.Windows.Forms.StandardForm
    {
        public DataDeletedHistoryForm()
        {
            InitializeComponent();
        }

        public DataDeletedHistoryForm(int parentPK, string tableName)
        {
            InitializeComponent();
            this.dataDeletedViewBO1.FillByParentPKAndTableName(parentPK, tableName);
        }

        //public DataDeletedHistoryForm(int parentPK, string tableName1, string tableName2)
        //{
        //    InitializeComponent();
        //    this.dataDeletedViewBO1.FillByParentPKAndTableNames(parentPK, tableName1, tableName2);
        //}

        public DataDeletedHistoryForm(string tableName)
        {
            InitializeComponent();
            this.dataDeletedViewBO1.FillByUserLocationsPermissionsAndOrderByDeletedAtDESC(tableName);
        }


        private void DataDeletedHistoryForm_Load(object sender, EventArgs e)
        {
            this.gridControl1.DataSource = this.dataDeletedViewBO1.CurrentDataTable;
        }

        private void SetGridControlProperties()
        {
            // Configure grid control not to auto select the first row
            this.gridView1.OptionsSelection.EnableAppearanceFocusedCell = false;
            this.gridView1.OptionsSelection.EnableAppearanceFocusedRow = false;
            this.gridView1.OptionsSelection.EnableAppearanceHideSelection = false;
            this.gridView1.OptionsSelection.MultiSelect = false;
        }

        private void bbtnPrintPreview_ItemClick(object sender, DevExpress.XtraBars.ItemClickEventArgs e)
        {
            //DevExpress.XtraPrinting.PrintHelper.ShowPreview(gridControl1);
            this.gridControl1.ShowPrintPreview();

        }




    }
}
