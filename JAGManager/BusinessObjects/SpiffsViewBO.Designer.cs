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
    partial class SpiffsViewBO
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
            components = new System.ComponentModel.Container();

            this.CheckRulesOnCurrentRow += new CheckRulesOnCurrentRowEventHandler(SpiffsViewBO_CheckRulesOnCurrentRow);
            this.SetDefaultValues += new SetDefaultValuesEventHandler(SpiffsViewBO_SetDefaultValues);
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
                return "[spif_PK],[spif_da_Count],[spif_sp_PK],[spif_sp_DisplayName],[spif_CashAmount],[spif_Amount],[spif_SaleDate],[spif_PayrollDate],[spif_CustomerName],[spif_StockNumber],[spif_Note],[spif_ApprovedBy_us_PK],[spif_ApprovedAt],[spif_CreatedByName],[spif_CreatedAt],[spif_ModifiedByName],[spif_ModifiedAt],[spif_RowVersion],[spif_ApprovedBy_us_DisplayName],[spif_sp_EmployeeNumber],[spif_sp_loc_PK],[spif_sp_loc_Description],[spif_IsApprovedYesNo],[spif_sp_IsSalesManagerYesNo],[spif_IsEndOfMonthYesNo],[spif_IsEndOfMonth],[spif_IsApproved],[spif_sp_IsSalesManager],[spif_IsVerified],[spif_IsVerifiedYesNo],[spif_VerifiedAt],[spif_VerifiedBy_us_PK],[spif_VerifiedBy_us_DisplayName],[spif_sp_EmailAddress],[spif_ExpenseMonthDate],[spif_sp_IsService],[spif_sp_IsService_YesNo],[spif_IsEndOfMonthRegularPay],[spif_IsEndOfMonthRegularPay_YesNo],[spif_sp_IsFinance],[spif_sp_IsFinance_YesNo],[spif_sp_IsParts],[spif_sp_IsParts_YesNo],[spif_sp_IsBDC],[spif_sp_IsBDC_YesNo],[spif_EndOfMonthAmount],[spif_EndOfMonthRegularPayAmount]";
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

        private static string[] _PrimaryKeyFields = new string[] { };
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
                return "SpiffsView";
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
new DataColumn("spif_da_Count", typeof(System.Int32)),
new DataColumn("spif_sp_PK", typeof(System.Int32)),
new DataColumn("spif_sp_DisplayName", typeof(System.String)),
new DataColumn("spif_CashAmount", typeof(System.Decimal)),
new DataColumn("spif_Amount", typeof(System.Decimal)),
new DataColumn("spif_SaleDate", typeof(System.DateTime)),
new DataColumn("spif_PayrollDate", typeof(System.DateTime)),
new DataColumn("spif_CustomerName", typeof(System.String)),
new DataColumn("spif_StockNumber", typeof(System.String)),
new DataColumn("spif_Note", typeof(System.String)),
new DataColumn("spif_ApprovedBy_us_PK", typeof(System.Int32)),
new DataColumn("spif_ApprovedAt", typeof(System.DateTime)),
new DataColumn("spif_CreatedByName", typeof(System.String)),
new DataColumn("spif_CreatedAt", typeof(System.DateTime)),
new DataColumn("spif_ModifiedByName", typeof(System.String)),
new DataColumn("spif_ModifiedAt", typeof(System.DateTime)),
new DataColumn("spif_RowVersion", typeof(System.Int32)),
new DataColumn("spif_ApprovedBy_us_DisplayName", typeof(System.String)),
new DataColumn("spif_sp_EmployeeNumber", typeof(System.String)),
new DataColumn("spif_sp_loc_PK", typeof(System.Int32)),
new DataColumn("spif_sp_loc_Description", typeof(System.String)),
new DataColumn("spif_IsApprovedYesNo", typeof(System.String)),
new DataColumn("spif_sp_IsSalesManagerYesNo", typeof(System.String)),
new DataColumn("spif_IsEndOfMonthYesNo", typeof(System.String)),
new DataColumn("spif_IsEndOfMonth", typeof(System.Boolean)),
new DataColumn("spif_IsApproved", typeof(System.Boolean)),
new DataColumn("spif_sp_IsSalesManager", typeof(System.Boolean)),
new DataColumn("spif_IsVerified", typeof(System.Boolean)),
new DataColumn("spif_IsVerifiedYesNo", typeof(System.String)),
new DataColumn("spif_VerifiedAt", typeof(System.DateTime)),
new DataColumn("spif_VerifiedBy_us_PK", typeof(System.Int32)),
new DataColumn("spif_VerifiedBy_us_DisplayName", typeof(System.String)),
new DataColumn("spif_sp_EmailAddress", typeof(System.String)),
new DataColumn("spif_ExpenseMonthDate", typeof(System.DateTime)),
new DataColumn("spif_sp_IsService", typeof(System.Boolean)),
new DataColumn("spif_sp_IsService_YesNo", typeof(System.String)),
new DataColumn("spif_IsEndOfMonthRegularPay", typeof(System.Boolean)),
new DataColumn("spif_IsEndOfMonthRegularPay_YesNo", typeof(System.String)),
new DataColumn("spif_sp_IsFinance", typeof(System.Boolean)),
new DataColumn("spif_sp_IsFinance_YesNo", typeof(System.String)),
new DataColumn("spif_sp_IsParts", typeof(System.Boolean)),
new DataColumn("spif_sp_IsParts_YesNo", typeof(System.String)),
new DataColumn("spif_sp_IsBDC", typeof(System.Boolean)),
new DataColumn("spif_sp_IsBDC_YesNo", typeof(System.String)),
new DataColumn("spif_EndOfMonthAmount", typeof(System.Decimal)),
new DataColumn("spif_EndOfMonthRegularPayAmount", typeof(System.Decimal))};
        }

        /// <summary>
        /// Adds a broken rule to the business object's collection
        /// </summary>
        protected void AddBrokenRule(SpiffsViewBOFieldNames Field, string ErrorMessage)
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
        protected void AddBrokenRuleByKey(SpiffsViewBOFieldNames Field, string ErrorMessageKey)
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
        /// spif_da_Count
        /// </summary>
        [Browsable(false),
         BusinessFieldDisplayInEditor(),
         Description("spif_da_Count"),
         DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
        public System.Int32 spif_da_Count
        {
            get
            {
                return (System.Int32)this.CurrentRow["spif_da_Count"];
            }
            set
            {
                this.CurrentRow["spif_da_Count"] = value;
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
                object loValue;
                loValue = this.CurrentRow["spif_sp_PK"];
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
                    this.CurrentRow["spif_sp_PK"] = value;
                }
                else
                {
                    this.CurrentRow["spif_sp_PK"] = DBNull.Value;
                }
            }
        }

        /// <summary>
        /// spif_sp_DisplayName
        /// </summary>
        [Browsable(false),
         BusinessFieldDisplayInEditor(),
         Description("spif_sp_DisplayName"),
         DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
        public System.String spif_sp_DisplayName
        {
            get
            {
                return (System.String)this.CurrentRow["spif_sp_DisplayName"];
            }
            set
            {
                this.CurrentRow["spif_sp_DisplayName"] = value;
            }
        }

        /// <summary>
        /// spif_CashAmount
        /// </summary>
        [Browsable(false),
         BusinessFieldDisplayInEditor(),
         Description("spif_CashAmount"),
         DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
        public System.Decimal spif_CashAmount
        {
            get
            {
                object loValue;
                loValue = this.CurrentRow["spif_CashAmount"];
                if (loValue == DBNull.Value)
                {
                    return 0;
                }
                else
                {
                    return (System.Decimal)loValue;
                }
            }
            set
            {
                if (value != 0)
                {
                    this.CurrentRow["spif_CashAmount"] = value;
                }
                else
                {
                    this.CurrentRow["spif_CashAmount"] = DBNull.Value;
                }
            }
        }

        /// <summary>
        /// spif_Amount
        /// </summary>
        [Browsable(false),
         BusinessFieldDisplayInEditor(),
         Description("spif_Amount"),
         DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
        public System.Decimal spif_Amount
        {
            get
            {
                object loValue;
                loValue = this.CurrentRow["spif_Amount"];
                if (loValue == DBNull.Value)
                {
                    return 0;
                }
                else
                {
                    return (System.Decimal)loValue;
                }
            }
            set
            {
                if (value != 0)
                {
                    this.CurrentRow["spif_Amount"] = value;
                }
                else
                {
                    this.CurrentRow["spif_Amount"] = DBNull.Value;
                }
            }
        }

        /// <summary>
        /// spif_SaleDate
        /// </summary>
        [Browsable(false),
         BusinessFieldDisplayInEditor(),
         Description("spif_SaleDate"),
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
        /// spif_PayrollDate
        /// </summary>
        [Browsable(false),
         BusinessFieldDisplayInEditor(),
         Description("spif_PayrollDate"),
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
        /// spif_CustomerName
        /// </summary>
        [Browsable(false),
         BusinessFieldDisplayInEditor(),
         Description("spif_CustomerName"),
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
        /// spif_StockNumber
        /// </summary>
        [Browsable(false),
         BusinessFieldDisplayInEditor(),
         Description("spif_StockNumber"),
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
        /// spif_Note
        /// </summary>
        [Browsable(false),
         BusinessFieldDisplayInEditor(),
         Description("spif_Note"),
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
        /// spif_ApprovedBy_us_PK
        /// </summary>
        [Browsable(false),
         BusinessFieldDisplayInEditor(),
         Description("spif_ApprovedBy_us_PK"),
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
        /// spif_ApprovedAt
        /// </summary>
        [Browsable(false),
         BusinessFieldDisplayInEditor(),
         Description("spif_ApprovedAt"),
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

        /// <summary>
        /// spif_ApprovedBy_us_DisplayName
        /// </summary>
        [Browsable(false),
         BusinessFieldDisplayInEditor(),
         Description("spif_ApprovedBy_us_DisplayName"),
         DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
        public System.String spif_ApprovedBy_us_DisplayName
        {
            get
            {
                object loValue;
                loValue = this.CurrentRow["spif_ApprovedBy_us_DisplayName"];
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
                    this.CurrentRow["spif_ApprovedBy_us_DisplayName"] = value;
                }
                else
                {
                    this.CurrentRow["spif_ApprovedBy_us_DisplayName"] = DBNull.Value;
                }
            }
        }

        /// <summary>
        /// spif_sp_EmployeeNumber
        /// </summary>
        [Browsable(false),
         BusinessFieldDisplayInEditor(),
         Description("spif_sp_EmployeeNumber"),
         DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
        public System.String spif_sp_EmployeeNumber
        {
            get
            {
                object loValue;
                loValue = this.CurrentRow["spif_sp_EmployeeNumber"];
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
                    this.CurrentRow["spif_sp_EmployeeNumber"] = value;
                }
                else
                {
                    this.CurrentRow["spif_sp_EmployeeNumber"] = DBNull.Value;
                }
            }
        }

        /// <summary>
        /// spif_sp_loc_PK
        /// </summary>
        [Browsable(false),
         BusinessFieldDisplayInEditor(),
         Description("spif_sp_loc_PK"),
         DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
        public System.Int32 spif_sp_loc_PK
        {
            get
            {
                object loValue;
                loValue = this.CurrentRow["spif_sp_loc_PK"];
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
                    this.CurrentRow["spif_sp_loc_PK"] = value;
                }
                else
                {
                    this.CurrentRow["spif_sp_loc_PK"] = DBNull.Value;
                }
            }
        }

        /// <summary>
        /// spif_sp_loc_Description
        /// </summary>
        [Browsable(false),
         BusinessFieldDisplayInEditor(),
         Description("spif_sp_loc_Description"),
         DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
        public System.String spif_sp_loc_Description
        {
            get
            {
                object loValue;
                loValue = this.CurrentRow["spif_sp_loc_Description"];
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
                    this.CurrentRow["spif_sp_loc_Description"] = value;
                }
                else
                {
                    this.CurrentRow["spif_sp_loc_Description"] = DBNull.Value;
                }
            }
        }

        /// <summary>
        /// spif_IsApprovedYesNo
        /// </summary>
        [Browsable(false),
         BusinessFieldDisplayInEditor(),
         Description("spif_IsApprovedYesNo"),
         DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
        public System.String spif_IsApprovedYesNo
        {
            get
            {
                return (System.String)this.CurrentRow["spif_IsApprovedYesNo"];
            }
            set
            {
                this.CurrentRow["spif_IsApprovedYesNo"] = value;
            }
        }

        /// <summary>
        /// spif_sp_IsSalesManagerYesNo
        /// </summary>
        [Browsable(false),
         BusinessFieldDisplayInEditor(),
         Description("spif_sp_IsSalesManagerYesNo"),
         DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
        public System.String spif_sp_IsSalesManagerYesNo
        {
            get
            {
                return (System.String)this.CurrentRow["spif_sp_IsSalesManagerYesNo"];
            }
            set
            {
                this.CurrentRow["spif_sp_IsSalesManagerYesNo"] = value;
            }
        }

        /// <summary>
        /// spif_IsEndOfMonthYesNo
        /// </summary>
        [Browsable(false),
         BusinessFieldDisplayInEditor(),
         Description("spif_IsEndOfMonthYesNo"),
         DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
        public System.String spif_IsEndOfMonthYesNo
        {
            get
            {
                return (System.String)this.CurrentRow["spif_IsEndOfMonthYesNo"];
            }
            set
            {
                this.CurrentRow["spif_IsEndOfMonthYesNo"] = value;
            }
        }

        /// <summary>
        /// spif_IsEndOfMonth
        /// </summary>
        [Browsable(false),
         BusinessFieldDisplayInEditor(),
         Description("spif_IsEndOfMonth"),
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
        /// spif_IsApproved
        /// </summary>
        [Browsable(false),
         BusinessFieldDisplayInEditor(),
         Description("spif_IsApproved"),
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
        /// spif_sp_IsSalesManager
        /// </summary>
        [Browsable(false),
         BusinessFieldDisplayInEditor(),
         Description("spif_sp_IsSalesManager"),
         DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
        public System.Boolean spif_sp_IsSalesManager
        {
            get
            {
                return (System.Boolean)this.CurrentRow["spif_sp_IsSalesManager"];
            }
            set
            {
                this.CurrentRow["spif_sp_IsSalesManager"] = value;
            }
        }

        /// <summary>
        /// spif_IsVerified
        /// </summary>
        [Browsable(false),
         BusinessFieldDisplayInEditor(),
         Description("spif_IsVerified"),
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
        /// spif_IsVerifiedYesNo
        /// </summary>
        [Browsable(false),
         BusinessFieldDisplayInEditor(),
         Description("spif_IsVerifiedYesNo"),
         DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
        public System.String spif_IsVerifiedYesNo
        {
            get
            {
                return (System.String)this.CurrentRow["spif_IsVerifiedYesNo"];
            }
            set
            {
                this.CurrentRow["spif_IsVerifiedYesNo"] = value;
            }
        }

        /// <summary>
        /// spif_VerifiedAt
        /// </summary>
        [Browsable(false),
         BusinessFieldDisplayInEditor(),
         Description("spif_VerifiedAt"),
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
        /// spif_VerifiedBy_us_PK
        /// </summary>
        [Browsable(false),
         BusinessFieldDisplayInEditor(),
         Description("spif_VerifiedBy_us_PK"),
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
        /// spif_VerifiedBy_us_DisplayName
        /// </summary>
        [Browsable(false),
         BusinessFieldDisplayInEditor(),
         Description("spif_VerifiedBy_us_DisplayName"),
         DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
        public System.String spif_VerifiedBy_us_DisplayName
        {
            get
            {
                object loValue;
                loValue = this.CurrentRow["spif_VerifiedBy_us_DisplayName"];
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
                    this.CurrentRow["spif_VerifiedBy_us_DisplayName"] = value;
                }
                else
                {
                    this.CurrentRow["spif_VerifiedBy_us_DisplayName"] = DBNull.Value;
                }
            }
        }

        /// <summary>
        /// spif_sp_EmailAddress
        /// </summary>
        [Browsable(false),
         BusinessFieldDisplayInEditor(),
         Description("spif_sp_EmailAddress"),
         DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
        public System.String spif_sp_EmailAddress
        {
            get
            {
                object loValue;
                loValue = this.CurrentRow["spif_sp_EmailAddress"];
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
                    this.CurrentRow["spif_sp_EmailAddress"] = value;
                }
                else
                {
                    this.CurrentRow["spif_sp_EmailAddress"] = DBNull.Value;
                }
            }
        }

        /// <summary>
        /// spif_ExpenseMonthDate
        /// </summary>
        [Browsable(false),
         BusinessFieldDisplayInEditor(),
         Description("spif_ExpenseMonthDate"),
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
        /// spif_sp_IsService
        /// </summary>
        [Browsable(false),
         BusinessFieldDisplayInEditor(),
         Description("spif_sp_IsService"),
         DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
        public System.Boolean spif_sp_IsService
        {
            get
            {
                return (System.Boolean)this.CurrentRow["spif_sp_IsService"];
            }
            set
            {
                this.CurrentRow["spif_sp_IsService"] = value;
            }
        }

        /// <summary>
        /// spif_sp_IsService_YesNo
        /// </summary>
        [Browsable(false),
         BusinessFieldDisplayInEditor(),
         Description("spif_sp_IsService_YesNo"),
         DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
        public System.String spif_sp_IsService_YesNo
        {
            get
            {
                return (System.String)this.CurrentRow["spif_sp_IsService_YesNo"];
            }
            set
            {
                this.CurrentRow["spif_sp_IsService_YesNo"] = value;
            }
        }

        /// <summary>
        /// spif_IsEndOfMonthRegularPay
        /// </summary>
        [Browsable(false),
         BusinessFieldDisplayInEditor(),
         Description("spif_IsEndOfMonthRegularPay"),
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
        /// spif_IsEndOfMonthRegularPay_YesNo
        /// </summary>
        [Browsable(false),
         BusinessFieldDisplayInEditor(),
         Description("spif_IsEndOfMonthRegularPay_YesNo"),
         DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
        public System.String spif_IsEndOfMonthRegularPay_YesNo
        {
            get
            {
                return (System.String)this.CurrentRow["spif_IsEndOfMonthRegularPay_YesNo"];
            }
            set
            {
                this.CurrentRow["spif_IsEndOfMonthRegularPay_YesNo"] = value;
            }
        }

        /// <summary>
        /// spif_sp_IsFinance
        /// </summary>
        [Browsable(false),
         BusinessFieldDisplayInEditor(),
         Description("spif_sp_IsFinance"),
         DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
        public System.Boolean spif_sp_IsFinance
        {
            get
            {
                return (System.Boolean)this.CurrentRow["spif_sp_IsFinance"];
            }
            set
            {
                this.CurrentRow["spif_sp_IsFinance"] = value;
            }
        }

        /// <summary>
        /// spif_sp_IsFinance_YesNo
        /// </summary>
        [Browsable(false),
         BusinessFieldDisplayInEditor(),
         Description("spif_sp_IsFinance_YesNo"),
         DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
        public System.String spif_sp_IsFinance_YesNo
        {
            get
            {
                return (System.String)this.CurrentRow["spif_sp_IsFinance_YesNo"];
            }
            set
            {
                this.CurrentRow["spif_sp_IsFinance_YesNo"] = value;
            }
        }

        /// <summary>
        /// spif_sp_IsParts
        /// </summary>
        [Browsable(false),
         BusinessFieldDisplayInEditor(),
         Description("spif_sp_IsParts"),
         DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
        public System.Boolean spif_sp_IsParts
        {
            get
            {
                return (System.Boolean)this.CurrentRow["spif_sp_IsParts"];
            }
            set
            {
                this.CurrentRow["spif_sp_IsParts"] = value;
            }
        }

        /// <summary>
        /// spif_sp_IsParts_YesNo
        /// </summary>
        [Browsable(false),
         BusinessFieldDisplayInEditor(),
         Description("spif_sp_IsParts_YesNo"),
         DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
        public System.String spif_sp_IsParts_YesNo
        {
            get
            {
                return (System.String)this.CurrentRow["spif_sp_IsParts_YesNo"];
            }
            set
            {
                this.CurrentRow["spif_sp_IsParts_YesNo"] = value;
            }
        }

        /// <summary>
        /// spif_sp_IsBDC
        /// </summary>
        [Browsable(false),
         BusinessFieldDisplayInEditor(),
         Description("spif_sp_IsBDC"),
         DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
        public System.Boolean spif_sp_IsBDC
        {
            get
            {
                return (System.Boolean)this.CurrentRow["spif_sp_IsBDC"];
            }
            set
            {
                this.CurrentRow["spif_sp_IsBDC"] = value;
            }
        }

        /// <summary>
        /// spif_sp_IsBDC_YesNo
        /// </summary>
        [Browsable(false),
         BusinessFieldDisplayInEditor(),
         Description("spif_sp_IsBDC_YesNo"),
         DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
        public System.String spif_sp_IsBDC_YesNo
        {
            get
            {
                return (System.String)this.CurrentRow["spif_sp_IsBDC_YesNo"];
            }
            set
            {
                this.CurrentRow["spif_sp_IsBDC_YesNo"] = value;
            }
        }

        /// <summary>
        /// spif_EndOfMonthAmount
        /// </summary>
        [Browsable(false),
         BusinessFieldDisplayInEditor(),
         Description("spif_EndOfMonthAmount"),
         DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
        public System.Decimal spif_EndOfMonthAmount
        {
            get
            {
                object loValue;
                loValue = this.CurrentRow["spif_EndOfMonthAmount"];
                if (loValue == DBNull.Value)
                {
                    return 0;
                }
                else
                {
                    return (System.Decimal)loValue;
                }
            }
            set
            {
                if (value != 0)
                {
                    this.CurrentRow["spif_EndOfMonthAmount"] = value;
                }
                else
                {
                    this.CurrentRow["spif_EndOfMonthAmount"] = DBNull.Value;
                }
            }
        }

        /// <summary>
        /// spif_EndOfMonthRegularPayAmount
        /// </summary>
        [Browsable(false),
         BusinessFieldDisplayInEditor(),
         Description("spif_EndOfMonthRegularPayAmount"),
         DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
        public System.Decimal spif_EndOfMonthRegularPayAmount
        {
            get
            {
                object loValue;
                loValue = this.CurrentRow["spif_EndOfMonthRegularPayAmount"];
                if (loValue == DBNull.Value)
                {
                    return 0;
                }
                else
                {
                    return (System.Decimal)loValue;
                }
            }
            set
            {
                if (value != 0)
                {
                    this.CurrentRow["spif_EndOfMonthRegularPayAmount"] = value;
                }
                else
                {
                    this.CurrentRow["spif_EndOfMonthRegularPayAmount"] = DBNull.Value;
                }
            }
        }

        #endregion

        #region Field Property Events

        #endregion

        #region Nested Types & Field Security

        /// <summary>
        /// Contains all of the field names that belong to the business object.
        /// </summary>
        public enum SpiffsViewBOFieldNames
        {
            spif_PK,
            spif_da_Count,
            spif_sp_PK,
            spif_sp_DisplayName,
            spif_CashAmount,
            spif_Amount,
            spif_SaleDate,
            spif_PayrollDate,
            spif_CustomerName,
            spif_StockNumber,
            spif_Note,
            spif_ApprovedBy_us_PK,
            spif_ApprovedAt,
            spif_CreatedByName,
            spif_CreatedAt,
            spif_ModifiedByName,
            spif_ModifiedAt,
            spif_RowVersion,
            spif_ApprovedBy_us_DisplayName,
            spif_sp_EmployeeNumber,
            spif_sp_loc_PK,
            spif_sp_loc_Description,
            spif_IsApprovedYesNo,
            spif_sp_IsSalesManagerYesNo,
            spif_IsEndOfMonthYesNo,
            spif_IsEndOfMonth,
            spif_IsApproved,
            spif_sp_IsSalesManager,
            spif_IsVerified,
            spif_IsVerifiedYesNo,
            spif_VerifiedAt,
            spif_VerifiedBy_us_PK,
            spif_VerifiedBy_us_DisplayName,
            spif_sp_EmailAddress,
            spif_ExpenseMonthDate,
            spif_sp_IsService,
            spif_sp_IsService_YesNo,
            spif_IsEndOfMonthRegularPay,
            spif_IsEndOfMonthRegularPay_YesNo,
            spif_sp_IsFinance,
            spif_sp_IsFinance_YesNo,
            spif_sp_IsParts,
            spif_sp_IsParts_YesNo,
            spif_sp_IsBDC,
            spif_sp_IsBDC_YesNo,
            spif_EndOfMonthAmount,
            spif_EndOfMonthRegularPayAmount,
            CUSTOM_FIELD
        }

        /// <summary>
        /// Gets the System.Type of the enumeration that contains the field names for the business object.
        /// </summary>
        public override System.Type GetFieldEnumType()
        {
            return typeof(SpiffsViewBOFieldNames);
        }

        /// <summary>
        /// Creates a new CheckFieldSecurityEventArgs object that can be used with this business object type.
        /// </summary>
        protected override CheckFieldSecurityEventArgsBase CreateNewFieldSecurityEventArgs(System.Enum Field, string CustomField, string PermissionKey, PermissionInfo Perm)
        {
            return new CheckFieldSecurityEventArgs<SpiffsViewBOFieldNames>(Field, CustomField, PermissionKey, Perm);
        }

        /// <summary>
        /// Describes a method that will handle the CheckFieldScurity event.
        /// </summary>
        public delegate void CheckFieldSecurityEventHandler(object sender, CheckFieldSecurityEventArgs<SpiffsViewBOFieldNames> e);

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
                this.CheckFieldSecurity(this, (CheckFieldSecurityEventArgs<SpiffsViewBOFieldNames>)e);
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
        /// Initializes the static members of the SpiffsViewBO class.
        /// </summary>
        static SpiffsViewBO()
        {
            //-- Create the new shared dictionary and populate it with an 
            //   instance of each property descriptor
            _PropertyDescriptors = new PropertyDescriptorDictionary(52);
            _PropertyDescriptors.Add("spif_PK", new FieldDescriptor(SpiffsViewBOFieldNames.spif_PK, typeof(System.Int32)));
            _PropertyDescriptors.Add("spif_da_Count", new FieldDescriptor(SpiffsViewBOFieldNames.spif_da_Count, typeof(System.Int32)));
            _PropertyDescriptors.Add("spif_sp_PK", new FieldDescriptor(SpiffsViewBOFieldNames.spif_sp_PK, typeof(System.Int32)));
            _PropertyDescriptors.Add("spif_sp_DisplayName", new FieldDescriptor(SpiffsViewBOFieldNames.spif_sp_DisplayName, typeof(System.String)));
            _PropertyDescriptors.Add("spif_CashAmount", new FieldDescriptor(SpiffsViewBOFieldNames.spif_CashAmount, typeof(System.Decimal)));
            _PropertyDescriptors.Add("spif_Amount", new FieldDescriptor(SpiffsViewBOFieldNames.spif_Amount, typeof(System.Decimal)));
            _PropertyDescriptors.Add("spif_SaleDate", new FieldDescriptor(SpiffsViewBOFieldNames.spif_SaleDate, typeof(System.DateTime)));
            _PropertyDescriptors.Add("spif_PayrollDate", new FieldDescriptor(SpiffsViewBOFieldNames.spif_PayrollDate, typeof(System.DateTime)));
            _PropertyDescriptors.Add("spif_CustomerName", new FieldDescriptor(SpiffsViewBOFieldNames.spif_CustomerName, typeof(System.String)));
            _PropertyDescriptors.Add("spif_StockNumber", new FieldDescriptor(SpiffsViewBOFieldNames.spif_StockNumber, typeof(System.String)));
            _PropertyDescriptors.Add("spif_Note", new FieldDescriptor(SpiffsViewBOFieldNames.spif_Note, typeof(System.String)));
            _PropertyDescriptors.Add("spif_ApprovedBy_us_PK", new FieldDescriptor(SpiffsViewBOFieldNames.spif_ApprovedBy_us_PK, typeof(System.Int32)));
            _PropertyDescriptors.Add("spif_ApprovedAt", new FieldDescriptor(SpiffsViewBOFieldNames.spif_ApprovedAt, typeof(System.DateTime)));
            _PropertyDescriptors.Add("spif_CreatedByName", new FieldDescriptor(SpiffsViewBOFieldNames.spif_CreatedByName, typeof(System.String)));
            _PropertyDescriptors.Add("spif_CreatedAt", new FieldDescriptor(SpiffsViewBOFieldNames.spif_CreatedAt, typeof(System.DateTime)));
            _PropertyDescriptors.Add("spif_ModifiedByName", new FieldDescriptor(SpiffsViewBOFieldNames.spif_ModifiedByName, typeof(System.String)));
            _PropertyDescriptors.Add("spif_ModifiedAt", new FieldDescriptor(SpiffsViewBOFieldNames.spif_ModifiedAt, typeof(System.DateTime)));
            _PropertyDescriptors.Add("spif_RowVersion", new FieldDescriptor(SpiffsViewBOFieldNames.spif_RowVersion, typeof(System.Int32)));
            _PropertyDescriptors.Add("spif_ApprovedBy_us_DisplayName", new FieldDescriptor(SpiffsViewBOFieldNames.spif_ApprovedBy_us_DisplayName, typeof(System.String)));
            _PropertyDescriptors.Add("spif_sp_EmployeeNumber", new FieldDescriptor(SpiffsViewBOFieldNames.spif_sp_EmployeeNumber, typeof(System.String)));
            _PropertyDescriptors.Add("spif_sp_loc_PK", new FieldDescriptor(SpiffsViewBOFieldNames.spif_sp_loc_PK, typeof(System.Int32)));
            _PropertyDescriptors.Add("spif_sp_loc_Description", new FieldDescriptor(SpiffsViewBOFieldNames.spif_sp_loc_Description, typeof(System.String)));
            _PropertyDescriptors.Add("spif_IsApprovedYesNo", new FieldDescriptor(SpiffsViewBOFieldNames.spif_IsApprovedYesNo, typeof(System.String)));
            _PropertyDescriptors.Add("spif_sp_IsSalesManagerYesNo", new FieldDescriptor(SpiffsViewBOFieldNames.spif_sp_IsSalesManagerYesNo, typeof(System.String)));
            _PropertyDescriptors.Add("spif_IsEndOfMonthYesNo", new FieldDescriptor(SpiffsViewBOFieldNames.spif_IsEndOfMonthYesNo, typeof(System.String)));
            _PropertyDescriptors.Add("spif_IsEndOfMonth", new FieldDescriptor(SpiffsViewBOFieldNames.spif_IsEndOfMonth, typeof(System.Boolean)));
            _PropertyDescriptors.Add("spif_IsApproved", new FieldDescriptor(SpiffsViewBOFieldNames.spif_IsApproved, typeof(System.Boolean)));
            _PropertyDescriptors.Add("spif_sp_IsSalesManager", new FieldDescriptor(SpiffsViewBOFieldNames.spif_sp_IsSalesManager, typeof(System.Boolean)));
            _PropertyDescriptors.Add("spif_IsVerified", new FieldDescriptor(SpiffsViewBOFieldNames.spif_IsVerified, typeof(System.Boolean)));
            _PropertyDescriptors.Add("spif_IsVerifiedYesNo", new FieldDescriptor(SpiffsViewBOFieldNames.spif_IsVerifiedYesNo, typeof(System.String)));
            _PropertyDescriptors.Add("spif_VerifiedAt", new FieldDescriptor(SpiffsViewBOFieldNames.spif_VerifiedAt, typeof(System.DateTime)));
            _PropertyDescriptors.Add("spif_VerifiedBy_us_PK", new FieldDescriptor(SpiffsViewBOFieldNames.spif_VerifiedBy_us_PK, typeof(System.Int32)));
            _PropertyDescriptors.Add("spif_VerifiedBy_us_DisplayName", new FieldDescriptor(SpiffsViewBOFieldNames.spif_VerifiedBy_us_DisplayName, typeof(System.String)));
            _PropertyDescriptors.Add("spif_sp_EmailAddress", new FieldDescriptor(SpiffsViewBOFieldNames.spif_sp_EmailAddress, typeof(System.String)));
            _PropertyDescriptors.Add("spif_ExpenseMonthDate", new FieldDescriptor(SpiffsViewBOFieldNames.spif_ExpenseMonthDate, typeof(System.DateTime)));
            _PropertyDescriptors.Add("spif_sp_IsService", new FieldDescriptor(SpiffsViewBOFieldNames.spif_sp_IsService, typeof(System.Boolean)));
            _PropertyDescriptors.Add("spif_sp_IsService_YesNo", new FieldDescriptor(SpiffsViewBOFieldNames.spif_sp_IsService_YesNo, typeof(System.String)));
            _PropertyDescriptors.Add("spif_IsEndOfMonthRegularPay", new FieldDescriptor(SpiffsViewBOFieldNames.spif_IsEndOfMonthRegularPay, typeof(System.Boolean)));
            _PropertyDescriptors.Add("spif_IsEndOfMonthRegularPay_YesNo", new FieldDescriptor(SpiffsViewBOFieldNames.spif_IsEndOfMonthRegularPay_YesNo, typeof(System.String)));
            _PropertyDescriptors.Add("spif_sp_IsFinance", new FieldDescriptor(SpiffsViewBOFieldNames.spif_sp_IsFinance, typeof(System.Boolean)));
            _PropertyDescriptors.Add("spif_sp_IsFinance_YesNo", new FieldDescriptor(SpiffsViewBOFieldNames.spif_sp_IsFinance_YesNo, typeof(System.String)));
            _PropertyDescriptors.Add("spif_sp_IsParts", new FieldDescriptor(SpiffsViewBOFieldNames.spif_sp_IsParts, typeof(System.Boolean)));
            _PropertyDescriptors.Add("spif_sp_IsParts_YesNo", new FieldDescriptor(SpiffsViewBOFieldNames.spif_sp_IsParts_YesNo, typeof(System.String)));
            _PropertyDescriptors.Add("spif_sp_IsBDC", new FieldDescriptor(SpiffsViewBOFieldNames.spif_sp_IsBDC, typeof(System.Boolean)));
            _PropertyDescriptors.Add("spif_sp_IsBDC_YesNo", new FieldDescriptor(SpiffsViewBOFieldNames.spif_sp_IsBDC_YesNo, typeof(System.String)));
            _PropertyDescriptors.Add("spif_EndOfMonthAmount", new FieldDescriptor(SpiffsViewBOFieldNames.spif_EndOfMonthAmount, typeof(System.Decimal)));
            _PropertyDescriptors.Add("spif_EndOfMonthRegularPayAmount", new FieldDescriptor(SpiffsViewBOFieldNames.spif_EndOfMonthRegularPayAmount, typeof(System.Decimal)));

            _AllFieldsList = new List<string>(47);
            _AllFieldsList.Add("spif_PK");
            _AllFieldsList.Add("spif_da_Count");
            _AllFieldsList.Add("spif_sp_PK");
            _AllFieldsList.Add("spif_sp_DisplayName");
            _AllFieldsList.Add("spif_CashAmount");
            _AllFieldsList.Add("spif_Amount");
            _AllFieldsList.Add("spif_SaleDate");
            _AllFieldsList.Add("spif_PayrollDate");
            _AllFieldsList.Add("spif_CustomerName");
            _AllFieldsList.Add("spif_StockNumber");
            _AllFieldsList.Add("spif_Note");
            _AllFieldsList.Add("spif_ApprovedBy_us_PK");
            _AllFieldsList.Add("spif_ApprovedAt");
            _AllFieldsList.Add("spif_CreatedByName");
            _AllFieldsList.Add("spif_CreatedAt");
            _AllFieldsList.Add("spif_ModifiedByName");
            _AllFieldsList.Add("spif_ModifiedAt");
            _AllFieldsList.Add("spif_RowVersion");
            _AllFieldsList.Add("spif_ApprovedBy_us_DisplayName");
            _AllFieldsList.Add("spif_sp_EmployeeNumber");
            _AllFieldsList.Add("spif_sp_loc_PK");
            _AllFieldsList.Add("spif_sp_loc_Description");
            _AllFieldsList.Add("spif_IsApprovedYesNo");
            _AllFieldsList.Add("spif_sp_IsSalesManagerYesNo");
            _AllFieldsList.Add("spif_IsEndOfMonthYesNo");
            _AllFieldsList.Add("spif_IsEndOfMonth");
            _AllFieldsList.Add("spif_IsApproved");
            _AllFieldsList.Add("spif_sp_IsSalesManager");
            _AllFieldsList.Add("spif_IsVerified");
            _AllFieldsList.Add("spif_IsVerifiedYesNo");
            _AllFieldsList.Add("spif_VerifiedAt");
            _AllFieldsList.Add("spif_VerifiedBy_us_PK");
            _AllFieldsList.Add("spif_VerifiedBy_us_DisplayName");
            _AllFieldsList.Add("spif_sp_EmailAddress");
            _AllFieldsList.Add("spif_ExpenseMonthDate");
            _AllFieldsList.Add("spif_sp_IsService");
            _AllFieldsList.Add("spif_sp_IsService_YesNo");
            _AllFieldsList.Add("spif_IsEndOfMonthRegularPay");
            _AllFieldsList.Add("spif_IsEndOfMonthRegularPay_YesNo");
            _AllFieldsList.Add("spif_sp_IsFinance");
            _AllFieldsList.Add("spif_sp_IsFinance_YesNo");
            _AllFieldsList.Add("spif_sp_IsParts");
            _AllFieldsList.Add("spif_sp_IsParts_YesNo");
            _AllFieldsList.Add("spif_sp_IsBDC");
            _AllFieldsList.Add("spif_sp_IsBDC_YesNo");
            _AllFieldsList.Add("spif_EndOfMonthAmount");
            _AllFieldsList.Add("spif_EndOfMonthRegularPayAmount");

            _FieldDbTypes = new Dictionary<string, DbType>(47);
            _FieldDbTypes.Add("spif_PK", DbType.Int32);
            _FieldDbTypes.Add("spif_da_Count", DbType.Int32);
            _FieldDbTypes.Add("spif_sp_PK", DbType.Int32);
            _FieldDbTypes.Add("spif_sp_DisplayName", DbType.String);
            _FieldDbTypes.Add("spif_CashAmount", DbType.Currency);
            _FieldDbTypes.Add("spif_Amount", DbType.Currency);
            _FieldDbTypes.Add("spif_SaleDate", DbType.DateTime);
            _FieldDbTypes.Add("spif_PayrollDate", DbType.DateTime);
            _FieldDbTypes.Add("spif_CustomerName", DbType.String);
            _FieldDbTypes.Add("spif_StockNumber", DbType.String);
            _FieldDbTypes.Add("spif_Note", DbType.String);
            _FieldDbTypes.Add("spif_ApprovedBy_us_PK", DbType.Int32);
            _FieldDbTypes.Add("spif_ApprovedAt", DbType.DateTime);
            _FieldDbTypes.Add("spif_CreatedByName", DbType.String);
            _FieldDbTypes.Add("spif_CreatedAt", DbType.DateTime);
            _FieldDbTypes.Add("spif_ModifiedByName", DbType.String);
            _FieldDbTypes.Add("spif_ModifiedAt", DbType.DateTime);
            _FieldDbTypes.Add("spif_RowVersion", DbType.Int32);
            _FieldDbTypes.Add("spif_ApprovedBy_us_DisplayName", DbType.String);
            _FieldDbTypes.Add("spif_sp_EmployeeNumber", DbType.String);
            _FieldDbTypes.Add("spif_sp_loc_PK", DbType.Int32);
            _FieldDbTypes.Add("spif_sp_loc_Description", DbType.String);
            _FieldDbTypes.Add("spif_IsApprovedYesNo", DbType.AnsiString);
            _FieldDbTypes.Add("spif_sp_IsSalesManagerYesNo", DbType.AnsiString);
            _FieldDbTypes.Add("spif_IsEndOfMonthYesNo", DbType.AnsiString);
            _FieldDbTypes.Add("spif_IsEndOfMonth", DbType.Boolean);
            _FieldDbTypes.Add("spif_IsApproved", DbType.Boolean);
            _FieldDbTypes.Add("spif_sp_IsSalesManager", DbType.Boolean);
            _FieldDbTypes.Add("spif_IsVerified", DbType.Boolean);
            _FieldDbTypes.Add("spif_IsVerifiedYesNo", DbType.AnsiString);
            _FieldDbTypes.Add("spif_VerifiedAt", DbType.DateTime);
            _FieldDbTypes.Add("spif_VerifiedBy_us_PK", DbType.Int32);
            _FieldDbTypes.Add("spif_VerifiedBy_us_DisplayName", DbType.String);
            _FieldDbTypes.Add("spif_sp_EmailAddress", DbType.String);
            _FieldDbTypes.Add("spif_ExpenseMonthDate", DbType.DateTime);
            _FieldDbTypes.Add("spif_sp_IsService", DbType.Boolean);
            _FieldDbTypes.Add("spif_sp_IsService_YesNo", DbType.AnsiString);
            _FieldDbTypes.Add("spif_IsEndOfMonthRegularPay", DbType.Boolean);
            _FieldDbTypes.Add("spif_IsEndOfMonthRegularPay_YesNo", DbType.AnsiString);
            _FieldDbTypes.Add("spif_sp_IsFinance", DbType.Boolean);
            _FieldDbTypes.Add("spif_sp_IsFinance_YesNo", DbType.AnsiString);
            _FieldDbTypes.Add("spif_sp_IsParts", DbType.Boolean);
            _FieldDbTypes.Add("spif_sp_IsParts_YesNo", DbType.AnsiString);
            _FieldDbTypes.Add("spif_sp_IsBDC", DbType.Boolean);
            _FieldDbTypes.Add("spif_sp_IsBDC_YesNo", DbType.AnsiString);
            _FieldDbTypes.Add("spif_EndOfMonthAmount", DbType.Currency);
            _FieldDbTypes.Add("spif_EndOfMonthRegularPayAmount", DbType.Currency);

            _FieldEnums = new BusinessLayerFieldEnumDictionary(48);
            _FieldEnums.Add("spif_PK", SpiffsViewBOFieldNames.spif_PK);
            _FieldEnums.Add("spif_da_Count", SpiffsViewBOFieldNames.spif_da_Count);
            _FieldEnums.Add("spif_sp_PK", SpiffsViewBOFieldNames.spif_sp_PK);
            _FieldEnums.Add("spif_sp_DisplayName", SpiffsViewBOFieldNames.spif_sp_DisplayName);
            _FieldEnums.Add("spif_CashAmount", SpiffsViewBOFieldNames.spif_CashAmount);
            _FieldEnums.Add("spif_Amount", SpiffsViewBOFieldNames.spif_Amount);
            _FieldEnums.Add("spif_SaleDate", SpiffsViewBOFieldNames.spif_SaleDate);
            _FieldEnums.Add("spif_PayrollDate", SpiffsViewBOFieldNames.spif_PayrollDate);
            _FieldEnums.Add("spif_CustomerName", SpiffsViewBOFieldNames.spif_CustomerName);
            _FieldEnums.Add("spif_StockNumber", SpiffsViewBOFieldNames.spif_StockNumber);
            _FieldEnums.Add("spif_Note", SpiffsViewBOFieldNames.spif_Note);
            _FieldEnums.Add("spif_ApprovedBy_us_PK", SpiffsViewBOFieldNames.spif_ApprovedBy_us_PK);
            _FieldEnums.Add("spif_ApprovedAt", SpiffsViewBOFieldNames.spif_ApprovedAt);
            _FieldEnums.Add("spif_CreatedByName", SpiffsViewBOFieldNames.spif_CreatedByName);
            _FieldEnums.Add("spif_CreatedAt", SpiffsViewBOFieldNames.spif_CreatedAt);
            _FieldEnums.Add("spif_ModifiedByName", SpiffsViewBOFieldNames.spif_ModifiedByName);
            _FieldEnums.Add("spif_ModifiedAt", SpiffsViewBOFieldNames.spif_ModifiedAt);
            _FieldEnums.Add("spif_RowVersion", SpiffsViewBOFieldNames.spif_RowVersion);
            _FieldEnums.Add("spif_ApprovedBy_us_DisplayName", SpiffsViewBOFieldNames.spif_ApprovedBy_us_DisplayName);
            _FieldEnums.Add("spif_sp_EmployeeNumber", SpiffsViewBOFieldNames.spif_sp_EmployeeNumber);
            _FieldEnums.Add("spif_sp_loc_PK", SpiffsViewBOFieldNames.spif_sp_loc_PK);
            _FieldEnums.Add("spif_sp_loc_Description", SpiffsViewBOFieldNames.spif_sp_loc_Description);
            _FieldEnums.Add("spif_IsApprovedYesNo", SpiffsViewBOFieldNames.spif_IsApprovedYesNo);
            _FieldEnums.Add("spif_sp_IsSalesManagerYesNo", SpiffsViewBOFieldNames.spif_sp_IsSalesManagerYesNo);
            _FieldEnums.Add("spif_IsEndOfMonthYesNo", SpiffsViewBOFieldNames.spif_IsEndOfMonthYesNo);
            _FieldEnums.Add("spif_IsEndOfMonth", SpiffsViewBOFieldNames.spif_IsEndOfMonth);
            _FieldEnums.Add("spif_IsApproved", SpiffsViewBOFieldNames.spif_IsApproved);
            _FieldEnums.Add("spif_sp_IsSalesManager", SpiffsViewBOFieldNames.spif_sp_IsSalesManager);
            _FieldEnums.Add("spif_IsVerified", SpiffsViewBOFieldNames.spif_IsVerified);
            _FieldEnums.Add("spif_IsVerifiedYesNo", SpiffsViewBOFieldNames.spif_IsVerifiedYesNo);
            _FieldEnums.Add("spif_VerifiedAt", SpiffsViewBOFieldNames.spif_VerifiedAt);
            _FieldEnums.Add("spif_VerifiedBy_us_PK", SpiffsViewBOFieldNames.spif_VerifiedBy_us_PK);
            _FieldEnums.Add("spif_VerifiedBy_us_DisplayName", SpiffsViewBOFieldNames.spif_VerifiedBy_us_DisplayName);
            _FieldEnums.Add("spif_sp_EmailAddress", SpiffsViewBOFieldNames.spif_sp_EmailAddress);
            _FieldEnums.Add("spif_ExpenseMonthDate", SpiffsViewBOFieldNames.spif_ExpenseMonthDate);
            _FieldEnums.Add("spif_sp_IsService", SpiffsViewBOFieldNames.spif_sp_IsService);
            _FieldEnums.Add("spif_sp_IsService_YesNo", SpiffsViewBOFieldNames.spif_sp_IsService_YesNo);
            _FieldEnums.Add("spif_IsEndOfMonthRegularPay", SpiffsViewBOFieldNames.spif_IsEndOfMonthRegularPay);
            _FieldEnums.Add("spif_IsEndOfMonthRegularPay_YesNo", SpiffsViewBOFieldNames.spif_IsEndOfMonthRegularPay_YesNo);
            _FieldEnums.Add("spif_sp_IsFinance", SpiffsViewBOFieldNames.spif_sp_IsFinance);
            _FieldEnums.Add("spif_sp_IsFinance_YesNo", SpiffsViewBOFieldNames.spif_sp_IsFinance_YesNo);
            _FieldEnums.Add("spif_sp_IsParts", SpiffsViewBOFieldNames.spif_sp_IsParts);
            _FieldEnums.Add("spif_sp_IsParts_YesNo", SpiffsViewBOFieldNames.spif_sp_IsParts_YesNo);
            _FieldEnums.Add("spif_sp_IsBDC", SpiffsViewBOFieldNames.spif_sp_IsBDC);
            _FieldEnums.Add("spif_sp_IsBDC_YesNo", SpiffsViewBOFieldNames.spif_sp_IsBDC_YesNo);
            _FieldEnums.Add("spif_EndOfMonthAmount", SpiffsViewBOFieldNames.spif_EndOfMonthAmount);
            _FieldEnums.Add("spif_EndOfMonthRegularPayAmount", SpiffsViewBOFieldNames.spif_EndOfMonthRegularPayAmount);
            _FieldEnums.Add("CUSTOM_FIELD", SpiffsViewBOFieldNames.CUSTOM_FIELD);

            _FieldLengths = new Dictionary<string, int>(47);
            _FieldLengths.Add("spif_PK", 0);
            _FieldLengths.Add("spif_da_Count", 0);
            _FieldLengths.Add("spif_sp_PK", 0);
            _FieldLengths.Add("spif_sp_DisplayName", 102);
            _FieldLengths.Add("spif_CashAmount", 0);
            _FieldLengths.Add("spif_Amount", 0);
            _FieldLengths.Add("spif_SaleDate", 0);
            _FieldLengths.Add("spif_PayrollDate", 0);
            _FieldLengths.Add("spif_CustomerName", 1000);
            _FieldLengths.Add("spif_StockNumber", 1000);
            _FieldLengths.Add("spif_Note", 1000);
            _FieldLengths.Add("spif_ApprovedBy_us_PK", 0);
            _FieldLengths.Add("spif_ApprovedAt", 0);
            _FieldLengths.Add("spif_CreatedByName", 50);
            _FieldLengths.Add("spif_CreatedAt", 0);
            _FieldLengths.Add("spif_ModifiedByName", 50);
            _FieldLengths.Add("spif_ModifiedAt", 0);
            _FieldLengths.Add("spif_RowVersion", 0);
            _FieldLengths.Add("spif_ApprovedBy_us_DisplayName", 101);
            _FieldLengths.Add("spif_sp_EmployeeNumber", 50);
            _FieldLengths.Add("spif_sp_loc_PK", 0);
            _FieldLengths.Add("spif_sp_loc_Description", 50);
            _FieldLengths.Add("spif_IsApprovedYesNo", 3);
            _FieldLengths.Add("spif_sp_IsSalesManagerYesNo", 3);
            _FieldLengths.Add("spif_IsEndOfMonthYesNo", 3);
            _FieldLengths.Add("spif_IsEndOfMonth", 0);
            _FieldLengths.Add("spif_IsApproved", 0);
            _FieldLengths.Add("spif_sp_IsSalesManager", 0);
            _FieldLengths.Add("spif_IsVerified", 0);
            _FieldLengths.Add("spif_IsVerifiedYesNo", 3);
            _FieldLengths.Add("spif_VerifiedAt", 0);
            _FieldLengths.Add("spif_VerifiedBy_us_PK", 0);
            _FieldLengths.Add("spif_VerifiedBy_us_DisplayName", 101);
            _FieldLengths.Add("spif_sp_EmailAddress", 50);
            _FieldLengths.Add("spif_ExpenseMonthDate", 0);
            _FieldLengths.Add("spif_sp_IsService", 0);
            _FieldLengths.Add("spif_sp_IsService_YesNo", 3);
            _FieldLengths.Add("spif_IsEndOfMonthRegularPay", 0);
            _FieldLengths.Add("spif_IsEndOfMonthRegularPay_YesNo", 3);
            _FieldLengths.Add("spif_sp_IsFinance", 0);
            _FieldLengths.Add("spif_sp_IsFinance_YesNo", 3);
            _FieldLengths.Add("spif_sp_IsParts", 0);
            _FieldLengths.Add("spif_sp_IsParts_YesNo", 3);
            _FieldLengths.Add("spif_sp_IsBDC", 0);
            _FieldLengths.Add("spif_sp_IsBDC_YesNo", 3);
            _FieldLengths.Add("spif_EndOfMonthAmount", 0);
            _FieldLengths.Add("spif_EndOfMonthRegularPayAmount", 0);

            _FieldNativeDbTypes = new Dictionary<string, int>(47);
            _FieldNativeDbTypes.Add("spif_PK", (int)System.Data.SqlDbType.Int);
            _FieldNativeDbTypes.Add("spif_da_Count", (int)System.Data.SqlDbType.Int);
            _FieldNativeDbTypes.Add("spif_sp_PK", (int)System.Data.SqlDbType.Int);
            _FieldNativeDbTypes.Add("spif_sp_DisplayName", (int)System.Data.SqlDbType.NVarChar);
            _FieldNativeDbTypes.Add("spif_CashAmount", (int)System.Data.SqlDbType.Money);
            _FieldNativeDbTypes.Add("spif_Amount", (int)System.Data.SqlDbType.Money);
            _FieldNativeDbTypes.Add("spif_SaleDate", (int)System.Data.SqlDbType.DateTime);
            _FieldNativeDbTypes.Add("spif_PayrollDate", (int)System.Data.SqlDbType.DateTime);
            _FieldNativeDbTypes.Add("spif_CustomerName", (int)System.Data.SqlDbType.NVarChar);
            _FieldNativeDbTypes.Add("spif_StockNumber", (int)System.Data.SqlDbType.NVarChar);
            _FieldNativeDbTypes.Add("spif_Note", (int)System.Data.SqlDbType.NVarChar);
            _FieldNativeDbTypes.Add("spif_ApprovedBy_us_PK", (int)System.Data.SqlDbType.Int);
            _FieldNativeDbTypes.Add("spif_ApprovedAt", (int)System.Data.SqlDbType.DateTime);
            _FieldNativeDbTypes.Add("spif_CreatedByName", (int)System.Data.SqlDbType.NVarChar);
            _FieldNativeDbTypes.Add("spif_CreatedAt", (int)System.Data.SqlDbType.DateTime);
            _FieldNativeDbTypes.Add("spif_ModifiedByName", (int)System.Data.SqlDbType.NVarChar);
            _FieldNativeDbTypes.Add("spif_ModifiedAt", (int)System.Data.SqlDbType.DateTime);
            _FieldNativeDbTypes.Add("spif_RowVersion", (int)System.Data.SqlDbType.Int);
            _FieldNativeDbTypes.Add("spif_ApprovedBy_us_DisplayName", (int)System.Data.SqlDbType.NVarChar);
            _FieldNativeDbTypes.Add("spif_sp_EmployeeNumber", (int)System.Data.SqlDbType.NVarChar);
            _FieldNativeDbTypes.Add("spif_sp_loc_PK", (int)System.Data.SqlDbType.Int);
            _FieldNativeDbTypes.Add("spif_sp_loc_Description", (int)System.Data.SqlDbType.NVarChar);
            _FieldNativeDbTypes.Add("spif_IsApprovedYesNo", (int)System.Data.SqlDbType.VarChar);
            _FieldNativeDbTypes.Add("spif_sp_IsSalesManagerYesNo", (int)System.Data.SqlDbType.VarChar);
            _FieldNativeDbTypes.Add("spif_IsEndOfMonthYesNo", (int)System.Data.SqlDbType.VarChar);
            _FieldNativeDbTypes.Add("spif_IsEndOfMonth", (int)System.Data.SqlDbType.Bit);
            _FieldNativeDbTypes.Add("spif_IsApproved", (int)System.Data.SqlDbType.Bit);
            _FieldNativeDbTypes.Add("spif_sp_IsSalesManager", (int)System.Data.SqlDbType.Bit);
            _FieldNativeDbTypes.Add("spif_IsVerified", (int)System.Data.SqlDbType.Bit);
            _FieldNativeDbTypes.Add("spif_IsVerifiedYesNo", (int)System.Data.SqlDbType.VarChar);
            _FieldNativeDbTypes.Add("spif_VerifiedAt", (int)System.Data.SqlDbType.DateTime);
            _FieldNativeDbTypes.Add("spif_VerifiedBy_us_PK", (int)System.Data.SqlDbType.Int);
            _FieldNativeDbTypes.Add("spif_VerifiedBy_us_DisplayName", (int)System.Data.SqlDbType.NVarChar);
            _FieldNativeDbTypes.Add("spif_sp_EmailAddress", (int)System.Data.SqlDbType.NVarChar);
            _FieldNativeDbTypes.Add("spif_ExpenseMonthDate", (int)System.Data.SqlDbType.DateTime);
            _FieldNativeDbTypes.Add("spif_sp_IsService", (int)System.Data.SqlDbType.Bit);
            _FieldNativeDbTypes.Add("spif_sp_IsService_YesNo", (int)System.Data.SqlDbType.VarChar);
            _FieldNativeDbTypes.Add("spif_IsEndOfMonthRegularPay", (int)System.Data.SqlDbType.Bit);
            _FieldNativeDbTypes.Add("spif_IsEndOfMonthRegularPay_YesNo", (int)System.Data.SqlDbType.VarChar);
            _FieldNativeDbTypes.Add("spif_sp_IsFinance", (int)System.Data.SqlDbType.Bit);
            _FieldNativeDbTypes.Add("spif_sp_IsFinance_YesNo", (int)System.Data.SqlDbType.VarChar);
            _FieldNativeDbTypes.Add("spif_sp_IsParts", (int)System.Data.SqlDbType.Bit);
            _FieldNativeDbTypes.Add("spif_sp_IsParts_YesNo", (int)System.Data.SqlDbType.VarChar);
            _FieldNativeDbTypes.Add("spif_sp_IsBDC", (int)System.Data.SqlDbType.Bit);
            _FieldNativeDbTypes.Add("spif_sp_IsBDC_YesNo", (int)System.Data.SqlDbType.VarChar);
            _FieldNativeDbTypes.Add("spif_EndOfMonthAmount", (int)System.Data.SqlDbType.Money);
            _FieldNativeDbTypes.Add("spif_EndOfMonthRegularPayAmount", (int)System.Data.SqlDbType.Money);

            _FieldPermissionKeys = new Dictionary<string, string>(47);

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
        /// A PropertyDescriptor class used to Get and Set the value of fields within the SpiffsViewBO business object.
        /// </summary>
        private class FieldDescriptor :
        MicroFour.StrataFrame.Business.FieldPropertyDescriptor<SpiffsViewBOFieldNames>
        {
            public FieldDescriptor(SpiffsViewBOFieldNames field, Type fieldType) :
                base(field, fieldType) { }
            private static Type _ComponentType = typeof(SpiffsViewBO);
            public override object GetValue(object component)
            {
                switch (this.Field)
                {
                    case SpiffsViewBOFieldNames.spif_PK:
                        return ((SpiffsViewBO)component).spif_PK;
                    case SpiffsViewBOFieldNames.spif_da_Count:
                        return ((SpiffsViewBO)component).spif_da_Count;
                    case SpiffsViewBOFieldNames.spif_sp_PK:
                        return ((SpiffsViewBO)component).spif_sp_PK;
                    case SpiffsViewBOFieldNames.spif_sp_DisplayName:
                        return ((SpiffsViewBO)component).spif_sp_DisplayName;
                    case SpiffsViewBOFieldNames.spif_CashAmount:
                        return ((SpiffsViewBO)component).spif_CashAmount;
                    case SpiffsViewBOFieldNames.spif_Amount:
                        return ((SpiffsViewBO)component).spif_Amount;
                    case SpiffsViewBOFieldNames.spif_SaleDate:
                        return ((SpiffsViewBO)component).spif_SaleDate;
                    case SpiffsViewBOFieldNames.spif_PayrollDate:
                        return ((SpiffsViewBO)component).spif_PayrollDate;
                    case SpiffsViewBOFieldNames.spif_CustomerName:
                        return ((SpiffsViewBO)component).spif_CustomerName;
                    case SpiffsViewBOFieldNames.spif_StockNumber:
                        return ((SpiffsViewBO)component).spif_StockNumber;
                    case SpiffsViewBOFieldNames.spif_Note:
                        return ((SpiffsViewBO)component).spif_Note;
                    case SpiffsViewBOFieldNames.spif_ApprovedBy_us_PK:
                        return ((SpiffsViewBO)component).spif_ApprovedBy_us_PK;
                    case SpiffsViewBOFieldNames.spif_ApprovedAt:
                        return ((SpiffsViewBO)component).spif_ApprovedAt;
                    case SpiffsViewBOFieldNames.spif_CreatedByName:
                        return ((SpiffsViewBO)component).spif_CreatedByName;
                    case SpiffsViewBOFieldNames.spif_CreatedAt:
                        return ((SpiffsViewBO)component).spif_CreatedAt;
                    case SpiffsViewBOFieldNames.spif_ModifiedByName:
                        return ((SpiffsViewBO)component).spif_ModifiedByName;
                    case SpiffsViewBOFieldNames.spif_ModifiedAt:
                        return ((SpiffsViewBO)component).spif_ModifiedAt;
                    case SpiffsViewBOFieldNames.spif_RowVersion:
                        return ((SpiffsViewBO)component).spif_RowVersion;
                    case SpiffsViewBOFieldNames.spif_ApprovedBy_us_DisplayName:
                        return ((SpiffsViewBO)component).spif_ApprovedBy_us_DisplayName;
                    case SpiffsViewBOFieldNames.spif_sp_EmployeeNumber:
                        return ((SpiffsViewBO)component).spif_sp_EmployeeNumber;
                    case SpiffsViewBOFieldNames.spif_sp_loc_PK:
                        return ((SpiffsViewBO)component).spif_sp_loc_PK;
                    case SpiffsViewBOFieldNames.spif_sp_loc_Description:
                        return ((SpiffsViewBO)component).spif_sp_loc_Description;
                    case SpiffsViewBOFieldNames.spif_IsApprovedYesNo:
                        return ((SpiffsViewBO)component).spif_IsApprovedYesNo;
                    case SpiffsViewBOFieldNames.spif_sp_IsSalesManagerYesNo:
                        return ((SpiffsViewBO)component).spif_sp_IsSalesManagerYesNo;
                    case SpiffsViewBOFieldNames.spif_IsEndOfMonthYesNo:
                        return ((SpiffsViewBO)component).spif_IsEndOfMonthYesNo;
                    case SpiffsViewBOFieldNames.spif_IsEndOfMonth:
                        return ((SpiffsViewBO)component).spif_IsEndOfMonth;
                    case SpiffsViewBOFieldNames.spif_IsApproved:
                        return ((SpiffsViewBO)component).spif_IsApproved;
                    case SpiffsViewBOFieldNames.spif_sp_IsSalesManager:
                        return ((SpiffsViewBO)component).spif_sp_IsSalesManager;
                    case SpiffsViewBOFieldNames.spif_IsVerified:
                        return ((SpiffsViewBO)component).spif_IsVerified;
                    case SpiffsViewBOFieldNames.spif_IsVerifiedYesNo:
                        return ((SpiffsViewBO)component).spif_IsVerifiedYesNo;
                    case SpiffsViewBOFieldNames.spif_VerifiedAt:
                        return ((SpiffsViewBO)component).spif_VerifiedAt;
                    case SpiffsViewBOFieldNames.spif_VerifiedBy_us_PK:
                        return ((SpiffsViewBO)component).spif_VerifiedBy_us_PK;
                    case SpiffsViewBOFieldNames.spif_VerifiedBy_us_DisplayName:
                        return ((SpiffsViewBO)component).spif_VerifiedBy_us_DisplayName;
                    case SpiffsViewBOFieldNames.spif_sp_EmailAddress:
                        return ((SpiffsViewBO)component).spif_sp_EmailAddress;
                    case SpiffsViewBOFieldNames.spif_ExpenseMonthDate:
                        return ((SpiffsViewBO)component).spif_ExpenseMonthDate;
                    case SpiffsViewBOFieldNames.spif_sp_IsService:
                        return ((SpiffsViewBO)component).spif_sp_IsService;
                    case SpiffsViewBOFieldNames.spif_sp_IsService_YesNo:
                        return ((SpiffsViewBO)component).spif_sp_IsService_YesNo;
                    case SpiffsViewBOFieldNames.spif_IsEndOfMonthRegularPay:
                        return ((SpiffsViewBO)component).spif_IsEndOfMonthRegularPay;
                    case SpiffsViewBOFieldNames.spif_IsEndOfMonthRegularPay_YesNo:
                        return ((SpiffsViewBO)component).spif_IsEndOfMonthRegularPay_YesNo;
                    case SpiffsViewBOFieldNames.spif_sp_IsFinance:
                        return ((SpiffsViewBO)component).spif_sp_IsFinance;
                    case SpiffsViewBOFieldNames.spif_sp_IsFinance_YesNo:
                        return ((SpiffsViewBO)component).spif_sp_IsFinance_YesNo;
                    case SpiffsViewBOFieldNames.spif_sp_IsParts:
                        return ((SpiffsViewBO)component).spif_sp_IsParts;
                    case SpiffsViewBOFieldNames.spif_sp_IsParts_YesNo:
                        return ((SpiffsViewBO)component).spif_sp_IsParts_YesNo;
                    case SpiffsViewBOFieldNames.spif_sp_IsBDC:
                        return ((SpiffsViewBO)component).spif_sp_IsBDC;
                    case SpiffsViewBOFieldNames.spif_sp_IsBDC_YesNo:
                        return ((SpiffsViewBO)component).spif_sp_IsBDC_YesNo;
                    case SpiffsViewBOFieldNames.spif_EndOfMonthAmount:
                        return ((SpiffsViewBO)component).spif_EndOfMonthAmount;
                    case SpiffsViewBOFieldNames.spif_EndOfMonthRegularPayAmount:
                        return ((SpiffsViewBO)component).spif_EndOfMonthRegularPayAmount;
                    default:
                        throw new BusinessLayerException("Field not supported.");
                }
            }
            public override void SetValue(object component, object value)
            {
                switch (this.Field)
                {
                    case SpiffsViewBOFieldNames.spif_PK:
                        ((SpiffsViewBO)component).spif_PK = (System.Int32)value;
                        break;
                    case SpiffsViewBOFieldNames.spif_da_Count:
                        ((SpiffsViewBO)component).spif_da_Count = (System.Int32)value;
                        break;
                    case SpiffsViewBOFieldNames.spif_sp_PK:
                        ((SpiffsViewBO)component).spif_sp_PK = (System.Int32)value;
                        break;
                    case SpiffsViewBOFieldNames.spif_sp_DisplayName:
                        ((SpiffsViewBO)component).spif_sp_DisplayName = (System.String)value;
                        break;
                    case SpiffsViewBOFieldNames.spif_CashAmount:
                        ((SpiffsViewBO)component).spif_CashAmount = (System.Decimal)value;
                        break;
                    case SpiffsViewBOFieldNames.spif_Amount:
                        ((SpiffsViewBO)component).spif_Amount = (System.Decimal)value;
                        break;
                    case SpiffsViewBOFieldNames.spif_SaleDate:
                        ((SpiffsViewBO)component).spif_SaleDate = (System.DateTime)value;
                        break;
                    case SpiffsViewBOFieldNames.spif_PayrollDate:
                        ((SpiffsViewBO)component).spif_PayrollDate = (System.DateTime)value;
                        break;
                    case SpiffsViewBOFieldNames.spif_CustomerName:
                        ((SpiffsViewBO)component).spif_CustomerName = (System.String)value;
                        break;
                    case SpiffsViewBOFieldNames.spif_StockNumber:
                        ((SpiffsViewBO)component).spif_StockNumber = (System.String)value;
                        break;
                    case SpiffsViewBOFieldNames.spif_Note:
                        ((SpiffsViewBO)component).spif_Note = (System.String)value;
                        break;
                    case SpiffsViewBOFieldNames.spif_ApprovedBy_us_PK:
                        ((SpiffsViewBO)component).spif_ApprovedBy_us_PK = (System.Int32)value;
                        break;
                    case SpiffsViewBOFieldNames.spif_ApprovedAt:
                        ((SpiffsViewBO)component).spif_ApprovedAt = (System.DateTime)value;
                        break;
                    case SpiffsViewBOFieldNames.spif_CreatedByName:
                        ((SpiffsViewBO)component).spif_CreatedByName = (System.String)value;
                        break;
                    case SpiffsViewBOFieldNames.spif_CreatedAt:
                        ((SpiffsViewBO)component).spif_CreatedAt = (System.DateTime)value;
                        break;
                    case SpiffsViewBOFieldNames.spif_ModifiedByName:
                        ((SpiffsViewBO)component).spif_ModifiedByName = (System.String)value;
                        break;
                    case SpiffsViewBOFieldNames.spif_ModifiedAt:
                        ((SpiffsViewBO)component).spif_ModifiedAt = (System.DateTime)value;
                        break;
                    case SpiffsViewBOFieldNames.spif_RowVersion:
                        ((SpiffsViewBO)component).spif_RowVersion = (System.Int32)value;
                        break;
                    case SpiffsViewBOFieldNames.spif_ApprovedBy_us_DisplayName:
                        ((SpiffsViewBO)component).spif_ApprovedBy_us_DisplayName = (System.String)value;
                        break;
                    case SpiffsViewBOFieldNames.spif_sp_EmployeeNumber:
                        ((SpiffsViewBO)component).spif_sp_EmployeeNumber = (System.String)value;
                        break;
                    case SpiffsViewBOFieldNames.spif_sp_loc_PK:
                        ((SpiffsViewBO)component).spif_sp_loc_PK = (System.Int32)value;
                        break;
                    case SpiffsViewBOFieldNames.spif_sp_loc_Description:
                        ((SpiffsViewBO)component).spif_sp_loc_Description = (System.String)value;
                        break;
                    case SpiffsViewBOFieldNames.spif_IsApprovedYesNo:
                        ((SpiffsViewBO)component).spif_IsApprovedYesNo = (System.String)value;
                        break;
                    case SpiffsViewBOFieldNames.spif_sp_IsSalesManagerYesNo:
                        ((SpiffsViewBO)component).spif_sp_IsSalesManagerYesNo = (System.String)value;
                        break;
                    case SpiffsViewBOFieldNames.spif_IsEndOfMonthYesNo:
                        ((SpiffsViewBO)component).spif_IsEndOfMonthYesNo = (System.String)value;
                        break;
                    case SpiffsViewBOFieldNames.spif_IsEndOfMonth:
                        ((SpiffsViewBO)component).spif_IsEndOfMonth = (System.Boolean)value;
                        break;
                    case SpiffsViewBOFieldNames.spif_IsApproved:
                        ((SpiffsViewBO)component).spif_IsApproved = (System.Boolean)value;
                        break;
                    case SpiffsViewBOFieldNames.spif_sp_IsSalesManager:
                        ((SpiffsViewBO)component).spif_sp_IsSalesManager = (System.Boolean)value;
                        break;
                    case SpiffsViewBOFieldNames.spif_IsVerified:
                        ((SpiffsViewBO)component).spif_IsVerified = (System.Boolean)value;
                        break;
                    case SpiffsViewBOFieldNames.spif_IsVerifiedYesNo:
                        ((SpiffsViewBO)component).spif_IsVerifiedYesNo = (System.String)value;
                        break;
                    case SpiffsViewBOFieldNames.spif_VerifiedAt:
                        ((SpiffsViewBO)component).spif_VerifiedAt = (System.DateTime)value;
                        break;
                    case SpiffsViewBOFieldNames.spif_VerifiedBy_us_PK:
                        ((SpiffsViewBO)component).spif_VerifiedBy_us_PK = (System.Int32)value;
                        break;
                    case SpiffsViewBOFieldNames.spif_VerifiedBy_us_DisplayName:
                        ((SpiffsViewBO)component).spif_VerifiedBy_us_DisplayName = (System.String)value;
                        break;
                    case SpiffsViewBOFieldNames.spif_sp_EmailAddress:
                        ((SpiffsViewBO)component).spif_sp_EmailAddress = (System.String)value;
                        break;
                    case SpiffsViewBOFieldNames.spif_ExpenseMonthDate:
                        ((SpiffsViewBO)component).spif_ExpenseMonthDate = (System.DateTime)value;
                        break;
                    case SpiffsViewBOFieldNames.spif_sp_IsService:
                        ((SpiffsViewBO)component).spif_sp_IsService = (System.Boolean)value;
                        break;
                    case SpiffsViewBOFieldNames.spif_sp_IsService_YesNo:
                        ((SpiffsViewBO)component).spif_sp_IsService_YesNo = (System.String)value;
                        break;
                    case SpiffsViewBOFieldNames.spif_IsEndOfMonthRegularPay:
                        ((SpiffsViewBO)component).spif_IsEndOfMonthRegularPay = (System.Boolean)value;
                        break;
                    case SpiffsViewBOFieldNames.spif_IsEndOfMonthRegularPay_YesNo:
                        ((SpiffsViewBO)component).spif_IsEndOfMonthRegularPay_YesNo = (System.String)value;
                        break;
                    case SpiffsViewBOFieldNames.spif_sp_IsFinance:
                        ((SpiffsViewBO)component).spif_sp_IsFinance = (System.Boolean)value;
                        break;
                    case SpiffsViewBOFieldNames.spif_sp_IsFinance_YesNo:
                        ((SpiffsViewBO)component).spif_sp_IsFinance_YesNo = (System.String)value;
                        break;
                    case SpiffsViewBOFieldNames.spif_sp_IsParts:
                        ((SpiffsViewBO)component).spif_sp_IsParts = (System.Boolean)value;
                        break;
                    case SpiffsViewBOFieldNames.spif_sp_IsParts_YesNo:
                        ((SpiffsViewBO)component).spif_sp_IsParts_YesNo = (System.String)value;
                        break;
                    case SpiffsViewBOFieldNames.spif_sp_IsBDC:
                        ((SpiffsViewBO)component).spif_sp_IsBDC = (System.Boolean)value;
                        break;
                    case SpiffsViewBOFieldNames.spif_sp_IsBDC_YesNo:
                        ((SpiffsViewBO)component).spif_sp_IsBDC_YesNo = (System.String)value;
                        break;
                    case SpiffsViewBOFieldNames.spif_EndOfMonthAmount:
                        ((SpiffsViewBO)component).spif_EndOfMonthAmount = (System.Decimal)value;
                        break;
                    case SpiffsViewBOFieldNames.spif_EndOfMonthRegularPayAmount:
                        ((SpiffsViewBO)component).spif_EndOfMonthRegularPayAmount = (System.Decimal)value;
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
