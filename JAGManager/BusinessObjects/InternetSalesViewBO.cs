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
    public partial class InternetSalesViewBO : MicroFour.StrataFrame.Business.BusinessLayer
    {

        #region Constructors

        /// <summary>
        /// Initializes a new instance of the BusinessObject1 class.
        /// </summary>
        public InternetSalesViewBO()
            : base()
        {
            InitializeComponent();
        }

        /// <summary>
        /// Initializes a new instance of the BusinessObject1 class.
        /// </summary>
        /// <param name="container">The IContainer to which this business object will be added.</param>
        public InternetSalesViewBO(IContainer container)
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
        protected InternetSalesViewBO(SerializationInfo info, StreamingContext context)
            : base(info, context)
        {
            InitializeComponent();
        }

        #endregion

        private DateTime _StartDateValue;
        private DateTime _EndDateValue;

        #region Data Retrieval Methods

        public void FillByUserLocationsPermissions(DateTime startDateValue, DateTime endDateValue)
        {
            this._StartDateValue = startDateValue;
            this._EndDateValue = endDateValue;

            StringBuilder loSB = new StringBuilder();
            loSB.Append(string.Format("SELECT * FROM {0} WHERE ", TableName));
            using (LocationsBO loLocBO = new LocationsBO())
            {
                loLocBO.FillByUserPermissions();
                //loSB.Append("WHERE (sp_loc_PK = 1) OR (sp_loc_PK = 3)");
                string loWhere = loLocBO.GetUserLocationsPermissionsWhereStatement(InternetSalesViewBOFieldNames.is_loc_PK.ToString());
                if (!String.IsNullOrEmpty(loWhere))
                {
                    loSB.Append("(");
                    loSB.Append(loWhere);
                    loSB.Append(") ");
                }
            }

            //Console.WriteLine(loSB.ToString());

            using (SqlCommand cmd = new SqlCommand(loSB.ToString()))
            {
                this.FillDataTable(cmd);
            }
        }


        #endregion

        #region Event Handlers

        /// <summary>
        /// Checks the business rules on the current row
        /// </summary>
        /// <param name="e"></param>
        /// <remarks></remarks>
        private void InternetSalesViewBO_CheckRulesOnCurrentRow(CheckRulesEventArgs e)
        {

        }

        /// <summary>
        /// Sets the default values for a new row
        /// </summary>
        /// <remarks></remarks>
        private void InternetSalesViewBO_SetDefaultValues()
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

            // Add the Projects fields columns
            AddColumn(UnboundDataTable, InternetSalesViewBOFieldNames.is_PK.ToString(), typeof(System.Int32), true);
            AddColumn(UnboundDataTable, InternetSalesViewBOFieldNames.is_MonthDate.ToString(), typeof(System.DateTime), true);
            AddColumn(UnboundDataTable, InternetSalesViewBOFieldNames.is_MonthDateString.ToString(), typeof(System.String), true);
            AddColumn(UnboundDataTable, InternetSalesViewBOFieldNames.is_loc_PK.ToString(), typeof(System.Int32), true);
            AddColumn(UnboundDataTable, InternetSalesViewBOFieldNames.is_loc_Description.ToString(), typeof(System.String), true);
            AddColumn(UnboundDataTable, InternetSalesViewBOFieldNames.is_StoreSalesPercentage.ToString(), typeof(System.Int32), true);
            AddColumn(UnboundDataTable, InternetSalesViewBOFieldNames.is_Leads.ToString(), typeof(System.Int32), true);
            AddColumn(UnboundDataTable, InternetSalesViewBOFieldNames.is_SubprimeLeads.ToString(), typeof(System.Int32), true);
            AddColumn(UnboundDataTable, InternetSalesViewBOFieldNames.is_LeadsTotal.ToString(), typeof(System.Int32), true);
            AddColumn(UnboundDataTable, InternetSalesViewBOFieldNames.is_Appointments.ToString(), typeof(System.Int32), true);
            AddColumn(UnboundDataTable, "is_AppointmentsSetRatio_CustomField", typeof(System.Int32), true);
            AddColumn(UnboundDataTable, InternetSalesViewBOFieldNames.is_AppointmentShows.ToString(), typeof(System.Int32), true);
            AddColumn(UnboundDataTable, "is_AppointmentsShowRatio_CustomField", typeof(System.Int32), true);
            AddColumn(UnboundDataTable, "is_SoldCount_CustomField", typeof(System.Int32), true);
            AddColumn(UnboundDataTable, "is_TrackingCount_CustomField", typeof(System.Int32), true);
            AddColumn(UnboundDataTable, "is_NewVehiclesSoldCount_CustomField", typeof(System.Int32), true);
            AddColumn(UnboundDataTable, "is_UsedVehiclesSoldCount_CustomField", typeof(System.Int32), true);
            AddColumn(UnboundDataTable, "is_ClosingRatio_CustomField", typeof(System.Int32), true);
            AddColumn(UnboundDataTable, "is_GrossAmountSum_CustomField", typeof(System.Decimal), true);
            AddColumn(UnboundDataTable, "is_GrossAverageAmount_CustomField", typeof(System.Decimal), true);

            AddColumn(UnboundDataTable, InternetSalesViewBOFieldNames.is_CreatedAt.ToString(), typeof(System.DateTime), true);
            AddColumn(UnboundDataTable, InternetSalesViewBOFieldNames.is_CreatedBy_us_DisplayName.ToString(), typeof(System.String), true);
            AddColumn(UnboundDataTable, InternetSalesViewBOFieldNames.is_ModifiedAt.ToString(), typeof(System.DateTime), true);
            AddColumn(UnboundDataTable, InternetSalesViewBOFieldNames.is_ModifiedBy_us_DisplayName.ToString(), typeof(System.String), true);

            UnboundDataTable.EndInit();

            // Fill Data Table
            FillData(this._StartDateValue, this._EndDateValue);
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

        private void FillData(DateTime startDateValue, DateTime endDateValue)
        {

            // Declare local
            DateTime loNullDate = new DateTime(1800, 1, 1);
            int loSoldCount;
            decimal loGrossAmountSum;

            // Enumerate through the BO records
            foreach (InternetSalesViewBO loRecord in this.GetEnumerable())
            {

                DataRow loRow = UnboundDataTable.NewRow();
                loRow[InternetSalesViewBOFieldNames.is_PK.ToString()] = loRecord.is_PK;

                // Determine if date is null
                if (loRecord.is_MonthDate == loNullDate)
                    loRow[InternetSalesViewBOFieldNames.is_MonthDate.ToString()] = DBNull.Value;
                else
                    loRow[InternetSalesViewBOFieldNames.is_MonthDate.ToString()] = loRecord.is_MonthDate;

                loRow[InternetSalesViewBOFieldNames.is_MonthDateString.ToString()] = loRecord.is_MonthDateString;
                loRow[InternetSalesViewBOFieldNames.is_loc_PK.ToString()] = loRecord.is_loc_PK;
                loRow[InternetSalesViewBOFieldNames.is_loc_Description.ToString()] = loRecord.is_loc_Description;
                loRow[InternetSalesViewBOFieldNames.is_StoreSalesPercentage.ToString()] = loRecord.is_StoreSalesPercentage;
                loRow[InternetSalesViewBOFieldNames.is_Leads.ToString()] = loRecord.is_Leads;
                loRow[InternetSalesViewBOFieldNames.is_SubprimeLeads.ToString()] = loRecord.is_SubprimeLeads;
                loRow[InternetSalesViewBOFieldNames.is_LeadsTotal.ToString()] = loRecord.is_LeadsTotal;
                loRow[InternetSalesViewBOFieldNames.is_Appointments.ToString()] = loRecord.is_Appointments;
                loRow["is_AppointmentsSetRatio_CustomField"] = 0; // JAGManager.Classes.InternetSalesBusinessRules.GetAppointmentsSetRatio(loRecord.is_Appointments, loRecord.is_Leads, loRecord.is_SubprimeLeads);
                loRow[InternetSalesViewBOFieldNames.is_AppointmentShows.ToString()] = loRecord.is_Appointments;
                loRow["is_AppointmentsShowRatio_CustomField"] = 0; // JAGManager.Classes.InternetSalesBusinessRules.GetAppointmentsSetRatio(loRecord.is_Appointments, loRecord.is_Leads, loRecord.is_SubprimeLeads);

                loSoldCount = 0; // JAGManager.Classes.InternetSalesBusinessRules.GetSoldCount(loRecord.is_PK, startDateValue, endDateValue);

                loGrossAmountSum = 0; // JAGManager.Classes.InternetSalesBusinessRules.GetGrossAmountSum(loRecord.is_PK, startDateValue, endDateValue);

                loRow["is_SoldCount_CustomField"] = loSoldCount;
                loRow["is_TrackingCount_CustomField"] = 0; // JAGManager.Classes.InternetSalesBusinessRules.GetTrackingCount(loSoldCount, endDateValue, loRecord.is_MonthDate);
                loRow["is_NewVehiclesSoldCount_CustomField"] = 0; // JAGManager.Classes.InternetSalesBusinessRules.GetNewVehiclesSoldCount(loRecord.is_PK, startDateValue, endDateValue);
                loRow["is_UsedVehiclesSoldCount_CustomField"] = 0; // JAGManager.Classes.InternetSalesBusinessRules.GetUsedVehiclesSoldCount(loRecord.is_PK, startDateValue, endDateValue);
                loRow["is_ClosingRatio_CustomField"] = 0; // JAGManager.Classes.InternetSalesBusinessRules.GetClosingRatio(loSoldCount, loRecord.is_Leads, loRecord.is_SubprimeLeads);
                loRow["is_GrossAmountSum_CustomField"] = loGrossAmountSum;
                loRow["is_GrossAverageAmount_CustomField"] = 0; // JAGManager.Classes.InternetSalesBusinessRules.GetGrossAverageAmount(loGrossAmountSum, loSoldCount);

                loRow[InternetSalesViewBOFieldNames.is_CreatedAt.ToString()] = loRecord.is_CreatedAt;
                loRow[InternetSalesViewBOFieldNames.is_CreatedBy_us_DisplayName.ToString()] = loRecord.is_CreatedBy_us_DisplayName;
                loRow[InternetSalesViewBOFieldNames.is_ModifiedAt.ToString()] = loRecord.is_ModifiedAt;
                loRow[InternetSalesViewBOFieldNames.is_ModifiedBy_us_DisplayName.ToString()] = loRecord.is_ModifiedBy_us_DisplayName;

                UnboundDataTable.Rows.Add(loRow);
            }
        }

        #endregion

        //#region Custom Field Properties

        //protected override MicroFour.StrataFrame.Business.FieldPropertyDescriptor[] GetCustomBindablePropertyDescriptors()
        //{

        //    //--Create and return a new array of FieldPropertyDescriptor objects
        //    return new MicroFour.StrataFrame.Business.FieldPropertyDescriptor[] {
        //        new MicroFour.StrataFrame.Business.ReflectionPropertyDescriptor("is_SoldCount_CustomField", typeof(InternetSalesViewBO)),
        //        new MicroFour.StrataFrame.Business.ReflectionPropertyDescriptor("is_NotIncludedInSalesCount_CustomField", typeof(InternetSalesViewBO)),
        //        new MicroFour.StrataFrame.Business.ReflectionPropertyDescriptor("is_NotIncludedInSalesAmountSum_CustomField", typeof(InternetSalesViewBO)),
        //        new MicroFour.StrataFrame.Business.ReflectionPropertyDescriptor("is_ClosingRatio_CustomField", typeof(InternetSalesViewBO)),
        //        new MicroFour.StrataFrame.Business.ReflectionPropertyDescriptor("is_ClosingRatioVariance_CustomField", typeof(InternetSalesViewBO)),
        //        new MicroFour.StrataFrame.Business.ReflectionPropertyDescriptor("is_AppointmentsSetRatio_CustomField", typeof(InternetSalesViewBO)),
        //        new MicroFour.StrataFrame.Business.ReflectionPropertyDescriptor("is_AppointmentsSetRatioVariance_CustomField", typeof(InternetSalesViewBO)),
        //        new MicroFour.StrataFrame.Business.ReflectionPropertyDescriptor("is_AppointmentsShowRatio_CustomField", typeof(InternetSalesViewBO)),
        //        new MicroFour.StrataFrame.Business.ReflectionPropertyDescriptor("is_AppointmentsShowRatioVariance_CustomField", typeof(InternetSalesViewBO)),
        //        new MicroFour.StrataFrame.Business.ReflectionPropertyDescriptor("is_AppointmentsSoldRatio_CustomField", typeof(InternetSalesViewBO)),
        //        new MicroFour.StrataFrame.Business.ReflectionPropertyDescriptor("is_AppointmentsSoldRatioVariance_CustomField", typeof(InternetSalesViewBO)),
        //        new MicroFour.StrataFrame.Business.ReflectionPropertyDescriptor("is_TrackingCount_CustomField", typeof(InternetSalesViewBO)),
        //        new MicroFour.StrataFrame.Business.ReflectionPropertyDescriptor("is_GrossAmountSum_CustomField", typeof(InternetSalesViewBO)),
        //        new MicroFour.StrataFrame.Business.ReflectionPropertyDescriptor("is_GrossAverageAmount_CustomField", typeof(InternetSalesViewBO)),
        //        new MicroFour.StrataFrame.Business.ReflectionPropertyDescriptor("is_NewVehiclesSoldCount_CustomField", typeof(InternetSalesViewBO)),
        //        new MicroFour.StrataFrame.Business.ReflectionPropertyDescriptor("is_UsedVehiclesSoldCount_CustomField", typeof(InternetSalesViewBO))};
        //}


        ///// <summary>
        ///// is_AppointmentsSoldRatio_CustomField
        ///// </summary>
        ///// <remarks></remarks>
        //[Browsable(false), BusinessFieldDisplayInEditor(), Description("is_AppointmentsSoldRatio_CustomField"), DesignerSerializationVisibility(DesignerSerializationVisibility.Visible)]
        //public System.Int32 is_AppointmentsSoldRatio_CustomField
        //{
        //    get
        //    {
        //        return JAGManager.Classes.InternetSalesBusinessRules.GetAppointmentsSoldRatio(is_SoldCount_CustomField, this.is_AppointmentShows);
        //    }
        //}

        ///// <summary>
        ///// is_AppointmentsSoldRatioVariance_CustomField
        ///// </summary>
        ///// <remarks></remarks>
        //[Browsable(false), BusinessFieldDisplayInEditor(), Description("is_AppointmentsSoldRatioVariance_CustomField"), DesignerSerializationVisibility(DesignerSerializationVisibility.Visible)]
        //public System.Int32 is_AppointmentsSoldRatioVariance_CustomField
        //{
        //    get
        //    {
        //        return JAGManager.Classes.InternetSalesBusinessRules.GetAppointmentsSoldRatioVariance(this.is_AppointmentsSoldRatio_CustomField, this.is_AppointmentsSoldRatioGoal);
        //    }
        //}


        ///// <summary>
        ///// is_AppointmentsShowRatio_CustomField
        ///// </summary>
        ///// <remarks></remarks>
        //[Browsable(false), BusinessFieldDisplayInEditor(), Description("is_AppointmentsShowRatio_CustomField"), DesignerSerializationVisibility(DesignerSerializationVisibility.Visible)]
        //public System.Int32 is_AppointmentsShowRatio_CustomField
        //{
        //    get
        //    {
        //        return JAGManager.Classes.InternetSalesBusinessRules.GetAppointmentsShowRatio(this.is_Appointments, this.is_AppointmentShows);
        //    }
        //}

        ///// <summary>
        ///// is_AppointmentsShowRatioVariance_CustomField
        ///// </summary>
        ///// <remarks></remarks>
        //[Browsable(false), BusinessFieldDisplayInEditor(), Description("is_AppointmentsShowRatioVariance_CustomField"), DesignerSerializationVisibility(DesignerSerializationVisibility.Visible)]
        //public System.Int32 is_AppointmentsShowRatioVariance_CustomField
        //{
        //    get
        //    {
        //        return JAGManager.Classes.InternetSalesBusinessRules.GetAppointmentsShowRatioVariance(this.is_AppointmentsShowRatio_CustomField, this.is_AppointmentsShowRatioGoal);
        //    }
        //}


        ///// <summary>
        ///// is_AppointmentsSetRatio_CustomField
        ///// </summary>
        ///// <remarks></remarks>
        //[Browsable(false), BusinessFieldDisplayInEditor(), Description("is_AppointmentsSetRatio_CustomField"), DesignerSerializationVisibility(DesignerSerializationVisibility.Visible)]
        //public System.Int32 is_AppointmentsSetRatio_CustomField
        //{
        //    get
        //    {
        //        return JAGManager.Classes.InternetSalesBusinessRules.GetAppointmentsSetRatio(this.is_Appointments, this.is_Leads, this.is_SubprimeLeads);
        //    }
        //}

        ///// <summary>
        ///// is_AppointmentsSetRatioVariance_CustomField
        ///// </summary>
        ///// <remarks></remarks>
        //[Browsable(false), BusinessFieldDisplayInEditor(), Description("is_AppointmentsSetRatioVariance_CustomField"), DesignerSerializationVisibility(DesignerSerializationVisibility.Visible)]
        //public System.Int32 is_AppointmentsSetRatioVariance_CustomField
        //{
        //    get
        //    {
        //        return JAGManager.Classes.InternetSalesBusinessRules.GetAppointmentsSetRatioVariance(this.is_AppointmentsSetRatio_CustomField, this.is_AppointmentsSetRatioGoal);
        //    }
        //}



        ///// <summary>
        ///// is_ClosingRatio_CustomField
        ///// </summary>
        ///// <remarks></remarks>
        //[Browsable(false), BusinessFieldDisplayInEditor(), Description("is_ClosingRatio_CustomField"), DesignerSerializationVisibility(DesignerSerializationVisibility.Visible)]
        //public System.Int32 is_ClosingRatio_CustomField
        //{
        //    get
        //    {
        //        int loValue = JAGManager.Classes.InternetSalesBusinessRules.GetClosingRatio(this.is_SoldCount_CustomField, this.is_Leads, this.is_SubprimeLeads);
        //        return loValue;
        //    }
        //}

        ///// <summary>
        ///// is_ClosingRatioVariance_CustomField
        ///// </summary>
        ///// <remarks></remarks>
        //[Browsable(false), BusinessFieldDisplayInEditor(), Description("is_ClosingRatioVariance_CustomField"), DesignerSerializationVisibility(DesignerSerializationVisibility.Visible)]
        //public System.Int32 is_ClosingRatioVariance_CustomField
        //{
        //    get
        //    {
        //        return JAGManager.Classes.InternetSalesBusinessRules.GetClosingRatioVariance(this.is_ClosingRatio_CustomField, this.is_ClosingRatioGoal);
        //    }
        //}

        ///// <summary>
        ///// is_NotIncludedInSalesCount_CustomField
        ///// </summary>
        ///// <remarks></remarks>
        //[Browsable(false), BusinessFieldDisplayInEditor(), Description("is_NotIncludedInSalesCount_CustomField"), DesignerSerializationVisibility(DesignerSerializationVisibility.Visible)]
        //public System.Int32 is_NotIncludedInSalesCount_CustomField
        //{
        //    get
        //    {
        //        return JAGManager.Classes.InternetSalesBusinessRules.GetIsNotIncludedInSalesCount(this.is_PK);
        //    }
        //}


        ///// <summary>
        ///// is_NotIncludedInSalesAmountSum_CustomField
        ///// </summary>
        ///// <remarks></remarks>
        //[Browsable(false), BusinessFieldDisplayInEditor(), Description("is_NotIncludedInSalesAmountSum_CustomField"), DesignerSerializationVisibility(DesignerSerializationVisibility.Visible)]
        //public System.Decimal is_NotIncludedInSalesAmountSum_CustomField
        //{
        //    get
        //    {
        //        return JAGManager.Classes.InternetSalesBusinessRules.GetIsNotIncludedInSalesAmountSum(this.is_PK);
        //    }
        //}

        ///// <summary>
        ///// is_SoldCount_CustomField
        ///// </summary>
        ///// <remarks></remarks>
        //[Browsable(false), BusinessFieldDisplayInEditor(), Description("is_SoldCount_CustomField"), DesignerSerializationVisibility(DesignerSerializationVisibility.Visible)]
        //public System.Int32 is_SoldCount_CustomField
        //{
        //    get
        //    {
        //        return JAGManager.Classes.InternetSalesBusinessRules.GetSoldCount(this.is_PK);
        //    }
        //}

        ///// <summary>
        ///// is_TrackingCount_CustomField
        ///// </summary>
        ///// <remarks></remarks>
        //[Browsable(false), BusinessFieldDisplayInEditor(), Description("is_TrackingCount_CustomField"), DesignerSerializationVisibility(DesignerSerializationVisibility.Visible)]
        //public System.Int32 is_TrackingCount_CustomField
        //{
        //    get
        //    {
        //        return JAGManager.Classes.InternetSalesBusinessRules.GetTrackingCount(this.is_SoldCount_CustomField, DateTime.Now, this.is_MonthDate);
        //    }
        //}

        ///// <summary>
        ///// is_GrossAmountSum_CustomField
        ///// </summary>
        ///// <remarks></remarks>
        //[Browsable(false), BusinessFieldDisplayInEditor(), Description("is_GrossAmountSum_CustomField"), DesignerSerializationVisibility(DesignerSerializationVisibility.Visible)]
        //public System.Decimal is_GrossAmountSum_CustomField
        //{
        //    get
        //    {
        //        return JAGManager.Classes.InternetSalesBusinessRules.GetGrossAmountSum(this.is_PK);
        //    }
        //}


        ///// <summary>
        ///// is_GrossAverageAmount_CustomField
        ///// </summary>
        ///// <remarks></remarks>
        //[Browsable(false), BusinessFieldDisplayInEditor(), Description("is_GrossAverageAmount_CustomField"), DesignerSerializationVisibility(DesignerSerializationVisibility.Visible)]
        //public System.Decimal is_GrossAverageAmount_CustomField
        //{
        //    get
        //    {
        //        return JAGManager.Classes.InternetSalesBusinessRules.GetGrossAverageAmount(this.is_GrossAmountSum_CustomField, this.is_SoldCount_CustomField);
        //    }
        //}

        ///// <summary>
        ///// is_NewVehiclesSoldCount_CustomField
        ///// </summary>
        ///// <remarks></remarks>
        //[Browsable(false), BusinessFieldDisplayInEditor(), Description("is_NewVehiclesSoldCount_CustomField"), DesignerSerializationVisibility(DesignerSerializationVisibility.Visible)]
        //public System.Int32 is_NewVehiclesSoldCount_CustomField
        //{
        //    get
        //    {
        //        return JAGManager.Classes.InternetSalesBusinessRules.GetNewVehiclesSoldCount(this.is_PK);
        //    }
        //}

        ///// <summary>
        ///// is_UsedVehiclesSoldCount_CustomField
        ///// </summary>
        ///// <remarks></remarks>
        //[Browsable(false), BusinessFieldDisplayInEditor(), Description("is_UsedVehiclesSoldCount_CustomField"), DesignerSerializationVisibility(DesignerSerializationVisibility.Visible)]
        //public System.Decimal is_UsedVehiclesSoldCount_CustomField
        //{
        //    get
        //    {
        //        return JAGManager.Classes.InternetSalesBusinessRules.GetUsedVehiclesSoldCount(this.is_PK);
        //    }
        //}

        //#endregion

    }
}
