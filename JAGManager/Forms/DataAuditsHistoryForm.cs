using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Text;
using System.Windows.Forms;
using MicroFour.StrataFrame.Security;

namespace JAGManager.Forms
{
    public partial class DataAuditsHistoryForm : MicroFour.StrataFrame.UI.Windows.Forms.StandardForm
    {
        #region Constructors
        
        public DataAuditsHistoryForm()
        {
            InitializeComponent();
            Init();
        }
        //public DataAuditsHistoryForm(int userBenefitsHoursPK, int journalPK)
        //{
        //    InitializeComponent();
        //    FillByPK(userBenefitsHoursPK, journalPK);
        //}
        public DataAuditsHistoryForm(int recordPK, string tableName)
        {
            InitializeComponent();
            FillByRecordPKAndTableName(recordPK, tableName);
        }

        #endregion

        #region Private Properties

        #endregion

        #region Event Handlers

        private void bbtnPrintPreviewGrid_ItemClick(object sender, DevExpress.XtraBars.ItemClickEventArgs e)
        {
        }

        #endregion

        #region Methods

        private void FillByRecordPKAndTableName(int recordPK, string tableName)
        {

            dataAuditsViewBO1.FillByRecordPKAndTableName(recordPK, tableName);

            if (this.dataAuditsViewBO1.Count > 0)
            {
                gridControl1.DataSource = this.dataAuditsViewBO1.CurrentDataTable;
            }

            //grpAdmin.Visible = false;
            //uctlSearchCriteria1.Visible = false;
            gridControl1.Dock = DockStyle.Fill;
        }


        //private void FillByPK(int userBenefitsHoursPK, int journalPK)
        //{
        //    if (userBenefitsHoursPK > 0)
        //    {
        //        this.dataAuditsViewBO1.FillByUserBenefitsHoursPK(userBenefitsHoursPK);
        //    }
        //    else if (journalPK > 0)
        //    {
        //        this.dataAuditsViewBO1.FillByJournalPK(journalPK);
        //    }

        //    if (this.dataAuditsViewBO1.Count > 0)
        //    {
        //        gridControl1.DataSource = this.dataAuditsViewBO1.CurrentDataTable;
        //    }

        //    grpAdmin.Visible = false;
        //    uctlSearchCriteria1.Visible = false;
        //    gridControl1.Dock = DockStyle.Fill;

        //}

        private void Init()
        {

            //uctlSearchCriteria1.Init();

            //if (MicroFour.StrataFrame.Security.SecurityBasics.CurrentUser.IsAdministrator)
            //{ grpAdmin.Visible = true; }

            gridView1.OptionsView.ShowAutoFilterRow = true;

            this.InitGridControl();

        }

        private void InitGridControl()
        {
            // Configure grid control not to auto select the first row
            this.gridView1.OptionsSelection.EnableAppearanceFocusedCell = false;
            this.gridView1.OptionsSelection.EnableAppearanceFocusedRow = false;
            this.gridView1.OptionsSelection.EnableAppearanceHideSelection = true;
            this.gridView1.OptionsSelection.MultiSelect = true;

            // Initialize the View's properties
            this.gridView1.OptionsCustomization.AllowColumnMoving = false;
            this.gridView1.OptionsCustomization.AllowColumnResizing = true;
            this.gridView1.OptionsCustomization.AllowRowSizing = true;
            this.gridView1.OptionsCustomization.AllowSort = false;
        }

        #endregion

        private void bbtnPrintPreview_ItemClick(object sender, DevExpress.XtraBars.ItemClickEventArgs e)
        {
            //DevExpress.XtraPrinting.PrintHelper.ShowPreview(gridControl1);
            this.gridControl1.ShowPrintPreview();
        }


    }
}