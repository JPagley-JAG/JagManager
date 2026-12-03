using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Drawing;
using System.Data;
using System.Text;
using System.Windows.Forms;
using DevExpress.XtraGrid.Views.Grid;
using JAGManager.BusinessObjects;
using DevExpress.XtraGrid.Columns;
using JAGManager.Forms;
using JAGManager.Classes;
using System.Collections;
using JAGManager.Reports;
using DevExpress.XtraGrid;

namespace JAGManager.UserControls
{
    public partial class uctlSpiffsEditGrid : MicroFour.StrataFrame.UI.Windows.Forms.UserControl
    {
        public uctlSpiffsEditGrid()
        {
            InitializeComponent();
        }

        #region Event Args Class

        public class GridEventArgs : EventArgs
        {

            // Class Properties
            private bool _isTrueFalse;
            public bool IsTrueFalse
            {
                get { return _isTrueFalse; }
                //set { _SearchDBKey  value; }
            }

            // Class Constructor
            public GridEventArgs(bool isTrueFalse)
            {
                _isTrueFalse = isTrueFalse;
            }

        }

        #endregion


        //public delegate void EventHandler(object sender, EventArgs e);
        public delegate void GridEventHandler(object sender, GridEventArgs e);

        public event GridEventHandler Navigated;
        protected virtual void OnNavigated(GridEventArgs e)
        {
            if (Navigated != null)
            { Navigated(this, e); }
        }


        #region Private Fields

        private SpiffsBO _SpiffsBO_Original = new SpiffsBO();
        string _UserDisplayName; // this.GetUserDisplayName(MicroFour.StrataFrame.Security.SecurityBasics.CurrentUser.UserPK);

        #endregion

        #region Methods

        //public void FillByUserPermissionsIsApproved()
        //{
        //    this.spiffsBO1.FillByUserLocationsPermissionsIsApproved();

        //    this.SetFormControlsEditingState(false);

        //    this.bbtnEdit.Visibility = DevExpress.XtraBars.BarItemVisibility.Never;
        //    this.bbtnNew.Visibility = DevExpress.XtraBars.BarItemVisibility.Never;
        //    this.bbtnSave.Visibility = DevExpress.XtraBars.BarItemVisibility.Never;
        //    this.bbtnUndo.Visibility = DevExpress.XtraBars.BarItemVisibility.Never;

        //    this.gridView1.OptionsView.ShowAutoFilterRow = true;
        //}

        public void FillByUserPermissionsIsNotApproved()
        {
            //this.spiffsBO1.FillByUserLocationsPermissionsIsNotApproved();
            //this.gridControl1.DataSource = this.spiffsBO1.CurrentDataTable;


            this.spiffsViewBO1.FillByUserLocationsPermissionsIsNotApproved();
            this.gridControl1.DataSource = this.spiffsViewBO1.CurrentDataTable;
 
            //Classes.Queries.DisplayGridView(this.spiffsBO1.CurrentDataTable, "Spiffs");

            this.SetFormControlsEditingState(false);

            this.gridControl1.UseEmbeddedNavigator = true;
        }


        private string GetUserDisplayName(int userPK)
        {
            using (SFSUsersViewBO loBO = new SFSUsersViewBO())
            {
                loBO.FillByUserPK(userPK);
                if (loBO.Count == 1)
                {
                    return loBO.us_DisplayName;
                }
                else
                {
                    return "Unknown";
                }
            }
        }


        public void Init()
        {
            // Instantiate the user details view BO class
            //using (SFSUsersViewBO loBO = new SFSUsersViewBO())
            //{
            //    // Attempt to fill the BO
            //    loBO.FillAll();

                // Setup the Created By combo box to display all user names
                //this.pwpsr_CreatedBy_us_PK_ComboBox.DisplayMember = UsersDetailsViewBO.UsersDetailsViewBOFieldNames.us_DisplayName.ToString();
                //this.pwpsr_CreatedBy_us_PK_ComboBox.ValueMember = UsersDetailsViewBO.UsersDetailsViewBOFieldNames.us_pk.ToString();
                //this.pwpsr_CreatedBy_us_PK_ComboBox.DataSource = loBO.CurrentDataTable;

                //// Setup the Modified By combo box to display all user names
                //this.pwpsr_ModifiedBy_us_PK_ComboBox.DisplayMember = UsersDetailsViewBO.UsersDetailsViewBOFieldNames.us_DisplayName.ToString();
                //this.pwpsr_ModifiedBy_us_PK_ComboBox.ValueMember = UsersDetailsViewBO.UsersDetailsViewBOFieldNames.us_pk.ToString();
                //this.pwpsr_ModifiedBy_us_PK_ComboBox.DataSource = loBO.CurrentDataTable;

                this._UserDisplayName = this.GetUserDisplayName(MicroFour.StrataFrame.Security.SecurityBasics.CurrentUser.UserPK);
                
                //this.repositoryItemLookUpEditUsers.DataSource = loBO.CurrentDataTable;

                // Determine if user has RBS permissions to enable editing
                if (GlobalMethods.ValidatePermission("Bonus Check Approval Edit", false))
                {
                    this.colspif_IsApproved.OptionsColumn.AllowEdit = true;
                }

                // Determine if user has RBS permissions to enable editing
                //if (GlobalMethods.ValidatePermission("Bonus Check Verification Edit", false) ||
                //   GlobalMethods.ValidatePermission("Bonus Check Verification Edit All", false))
                //{
                //    this.colspif_IsVerified.OptionsColumn.AllowEdit = true;
                //}

            //}

            //using (SalesPeopleViewBO loViewBO = new SalesPeopleViewBO())
            //{
            //    loViewBO.FillAll();
            //    this.repositoryItemLookUpEditSalesPeople.DataSource = loViewBO.CurrentDataTable;
            //}

            this.InitGridControl();
        }

        private void InitGridControl()
        {
            // Selection settings - Configure grid control not to auto select the first row
            this.gridView1.OptionsSelection.EnableAppearanceFocusedCell = false;
            this.gridView1.OptionsSelection.EnableAppearanceFocusedRow = false;
            this.gridView1.OptionsSelection.EnableAppearanceHideSelection = false;

            this.gridView1.OptionsSelection.MultiSelect = true;
            //this._IsGridControlConfigureForSelection = false;

            //this.colspif_IsApproved.OptionsColumn.AllowFocus = false;
            //this.colspif_Note.OptionsColumn.AllowFocus = false;


            // Behavior settings
            //List<string> loMemoExEditRepoList = new List<string>();
            //loMemoExEditRepoList.Add(ProjectsShippingOrdersBO.ProjectsShippingOrdersBOFieldNames.pso_EmailRecipients.ToString());
            //DevExpressMethods.SetGridColumnsReadOnlyPropertiesForMemoExEditRepository(this.gridView1, loMemoExEditRepoList);

            //this.colspif_Delete.Caption = " ";

        }


        private void SetFormControlsEditingState(bool isEdit)
        {

            // Determine if BO has no records
            if (this.spiffsViewBO1.Count > 0)
            {
                this.bbtnEdit.Enabled = !isEdit;
                this.bbtnApproveAll.Enabled = !isEdit;
                this.bbtnPrintPreviewCashReceivedReport.Enabled = !isEdit;
                this.bbtnDeletedBonusChecks.Enabled = !isEdit;
            }
            else
            {               
                this.bbtnEdit.Enabled = false;
                this.bbtnApproveAll.Enabled = false;
                this.bbtnPrintPreviewCashReceivedReport.Enabled = false;
                this.bbtnDeletedBonusChecks.Enabled = false;
                this.gridView1.OptionsBehavior.Editable = false;
             }

            this.bbtnNew.Enabled = !isEdit;
            this.bbtnSave.Enabled = isEdit;
            this.bbtnUndo.Enabled = isEdit;

            this.gridView1.OptionsBehavior.Editable = isEdit;
            this.gridView1.OptionsBehavior.ReadOnly = !isEdit;

            //this.colspif_IsApproved.OptionsColumn.AllowFocus = isEdit;
            //this.colspif_Note.OptionsColumn.AllowFocus = isEdit;
            //this.colspif_Amount.OptionsColumn.AllowFocus = isEdit;
        }

        #endregion

        #region Event Handlers

        private void bbtnDeletedBonusChecks_ItemClick(object sender, DevExpress.XtraBars.ItemClickEventArgs e)
        {
            // Instantiate and show the form
            using (DataDeletedHistoryForm loDlg = new DataDeletedHistoryForm(this.spiffsBO1.TableName))
            {
                loDlg.ShowDialog();
            }
        }

        private void bbtnEdit_ItemClick(object sender, DevExpress.XtraBars.ItemClickEventArgs e)
        {
            // Determine if bo has records
            if (this.spiffsBO1.Count > 0)
            {
                // Before editing make a copy of the current details records for later use 
                this._SpiffsBO_Original.CopyDataFrom(this.spiffsBO1, MicroFour.StrataFrame.Business.BusinessCloneDataType.ClearAndFillFromCompleteTable);
            }

            this.SetFormControlsEditingState(true);
        }

        private void bbtnSave_ItemClick(object sender, DevExpress.XtraBars.ItemClickEventArgs e)
        {
            this.SaveRecord();
        }

        private void SaveRecord()
        {
            try
            {
                this.Cursor = Cursors.WaitCursor;

                //this.gridView.CloseEditor();
                System.Collections.ArrayList loSpiffItemsList = this.GetApprovalSpiffList();
                //string loRecord;

                using (SpiffsBO loBO = new SpiffsBO())
                {
                    foreach (Classes.SpiffItem loSpiffItem in loSpiffItemsList)
                    {
                        //_UsersTable.Rows.Add(new object[] { loGroupItem.PK, loGroupItem.Description, loGroupItem.IsDepartment, loGroupItem.IsGroup, 0 });

                        loBO.FillByPrimaryKey((int)loSpiffItem.PK);

                        if (loBO.Count == 1)
                        {
                               //loRecord = string.Format("PK = {0}", loBOItem.spif_PK);
                                //MessageBox.Show(loRecord);
                                loBO.Edit();

                                if (loSpiffItem.Amount == DBNull.Value)
                                {
                                    loBO.spif_Amount = 0; 
                                }
                                else
                                {
                                    loBO.spif_Amount = (decimal)loSpiffItem.Amount;
                                }

                                if (loSpiffItem.CashAmount == DBNull.Value)
                                {
                                    loBO.spif_CashAmount = 0;
                                }
                                else
                                {
                                    loBO.spif_CashAmount = (decimal)loSpiffItem.CashAmount;
                                }

                                if (loSpiffItem.CustomerName == DBNull.Value)
                                {
                                    loBO.spif_CustomerName = string.Empty;
                                }
                                else
                                {
                                    loBO.spif_CustomerName = loSpiffItem.CustomerName.ToString();
                                }

                                if (loSpiffItem.StockNumber == DBNull.Value)
                                {
                                    loBO.spif_StockNumber = string.Empty;
                                }
                                else
                                {
                                    loBO.spif_StockNumber = loSpiffItem.StockNumber.ToString();
                                }

                                if (loSpiffItem.Note == DBNull.Value)
                                {
                                    loBO.spif_Note = string.Empty;
                                }
                                else
                                {
                                    loBO.spif_Note = loSpiffItem.Note.ToString();
                                }

                                loBO.spif_IsApproved = true;
                                loBO.spif_PayrollDate = CalendarMethods.GetSunday(DateTime.Now);
                                loBO.spif_ApprovedAt = DateTime.Now;
                                loBO.spif_ApprovedBy_us_PK = MicroFour.StrataFrame.Security.SecurityBasics.CurrentUser.UserPK;
                                loBO.spif_ModifiedAt = DateTime.Now;
                                loBO.spif_ModifiedByName = this._UserDisplayName;

                                loBO.Save();
                          

                        }
                    }  

                }

                //if (this.spiffsBO1.Save() == MicroFour.StrataFrame.Data.SaveUndoResult.Success)
                //    this.SendBonusCheckApprovedEmails();

                this.SetFormControlsEditingState(false);

                this.FillByUserPermissionsIsNotApproved();

            }
            catch (Exception)
            {

                throw;
            }
            finally
            {
                this.Cursor = Cursors.Default;
            }
 
        }
        private void SaveRecordByBO()
        {
            try
            {
                this.Cursor = Cursors.WaitCursor;

                //this.gridView.CloseEditor();
                System.Collections.ArrayList loSpiffPKList = this.GetApprovalSpiffList();
                //string loRecord;

                using (SpiffsBO loBO = new SpiffsBO())
                {
                    loBO.FillByPrimaryKeyValuesList(loSpiffPKList);

                    if (loBO.Count > 0)
                    {
                        foreach (SpiffsBO loBOItem in loBO.GetEnumerable())
                        {
                            //loRecord = string.Format("PK = {0}", loBOItem.spif_PK);
                            //MessageBox.Show(loRecord);
                            loBOItem.Edit();
                            loBOItem.spif_IsApproved = true;
                            loBOItem.spif_PayrollDate = CalendarMethods.GetSunday(DateTime.Now);
                            loBOItem.spif_ApprovedAt = DateTime.Now;
                            loBOItem.spif_ApprovedBy_us_PK = MicroFour.StrataFrame.Security.SecurityBasics.CurrentUser.UserPK;
                            loBOItem.spif_ModifiedAt = DateTime.Now;
                            loBOItem.spif_ModifiedByName = this._UserDisplayName;
                            loBOItem.Save();
                        }

                    }

                }

                //if (this.spiffsBO1.Save() == MicroFour.StrataFrame.Data.SaveUndoResult.Success)
                //    this.SendBonusCheckApprovedEmails();

                this.SetFormControlsEditingState(false);

                this.FillByUserPermissionsIsNotApproved();

            }
            catch (Exception)
            {

                throw;
            }
            finally
            {
                this.Cursor = Cursors.Default;
            }
 
        }

        private void bbtnUndo_ItemClick(object sender, DevExpress.XtraBars.ItemClickEventArgs e)
        {
            // Determine if bo has records
                //this.DeselectAll(this.gridView);

                this.gridControl1.DataSource = null;


                this.FillByUserPermissionsIsNotApproved();

                //this.spiffsBO1.Undo(MicroFour.StrataFrame.Business.BusinessUndoType.AllRows);

                //if (this.spiffsBO1.IsDirty) MessageBox.Show("Warning! Records are dirty.  Method: Undo Button Click()");


                //ToDo: Fill BO Here
                //this.spiffsBO1.FillByParentPrimaryKey(this._ProjectPK);

            this.SetFormControlsEditingState(false);
        }

        private void DeselectAll(DevExpress.XtraGrid.Views.Base.ColumnView View)
        {
            DevExpress.XtraGrid.Columns.GridColumn col = null;

            col = View.Columns.ColumnByFieldName(SpiffsViewBO.SpiffsViewBOFieldNames.spif_IsApproved.ToString()); //"it_IsMarkExported");

            if (col == null) return;

            View.BeginSort();
            try
            {
                // Obtain the number of data rows. 
                int dataRowCount = View.DataRowCount;
                // Traverse data rows and change the Price field values. 
                for (int i = 0; i < dataRowCount; i++)
                {
                    //object cellValue = View.GetRowCellValue(i, col);
                    //double newValue = Convert.ToDouble(cellValue) * 0.9;
                    View.SetRowCellValue(i, col, false);
                }
            }
            finally { View.EndSort(); }
        }



        private void gridView1_CellValueChanged(object sender, DevExpress.XtraGrid.Views.Base.CellValueChangedEventArgs e)
        {
            // Establish locals
            GridView loView = sender as GridView;
            bool loIsApproved;
            bool loIsVerified;
 
            if (e.Column.FieldName == SpiffsBO.SpiffsBOFieldNames.spif_IsApproved.ToString() ||
                e.Column.FieldName == SpiffsBO.SpiffsBOFieldNames.spif_Amount.ToString() ||
                e.Column.FieldName == SpiffsBO.SpiffsBOFieldNames.spif_CashAmount.ToString() ||
                e.Column.FieldName == SpiffsBO.SpiffsBOFieldNames.spif_IsEndOfMonth.ToString() ||
                e.Column.FieldName == SpiffsBO.SpiffsBOFieldNames.spif_Note.ToString() ||
                e.Column.FieldName == SpiffsBO.SpiffsBOFieldNames.spif_SaleDate.ToString() ||
                e.Column.FieldName == SpiffsBO.SpiffsBOFieldNames.spif_StockNumber.ToString() ||
                e.Column.FieldName == SpiffsBO.SpiffsBOFieldNames.spif_IsVerified.ToString())
            {
                GridColumn loModifiedAtCol = loView.Columns[SpiffsBO.SpiffsBOFieldNames.spif_ModifiedAt.ToString()];
                GridColumn loModifiedByUserCol = loView.Columns[SpiffsBO.SpiffsBOFieldNames.spif_ModifiedByName.ToString()];

                // Update modified fields when data row is changed
                loView.SetRowCellValue(e.RowHandle, loModifiedAtCol, DateTime.Now);
                loView.SetRowCellValue(e.RowHandle, loModifiedByUserCol, this._UserDisplayName);

            }

            // Determine what column was clicked
            if (e.Column.FieldName == SpiffsBO.SpiffsBOFieldNames.spif_IsApproved.ToString())
            {
 
                GridColumn loApprovedByUserCol = loView.Columns[SpiffsBO.SpiffsBOFieldNames.spif_ApprovedBy_us_PK.ToString()];
                GridColumn loApprovedAtCol = loView.Columns[SpiffsBO.SpiffsBOFieldNames.spif_ApprovedAt.ToString()];
                GridColumn loIsApprovedCol = loView.Columns[SpiffsBO.SpiffsBOFieldNames.spif_IsApproved.ToString()];
                GridColumn loPayrollDateCol = loView.Columns[SpiffsBO.SpiffsBOFieldNames.spif_PayrollDate.ToString()];
                
                loIsApproved = (bool)loView.GetRowCellValue(e.RowHandle, loIsApprovedCol);

                if (loIsApproved)
                {
                    // Update fields when this cell value has changed
                    loView.SetRowCellValue(e.RowHandle, loApprovedByUserCol, MicroFour.StrataFrame.Security.SecurityBasics.CurrentUser.UserPK);
                    loView.SetRowCellValue(e.RowHandle, loApprovedAtCol, DateTime.Now);
                    object loPayrollDate = CalendarMethods.GetSunday(DateTime.Now);
                    loView.SetRowCellValue(e.RowHandle, loPayrollDateCol, loPayrollDate);
                }
                else
                {
                    // Clear fields when this cell value has changed
                    loView.SetRowCellValue(e.RowHandle, loApprovedByUserCol, 0);
                    loView.SetRowCellValue(e.RowHandle, loApprovedAtCol, new DateTime(1800, 1, 1));
                    loView.SetRowCellValue(e.RowHandle, loPayrollDateCol, new DateTime(1800, 1, 1));
                }
            }

            // Determine what column was clicked
            if (e.Column.FieldName == SpiffsBO.SpiffsBOFieldNames.spif_IsVerified.ToString())
            {

                GridColumn loVerifiedByUserCol = loView.Columns[SpiffsBO.SpiffsBOFieldNames.spif_VerifiedBy_us_PK.ToString()];
                GridColumn loVerifiedAtCol = loView.Columns[SpiffsBO.SpiffsBOFieldNames.spif_VerifiedAt.ToString()];
                GridColumn loIsVerifiedCol = loView.Columns[SpiffsBO.SpiffsBOFieldNames.spif_IsVerified.ToString()];

                loIsVerified = (bool)loView.GetRowCellValue(e.RowHandle, loIsVerifiedCol);

                if (loIsVerified)
                {
                    // Update fields when this cell value has changed
                    loView.SetRowCellValue(e.RowHandle, loVerifiedByUserCol, MicroFour.StrataFrame.Security.SecurityBasics.CurrentUser.UserPK);
                    loView.SetRowCellValue(e.RowHandle, loVerifiedAtCol, DateTime.Now);
                }
                else
                {
                    // Clear fields when this cell value has changed
                    loView.SetRowCellValue(e.RowHandle, loVerifiedByUserCol, 0);
                    loView.SetRowCellValue(e.RowHandle, loVerifiedAtCol, new DateTime(1800, 1, 1));
                }
            }


        }
        
        private void gridView1_RowCellClick(object sender, RowCellClickEventArgs e)
        {
            // Determine what column was clicked
            if (e.Column.FieldName == "spif_DeleteIcon")
            {                
                GridColumn loPKCol = gridView1.Columns[SpiffsBO.SpiffsBOFieldNames.spif_PK.ToString()];

                object loPK = gridView1.GetRowCellValue(e.RowHandle, loPKCol);

                //object loPK = this.gridView1.GetRowCellValue(this.gridView1.FocusedRowHandle, SpiffsBO.SpiffsBOFieldNames.spif_PK.ToString());
                if (loPK != null) 
                {
                    this.DeleteRecord((int)loPK);
                }
            }

            // Determine what column was clicked
            //if (e.Column.FieldName == "spif_AuditCount_CustomField")
            //{
            //    // Get selected record key from grid and show changes
            //    object loPK = this.gridView1.GetRowCellValue(this.gridView1.FocusedRowHandle, SpiffsBO.SpiffsBOFieldNames.spif_PK.ToString());
            //    if (loPK != null)
            //    {
            //        // Instantiate and show the form
            //        using (DataAuditsHistoryForm dlg = new DataAuditsHistoryForm((int)loPK, this.spiffsBO1.TableName))
            //        {
            //            dlg.ShowDialog();
            //        }
            //    }
            //}
        }

        private void gridView1_ValidateRow(object sender, DevExpress.XtraGrid.Views.Base.ValidateRowEventArgs e)
        {
            // Establish locals
            //GridView loView = sender as GridView;
            //GridColumn loModifiedAtCol = loView.Columns[SpiffsBO.SpiffsBOFieldNames.spif_ModifiedAt.ToString()];
            //GridColumn loModifiedByUserCol = loView.Columns[SpiffsBO.SpiffsBOFieldNames.spif_ModifiedByName.ToString()];

            //// Update modified fields when data row is changed
            //loView.SetRowCellValue(e.RowHandle, loModifiedAtCol, DateTime.Now);
            //loView.SetRowCellValue(e.RowHandle, loModifiedByUserCol, this._UserDisplayName);
        }

        private void spiffsBO1_BeforeDelete(MicroFour.StrataFrame.Business.BeforeDeleteEventArgs e)
        {

        }

        private void spiffsBO1_BeforeSave(MicroFour.StrataFrame.Data.BeforeSaveUndoEventArgs e)
        {
            // Determine if the changes were made to the details. If so then save audit.
            if (this.spiffsBO1.IsDirtyByBOComparison(this._SpiffsBO_Original, this.spiffsBO1))
            {
                // Save changes to Auditing table
                this.spiffsBO1.SaveAuditByBOComparison(this._SpiffsBO_Original, this.spiffsBO1);
            }
        }

        #endregion

        private void repositoryItemButtonEditNote_ButtonPressed(object sender, DevExpress.XtraEditors.Controls.ButtonPressedEventArgs e)
        {
            // Get cell value
            object loNote = this.gridView1.GetRowCellValue(this.gridView1.FocusedRowHandle, SpiffsBO.SpiffsBOFieldNames.spif_Note.ToString());

            // Determine if cell is not empty
            if (loNote != null)
            {
                // Instantiate and show the form
                using (NotesDialog loDlg = new NotesDialog(loNote.ToString(), "Note"))
                {
                    // Determine if the user click the OK button on the form
                    if (loDlg.ShowDialog() == DialogResult.OK)
                    {
                        // Set the value in the grid row cell
                        this.gridView1.SetRowCellValue(this.gridView1.FocusedRowHandle, SpiffsBO.SpiffsBOFieldNames.spif_Note.ToString(), loDlg.Notes);
                    }
                }
            }
        }

        private void bbtnPrintPreviewCashReceivedReport_ItemClick(object sender, DevExpress.XtraBars.ItemClickEventArgs e)
        {
            try
            {
                if (!GlobalMethods.ValidatePermission("Bonus Check Cash Report View", true)) return;

                // Raise event
                //this.OnPrintReportStart(this, new System.EventArgs());
                this.Cursor = Cursors.WaitCursor;

                System.Collections.ArrayList loSpiffPKList = GetApprovalPKList();

                //if (this.spiffsBO1.Count > 0)
                //{
                //    foreach (SpiffsBO loBOItem in this.spiffsBO1.GetEnumerable())
                //    {
                //        if (loBOItem.spif_IsApproved == true)
                //        {
                //            loSpiffPKList.Add(loBOItem.spif_PK);
                //        }
                //    }
                //}

                if (loSpiffPKList.Count == 0)
                {
                    //MessageBox.Show("Unexpected Error: No records found.  Method: bbtnPrintPreview_ItemClick()");
                    DevExpress.XtraEditors.XtraMessageBox.Show("There are no approved records in the grid.", GlobalVariablesConstants.MSG_MESSAGE_BOX_TITLE, MessageBoxButtons.OK, MessageBoxIcon.Stop);
                    return;
                }

                using (SpiffsViewBO loBO = new SpiffsViewBO())
                {
                    loBO.FillByPrimaryKeyValuesList(loSpiffPKList);
                    if (loBO.IsEmpty)
                    {
                        //MessageBox.Show("Unexpected Error: No records found.  Method: bbtnPrintPreview_ItemClick()");
                        DevExpress.XtraEditors.XtraMessageBox.Show("There are no approved records in the grid.", GlobalVariablesConstants.MSG_MESSAGE_BOX_TITLE, MessageBoxButtons.OK, MessageBoxIcon.Stop);
                        return;
                    }

                    SpiffsCashReceivedReport loReport = new SpiffsCashReceivedReport();

                    // Set the report name
                    loReport.Name = "Bonus Checks Cash Received Report";

                    // Set the report record source
                    loReport.DataSource = loBO.CurrentDataTable;

                    //Classes.Queries.DisplayGridView(loBO.UnboundDataTable, "UnboundDataTable");

                    // Assign the report to the report viewer
                    DevExpress.XtraReports.UI.ReportPrintTool rptPrintTool = new DevExpress.XtraReports.UI.ReportPrintTool(loReport);

                    // Display or view the report
                    rptPrintTool.ShowPreviewDialog();
                }

            }
            catch (Exception)
            {
                throw;
            }
            finally
            {
                this.Cursor = Cursors.Default;

                // Raise event
                //this.OnPrintReportEnd(this, new System.EventArgs());
            } 

        }

        private System.Collections.ArrayList GetApprovalSpiffPKList()
        {

            // Close editor and save changes to grid records
            this.gridView1.CloseEditor();

            // Establish locals
            System.Data.DataRow loDR;
            //int loRecordCounter = 0;
            object loColIsApproved;
            //string loRecord;
            System.Collections.ArrayList colValues = new System.Collections.ArrayList();

            for (int i = 0; i <= gridView1.DataRowCount - 1; i++)
            {
                // Get data row
                loDR = gridView1.GetDataRow(i);

                //loRecord = string.Format("PK = {0}", loDR[SpiffsViewBO.SpiffsViewBOFieldNames.spif_PK.ToString()]);
                //MessageBox.Show(loRecord);
                
                // Get export check box value
                loColIsApproved = loDR[SpiffsViewBO.SpiffsViewBOFieldNames.spif_IsApproved.ToString()]; 

                // Determine if fields value is check marked
                if ((bool)loColIsApproved == true)
                {
                    // Increment counter
                    //loRecordCounter += 1;
                    colValues.Add(loDR[SpiffsViewBO.SpiffsViewBOFieldNames.spif_PK.ToString()]);
                    //loRecord = string.Format("PK = {0}   Payroll Date {1}", loDR[SpiffsViewBO.SpiffsViewBOFieldNames.spif_PK.ToString()], loDR[SpiffsViewBO.SpiffsViewBOFieldNames.spif_PayrollDate.ToString()]);
                   // MessageBox.Show(loRecord);

                    // Get row values as a string
                    //loBuilder = GetExportRow(loDR, loRecordCounter, loExportFieldsArray);

                }
            }

            return colValues;

        }

        private System.Collections.ArrayList GetApprovalSpiffList()
        {

            // Close editor and save changes to grid records
            this.gridView1.CloseEditor();

            // Establish locals
            System.Data.DataRow loDR;
            //int loRecordCounter = 0;
            object loColIsApproved;
            //string loRecord;
            System.Collections.ArrayList colValues = new System.Collections.ArrayList();

            for (int i = 0; i <= gridView1.DataRowCount - 1; i++)
            {
                // Get data row
                loDR = gridView1.GetDataRow(i);

                //loRecord = string.Format("PK = {0}", loDR[SpiffsViewBO.SpiffsViewBOFieldNames.spif_PK.ToString()]);
                //MessageBox.Show(loRecord);

                // Get export check box value
                loColIsApproved = loDR[SpiffsViewBO.SpiffsViewBOFieldNames.spif_IsApproved.ToString()];

                // Determine if fields value is check marked
                if ((bool)loColIsApproved == true)
                {
                    // Increment counter
                    //loRecordCounter += 1;
                    colValues.Add(new Classes.SpiffItem(loDR[SpiffsViewBO.SpiffsViewBOFieldNames.spif_PK.ToString()],
                                                        loDR[SpiffsViewBO.SpiffsViewBOFieldNames.spif_CashAmount.ToString()],
                                                        loDR[SpiffsViewBO.SpiffsViewBOFieldNames.spif_Amount.ToString()],
                                                        loDR[SpiffsViewBO.SpiffsViewBOFieldNames.spif_CustomerName.ToString()],
                                                        loDR[SpiffsViewBO.SpiffsViewBOFieldNames.spif_StockNumber.ToString()],
                                                        loDR[SpiffsViewBO.SpiffsViewBOFieldNames.spif_Note.ToString()]));
                                                        
                    //loRecord = string.Format("PK = {0}   Payroll Date {1}", loDR[SpiffsViewBO.SpiffsViewBOFieldNames.spif_PK.ToString()], loDR[SpiffsViewBO.SpiffsViewBOFieldNames.spif_PayrollDate.ToString()]);
                    // MessageBox.Show(loRecord);
                  

                }
            }

            return colValues;

        }


        private System.Collections.ArrayList GetApprovalPKList()
        {
            System.Collections.ArrayList colValues = new System.Collections.ArrayList();

            if (this.spiffsBO1.Count > 0)
            {
                foreach (SpiffsBO loBOItem in this.spiffsBO1.GetEnumerable())
                {
                    if (loBOItem.spif_IsApproved == true)
                    {
                        colValues.Add(loBOItem.spif_PK);
                    }
                }
            }

            //System.Collections.ArrayList colValues = new System.Collections.ArrayList();
            //System.Data.DataRow loDR;
            ////object loColumnValueObj;
            //if (this.gridView1.DataRowCount > 0)
            //{
            //    for (int i = 0; i < gridView1.DataRowCount; i++)
            //    {
            //        loDR = gridView1.GetDataRow(i);
            //        object loIsApproved = loDR[SpiffsBO.SpiffsBOFieldNames.spif_IsApproved.ToString()];
            //        Console.WriteLine(loIsApproved);
            //        if (loIsApproved != null)
            //        {
            //            if ((bool)loIsApproved == true)
            //                colValues.Add(loDR[SpiffsBO.SpiffsBOFieldNames.spif_PK.ToString()]);
            //        }
            //    }
            //}

            //foreach (int item in colValues)
            //{
            //    Console.WriteLine(item);
            //}


            return colValues;
        }

        private void gridView1_CustomDrawCell(object sender, DevExpress.XtraGrid.Views.Base.RowCellCustomDrawEventArgs e)
        {
            if (e.Column.FieldName.Equals("spif_DeleteIcon") == false)
                return;

            if (e.RowHandle == GridControl.AutoFilterRowHandle)
                return;
            //bool IsLocked = Convert.ToBoolean(e.CellValue);

            //gridView1.SetRowCellValue(e.Column.ColumnHandle, e.Column, true);

            //if (IsLocked)
            e.Graphics.DrawImageUnscaled(Properties.Resources.delete2, e.Bounds);
            //e.Graphics.DrawImage(Properties.Resources.delete2, e.Bounds);
 

            e.Handled = true;
        }

        private void DeleteRecord(int recordPK)
        {
            if (this.gridView1.OptionsBehavior.Editable == false)
                return;

            using (SpiffsViewBO loBO = new SpiffsViewBO())
            {
                loBO.FillByPrimaryKeyValue(recordPK);
                if (loBO.Count > 0)
                {
                    string loMsg = string.Format("Do you wish to delete record for '{0}'?", loBO.spif_sp_DisplayName);
                    if (DevExpress.XtraEditors.XtraMessageBox.Show(loMsg, GlobalVariablesConstants.MSG_MESSAGE_BOX_TITLE, MessageBoxButtons.YesNo, MessageBoxIcon.Question) == DialogResult.Yes)
                    {
                        // Get selected record key from grid and show changes
                        this.spiffsBO1.SaveDataToDeletedTable(recordPK, 0, loBO.spif_sp_loc_PK);
                        this.spiffsBO1.DeleteByPrimaryKey(recordPK);
                        this.FillByUserPermissionsIsNotApproved();
                    }
  
                }
            }    
        }

        private void bbtnApproveAll_ItemClick(object sender, DevExpress.XtraBars.ItemClickEventArgs e)
        {            
            System.Collections.ArrayList colValues = new System.Collections.ArrayList();
            System.Data.DataRow loDR;
            //object loColumnValueObj;
            if (this.gridView1.DataRowCount > 0)
            {
                for (int i = 0; i < gridView1.DataRowCount; i++)
                {
                    loDR = gridView1.GetDataRow(i);
                    loDR[SpiffsBO.SpiffsBOFieldNames.spif_IsApproved.ToString()] = true;
                    loDR[SpiffsBO.SpiffsBOFieldNames.spif_ApprovedAt.ToString()] = DateTime.Now;
                    loDR[SpiffsBO.SpiffsBOFieldNames.spif_ApprovedBy_us_PK.ToString()] = MicroFour.StrataFrame.Security.SecurityBasics.CurrentUser.UserPK;
                    loDR[SpiffsBO.SpiffsBOFieldNames.spif_PayrollDate.ToString()] = CalendarMethods.GetSunday(DateTime.Now);
                } 
            }

            return;
                //GridColumn loApprovedByUserCol = loView.Columns[SpiffsBO.SpiffsBOFieldNames.spif_ApprovedBy_us_PK.ToString()];
                //GridColumn loApprovedAtCol = loView.Columns[SpiffsBO.SpiffsBOFieldNames.spif_ApprovedAt.ToString()];
                //GridColumn loIsApprovedCol = loView.Columns[SpiffsBO.SpiffsBOFieldNames.spif_IsApproved.ToString()];
                //GridColumn loPayrollDateCol = loView.Columns[SpiffsBO.SpiffsBOFieldNames.spif_PayrollDate.ToString()];
                
                //loIsApproved = (bool)loView.GetRowCellValue(e.RowHandle, loIsApprovedCol);

                //if (loIsApproved)
                //{
                //    // Update fields when this cell value has changed
                //    loView.SetRowCellValue(e.RowHandle, loApprovedByUserCol, MicroFour.StrataFrame.Security.SecurityBasics.CurrentUser.UserPK);
                //    loView.SetRowCellValue(e.RowHandle, loApprovedAtCol, DateTime.Now);
                //    object loPayrollDate = CalendarMethods.GetMondayBeforeOrAfterTuesNoon(DateTime.Now);
                //    loView.SetRowCellValue(e.RowHandle, loPayrollDateCol, loPayrollDate);
                //}
                //else
                //{
                //    // Clear fields when this cell value has changed
                //    loView.SetRowCellValue(e.RowHandle, loApprovedByUserCol, 0);
                //    loView.SetRowCellValue(e.RowHandle, loApprovedAtCol, new DateTime(1800, 1, 1));
                //    loView.SetRowCellValue(e.RowHandle, loPayrollDateCol, new DateTime(1800, 1, 1));
                //}

        }


        private void ExecuteEmailThread(string emailAddress, ArrayList ccEmailAddress, string subject, string body)
        {
            // Send the email on a separate thread so the program does not have to wait for the email to be sent.
            System.Threading.Thread loThread = new System.Threading.Thread(() => SendEmail(emailAddress, ccEmailAddress, subject, body));
            loThread.Start();
        }

        private string GetEmailBodyText(string bodyDetailDescription) //string employeeNumber, string location, DateTime payrollDate)
        {
            // Establish local variables
            StringBuilder loBody = new StringBuilder();
            loBody.Append(bodyDetailDescription);
            loBody.Append("\r\n");
            loBody.Append("\r\n");
            loBody.Append(String.Format("*** Please DO NOT reply to this email.  If you have any questions, please contact your system administator. ***"));

            return GlobalMethods.TextToHtml(loBody.ToString(), string.Empty, string.Empty, string.Empty, string.Empty, string.Empty, string.Empty);

        }

        private string GetEmailSubject(string username)
        {
            // Determine if the record is new
            return String.Format("Bonus Check Approved For {0}", username);
        }

        private void SendEmail(string emailAddress, ArrayList ccEmailAddressList, string subject, string body)
        {
            try
            {
                // Instantiate the email class with the attachment information
                Classes.Email loEmail = new Email();

                // Assigned additional class properties
                loEmail.AccountSourceType = Email.AccountSource.BonusCheck;
                loEmail.ToAddress = emailAddress;
                loEmail.CCAddressList = ccEmailAddressList;
                loEmail.Subject = subject;
                loEmail.Body = body;
                loEmail.isHTML = true;

                // Send email 
                loEmail.Send();

                //Console.WriteLine("============ SalesCompensationDetailsReportMethods.SendEmailWithAttachment() ==============================");
                //Console.WriteLine(string.Format("Sent - Email Addr {0} | CC Count {1} | Subject {2} | Attachment {3}", emailAddress, ccEmailAddressList.Count, subject, attachmentFileName));
                //if (ccEmailAddressList.Count > 0)
                //{
                //    foreach (var loCCEmail in ccEmailAddressList)
                //    {
                //        Console.WriteLine(string.Format("     CCEmail {0}", loCCEmail));
                //    }
                //}
            }
            catch (Exception ex)
            {
                //Log error somehow
                //MessageBox.Show(String.Format("System Notification Email Failure:{0}{0}Error:{0}{1}", System.Environment.NewLine, ex.Message));
            }
        }

        public void SendBonusCheckApprovedEmails()
        {
            try
            {
                this.Cursor = Cursors.WaitCursor;

                System.Collections.ArrayList loSpiffPKList = GetApprovalPKList();

                if (loSpiffPKList.Count == 0)
                {
                    //MessageBox.Show("Unexpected Error: No records found.  Method: bbtnPrintPreview_ItemClick()");
                    //DevExpress.XtraEditors.XtraMessageBox.Show("There are no approved records in the grid.", GlobalVariablesConstants.MSG_MESSAGE_BOX_TITLE, MessageBoxButtons.OK, MessageBoxIcon.Stop);
                    return;
                }

                using (SpiffsViewBO loBO = new SpiffsViewBO())
                {
                    loBO.FillByPrimaryKeyValuesList(loSpiffPKList);
                    if (loBO.IsEmpty)
                    {
                        //MessageBox.Show("Unexpected Error: No records found.  Method: bbtnPrintPreview_ItemClick()");
                        //DevExpress.XtraEditors.XtraMessageBox.Show("There are no approved records in the grid.", GlobalVariablesConstants.MSG_MESSAGE_BOX_TITLE, MessageBoxButtons.OK, MessageBoxIcon.Stop);
                        return;
                    }

                    string loSubject;
                    string loBody;
                    StringBuilder loSB = new StringBuilder();

                    foreach (SpiffsViewBO loBOItem in loBO.GetEnumerable())
                    {
                        loSubject = this.GetEmailSubject(loBOItem.spif_sp_DisplayName);
                        loSB.Clear();
                        //loSB.AppendLine(loSubject);
                        //loSB.Append("\r\n");
                        loSB.Append(string.Format("Approved Bonus Check Information\r\n"));
                        loSB.Append("\r\n");
                        loSB.Append(string.Format("Payroll Date: {0}\r\n", loBOItem.spif_PayrollDate.ToShortDateString()));
                        loSB.Append(string.Format("Approved By: {0}\r\n", loBOItem.spif_ApprovedBy_us_DisplayName));
                        loSB.Append(string.Format("Approved At: {0}\r\n", loBOItem.spif_ApprovedAt));
                        loSB.Append("\r\n");
                        loSB.Append(string.Format("Employee #: {0}\r\n", loBOItem.spif_sp_EmployeeNumber));
                        loSB.Append(string.Format("Location: {0}\r\n", loBOItem.spif_sp_loc_Description));
                        loSB.Append(string.Format("Stock Numbers: {0}\r\n", loBOItem.spif_StockNumber));
                        loSB.Append(string.Format("Sale Date: {0}\r\n", loBOItem.spif_SaleDate.ToShortDateString()));
                        loSB.Append(string.Format("Cash $: {0:c}\r\n", loBOItem.spif_CashAmount));
                        loSB.Append(string.Format("Check $: {0:c}\r\n", loBOItem.spif_Amount));
                        loSB.Append(string.Format("End of Month: {0}\r\n", loBOItem.spif_IsEndOfMonthYesNo));
                        loSB.Append(string.Format("Customer Name: {0}\r\n", loBOItem.spif_CustomerName));
                        loSB.Append(string.Format("Note: {0}\r\n", loBOItem.spif_Note));
                        loSB.Append(string.Format("BCID: {0}\r\n", loBOItem.spif_PK));
                        loBody = this.GetEmailBodyText(loSB.ToString());
                        //MessageBox.Show(loSB.ToString());
                        this.ExecuteEmailThread(loBO.spif_sp_EmailAddress, null, loSubject, loBody);
                        //DevExpress.XtraEditors.XtraMessageBox.Show(string.Format("Email confirmation sent to {0}", loBO.spif_sp_EmailAddress), GlobalVariablesConstants.MSG_MESSAGE_BOX_TITLE, MessageBoxButtons.OK, MessageBoxIcon.Information);
                    }

                }

            }
            catch (Exception)
            {

                throw;
            }
            finally
            {
                this.Cursor = Cursors.Default;
            }
         }

        private void bbtnEmail_ItemClick(object sender, DevExpress.XtraBars.ItemClickEventArgs e)
        {

        }


        private void AddSpiffs()
        {
            ArrayList loGroupList = new ArrayList();

            //loGroupList.Add(new Classes.SpiffItem(1, "Description", "0", "1"));


            foreach (Classes.SpiffItem loGroupItem in loGroupList)
            {
                //_UsersTable.Rows.Add(new object[] { loGroupItem.PK, loGroupItem.Description, loGroupItem.IsDepartment, loGroupItem.IsGroup, 0 });
            }  
        }


        private void DeleteDataAudits(int recordPK)
        {
            using (DataAuditsBO loBO = new DataAuditsBO())
            {
                loBO.DeleteByRecordPK(recordPK, "Spiffs");
            }
        }

        public void DeleteSpiffsInGrid()
        {
            if (DevExpress.XtraEditors.XtraMessageBox.Show("Do you wish import spiffs for the records in the grid?", GlobalVariablesConstants.MSG_MESSAGE_BOX_TITLE, MessageBoxButtons.YesNo, MessageBoxIcon.Question) == DialogResult.No)
            {
                return;
            }

            try
            {
                // Raise event
                //this.OnImportSpiffStart(this, new System.EventArgs());

                bool loIsSpiffImported = false;

                //Dictionary<int, DateTime> loDictValues = new Dictionary<int, DateTime>();
                System.Collections.ArrayList loSCColValues = new System.Collections.ArrayList();

                //this.SendReportEmailsToLocationsEmailRecipients(loIsSendEmailsToSalesPeople, loIsSendEmailsToLocationRecipients);

                // Get sales compensation keys by location of sales people from grid
                loSCColValues = DevExpressMethods.GetGridRowColumnValues(this.gridView1, SalesCompensationViewBO.SalesCompensationViewBOFieldNames.sc_PK.ToString());

                if (loSCColValues.Count > 0)
                {
                    using (SpiffsBO loSpiffBO = new SpiffsBO())
                    {
                        using (SalesCompensationBO loSCBO = new SalesCompensationBO())
                        {

                            foreach (var loSCValue in loSCColValues)
                            {
                                //Console.WriteLine("Find SC {0} =======", loSCValue);
                                loSCBO.FillByPrimaryKey(loSCValue);

                                if (loSCBO.Count > 0)
                                {
                                    //Console.WriteLine("Found SC {0} {1} {2}", loBO.sc_PK, loBO.sc_sp_PK, loBO.sc_PayrollDate);

                                    //loSpiffBO.FillByIsApprovedAndSalesPersonPKAndPayrollDate(loSCBO.sc_sp_PK, loSCBO.sc_PayrollDate);

                                    // Add only records that are not marked month end.
                                    loSpiffBO.FillByIsApprovedAndSalesPersonPKAndPayrollDateAndIsNotEndOfMonth(loSCBO.sc_sp_PK, loSCBO.sc_PayrollDate);

                                    // Determine if there are records to import
                                    if (loSpiffBO.Count > 0)
                                    {
                                        using (SalesCompensationDetailsBO loBODetail = new SalesCompensationDetailsBO())
                                        {

                                            foreach (SpiffsBO loSpiffBOItem in loSpiffBO.GetEnumerable())
                                            {

                                                // Determine if spiff has been imported
                                                loBODetail.FillBySpiffPK(loSpiffBOItem.spif_PK);

                                                if (loBODetail.Count > 0)
                                                {
                                                    //Console.WriteLine(" ------ {0} - Spiff Already Imported.", loSpiffBOItem.spif_PK);
                                                    continue;
                                                }
                                                else
                                                {
                                                    loIsSpiffImported = true;
                                                    //Console.WriteLine(" {0} - Add Spiff.", loSpiffBOItem.spif_PK);
                                                    //this.ImportSpiffs_Add(loSpiffBOItem.spif_PK, (int)loSCValue);
                                                }
                                            }
                                        }
                                    }
                                }
                            }
                        }
                    }
                }

                if (!loIsSpiffImported)
                {
                    DevExpress.XtraEditors.XtraMessageBox.Show("There were no spiffs to import.", GlobalVariablesConstants.MSG_MESSAGE_BOX_TITLE, MessageBoxButtons.OK, MessageBoxIcon.Information);
                }
                else
                {
                    //this.gridViewDetails.RefreshData();
                    //this.bbtnImportSpiffs.Enabled = false;

                    DevExpress.XtraEditors.XtraMessageBox.Show("The spiffs have been imported.", GlobalVariablesConstants.MSG_MESSAGE_BOX_TITLE, MessageBoxButtons.OK, MessageBoxIcon.Information);
                }

            }
            catch (Exception)
            {
                throw;
            }
            finally
            {
                // Raise event
                //this.OnImportSpiffEnd(this, new System.EventArgs());
            }
        }


    }
}
