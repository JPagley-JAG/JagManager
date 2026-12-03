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
    public partial class InternetSalesDetailsBO : BaseBO // MicroFour.StrataFrame.Business.BusinessLayer
    {

        #region Constructors

        /// <summary>
        /// Initializes a new instance of the BusinessObject1 class.
        /// </summary>
        public InternetSalesDetailsBO()
            : base()
        {
            InitializeComponent();
        }

        /// <summary>
        /// Initializes a new instance of the BusinessObject1 class.
        /// </summary>
        /// <param name="container">The IContainer to which this business object will be added.</param>
        public InternetSalesDetailsBO(IContainer container)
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
        protected InternetSalesDetailsBO(SerializationInfo info, StreamingContext context)
            : base(info, context)
        {
            InitializeComponent();
        }

        #endregion

        #region Data Retrieval Methods


        #endregion

        #region Event Handlers

        /// <summary>
        /// Checks the business rules on the current row
        /// </summary>
        /// <param name="e"></param>
        /// <remarks></remarks>
        private void InternetSalesDetailsBO_CheckRulesOnCurrentRow(CheckRulesEventArgs e)
        {

        }

        /// <summary>
        /// Sets the default values for a new row
        /// </summary>
        /// <remarks></remarks>
        private void InternetSalesDetailsBO_SetDefaultValues()
        {
            this.isd_ADPSalesStatus_dtfv_PK = 0;
            this.isd_ApprovalStatus_dtfv_PK = 0;
            this.isd_BackEndAmount = 0;
            this.isd_CreatedAt = DateTime.Now;
            this.isd_CreatedBy_us_PK = MicroFour.StrataFrame.Security.SecurityBasics.CurrentUser.UserPK;
            this.isd_CustomerFirstName = string.Empty;
            this.isd_CustomerLastName = string.Empty;
            this.isd_DealNumber = string.Empty;
            this.isd_FrontEndAmount = 0;
            this.isd_NewUsedVehicle_dtfv_PK = 1; // 1 = New; 2 = Used 
            this.isd_Notes = string.Empty;
            this.isd_RollsAmount = 0;
            this.isd_SalesPerson = string.Empty;
            this.isd_Source = string.Empty;
            this.isd_SourceType_dtfv_PK = 0;
            this.isd_VehicleMake = string.Empty;
            this.isd_VehicleModel = string.Empty;
            this.isd_VehicleStockNumber = string.Empty;
            this.isd_VehicleTrade = string.Empty;
            this.isd_VehicleYear = string.Empty;
        }

        #endregion

        #region Custom Field Properties

        /// <summary>        
        /// Provider property descriptors for the custom bindable fields        
        /// </summary>        
        protected override FieldPropertyDescriptor[] GetCustomBindablePropertyDescriptors()
        {
            //-- Return the array of property descriptors            
            return new MicroFour.StrataFrame.Business.FieldPropertyDescriptor[] { new ReflectionPropertyDescriptor("isd_AuditCount_CustomField", typeof(InternetSalesDetailsBO)),
                         new ReflectionPropertyDescriptor("isd_FrontBackEndTotal_CustomField", typeof(InternetSalesDetailsBO)),
                         new ReflectionPropertyDescriptor("isd_NetCommissionTotal_CustomField", typeof(InternetSalesDetailsBO)),
                         new ReflectionPropertyDescriptor("isd_GrossTotal_CustomField", typeof(InternetSalesDetailsBO)) };

            //new ReflectionPropertyDescriptor("pwpsrd_RepairCompletedAtString_CustomField", typeof(ProjectsWarehousePostShowReportsDetailsBO)) };
        }


        [Description("isd_AuditCount_CustomField"), Browsable(true), DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
        public string isd_AuditCount_CustomField
        {
            get
            {
                string _auditCount = "0 Changes";
                using (DataAuditsBO loBO = new DataAuditsBO())
                {
                    loBO.FillByRecordPKAndTableName((int)this.isd_PK, this.TableName);
                    if (loBO.Count > 0)
                        _auditCount = string.Format("View {0} Changes", loBO.Count);
                }
                return _auditCount;
            }
        }

        [Description("isd_GrossTotal_CustomField"), Browsable(true), DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
        public decimal isd_GrossTotal_CustomField
        {
            get
            {
                decimal loFrontEndAmount = this.isd_FrontEndAmount;// this.CurrentRow[InternetSalesDetailsBOFieldNames.isd_FrontEndAmount.ToString()];
                decimal loBackEndAmount = this.isd_BackEndAmount; // this.CurrentRow[InternetSalesDetailsBOFieldNames.isd_BackEndAmount.ToString()];
                decimal loRollsAmount = this.isd_RollsAmount; // this.CurrentRow[InternetSalesDetailsBOFieldNames.isd_RollsAmount.ToString()];
                return loFrontEndAmount + loBackEndAmount + loRollsAmount;
            }

        }

        [Description("isd_FrontBackEndTotal_CustomField"), Browsable(true), DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
        public decimal isd_FrontBackEndTotal_CustomField
        {
            get
            {
                decimal loFrontEndAmount = this.isd_FrontEndAmount;// this.CurrentRow[InternetSalesDetailsBOFieldNames.isd_FrontEndAmount.ToString()];
                decimal loBackEndAmount = this.isd_BackEndAmount; // this.CurrentRow[InternetSalesDetailsBOFieldNames.isd_BackEndAmount.ToString()];
                return loFrontEndAmount + loBackEndAmount;
            }
        }

        [Description("isd_NetCommissionTotal_CustomField"), Browsable(true), DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
        public decimal isd_NetCommissionTotal_CustomField
        {
            get
            {
                decimal loGrossCommissionAmount = this.isd_GrossCommissionAmount;// this.CurrentRow[InternetSalesDetailsBOFieldNames.isd_FrontEndAmount.ToString()];
                decimal loBackEndAmount = this.isd_BackEndAmount; // this.CurrentRow[InternetSalesDetailsBOFieldNames.isd_BackEndAmount.ToString()];
                return loGrossCommissionAmount + loBackEndAmount;
            }
        }

        #endregion

    }
}
