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
    public partial class SalesCompensationDetailsBO : BaseBO //MicroFour.StrataFrame.Business.BusinessLayer
    {

        #region Constructors

        /// <summary>
        /// Initializes a new instance of the BusinessObject1 class.
        /// </summary>
        public SalesCompensationDetailsBO()
            : base()
        {
            InitializeComponent();
        }

        /// <summary>
        /// Initializes a new instance of the BusinessObject1 class.
        /// </summary>
        /// <param name="container">The IContainer to which this business object will be added.</param>
        public SalesCompensationDetailsBO(IContainer container)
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
        protected SalesCompensationDetailsBO(SerializationInfo info, StreamingContext context)
            : base(info, context)
        {
            InitializeComponent();
        }

        #endregion

        #region Data Retrieval Methods

        public void FillBySpiffPK(int spiffPK)
        {
            using (SqlCommand cmd = new SqlCommand(String.Format("SELECT * FROM {0} WHERE {1} = {2} ", TableName, SalesCompensationDetailsBOFieldNames.scd_spif_PK.ToString(), spiffPK)))
            {
                this.FillDataTable(cmd);
            }
        }


        public void FillBySC_PK(int scPK)
        {
            using (SqlCommand cmd = new SqlCommand(String.Format("SELECT * FROM {0} WHERE {1} = {2} ", TableName, SalesCompensationDetailsBOFieldNames.scd_sc_PK.ToString(), scPK)))
            {
                this.FillDataTable(cmd);
            }
        }

        #endregion

        #region Event Handlers

        private void SalesCompensationDetailsBO_BeforeSave(MicroFour.StrataFrame.Data.BeforeSaveUndoEventArgs e)
        {
            // This fields are updated at the form grid level
            //this.scd_ModifiedAt = DateTime.Now;
            //this.scd_ModifiedBy_us_PK = MicroFour.StrataFrame.Security.SecurityBasics.CurrentUser.UserPK;
        }

        /// <summary>
        /// Checks the business rules on the current row
        /// </summary>
        /// <param name="e"></param>
        /// <remarks></remarks>
        private void SalesCompensationDetailsBO_CheckRulesOnCurrentRow(CheckRulesEventArgs e)
        {
            //// Set this variable to control how unbound controls clear if there is an error.
            //string loErrorMessage = "This field requires a value.";

            //if (String.IsNullOrEmpty(this.scd_CustomerName))
            //{
            //    AddBrokenRule(SalesCompensationDetailsBOFieldNames.scd_CustomerName, loErrorMessage);
            //}

            //if (String.IsNullOrEmpty(this.scd_DealNumber))
            //{
            //    AddBrokenRule(SalesCompensationDetailsBOFieldNames.scd_DealNumber, loErrorMessage);
            //}
        }

        /// <summary>
        /// Sets the default values for a new row
        /// </summary>
        /// <remarks></remarks>
        private void SalesCompensationDetailsBO_SetDefaultValues()
        {
            this.scd_Commission_NewVehicleAmount = 0;
            this.scd_Commission_UsedVehicleAmount = 0;
            this.scd_Commission_SalesAmount = 0;
            this.scd_Commission_SalesGrossAmount = 0;
            this.scd_Commission_ChristmasClubAmount = 0;
            this.scd_CreatedAt = DateTime.Now;
            this.scd_CreatedBy_us_PK = MicroFour.StrataFrame.Security.SecurityBasics.CurrentUser.UserPK;
            this.scd_CustomerName = string.Empty;
            this.scd_DealNumber = string.Empty;
            this.scd_Note = string.Empty;
            this.scd_AccountingPostedAt = new DateTime(1800,1,1);
            this.scd_SpiffAmount = 0;
            this.scd_spif_PK = 0;
            this.scd_ARAmount = 0;
            this.scd_MonthEndSpiffAmount = 0;
            this.scd_StockNumber = string.Empty;
            this.scd_SaleDate = new DateTime(1800, 1, 1);
            this.scd_IsSpiffAmountApplyToPayrollDraw = false;
        }

        #endregion

        #region Methods

        #endregion

        #region Custom Field Properties

        /// <summary>        
        /// Provider property descriptors for the custom bindable fields        
        /// </summary>        
        protected override FieldPropertyDescriptor[] GetCustomBindablePropertyDescriptors()
        {
            //-- Return the array of property descriptors            
            return new MicroFour.StrataFrame.Business.FieldPropertyDescriptor[] { new ReflectionPropertyDescriptor("scd_CustomField_AuditCount", typeof(SalesCompensationDetailsBO)),
                         new ReflectionPropertyDescriptor("scd_CustomField_spif_PK_String", typeof(SalesCompensationDetailsBO)) };

            //new ReflectionPropertyDescriptor("pwpsrd_RepairCompletedAtString_CustomField", typeof(ProjectsWarehousePostShowReportsDetailsBO)) };
        }


        [Description("scd_CustomField_AuditCount"), Browsable(true), DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
        public string scd_CustomField_AuditCount
        {
            get
            {
                string _auditCount = "0 Changes";
                using (DataAuditsBO loBO = new DataAuditsBO())
                {
                    loBO.FillByRecordPKAndTableName((int)this.CurrentRow[SalesCompensationDetailsBOFieldNames.scd_PK.ToString()], this.TableName);
                    if (loBO.Count > 0)
                        _auditCount = string.Format("View {0} Changes", loBO.Count);
                }
                return _auditCount;
            }
        }

        [Description("scd_CustomField_spif_PK_String"), Browsable(true), DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
        public string scd_CustomField_spif_PK_String
        {
            get
            {
                if (this.scd_spif_PK == 0)
                    return string.Empty;
                else
                    return this.scd_spif_PK.ToString();
            }
        }

        #endregion
    }
}
