using MicroFour.StrataFrame.Business;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Data.SqlClient;
using System.Runtime.Serialization;
using System.Text;

namespace JAGManager.BusinessObjects
{
    [Serializable()]
    public partial class SalesCompensationExportViewBO : MicroFour.StrataFrame.Business.BusinessLayer
    {

        #region Constructors

        /// <summary>
        /// Initializes a new instance of the BusinessObject1 class.
        /// </summary>
        public SalesCompensationExportViewBO()
            : base()
        {
            InitializeComponent();
        }

        /// <summary>
        /// Initializes a new instance of the BusinessObject1 class.
        /// </summary>
        /// <param name="container">The IContainer to which this business object will be added.</param>
        public SalesCompensationExportViewBO(IContainer container)
            : base()
        {
            container.Add(this);

            InitializeComponent();
        }

        /// <summary>
        /// Initializes a new instance of the BusinessObject1 class.
        /// </summary>
        /// <param name="info">The SerializationInfo for the object to create.</param>
        /// <param name="context">The StreamingContext for the source stream.</param>
        protected SalesCompensationExportViewBO(SerializationInfo info, StreamingContext context)
            : base(info, context)
        {
            InitializeComponent();
        }

        #endregion

        #region Data Retrieval Methods

        public void FillBySalesCompensationPrimaryKeyValue(int salesCompensationPrimaryKeyValue)
        {
            using (SqlCommand cmd = new SqlCommand(String.Format("SELECT * FROM {0} WHERE {1} = {2} ", TableName, SalesCompensationExportViewBOFieldNames.sc_PK.ToString(), salesCompensationPrimaryKeyValue)))
            {
                this.FillDataTable(cmd);
            }
        }


        public void FillByPayrollDateRange(DateTime startDate, DateTime endDate)
        {

            DateTime loStartDateValue = startDate.AddDays(-1);
            DateTime loEndDateValue = endDate.AddDays(1);
            StringBuilder loSB = new StringBuilder();

            loSB.Append(String.Format("SELECT * FROM {0} WHERE ({1} > @startDateValue AND {1} < @endDateValue) ", TableName, SalesCompensationExportViewBOFieldNames.sc_PayrollDate.ToString()));

            //using (LocationsBO loLocBO = new LocationsBO())
            //{
            //    loLocBO.FillByUserPermissions();
            //    //loSB.Append("WHERE (sp_loc_PK = 1) OR (sp_loc_PK = 3)");
            //    string loWhere = loLocBO.GetUserLocationsPermissionsWhereStatement(SalesCompensationViewBOFieldNames.sc_sp_loc_PK.ToString());
            //    if (!String.IsNullOrEmpty(loWhere))
            //    {
            //        loSB.Append("AND (");
            //        loSB.Append(loWhere);
            //        loSB.Append(") ");
            //    }
            //}

            //Console.WriteLine(loSB.ToString());

            using (SqlCommand cmd = new SqlCommand(loSB.ToString()))
            {
                cmd.Parameters.AddWithValue("@startDateValue", loStartDateValue).SqlDbType = SqlDbType.DateTime;
                cmd.Parameters.AddWithValue("@endDateValue", loEndDateValue).SqlDbType = SqlDbType.DateTime;
                this.FillDataTable(cmd);
            }
        }

        public void FillByPrimaryKeyValuesListAndOrderByLastName(System.Collections.ArrayList primaryKeyValuesList)
        {
            StringBuilder loSQL = new StringBuilder();
            foreach (int loPK in primaryKeyValuesList)
            {
                if (loSQL.Length == 0)
                {
                    loSQL.Append(String.Format("SELECT * FROM {0} WHERE ", TableName));
                    loSQL.Append(String.Format("{0} = {1}", SalesCompensationExportViewBOFieldNames.sc_PK.ToString(), loPK));
                }
                else
                {
                    loSQL.Append(String.Format(" OR {0} = {1}", SalesCompensationExportViewBOFieldNames.sc_PK.ToString(), loPK));
                }
            }

            loSQL.AppendLine(string.Format(" ORDER BY {0}", SalesCompensationExportViewBOFieldNames.sc_sp_LastName));

            using (SqlCommand cmd = new SqlCommand(loSQL.ToString()))
            {
                this.FillDataTable(cmd);
            }

            //Classes.Queries.DisplayGridView(this.CurrentDataTable, "Report List");
        }

     


        #endregion

 

        #region Event Handlers

        /// <summary>
        /// Checks the business rules on the current row
        /// </summary>
        /// <param name="e"></param>
        /// <remarks></remarks>
        private void SalesCompensationExportViewBO_CheckRulesOnCurrentRow(CheckRulesEventArgs e)
        {

        }

        /// <summary>
        /// Sets the default values for a new row
        /// </summary>
        /// <remarks></remarks>
        private void SalesCompensationExportViewBO_SetDefaultValues()
        {

        }

        #endregion

        #region Public Methods

        public DataTable UnboundDataTable;
        public void FillUnboundDataTable()
        //public void FillUnboundDataTable()
        {

            // Create Data table
            UnboundDataTable = new DataTable("ColumnsTable");
            UnboundDataTable.BeginInit();


            //if ((this._FormGridID != Enums.FormGridID.Project_uctlPRojectGrid_ClosedDateIsNull_WithoutWorkflowDepartments)) // & (this._FormGridID != Enums.FormGridID.Project_uctlProjectGrid_ClosedStatuses))
            //{
            //    // Add the workflow departments columns
            //    using (WorkflowDepartmentsBO loBO = new WorkflowDepartmentsBO())
            //    {
            //        loBO.FillAll();
            //        foreach (WorkflowDepartmentsBO loBOItem in loBO.GetEnumerable())
            //        {
            //            AddColumn(UnboundDataTable, loBOItem.wd_Description, System.Type.GetType("System.String"));
            //            AddColumn(UnboundDataTable, String.Format("{0}_Status", loBOItem.wd_Description), System.Type.GetType("System.String"));
            //        }

            //    }
            //}

            // Add the Projects fields columns
            AddColumn(UnboundDataTable, SalesCompensationExportViewBOFieldNames.sc_PK.ToString(), typeof(System.Int32), true);
            AddColumn(UnboundDataTable, SalesCompensationExportViewBOFieldNames.sc_PayrollDate.ToString(), typeof(System.DateTime), true);
            AddColumn(UnboundDataTable, SalesCompensationExportViewBOFieldNames.sc_PayrollDrawBalanceAdjustmentAmount.ToString(), typeof(System.Decimal), true);
            AddColumn(UnboundDataTable, SalesCompensationExportViewBOFieldNames.sc_PayrollHours.ToString(), typeof(System.Single), true);
            AddColumn(UnboundDataTable, SalesCompensationExportViewBOFieldNames.sc_PayrollWagePerHour.ToString(), typeof(System.Decimal), true);
            AddColumn(UnboundDataTable, SalesCompensationExportViewBOFieldNames.sc_PayrollHourlyWageTotal.ToString(), typeof(System.Decimal), true);
            AddColumn(UnboundDataTable, SalesCompensationExportViewBOFieldNames.sc_DrawBalanceAdjustmentAmount.ToString(), typeof(System.Decimal), true);
            AddColumn(UnboundDataTable, SalesCompensationExportViewBOFieldNames.sc_Note.ToString(), typeof(System.String), true);
            AddColumn(UnboundDataTable, SalesCompensationExportViewBOFieldNames.sc_sp_PK.ToString(), typeof(System.Int32), true);
            AddColumn(UnboundDataTable, SalesCompensationExportViewBOFieldNames.sc_sp_FirstName.ToString(), typeof(System.String), true);
            AddColumn(UnboundDataTable, SalesCompensationExportViewBOFieldNames.sc_sp_LastName.ToString(), typeof(System.String), true);
            AddColumn(UnboundDataTable, SalesCompensationExportViewBOFieldNames.sc_sp_DisplayName.ToString(), typeof(System.String), true);
            AddColumn(UnboundDataTable, SalesCompensationExportViewBOFieldNames.sc_sp_EmployeeNumber.ToString(), typeof(System.String), true);
            AddColumn(UnboundDataTable, SalesCompensationExportViewBOFieldNames.sc_sp_EmailAddress.ToString(), typeof(System.String), true);
            AddColumn(UnboundDataTable, SalesCompensationExportViewBOFieldNames.sc_sp_loc_PK.ToString(), typeof(System.Int32), true);
            AddColumn(UnboundDataTable, SalesCompensationExportViewBOFieldNames.sc_sp_loc_Description.ToString(), typeof(System.String), true);
            //AddColumn(UnboundDataTable, SalesCompensationExportViewBOFieldNames.scd_DealNumber.ToString(), typeof(System.String), true);
            //AddColumn(UnboundDataTable, SalesCompensationDetailsReportViewBOFieldNames.scd_CustomerName.ToString(), typeof(System.String), true);
            //AddColumn(UnboundDataTable, SalesCompensationDetailsReportViewBOFieldNames.scd_Commission_NewVehicleAmount.ToString(), typeof(System.Decimal), true);
            //AddColumn(UnboundDataTable, SalesCompensationDetailsReportViewBOFieldNames.scd_Commission_UsedVehicleAmount.ToString(), typeof(System.Decimal), true);
            //AddColumn(UnboundDataTable, SalesCompensationDetailsReportViewBOFieldNames.scd_Commission_SalesAmount.ToString(), typeof(System.Decimal), true);
            //AddColumn(UnboundDataTable, SalesCompensationDetailsReportViewBOFieldNames.scd_Commission_SalesGrossAmount.ToString(), typeof(System.Decimal), true);
            //AddColumn(UnboundDataTable, SalesCompensationDetailsReportViewBOFieldNames.scd_Commission_ChristmasClubAmount.ToString(), typeof(System.Decimal), true);
            //AddColumn(UnboundDataTable, SalesCompensationDetailsReportViewBOFieldNames.scd_SpiffAmount.ToString(), typeof(System.Decimal), true);
            //AddColumn(UnboundDataTable, SalesCompensationDetailsReportViewBOFieldNames.scd_ARAmount.ToString(), typeof(System.Decimal), true);
            //AddColumn(UnboundDataTable, SalesCompensationDetailsReportViewBOFieldNames.scd_Note.ToString(), typeof(System.String), true);
            //AddColumn(UnboundDataTable, SalesCompensationDetailsReportViewBOFieldNames.scd_MonthEndSpiffAmount.ToString(), typeof(System.Decimal), true);
            //AddColumn(UnboundDataTable, SalesCompensationDetailsReportViewBOFieldNames.scd_StockNumber.ToString(), typeof(System.String), true);
            AddColumn(UnboundDataTable, SalesCompensationExportViewBOFieldNames.sc_IsDoNotApplyPayrollDrawBalanceAdjustmentAmount.ToString(), typeof(System.Boolean), true);
            AddColumn(UnboundDataTable, SalesCompensationExportViewBOFieldNames.sc_PayrollSalaryAmount.ToString(), typeof(System.Decimal), true);
            AddColumn(UnboundDataTable, SalesCompensationExportViewBOFieldNames.sc_PayrollSalaryToIncludeCommissionsAmount.ToString(), typeof(System.Decimal), true);
            AddColumn(UnboundDataTable, SalesCompensationExportViewBOFieldNames.sc_PayrollTrainingSalaryAmount.ToString(), typeof(System.Decimal), true);
            AddColumn(UnboundDataTable, SalesCompensationExportViewBOFieldNames.sc_PayrollBasePayDescription.ToString(), typeof(System.String), true);
            AddColumn(UnboundDataTable, SalesCompensationExportViewBOFieldNames.sc_PayrollBasePay.ToString(), typeof(System.Decimal), true);
            AddColumn(UnboundDataTable, SalesCompensationExportViewBOFieldNames.sc_PayrollGrossPay.ToString(), typeof(System.Decimal), true);
            AddColumn(UnboundDataTable, SalesCompensationExportViewBOFieldNames.sc_Details_ARTotal.ToString(), typeof(System.Decimal), true);
            AddColumn(UnboundDataTable, SalesCompensationExportViewBOFieldNames.sc_Details_SpiffTotal.ToString(), typeof(System.Decimal), true);
            AddColumn(UnboundDataTable, SalesCompensationExportViewBOFieldNames.sc_Details_MonthEndSpiffTotal.ToString(), typeof(System.Decimal), true);
            AddColumn(UnboundDataTable, SalesCompensationExportViewBOFieldNames.sc_Details_SalesPersonCommissionsChristmasClubBalance.ToString(), typeof(System.Decimal), true);
            AddColumn(UnboundDataTable, SalesCompensationExportViewBOFieldNames.sc_Details_CommissionsTotal.ToString(), typeof(System.Decimal), true);
            AddColumn(UnboundDataTable, SalesCompensationExportViewBOFieldNames.sc_Details_CommissionsChristmasClubTotal.ToString(), typeof(System.Decimal), true);
            AddColumn(UnboundDataTable, SalesCompensationExportViewBOFieldNames.sc_SalesPersonDrawBalanceAdjustmentAmountSum.ToString(), typeof(System.Decimal), true);
            AddColumn(UnboundDataTable, SalesCompensationExportViewBOFieldNames.sc_SalesPersonPreviousDrawBalanceAdjustmentAmountSum.ToString(), typeof(System.Decimal), true);

            AddColumn(UnboundDataTable, SalesCompensationExportViewBOFieldNames.sc_PayrollDrawMinusAdjustmentAmount.ToString(), typeof(System.Decimal), true);

            AddColumn(UnboundDataTable, SalesCompensationExportViewBOFieldNames.sc_Details_SalesPersonSpiffsApplyToDrawBalanceTotal.ToString(), typeof(System.Decimal), true);

            AddColumn(UnboundDataTable, SalesCompensationExportViewBOFieldNames.sc_ChristmasClubAdjustmentAmount.ToString(), typeof(System.Decimal), true);

            //sc_Details_SpiffPayrollAdjustmentAmount

            UnboundDataTable.EndInit();

            // Fill Data Table
            FillData();
        }
        //</gridControl1>

        private void AddColumn(DataTable data, string name, System.Type type) { AddColumn(data, name, type, false); }
        private void AddColumn(DataTable data, string name, System.Type type, bool ro)
        {
            DataColumn col;
            col = new DataColumn(name, type);
            col.Caption = name;
            col.ReadOnly = ro;
            data.Columns.Add(col);
        }

        private void FillData()
        {
            // Declare local
            DateTime loNullDate = new DateTime(1800, 1, 1);
            Decimal loPayrollBasePay = 0;
            Decimal loDetails_CommissionsChristmasClubTotal = 0;
            Decimal loSC_PK = 0;
            Decimal loDetailsARTotal = 0;
            Decimal loDetailsSpiffTotal = 0;
            Decimal loDetailsMonthEndSpiffTotal = 0;
            Decimal loSalesPersonCommissionsChristmasClubBalance = 0;
            Decimal loDetailsCommissionsTotal = 0;
            Decimal loSalesPersonDrawBalanceAdjustmentAmountSum = 0;
            Decimal loSalesPersonPreviousDrawBalanceAdjustmentAmountSum = 0;
            Decimal loPayrollDrawMinusAdjustmentAmount = 0;
            Decimal loDetailsSalesPersonSpiffsApplyToDrawBalanceTotal = 0;

            // Enumerate through the BO records
            foreach (SalesCompensationExportViewBO loRecord in this.GetEnumerable())
            {

                DataRow loRow = UnboundDataTable.NewRow();
                loRow[SalesCompensationExportViewBOFieldNames.sc_PK.ToString()] = loRecord.sc_PK;

                // Determine if date is null
                if (loRecord.sc_PayrollDate == loNullDate)
                    loRow[SalesCompensationExportViewBOFieldNames.sc_PayrollDate.ToString()] = DBNull.Value;
                else
                    loRow[SalesCompensationExportViewBOFieldNames.sc_PayrollDate.ToString()] = loRecord.sc_PayrollDate;

                loRow[SalesCompensationExportViewBOFieldNames.sc_PayrollDrawBalanceAdjustmentAmount.ToString()] = loRecord.sc_PayrollDrawBalanceAdjustmentAmount;
                loRow[SalesCompensationExportViewBOFieldNames.sc_PayrollHours.ToString()] = loRecord.sc_PayrollHours;
                loRow[SalesCompensationExportViewBOFieldNames.sc_PayrollWagePerHour.ToString()] = loRecord.sc_PayrollWagePerHour;
                loRow[SalesCompensationExportViewBOFieldNames.sc_PayrollHourlyWageTotal.ToString()] = loRecord.sc_PayrollHourlyWageTotal;
                loRow[SalesCompensationExportViewBOFieldNames.sc_DrawBalanceAdjustmentAmount.ToString()] = loRecord.sc_DrawBalanceAdjustmentAmount;
                loRow[SalesCompensationExportViewBOFieldNames.sc_Note.ToString()] = loRecord.sc_Note;
                loRow[SalesCompensationExportViewBOFieldNames.sc_sp_PK.ToString()] = loRecord.sc_sp_PK;
                loRow[SalesCompensationExportViewBOFieldNames.sc_sp_FirstName.ToString()] = loRecord.sc_sp_FirstName;
                loRow[SalesCompensationExportViewBOFieldNames.sc_sp_LastName.ToString()] = loRecord.sc_sp_LastName;
                loRow[SalesCompensationExportViewBOFieldNames.sc_sp_DisplayName.ToString()] = loRecord.sc_sp_DisplayName;
                loRow[SalesCompensationExportViewBOFieldNames.sc_sp_EmployeeNumber.ToString()] = loRecord.sc_sp_EmployeeNumber;
                loRow[SalesCompensationExportViewBOFieldNames.sc_sp_EmailAddress.ToString()] = loRecord.sc_sp_EmailAddress;
                loRow[SalesCompensationExportViewBOFieldNames.sc_sp_loc_PK.ToString()] = loRecord.sc_sp_loc_PK;
                loRow[SalesCompensationExportViewBOFieldNames.sc_sp_loc_Description.ToString()] = loRecord.sc_sp_loc_Description;
                //loRow[SalesCompensationDetailsReportViewBOFieldNames.scd_DealNumber.ToString()] = loRecord.scd_DealNumber;
                //loRow[SalesCompensationDetailsReportViewBOFieldNames.scd_CustomerName.ToString()] = loRecord.scd_CustomerName;
                //loRow[SalesCompensationDetailsReportViewBOFieldNames.scd_StockNumber.ToString()] = loRecord.scd_StockNumber;

                //loRow[SalesCompensationDetailsReportViewBOFieldNames.scd_Commission_NewVehicleAmount.ToString()] = loRecord.scd_Commission_NewVehicleAmount;
                //loRow[SalesCompensationDetailsReportViewBOFieldNames.scd_Commission_UsedVehicleAmount.ToString()] = loRecord.scd_Commission_UsedVehicleAmount;
                //loRow[SalesCompensationDetailsReportViewBOFieldNames.scd_Commission_SalesAmount.ToString()] = loRecord.scd_Commission_SalesAmount;
                //loRow[SalesCompensationDetailsReportViewBOFieldNames.scd_Commission_SalesGrossAmount.ToString()] = loRecord.scd_Commission_SalesGrossAmount;
                //loRow[SalesCompensationDetailsReportViewBOFieldNames.scd_Commission_ChristmasClubAmount.ToString()] = loRecord.scd_Commission_ChristmasClubAmount;
                //loRow[SalesCompensationDetailsReportViewBOFieldNames.scd_SpiffAmount.ToString()] = loRecord.scd_SpiffAmount;
                //loRow[SalesCompensationDetailsReportViewBOFieldNames.scd_ARAmount.ToString()] = loRecord.scd_ARAmount;
                //loRow[SalesCompensationDetailsReportViewBOFieldNames.scd_Note.ToString()] = loRecord.scd_Note;
                //loRow[SalesCompensationDetailsReportViewBOFieldNames.scd_MonthEndSpiffAmount.ToString()] = loRecord.scd_MonthEndSpiffAmount;
                loRow[SalesCompensationExportViewBOFieldNames.sc_IsDoNotApplyPayrollDrawBalanceAdjustmentAmount.ToString()] = loRecord.sc_IsDoNotApplyPayrollDrawBalanceAdjustmentAmount;
                loRow[SalesCompensationExportViewBOFieldNames.sc_PayrollSalaryAmount.ToString()] = loRecord.sc_PayrollSalaryAmount;
                loRow[SalesCompensationExportViewBOFieldNames.sc_PayrollSalaryToIncludeCommissionsAmount.ToString()] = loRecord.sc_PayrollSalaryToIncludeCommissionsAmount;
                loRow[SalesCompensationExportViewBOFieldNames.sc_PayrollTrainingSalaryAmount.ToString()] = loRecord.sc_PayrollTrainingSalaryAmount;
                loRow[SalesCompensationExportViewBOFieldNames.sc_ChristmasClubAdjustmentAmount.ToString()] = loRecord.sc_ChristmasClubAdjustmentAmount;

                // Calculated Fields

                if (loRecord.sc_PK != loSC_PK)
                {
                    loDetailsCommissionsTotal = JAGManager.Classes.SalesCompensationBusinessRules.GetDetailsCommissionsTotal(loRecord.sc_PK);

                    loDetails_CommissionsChristmasClubTotal = JAGManager.Classes.SalesCompensationBusinessRules.GetDetailsCommissionsChristmasClubSum(loRecord.sc_PK); //GetDetailsSalesPersonCommissionsChristmasClubSum(sc_sp_PK, sc_PayrollDate);
                    loSalesPersonCommissionsChristmasClubBalance = JAGManager.Classes.SalesCompensationBusinessRules.GetSalesPersonChristmasClubBalance(loRecord.sc_sp_PK, sc_PayrollDate);
                    loPayrollBasePay = JAGManager.Classes.SalesCompensationBusinessRules.GetPayrollBaseBay(loRecord.sc_PayrollTrainingSalaryAmount, loRecord.sc_PayrollSalaryAmount, Convert.ToDecimal(loRecord.sc_PayrollHourlyWageTotal), loDetailsCommissionsTotal, loRecord.sc_PayrollSalaryToIncludeCommissionsAmount);
                    loDetailsARTotal = JAGManager.Classes.SalesCompensationBusinessRules.GetDetailsARTotal(loRecord.sc_PK);
                    loDetailsSpiffTotal = JAGManager.Classes.SalesCompensationBusinessRules.GetDetailsSpiffTotal(loRecord.sc_PK);
                    loDetailsMonthEndSpiffTotal = 0; //JAGManager.Classes.SalesCompensationBusinessRules.GetDetailsMonthEndSpiffTotal(loRecord.sc_PK);
                    loSalesPersonDrawBalanceAdjustmentAmountSum = JAGManager.Classes.SalesCompensationBusinessRules.GetSalesPersonDrawBalanceAdjustmentAmountSum(loRecord.sc_sp_PK, loRecord.sc_PayrollDate, loRecord.sc_PK); //, loRecord.sc_DrawBalanceAdjustmentAmount);
                    loSalesPersonPreviousDrawBalanceAdjustmentAmountSum = JAGManager.Classes.SalesCompensationBusinessRules.GetSalesPersonPreviousDrawBalanceAdjustmentAmountSum(loRecord.sc_sp_PK, loRecord.sc_PayrollDate);
                    loSC_PK = loRecord.sc_PK;
                    loPayrollDrawMinusAdjustmentAmount = JAGManager.Classes.SalesCompensationBusinessRules.GetPayrollDrawMinusAdjustmentAmount(loRecord.sc_PayrollDrawBalanceAdjustmentAmount);
                    loDetailsSalesPersonSpiffsApplyToDrawBalanceTotal = JAGManager.Classes.SalesCompensationBusinessRules.GetDetailsSpiffsApplyToSalesPersonDrawBalanceAdjustmentAmountSum(loRecord.sc_PK);
                }

                loRow[SalesCompensationExportViewBOFieldNames.sc_PayrollBasePay.ToString()] = loPayrollBasePay;
                loRow[SalesCompensationExportViewBOFieldNames.sc_PayrollBasePayDescription.ToString()] = JAGManager.Classes.SalesCompensationBusinessRules.GetPayrollBasePayDescription(loRecord.sc_PayrollTrainingSalaryAmount, loRecord.sc_PayrollSalaryAmount, Convert.ToDecimal(loRecord.sc_PayrollHourlyWageTotal), loDetailsCommissionsTotal, loRecord.sc_PayrollSalaryToIncludeCommissionsAmount);
                loRow[SalesCompensationExportViewBOFieldNames.sc_PayrollGrossPay.ToString()] = JAGManager.Classes.SalesCompensationBusinessRules.GetPayrollGrossPay(loPayrollBasePay, this.sc_PayrollDrawBalanceAdjustmentAmount, loDetails_CommissionsChristmasClubTotal);
                loRow[SalesCompensationExportViewBOFieldNames.sc_Details_ARTotal.ToString()] = loDetailsARTotal;
                loRow[SalesCompensationExportViewBOFieldNames.sc_Details_SpiffTotal.ToString()] = loDetailsSpiffTotal;
                loRow[SalesCompensationExportViewBOFieldNames.sc_Details_MonthEndSpiffTotal.ToString()] = loDetailsMonthEndSpiffTotal;
                loRow[SalesCompensationExportViewBOFieldNames.sc_Details_CommissionsTotal.ToString()] = loDetailsCommissionsTotal;

                // On report header - lbl_sc_Details_SalesPersonCommissionsChristmasClubBalance
                loRow[SalesCompensationExportViewBOFieldNames.sc_Details_SalesPersonCommissionsChristmasClubBalance.ToString()] = loSalesPersonCommissionsChristmasClubBalance;

                loRow[SalesCompensationExportViewBOFieldNames.sc_Details_CommissionsChristmasClubTotal.ToString()] = loDetails_CommissionsChristmasClubTotal; // *-1;

                loRow[SalesCompensationExportViewBOFieldNames.sc_SalesPersonDrawBalanceAdjustmentAmountSum.ToString()] = loSalesPersonDrawBalanceAdjustmentAmountSum;
                loRow[SalesCompensationExportViewBOFieldNames.sc_SalesPersonPreviousDrawBalanceAdjustmentAmountSum.ToString()] = loSalesPersonPreviousDrawBalanceAdjustmentAmountSum;

                loRow[SalesCompensationExportViewBOFieldNames.sc_PayrollDrawMinusAdjustmentAmount.ToString()] = loPayrollDrawMinusAdjustmentAmount;

                loRow[SalesCompensationExportViewBOFieldNames.sc_Details_SalesPersonSpiffsApplyToDrawBalanceTotal.ToString()] = (loDetailsSalesPersonSpiffsApplyToDrawBalanceTotal * -1);



                UnboundDataTable.Rows.Add(loRow);
            }
        }

        #endregion

    }
}
