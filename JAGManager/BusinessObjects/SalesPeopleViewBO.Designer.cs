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
    partial class SalesPeopleViewBO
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

            this.CheckRulesOnCurrentRow += new CheckRulesOnCurrentRowEventHandler(SalesPeopleViewBO_CheckRulesOnCurrentRow);
            this.SetDefaultValues += new SetDefaultValuesEventHandler(SalesPeopleViewBO_SetDefaultValues);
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
                return "[sp_PK],[sp_FirstName],[sp_LastName],[sp_EmployeeNumber],[sp_loc_PK],[sp_loc_Description],[sp_EmailAddress],[sp_CreatedBy_us_PK],[sp_CreatedBy_us_DisplayName],[sp_CreatedAt],[sp_ModifiedBy_us_PK],[sp_ModifiedAt],[sp_ModifiedBy_us_DisplayName],[sp_DisplayName],[sp_loc_MinimumHourlyWage],[sp_IsSalesManager],[sp_IsSalesManager_YesNo],[sp_us_PK],[sp_us_DisplayName],[sp_IsBDC],[sp_IsBDC_YesNo],[sp_SalesCompensationDefaultSetting_IsDoNotApplyPayrollDrawBalanceAdjustmentAmount],[sp_SalesCompensationDefaultSetting_PayrollSalaryAmount],[sp_SalesCompensationDefaultSetting_PayrollSalaryToIncludeCommissionsAmount],[sp_IsService],[sp_IsService_YesNo],[sp_IsFinance],[sp_IsFinance_YesNo],[sp_IsParts],[sp_IsParts_YesNo],[sp_IsShowOnDrawBalanceReport],[sp_IsShowOnDrawBalanceReport_YesNo],[sp_SalesCompensationNote],[sp_InactiveDate]";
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
                return "SalesPeopleView";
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
new DataColumn("sp_PK", typeof(System.Int32)),
new DataColumn("sp_FirstName", typeof(System.String)),
new DataColumn("sp_LastName", typeof(System.String)),
new DataColumn("sp_EmployeeNumber", typeof(System.String)),
new DataColumn("sp_loc_PK", typeof(System.Int32)),
new DataColumn("sp_loc_Description", typeof(System.String)),
new DataColumn("sp_EmailAddress", typeof(System.String)),
new DataColumn("sp_CreatedBy_us_PK", typeof(System.Int32)),
new DataColumn("sp_CreatedBy_us_DisplayName", typeof(System.String)),
new DataColumn("sp_CreatedAt", typeof(System.DateTime)),
new DataColumn("sp_ModifiedBy_us_PK", typeof(System.Int32)),
new DataColumn("sp_ModifiedAt", typeof(System.DateTime)),
new DataColumn("sp_ModifiedBy_us_DisplayName", typeof(System.String)),
new DataColumn("sp_DisplayName", typeof(System.String)),
new DataColumn("sp_loc_MinimumHourlyWage", typeof(System.Decimal)),
new DataColumn("sp_IsSalesManager", typeof(System.Boolean)),
new DataColumn("sp_IsSalesManager_YesNo", typeof(System.String)),
new DataColumn("sp_us_PK", typeof(System.Int32)),
new DataColumn("sp_us_DisplayName", typeof(System.String)),
new DataColumn("sp_IsBDC", typeof(System.Boolean)),
new DataColumn("sp_IsBDC_YesNo", typeof(System.String)),
new DataColumn("sp_SalesCompensationDefaultSetting_IsDoNotApplyPayrollDrawBalanceAdjustmentAmount", typeof(System.Boolean)),
new DataColumn("sp_SalesCompensationDefaultSetting_PayrollSalaryAmount", typeof(System.Decimal)),
new DataColumn("sp_SalesCompensationDefaultSetting_PayrollSalaryToIncludeCommissionsAmount", typeof(System.Decimal)),
new DataColumn("sp_IsService", typeof(System.Boolean)),
new DataColumn("sp_IsService_YesNo", typeof(System.String)),
new DataColumn("sp_IsFinance", typeof(System.Boolean)),
new DataColumn("sp_IsFinance_YesNo", typeof(System.String)),
new DataColumn("sp_IsParts", typeof(System.Boolean)),
new DataColumn("sp_IsParts_YesNo", typeof(System.String)),
new DataColumn("sp_IsShowOnDrawBalanceReport", typeof(System.Boolean)),
new DataColumn("sp_IsShowOnDrawBalanceReport_YesNo", typeof(System.String)),
new DataColumn("sp_SalesCompensationNote", typeof(System.String)),
new DataColumn("sp_InactiveDate", typeof(System.DateTime))};
        }

        /// <summary>
        /// Adds a broken rule to the business object's collection
        /// </summary>
        protected void AddBrokenRule(SalesPeopleViewBOFieldNames Field, string ErrorMessage)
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
        protected void AddBrokenRuleByKey(SalesPeopleViewBOFieldNames Field, string ErrorMessageKey)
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
        /// sp_PK
        /// </summary>
        [Browsable(false),
         BusinessFieldDisplayInEditor(),
         Description("sp_PK"),
         DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
        public System.Int32 sp_PK
        {
            get
            {
                return (System.Int32)this.CurrentRow["sp_PK"];
            }
            set
            {
                this.CurrentRow["sp_PK"] = value;
            }
        }

        /// <summary>
        /// sp_FirstName
        /// </summary>
        [Browsable(false),
         BusinessFieldDisplayInEditor(),
         Description("sp_FirstName"),
         DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
        public System.String sp_FirstName
        {
            get
            {
                object loValue;
                loValue = this.CurrentRow["sp_FirstName"];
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
                    this.CurrentRow["sp_FirstName"] = value;
                }
                else
                {
                    this.CurrentRow["sp_FirstName"] = DBNull.Value;
                }
            }
        }

        /// <summary>
        /// sp_LastName
        /// </summary>
        [Browsable(false),
         BusinessFieldDisplayInEditor(),
         Description("sp_LastName"),
         DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
        public System.String sp_LastName
        {
            get
            {
                object loValue;
                loValue = this.CurrentRow["sp_LastName"];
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
                    this.CurrentRow["sp_LastName"] = value;
                }
                else
                {
                    this.CurrentRow["sp_LastName"] = DBNull.Value;
                }
            }
        }

        /// <summary>
        /// sp_EmployeeNumber
        /// </summary>
        [Browsable(false),
         BusinessFieldDisplayInEditor(),
         Description("sp_EmployeeNumber"),
         DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
        public System.String sp_EmployeeNumber
        {
            get
            {
                object loValue;
                loValue = this.CurrentRow["sp_EmployeeNumber"];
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
                    this.CurrentRow["sp_EmployeeNumber"] = value;
                }
                else
                {
                    this.CurrentRow["sp_EmployeeNumber"] = DBNull.Value;
                }
            }
        }

        /// <summary>
        /// sp_loc_PK
        /// </summary>
        [Browsable(false),
         BusinessFieldDisplayInEditor(),
         Description("sp_loc_PK"),
         DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
        public System.Int32 sp_loc_PK
        {
            get
            {
                return (System.Int32)this.CurrentRow["sp_loc_PK"];
            }
            set
            {
                this.CurrentRow["sp_loc_PK"] = value;
            }
        }

        /// <summary>
        /// sp_loc_Description
        /// </summary>
        [Browsable(false),
         BusinessFieldDisplayInEditor(),
         Description("sp_loc_Description"),
         DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
        public System.String sp_loc_Description
        {
            get
            {
                return (System.String)this.CurrentRow["sp_loc_Description"];
            }
            set
            {
                this.CurrentRow["sp_loc_Description"] = value;
            }
        }

        /// <summary>
        /// sp_EmailAddress
        /// </summary>
        [Browsable(false),
         BusinessFieldDisplayInEditor(),
         Description("sp_EmailAddress"),
         DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
        public System.String sp_EmailAddress
        {
            get
            {
                object loValue;
                loValue = this.CurrentRow["sp_EmailAddress"];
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
                    this.CurrentRow["sp_EmailAddress"] = value;
                }
                else
                {
                    this.CurrentRow["sp_EmailAddress"] = DBNull.Value;
                }
            }
        }

        /// <summary>
        /// sp_CreatedBy_us_PK
        /// </summary>
        [Browsable(false),
         BusinessFieldDisplayInEditor(),
         Description("sp_CreatedBy_us_PK"),
         DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
        public System.Int32 sp_CreatedBy_us_PK
        {
            get
            {
                return (System.Int32)this.CurrentRow["sp_CreatedBy_us_PK"];
            }
            set
            {
                this.CurrentRow["sp_CreatedBy_us_PK"] = value;
            }
        }

        /// <summary>
        /// sp_CreatedBy_us_DisplayName
        /// </summary>
        [Browsable(false),
         BusinessFieldDisplayInEditor(),
         Description("sp_CreatedBy_us_DisplayName"),
         DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
        public System.String sp_CreatedBy_us_DisplayName
        {
            get
            {
                return (System.String)this.CurrentRow["sp_CreatedBy_us_DisplayName"];
            }
            set
            {
                this.CurrentRow["sp_CreatedBy_us_DisplayName"] = value;
            }
        }

        /// <summary>
        /// sp_CreatedAt
        /// </summary>
        [Browsable(false),
         BusinessFieldDisplayInEditor(),
         Description("sp_CreatedAt"),
         DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
        public System.DateTime sp_CreatedAt
        {
            get
            {
                return (System.DateTime)this.CurrentRow["sp_CreatedAt"];
            }
            set
            {
                this.CurrentRow["sp_CreatedAt"] = value;
            }
        }

        /// <summary>
        /// sp_ModifiedBy_us_PK
        /// </summary>
        [Browsable(false),
         BusinessFieldDisplayInEditor(),
         Description("sp_ModifiedBy_us_PK"),
         DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
        public System.Int32 sp_ModifiedBy_us_PK
        {
            get
            {
                return (System.Int32)this.CurrentRow["sp_ModifiedBy_us_PK"];
            }
            set
            {
                this.CurrentRow["sp_ModifiedBy_us_PK"] = value;
            }
        }

        /// <summary>
        /// sp_ModifiedAt
        /// </summary>
        [Browsable(false),
         BusinessFieldDisplayInEditor(),
         Description("sp_ModifiedAt"),
         DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
        public System.DateTime sp_ModifiedAt
        {
            get
            {
                return (System.DateTime)this.CurrentRow["sp_ModifiedAt"];
            }
            set
            {
                this.CurrentRow["sp_ModifiedAt"] = value;
            }
        }

        /// <summary>
        /// sp_ModifiedBy_us_DisplayName
        /// </summary>
        [Browsable(false),
         BusinessFieldDisplayInEditor(),
         Description("sp_ModifiedBy_us_DisplayName"),
         DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
        public System.String sp_ModifiedBy_us_DisplayName
        {
            get
            {
                return (System.String)this.CurrentRow["sp_ModifiedBy_us_DisplayName"];
            }
            set
            {
                this.CurrentRow["sp_ModifiedBy_us_DisplayName"] = value;
            }
        }

        /// <summary>
        /// sp_DisplayName
        /// </summary>
        [Browsable(false),
         BusinessFieldDisplayInEditor(),
         Description("sp_DisplayName"),
         DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
        public System.String sp_DisplayName
        {
            get
            {
                return (System.String)this.CurrentRow["sp_DisplayName"];
            }
            set
            {
                this.CurrentRow["sp_DisplayName"] = value;
            }
        }

        /// <summary>
        /// sp_loc_MinimumHourlyWage
        /// </summary>
        [Browsable(false),
         BusinessFieldDisplayInEditor(),
         Description("sp_loc_MinimumHourlyWage"),
         DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
        public System.Decimal sp_loc_MinimumHourlyWage
        {
            get
            {
                return (System.Decimal)this.CurrentRow["sp_loc_MinimumHourlyWage"];
            }
            set
            {
                this.CurrentRow["sp_loc_MinimumHourlyWage"] = value;
            }
        }

        /// <summary>
        /// sp_IsSalesManager
        /// </summary>
        [Browsable(false),
         BusinessFieldDisplayInEditor(),
         Description("sp_IsSalesManager"),
         DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
        public System.Boolean sp_IsSalesManager
        {
            get
            {
                return (System.Boolean)this.CurrentRow["sp_IsSalesManager"];
            }
            set
            {
                this.CurrentRow["sp_IsSalesManager"] = value;
            }
        }

        /// <summary>
        /// sp_IsSalesManager_YesNo
        /// </summary>
        [Browsable(false),
         BusinessFieldDisplayInEditor(),
         Description("sp_IsSalesManager_YesNo"),
         DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
        public System.String sp_IsSalesManager_YesNo
        {
            get
            {
                return (System.String)this.CurrentRow["sp_IsSalesManager_YesNo"];
            }
            set
            {
                this.CurrentRow["sp_IsSalesManager_YesNo"] = value;
            }
        }

        /// <summary>
        /// sp_us_PK
        /// </summary>
        [Browsable(false),
         BusinessFieldDisplayInEditor(),
         Description("sp_us_PK"),
         DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
        public System.Int32 sp_us_PK
        {
            get
            {
                return (System.Int32)this.CurrentRow["sp_us_PK"];
            }
            set
            {
                this.CurrentRow["sp_us_PK"] = value;
            }
        }

        /// <summary>
        /// sp_us_DisplayName
        /// </summary>
        [Browsable(false),
         BusinessFieldDisplayInEditor(),
         Description("sp_us_DisplayName"),
         DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
        public System.String sp_us_DisplayName
        {
            get
            {
                object loValue;
                loValue = this.CurrentRow["sp_us_DisplayName"];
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
                    this.CurrentRow["sp_us_DisplayName"] = value;
                }
                else
                {
                    this.CurrentRow["sp_us_DisplayName"] = DBNull.Value;
                }
            }
        }

        /// <summary>
        /// sp_IsBDC
        /// </summary>
        [Browsable(false),
         BusinessFieldDisplayInEditor(),
         Description("sp_IsBDC"),
         DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
        public System.Boolean sp_IsBDC
        {
            get
            {
                return (System.Boolean)this.CurrentRow["sp_IsBDC"];
            }
            set
            {
                this.CurrentRow["sp_IsBDC"] = value;
            }
        }

        /// <summary>
        /// sp_IsBDC_YesNo
        /// </summary>
        [Browsable(false),
         BusinessFieldDisplayInEditor(),
         Description("sp_IsBDC_YesNo"),
         DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
        public System.String sp_IsBDC_YesNo
        {
            get
            {
                return (System.String)this.CurrentRow["sp_IsBDC_YesNo"];
            }
            set
            {
                this.CurrentRow["sp_IsBDC_YesNo"] = value;
            }
        }

        /// <summary>
        /// sp_SalesCompensationDefaultSetting_IsDoNotApplyPayrollDrawBalanceAdjustmentAmount
        /// </summary>
        [Browsable(false),
         BusinessFieldDisplayInEditor(),
         Description("sp_SalesCompensationDefaultSetting_IsDoNotApplyPayrollDrawBalanceAdjustmentAmount"),
         DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
        public System.Boolean sp_SalesCompensationDefaultSetting_IsDoNotApplyPayrollDrawBalanceAdjustmentAmount
        {
            get
            {
                return (System.Boolean)this.CurrentRow["sp_SalesCompensationDefaultSetting_IsDoNotApplyPayrollDrawBalanceAdjustmentAmount"];
            }
            set
            {
                this.CurrentRow["sp_SalesCompensationDefaultSetting_IsDoNotApplyPayrollDrawBalanceAdjustmentAmount"] = value;
            }
        }

        /// <summary>
        /// sp_SalesCompensationDefaultSetting_PayrollSalaryAmount
        /// </summary>
        [Browsable(false),
         BusinessFieldDisplayInEditor(),
         Description("sp_SalesCompensationDefaultSetting_PayrollSalaryAmount"),
         DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
        public System.Decimal sp_SalesCompensationDefaultSetting_PayrollSalaryAmount
        {
            get
            {
                return (System.Decimal)this.CurrentRow["sp_SalesCompensationDefaultSetting_PayrollSalaryAmount"];
            }
            set
            {
                this.CurrentRow["sp_SalesCompensationDefaultSetting_PayrollSalaryAmount"] = value;
            }
        }

        /// <summary>
        /// sp_SalesCompensationDefaultSetting_PayrollSalaryToIncludeCommissionsAmount
        /// </summary>
        [Browsable(false),
         BusinessFieldDisplayInEditor(),
         Description("sp_SalesCompensationDefaultSetting_PayrollSalaryToIncludeCommissionsAmount"),
         DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
        public System.Decimal sp_SalesCompensationDefaultSetting_PayrollSalaryToIncludeCommissionsAmount
        {
            get
            {
                return (System.Decimal)this.CurrentRow["sp_SalesCompensationDefaultSetting_PayrollSalaryToIncludeCommissionsAmount"];
            }
            set
            {
                this.CurrentRow["sp_SalesCompensationDefaultSetting_PayrollSalaryToIncludeCommissionsAmount"] = value;
            }
        }

        /// <summary>
        /// sp_IsService
        /// </summary>
        [Browsable(false),
         BusinessFieldDisplayInEditor(),
         Description("sp_IsService"),
         DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
        public System.Boolean sp_IsService
        {
            get
            {
                return (System.Boolean)this.CurrentRow["sp_IsService"];
            }
            set
            {
                this.CurrentRow["sp_IsService"] = value;
            }
        }

        /// <summary>
        /// sp_IsService_YesNo
        /// </summary>
        [Browsable(false),
         BusinessFieldDisplayInEditor(),
         Description("sp_IsService_YesNo"),
         DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
        public System.String sp_IsService_YesNo
        {
            get
            {
                return (System.String)this.CurrentRow["sp_IsService_YesNo"];
            }
            set
            {
                this.CurrentRow["sp_IsService_YesNo"] = value;
            }
        }

        /// <summary>
        /// sp_IsFinance
        /// </summary>
        [Browsable(false),
         BusinessFieldDisplayInEditor(),
         Description("sp_IsFinance"),
         DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
        public System.Boolean sp_IsFinance
        {
            get
            {
                return (System.Boolean)this.CurrentRow["sp_IsFinance"];
            }
            set
            {
                this.CurrentRow["sp_IsFinance"] = value;
            }
        }

        /// <summary>
        /// sp_IsFinance_YesNo
        /// </summary>
        [Browsable(false),
         BusinessFieldDisplayInEditor(),
         Description("sp_IsFinance_YesNo"),
         DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
        public System.String sp_IsFinance_YesNo
        {
            get
            {
                return (System.String)this.CurrentRow["sp_IsFinance_YesNo"];
            }
            set
            {
                this.CurrentRow["sp_IsFinance_YesNo"] = value;
            }
        }

        /// <summary>
        /// sp_IsParts
        /// </summary>
        [Browsable(false),
         BusinessFieldDisplayInEditor(),
         Description("sp_IsParts"),
         DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
        public System.Boolean sp_IsParts
        {
            get
            {
                return (System.Boolean)this.CurrentRow["sp_IsParts"];
            }
            set
            {
                this.CurrentRow["sp_IsParts"] = value;
            }
        }

        /// <summary>
        /// sp_IsParts_YesNo
        /// </summary>
        [Browsable(false),
         BusinessFieldDisplayInEditor(),
         Description("sp_IsParts_YesNo"),
         DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
        public System.String sp_IsParts_YesNo
        {
            get
            {
                return (System.String)this.CurrentRow["sp_IsParts_YesNo"];
            }
            set
            {
                this.CurrentRow["sp_IsParts_YesNo"] = value;
            }
        }

        /// <summary>
        /// sp_IsShowOnDrawBalanceReport
        /// </summary>
        [Browsable(false),
         BusinessFieldDisplayInEditor(),
         Description("sp_IsShowOnDrawBalanceReport"),
         DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
        public System.Boolean sp_IsShowOnDrawBalanceReport
        {
            get
            {
                return (System.Boolean)this.CurrentRow["sp_IsShowOnDrawBalanceReport"];
            }
            set
            {
                this.CurrentRow["sp_IsShowOnDrawBalanceReport"] = value;
            }
        }

        /// <summary>
        /// sp_IsShowOnDrawBalanceReport_YesNo
        /// </summary>
        [Browsable(false),
         BusinessFieldDisplayInEditor(),
         Description("sp_IsShowOnDrawBalanceReport_YesNo"),
         DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
        public System.String sp_IsShowOnDrawBalanceReport_YesNo
        {
            get
            {
                return (System.String)this.CurrentRow["sp_IsShowOnDrawBalanceReport_YesNo"];
            }
            set
            {
                this.CurrentRow["sp_IsShowOnDrawBalanceReport_YesNo"] = value;
            }
        }

        /// <summary>
        /// sp_SalesCompensationNote
        /// </summary>
        [Browsable(false),
         BusinessFieldDisplayInEditor(),
         Description("sp_SalesCompensationNote"),
         DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
        public System.String sp_SalesCompensationNote
        {
            get
            {
                object loValue;
                loValue = this.CurrentRow["sp_SalesCompensationNote"];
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
                    this.CurrentRow["sp_SalesCompensationNote"] = value;
                }
                else
                {
                    this.CurrentRow["sp_SalesCompensationNote"] = DBNull.Value;
                }
            }
        }

        /// <summary>
        /// sp_InactiveDate
        /// </summary>
        [Browsable(false),
         BusinessFieldDisplayInEditor(),
         Description("sp_InactiveDate"),
         DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
        public System.DateTime sp_InactiveDate
        {
            get
            {
                object loValue;
                loValue = this.CurrentRow["sp_InactiveDate"];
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
                    this.CurrentRow["sp_InactiveDate"] = value;
                }
                else
                {
                    this.CurrentRow["sp_InactiveDate"] = DBNull.Value;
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
        public enum SalesPeopleViewBOFieldNames
        {
            sp_PK,
            sp_FirstName,
            sp_LastName,
            sp_EmployeeNumber,
            sp_loc_PK,
            sp_loc_Description,
            sp_EmailAddress,
            sp_CreatedBy_us_PK,
            sp_CreatedBy_us_DisplayName,
            sp_CreatedAt,
            sp_ModifiedBy_us_PK,
            sp_ModifiedAt,
            sp_ModifiedBy_us_DisplayName,
            sp_DisplayName,
            sp_loc_MinimumHourlyWage,
            sp_IsSalesManager,
            sp_IsSalesManager_YesNo,
            sp_us_PK,
            sp_us_DisplayName,
            sp_IsBDC,
            sp_IsBDC_YesNo,
            sp_SalesCompensationDefaultSetting_IsDoNotApplyPayrollDrawBalanceAdjustmentAmount,
            sp_SalesCompensationDefaultSetting_PayrollSalaryAmount,
            sp_SalesCompensationDefaultSetting_PayrollSalaryToIncludeCommissionsAmount,
            sp_IsService,
            sp_IsService_YesNo,
            sp_IsFinance,
            sp_IsFinance_YesNo,
            sp_IsParts,
            sp_IsParts_YesNo,
            sp_IsShowOnDrawBalanceReport,
            sp_IsShowOnDrawBalanceReport_YesNo,
            sp_SalesCompensationNote,
            sp_InactiveDate,
            CUSTOM_FIELD
        }

        /// <summary>
        /// Gets the System.Type of the enumeration that contains the field names for the business object.
        /// </summary>
        public override System.Type GetFieldEnumType()
        {
            return typeof(SalesPeopleViewBOFieldNames);
        }

        /// <summary>
        /// Creates a new CheckFieldSecurityEventArgs object that can be used with this business object type.
        /// </summary>
        protected override CheckFieldSecurityEventArgsBase CreateNewFieldSecurityEventArgs(System.Enum Field, string CustomField, string PermissionKey, PermissionInfo Perm)
        {
            return new CheckFieldSecurityEventArgs<SalesPeopleViewBOFieldNames>(Field, CustomField, PermissionKey, Perm);
        }

        /// <summary>
        /// Describes a method that will handle the CheckFieldScurity event.
        /// </summary>
        public delegate void CheckFieldSecurityEventHandler(object sender, CheckFieldSecurityEventArgs<SalesPeopleViewBOFieldNames> e);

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
                this.CheckFieldSecurity(this, (CheckFieldSecurityEventArgs<SalesPeopleViewBOFieldNames>)e);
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
        /// Initializes the static members of the SalesPeopleViewBO class.
        /// </summary>
        static SalesPeopleViewBO()
        {
            //-- Create the new shared dictionary and populate it with an 
            //   instance of each property descriptor
            _PropertyDescriptors = new PropertyDescriptorDictionary(39);
            _PropertyDescriptors.Add("sp_PK", new FieldDescriptor(SalesPeopleViewBOFieldNames.sp_PK, typeof(System.Int32)));
            _PropertyDescriptors.Add("sp_FirstName", new FieldDescriptor(SalesPeopleViewBOFieldNames.sp_FirstName, typeof(System.String)));
            _PropertyDescriptors.Add("sp_LastName", new FieldDescriptor(SalesPeopleViewBOFieldNames.sp_LastName, typeof(System.String)));
            _PropertyDescriptors.Add("sp_EmployeeNumber", new FieldDescriptor(SalesPeopleViewBOFieldNames.sp_EmployeeNumber, typeof(System.String)));
            _PropertyDescriptors.Add("sp_loc_PK", new FieldDescriptor(SalesPeopleViewBOFieldNames.sp_loc_PK, typeof(System.Int32)));
            _PropertyDescriptors.Add("sp_loc_Description", new FieldDescriptor(SalesPeopleViewBOFieldNames.sp_loc_Description, typeof(System.String)));
            _PropertyDescriptors.Add("sp_EmailAddress", new FieldDescriptor(SalesPeopleViewBOFieldNames.sp_EmailAddress, typeof(System.String)));
            _PropertyDescriptors.Add("sp_CreatedBy_us_PK", new FieldDescriptor(SalesPeopleViewBOFieldNames.sp_CreatedBy_us_PK, typeof(System.Int32)));
            _PropertyDescriptors.Add("sp_CreatedBy_us_DisplayName", new FieldDescriptor(SalesPeopleViewBOFieldNames.sp_CreatedBy_us_DisplayName, typeof(System.String)));
            _PropertyDescriptors.Add("sp_CreatedAt", new FieldDescriptor(SalesPeopleViewBOFieldNames.sp_CreatedAt, typeof(System.DateTime)));
            _PropertyDescriptors.Add("sp_ModifiedBy_us_PK", new FieldDescriptor(SalesPeopleViewBOFieldNames.sp_ModifiedBy_us_PK, typeof(System.Int32)));
            _PropertyDescriptors.Add("sp_ModifiedAt", new FieldDescriptor(SalesPeopleViewBOFieldNames.sp_ModifiedAt, typeof(System.DateTime)));
            _PropertyDescriptors.Add("sp_ModifiedBy_us_DisplayName", new FieldDescriptor(SalesPeopleViewBOFieldNames.sp_ModifiedBy_us_DisplayName, typeof(System.String)));
            _PropertyDescriptors.Add("sp_DisplayName", new FieldDescriptor(SalesPeopleViewBOFieldNames.sp_DisplayName, typeof(System.String)));
            _PropertyDescriptors.Add("sp_loc_MinimumHourlyWage", new FieldDescriptor(SalesPeopleViewBOFieldNames.sp_loc_MinimumHourlyWage, typeof(System.Decimal)));
            _PropertyDescriptors.Add("sp_IsSalesManager", new FieldDescriptor(SalesPeopleViewBOFieldNames.sp_IsSalesManager, typeof(System.Boolean)));
            _PropertyDescriptors.Add("sp_IsSalesManager_YesNo", new FieldDescriptor(SalesPeopleViewBOFieldNames.sp_IsSalesManager_YesNo, typeof(System.String)));
            _PropertyDescriptors.Add("sp_us_PK", new FieldDescriptor(SalesPeopleViewBOFieldNames.sp_us_PK, typeof(System.Int32)));
            _PropertyDescriptors.Add("sp_us_DisplayName", new FieldDescriptor(SalesPeopleViewBOFieldNames.sp_us_DisplayName, typeof(System.String)));
            _PropertyDescriptors.Add("sp_IsBDC", new FieldDescriptor(SalesPeopleViewBOFieldNames.sp_IsBDC, typeof(System.Boolean)));
            _PropertyDescriptors.Add("sp_IsBDC_YesNo", new FieldDescriptor(SalesPeopleViewBOFieldNames.sp_IsBDC_YesNo, typeof(System.String)));
            _PropertyDescriptors.Add("sp_SalesCompensationDefaultSetting_IsDoNotApplyPayrollDrawBalanceAdjustmentAmount", new FieldDescriptor(SalesPeopleViewBOFieldNames.sp_SalesCompensationDefaultSetting_IsDoNotApplyPayrollDrawBalanceAdjustmentAmount, typeof(System.Boolean)));
            _PropertyDescriptors.Add("sp_SalesCompensationDefaultSetting_PayrollSalaryAmount", new FieldDescriptor(SalesPeopleViewBOFieldNames.sp_SalesCompensationDefaultSetting_PayrollSalaryAmount, typeof(System.Decimal)));
            _PropertyDescriptors.Add("sp_SalesCompensationDefaultSetting_PayrollSalaryToIncludeCommissionsAmount", new FieldDescriptor(SalesPeopleViewBOFieldNames.sp_SalesCompensationDefaultSetting_PayrollSalaryToIncludeCommissionsAmount, typeof(System.Decimal)));
            _PropertyDescriptors.Add("sp_IsService", new FieldDescriptor(SalesPeopleViewBOFieldNames.sp_IsService, typeof(System.Boolean)));
            _PropertyDescriptors.Add("sp_IsService_YesNo", new FieldDescriptor(SalesPeopleViewBOFieldNames.sp_IsService_YesNo, typeof(System.String)));
            _PropertyDescriptors.Add("sp_IsFinance", new FieldDescriptor(SalesPeopleViewBOFieldNames.sp_IsFinance, typeof(System.Boolean)));
            _PropertyDescriptors.Add("sp_IsFinance_YesNo", new FieldDescriptor(SalesPeopleViewBOFieldNames.sp_IsFinance_YesNo, typeof(System.String)));
            _PropertyDescriptors.Add("sp_IsParts", new FieldDescriptor(SalesPeopleViewBOFieldNames.sp_IsParts, typeof(System.Boolean)));
            _PropertyDescriptors.Add("sp_IsParts_YesNo", new FieldDescriptor(SalesPeopleViewBOFieldNames.sp_IsParts_YesNo, typeof(System.String)));
            _PropertyDescriptors.Add("sp_IsShowOnDrawBalanceReport", new FieldDescriptor(SalesPeopleViewBOFieldNames.sp_IsShowOnDrawBalanceReport, typeof(System.Boolean)));
            _PropertyDescriptors.Add("sp_IsShowOnDrawBalanceReport_YesNo", new FieldDescriptor(SalesPeopleViewBOFieldNames.sp_IsShowOnDrawBalanceReport_YesNo, typeof(System.String)));
            _PropertyDescriptors.Add("sp_SalesCompensationNote", new FieldDescriptor(SalesPeopleViewBOFieldNames.sp_SalesCompensationNote, typeof(System.String)));
            _PropertyDescriptors.Add("sp_InactiveDate", new FieldDescriptor(SalesPeopleViewBOFieldNames.sp_InactiveDate, typeof(System.DateTime)));

            _AllFieldsList = new List<string>(34);
            _AllFieldsList.Add("sp_PK");
            _AllFieldsList.Add("sp_FirstName");
            _AllFieldsList.Add("sp_LastName");
            _AllFieldsList.Add("sp_EmployeeNumber");
            _AllFieldsList.Add("sp_loc_PK");
            _AllFieldsList.Add("sp_loc_Description");
            _AllFieldsList.Add("sp_EmailAddress");
            _AllFieldsList.Add("sp_CreatedBy_us_PK");
            _AllFieldsList.Add("sp_CreatedBy_us_DisplayName");
            _AllFieldsList.Add("sp_CreatedAt");
            _AllFieldsList.Add("sp_ModifiedBy_us_PK");
            _AllFieldsList.Add("sp_ModifiedAt");
            _AllFieldsList.Add("sp_ModifiedBy_us_DisplayName");
            _AllFieldsList.Add("sp_DisplayName");
            _AllFieldsList.Add("sp_loc_MinimumHourlyWage");
            _AllFieldsList.Add("sp_IsSalesManager");
            _AllFieldsList.Add("sp_IsSalesManager_YesNo");
            _AllFieldsList.Add("sp_us_PK");
            _AllFieldsList.Add("sp_us_DisplayName");
            _AllFieldsList.Add("sp_IsBDC");
            _AllFieldsList.Add("sp_IsBDC_YesNo");
            _AllFieldsList.Add("sp_SalesCompensationDefaultSetting_IsDoNotApplyPayrollDrawBalanceAdjustmentAmount");
            _AllFieldsList.Add("sp_SalesCompensationDefaultSetting_PayrollSalaryAmount");
            _AllFieldsList.Add("sp_SalesCompensationDefaultSetting_PayrollSalaryToIncludeCommissionsAmount");
            _AllFieldsList.Add("sp_IsService");
            _AllFieldsList.Add("sp_IsService_YesNo");
            _AllFieldsList.Add("sp_IsFinance");
            _AllFieldsList.Add("sp_IsFinance_YesNo");
            _AllFieldsList.Add("sp_IsParts");
            _AllFieldsList.Add("sp_IsParts_YesNo");
            _AllFieldsList.Add("sp_IsShowOnDrawBalanceReport");
            _AllFieldsList.Add("sp_IsShowOnDrawBalanceReport_YesNo");
            _AllFieldsList.Add("sp_SalesCompensationNote");
            _AllFieldsList.Add("sp_InactiveDate");

            _FieldDbTypes = new Dictionary<string, DbType>(34);
            _FieldDbTypes.Add("sp_PK", DbType.Int32);
            _FieldDbTypes.Add("sp_FirstName", DbType.String);
            _FieldDbTypes.Add("sp_LastName", DbType.String);
            _FieldDbTypes.Add("sp_EmployeeNumber", DbType.String);
            _FieldDbTypes.Add("sp_loc_PK", DbType.Int32);
            _FieldDbTypes.Add("sp_loc_Description", DbType.String);
            _FieldDbTypes.Add("sp_EmailAddress", DbType.String);
            _FieldDbTypes.Add("sp_CreatedBy_us_PK", DbType.Int32);
            _FieldDbTypes.Add("sp_CreatedBy_us_DisplayName", DbType.String);
            _FieldDbTypes.Add("sp_CreatedAt", DbType.DateTime);
            _FieldDbTypes.Add("sp_ModifiedBy_us_PK", DbType.Int32);
            _FieldDbTypes.Add("sp_ModifiedAt", DbType.DateTime);
            _FieldDbTypes.Add("sp_ModifiedBy_us_DisplayName", DbType.String);
            _FieldDbTypes.Add("sp_DisplayName", DbType.String);
            _FieldDbTypes.Add("sp_loc_MinimumHourlyWage", DbType.Currency);
            _FieldDbTypes.Add("sp_IsSalesManager", DbType.Boolean);
            _FieldDbTypes.Add("sp_IsSalesManager_YesNo", DbType.AnsiString);
            _FieldDbTypes.Add("sp_us_PK", DbType.Int32);
            _FieldDbTypes.Add("sp_us_DisplayName", DbType.String);
            _FieldDbTypes.Add("sp_IsBDC", DbType.Boolean);
            _FieldDbTypes.Add("sp_IsBDC_YesNo", DbType.AnsiString);
            _FieldDbTypes.Add("sp_SalesCompensationDefaultSetting_IsDoNotApplyPayrollDrawBalanceAdjustmentAmount", DbType.Boolean);
            _FieldDbTypes.Add("sp_SalesCompensationDefaultSetting_PayrollSalaryAmount", DbType.Currency);
            _FieldDbTypes.Add("sp_SalesCompensationDefaultSetting_PayrollSalaryToIncludeCommissionsAmount", DbType.Currency);
            _FieldDbTypes.Add("sp_IsService", DbType.Boolean);
            _FieldDbTypes.Add("sp_IsService_YesNo", DbType.AnsiString);
            _FieldDbTypes.Add("sp_IsFinance", DbType.Boolean);
            _FieldDbTypes.Add("sp_IsFinance_YesNo", DbType.AnsiString);
            _FieldDbTypes.Add("sp_IsParts", DbType.Boolean);
            _FieldDbTypes.Add("sp_IsParts_YesNo", DbType.AnsiString);
            _FieldDbTypes.Add("sp_IsShowOnDrawBalanceReport", DbType.Boolean);
            _FieldDbTypes.Add("sp_IsShowOnDrawBalanceReport_YesNo", DbType.AnsiString);
            _FieldDbTypes.Add("sp_SalesCompensationNote", DbType.String);
            _FieldDbTypes.Add("sp_InactiveDate", DbType.DateTime);

            _FieldEnums = new BusinessLayerFieldEnumDictionary(35);
            _FieldEnums.Add("sp_PK", SalesPeopleViewBOFieldNames.sp_PK);
            _FieldEnums.Add("sp_FirstName", SalesPeopleViewBOFieldNames.sp_FirstName);
            _FieldEnums.Add("sp_LastName", SalesPeopleViewBOFieldNames.sp_LastName);
            _FieldEnums.Add("sp_EmployeeNumber", SalesPeopleViewBOFieldNames.sp_EmployeeNumber);
            _FieldEnums.Add("sp_loc_PK", SalesPeopleViewBOFieldNames.sp_loc_PK);
            _FieldEnums.Add("sp_loc_Description", SalesPeopleViewBOFieldNames.sp_loc_Description);
            _FieldEnums.Add("sp_EmailAddress", SalesPeopleViewBOFieldNames.sp_EmailAddress);
            _FieldEnums.Add("sp_CreatedBy_us_PK", SalesPeopleViewBOFieldNames.sp_CreatedBy_us_PK);
            _FieldEnums.Add("sp_CreatedBy_us_DisplayName", SalesPeopleViewBOFieldNames.sp_CreatedBy_us_DisplayName);
            _FieldEnums.Add("sp_CreatedAt", SalesPeopleViewBOFieldNames.sp_CreatedAt);
            _FieldEnums.Add("sp_ModifiedBy_us_PK", SalesPeopleViewBOFieldNames.sp_ModifiedBy_us_PK);
            _FieldEnums.Add("sp_ModifiedAt", SalesPeopleViewBOFieldNames.sp_ModifiedAt);
            _FieldEnums.Add("sp_ModifiedBy_us_DisplayName", SalesPeopleViewBOFieldNames.sp_ModifiedBy_us_DisplayName);
            _FieldEnums.Add("sp_DisplayName", SalesPeopleViewBOFieldNames.sp_DisplayName);
            _FieldEnums.Add("sp_loc_MinimumHourlyWage", SalesPeopleViewBOFieldNames.sp_loc_MinimumHourlyWage);
            _FieldEnums.Add("sp_IsSalesManager", SalesPeopleViewBOFieldNames.sp_IsSalesManager);
            _FieldEnums.Add("sp_IsSalesManager_YesNo", SalesPeopleViewBOFieldNames.sp_IsSalesManager_YesNo);
            _FieldEnums.Add("sp_us_PK", SalesPeopleViewBOFieldNames.sp_us_PK);
            _FieldEnums.Add("sp_us_DisplayName", SalesPeopleViewBOFieldNames.sp_us_DisplayName);
            _FieldEnums.Add("sp_IsBDC", SalesPeopleViewBOFieldNames.sp_IsBDC);
            _FieldEnums.Add("sp_IsBDC_YesNo", SalesPeopleViewBOFieldNames.sp_IsBDC_YesNo);
            _FieldEnums.Add("sp_SalesCompensationDefaultSetting_IsDoNotApplyPayrollDrawBalanceAdjustmentAmount", SalesPeopleViewBOFieldNames.sp_SalesCompensationDefaultSetting_IsDoNotApplyPayrollDrawBalanceAdjustmentAmount);
            _FieldEnums.Add("sp_SalesCompensationDefaultSetting_PayrollSalaryAmount", SalesPeopleViewBOFieldNames.sp_SalesCompensationDefaultSetting_PayrollSalaryAmount);
            _FieldEnums.Add("sp_SalesCompensationDefaultSetting_PayrollSalaryToIncludeCommissionsAmount", SalesPeopleViewBOFieldNames.sp_SalesCompensationDefaultSetting_PayrollSalaryToIncludeCommissionsAmount);
            _FieldEnums.Add("sp_IsService", SalesPeopleViewBOFieldNames.sp_IsService);
            _FieldEnums.Add("sp_IsService_YesNo", SalesPeopleViewBOFieldNames.sp_IsService_YesNo);
            _FieldEnums.Add("sp_IsFinance", SalesPeopleViewBOFieldNames.sp_IsFinance);
            _FieldEnums.Add("sp_IsFinance_YesNo", SalesPeopleViewBOFieldNames.sp_IsFinance_YesNo);
            _FieldEnums.Add("sp_IsParts", SalesPeopleViewBOFieldNames.sp_IsParts);
            _FieldEnums.Add("sp_IsParts_YesNo", SalesPeopleViewBOFieldNames.sp_IsParts_YesNo);
            _FieldEnums.Add("sp_IsShowOnDrawBalanceReport", SalesPeopleViewBOFieldNames.sp_IsShowOnDrawBalanceReport);
            _FieldEnums.Add("sp_IsShowOnDrawBalanceReport_YesNo", SalesPeopleViewBOFieldNames.sp_IsShowOnDrawBalanceReport_YesNo);
            _FieldEnums.Add("sp_SalesCompensationNote", SalesPeopleViewBOFieldNames.sp_SalesCompensationNote);
            _FieldEnums.Add("sp_InactiveDate", SalesPeopleViewBOFieldNames.sp_InactiveDate);
            _FieldEnums.Add("CUSTOM_FIELD", SalesPeopleViewBOFieldNames.CUSTOM_FIELD);

            _FieldLengths = new Dictionary<string, int>(34);
            _FieldLengths.Add("sp_PK", 0);
            _FieldLengths.Add("sp_FirstName", 50);
            _FieldLengths.Add("sp_LastName", 50);
            _FieldLengths.Add("sp_EmployeeNumber", 50);
            _FieldLengths.Add("sp_loc_PK", 0);
            _FieldLengths.Add("sp_loc_Description", 50);
            _FieldLengths.Add("sp_EmailAddress", 50);
            _FieldLengths.Add("sp_CreatedBy_us_PK", 0);
            _FieldLengths.Add("sp_CreatedBy_us_DisplayName", 101);
            _FieldLengths.Add("sp_CreatedAt", 0);
            _FieldLengths.Add("sp_ModifiedBy_us_PK", 0);
            _FieldLengths.Add("sp_ModifiedAt", 0);
            _FieldLengths.Add("sp_ModifiedBy_us_DisplayName", 101);
            _FieldLengths.Add("sp_DisplayName", 102);
            _FieldLengths.Add("sp_loc_MinimumHourlyWage", 0);
            _FieldLengths.Add("sp_IsSalesManager", 0);
            _FieldLengths.Add("sp_IsSalesManager_YesNo", 3);
            _FieldLengths.Add("sp_us_PK", 0);
            _FieldLengths.Add("sp_us_DisplayName", 101);
            _FieldLengths.Add("sp_IsBDC", 0);
            _FieldLengths.Add("sp_IsBDC_YesNo", 3);
            _FieldLengths.Add("sp_SalesCompensationDefaultSetting_IsDoNotApplyPayrollDrawBalanceAdjustmentAmount", 0);
            _FieldLengths.Add("sp_SalesCompensationDefaultSetting_PayrollSalaryAmount", 0);
            _FieldLengths.Add("sp_SalesCompensationDefaultSetting_PayrollSalaryToIncludeCommissionsAmount", 0);
            _FieldLengths.Add("sp_IsService", 0);
            _FieldLengths.Add("sp_IsService_YesNo", 3);
            _FieldLengths.Add("sp_IsFinance", 0);
            _FieldLengths.Add("sp_IsFinance_YesNo", 3);
            _FieldLengths.Add("sp_IsParts", 0);
            _FieldLengths.Add("sp_IsParts_YesNo", 3);
            _FieldLengths.Add("sp_IsShowOnDrawBalanceReport", 0);
            _FieldLengths.Add("sp_IsShowOnDrawBalanceReport_YesNo", 3);
            _FieldLengths.Add("sp_SalesCompensationNote", -1);
            _FieldLengths.Add("sp_InactiveDate", 0);

            _FieldNativeDbTypes = new Dictionary<string, int>(34);
            _FieldNativeDbTypes.Add("sp_PK", (int)System.Data.SqlDbType.Int);
            _FieldNativeDbTypes.Add("sp_FirstName", (int)System.Data.SqlDbType.NVarChar);
            _FieldNativeDbTypes.Add("sp_LastName", (int)System.Data.SqlDbType.NVarChar);
            _FieldNativeDbTypes.Add("sp_EmployeeNumber", (int)System.Data.SqlDbType.NVarChar);
            _FieldNativeDbTypes.Add("sp_loc_PK", (int)System.Data.SqlDbType.Int);
            _FieldNativeDbTypes.Add("sp_loc_Description", (int)System.Data.SqlDbType.NVarChar);
            _FieldNativeDbTypes.Add("sp_EmailAddress", (int)System.Data.SqlDbType.NVarChar);
            _FieldNativeDbTypes.Add("sp_CreatedBy_us_PK", (int)System.Data.SqlDbType.Int);
            _FieldNativeDbTypes.Add("sp_CreatedBy_us_DisplayName", (int)System.Data.SqlDbType.NVarChar);
            _FieldNativeDbTypes.Add("sp_CreatedAt", (int)System.Data.SqlDbType.DateTime);
            _FieldNativeDbTypes.Add("sp_ModifiedBy_us_PK", (int)System.Data.SqlDbType.Int);
            _FieldNativeDbTypes.Add("sp_ModifiedAt", (int)System.Data.SqlDbType.DateTime);
            _FieldNativeDbTypes.Add("sp_ModifiedBy_us_DisplayName", (int)System.Data.SqlDbType.NVarChar);
            _FieldNativeDbTypes.Add("sp_DisplayName", (int)System.Data.SqlDbType.NVarChar);
            _FieldNativeDbTypes.Add("sp_loc_MinimumHourlyWage", (int)System.Data.SqlDbType.Money);
            _FieldNativeDbTypes.Add("sp_IsSalesManager", (int)System.Data.SqlDbType.Bit);
            _FieldNativeDbTypes.Add("sp_IsSalesManager_YesNo", (int)System.Data.SqlDbType.VarChar);
            _FieldNativeDbTypes.Add("sp_us_PK", (int)System.Data.SqlDbType.Int);
            _FieldNativeDbTypes.Add("sp_us_DisplayName", (int)System.Data.SqlDbType.NVarChar);
            _FieldNativeDbTypes.Add("sp_IsBDC", (int)System.Data.SqlDbType.Bit);
            _FieldNativeDbTypes.Add("sp_IsBDC_YesNo", (int)System.Data.SqlDbType.VarChar);
            _FieldNativeDbTypes.Add("sp_SalesCompensationDefaultSetting_IsDoNotApplyPayrollDrawBalanceAdjustmentAmount", (int)System.Data.SqlDbType.Bit);
            _FieldNativeDbTypes.Add("sp_SalesCompensationDefaultSetting_PayrollSalaryAmount", (int)System.Data.SqlDbType.Money);
            _FieldNativeDbTypes.Add("sp_SalesCompensationDefaultSetting_PayrollSalaryToIncludeCommissionsAmount", (int)System.Data.SqlDbType.Money);
            _FieldNativeDbTypes.Add("sp_IsService", (int)System.Data.SqlDbType.Bit);
            _FieldNativeDbTypes.Add("sp_IsService_YesNo", (int)System.Data.SqlDbType.VarChar);
            _FieldNativeDbTypes.Add("sp_IsFinance", (int)System.Data.SqlDbType.Bit);
            _FieldNativeDbTypes.Add("sp_IsFinance_YesNo", (int)System.Data.SqlDbType.VarChar);
            _FieldNativeDbTypes.Add("sp_IsParts", (int)System.Data.SqlDbType.Bit);
            _FieldNativeDbTypes.Add("sp_IsParts_YesNo", (int)System.Data.SqlDbType.VarChar);
            _FieldNativeDbTypes.Add("sp_IsShowOnDrawBalanceReport", (int)System.Data.SqlDbType.Bit);
            _FieldNativeDbTypes.Add("sp_IsShowOnDrawBalanceReport_YesNo", (int)System.Data.SqlDbType.VarChar);
            _FieldNativeDbTypes.Add("sp_SalesCompensationNote", (int)System.Data.SqlDbType.NVarChar);
            _FieldNativeDbTypes.Add("sp_InactiveDate", (int)System.Data.SqlDbType.DateTime);

            _FieldPermissionKeys = new Dictionary<string, string>(34);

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
        /// A PropertyDescriptor class used to Get and Set the value of fields within the SalesPeopleViewBO business object.
        /// </summary>
        private class FieldDescriptor :
        MicroFour.StrataFrame.Business.FieldPropertyDescriptor<SalesPeopleViewBOFieldNames>
        {
            public FieldDescriptor(SalesPeopleViewBOFieldNames field, Type fieldType) :
                base(field, fieldType) { }
            private static Type _ComponentType = typeof(SalesPeopleViewBO);
            public override object GetValue(object component)
            {
                switch (this.Field)
                {
                    case SalesPeopleViewBOFieldNames.sp_PK:
                        return ((SalesPeopleViewBO)component).sp_PK;
                    case SalesPeopleViewBOFieldNames.sp_FirstName:
                        return ((SalesPeopleViewBO)component).sp_FirstName;
                    case SalesPeopleViewBOFieldNames.sp_LastName:
                        return ((SalesPeopleViewBO)component).sp_LastName;
                    case SalesPeopleViewBOFieldNames.sp_EmployeeNumber:
                        return ((SalesPeopleViewBO)component).sp_EmployeeNumber;
                    case SalesPeopleViewBOFieldNames.sp_loc_PK:
                        return ((SalesPeopleViewBO)component).sp_loc_PK;
                    case SalesPeopleViewBOFieldNames.sp_loc_Description:
                        return ((SalesPeopleViewBO)component).sp_loc_Description;
                    case SalesPeopleViewBOFieldNames.sp_EmailAddress:
                        return ((SalesPeopleViewBO)component).sp_EmailAddress;
                    case SalesPeopleViewBOFieldNames.sp_CreatedBy_us_PK:
                        return ((SalesPeopleViewBO)component).sp_CreatedBy_us_PK;
                    case SalesPeopleViewBOFieldNames.sp_CreatedBy_us_DisplayName:
                        return ((SalesPeopleViewBO)component).sp_CreatedBy_us_DisplayName;
                    case SalesPeopleViewBOFieldNames.sp_CreatedAt:
                        return ((SalesPeopleViewBO)component).sp_CreatedAt;
                    case SalesPeopleViewBOFieldNames.sp_ModifiedBy_us_PK:
                        return ((SalesPeopleViewBO)component).sp_ModifiedBy_us_PK;
                    case SalesPeopleViewBOFieldNames.sp_ModifiedAt:
                        return ((SalesPeopleViewBO)component).sp_ModifiedAt;
                    case SalesPeopleViewBOFieldNames.sp_ModifiedBy_us_DisplayName:
                        return ((SalesPeopleViewBO)component).sp_ModifiedBy_us_DisplayName;
                    case SalesPeopleViewBOFieldNames.sp_DisplayName:
                        return ((SalesPeopleViewBO)component).sp_DisplayName;
                    case SalesPeopleViewBOFieldNames.sp_loc_MinimumHourlyWage:
                        return ((SalesPeopleViewBO)component).sp_loc_MinimumHourlyWage;
                    case SalesPeopleViewBOFieldNames.sp_IsSalesManager:
                        return ((SalesPeopleViewBO)component).sp_IsSalesManager;
                    case SalesPeopleViewBOFieldNames.sp_IsSalesManager_YesNo:
                        return ((SalesPeopleViewBO)component).sp_IsSalesManager_YesNo;
                    case SalesPeopleViewBOFieldNames.sp_us_PK:
                        return ((SalesPeopleViewBO)component).sp_us_PK;
                    case SalesPeopleViewBOFieldNames.sp_us_DisplayName:
                        return ((SalesPeopleViewBO)component).sp_us_DisplayName;
                    case SalesPeopleViewBOFieldNames.sp_IsBDC:
                        return ((SalesPeopleViewBO)component).sp_IsBDC;
                    case SalesPeopleViewBOFieldNames.sp_IsBDC_YesNo:
                        return ((SalesPeopleViewBO)component).sp_IsBDC_YesNo;
                    case SalesPeopleViewBOFieldNames.sp_SalesCompensationDefaultSetting_IsDoNotApplyPayrollDrawBalanceAdjustmentAmount:
                        return ((SalesPeopleViewBO)component).sp_SalesCompensationDefaultSetting_IsDoNotApplyPayrollDrawBalanceAdjustmentAmount;
                    case SalesPeopleViewBOFieldNames.sp_SalesCompensationDefaultSetting_PayrollSalaryAmount:
                        return ((SalesPeopleViewBO)component).sp_SalesCompensationDefaultSetting_PayrollSalaryAmount;
                    case SalesPeopleViewBOFieldNames.sp_SalesCompensationDefaultSetting_PayrollSalaryToIncludeCommissionsAmount:
                        return ((SalesPeopleViewBO)component).sp_SalesCompensationDefaultSetting_PayrollSalaryToIncludeCommissionsAmount;
                    case SalesPeopleViewBOFieldNames.sp_IsService:
                        return ((SalesPeopleViewBO)component).sp_IsService;
                    case SalesPeopleViewBOFieldNames.sp_IsService_YesNo:
                        return ((SalesPeopleViewBO)component).sp_IsService_YesNo;
                    case SalesPeopleViewBOFieldNames.sp_IsFinance:
                        return ((SalesPeopleViewBO)component).sp_IsFinance;
                    case SalesPeopleViewBOFieldNames.sp_IsFinance_YesNo:
                        return ((SalesPeopleViewBO)component).sp_IsFinance_YesNo;
                    case SalesPeopleViewBOFieldNames.sp_IsParts:
                        return ((SalesPeopleViewBO)component).sp_IsParts;
                    case SalesPeopleViewBOFieldNames.sp_IsParts_YesNo:
                        return ((SalesPeopleViewBO)component).sp_IsParts_YesNo;
                    case SalesPeopleViewBOFieldNames.sp_IsShowOnDrawBalanceReport:
                        return ((SalesPeopleViewBO)component).sp_IsShowOnDrawBalanceReport;
                    case SalesPeopleViewBOFieldNames.sp_IsShowOnDrawBalanceReport_YesNo:
                        return ((SalesPeopleViewBO)component).sp_IsShowOnDrawBalanceReport_YesNo;
                    case SalesPeopleViewBOFieldNames.sp_SalesCompensationNote:
                        return ((SalesPeopleViewBO)component).sp_SalesCompensationNote;
                    case SalesPeopleViewBOFieldNames.sp_InactiveDate:
                        return ((SalesPeopleViewBO)component).sp_InactiveDate;
                    default:
                        throw new BusinessLayerException("Field not supported.");
                }
            }
            public override void SetValue(object component, object value)
            {
                switch (this.Field)
                {
                    case SalesPeopleViewBOFieldNames.sp_PK:
                        ((SalesPeopleViewBO)component).sp_PK = (System.Int32)value;
                        break;
                    case SalesPeopleViewBOFieldNames.sp_FirstName:
                        ((SalesPeopleViewBO)component).sp_FirstName = (System.String)value;
                        break;
                    case SalesPeopleViewBOFieldNames.sp_LastName:
                        ((SalesPeopleViewBO)component).sp_LastName = (System.String)value;
                        break;
                    case SalesPeopleViewBOFieldNames.sp_EmployeeNumber:
                        ((SalesPeopleViewBO)component).sp_EmployeeNumber = (System.String)value;
                        break;
                    case SalesPeopleViewBOFieldNames.sp_loc_PK:
                        ((SalesPeopleViewBO)component).sp_loc_PK = (System.Int32)value;
                        break;
                    case SalesPeopleViewBOFieldNames.sp_loc_Description:
                        ((SalesPeopleViewBO)component).sp_loc_Description = (System.String)value;
                        break;
                    case SalesPeopleViewBOFieldNames.sp_EmailAddress:
                        ((SalesPeopleViewBO)component).sp_EmailAddress = (System.String)value;
                        break;
                    case SalesPeopleViewBOFieldNames.sp_CreatedBy_us_PK:
                        ((SalesPeopleViewBO)component).sp_CreatedBy_us_PK = (System.Int32)value;
                        break;
                    case SalesPeopleViewBOFieldNames.sp_CreatedBy_us_DisplayName:
                        ((SalesPeopleViewBO)component).sp_CreatedBy_us_DisplayName = (System.String)value;
                        break;
                    case SalesPeopleViewBOFieldNames.sp_CreatedAt:
                        ((SalesPeopleViewBO)component).sp_CreatedAt = (System.DateTime)value;
                        break;
                    case SalesPeopleViewBOFieldNames.sp_ModifiedBy_us_PK:
                        ((SalesPeopleViewBO)component).sp_ModifiedBy_us_PK = (System.Int32)value;
                        break;
                    case SalesPeopleViewBOFieldNames.sp_ModifiedAt:
                        ((SalesPeopleViewBO)component).sp_ModifiedAt = (System.DateTime)value;
                        break;
                    case SalesPeopleViewBOFieldNames.sp_ModifiedBy_us_DisplayName:
                        ((SalesPeopleViewBO)component).sp_ModifiedBy_us_DisplayName = (System.String)value;
                        break;
                    case SalesPeopleViewBOFieldNames.sp_DisplayName:
                        ((SalesPeopleViewBO)component).sp_DisplayName = (System.String)value;
                        break;
                    case SalesPeopleViewBOFieldNames.sp_loc_MinimumHourlyWage:
                        ((SalesPeopleViewBO)component).sp_loc_MinimumHourlyWage = (System.Decimal)value;
                        break;
                    case SalesPeopleViewBOFieldNames.sp_IsSalesManager:
                        ((SalesPeopleViewBO)component).sp_IsSalesManager = (System.Boolean)value;
                        break;
                    case SalesPeopleViewBOFieldNames.sp_IsSalesManager_YesNo:
                        ((SalesPeopleViewBO)component).sp_IsSalesManager_YesNo = (System.String)value;
                        break;
                    case SalesPeopleViewBOFieldNames.sp_us_PK:
                        ((SalesPeopleViewBO)component).sp_us_PK = (System.Int32)value;
                        break;
                    case SalesPeopleViewBOFieldNames.sp_us_DisplayName:
                        ((SalesPeopleViewBO)component).sp_us_DisplayName = (System.String)value;
                        break;
                    case SalesPeopleViewBOFieldNames.sp_IsBDC:
                        ((SalesPeopleViewBO)component).sp_IsBDC = (System.Boolean)value;
                        break;
                    case SalesPeopleViewBOFieldNames.sp_IsBDC_YesNo:
                        ((SalesPeopleViewBO)component).sp_IsBDC_YesNo = (System.String)value;
                        break;
                    case SalesPeopleViewBOFieldNames.sp_SalesCompensationDefaultSetting_IsDoNotApplyPayrollDrawBalanceAdjustmentAmount:
                        ((SalesPeopleViewBO)component).sp_SalesCompensationDefaultSetting_IsDoNotApplyPayrollDrawBalanceAdjustmentAmount = (System.Boolean)value;
                        break;
                    case SalesPeopleViewBOFieldNames.sp_SalesCompensationDefaultSetting_PayrollSalaryAmount:
                        ((SalesPeopleViewBO)component).sp_SalesCompensationDefaultSetting_PayrollSalaryAmount = (System.Decimal)value;
                        break;
                    case SalesPeopleViewBOFieldNames.sp_SalesCompensationDefaultSetting_PayrollSalaryToIncludeCommissionsAmount:
                        ((SalesPeopleViewBO)component).sp_SalesCompensationDefaultSetting_PayrollSalaryToIncludeCommissionsAmount = (System.Decimal)value;
                        break;
                    case SalesPeopleViewBOFieldNames.sp_IsService:
                        ((SalesPeopleViewBO)component).sp_IsService = (System.Boolean)value;
                        break;
                    case SalesPeopleViewBOFieldNames.sp_IsService_YesNo:
                        ((SalesPeopleViewBO)component).sp_IsService_YesNo = (System.String)value;
                        break;
                    case SalesPeopleViewBOFieldNames.sp_IsFinance:
                        ((SalesPeopleViewBO)component).sp_IsFinance = (System.Boolean)value;
                        break;
                    case SalesPeopleViewBOFieldNames.sp_IsFinance_YesNo:
                        ((SalesPeopleViewBO)component).sp_IsFinance_YesNo = (System.String)value;
                        break;
                    case SalesPeopleViewBOFieldNames.sp_IsParts:
                        ((SalesPeopleViewBO)component).sp_IsParts = (System.Boolean)value;
                        break;
                    case SalesPeopleViewBOFieldNames.sp_IsParts_YesNo:
                        ((SalesPeopleViewBO)component).sp_IsParts_YesNo = (System.String)value;
                        break;
                    case SalesPeopleViewBOFieldNames.sp_IsShowOnDrawBalanceReport:
                        ((SalesPeopleViewBO)component).sp_IsShowOnDrawBalanceReport = (System.Boolean)value;
                        break;
                    case SalesPeopleViewBOFieldNames.sp_IsShowOnDrawBalanceReport_YesNo:
                        ((SalesPeopleViewBO)component).sp_IsShowOnDrawBalanceReport_YesNo = (System.String)value;
                        break;
                    case SalesPeopleViewBOFieldNames.sp_SalesCompensationNote:
                        ((SalesPeopleViewBO)component).sp_SalesCompensationNote = (System.String)value;
                        break;
                    case SalesPeopleViewBOFieldNames.sp_InactiveDate:
                        ((SalesPeopleViewBO)component).sp_InactiveDate = (System.DateTime)value;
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
