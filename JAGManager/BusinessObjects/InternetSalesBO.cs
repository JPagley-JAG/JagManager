using MicroFour.StrataFrame.Business;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Data.SqlClient;
using System.Runtime.Serialization;
using System.Text;
using MicroFour.StrataFrame.UI.Windows.Forms;

namespace JAGManager.BusinessObjects
{
    [Serializable()]
    public partial class InternetSalesBO : BaseBO //MicroFour.StrataFrame.Business.BusinessLayer
    {

        #region Constructors

        /// <summary>
        /// Initializes a new instance of the BusinessObject1 class.
        /// </summary>
        public InternetSalesBO()
            : base()
        {
            InitializeComponent();
        }

        /// <summary>
        /// Initializes a new instance of the BusinessObject1 class.
        /// </summary>
        /// <param name="container">The IContainer to which this business object will be added.</param>
        public InternetSalesBO(IContainer container)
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
        protected InternetSalesBO(SerializationInfo info, StreamingContext context)
            : base(info, context)
        {
            InitializeComponent();
        }

        #endregion

        public DateTime _StartDateValue;
        public DateTime _EndDateValue;

        #region Data Retrieval Methods

        public void FillByLocationPKAndMonthDate(int locationPK, DateTime monthDate)
        {
            string loSQL = String.Format("SELECT * FROM {0} WHERE {1} = @locationPK AND {2} = @monthDate ", TableName, InternetSalesBOFieldNames.is_loc_PK.ToString(), InternetSalesBOFieldNames.is_MonthDate.ToString());
            Console.WriteLine(loSQL);
            using (SqlCommand cmd = new SqlCommand(loSQL))
            {
                cmd.Parameters.AddWithValue("@locationPK", locationPK).SqlDbType = SqlDbType.Int;
                cmd.Parameters.AddWithValue("@monthDate", monthDate).SqlDbType = SqlDbType.DateTime;
                this.FillDataTable(cmd);
            }
        }

        public void FillByPrimaryKeyAndSetCalculationDateRange(int primaryKeyValue, DateTime startDateValue, DateTime endDateValue)
        {
            this._StartDateValue = startDateValue;
            this._EndDateValue = endDateValue;

            DateTime loStartDateValue = startDateValue.AddDays(-1);
            DateTime loEndDateValue = endDateValue.AddDays(1);

            StringBuilder loSB = new StringBuilder();

            loSB.Append(String.Format("SELECT * FROM {0} WHERE ({1} = {2}) ", TableName, InternetSalesBOFieldNames.is_PK.ToString(), primaryKeyValue));
            //loSB.Append(String.Format("WHERE ({0} > @startDateValue AND {0} < @endDateValue)", InternetSalesBO.InternetSalesBOFieldNames.is_MonthDate.ToString()));
            //loSB.Append(String.Format(" AND ({0} = {1})", InternetSalesBOFieldNames.is_PK.ToString(), primaryKeyValue));
            using (SqlCommand cmd = new SqlCommand(loSB.ToString()))
            {
                //cmd.Parameters.AddWithValue("@startDateValue", loStartDateValue).SqlDbType = SqlDbType.DateTime;
                //cmd.Parameters.AddWithValue("@endDateValue", loEndDateValue).SqlDbType = SqlDbType.DateTime;
                this.FillDataTable(cmd);
            }
        }

        #endregion

        #region Event Handlers

        private void InternetSalesBO_BeforeSave(MicroFour.StrataFrame.Data.BeforeSaveUndoEventArgs e)
        {
            // This fields are updated at the form grid level
            this.is_ModifiedAt = DateTime.Now;
            this.is_ModifiedBy_us_PK = MicroFour.StrataFrame.Security.SecurityBasics.CurrentUser.UserPK;
        }

        /// <summary>
        /// Checks the business rules on the current row
        /// </summary>
        /// <param name="e"></param>
        /// <remarks></remarks>
        private void InternetSalesBO_CheckRulesOnCurrentRow(CheckRulesEventArgs e)
        {

        }

        /// <summary>
        /// Sets the default values for a new row
        /// </summary>
        /// <remarks></remarks>
        private void InternetSalesBO_SetDefaultValues()
        {
            this.is_Appointments = 0;
            this.is_AppointmentShows = 0;
            this.is_AppointmentsSetRatioGoal = 35;
            this.is_AppointmentsShowRatioGoal = 65;
            this.is_AppointmentsSoldRatioGoal = 65;
            this.is_ClosingRatioGoal = 15;
            this.is_CreatedAt = DateTime.Now;
            this.is_CreatedBy_us_PK = MicroFour.StrataFrame.Security.SecurityBasics.CurrentUser.UserPK;
            this.is_InboundCalls = 0;
            this.is_Leads = 0;
            this.is_loc_PK = 0;
            // MonthDate is set at the form level
            //this.is_MonthDate
            this.is_OutboundCalls = 0;
            this.is_StoreSalesPercentage = 0;
            this.is_SubprimeLeads = 0;
        }

        #endregion

        #region Custom Field Properties

        protected override MicroFour.StrataFrame.Business.FieldPropertyDescriptor[] GetCustomBindablePropertyDescriptors()
        {

            //--Create and return a new array of FieldPropertyDescriptor objects
            return new MicroFour.StrataFrame.Business.FieldPropertyDescriptor[] {
		        //new MicroFour.StrataFrame.Business.ReflectionPropertyDescriptor("sc_CustomField_SalesPersonEmployeeNumber", typeof(SalesCompensationBO)),
		        //new MicroFour.StrataFrame.Business.ReflectionPropertyDescriptor("sc_CustomField_SalesPersonLocation", typeof(SalesCompensationBO)),
		        //new MicroFour.StrataFrame.Business.ReflectionPropertyDescriptor("sc_CustomField_SalesPersonName", typeof(SalesCompensationBO)),
		        new MicroFour.StrataFrame.Business.ReflectionPropertyDescriptor("is_SoldCount_CustomField", typeof(InternetSalesBO)),
		        new MicroFour.StrataFrame.Business.ReflectionPropertyDescriptor("is_NotIncludedInSalesCount_CustomField", typeof(InternetSalesBO)),
		        new MicroFour.StrataFrame.Business.ReflectionPropertyDescriptor("is_LeadsTotalCount_CustomField", typeof(InternetSalesBO)),
		        new MicroFour.StrataFrame.Business.ReflectionPropertyDescriptor("is_NotIncludedInSalesAmountSum_CustomField", typeof(InternetSalesBO)),
		        new MicroFour.StrataFrame.Business.ReflectionPropertyDescriptor("is_ClosingRatio_CustomField", typeof(InternetSalesBO)),
		        new MicroFour.StrataFrame.Business.ReflectionPropertyDescriptor("is_ClosingRatioVariance_CustomField", typeof(InternetSalesBO)),
		        new MicroFour.StrataFrame.Business.ReflectionPropertyDescriptor("is_AppointmentsSetRatio_CustomField", typeof(InternetSalesBO)),
		        new MicroFour.StrataFrame.Business.ReflectionPropertyDescriptor("is_AppointmentsSetRatioVariance_CustomField", typeof(InternetSalesBO)),
		        new MicroFour.StrataFrame.Business.ReflectionPropertyDescriptor("is_AppointmentsShowRatio_CustomField", typeof(InternetSalesBO)),
		        new MicroFour.StrataFrame.Business.ReflectionPropertyDescriptor("is_AppointmentsShowRatioVariance_CustomField", typeof(InternetSalesBO)),
		        new MicroFour.StrataFrame.Business.ReflectionPropertyDescriptor("is_AppointmentsSoldRatio_CustomField", typeof(InternetSalesBO)),
		        new MicroFour.StrataFrame.Business.ReflectionPropertyDescriptor("is_AppointmentsSoldRatioVariance_CustomField", typeof(InternetSalesBO)),
		        new MicroFour.StrataFrame.Business.ReflectionPropertyDescriptor("is_TrackingCount_CustomField", typeof(InternetSalesBO)),
		        new MicroFour.StrataFrame.Business.ReflectionPropertyDescriptor("is_FrontBackEndAmountSum_CustomField", typeof(InternetSalesBO)),
		        new MicroFour.StrataFrame.Business.ReflectionPropertyDescriptor("is_GrossAmountSum_CustomField", typeof(InternetSalesBO)),
		        new MicroFour.StrataFrame.Business.ReflectionPropertyDescriptor("is_GrossAverageAmount_CustomField", typeof(InternetSalesBO)),
		        new MicroFour.StrataFrame.Business.ReflectionPropertyDescriptor("is_GrossCommissionAmountSum_CustomField", typeof(InternetSalesBO)),
		        new MicroFour.StrataFrame.Business.ReflectionPropertyDescriptor("is_NetCommissionAmountSum_CustomField", typeof(InternetSalesBO)),
		        new MicroFour.StrataFrame.Business.ReflectionPropertyDescriptor("is_NewVehiclesSoldCount_CustomField", typeof(InternetSalesBO)),
                new MicroFour.StrataFrame.Business.ReflectionPropertyDescriptor("is_UsedVehiclesSoldCount_CustomField", typeof(InternetSalesBO))};
        }

        /// <summary>
        /// is_LeadsTotalCount_CustomField
        /// </summary>
        /// <remarks></remarks>
        [Browsable(false), BusinessFieldDisplayInEditor(), Description("is_LeadsTotalCount_CustomField"), DesignerSerializationVisibility(DesignerSerializationVisibility.Visible)]
        public System.Int32 is_LeadsTotalCount_CustomField
        {
            get
            {
                return JAGManager.Classes.InternetSalesBusinessRules.GetLeadsTotalCount(this.is_Leads, this.is_SubprimeLeads);
            }
        }

        /// <summary>
        /// is_GrossCommissionAmountSum_CustomField
        /// </summary>
        /// <remarks></remarks>
        [Browsable(false), BusinessFieldDisplayInEditor(), Description("is_GrossCommissionAmountSum_CustomField"), DesignerSerializationVisibility(DesignerSerializationVisibility.Visible)]
        public System.Decimal is_GrossCommissionAmountSum_CustomField
        {
            get
            {
                return JAGManager.Classes.InternetSalesBusinessRules.GetGrossCommissionAmountSum(this.is_PK, this._StartDateValue, this._EndDateValue);
            }
        }

        /// <summary>
        /// is_NetCommissionAmountSum_CustomField
        /// </summary>
        /// <remarks></remarks>
        [Browsable(false), BusinessFieldDisplayInEditor(), Description("is_NetCommissionAmountSum_CustomField"), DesignerSerializationVisibility(DesignerSerializationVisibility.Visible)]
        public System.Decimal is_NetCommissionAmountSum_CustomField
        {
            get
            {
                return JAGManager.Classes.InternetSalesBusinessRules.GetNetCommissionAmountSum(this.is_PK, this._StartDateValue, this._EndDateValue);
            }
        }

        /// <summary>
        /// is_FrontBackEndAmountSum_CustomField
        /// </summary>
        /// <remarks></remarks>
        [Browsable(false), BusinessFieldDisplayInEditor(), Description("is_FrontBackEndAmountSum_CustomField"), DesignerSerializationVisibility(DesignerSerializationVisibility.Visible)]
        public System.Decimal is_FrontBackEndAmountSum_CustomField
        {
            get
            {
                return JAGManager.Classes.InternetSalesBusinessRules.GetFrontBackEndAmountSum(this.is_PK, this._StartDateValue, this._EndDateValue);
            }
        }

        /// <summary>
        /// is_AppointmentsSoldRatio_CustomField
        /// </summary>
        /// <remarks></remarks>
        [Browsable(false), BusinessFieldDisplayInEditor(), Description("is_AppointmentsSoldRatio_CustomField"), DesignerSerializationVisibility(DesignerSerializationVisibility.Visible)]
        public System.Int32 is_AppointmentsSoldRatio_CustomField
        {
            get
            {
                return JAGManager.Classes.InternetSalesBusinessRules.GetAppointmentsSoldRatio(is_SoldCount_CustomField, this.is_AppointmentShows);
            }
        }

        /// <summary>
        /// is_AppointmentsSoldRatioVariance_CustomField
        /// </summary>
        /// <remarks></remarks>
        [Browsable(false), BusinessFieldDisplayInEditor(), Description("is_AppointmentsSoldRatioVariance_CustomField"), DesignerSerializationVisibility(DesignerSerializationVisibility.Visible)]
        public System.Int32 is_AppointmentsSoldRatioVariance_CustomField
        {
            get
            {
                return JAGManager.Classes.InternetSalesBusinessRules.GetAppointmentsSoldRatioVariance(this.is_AppointmentsSoldRatio_CustomField, this.is_AppointmentsSoldRatioGoal);
            }
        }


        /// <summary>
        /// is_AppointmentsShowRatio_CustomField
        /// </summary>
        /// <remarks></remarks>
        [Browsable(false), BusinessFieldDisplayInEditor(), Description("is_AppointmentsShowRatio_CustomField"), DesignerSerializationVisibility(DesignerSerializationVisibility.Visible)]
        public System.Int32 is_AppointmentsShowRatio_CustomField
        {
            get
            {
                return JAGManager.Classes.InternetSalesBusinessRules.GetAppointmentsShowRatio(this.is_Appointments, this.is_AppointmentShows);
            }
        }

        /// <summary>
        /// is_AppointmentsShowRatioVariance_CustomField
        /// </summary>
        /// <remarks></remarks>
        [Browsable(false), BusinessFieldDisplayInEditor(), Description("is_AppointmentsShowRatioVariance_CustomField"), DesignerSerializationVisibility(DesignerSerializationVisibility.Visible)]
        public System.Int32 is_AppointmentsShowRatioVariance_CustomField
        {
            get
            {
                return JAGManager.Classes.InternetSalesBusinessRules.GetAppointmentsShowRatioVariance(this.is_AppointmentsShowRatio_CustomField, this.is_AppointmentsShowRatioGoal);
            }
        }


        /// <summary>
        /// is_AppointmentsSetRatio_CustomField
        /// </summary>
        /// <remarks></remarks>
        [Browsable(false), BusinessFieldDisplayInEditor(), Description("is_AppointmentsSetRatio_CustomField"), DesignerSerializationVisibility(DesignerSerializationVisibility.Visible)]
        public System.Int32 is_AppointmentsSetRatio_CustomField
        {
            get
            {
                return JAGManager.Classes.InternetSalesBusinessRules.GetAppointmentsSetRatio(this.is_Appointments, this.is_Leads, this.is_SubprimeLeads);
            }
        }

        /// <summary>
        /// is_AppointmentsSetRatioVariance_CustomField
        /// </summary>
        /// <remarks></remarks>
        [Browsable(false), BusinessFieldDisplayInEditor(), Description("is_AppointmentsSetRatioVariance_CustomField"), DesignerSerializationVisibility(DesignerSerializationVisibility.Visible)]
        public System.Int32 is_AppointmentsSetRatioVariance_CustomField
        {
            get
            {
                return JAGManager.Classes.InternetSalesBusinessRules.GetAppointmentsSetRatioVariance(this.is_AppointmentsSetRatio_CustomField, this.is_AppointmentsSetRatioGoal);
            }
        }



        /// <summary>
        /// is_ClosingRatio_CustomField
        /// </summary>
        /// <remarks></remarks>
        [Browsable(false), BusinessFieldDisplayInEditor(), Description("is_ClosingRatio_CustomField"), DesignerSerializationVisibility(DesignerSerializationVisibility.Visible)]
        public System.Int32 is_ClosingRatio_CustomField
        {
            get
            {
                int loValue =  JAGManager.Classes.InternetSalesBusinessRules.GetClosingRatio(this.is_SoldCount_CustomField, this.is_Leads, this.is_SubprimeLeads);
                return loValue;
            }
        }

        /// <summary>
        /// is_ClosingRatioVariance_CustomField
        /// </summary>
        /// <remarks></remarks>
        [Browsable(false), BusinessFieldDisplayInEditor(), Description("is_ClosingRatioVariance_CustomField"), DesignerSerializationVisibility(DesignerSerializationVisibility.Visible)]
        public System.Int32 is_ClosingRatioVariance_CustomField
        {
            get
            {
                return JAGManager.Classes.InternetSalesBusinessRules.GetClosingRatioVariance(this.is_ClosingRatio_CustomField, this.is_ClosingRatioGoal);
            }
        }

        /// <summary>
        /// is_NotIncludedInSalesCount_CustomField
        /// </summary>
        /// <remarks></remarks>
        [Browsable(false), BusinessFieldDisplayInEditor(), Description("is_NotIncludedInSalesCount_CustomField"), DesignerSerializationVisibility(DesignerSerializationVisibility.Visible)]
        public System.Int32 is_NotIncludedInSalesCount_CustomField
        {
            get
            {
                return JAGManager.Classes.InternetSalesBusinessRules.GetIsNotIncludedInSalesCount(this.is_PK, this._StartDateValue, this._EndDateValue);
            }
        }


        /// <summary>
        /// is_NotIncludedInSalesAmountSum_CustomField
        /// </summary>
        /// <remarks></remarks>
        [Browsable(false), BusinessFieldDisplayInEditor(), Description("is_NotIncludedInSalesAmountSum_CustomField"), DesignerSerializationVisibility(DesignerSerializationVisibility.Visible)]
        public System.Decimal is_NotIncludedInSalesAmountSum_CustomField
        {
            get
            {
                return JAGManager.Classes.InternetSalesBusinessRules.GetIsNotIncludedInSalesAmountSum(this.is_PK, this._StartDateValue, this._EndDateValue);
            }
        }

        /// <summary>
        /// is_SoldCount_CustomField
        /// </summary>
        /// <remarks></remarks>
        [Browsable(false), BusinessFieldDisplayInEditor(), Description("is_SoldCount_CustomField"), DesignerSerializationVisibility(DesignerSerializationVisibility.Visible)]
        public System.Int32 is_SoldCount_CustomField
        {
            get
            {
                return JAGManager.Classes.InternetSalesBusinessRules.GetSoldCount(this.is_PK, this._StartDateValue, this._EndDateValue);
            }
        }

        /// <summary>
        /// is_TrackingCount_CustomField
        /// </summary>
        /// <remarks></remarks>
        [Browsable(false), BusinessFieldDisplayInEditor(), Description("is_TrackingCount_CustomField"), DesignerSerializationVisibility(DesignerSerializationVisibility.Visible)]
        public System.Int32 is_TrackingCount_CustomField
        {
            get
            {
                return JAGManager.Classes.InternetSalesBusinessRules.GetTrackingCount(this.is_SoldCount_CustomField, this._EndDateValue, this.is_MonthDate);
            }
        }

        /// <summary>
        /// is_GrossAmountSum_CustomField
        /// </summary>
        /// <remarks></remarks>
        [Browsable(false), BusinessFieldDisplayInEditor(), Description("is_GrossAmountSum_CustomField"), DesignerSerializationVisibility(DesignerSerializationVisibility.Visible)]
        public System.Decimal is_GrossAmountSum_CustomField
        {
            get
            {
                return JAGManager.Classes.InternetSalesBusinessRules.GetGrossAmountSum(this.is_PK, this._StartDateValue, this._EndDateValue);
            }
        }


        /// <summary>
        /// is_GrossAverageAmount_CustomField
        /// </summary>
        /// <remarks></remarks>
        [Browsable(false), BusinessFieldDisplayInEditor(), Description("is_GrossAverageAmount_CustomField"), DesignerSerializationVisibility(DesignerSerializationVisibility.Visible)]
        public System.Decimal is_GrossAverageAmount_CustomField
        {
            get
            {
                return JAGManager.Classes.InternetSalesBusinessRules.GetGrossAverageAmount(this.is_GrossAmountSum_CustomField, this.is_SoldCount_CustomField);
            }
        }

        /// <summary>
        /// is_NewVehiclesSoldCount_CustomField
        /// </summary>
        /// <remarks></remarks>
        [Browsable(false), BusinessFieldDisplayInEditor(), Description("is_NewVehiclesSoldCount_CustomField"), DesignerSerializationVisibility(DesignerSerializationVisibility.Visible)]
        public System.Int32 is_NewVehiclesSoldCount_CustomField
        {
            get
            {
                return JAGManager.Classes.InternetSalesBusinessRules.GetNewVehiclesSoldCount(this.is_PK, this._StartDateValue, this._EndDateValue);
            }
        }

        /// <summary>
        /// is_UsedVehiclesSoldCount_CustomField
        /// </summary>
        /// <remarks></remarks>
        [Browsable(false), BusinessFieldDisplayInEditor(), Description("is_UsedVehiclesSoldCount_CustomField"), DesignerSerializationVisibility(DesignerSerializationVisibility.Visible)]
        public System.Decimal is_UsedVehiclesSoldCount_CustomField
        {
            get
            {
                return JAGManager.Classes.InternetSalesBusinessRules.GetUsedVehiclesSoldCount(this.is_PK, this._StartDateValue, this._EndDateValue); 
            }
        }

        #endregion

 
    }
}
