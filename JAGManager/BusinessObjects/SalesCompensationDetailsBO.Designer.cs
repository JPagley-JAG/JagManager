using MicroFour.StrataFrame.Business;
using MicroFour.StrataFrame.Security;
using MicroFour.StrataFrame.UI.Windows.Forms;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.IO;

namespace JAGManager.BusinessObjects
{
    partial class SalesCompensationDetailsBO
    {

        #region Component Implementation

        /// <summary>
        /// Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary> 
        /// Clean up any resources being used.
        /// </summary>
        /// <param name="disposing">true if managed resources should be disposed; otherwise, false.</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        /// <summary>
        /// Required method for Designer support - do not modify
        /// the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            MicroFour.StrataFrame.Business.BusinessParentRelationship businessParentRelationship1 = new MicroFour.StrataFrame.Business.BusinessParentRelationship();
            // 
            // SalesCompensationDetailsBO
            // 
            businessParentRelationship1.ForeignKeyField = new string[] {
        "scd_sc_PK"};
            businessParentRelationship1.ParentBusinessObjectType = "JAGManager.BusinessObjects.SalesCompensationBO";
            businessParentRelationship1.ParentPrimaryKeyField = new string[] {
        "sc_PK"};
            this.ParentRelationship = businessParentRelationship1;
            this.RowVersionOrTimestampColumn = "scd_RowVersion";
            this.UpdateConcurrencyType = MicroFour.StrataFrame.Data.ConcurrencyTypeOptions.OptimisticRowVersion;
            this.BeforeSave += new MicroFour.StrataFrame.Business.BusinessLayer.BeforeSaveEventHandler(this.SalesCompensationDetailsBO_BeforeSave);
            this.CheckRulesOnCurrentRow += new MicroFour.StrataFrame.Business.BusinessLayer.CheckRulesOnCurrentRowEventHandler(this.SalesCompensationDetailsBO_CheckRulesOnCurrentRow);
            this.SetDefaultValues += new MicroFour.StrataFrame.Business.BusinessLayer.SetDefaultValuesEventHandler(this.SalesCompensationDetailsBO_SetDefaultValues);

        }

        #endregion


        #region BusinessLayer Overriden Methods & Properties

        /// <summary>
        /// The collection of required fields for the business object.
        /// </summary>
        [Browsable(false), DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
        public override RequiredFieldsCollection RequiredFields
        {
            get
            {
                return base.RequiredFields;
            }
            set
            {
                base.RequiredFields = value;
            }
        }

        /// <summary>
        /// Defines the constraint that defines the parent-child relationship between this business object type and another business object type.
        /// </summary>
        [Browsable(false), DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
        public override IBusinessParentRelationship ParentRelationship
        {
            get
            {
                return base.ParentRelationship;
            }
            set
            {
                base.ParentRelationship = value;
            }
        }

        /// <summary>
        /// Returns all of the field names in a single string in the form of [field1],[field2],...  This must be used in the place of '*' in select statements if Query Notifications are to be registered.
        /// </summary>
        protected override String AllFieldNames
        {
            get
            {
                return "[scd_PK],[scd_sc_PK],[scd_DealNumber],[scd_CustomerName],[scd_StockNumber],[scd_SaleDate],[scd_Commission_NewVehicleAmount],[scd_Commission_UsedVehicleAmount],[scd_Commission_SalesAmount],[scd_Commission_SalesGrossAmount],[scd_SpiffAmount],[scd_spif_PK],[scd_IsSpiffAmountApplyToPayrollDraw],[scd_Commission_ChristmasClubAmount],[scd_ARAmount],[scd_Note],[scd_AccountingPostedAt],[scd_CreatedBy_us_PK],[scd_CreatedAt],[scd_ModifiedBy_us_PK],[scd_ModifiedAt],[scd_RowVersion],[scd_MonthEndSpiffAmount]";
            }
        }

        /// <summary>
        /// The name of the database that contains the table to which this business object is mapped.
        /// </summary>
        public override String Database
        {
            get
            {
                return "JenkinsCars";
            }
        }

        private static string[] _PrimaryKeyFields = new string[] { "scd_PK" };
        /// <summary>
        /// Gets the field or fields that comprise the primary key for the business object.
        /// </summary>
        public override string[] PrimaryKeyFields
        {
            get
            {
                return _PrimaryKeyFields;
            }
        }

        /// <summary>
        /// The name of the table in the database to which this business object is mapped.
        /// </summary>
        public override String TableName
        {
            get
            {
                return "SalesCompensationDetails";
            }
        }

        /// <summary>
        /// The schema of the table in the database to which this business object is mapped.
        /// </summary>
        public override String TableSchema
        {
            get
            {
                return "dbo";
            }
        }

        /// <summary>
        /// Creates and returns an array of DataColumns that contains the schema for the table.  This is used to prevent a round trip to the server to aquire the initial schema for the internal DataTable.
        /// </summary>
        protected override DataColumn[] CreateTableSchema()
        {
            return new DataColumn[] {
new DataColumn("scd_PK", typeof(System.Int32)),
new DataColumn("scd_sc_PK", typeof(System.Int32)),
new DataColumn("scd_DealNumber", typeof(System.String)),
new DataColumn("scd_CustomerName", typeof(System.String)),
new DataColumn("scd_StockNumber", typeof(System.String)),
new DataColumn("scd_SaleDate", typeof(System.DateTime)),
new DataColumn("scd_Commission_NewVehicleAmount", typeof(System.Decimal)),
new DataColumn("scd_Commission_UsedVehicleAmount", typeof(System.Decimal)),
new DataColumn("scd_Commission_SalesAmount", typeof(System.Decimal)),
new DataColumn("scd_Commission_SalesGrossAmount", typeof(System.Decimal)),
new DataColumn("scd_SpiffAmount", typeof(System.Decimal)),
new DataColumn("scd_spif_PK", typeof(System.Int32)),
new DataColumn("scd_IsSpiffAmountApplyToPayrollDraw", typeof(System.Boolean)),
new DataColumn("scd_Commission_ChristmasClubAmount", typeof(System.Decimal)),
new DataColumn("scd_ARAmount", typeof(System.Decimal)),
new DataColumn("scd_Note", typeof(System.String)),
new DataColumn("scd_AccountingPostedAt", typeof(System.DateTime)),
new DataColumn("scd_CreatedBy_us_PK", typeof(System.Int32)),
new DataColumn("scd_CreatedAt", typeof(System.DateTime)),
new DataColumn("scd_ModifiedBy_us_PK", typeof(System.Int32)),
new DataColumn("scd_ModifiedAt", typeof(System.DateTime)),
new DataColumn("scd_RowVersion", typeof(System.Int32)),
new DataColumn("scd_MonthEndSpiffAmount", typeof(System.Decimal))};
        }

        /// <summary>
        /// Adds a broken rule to the business object's collection
        /// </summary>
        protected void AddBrokenRule(SalesCompensationDetailsBOFieldNames Field, string ErrorMessage)
        {
            base.AddBrokenRule(Field, ErrorMessage);
        }

        /// <summary>
        /// Adds a broken rule to the business object's collection
        /// </summary>
        protected new void AddBrokenRule(string FieldName, string ErrorMessage)
        {
            base.AddBrokenRule(FieldName, ErrorMessage);
        }

        /// <summary>
        /// Adds a broken rules to the business object's collection using the given message key to pull the error message from the localization database
        /// </summary>
        protected void AddBrokenRuleByKey(SalesCompensationDetailsBOFieldNames Field, string ErrorMessageKey)
        {
            base.AddBrokenRuleByKey(Field, ErrorMessageKey);
        }

        /// <summary>
        /// Adds a broken rules to the business object's collection using the given message key to pull the error message from the localization database
        /// </summary>
        protected new void AddBrokenRuleByKey(string FieldName, string ErrorMessageKey)
        {
            base.AddBrokenRuleByKey(FieldName, ErrorMessageKey);
        }

        /// <summary>
        /// Gets a collection of the names for all fields that belong to this business object and map to the database.
        /// </summary>
        public override List<string> AllFieldsList
        {
            get
            {
                return _AllFieldsList;
            }
        }

        /// <summary>
        /// Gets a dictionary of the DbTypes for all fields that belong to this business object and map to the database.
        /// </summary>
        public override Dictionary<string, DbType> FieldDbTypes
        {
            get
            {
                return _FieldDbTypes;
            }
        }

        /// <summary>
        /// Gets a dictionary of all fields within this business object that map to the FieldNames enumeration for this business object.
        /// </summary>
        public override BusinessLayerFieldEnumDictionary FieldEnums
        {
            get
            {
                return _FieldEnums;
            }
        }

        /// <summary>
        /// Gets a dictionary of all of the lengths for all fields within this business object that map to a field in the database.
        /// </summary>
        public override Dictionary<string, int> FieldLengths
        {
            get
            {
                return _FieldLengths;
            }
        }

        /// <summary>
        /// Gets a dictionary of the native DbType (SqlDbType, OracleType, OleDbType, etc.) for all fields within this buisness object that map to a field in the database.
        /// </summary>
        public override Dictionary<string, int> FieldNativeDbTypes
        {
            get
            {
                return _FieldNativeDbTypes;
            }
        }

        /// <summary>
        /// Gets a dictionary of the security permission keys for each field in the business object.
        /// </summary>
        public override Dictionary<string, string> FieldPermissionKeys
        {
            get
            {
                return _FieldPermissionKeys;
            }
        }

        #endregion

        #region Field Properties

        /// <summary>
        /// scd_PK
        /// </summary>
        [Browsable(false),
         BusinessFieldDisplayInEditor(),
         Description("scd_PK"),
         DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
        public System.Int32 scd_PK
        {
            get
            {
                return (System.Int32)this.CurrentRow["scd_PK"];
            }
            set
            {
                this.CurrentRow["scd_PK"] = value;
            }
        }

        /// <summary>
        /// scd_sc_PK
        /// </summary>
        [Browsable(false),
         BusinessFieldDisplayInEditor(),
         Description("scd_sc_PK"),
         DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
        public System.Int32 scd_sc_PK
        {
            get
            {
                return (System.Int32)this.CurrentRow["scd_sc_PK"];
            }
            set
            {
                this.CurrentRow["scd_sc_PK"] = value;
            }
        }

        /// <summary>
        /// Deal Number
        /// </summary>
        [Browsable(false),
         BusinessFieldDisplayInEditor(),
         Description("Deal Number"),
         DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
        public System.String scd_DealNumber
        {
            get
            {
                object loValue;
                loValue = this.CurrentRow["scd_DealNumber"];
                if (loValue == DBNull.Value)
                {
                    return string.Empty;
                }
                else
                {
                    return (System.String)loValue;
                }
            }
            set
            {
                if (value != string.Empty)
                {
                    this.CurrentRow["scd_DealNumber"] = value;
                }
                else
                {
                    this.CurrentRow["scd_DealNumber"] = DBNull.Value;
                }
            }
        }

        /// <summary>
        /// Customer Name
        /// </summary>
        [Browsable(false),
         BusinessFieldDisplayInEditor(),
         Description("Customer Name"),
         DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
        public System.String scd_CustomerName
        {
            get
            {
                object loValue;
                loValue = this.CurrentRow["scd_CustomerName"];
                if (loValue == DBNull.Value)
                {
                    return string.Empty;
                }
                else
                {
                    return (System.String)loValue;
                }
            }
            set
            {
                if (value != string.Empty)
                {
                    this.CurrentRow["scd_CustomerName"] = value;
                }
                else
                {
                    this.CurrentRow["scd_CustomerName"] = DBNull.Value;
                }
            }
        }

        /// <summary>
        /// Stock Number
        /// </summary>
        [Browsable(false),
         BusinessFieldDisplayInEditor(),
         Description("Stock Number"),
         DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
        public System.String scd_StockNumber
        {
            get
            {
                object loValue;
                loValue = this.CurrentRow["scd_StockNumber"];
                if (loValue == DBNull.Value)
                {
                    return string.Empty;
                }
                else
                {
                    return (System.String)loValue;
                }
            }
            set
            {
                if (value != string.Empty)
                {
                    this.CurrentRow["scd_StockNumber"] = value;
                }
                else
                {
                    this.CurrentRow["scd_StockNumber"] = DBNull.Value;
                }
            }
        }

        /// <summary>
        /// Sale Date
        /// </summary>
        [Browsable(false),
         BusinessFieldDisplayInEditor(),
         Description("Sale Date"),
         DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
        public System.DateTime scd_SaleDate
        {
            get
            {
                object loValue;
                loValue = this.CurrentRow["scd_SaleDate"];
                if (loValue == DBNull.Value)
                {
                    return new DateTime(1800, 1, 1);
                }
                else
                {
                    return (System.DateTime)loValue;
                }
            }
            set
            {
                if (value != new DateTime(1800, 1, 1))
                {
                    this.CurrentRow["scd_SaleDate"] = value;
                }
                else
                {
                    this.CurrentRow["scd_SaleDate"] = DBNull.Value;
                }
            }
        }

        /// <summary>
        /// New Vehicle Amount
        /// </summary>
        [Browsable(false),
         BusinessFieldDisplayInEditor(),
         Description("New Vehicle Amount"),
         DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
        public System.Decimal scd_Commission_NewVehicleAmount
        {
            get
            {
                return (System.Decimal)this.CurrentRow["scd_Commission_NewVehicleAmount"];
            }
            set
            {
                this.CurrentRow["scd_Commission_NewVehicleAmount"] = value;
            }
        }

        /// <summary>
        /// Used Vehicle Amount
        /// </summary>
        [Browsable(false),
         BusinessFieldDisplayInEditor(),
         Description("Used Vehicle Amount"),
         DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
        public System.Decimal scd_Commission_UsedVehicleAmount
        {
            get
            {
                return (System.Decimal)this.CurrentRow["scd_Commission_UsedVehicleAmount"];
            }
            set
            {
                this.CurrentRow["scd_Commission_UsedVehicleAmount"] = value;
            }
        }

        /// <summary>
        /// Sales
        /// </summary>
        [Browsable(false),
         BusinessFieldDisplayInEditor(),
         Description("Sales"),
         DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
        public System.Decimal scd_Commission_SalesAmount
        {
            get
            {
                return (System.Decimal)this.CurrentRow["scd_Commission_SalesAmount"];
            }
            set
            {
                this.CurrentRow["scd_Commission_SalesAmount"] = value;
            }
        }

        /// <summary>
        /// Gross Sales
        /// </summary>
        [Browsable(false),
         BusinessFieldDisplayInEditor(),
         Description("Gross Sales"),
         DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
        public System.Decimal scd_Commission_SalesGrossAmount
        {
            get
            {
                return (System.Decimal)this.CurrentRow["scd_Commission_SalesGrossAmount"];
            }
            set
            {
                this.CurrentRow["scd_Commission_SalesGrossAmount"] = value;
            }
        }

        /// <summary>
        /// Spiff Amount
        /// </summary>
        [Browsable(false),
         BusinessFieldDisplayInEditor(),
         Description("Spiff Amount"),
         DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
        public System.Decimal scd_SpiffAmount
        {
            get
            {
                return (System.Decimal)this.CurrentRow["scd_SpiffAmount"];
            }
            set
            {
                this.CurrentRow["scd_SpiffAmount"] = value;
            }
        }

        /// <summary>
        /// scd_spif_PK
        /// </summary>
        [Browsable(false),
         BusinessFieldDisplayInEditor(),
         Description("scd_spif_PK"),
         DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
        public System.Int32 scd_spif_PK
        {
            get
            {
                object loValue;
                loValue = this.CurrentRow["scd_spif_PK"];
                if (loValue == DBNull.Value)
                {
                    return 0;
                }
                else
                {
                    return (System.Int32)loValue;
                }
            }
            set
            {
                if (value != 0)
                {
                    this.CurrentRow["scd_spif_PK"] = value;
                }
                else
                {
                    this.CurrentRow["scd_spif_PK"] = DBNull.Value;
                }
            }
        }

        /// <summary>
        /// Is Spiff Amount Apply To Payroll Draw
        /// </summary>
        [Browsable(false),
         BusinessFieldDisplayInEditor(),
         Description("Is Spiff Amount Apply To Payroll Draw"),
         DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
        public System.Boolean scd_IsSpiffAmountApplyToPayrollDraw
        {
            get
            {
                return (System.Boolean)this.CurrentRow["scd_IsSpiffAmountApplyToPayrollDraw"];
            }
            set
            {
                this.CurrentRow["scd_IsSpiffAmountApplyToPayrollDraw"] = value;
            }
        }

        /// <summary>
        /// Christmas Club Amount
        /// </summary>
        [Browsable(false),
         BusinessFieldDisplayInEditor(),
         Description("Christmas Club Amount"),
         DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
        public System.Decimal scd_Commission_ChristmasClubAmount
        {
            get
            {
                return (System.Decimal)this.CurrentRow["scd_Commission_ChristmasClubAmount"];
            }
            set
            {
                this.CurrentRow["scd_Commission_ChristmasClubAmount"] = value;
            }
        }

        /// <summary>
        /// A/R Amount
        /// </summary>
        [Browsable(false),
         BusinessFieldDisplayInEditor(),
         Description("A/R Amount"),
         DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
        public System.Decimal scd_ARAmount
        {
            get
            {
                return (System.Decimal)this.CurrentRow["scd_ARAmount"];
            }
            set
            {
                this.CurrentRow["scd_ARAmount"] = value;
            }
        }

        /// <summary>
        /// Note
        /// </summary>
        [Browsable(false),
         BusinessFieldDisplayInEditor(),
         Description("Note"),
         DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
        public System.String scd_Note
        {
            get
            {
                object loValue;
                loValue = this.CurrentRow["scd_Note"];
                if (loValue == DBNull.Value)
                {
                    return string.Empty;
                }
                else
                {
                    return (System.String)loValue;
                }
            }
            set
            {
                if (value != string.Empty)
                {
                    this.CurrentRow["scd_Note"] = value;
                }
                else
                {
                    this.CurrentRow["scd_Note"] = DBNull.Value;
                }
            }
        }

        /// <summary>
        /// Accounting Posted At
        /// </summary>
        [Browsable(false),
         BusinessFieldDisplayInEditor(),
         Description("Accounting Posted At"),
         DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
        public System.DateTime scd_AccountingPostedAt
        {
            get
            {
                object loValue;
                loValue = this.CurrentRow["scd_AccountingPostedAt"];
                if (loValue == DBNull.Value)
                {
                    return new DateTime(1800, 1, 1);
                }
                else
                {
                    return (System.DateTime)loValue;
                }
            }
            set
            {
                if (value != new DateTime(1800, 1, 1))
                {
                    this.CurrentRow["scd_AccountingPostedAt"] = value;
                }
                else
                {
                    this.CurrentRow["scd_AccountingPostedAt"] = DBNull.Value;
                }
            }
        }

        /// <summary>
        /// scd_CreatedBy_us_PK
        /// </summary>
        [Browsable(false),
         BusinessFieldDisplayInEditor(),
         Description("scd_CreatedBy_us_PK"),
         DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
        public System.Int32 scd_CreatedBy_us_PK
        {
            get
            {
                return (System.Int32)this.CurrentRow["scd_CreatedBy_us_PK"];
            }
            set
            {
                this.CurrentRow["scd_CreatedBy_us_PK"] = value;
            }
        }

        /// <summary>
        /// scd_CreatedAt
        /// </summary>
        [Browsable(false),
         BusinessFieldDisplayInEditor(),
         Description("scd_CreatedAt"),
         DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
        public System.DateTime scd_CreatedAt
        {
            get
            {
                return (System.DateTime)this.CurrentRow["scd_CreatedAt"];
            }
            set
            {
                this.CurrentRow["scd_CreatedAt"] = value;
            }
        }

        /// <summary>
        /// scd_ModifiedBy_us_PK
        /// </summary>
        [Browsable(false),
         BusinessFieldDisplayInEditor(),
         Description("scd_ModifiedBy_us_PK"),
         DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
        public System.Int32 scd_ModifiedBy_us_PK
        {
            get
            {
                return (System.Int32)this.CurrentRow["scd_ModifiedBy_us_PK"];
            }
            set
            {
                this.CurrentRow["scd_ModifiedBy_us_PK"] = value;
            }
        }

        /// <summary>
        /// scd_ModifiedAt
        /// </summary>
        [Browsable(false),
         BusinessFieldDisplayInEditor(),
         Description("scd_ModifiedAt"),
         DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
        public System.DateTime scd_ModifiedAt
        {
            get
            {
                return (System.DateTime)this.CurrentRow["scd_ModifiedAt"];
            }
            set
            {
                this.CurrentRow["scd_ModifiedAt"] = value;
            }
        }

        /// <summary>
        /// scd_RowVersion
        /// </summary>
        [Browsable(false),
         BusinessFieldDisplayInEditor(),
         Description("scd_RowVersion"),
         DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
        public System.Int32 scd_RowVersion
        {
            get
            {
                return (System.Int32)this.CurrentRow["scd_RowVersion"];
            }
            set
            {
                this.CurrentRow["scd_RowVersion"] = value;
            }
        }

        /// <summary>
        /// Month End Spiff Amount
        /// </summary>
        [Browsable(false),
         BusinessFieldDisplayInEditor(),
         Description("Month End Spiff Amount"),
         DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
        public System.Decimal scd_MonthEndSpiffAmount
        {
            get
            {
                return (System.Decimal)this.CurrentRow["scd_MonthEndSpiffAmount"];
            }
            set
            {
                this.CurrentRow["scd_MonthEndSpiffAmount"] = value;
            }
        }

        #endregion

        #region Field Property Events

        #endregion

        #region Nested Types & Field Security

        /// <summary>
        /// Contains all of the field names that belong to the business object.
        /// </summary>
        public enum SalesCompensationDetailsBOFieldNames
        {
            scd_PK,
            scd_sc_PK,
            scd_DealNumber,
            scd_CustomerName,
            scd_StockNumber,
            scd_SaleDate,
            scd_Commission_NewVehicleAmount,
            scd_Commission_UsedVehicleAmount,
            scd_Commission_SalesAmount,
            scd_Commission_SalesGrossAmount,
            scd_SpiffAmount,
            scd_spif_PK,
            scd_IsSpiffAmountApplyToPayrollDraw,
            scd_Commission_ChristmasClubAmount,
            scd_ARAmount,
            scd_Note,
            scd_AccountingPostedAt,
            scd_CreatedBy_us_PK,
            scd_CreatedAt,
            scd_ModifiedBy_us_PK,
            scd_ModifiedAt,
            scd_RowVersion,
            scd_MonthEndSpiffAmount,
            CUSTOM_FIELD
        }

        /// <summary>
        /// Gets the System.Type of the enumeration that contains the field names for the business object.
        /// </summary>
        public override System.Type GetFieldEnumType()
        {
            return typeof(SalesCompensationDetailsBOFieldNames);
        }

        /// <summary>
        /// Creates a new CheckFieldSecurityEventArgs object that can be used with this business object type.
        /// </summary>
        protected override CheckFieldSecurityEventArgsBase CreateNewFieldSecurityEventArgs(System.Enum Field, string CustomField, string PermissionKey, PermissionInfo Perm)
        {
            return new CheckFieldSecurityEventArgs<SalesCompensationDetailsBOFieldNames>(Field, CustomField, PermissionKey, Perm);
        }

        /// <summary>
        /// Describes a method that will handle the CheckFieldScurity event.
        /// </summary>
        public delegate void CheckFieldSecurityEventHandler(object sender, CheckFieldSecurityEventArgs<SalesCompensationDetailsBOFieldNames> e);

        /// <summary>
        /// Occurs when the business objects needs to check the security on a field.
        /// </summary>
        public event CheckFieldSecurityEventHandler CheckFieldSecurity;

        /// <summary>
        /// Raises the CheckFieldSecurity event.
        /// </summary>
        protected override void OnCheckFieldSecurity(CheckFieldSecurityEventArgsBase e)
        {
            if (this.CheckFieldSecurity != null)
            {
                this.CheckFieldSecurity(this, (CheckFieldSecurityEventArgs<SalesCompensationDetailsBOFieldNames>)e);
            }
        }

        #endregion

        #region Item Property Implementation


        private static List<string> _AllFieldsList;
        private static Dictionary<string, DbType> _FieldDbTypes;
        private static BusinessLayerFieldEnumDictionary _FieldEnums;
        private static Dictionary<string, int> _FieldLengths;
        private static Dictionary<string, int> _FieldNativeDbTypes;
        private static Dictionary<string, string> _FieldPermissionKeys;

        /// <summary>
        /// Initializes the static members of the SalesCompensationDetailsBO class.
        /// </summary>
        static SalesCompensationDetailsBO()
        {
            //-- Create the new shared dictionary and populate it with an 
            //   instance of each property descriptor
            _PropertyDescriptors = new PropertyDescriptorDictionary(28);
            _PropertyDescriptors.Add("scd_PK", new FieldDescriptor(SalesCompensationDetailsBOFieldNames.scd_PK, typeof(System.Int32)));
            _PropertyDescriptors.Add("scd_sc_PK", new FieldDescriptor(SalesCompensationDetailsBOFieldNames.scd_sc_PK, typeof(System.Int32)));
            _PropertyDescriptors.Add("scd_DealNumber", new FieldDescriptor(SalesCompensationDetailsBOFieldNames.scd_DealNumber, typeof(System.String)));
            _PropertyDescriptors.Add("scd_CustomerName", new FieldDescriptor(SalesCompensationDetailsBOFieldNames.scd_CustomerName, typeof(System.String)));
            _PropertyDescriptors.Add("scd_StockNumber", new FieldDescriptor(SalesCompensationDetailsBOFieldNames.scd_StockNumber, typeof(System.String)));
            _PropertyDescriptors.Add("scd_SaleDate", new FieldDescriptor(SalesCompensationDetailsBOFieldNames.scd_SaleDate, typeof(System.DateTime)));
            _PropertyDescriptors.Add("scd_Commission_NewVehicleAmount", new FieldDescriptor(SalesCompensationDetailsBOFieldNames.scd_Commission_NewVehicleAmount, typeof(System.Decimal)));
            _PropertyDescriptors.Add("scd_Commission_UsedVehicleAmount", new FieldDescriptor(SalesCompensationDetailsBOFieldNames.scd_Commission_UsedVehicleAmount, typeof(System.Decimal)));
            _PropertyDescriptors.Add("scd_Commission_SalesAmount", new FieldDescriptor(SalesCompensationDetailsBOFieldNames.scd_Commission_SalesAmount, typeof(System.Decimal)));
            _PropertyDescriptors.Add("scd_Commission_SalesGrossAmount", new FieldDescriptor(SalesCompensationDetailsBOFieldNames.scd_Commission_SalesGrossAmount, typeof(System.Decimal)));
            _PropertyDescriptors.Add("scd_SpiffAmount", new FieldDescriptor(SalesCompensationDetailsBOFieldNames.scd_SpiffAmount, typeof(System.Decimal)));
            _PropertyDescriptors.Add("scd_spif_PK", new FieldDescriptor(SalesCompensationDetailsBOFieldNames.scd_spif_PK, typeof(System.Int32)));
            _PropertyDescriptors.Add("scd_IsSpiffAmountApplyToPayrollDraw", new FieldDescriptor(SalesCompensationDetailsBOFieldNames.scd_IsSpiffAmountApplyToPayrollDraw, typeof(System.Boolean)));
            _PropertyDescriptors.Add("scd_Commission_ChristmasClubAmount", new FieldDescriptor(SalesCompensationDetailsBOFieldNames.scd_Commission_ChristmasClubAmount, typeof(System.Decimal)));
            _PropertyDescriptors.Add("scd_ARAmount", new FieldDescriptor(SalesCompensationDetailsBOFieldNames.scd_ARAmount, typeof(System.Decimal)));
            _PropertyDescriptors.Add("scd_Note", new FieldDescriptor(SalesCompensationDetailsBOFieldNames.scd_Note, typeof(System.String)));
            _PropertyDescriptors.Add("scd_AccountingPostedAt", new FieldDescriptor(SalesCompensationDetailsBOFieldNames.scd_AccountingPostedAt, typeof(System.DateTime)));
            _PropertyDescriptors.Add("scd_CreatedBy_us_PK", new FieldDescriptor(SalesCompensationDetailsBOFieldNames.scd_CreatedBy_us_PK, typeof(System.Int32)));
            _PropertyDescriptors.Add("scd_CreatedAt", new FieldDescriptor(SalesCompensationDetailsBOFieldNames.scd_CreatedAt, typeof(System.DateTime)));
            _PropertyDescriptors.Add("scd_ModifiedBy_us_PK", new FieldDescriptor(SalesCompensationDetailsBOFieldNames.scd_ModifiedBy_us_PK, typeof(System.Int32)));
            _PropertyDescriptors.Add("scd_ModifiedAt", new FieldDescriptor(SalesCompensationDetailsBOFieldNames.scd_ModifiedAt, typeof(System.DateTime)));
            _PropertyDescriptors.Add("scd_RowVersion", new FieldDescriptor(SalesCompensationDetailsBOFieldNames.scd_RowVersion, typeof(System.Int32)));
            _PropertyDescriptors.Add("scd_MonthEndSpiffAmount", new FieldDescriptor(SalesCompensationDetailsBOFieldNames.scd_MonthEndSpiffAmount, typeof(System.Decimal)));

            _AllFieldsList = new List<string>(23);
            _AllFieldsList.Add("scd_PK");
            _AllFieldsList.Add("scd_sc_PK");
            _AllFieldsList.Add("scd_DealNumber");
            _AllFieldsList.Add("scd_CustomerName");
            _AllFieldsList.Add("scd_StockNumber");
            _AllFieldsList.Add("scd_SaleDate");
            _AllFieldsList.Add("scd_Commission_NewVehicleAmount");
            _AllFieldsList.Add("scd_Commission_UsedVehicleAmount");
            _AllFieldsList.Add("scd_Commission_SalesAmount");
            _AllFieldsList.Add("scd_Commission_SalesGrossAmount");
            _AllFieldsList.Add("scd_SpiffAmount");
            _AllFieldsList.Add("scd_spif_PK");
            _AllFieldsList.Add("scd_IsSpiffAmountApplyToPayrollDraw");
            _AllFieldsList.Add("scd_Commission_ChristmasClubAmount");
            _AllFieldsList.Add("scd_ARAmount");
            _AllFieldsList.Add("scd_Note");
            _AllFieldsList.Add("scd_AccountingPostedAt");
            _AllFieldsList.Add("scd_CreatedBy_us_PK");
            _AllFieldsList.Add("scd_CreatedAt");
            _AllFieldsList.Add("scd_ModifiedBy_us_PK");
            _AllFieldsList.Add("scd_ModifiedAt");
            _AllFieldsList.Add("scd_RowVersion");
            _AllFieldsList.Add("scd_MonthEndSpiffAmount");

            _FieldDbTypes = new Dictionary<string, DbType>(23);
            _FieldDbTypes.Add("scd_PK", DbType.Int32);
            _FieldDbTypes.Add("scd_sc_PK", DbType.Int32);
            _FieldDbTypes.Add("scd_DealNumber", DbType.String);
            _FieldDbTypes.Add("scd_CustomerName", DbType.String);
            _FieldDbTypes.Add("scd_StockNumber", DbType.String);
            _FieldDbTypes.Add("scd_SaleDate", DbType.DateTime);
            _FieldDbTypes.Add("scd_Commission_NewVehicleAmount", DbType.Currency);
            _FieldDbTypes.Add("scd_Commission_UsedVehicleAmount", DbType.Currency);
            _FieldDbTypes.Add("scd_Commission_SalesAmount", DbType.Currency);
            _FieldDbTypes.Add("scd_Commission_SalesGrossAmount", DbType.Currency);
            _FieldDbTypes.Add("scd_SpiffAmount", DbType.Currency);
            _FieldDbTypes.Add("scd_spif_PK", DbType.Int32);
            _FieldDbTypes.Add("scd_IsSpiffAmountApplyToPayrollDraw", DbType.Boolean);
            _FieldDbTypes.Add("scd_Commission_ChristmasClubAmount", DbType.Currency);
            _FieldDbTypes.Add("scd_ARAmount", DbType.Currency);
            _FieldDbTypes.Add("scd_Note", DbType.String);
            _FieldDbTypes.Add("scd_AccountingPostedAt", DbType.DateTime);
            _FieldDbTypes.Add("scd_CreatedBy_us_PK", DbType.Int32);
            _FieldDbTypes.Add("scd_CreatedAt", DbType.DateTime);
            _FieldDbTypes.Add("scd_ModifiedBy_us_PK", DbType.Int32);
            _FieldDbTypes.Add("scd_ModifiedAt", DbType.DateTime);
            _FieldDbTypes.Add("scd_RowVersion", DbType.Int32);
            _FieldDbTypes.Add("scd_MonthEndSpiffAmount", DbType.Currency);

            _FieldEnums = new BusinessLayerFieldEnumDictionary(24);
            _FieldEnums.Add("scd_PK", SalesCompensationDetailsBOFieldNames.scd_PK);
            _FieldEnums.Add("scd_sc_PK", SalesCompensationDetailsBOFieldNames.scd_sc_PK);
            _FieldEnums.Add("scd_DealNumber", SalesCompensationDetailsBOFieldNames.scd_DealNumber);
            _FieldEnums.Add("scd_CustomerName", SalesCompensationDetailsBOFieldNames.scd_CustomerName);
            _FieldEnums.Add("scd_StockNumber", SalesCompensationDetailsBOFieldNames.scd_StockNumber);
            _FieldEnums.Add("scd_SaleDate", SalesCompensationDetailsBOFieldNames.scd_SaleDate);
            _FieldEnums.Add("scd_Commission_NewVehicleAmount", SalesCompensationDetailsBOFieldNames.scd_Commission_NewVehicleAmount);
            _FieldEnums.Add("scd_Commission_UsedVehicleAmount", SalesCompensationDetailsBOFieldNames.scd_Commission_UsedVehicleAmount);
            _FieldEnums.Add("scd_Commission_SalesAmount", SalesCompensationDetailsBOFieldNames.scd_Commission_SalesAmount);
            _FieldEnums.Add("scd_Commission_SalesGrossAmount", SalesCompensationDetailsBOFieldNames.scd_Commission_SalesGrossAmount);
            _FieldEnums.Add("scd_SpiffAmount", SalesCompensationDetailsBOFieldNames.scd_SpiffAmount);
            _FieldEnums.Add("scd_spif_PK", SalesCompensationDetailsBOFieldNames.scd_spif_PK);
            _FieldEnums.Add("scd_IsSpiffAmountApplyToPayrollDraw", SalesCompensationDetailsBOFieldNames.scd_IsSpiffAmountApplyToPayrollDraw);
            _FieldEnums.Add("scd_Commission_ChristmasClubAmount", SalesCompensationDetailsBOFieldNames.scd_Commission_ChristmasClubAmount);
            _FieldEnums.Add("scd_ARAmount", SalesCompensationDetailsBOFieldNames.scd_ARAmount);
            _FieldEnums.Add("scd_Note", SalesCompensationDetailsBOFieldNames.scd_Note);
            _FieldEnums.Add("scd_AccountingPostedAt", SalesCompensationDetailsBOFieldNames.scd_AccountingPostedAt);
            _FieldEnums.Add("scd_CreatedBy_us_PK", SalesCompensationDetailsBOFieldNames.scd_CreatedBy_us_PK);
            _FieldEnums.Add("scd_CreatedAt", SalesCompensationDetailsBOFieldNames.scd_CreatedAt);
            _FieldEnums.Add("scd_ModifiedBy_us_PK", SalesCompensationDetailsBOFieldNames.scd_ModifiedBy_us_PK);
            _FieldEnums.Add("scd_ModifiedAt", SalesCompensationDetailsBOFieldNames.scd_ModifiedAt);
            _FieldEnums.Add("scd_RowVersion", SalesCompensationDetailsBOFieldNames.scd_RowVersion);
            _FieldEnums.Add("scd_MonthEndSpiffAmount", SalesCompensationDetailsBOFieldNames.scd_MonthEndSpiffAmount);
            _FieldEnums.Add("CUSTOM_FIELD", SalesCompensationDetailsBOFieldNames.CUSTOM_FIELD);

            _FieldLengths = new Dictionary<string, int>(23);
            _FieldLengths.Add("scd_PK", 0);
            _FieldLengths.Add("scd_sc_PK", 0);
            _FieldLengths.Add("scd_DealNumber", 50);
            _FieldLengths.Add("scd_CustomerName", 1000);
            _FieldLengths.Add("scd_StockNumber", 1000);
            _FieldLengths.Add("scd_SaleDate", 0);
            _FieldLengths.Add("scd_Commission_NewVehicleAmount", 0);
            _FieldLengths.Add("scd_Commission_UsedVehicleAmount", 0);
            _FieldLengths.Add("scd_Commission_SalesAmount", 0);
            _FieldLengths.Add("scd_Commission_SalesGrossAmount", 0);
            _FieldLengths.Add("scd_SpiffAmount", 0);
            _FieldLengths.Add("scd_spif_PK", 0);
            _FieldLengths.Add("scd_IsSpiffAmountApplyToPayrollDraw", 0);
            _FieldLengths.Add("scd_Commission_ChristmasClubAmount", 0);
            _FieldLengths.Add("scd_ARAmount", 0);
            _FieldLengths.Add("scd_Note", 1000);
            _FieldLengths.Add("scd_AccountingPostedAt", 0);
            _FieldLengths.Add("scd_CreatedBy_us_PK", 0);
            _FieldLengths.Add("scd_CreatedAt", 0);
            _FieldLengths.Add("scd_ModifiedBy_us_PK", 0);
            _FieldLengths.Add("scd_ModifiedAt", 0);
            _FieldLengths.Add("scd_RowVersion", 0);
            _FieldLengths.Add("scd_MonthEndSpiffAmount", 0);

            _FieldNativeDbTypes = new Dictionary<string, int>(23);
            _FieldNativeDbTypes.Add("scd_PK", (int)System.Data.SqlDbType.Int);
            _FieldNativeDbTypes.Add("scd_sc_PK", (int)System.Data.SqlDbType.Int);
            _FieldNativeDbTypes.Add("scd_DealNumber", (int)System.Data.SqlDbType.NVarChar);
            _FieldNativeDbTypes.Add("scd_CustomerName", (int)System.Data.SqlDbType.NVarChar);
            _FieldNativeDbTypes.Add("scd_StockNumber", (int)System.Data.SqlDbType.NVarChar);
            _FieldNativeDbTypes.Add("scd_SaleDate", (int)System.Data.SqlDbType.DateTime);
            _FieldNativeDbTypes.Add("scd_Commission_NewVehicleAmount", (int)System.Data.SqlDbType.Money);
            _FieldNativeDbTypes.Add("scd_Commission_UsedVehicleAmount", (int)System.Data.SqlDbType.Money);
            _FieldNativeDbTypes.Add("scd_Commission_SalesAmount", (int)System.Data.SqlDbType.Money);
            _FieldNativeDbTypes.Add("scd_Commission_SalesGrossAmount", (int)System.Data.SqlDbType.Money);
            _FieldNativeDbTypes.Add("scd_SpiffAmount", (int)System.Data.SqlDbType.Money);
            _FieldNativeDbTypes.Add("scd_spif_PK", (int)System.Data.SqlDbType.Int);
            _FieldNativeDbTypes.Add("scd_IsSpiffAmountApplyToPayrollDraw", (int)System.Data.SqlDbType.Bit);
            _FieldNativeDbTypes.Add("scd_Commission_ChristmasClubAmount", (int)System.Data.SqlDbType.Money);
            _FieldNativeDbTypes.Add("scd_ARAmount", (int)System.Data.SqlDbType.Money);
            _FieldNativeDbTypes.Add("scd_Note", (int)System.Data.SqlDbType.NVarChar);
            _FieldNativeDbTypes.Add("scd_AccountingPostedAt", (int)System.Data.SqlDbType.DateTime);
            _FieldNativeDbTypes.Add("scd_CreatedBy_us_PK", (int)System.Data.SqlDbType.Int);
            _FieldNativeDbTypes.Add("scd_CreatedAt", (int)System.Data.SqlDbType.DateTime);
            _FieldNativeDbTypes.Add("scd_ModifiedBy_us_PK", (int)System.Data.SqlDbType.Int);
            _FieldNativeDbTypes.Add("scd_ModifiedAt", (int)System.Data.SqlDbType.DateTime);
            _FieldNativeDbTypes.Add("scd_RowVersion", (int)System.Data.SqlDbType.Int);
            _FieldNativeDbTypes.Add("scd_MonthEndSpiffAmount", (int)System.Data.SqlDbType.Money);

            _FieldPermissionKeys = new Dictionary<string, string>(23);

        }

        private static bool _AreCustomDescriptorsEvaluated = false;
        protected override bool AreCustomDescriptorsEvaluated
        {
            get
            {
                bool llReturn = _AreCustomDescriptorsEvaluated;
                _AreCustomDescriptorsEvaluated = true;
                return llReturn;
            }
        }

        private static PropertyDescriptorDictionary _PropertyDescriptors;
        protected override PropertyDescriptorDictionary PropertyDescriptors
        {
            get
            {
                return _PropertyDescriptors;
            }
        }

        /// <summary>
        /// A PropertyDescriptor class used to Get and Set the value of fields within the SalesCompensationDetailsBO business object.
        /// </summary>
        private class FieldDescriptor :
        MicroFour.StrataFrame.Business.FieldPropertyDescriptor<SalesCompensationDetailsBOFieldNames>
        {
            public FieldDescriptor(SalesCompensationDetailsBOFieldNames field, Type fieldType) :
                base(field, fieldType) { }
            private static Type _ComponentType = typeof(SalesCompensationDetailsBO);
            public override object GetValue(object component)
            {
                switch (this.Field)
                {
                    case SalesCompensationDetailsBOFieldNames.scd_PK:
                        return ((SalesCompensationDetailsBO)component).scd_PK;
                    case SalesCompensationDetailsBOFieldNames.scd_sc_PK:
                        return ((SalesCompensationDetailsBO)component).scd_sc_PK;
                    case SalesCompensationDetailsBOFieldNames.scd_DealNumber:
                        return ((SalesCompensationDetailsBO)component).scd_DealNumber;
                    case SalesCompensationDetailsBOFieldNames.scd_CustomerName:
                        return ((SalesCompensationDetailsBO)component).scd_CustomerName;
                    case SalesCompensationDetailsBOFieldNames.scd_StockNumber:
                        return ((SalesCompensationDetailsBO)component).scd_StockNumber;
                    case SalesCompensationDetailsBOFieldNames.scd_SaleDate:
                        return ((SalesCompensationDetailsBO)component).scd_SaleDate;
                    case SalesCompensationDetailsBOFieldNames.scd_Commission_NewVehicleAmount:
                        return ((SalesCompensationDetailsBO)component).scd_Commission_NewVehicleAmount;
                    case SalesCompensationDetailsBOFieldNames.scd_Commission_UsedVehicleAmount:
                        return ((SalesCompensationDetailsBO)component).scd_Commission_UsedVehicleAmount;
                    case SalesCompensationDetailsBOFieldNames.scd_Commission_SalesAmount:
                        return ((SalesCompensationDetailsBO)component).scd_Commission_SalesAmount;
                    case SalesCompensationDetailsBOFieldNames.scd_Commission_SalesGrossAmount:
                        return ((SalesCompensationDetailsBO)component).scd_Commission_SalesGrossAmount;
                    case SalesCompensationDetailsBOFieldNames.scd_SpiffAmount:
                        return ((SalesCompensationDetailsBO)component).scd_SpiffAmount;
                    case SalesCompensationDetailsBOFieldNames.scd_spif_PK:
                        return ((SalesCompensationDetailsBO)component).scd_spif_PK;
                    case SalesCompensationDetailsBOFieldNames.scd_IsSpiffAmountApplyToPayrollDraw:
                        return ((SalesCompensationDetailsBO)component).scd_IsSpiffAmountApplyToPayrollDraw;
                    case SalesCompensationDetailsBOFieldNames.scd_Commission_ChristmasClubAmount:
                        return ((SalesCompensationDetailsBO)component).scd_Commission_ChristmasClubAmount;
                    case SalesCompensationDetailsBOFieldNames.scd_ARAmount:
                        return ((SalesCompensationDetailsBO)component).scd_ARAmount;
                    case SalesCompensationDetailsBOFieldNames.scd_Note:
                        return ((SalesCompensationDetailsBO)component).scd_Note;
                    case SalesCompensationDetailsBOFieldNames.scd_AccountingPostedAt:
                        return ((SalesCompensationDetailsBO)component).scd_AccountingPostedAt;
                    case SalesCompensationDetailsBOFieldNames.scd_CreatedBy_us_PK:
                        return ((SalesCompensationDetailsBO)component).scd_CreatedBy_us_PK;
                    case SalesCompensationDetailsBOFieldNames.scd_CreatedAt:
                        return ((SalesCompensationDetailsBO)component).scd_CreatedAt;
                    case SalesCompensationDetailsBOFieldNames.scd_ModifiedBy_us_PK:
                        return ((SalesCompensationDetailsBO)component).scd_ModifiedBy_us_PK;
                    case SalesCompensationDetailsBOFieldNames.scd_ModifiedAt:
                        return ((SalesCompensationDetailsBO)component).scd_ModifiedAt;
                    case SalesCompensationDetailsBOFieldNames.scd_RowVersion:
                        return ((SalesCompensationDetailsBO)component).scd_RowVersion;
                    case SalesCompensationDetailsBOFieldNames.scd_MonthEndSpiffAmount:
                        return ((SalesCompensationDetailsBO)component).scd_MonthEndSpiffAmount;
                    default:
                        throw new BusinessLayerException("Field not supported.");
                }
            }
            public override void SetValue(object component, object value)
            {
                switch (this.Field)
                {
                    case SalesCompensationDetailsBOFieldNames.scd_PK:
                        ((SalesCompensationDetailsBO)component).scd_PK = (System.Int32)value;
                        break;
                    case SalesCompensationDetailsBOFieldNames.scd_sc_PK:
                        ((SalesCompensationDetailsBO)component).scd_sc_PK = (System.Int32)value;
                        break;
                    case SalesCompensationDetailsBOFieldNames.scd_DealNumber:
                        ((SalesCompensationDetailsBO)component).scd_DealNumber = (System.String)value;
                        break;
                    case SalesCompensationDetailsBOFieldNames.scd_CustomerName:
                        ((SalesCompensationDetailsBO)component).scd_CustomerName = (System.String)value;
                        break;
                    case SalesCompensationDetailsBOFieldNames.scd_StockNumber:
                        ((SalesCompensationDetailsBO)component).scd_StockNumber = (System.String)value;
                        break;
                    case SalesCompensationDetailsBOFieldNames.scd_SaleDate:
                        ((SalesCompensationDetailsBO)component).scd_SaleDate = (System.DateTime)value;
                        break;
                    case SalesCompensationDetailsBOFieldNames.scd_Commission_NewVehicleAmount:
                        ((SalesCompensationDetailsBO)component).scd_Commission_NewVehicleAmount = (System.Decimal)value;
                        break;
                    case SalesCompensationDetailsBOFieldNames.scd_Commission_UsedVehicleAmount:
                        ((SalesCompensationDetailsBO)component).scd_Commission_UsedVehicleAmount = (System.Decimal)value;
                        break;
                    case SalesCompensationDetailsBOFieldNames.scd_Commission_SalesAmount:
                        ((SalesCompensationDetailsBO)component).scd_Commission_SalesAmount = (System.Decimal)value;
                        break;
                    case SalesCompensationDetailsBOFieldNames.scd_Commission_SalesGrossAmount:
                        ((SalesCompensationDetailsBO)component).scd_Commission_SalesGrossAmount = (System.Decimal)value;
                        break;
                    case SalesCompensationDetailsBOFieldNames.scd_SpiffAmount:
                        ((SalesCompensationDetailsBO)component).scd_SpiffAmount = (System.Decimal)value;
                        break;
                    case SalesCompensationDetailsBOFieldNames.scd_spif_PK:
                        ((SalesCompensationDetailsBO)component).scd_spif_PK = (System.Int32)value;
                        break;
                    case SalesCompensationDetailsBOFieldNames.scd_IsSpiffAmountApplyToPayrollDraw:
                        ((SalesCompensationDetailsBO)component).scd_IsSpiffAmountApplyToPayrollDraw = (System.Boolean)value;
                        break;
                    case SalesCompensationDetailsBOFieldNames.scd_Commission_ChristmasClubAmount:
                        ((SalesCompensationDetailsBO)component).scd_Commission_ChristmasClubAmount = (System.Decimal)value;
                        break;
                    case SalesCompensationDetailsBOFieldNames.scd_ARAmount:
                        ((SalesCompensationDetailsBO)component).scd_ARAmount = (System.Decimal)value;
                        break;
                    case SalesCompensationDetailsBOFieldNames.scd_Note:
                        ((SalesCompensationDetailsBO)component).scd_Note = (System.String)value;
                        break;
                    case SalesCompensationDetailsBOFieldNames.scd_AccountingPostedAt:
                        ((SalesCompensationDetailsBO)component).scd_AccountingPostedAt = (System.DateTime)value;
                        break;
                    case SalesCompensationDetailsBOFieldNames.scd_CreatedBy_us_PK:
                        ((SalesCompensationDetailsBO)component).scd_CreatedBy_us_PK = (System.Int32)value;
                        break;
                    case SalesCompensationDetailsBOFieldNames.scd_CreatedAt:
                        ((SalesCompensationDetailsBO)component).scd_CreatedAt = (System.DateTime)value;
                        break;
                    case SalesCompensationDetailsBOFieldNames.scd_ModifiedBy_us_PK:
                        ((SalesCompensationDetailsBO)component).scd_ModifiedBy_us_PK = (System.Int32)value;
                        break;
                    case SalesCompensationDetailsBOFieldNames.scd_ModifiedAt:
                        ((SalesCompensationDetailsBO)component).scd_ModifiedAt = (System.DateTime)value;
                        break;
                    case SalesCompensationDetailsBOFieldNames.scd_RowVersion:
                        ((SalesCompensationDetailsBO)component).scd_RowVersion = (System.Int32)value;
                        break;
                    case SalesCompensationDetailsBOFieldNames.scd_MonthEndSpiffAmount:
                        ((SalesCompensationDetailsBO)component).scd_MonthEndSpiffAmount = (System.Decimal)value;
                        break;
                    default:
                        throw new BusinessLayerException("Field not supported.");
                }
            }
            public override Type ComponentType
            {
                get
                {
                    return _ComponentType;
                }
            }
        }

        #endregion

    }

}
