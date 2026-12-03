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
    partial class SpiffsBO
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
            // 
            // SpiffsBO
            // 
            this.RowVersionOrTimestampColumn = "spif_RowVersion";
            this.UpdateConcurrencyType = MicroFour.StrataFrame.Data.ConcurrencyTypeOptions.OptimisticRowVersion;
            this.BeforeSave += new MicroFour.StrataFrame.Business.BusinessLayer.BeforeSaveEventHandler(this.SpiffsBO_BeforeSave);
            this.CheckRulesOnCurrentRow += new MicroFour.StrataFrame.Business.BusinessLayer.CheckRulesOnCurrentRowEventHandler(this.SpiffsBO_CheckRulesOnCurrentRow);
            this.SetDefaultValues += new MicroFour.StrataFrame.Business.BusinessLayer.SetDefaultValuesEventHandler(this.SpiffsBO_SetDefaultValues);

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
                return "[spif_PK],[spif_sp_PK],[spif_CashAmount],[spif_Amount],[spif_EndOfMonthAmount],[spif_EndOfMonthRegularPayAmount],[spif_IsEndOfMonth],[spif_IsEndOfMonthRegularPay],[spif_IsApplyToPayrollDraw],[spif_SaleDate],[spif_PayrollDate],[spif_ExpenseMonthDate],[spif_CustomerName],[spif_StockNumber],[spif_Note],[spif_IsVerified],[spif_VerifiedBy_us_PK],[spif_VerifiedAt],[spif_IsApproved],[spif_ApprovedBy_us_PK],[spif_ApprovedAt],[spif_CreatedByName],[spif_CreatedAt],[spif_ModifiedByName],[spif_ModifiedAt],[spif_RowVersion]";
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

        private static string[] _PrimaryKeyFields = new string[] { "spif_PK" };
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
                return "Spiffs";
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
new DataColumn("spif_PK", typeof(System.Int32)),
new DataColumn("spif_sp_PK", typeof(System.Int32)),
new DataColumn("spif_CashAmount", typeof(System.Decimal)),
new DataColumn("spif_Amount", typeof(System.Decimal)),
new DataColumn("spif_EndOfMonthAmount", typeof(System.Decimal)),
new DataColumn("spif_EndOfMonthRegularPayAmount", typeof(System.Decimal)),
new DataColumn("spif_IsEndOfMonth", typeof(System.Boolean)),
new DataColumn("spif_IsEndOfMonthRegularPay", typeof(System.Boolean)),
new DataColumn("spif_IsApplyToPayrollDraw", typeof(System.Boolean)),
new DataColumn("spif_SaleDate", typeof(System.DateTime)),
new DataColumn("spif_PayrollDate", typeof(System.DateTime)),
new DataColumn("spif_ExpenseMonthDate", typeof(System.DateTime)),
new DataColumn("spif_CustomerName", typeof(System.String)),
new DataColumn("spif_StockNumber", typeof(System.String)),
new DataColumn("spif_Note", typeof(System.String)),
new DataColumn("spif_IsVerified", typeof(System.Boolean)),
new DataColumn("spif_VerifiedBy_us_PK", typeof(System.Int32)),
new DataColumn("spif_VerifiedAt", typeof(System.DateTime)),
new DataColumn("spif_IsApproved", typeof(System.Boolean)),
new DataColumn("spif_ApprovedBy_us_PK", typeof(System.Int32)),
new DataColumn("spif_ApprovedAt", typeof(System.DateTime)),
new DataColumn("spif_CreatedByName", typeof(System.String)),
new DataColumn("spif_CreatedAt", typeof(System.DateTime)),
new DataColumn("spif_ModifiedByName", typeof(System.String)),
new DataColumn("spif_ModifiedAt", typeof(System.DateTime)),
new DataColumn("spif_RowVersion", typeof(System.Int32))};
        }

        /// <summary>
        /// Adds a broken rule to the business object's collection
        /// </summary>
        protected void AddBrokenRule(SpiffsBOFieldNames Field, string ErrorMessage)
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
        protected void AddBrokenRuleByKey(SpiffsBOFieldNames Field, string ErrorMessageKey)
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
        /// spif_PK
        /// </summary>
        [Browsable(false),
         BusinessFieldDisplayInEditor(),
         Description("spif_PK"),
         DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
        public System.Int32 spif_PK
        {
            get
            {
                return (System.Int32)this.CurrentRow["spif_PK"];
            }
            set
            {
                this.CurrentRow["spif_PK"] = value;
            }
        }

        /// <summary>
        /// spif_sp_PK
        /// </summary>
        [Browsable(false),
         BusinessFieldDisplayInEditor(),
         Description("spif_sp_PK"),
         DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
        public System.Int32 spif_sp_PK
        {
            get
            {
                return (System.Int32)this.CurrentRow["spif_sp_PK"];
            }
            set
            {
                this.CurrentRow["spif_sp_PK"] = value;
            }
        }

        /// <summary>
        /// Cash Amount
        /// </summary>
        [Browsable(false),
         BusinessFieldDisplayInEditor(),
         Description("Cash Amount"),
         DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
        public System.Decimal spif_CashAmount
        {
            get
            {
                return (System.Decimal)this.CurrentRow["spif_CashAmount"];
            }
            set
            {
                this.CurrentRow["spif_CashAmount"] = value;
            }
        }

        /// <summary>
        /// Amount
        /// </summary>
        [Browsable(false),
         BusinessFieldDisplayInEditor(),
         Description("Amount"),
         DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
        public System.Decimal spif_Amount
        {
            get
            {
                return (System.Decimal)this.CurrentRow["spif_Amount"];
            }
            set
            {
                this.CurrentRow["spif_Amount"] = value;
            }
        }

        /// <summary>
        /// End of Month Bonus Amount
        /// </summary>
        [Browsable(false),
         BusinessFieldDisplayInEditor(),
         Description("End of Month Bonus Amount"),
         DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
        public System.Decimal spif_EndOfMonthAmount
        {
            get
            {
                return (System.Decimal)this.CurrentRow["spif_EndOfMonthAmount"];
            }
            set
            {
                this.CurrentRow["spif_EndOfMonthAmount"] = value;
            }
        }

        /// <summary>
        /// End of Month Regular Pay Amount
        /// </summary>
        [Browsable(false),
         BusinessFieldDisplayInEditor(),
         Description("End of Month Regular Pay Amount"),
         DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
        public System.Decimal spif_EndOfMonthRegularPayAmount
        {
            get
            {
                return (System.Decimal)this.CurrentRow["spif_EndOfMonthRegularPayAmount"];
            }
            set
            {
                this.CurrentRow["spif_EndOfMonthRegularPayAmount"] = value;
            }
        }

        /// <summary>
        /// Is End of Month Bonus
        /// </summary>
        [Browsable(false),
         BusinessFieldDisplayInEditor(),
         Description("Is End of Month Bonus"),
         DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
        public System.Boolean spif_IsEndOfMonth
        {
            get
            {
                return (System.Boolean)this.CurrentRow["spif_IsEndOfMonth"];
            }
            set
            {
                this.CurrentRow["spif_IsEndOfMonth"] = value;
            }
        }

        /// <summary>
        /// Is End of Month Reqular Pay
        /// </summary>
        [Browsable(false),
         BusinessFieldDisplayInEditor(),
         Description("Is End of Month Reqular Pay"),
         DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
        public System.Boolean spif_IsEndOfMonthRegularPay
        {
            get
            {
                return (System.Boolean)this.CurrentRow["spif_IsEndOfMonthRegularPay"];
            }
            set
            {
                this.CurrentRow["spif_IsEndOfMonthRegularPay"] = value;
            }
        }

        /// <summary>
        /// Is Apply To Payroll Draw
        /// </summary>
        [Browsable(false),
         BusinessFieldDisplayInEditor(),
         Description("Is Apply To Payroll Draw"),
         DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
        public System.Boolean spif_IsApplyToPayrollDraw
        {
            get
            {
                return (System.Boolean)this.CurrentRow["spif_IsApplyToPayrollDraw"];
            }
            set
            {
                this.CurrentRow["spif_IsApplyToPayrollDraw"] = value;
            }
        }

        /// <summary>
        /// Sale Date
        /// </summary>
        [Browsable(false),
         BusinessFieldDisplayInEditor(),
         Description("Sale Date"),
         DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
        public System.DateTime spif_SaleDate
        {
            get
            {
                object loValue;
                loValue = this.CurrentRow["spif_SaleDate"];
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
                    this.CurrentRow["spif_SaleDate"] = value;
                }
                else
                {
                    this.CurrentRow["spif_SaleDate"] = DBNull.Value;
                }
            }
        }

        /// <summary>
        /// Payroll Date
        /// </summary>
        [Browsable(false),
         BusinessFieldDisplayInEditor(),
         Description("Payroll Date"),
         DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
        public System.DateTime spif_PayrollDate
        {
            get
            {
                object loValue;
                loValue = this.CurrentRow["spif_PayrollDate"];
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
                    this.CurrentRow["spif_PayrollDate"] = value;
                }
                else
                {
                    this.CurrentRow["spif_PayrollDate"] = DBNull.Value;
                }
            }
        }

        /// <summary>
        /// Expense Month Date
        /// </summary>
        [Browsable(false),
         BusinessFieldDisplayInEditor(),
         Description("Expense Month Date"),
         DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
        public System.DateTime spif_ExpenseMonthDate
        {
            get
            {
                object loValue;
                loValue = this.CurrentRow["spif_ExpenseMonthDate"];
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
                    this.CurrentRow["spif_ExpenseMonthDate"] = value;
                }
                else
                {
                    this.CurrentRow["spif_ExpenseMonthDate"] = DBNull.Value;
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
        public System.String spif_CustomerName
        {
            get
            {
                object loValue;
                loValue = this.CurrentRow["spif_CustomerName"];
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
                    this.CurrentRow["spif_CustomerName"] = value;
                }
                else
                {
                    this.CurrentRow["spif_CustomerName"] = DBNull.Value;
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
        public System.String spif_StockNumber
        {
            get
            {
                object loValue;
                loValue = this.CurrentRow["spif_StockNumber"];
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
                    this.CurrentRow["spif_StockNumber"] = value;
                }
                else
                {
                    this.CurrentRow["spif_StockNumber"] = DBNull.Value;
                }
            }
        }

        /// <summary>
        /// Note
        /// </summary>
        [Browsable(false),
         BusinessFieldDisplayInEditor(),
         Description("Note"),
         DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
        public System.String spif_Note
        {
            get
            {
                object loValue;
                loValue = this.CurrentRow["spif_Note"];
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
                    this.CurrentRow["spif_Note"] = value;
                }
                else
                {
                    this.CurrentRow["spif_Note"] = DBNull.Value;
                }
            }
        }

        /// <summary>
        /// Is Verified
        /// </summary>
        [Browsable(false),
         BusinessFieldDisplayInEditor(),
         Description("Is Verified"),
         DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
        public System.Boolean spif_IsVerified
        {
            get
            {
                return (System.Boolean)this.CurrentRow["spif_IsVerified"];
            }
            set
            {
                this.CurrentRow["spif_IsVerified"] = value;
            }
        }

        /// <summary>
        /// Verified By ID
        /// </summary>
        [Browsable(false),
         BusinessFieldDisplayInEditor(),
         Description("Verified By ID"),
         DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
        public System.Int32 spif_VerifiedBy_us_PK
        {
            get
            {
                object loValue;
                loValue = this.CurrentRow["spif_VerifiedBy_us_PK"];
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
                    this.CurrentRow["spif_VerifiedBy_us_PK"] = value;
                }
                else
                {
                    this.CurrentRow["spif_VerifiedBy_us_PK"] = DBNull.Value;
                }
            }
        }

        /// <summary>
        /// Verified At
        /// </summary>
        [Browsable(false),
         BusinessFieldDisplayInEditor(),
         Description("Verified At"),
         DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
        public System.DateTime spif_VerifiedAt
        {
            get
            {
                object loValue;
                loValue = this.CurrentRow["spif_VerifiedAt"];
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
                    this.CurrentRow["spif_VerifiedAt"] = value;
                }
                else
                {
                    this.CurrentRow["spif_VerifiedAt"] = DBNull.Value;
                }
            }
        }

        /// <summary>
        /// Is Approved
        /// </summary>
        [Browsable(false),
         BusinessFieldDisplayInEditor(),
         Description("Is Approved"),
         DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
        public System.Boolean spif_IsApproved
        {
            get
            {
                return (System.Boolean)this.CurrentRow["spif_IsApproved"];
            }
            set
            {
                this.CurrentRow["spif_IsApproved"] = value;
            }
        }

        /// <summary>
        /// Approved By ID
        /// </summary>
        [Browsable(false),
         BusinessFieldDisplayInEditor(),
         Description("Approved By ID"),
         DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
        public System.Int32 spif_ApprovedBy_us_PK
        {
            get
            {
                object loValue;
                loValue = this.CurrentRow["spif_ApprovedBy_us_PK"];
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
                    this.CurrentRow["spif_ApprovedBy_us_PK"] = value;
                }
                else
                {
                    this.CurrentRow["spif_ApprovedBy_us_PK"] = DBNull.Value;
                }
            }
        }

        /// <summary>
        /// Approved At
        /// </summary>
        [Browsable(false),
         BusinessFieldDisplayInEditor(),
         Description("Approved At"),
         DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
        public System.DateTime spif_ApprovedAt
        {
            get
            {
                object loValue;
                loValue = this.CurrentRow["spif_ApprovedAt"];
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
                    this.CurrentRow["spif_ApprovedAt"] = value;
                }
                else
                {
                    this.CurrentRow["spif_ApprovedAt"] = DBNull.Value;
                }
            }
        }

        /// <summary>
        /// spif_CreatedByName
        /// </summary>
        [Browsable(false),
         BusinessFieldDisplayInEditor(),
         Description("spif_CreatedByName"),
         DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
        public System.String spif_CreatedByName
        {
            get
            {
                return (System.String)this.CurrentRow["spif_CreatedByName"];
            }
            set
            {
                this.CurrentRow["spif_CreatedByName"] = value;
            }
        }

        /// <summary>
        /// spif_CreatedAt
        /// </summary>
        [Browsable(false),
         BusinessFieldDisplayInEditor(),
         Description("spif_CreatedAt"),
         DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
        public System.DateTime spif_CreatedAt
        {
            get
            {
                return (System.DateTime)this.CurrentRow["spif_CreatedAt"];
            }
            set
            {
                this.CurrentRow["spif_CreatedAt"] = value;
            }
        }

        /// <summary>
        /// spif_ModifiedByName
        /// </summary>
        [Browsable(false),
         BusinessFieldDisplayInEditor(),
         Description("spif_ModifiedByName"),
         DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
        public System.String spif_ModifiedByName
        {
            get
            {
                return (System.String)this.CurrentRow["spif_ModifiedByName"];
            }
            set
            {
                this.CurrentRow["spif_ModifiedByName"] = value;
            }
        }

        /// <summary>
        /// spif_ModifiedAt
        /// </summary>
        [Browsable(false),
         BusinessFieldDisplayInEditor(),
         Description("spif_ModifiedAt"),
         DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
        public System.DateTime spif_ModifiedAt
        {
            get
            {
                return (System.DateTime)this.CurrentRow["spif_ModifiedAt"];
            }
            set
            {
                this.CurrentRow["spif_ModifiedAt"] = value;
            }
        }

        /// <summary>
        /// spif_RowVersion
        /// </summary>
        [Browsable(false),
         BusinessFieldDisplayInEditor(),
         Description("spif_RowVersion"),
         DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
        public System.Int32 spif_RowVersion
        {
            get
            {
                return (System.Int32)this.CurrentRow["spif_RowVersion"];
            }
            set
            {
                this.CurrentRow["spif_RowVersion"] = value;
            }
        }

        #endregion

        #region Field Property Events

        #endregion

        #region Nested Types & Field Security

        /// <summary>
        /// Contains all of the field names that belong to the business object.
        /// </summary>
        public enum SpiffsBOFieldNames
        {
            spif_PK,
            spif_sp_PK,
            spif_CashAmount,
            spif_Amount,
            spif_EndOfMonthAmount,
            spif_EndOfMonthRegularPayAmount,
            spif_IsEndOfMonth,
            spif_IsEndOfMonthRegularPay,
            spif_IsApplyToPayrollDraw,
            spif_SaleDate,
            spif_PayrollDate,
            spif_ExpenseMonthDate,
            spif_CustomerName,
            spif_StockNumber,
            spif_Note,
            spif_IsVerified,
            spif_VerifiedBy_us_PK,
            spif_VerifiedAt,
            spif_IsApproved,
            spif_ApprovedBy_us_PK,
            spif_ApprovedAt,
            spif_CreatedByName,
            spif_CreatedAt,
            spif_ModifiedByName,
            spif_ModifiedAt,
            spif_RowVersion,
            CUSTOM_FIELD
        }

        /// <summary>
        /// Gets the System.Type of the enumeration that contains the field names for the business object.
        /// </summary>
        public override System.Type GetFieldEnumType()
        {
            return typeof(SpiffsBOFieldNames);
        }

        /// <summary>
        /// Creates a new CheckFieldSecurityEventArgs object that can be used with this business object type.
        /// </summary>
        protected override CheckFieldSecurityEventArgsBase CreateNewFieldSecurityEventArgs(System.Enum Field, string CustomField, string PermissionKey, PermissionInfo Perm)
        {
            return new CheckFieldSecurityEventArgs<SpiffsBOFieldNames>(Field, CustomField, PermissionKey, Perm);
        }

        /// <summary>
        /// Describes a method that will handle the CheckFieldScurity event.
        /// </summary>
        public delegate void CheckFieldSecurityEventHandler(object sender, CheckFieldSecurityEventArgs<SpiffsBOFieldNames> e);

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
                this.CheckFieldSecurity(this, (CheckFieldSecurityEventArgs<SpiffsBOFieldNames>)e);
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
        /// Initializes the static members of the SpiffsBO class.
        /// </summary>
        static SpiffsBO()
        {
            //-- Create the new shared dictionary and populate it with an 
            //   instance of each property descriptor
            _PropertyDescriptors = new PropertyDescriptorDictionary(31);
            _PropertyDescriptors.Add("spif_PK", new FieldDescriptor(SpiffsBOFieldNames.spif_PK, typeof(System.Int32)));
            _PropertyDescriptors.Add("spif_sp_PK", new FieldDescriptor(SpiffsBOFieldNames.spif_sp_PK, typeof(System.Int32)));
            _PropertyDescriptors.Add("spif_CashAmount", new FieldDescriptor(SpiffsBOFieldNames.spif_CashAmount, typeof(System.Decimal)));
            _PropertyDescriptors.Add("spif_Amount", new FieldDescriptor(SpiffsBOFieldNames.spif_Amount, typeof(System.Decimal)));
            _PropertyDescriptors.Add("spif_EndOfMonthAmount", new FieldDescriptor(SpiffsBOFieldNames.spif_EndOfMonthAmount, typeof(System.Decimal)));
            _PropertyDescriptors.Add("spif_EndOfMonthRegularPayAmount", new FieldDescriptor(SpiffsBOFieldNames.spif_EndOfMonthRegularPayAmount, typeof(System.Decimal)));
            _PropertyDescriptors.Add("spif_IsEndOfMonth", new FieldDescriptor(SpiffsBOFieldNames.spif_IsEndOfMonth, typeof(System.Boolean)));
            _PropertyDescriptors.Add("spif_IsEndOfMonthRegularPay", new FieldDescriptor(SpiffsBOFieldNames.spif_IsEndOfMonthRegularPay, typeof(System.Boolean)));
            _PropertyDescriptors.Add("spif_IsApplyToPayrollDraw", new FieldDescriptor(SpiffsBOFieldNames.spif_IsApplyToPayrollDraw, typeof(System.Boolean)));
            _PropertyDescriptors.Add("spif_SaleDate", new FieldDescriptor(SpiffsBOFieldNames.spif_SaleDate, typeof(System.DateTime)));
            _PropertyDescriptors.Add("spif_PayrollDate", new FieldDescriptor(SpiffsBOFieldNames.spif_PayrollDate, typeof(System.DateTime)));
            _PropertyDescriptors.Add("spif_ExpenseMonthDate", new FieldDescriptor(SpiffsBOFieldNames.spif_ExpenseMonthDate, typeof(System.DateTime)));
            _PropertyDescriptors.Add("spif_CustomerName", new FieldDescriptor(SpiffsBOFieldNames.spif_CustomerName, typeof(System.String)));
            _PropertyDescriptors.Add("spif_StockNumber", new FieldDescriptor(SpiffsBOFieldNames.spif_StockNumber, typeof(System.String)));
            _PropertyDescriptors.Add("spif_Note", new FieldDescriptor(SpiffsBOFieldNames.spif_Note, typeof(System.String)));
            _PropertyDescriptors.Add("spif_IsVerified", new FieldDescriptor(SpiffsBOFieldNames.spif_IsVerified, typeof(System.Boolean)));
            _PropertyDescriptors.Add("spif_VerifiedBy_us_PK", new FieldDescriptor(SpiffsBOFieldNames.spif_VerifiedBy_us_PK, typeof(System.Int32)));
            _PropertyDescriptors.Add("spif_VerifiedAt", new FieldDescriptor(SpiffsBOFieldNames.spif_VerifiedAt, typeof(System.DateTime)));
            _PropertyDescriptors.Add("spif_IsApproved", new FieldDescriptor(SpiffsBOFieldNames.spif_IsApproved, typeof(System.Boolean)));
            _PropertyDescriptors.Add("spif_ApprovedBy_us_PK", new FieldDescriptor(SpiffsBOFieldNames.spif_ApprovedBy_us_PK, typeof(System.Int32)));
            _PropertyDescriptors.Add("spif_ApprovedAt", new FieldDescriptor(SpiffsBOFieldNames.spif_ApprovedAt, typeof(System.DateTime)));
            _PropertyDescriptors.Add("spif_CreatedByName", new FieldDescriptor(SpiffsBOFieldNames.spif_CreatedByName, typeof(System.String)));
            _PropertyDescriptors.Add("spif_CreatedAt", new FieldDescriptor(SpiffsBOFieldNames.spif_CreatedAt, typeof(System.DateTime)));
            _PropertyDescriptors.Add("spif_ModifiedByName", new FieldDescriptor(SpiffsBOFieldNames.spif_ModifiedByName, typeof(System.String)));
            _PropertyDescriptors.Add("spif_ModifiedAt", new FieldDescriptor(SpiffsBOFieldNames.spif_ModifiedAt, typeof(System.DateTime)));
            _PropertyDescriptors.Add("spif_RowVersion", new FieldDescriptor(SpiffsBOFieldNames.spif_RowVersion, typeof(System.Int32)));

            _AllFieldsList = new List<string>(26);
            _AllFieldsList.Add("spif_PK");
            _AllFieldsList.Add("spif_sp_PK");
            _AllFieldsList.Add("spif_CashAmount");
            _AllFieldsList.Add("spif_Amount");
            _AllFieldsList.Add("spif_EndOfMonthAmount");
            _AllFieldsList.Add("spif_EndOfMonthRegularPayAmount");
            _AllFieldsList.Add("spif_IsEndOfMonth");
            _AllFieldsList.Add("spif_IsEndOfMonthRegularPay");
            _AllFieldsList.Add("spif_IsApplyToPayrollDraw");
            _AllFieldsList.Add("spif_SaleDate");
            _AllFieldsList.Add("spif_PayrollDate");
            _AllFieldsList.Add("spif_ExpenseMonthDate");
            _AllFieldsList.Add("spif_CustomerName");
            _AllFieldsList.Add("spif_StockNumber");
            _AllFieldsList.Add("spif_Note");
            _AllFieldsList.Add("spif_IsVerified");
            _AllFieldsList.Add("spif_VerifiedBy_us_PK");
            _AllFieldsList.Add("spif_VerifiedAt");
            _AllFieldsList.Add("spif_IsApproved");
            _AllFieldsList.Add("spif_ApprovedBy_us_PK");
            _AllFieldsList.Add("spif_ApprovedAt");
            _AllFieldsList.Add("spif_CreatedByName");
            _AllFieldsList.Add("spif_CreatedAt");
            _AllFieldsList.Add("spif_ModifiedByName");
            _AllFieldsList.Add("spif_ModifiedAt");
            _AllFieldsList.Add("spif_RowVersion");

            _FieldDbTypes = new Dictionary<string, DbType>(26);
            _FieldDbTypes.Add("spif_PK", DbType.Int32);
            _FieldDbTypes.Add("spif_sp_PK", DbType.Int32);
            _FieldDbTypes.Add("spif_CashAmount", DbType.Currency);
            _FieldDbTypes.Add("spif_Amount", DbType.Currency);
            _FieldDbTypes.Add("spif_EndOfMonthAmount", DbType.Currency);
            _FieldDbTypes.Add("spif_EndOfMonthRegularPayAmount", DbType.Currency);
            _FieldDbTypes.Add("spif_IsEndOfMonth", DbType.Boolean);
            _FieldDbTypes.Add("spif_IsEndOfMonthRegularPay", DbType.Boolean);
            _FieldDbTypes.Add("spif_IsApplyToPayrollDraw", DbType.Boolean);
            _FieldDbTypes.Add("spif_SaleDate", DbType.DateTime);
            _FieldDbTypes.Add("spif_PayrollDate", DbType.DateTime);
            _FieldDbTypes.Add("spif_ExpenseMonthDate", DbType.DateTime);
            _FieldDbTypes.Add("spif_CustomerName", DbType.String);
            _FieldDbTypes.Add("spif_StockNumber", DbType.String);
            _FieldDbTypes.Add("spif_Note", DbType.String);
            _FieldDbTypes.Add("spif_IsVerified", DbType.Boolean);
            _FieldDbTypes.Add("spif_VerifiedBy_us_PK", DbType.Int32);
            _FieldDbTypes.Add("spif_VerifiedAt", DbType.DateTime);
            _FieldDbTypes.Add("spif_IsApproved", DbType.Boolean);
            _FieldDbTypes.Add("spif_ApprovedBy_us_PK", DbType.Int32);
            _FieldDbTypes.Add("spif_ApprovedAt", DbType.DateTime);
            _FieldDbTypes.Add("spif_CreatedByName", DbType.String);
            _FieldDbTypes.Add("spif_CreatedAt", DbType.DateTime);
            _FieldDbTypes.Add("spif_ModifiedByName", DbType.String);
            _FieldDbTypes.Add("spif_ModifiedAt", DbType.DateTime);
            _FieldDbTypes.Add("spif_RowVersion", DbType.Int32);

            _FieldEnums = new BusinessLayerFieldEnumDictionary(27);
            _FieldEnums.Add("spif_PK", SpiffsBOFieldNames.spif_PK);
            _FieldEnums.Add("spif_sp_PK", SpiffsBOFieldNames.spif_sp_PK);
            _FieldEnums.Add("spif_CashAmount", SpiffsBOFieldNames.spif_CashAmount);
            _FieldEnums.Add("spif_Amount", SpiffsBOFieldNames.spif_Amount);
            _FieldEnums.Add("spif_EndOfMonthAmount", SpiffsBOFieldNames.spif_EndOfMonthAmount);
            _FieldEnums.Add("spif_EndOfMonthRegularPayAmount", SpiffsBOFieldNames.spif_EndOfMonthRegularPayAmount);
            _FieldEnums.Add("spif_IsEndOfMonth", SpiffsBOFieldNames.spif_IsEndOfMonth);
            _FieldEnums.Add("spif_IsEndOfMonthRegularPay", SpiffsBOFieldNames.spif_IsEndOfMonthRegularPay);
            _FieldEnums.Add("spif_IsApplyToPayrollDraw", SpiffsBOFieldNames.spif_IsApplyToPayrollDraw);
            _FieldEnums.Add("spif_SaleDate", SpiffsBOFieldNames.spif_SaleDate);
            _FieldEnums.Add("spif_PayrollDate", SpiffsBOFieldNames.spif_PayrollDate);
            _FieldEnums.Add("spif_ExpenseMonthDate", SpiffsBOFieldNames.spif_ExpenseMonthDate);
            _FieldEnums.Add("spif_CustomerName", SpiffsBOFieldNames.spif_CustomerName);
            _FieldEnums.Add("spif_StockNumber", SpiffsBOFieldNames.spif_StockNumber);
            _FieldEnums.Add("spif_Note", SpiffsBOFieldNames.spif_Note);
            _FieldEnums.Add("spif_IsVerified", SpiffsBOFieldNames.spif_IsVerified);
            _FieldEnums.Add("spif_VerifiedBy_us_PK", SpiffsBOFieldNames.spif_VerifiedBy_us_PK);
            _FieldEnums.Add("spif_VerifiedAt", SpiffsBOFieldNames.spif_VerifiedAt);
            _FieldEnums.Add("spif_IsApproved", SpiffsBOFieldNames.spif_IsApproved);
            _FieldEnums.Add("spif_ApprovedBy_us_PK", SpiffsBOFieldNames.spif_ApprovedBy_us_PK);
            _FieldEnums.Add("spif_ApprovedAt", SpiffsBOFieldNames.spif_ApprovedAt);
            _FieldEnums.Add("spif_CreatedByName", SpiffsBOFieldNames.spif_CreatedByName);
            _FieldEnums.Add("spif_CreatedAt", SpiffsBOFieldNames.spif_CreatedAt);
            _FieldEnums.Add("spif_ModifiedByName", SpiffsBOFieldNames.spif_ModifiedByName);
            _FieldEnums.Add("spif_ModifiedAt", SpiffsBOFieldNames.spif_ModifiedAt);
            _FieldEnums.Add("spif_RowVersion", SpiffsBOFieldNames.spif_RowVersion);
            _FieldEnums.Add("CUSTOM_FIELD", SpiffsBOFieldNames.CUSTOM_FIELD);

            _FieldLengths = new Dictionary<string, int>(26);
            _FieldLengths.Add("spif_PK", 0);
            _FieldLengths.Add("spif_sp_PK", 0);
            _FieldLengths.Add("spif_CashAmount", 0);
            _FieldLengths.Add("spif_Amount", 0);
            _FieldLengths.Add("spif_EndOfMonthAmount", 0);
            _FieldLengths.Add("spif_EndOfMonthRegularPayAmount", 0);
            _FieldLengths.Add("spif_IsEndOfMonth", 0);
            _FieldLengths.Add("spif_IsEndOfMonthRegularPay", 0);
            _FieldLengths.Add("spif_IsApplyToPayrollDraw", 0);
            _FieldLengths.Add("spif_SaleDate", 0);
            _FieldLengths.Add("spif_PayrollDate", 0);
            _FieldLengths.Add("spif_ExpenseMonthDate", 0);
            _FieldLengths.Add("spif_CustomerName", 1000);
            _FieldLengths.Add("spif_StockNumber", 1000);
            _FieldLengths.Add("spif_Note", 1000);
            _FieldLengths.Add("spif_IsVerified", 0);
            _FieldLengths.Add("spif_VerifiedBy_us_PK", 0);
            _FieldLengths.Add("spif_VerifiedAt", 0);
            _FieldLengths.Add("spif_IsApproved", 0);
            _FieldLengths.Add("spif_ApprovedBy_us_PK", 0);
            _FieldLengths.Add("spif_ApprovedAt", 0);
            _FieldLengths.Add("spif_CreatedByName", 50);
            _FieldLengths.Add("spif_CreatedAt", 0);
            _FieldLengths.Add("spif_ModifiedByName", 50);
            _FieldLengths.Add("spif_ModifiedAt", 0);
            _FieldLengths.Add("spif_RowVersion", 0);

            _FieldNativeDbTypes = new Dictionary<string, int>(26);
            _FieldNativeDbTypes.Add("spif_PK", (int)System.Data.SqlDbType.Int);
            _FieldNativeDbTypes.Add("spif_sp_PK", (int)System.Data.SqlDbType.Int);
            _FieldNativeDbTypes.Add("spif_CashAmount", (int)System.Data.SqlDbType.Money);
            _FieldNativeDbTypes.Add("spif_Amount", (int)System.Data.SqlDbType.Money);
            _FieldNativeDbTypes.Add("spif_EndOfMonthAmount", (int)System.Data.SqlDbType.Money);
            _FieldNativeDbTypes.Add("spif_EndOfMonthRegularPayAmount", (int)System.Data.SqlDbType.Money);
            _FieldNativeDbTypes.Add("spif_IsEndOfMonth", (int)System.Data.SqlDbType.Bit);
            _FieldNativeDbTypes.Add("spif_IsEndOfMonthRegularPay", (int)System.Data.SqlDbType.Bit);
            _FieldNativeDbTypes.Add("spif_IsApplyToPayrollDraw", (int)System.Data.SqlDbType.Bit);
            _FieldNativeDbTypes.Add("spif_SaleDate", (int)System.Data.SqlDbType.DateTime);
            _FieldNativeDbTypes.Add("spif_PayrollDate", (int)System.Data.SqlDbType.DateTime);
            _FieldNativeDbTypes.Add("spif_ExpenseMonthDate", (int)System.Data.SqlDbType.DateTime);
            _FieldNativeDbTypes.Add("spif_CustomerName", (int)System.Data.SqlDbType.NVarChar);
            _FieldNativeDbTypes.Add("spif_StockNumber", (int)System.Data.SqlDbType.NVarChar);
            _FieldNativeDbTypes.Add("spif_Note", (int)System.Data.SqlDbType.NVarChar);
            _FieldNativeDbTypes.Add("spif_IsVerified", (int)System.Data.SqlDbType.Bit);
            _FieldNativeDbTypes.Add("spif_VerifiedBy_us_PK", (int)System.Data.SqlDbType.Int);
            _FieldNativeDbTypes.Add("spif_VerifiedAt", (int)System.Data.SqlDbType.DateTime);
            _FieldNativeDbTypes.Add("spif_IsApproved", (int)System.Data.SqlDbType.Bit);
            _FieldNativeDbTypes.Add("spif_ApprovedBy_us_PK", (int)System.Data.SqlDbType.Int);
            _FieldNativeDbTypes.Add("spif_ApprovedAt", (int)System.Data.SqlDbType.DateTime);
            _FieldNativeDbTypes.Add("spif_CreatedByName", (int)System.Data.SqlDbType.NVarChar);
            _FieldNativeDbTypes.Add("spif_CreatedAt", (int)System.Data.SqlDbType.DateTime);
            _FieldNativeDbTypes.Add("spif_ModifiedByName", (int)System.Data.SqlDbType.NVarChar);
            _FieldNativeDbTypes.Add("spif_ModifiedAt", (int)System.Data.SqlDbType.DateTime);
            _FieldNativeDbTypes.Add("spif_RowVersion", (int)System.Data.SqlDbType.Int);

            _FieldPermissionKeys = new Dictionary<string, string>(26);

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
        /// A PropertyDescriptor class used to Get and Set the value of fields within the SpiffsBO business object.
        /// </summary>
        private class FieldDescriptor :
        MicroFour.StrataFrame.Business.FieldPropertyDescriptor<SpiffsBOFieldNames>
        {
            public FieldDescriptor(SpiffsBOFieldNames field, Type fieldType) :
                base(field, fieldType) { }
            private static Type _ComponentType = typeof(SpiffsBO);
            public override object GetValue(object component)
            {
                switch (this.Field)
                {
                    case SpiffsBOFieldNames.spif_PK:
                        return ((SpiffsBO)component).spif_PK;
                    case SpiffsBOFieldNames.spif_sp_PK:
                        return ((SpiffsBO)component).spif_sp_PK;
                    case SpiffsBOFieldNames.spif_CashAmount:
                        return ((SpiffsBO)component).spif_CashAmount;
                    case SpiffsBOFieldNames.spif_Amount:
                        return ((SpiffsBO)component).spif_Amount;
                    case SpiffsBOFieldNames.spif_EndOfMonthAmount:
                        return ((SpiffsBO)component).spif_EndOfMonthAmount;
                    case SpiffsBOFieldNames.spif_EndOfMonthRegularPayAmount:
                        return ((SpiffsBO)component).spif_EndOfMonthRegularPayAmount;
                    case SpiffsBOFieldNames.spif_IsEndOfMonth:
                        return ((SpiffsBO)component).spif_IsEndOfMonth;
                    case SpiffsBOFieldNames.spif_IsEndOfMonthRegularPay:
                        return ((SpiffsBO)component).spif_IsEndOfMonthRegularPay;
                    case SpiffsBOFieldNames.spif_IsApplyToPayrollDraw:
                        return ((SpiffsBO)component).spif_IsApplyToPayrollDraw;
                    case SpiffsBOFieldNames.spif_SaleDate:
                        return ((SpiffsBO)component).spif_SaleDate;
                    case SpiffsBOFieldNames.spif_PayrollDate:
                        return ((SpiffsBO)component).spif_PayrollDate;
                    case SpiffsBOFieldNames.spif_ExpenseMonthDate:
                        return ((SpiffsBO)component).spif_ExpenseMonthDate;
                    case SpiffsBOFieldNames.spif_CustomerName:
                        return ((SpiffsBO)component).spif_CustomerName;
                    case SpiffsBOFieldNames.spif_StockNumber:
                        return ((SpiffsBO)component).spif_StockNumber;
                    case SpiffsBOFieldNames.spif_Note:
                        return ((SpiffsBO)component).spif_Note;
                    case SpiffsBOFieldNames.spif_IsVerified:
                        return ((SpiffsBO)component).spif_IsVerified;
                    case SpiffsBOFieldNames.spif_VerifiedBy_us_PK:
                        return ((SpiffsBO)component).spif_VerifiedBy_us_PK;
                    case SpiffsBOFieldNames.spif_VerifiedAt:
                        return ((SpiffsBO)component).spif_VerifiedAt;
                    case SpiffsBOFieldNames.spif_IsApproved:
                        return ((SpiffsBO)component).spif_IsApproved;
                    case SpiffsBOFieldNames.spif_ApprovedBy_us_PK:
                        return ((SpiffsBO)component).spif_ApprovedBy_us_PK;
                    case SpiffsBOFieldNames.spif_ApprovedAt:
                        return ((SpiffsBO)component).spif_ApprovedAt;
                    case SpiffsBOFieldNames.spif_CreatedByName:
                        return ((SpiffsBO)component).spif_CreatedByName;
                    case SpiffsBOFieldNames.spif_CreatedAt:
                        return ((SpiffsBO)component).spif_CreatedAt;
                    case SpiffsBOFieldNames.spif_ModifiedByName:
                        return ((SpiffsBO)component).spif_ModifiedByName;
                    case SpiffsBOFieldNames.spif_ModifiedAt:
                        return ((SpiffsBO)component).spif_ModifiedAt;
                    case SpiffsBOFieldNames.spif_RowVersion:
                        return ((SpiffsBO)component).spif_RowVersion;
                    default:
                        throw new BusinessLayerException("Field not supported.");
                }
            }
            public override void SetValue(object component, object value)
            {
                switch (this.Field)
                {
                    case SpiffsBOFieldNames.spif_PK:
                        ((SpiffsBO)component).spif_PK = (System.Int32)value;
                        break;
                    case SpiffsBOFieldNames.spif_sp_PK:
                        ((SpiffsBO)component).spif_sp_PK = (System.Int32)value;
                        break;
                    case SpiffsBOFieldNames.spif_CashAmount:
                        ((SpiffsBO)component).spif_CashAmount = (System.Decimal)value;
                        break;
                    case SpiffsBOFieldNames.spif_Amount:
                        ((SpiffsBO)component).spif_Amount = (System.Decimal)value;
                        break;
                    case SpiffsBOFieldNames.spif_EndOfMonthAmount:
                        ((SpiffsBO)component).spif_EndOfMonthAmount = (System.Decimal)value;
                        break;
                    case SpiffsBOFieldNames.spif_EndOfMonthRegularPayAmount:
                        ((SpiffsBO)component).spif_EndOfMonthRegularPayAmount = (System.Decimal)value;
                        break;
                    case SpiffsBOFieldNames.spif_IsEndOfMonth:
                        ((SpiffsBO)component).spif_IsEndOfMonth = (System.Boolean)value;
                        break;
                    case SpiffsBOFieldNames.spif_IsEndOfMonthRegularPay:
                        ((SpiffsBO)component).spif_IsEndOfMonthRegularPay = (System.Boolean)value;
                        break;
                    case SpiffsBOFieldNames.spif_IsApplyToPayrollDraw:
                        ((SpiffsBO)component).spif_IsApplyToPayrollDraw = (System.Boolean)value;
                        break;
                    case SpiffsBOFieldNames.spif_SaleDate:
                        ((SpiffsBO)component).spif_SaleDate = (System.DateTime)value;
                        break;
                    case SpiffsBOFieldNames.spif_PayrollDate:
                        ((SpiffsBO)component).spif_PayrollDate = (System.DateTime)value;
                        break;
                    case SpiffsBOFieldNames.spif_ExpenseMonthDate:
                        ((SpiffsBO)component).spif_ExpenseMonthDate = (System.DateTime)value;
                        break;
                    case SpiffsBOFieldNames.spif_CustomerName:
                        ((SpiffsBO)component).spif_CustomerName = (System.String)value;
                        break;
                    case SpiffsBOFieldNames.spif_StockNumber:
                        ((SpiffsBO)component).spif_StockNumber = (System.String)value;
                        break;
                    case SpiffsBOFieldNames.spif_Note:
                        ((SpiffsBO)component).spif_Note = (System.String)value;
                        break;
                    case SpiffsBOFieldNames.spif_IsVerified:
                        ((SpiffsBO)component).spif_IsVerified = (System.Boolean)value;
                        break;
                    case SpiffsBOFieldNames.spif_VerifiedBy_us_PK:
                        ((SpiffsBO)component).spif_VerifiedBy_us_PK = (System.Int32)value;
                        break;
                    case SpiffsBOFieldNames.spif_VerifiedAt:
                        ((SpiffsBO)component).spif_VerifiedAt = (System.DateTime)value;
                        break;
                    case SpiffsBOFieldNames.spif_IsApproved:
                        ((SpiffsBO)component).spif_IsApproved = (System.Boolean)value;
                        break;
                    case SpiffsBOFieldNames.spif_ApprovedBy_us_PK:
                        ((SpiffsBO)component).spif_ApprovedBy_us_PK = (System.Int32)value;
                        break;
                    case SpiffsBOFieldNames.spif_ApprovedAt:
                        ((SpiffsBO)component).spif_ApprovedAt = (System.DateTime)value;
                        break;
                    case SpiffsBOFieldNames.spif_CreatedByName:
                        ((SpiffsBO)component).spif_CreatedByName = (System.String)value;
                        break;
                    case SpiffsBOFieldNames.spif_CreatedAt:
                        ((SpiffsBO)component).spif_CreatedAt = (System.DateTime)value;
                        break;
                    case SpiffsBOFieldNames.spif_ModifiedByName:
                        ((SpiffsBO)component).spif_ModifiedByName = (System.String)value;
                        break;
                    case SpiffsBOFieldNames.spif_ModifiedAt:
                        ((SpiffsBO)component).spif_ModifiedAt = (System.DateTime)value;
                        break;
                    case SpiffsBOFieldNames.spif_RowVersion:
                        ((SpiffsBO)component).spif_RowVersion = (System.Int32)value;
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
