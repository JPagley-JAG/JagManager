using JAGManager.Classes;
using MicroFour.StrataFrame.Business;
using MicroFour.StrataFrame.UI.Windows.Forms;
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
    public partial class SalesCompensationBO : BaseBO  //MicroFour.StrataFrame.Business.BusinessLayer
    {

        #region Constructors

        /// <summary>
        /// Initializes a new instance of the BusinessObject1 class.
        /// </summary>
        public SalesCompensationBO()
            : base()
        {
            InitializeComponent();
        }

        /// <summary>
        /// Initializes a new instance of the BusinessObject1 class.
        /// </summary>
        /// <param name="container">The IContainer to which this business object will be added.</param>
        public SalesCompensationBO(IContainer container)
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
        protected SalesCompensationBO(SerializationInfo info, StreamingContext context)
            : base(info, context)
        {
            InitializeComponent();
        }

        #endregion

        #region Data Retrieval Methods

        public void FillByPayrollDate(DateTime payrollDate)
        {
            string loSQL = String.Format("SELECT * FROM {0} WHERE {1} = @payrollDate ", TableName, SalesCompensationBOFieldNames.sc_PayrollDate.ToString());
            using (SqlCommand cmd = new SqlCommand(loSQL))
            {
                cmd.Parameters.AddWithValue("@payrollDate", payrollDate).SqlDbType = SqlDbType.DateTime;
                this.FillDataTable(cmd);
            }
        }

        public void FillBySalesPersonPK(int salesPersonPK)
        {
            using (SqlCommand cmd = new SqlCommand(String.Format("SELECT * FROM {0} WHERE {1} = {2} ", TableName, SalesCompensationBOFieldNames.sc_sp_PK.ToString(), salesPersonPK)))
            {
                this.FillDataTable(cmd);
            }
        }

        public void FillBySalesPersonPKAndPayrollDate(int salesPersonPK, DateTime payrollDate)
        {
            string loSQL = String.Format("SELECT * FROM {0} WHERE {1} = @salesPersonPK AND {2} = @payrollDate ", TableName, SalesCompensationBOFieldNames.sc_sp_PK.ToString(), SalesCompensationBOFieldNames.sc_PayrollDate.ToString());
            using (SqlCommand cmd = new SqlCommand(loSQL))
            {
                cmd.Parameters.AddWithValue("@salesPersonPK", salesPersonPK).SqlDbType = SqlDbType.Int;
                cmd.Parameters.AddWithValue("@payrollDate", payrollDate).SqlDbType = SqlDbType.DateTime;
                this.FillDataTable(cmd);
            }
        }

        public void FillBySalesPersonPKAndLessThanPayrollDate(int salesPersonPK, DateTime payrollDate)
        {
            string loSQL = String.Format("SELECT * FROM {0} WHERE {1} = @salesPersonPK AND {2} < @payrollDate ", TableName, SalesCompensationBOFieldNames.sc_sp_PK.ToString(), SalesCompensationBOFieldNames.sc_PayrollDate.ToString());
            using (SqlCommand cmd = new SqlCommand(loSQL))
            {
                cmd.Parameters.AddWithValue("@salesPersonPK", salesPersonPK).SqlDbType = SqlDbType.Int;
                cmd.Parameters.AddWithValue("@payrollDate", payrollDate).SqlDbType = SqlDbType.DateTime;
                this.FillDataTable(cmd);
            }
        }

        public void FillBySalesPersonPKAndOnOrBeforePayrollDate(int salesPersonPK, DateTime payrollDate)
        {
            DateTime loDateValue = payrollDate.AddDays(1);
            string loSQL = String.Format("SELECT * FROM {0} WHERE {1} = @salesPersonPK AND {2} < @dateValue ", TableName, SalesCompensationBOFieldNames.sc_sp_PK.ToString(), SalesCompensationBOFieldNames.sc_PayrollDate.ToString());

            using (SqlCommand cmd = new SqlCommand(loSQL))
            {
                cmd.Parameters.AddWithValue("@salesPersonPK", salesPersonPK).SqlDbType = SqlDbType.Int;
                cmd.Parameters.AddWithValue("@dateValue", loDateValue).SqlDbType = SqlDbType.DateTime;
                this.FillDataTable(cmd);
            }
        }

        //public void FillByDateRange(DateTime startDateTime, DateTime endDateTime)
        //{
        //    using (SqlCommand cmd = new SqlCommand("SELECT * FROM " + TableName +
        //                " WHERE ((tej_EntryDate = @startDateTime OR tej_EntryDate > @startDateTime) AND tej_EntryDate < @endDateTime)"))
        //    {
        //        cmd.Parameters.AddWithValue("@startDateTime", startDateTime).SqlDbType = SqlDbType.DateTime;
        //        cmd.Parameters.AddWithValue("@endDateTime", endDateTime).SqlDbType = SqlDbType.DateTime;
        //        this.FillDataTable(cmd);
        //    }

        //}

        #endregion

        #region Event Handlers

        private void SalesCommissionsBO_BeforeSave(MicroFour.StrataFrame.Data.BeforeSaveUndoEventArgs e)
        {
            this.sc_ModifiedAt = DateTime.Now;
            this.sc_ModifiedBy_us_PK = MicroFour.StrataFrame.Security.SecurityBasics.CurrentUser.UserPK;
        }

        /// <summary>
        /// Checks the business rules on the current row
        /// </summary>
        /// <param name="e"></param>
        /// <remarks></remarks>
        private void SalesCommissionsBO_CheckRulesOnCurrentRow(CheckRulesEventArgs e)
        {
            string loErrorMessage = "This field requires a value.";
            DateTime loNullDate = new DateTime(1800, 1, 1);

            if (this.sc_PayrollWagePerHour == 0)
            {
                AddBrokenRule(SalesCompensationBOFieldNames.sc_PayrollWagePerHour, loErrorMessage);
            }

            //if (this.sc_PayrollHours == 0)
            //{
            //    AddBrokenRule(SalesCompensationBOFieldNames.sc_PayrollHours, loErrorMessage);
            //}


            //if (this.sc_loc_PK == 0)
            //{
            //    AddBrokenRule(SalesCompensationBOFieldNames.sc_loc_PK, loErrorMessage);
            //}

            if (this.sc_sp_PK == 0)
            {
                AddBrokenRule(SalesCompensationBOFieldNames.sc_sp_PK, loErrorMessage);
            }

            if (this.sc_PayrollDate == loNullDate)
            {
                AddBrokenRule(SalesCompensationBOFieldNames.sc_PayrollDate, loErrorMessage);
            }
        }

        /// <summary>
        /// Sets the default values for a new row
        /// </summary>
        /// <remarks></remarks>
        private void SalesCommissionsBO_SetDefaultValues()
        {
            this.sc_CreatedAt = DateTime.Now;
            this.sc_CreatedBy_us_PK = MicroFour.StrataFrame.Security.SecurityBasics.CurrentUser.UserPK;
            this.sc_PayrollHours = 0;
            this.sc_sp_PK = 0;
            this.sc_PayrollDate = new DateTime(1800, 1, 1);
            this.sc_sp_PK = 0;
            this.sc_PayrollDrawBalanceAdjustmentAmount = 0;
            this.sc_PayrollWagePerHour = 0;  //GetPayrollWagePerHour();
            this.sc_Note = string.Empty;
            this.sc_DrawBalanceAdjustmentAmount = 0;
            this.sc_IsDoNotApplyPayrollDrawBalanceAdjustmentAmount = false;
            this.sc_PayrollTrainingSalaryAmount = 0;
            this.sc_PayrollSalaryAmount = 0;
            this.sc_PayrollSalaryToIncludeCommissionsAmount = 0;
            this.sc_ChristmasClubAdjustmentAmount = 0;
        }

        #endregion


        #region Methods

        public decimal GetPayrollDrawBalanceAdjustment()
        {

            Console.WriteLine(string.Format("PK = {0}  Current PayrollDrawBalanceAdjustmentAmount = {1}  SalesCompensationBO.GetPayrollDrawBalanceAdjustment()", sc_PK, sc_PayrollDrawBalanceAdjustmentAmount));


            //Console.WriteLine(string.Format("Payroll Total: {0}", this.salesCompensationBO1.sc_CustomField_PayrollHourlyWageTotal));
            //Console.WriteLine(string.Format("Commission Total: {0}", this.salesCompensationBO1.sc_CustomField_DetailsCommissionsTotal));
            //Console.WriteLine(string.Format("Commission Christmas Club Total: {0}", this.salesCompensationBO1.sc_CustomField_DetailsCommissionsChristmasClubTotal));
            //Console.WriteLine(string.Format("Draw Balance: {0}", this.salesCompensationBO1.sc_CustomField_SalesPersonDrawBalanceAdjustmentAmountSum));

            if (sc_IsDoNotApplyPayrollDrawBalanceAdjustmentAmount)
                return 0;

            if (sc_PayrollTrainingSalaryAmount > 0)
                return 0;

            if (sc_PayrollSalaryAmount > 0)
                return 0;

            if (sc_PayrollSalaryToIncludeCommissionsAmount > 0)
                return 0;


            //if (this.salesCompensationBO1.sc_DrawBalanceAdjustmentAmount != 0)
            //{
            //    if ((this.salesCompensationBO1.sc_CustomField_SalesPersonPreviousDrawBalanceAdjustmentAmountSum + this.salesCompensationBO1.sc_DrawBalanceAdjustmentAmount) < 1)
            //        return 0;
            //}

            SalesCompensationCalculator loCalc = new SalesCompensationCalculator();

            loCalc.Compute(sc_CustomField_PayrollHourlyWageTotal,
                sc_CustomField_Details_CommissionsTotal,
                sc_CustomField_Details_CommissionsChristmasClubSum,
                sc_CustomField_SalesPersonPreviousDrawBalanceAdjustmentAmountSum);

            return Convert.ToDecimal(loCalc.PayrollDrawBalanceAdjustment);

        }

        //public int GetGraphicLaminateDefaultValue()
        //{
        //    using (GraphicLaminatesBO loBO = new GraphicLaminatesBO())
        //    {
        //        loBO.FillByIsDefaultValue();
        //        if (loBO.Count > 0)
        //            return loBO.glam_PK;
        //    }
        //    return 0;
        //}

        //public int GetGraphicSurfaceDefaultValue()
        //{
        //    using (GraphicSurfacesBO loBO = new GraphicSurfacesBO())
        //    {
        //        loBO.FillByIsDefaultValue();
        //        if (loBO.Count > 0)
        //            return loBO.gsur_PK;
        //    }
        //    return 0;
        //}

        //public decimal GetGraphicCost(decimal sqFtCost, decimal linearFtCost, decimal unitCost, Single surfaceMultiplier, Single lateFeeMultiplier, decimal substrateMountingPrice)
        //{
        //    if (pgo_Quantity == 0)
        //    {
        //        return 0;

        //    }
        //    else if (pgo_SetupCount == 0)
        //    {
        //        return 0;

        //    }
        //    else if (pgo_SetupCost == 0)
        //    {
        //        return 0;

        //    }
        //    else
        //    {
        //        double loValue;

        //        if (sqFtCost > 0)
        //        {
        //            if (pgo_WidthInches == 0)
        //            {
        //                return 0;

        //            }
        //            else if (pgo_HeightInches == 0)
        //            {
        //                return 0;

        //            }
        //            else
        //            {
        //                loValue = this.pgo_GraphicSqFt_CustomField; // (pgo_WidthInches * pgo_HeightInches) / 144;                
        //                loValue = loValue * (double)pgo_SubstrateSqFtCost * pgo_Quantity * (double)surfaceMultiplier;
        //                loValue = loValue + (double)(pgo_Quantity * substrateMountingPrice);
        //                loValue = loValue * (double)lateFeeMultiplier;
        //                return Convert.ToDecimal(loValue + (double)(pgo_SetupCost * pgo_SetupCount));
        //            }
        //        }
        //        else if (linearFtCost > 0)
        //        {
        //            if (pgo_WidthInches == 0)
        //            {
        //                return 0;

        //            }
        //            else if (pgo_HeightInches == 0)
        //            {
        //                return 0;

        //            }
        //            else
        //            {
        //                loValue = this.pgo_GraphicLinearFt_CustomField; // (pgo_WidthInches * pgo_HeightInches) / 144;                
        //                loValue = loValue * (double)pgo_SubstrateLinearFtCost * pgo_Quantity * (double)surfaceMultiplier;
        //                loValue = loValue + (double)(pgo_Quantity * substrateMountingPrice);
        //                loValue = loValue * (double)lateFeeMultiplier;
        //                return Convert.ToDecimal(loValue + (double)(pgo_SetupCost * pgo_SetupCount));
        //            }
        //        }
        //        else if (unitCost > 0)
        //        {
        //            //loValue = this.pgo_GraphicLinearFt_CustomField; // (pgo_WidthInches * pgo_HeightInches) / 144;                
        //            loValue = (double)pgo_SubstrateUnitCost * pgo_Quantity * (double)surfaceMultiplier;
        //            loValue = loValue + (double)(pgo_Quantity * substrateMountingPrice);
        //            loValue = loValue * (double)lateFeeMultiplier;
        //            return Convert.ToDecimal(loValue + (double)(pgo_SetupCost * pgo_SetupCount));
        //        }
        //        else
        //        {
        //            return 0;
        //        }
        //    }

        //}

 
        #endregion


        #region Custom Field Properties

        protected override MicroFour.StrataFrame.Business.FieldPropertyDescriptor[] GetCustomBindablePropertyDescriptors()
        {

            //--Create and return a new array of FieldPropertyDescriptor objects
            return new MicroFour.StrataFrame.Business.FieldPropertyDescriptor[] {
		        //new MicroFour.StrataFrame.Business.ReflectionPropertyDescriptor("sc_CustomField_SalesPersonEmployeeNumber", typeof(SalesCompensationBO)),
		        //new MicroFour.StrataFrame.Business.ReflectionPropertyDescriptor("sc_CustomField_SalesPersonLocation", typeof(SalesCompensationBO)),
		        //new MicroFour.StrataFrame.Business.ReflectionPropertyDescriptor("sc_CustomField_SalesPersonName", typeof(SalesCompensationBO)),
		        new MicroFour.StrataFrame.Business.ReflectionPropertyDescriptor("sc_CustomField_PayrollHourlyWageTotal", typeof(SalesCompensationBO)),
		        new MicroFour.StrataFrame.Business.ReflectionPropertyDescriptor("sc_CustomField_PayrollBasePay", typeof(SalesCompensationBO)),
		        new MicroFour.StrataFrame.Business.ReflectionPropertyDescriptor("sc_CustomField_PayrollBasePayDescription", typeof(SalesCompensationBO)),
		        new MicroFour.StrataFrame.Business.ReflectionPropertyDescriptor("sc_CustomField_PayrollGrossPay", typeof(SalesCompensationBO)),
		        new MicroFour.StrataFrame.Business.ReflectionPropertyDescriptor("sc_CustomField_PayrollDrawMinusAdjustmentAmount", typeof(SalesCompensationBO)),
                new MicroFour.StrataFrame.Business.ReflectionPropertyDescriptor("sc_CustomField_Details_SpiffsApplyToSalesPersonDrawBalanceAdjustmentAmountSum", typeof(SalesCompensationBO)),
                new MicroFour.StrataFrame.Business.ReflectionPropertyDescriptor("sc_CustomField_Details_SpiffsApplyToSalesPersonPreviousDrawBalanceAdjustmentAmountSum", typeof(SalesCompensationBO)),
		        new MicroFour.StrataFrame.Business.ReflectionPropertyDescriptor("sc_CustomField_Details_CommissionsChristmasClubSum", typeof(SalesCompensationBO)),
		        new MicroFour.StrataFrame.Business.ReflectionPropertyDescriptor("sc_CustomField_Details_ARTotal", typeof(SalesCompensationBO)),
		        new MicroFour.StrataFrame.Business.ReflectionPropertyDescriptor("sc_CustomField_Details_SpiffTotal", typeof(SalesCompensationBO)),
		        new MicroFour.StrataFrame.Business.ReflectionPropertyDescriptor("sc_CustomField_Details_MonthEndSpiffTotal", typeof(SalesCompensationBO)),
		        new MicroFour.StrataFrame.Business.ReflectionPropertyDescriptor("sc_CustomField_Details_CommissionsTotal", typeof(SalesCompensationBO)),
		        //new MicroFour.StrataFrame.Business.ReflectionPropertyDescriptor("sc_CustomField_Details_CommissionsSalesAmountSum", typeof(SalesCompensationBO)),
                new MicroFour.StrataFrame.Business.ReflectionPropertyDescriptor("sc_CustomField_SalesPersonDrawBalanceAdjustmentAmountSum", typeof(SalesCompensationBO)),
                new MicroFour.StrataFrame.Business.ReflectionPropertyDescriptor("sc_CustomField_SalesPersonPreviousDrawBalanceAdjustmentAmountSum", typeof(SalesCompensationBO)), 
                new MicroFour.StrataFrame.Business.ReflectionPropertyDescriptor("sc_CustomField_SalesPersonChristmasClubBalance", typeof(SalesCompensationBO))};
        }

        //
        /// <summary>
        /// sc_CustomField_Details_CommissionsSalesAmountSum
        /// </summary>
        /// <remarks></remarks>
        //[Browsable(false), BusinessFieldDisplayInEditor(), Description("sc_CustomField_Details_CommissionsSalesAmountSum"), DesignerSerializationVisibility(DesignerSerializationVisibility.Visible)]
        //public System.Decimal sc_CustomField_Details_CommissionsSalesAmountSum
        //{
        //    get
        //    {
        //        return JAGManager.Classes.SalesCompensationBusinessRules.GetDetailsCommissionsSalesAmountSum(this.sc_PK);
        //    }
        //}
        /// <summary>
        /// sc_CustomField_PayrollDrawMinusAdjustmentAmount
        /// </summary>
        /// <remarks></remarks>
        [Browsable(false), BusinessFieldDisplayInEditor(), Description("sc_CustomField_PayrollDrawMinusAdjustmentAmount"), DesignerSerializationVisibility(DesignerSerializationVisibility.Visible)]
        public System.Decimal sc_CustomField_PayrollDrawMinusAdjustmentAmount
        {
            get
            {
                return JAGManager.Classes.SalesCompensationBusinessRules.GetPayrollDrawMinusAdjustmentAmount(this.sc_PayrollDrawBalanceAdjustmentAmount);
            }
        }

        /// <summary>
        /// sc_CustomField_PayrollHourlyWageTotal
        /// </summary>
        /// <remarks></remarks>
        [Browsable(false), BusinessFieldDisplayInEditor(), Description("sc_CustomField_PayrollHourlyWageTotal"), DesignerSerializationVisibility(DesignerSerializationVisibility.Visible)]
        public System.Decimal sc_CustomField_PayrollHourlyWageTotal
        {
            get
            {
                //double loValue = Convert.ToDouble(proj_ProbabilityPercentage);
                return Convert.ToDecimal(this.sc_PayrollWagePerHour) * Convert.ToDecimal(this.sc_PayrollHours); // Convert.ToDouble();
            }
        }

        /// <summary>
        /// sc_CustomField_PayrollBasePay
        /// </summary>
        /// <remarks></remarks>
        [Browsable(false), BusinessFieldDisplayInEditor(), Description("sc_CustomField_PayrollBasePay"), DesignerSerializationVisibility(DesignerSerializationVisibility.Visible)]
        public System.Decimal sc_CustomField_PayrollBasePay
        {
            get
            {
                return JAGManager.Classes.SalesCompensationBusinessRules.GetPayrollBaseBay(this.sc_PayrollTrainingSalaryAmount, this.sc_PayrollSalaryAmount, this.sc_CustomField_PayrollHourlyWageTotal, this.sc_CustomField_Details_CommissionsTotal, this.sc_PayrollSalaryToIncludeCommissionsAmount);
            }
        }

        /// <summary>
        /// sc_CustomField_PayrollBasePayDescription
        /// </summary>
        /// <remarks></remarks>
        [Browsable(false), BusinessFieldDisplayInEditor(), Description("sc_CustomField_PayrollBasePayDescription"), DesignerSerializationVisibility(DesignerSerializationVisibility.Visible)]
        public System.String sc_CustomField_PayrollBasePayDescription
        {
            get
            {
                return JAGManager.Classes.SalesCompensationBusinessRules.GetPayrollBasePayDescription(this.sc_PayrollTrainingSalaryAmount, this.sc_PayrollSalaryAmount, this.sc_CustomField_PayrollHourlyWageTotal, this.sc_CustomField_Details_CommissionsTotal, this.sc_PayrollSalaryToIncludeCommissionsAmount);
            }
        }

        /// <summary>
        /// sc_CustomField_PayrollGrossPay
        /// </summary>
        /// <remarks></remarks>
        [Browsable(false), BusinessFieldDisplayInEditor(), Description("sc_CustomField_PayrollGrossPay"), DesignerSerializationVisibility(DesignerSerializationVisibility.Visible)]
        public System.Decimal sc_CustomField_PayrollGrossPay
        {
            get
            {
                return JAGManager.Classes.SalesCompensationBusinessRules.GetPayrollGrossPay(this.sc_CustomField_PayrollBasePay, this.sc_PayrollDrawBalanceAdjustmentAmount, this.sc_CustomField_Details_CommissionsChristmasClubSum);
            }
        }

        /// <summary>
        /// sc_CustomField_Details_ARTotal
        /// </summary>
        /// <remarks></remarks>
        [Browsable(false), BusinessFieldDisplayInEditor(), Description("sc_CustomField_Details_ARTotal"), DesignerSerializationVisibility(DesignerSerializationVisibility.Visible)]
        public System.Decimal sc_CustomField_Details_ARTotal
        {
            get
            {
                return JAGManager.Classes.SalesCompensationBusinessRules.GetDetailsARTotal(this.sc_PK);
            }
        }

        /// <summary>
        /// sc_CustomField_Details_SpiffTotal
        /// </summary>
        /// <remarks></remarks>
        [Browsable(false), BusinessFieldDisplayInEditor(), Description("sc_CustomField_Details_SpiffTotal"), DesignerSerializationVisibility(DesignerSerializationVisibility.Visible)]
        public System.Decimal sc_CustomField_Details_SpiffTotal
        {
            get
            {
                return JAGManager.Classes.SalesCompensationBusinessRules.GetDetailsSpiffTotal(this.sc_PK);
            }
        }

        /// <summary>
        /// sc_CustomField_Details_MonthEndSpiffTotal
        /// </summary>
        /// <remarks></remarks>
        [Browsable(false), BusinessFieldDisplayInEditor(), Description("sc_CustomField_Details_MonthEndSpiffTotal"), DesignerSerializationVisibility(DesignerSerializationVisibility.Visible)]
        public System.Decimal sc_CustomField_Details_MonthEndSpiffTotal
        {
            get
            {
                return 0; // JAGManager.Classes.SalesCompensationBusinessRules.GetDetailsMonthEndSpiffTotal(this.sc_PK);
            }
        }

        /// <summary>
        /// sc_CustomField_SalesPersonChristmasClubBalance
        /// </summary>
        /// <remarks></remarks>
        [Browsable(false), BusinessFieldDisplayInEditor(), Description("sc_CustomField_SalesPersonChristmasClubBalance"), DesignerSerializationVisibility(DesignerSerializationVisibility.Visible)]
        public System.Decimal sc_CustomField_SalesPersonChristmasClubBalance
        {
            get
            {
                return JAGManager.Classes.SalesCompensationBusinessRules.GetSalesPersonChristmasClubBalance(this.sc_sp_PK, this.sc_PayrollDate);
            }
        }

        /// <summary>
        /// sc_CustomField_Details_CommissionsTotal
        /// </summary>
        /// <remarks></remarks>
        [Browsable(false), BusinessFieldDisplayInEditor(), Description("sc_CustomField_Details_CommissionsTotal"), DesignerSerializationVisibility(DesignerSerializationVisibility.Visible)]
        public System.Decimal sc_CustomField_Details_CommissionsTotal
        {
            get
            {
                return JAGManager.Classes.SalesCompensationBusinessRules.GetDetailsCommissionsTotal(this.sc_PK); 
            }
        }

        /// <summary>
        /// sc_CustomField_Details_CommissionsChristmasClubSum
        /// </summary>
        /// <remarks></remarks>
        [Browsable(false), BusinessFieldDisplayInEditor(), Description("sc_CustomField_Details_CommissionsChristmasClubSum"), DesignerSerializationVisibility(DesignerSerializationVisibility.Visible)]
        public System.Decimal sc_CustomField_Details_CommissionsChristmasClubSum
        {
            get
            {
                return JAGManager.Classes.SalesCompensationBusinessRules.GetDetailsCommissionsChristmasClubSum(this.sc_PK); 
            }
        }

 
        /// <summary>
        /// sc_CustomField_SalesPersonDrawBalanceAdjustmentAmountSum
        /// </summary>
        /// <remarks></remarks>
        [Browsable(false), BusinessFieldDisplayInEditor(), Description("sc_CustomField_SalesPersonDrawBalanceAdjustmentAmountSum"), DesignerSerializationVisibility(DesignerSerializationVisibility.Visible)]
        public System.Decimal sc_CustomField_SalesPersonDrawBalanceAdjustmentAmountSum
        {
            get
            {
                return JAGManager.Classes.SalesCompensationBusinessRules.GetSalesPersonDrawBalanceAdjustmentAmountSum(this.sc_sp_PK, this.sc_PayrollDate, this.sc_PK); 
            }
        }

        /// <summary>
        /// sc_CustomField_SalesPersonPreviousPayrollDrawBalanceAdjustmentAmountTotal
        /// </summary>
        /// <remarks></remarks>
        [Browsable(false), BusinessFieldDisplayInEditor(), Description("sc_CustomField_SalesPersonPreviousDrawBalanceAdjustmentAmountSum"), DesignerSerializationVisibility(DesignerSerializationVisibility.Visible)]
        public System.Decimal sc_CustomField_SalesPersonPreviousDrawBalanceAdjustmentAmountSum
        {
            get
            {
                return JAGManager.Classes.SalesCompensationBusinessRules.GetSalesPersonPreviousDrawBalanceAdjustmentAmountSum(this.sc_sp_PK, this.sc_PayrollDate);
            }
        }


        /// <summary>
        /// sc_CustomField_Details_SpiffsApplyToSalesPersonDrawBalanceAdjustmentAmountSum
        /// </summary>
        /// <remarks></remarks>
        [Browsable(false), BusinessFieldDisplayInEditor(), Description("sc_CustomField_Details_SpiffsApplyToSalesPersonDrawBalanceAdjustmentAmountSum"), DesignerSerializationVisibility(DesignerSerializationVisibility.Visible)]
        public System.Decimal sc_CustomField_Details_SpiffsApplyToSalesPersonDrawBalanceAdjustmentAmountSum
        {
            get
            {
                decimal loValue = JAGManager.Classes.SalesCompensationBusinessRules.GetDetailsSpiffsApplyToSalesPersonDrawBalanceAdjustmentAmountSum(this.sc_PK); 
                return (loValue * -1);
            }
        }


        /// <summary>
        /// sc_CustomField_Details_SpiffsApplyToSalesPersonPreviousDrawBalanceAdjustmentAmountSum
        /// </summary>
        /// <remarks></remarks>
        [Browsable(false), BusinessFieldDisplayInEditor(), Description("sc_CustomField_Details_SpiffsApplyToSalesPersonPreviousDrawBalanceAdjustmentAmountSum"), DesignerSerializationVisibility(DesignerSerializationVisibility.Visible)]
        public System.Decimal sc_CustomField_Details_SpiffsApplyToSalesPersonPreviousDrawBalanceAdjustmentAmountSum
        {
            get
            {
                decimal loValue = JAGManager.Classes.SalesCompensationBusinessRules.GetDetailsSpiffsApplyToSalesPersonPreviousDrawBalanceAdjustmentAmountSum(this.sc_sp_PK, this.sc_PayrollDate);
                return (loValue * -1);
            }
        }

        #endregion


    }
}
