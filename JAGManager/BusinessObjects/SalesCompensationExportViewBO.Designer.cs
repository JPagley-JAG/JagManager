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
    partial class SalesCompensationExportViewBO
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

            this.CheckRulesOnCurrentRow += new CheckRulesOnCurrentRowEventHandler(SalesCompensationExportViewBO_CheckRulesOnCurrentRow);
            this.SetDefaultValues += new SetDefaultValuesEventHandler(SalesCompensationExportViewBO_SetDefaultValues);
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
                return "[sc_PK],[sc_PayrollDate],[sc_PayrollDrawBalanceAdjustmentAmount],[sc_PayrollHours],[sc_PayrollWagePerHour],[sc_PayrollHourlyWageTotal],[sc_DrawBalanceAdjustmentAmount],[sc_Note],[sc_sp_PK],[sc_sp_FirstName],[sc_sp_LastName],[sc_sp_DisplayName],[sc_sp_EmployeeNumber],[sc_sp_EmailAddress],[sc_sp_loc_PK],[sc_sp_loc_Description],[sc_IsDoNotApplyPayrollDrawBalanceAdjustmentAmount],[sc_PayrollSalaryAmount],[sc_PayrollTrainingSalaryAmount],[sc_PayrollBasePayDescription],[sc_PayrollBasePay],[sc_PayrollGrossPay],[sc_Details_ARTotal],[sc_Details_SpiffTotal],[sc_Details_MonthEndSpiffTotal],[sc_Details_SalesPersonCommissionsChristmasClubBalance],[sc_Details_CommissionsTotal],[sc_Details_CommissionsChristmasClubTotal],[sc_SalesPersonDrawBalanceAdjustmentAmountSum],[sc_SalesPersonPreviousDrawBalanceAdjustmentAmountSum],[sc_PayrollDrawMinusAdjustmentAmount],[sc_PayrollSalaryToIncludeCommissionsAmount],[sc_Details_SalesPersonSpiffsApplyToDrawBalanceTotal],[sc_ChristmasClubAdjustmentAmount],[sc_sp_InactiveDate]";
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
                return "SalesCompensationExportView";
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
new DataColumn("sc_PK", typeof(System.Int32)),
new DataColumn("sc_PayrollDate", typeof(System.DateTime)),
new DataColumn("sc_PayrollDrawBalanceAdjustmentAmount", typeof(System.Decimal)),
new DataColumn("sc_PayrollHours", typeof(System.Single)),
new DataColumn("sc_PayrollWagePerHour", typeof(System.Decimal)),
new DataColumn("sc_PayrollHourlyWageTotal", typeof(System.Single)),
new DataColumn("sc_DrawBalanceAdjustmentAmount", typeof(System.Decimal)),
new DataColumn("sc_Note", typeof(System.String)),
new DataColumn("sc_sp_PK", typeof(System.Int32)),
new DataColumn("sc_sp_FirstName", typeof(System.String)),
new DataColumn("sc_sp_LastName", typeof(System.String)),
new DataColumn("sc_sp_DisplayName", typeof(System.String)),
new DataColumn("sc_sp_EmployeeNumber", typeof(System.String)),
new DataColumn("sc_sp_EmailAddress", typeof(System.String)),
new DataColumn("sc_sp_loc_PK", typeof(System.Int32)),
new DataColumn("sc_sp_loc_Description", typeof(System.String)),
new DataColumn("sc_IsDoNotApplyPayrollDrawBalanceAdjustmentAmount", typeof(System.Boolean)),
new DataColumn("sc_PayrollSalaryAmount", typeof(System.Decimal)),
new DataColumn("sc_PayrollTrainingSalaryAmount", typeof(System.Decimal)),
new DataColumn("sc_PayrollBasePayDescription", typeof(System.String)),
new DataColumn("sc_PayrollBasePay", typeof(System.Int32)),
new DataColumn("sc_PayrollGrossPay", typeof(System.Int32)),
new DataColumn("sc_Details_ARTotal", typeof(System.Int32)),
new DataColumn("sc_Details_SpiffTotal", typeof(System.Int32)),
new DataColumn("sc_Details_MonthEndSpiffTotal", typeof(System.Int32)),
new DataColumn("sc_Details_SalesPersonCommissionsChristmasClubBalance", typeof(System.Int32)),
new DataColumn("sc_Details_CommissionsTotal", typeof(System.Int32)),
new DataColumn("sc_Details_CommissionsChristmasClubTotal", typeof(System.Int32)),
new DataColumn("sc_SalesPersonDrawBalanceAdjustmentAmountSum", typeof(System.Int32)),
new DataColumn("sc_SalesPersonPreviousDrawBalanceAdjustmentAmountSum", typeof(System.Int32)),
new DataColumn("sc_PayrollDrawMinusAdjustmentAmount", typeof(System.Int32)),
new DataColumn("sc_PayrollSalaryToIncludeCommissionsAmount", typeof(System.Decimal)),
new DataColumn("sc_Details_SalesPersonSpiffsApplyToDrawBalanceTotal", typeof(System.Int32)),
new DataColumn("sc_ChristmasClubAdjustmentAmount", typeof(System.Decimal)),
new DataColumn("sc_sp_InactiveDate", typeof(System.DateTime))};
        }

        /// <summary>
        /// Adds a broken rule to the business object's collection
        /// </summary>
        protected void AddBrokenRule(SalesCompensationExportViewBOFieldNames Field, string ErrorMessage)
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
        protected void AddBrokenRuleByKey(SalesCompensationExportViewBOFieldNames Field, string ErrorMessageKey)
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
        /// sc_PK
        /// </summary>
        [Browsable(false),
         BusinessFieldDisplayInEditor(),
         Description("sc_PK"),
         DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
        public System.Int32 sc_PK
        {
            get
            {
                return (System.Int32)this.CurrentRow["sc_PK"];
            }
            set
            {
                this.CurrentRow["sc_PK"] = value;
            }
        }

        /// <summary>
        /// sc_PayrollDate
        /// </summary>
        [Browsable(false),
         BusinessFieldDisplayInEditor(),
         Description("sc_PayrollDate"),
         DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
        public System.DateTime sc_PayrollDate
        {
            get
            {
                return (System.DateTime)this.CurrentRow["sc_PayrollDate"];
            }
            set
            {
                this.CurrentRow["sc_PayrollDate"] = value;
            }
        }

        /// <summary>
        /// sc_PayrollDrawBalanceAdjustmentAmount
        /// </summary>
        [Browsable(false),
         BusinessFieldDisplayInEditor(),
         Description("sc_PayrollDrawBalanceAdjustmentAmount"),
         DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
        public System.Decimal sc_PayrollDrawBalanceAdjustmentAmount
        {
            get
            {
                object loValue;
                loValue = this.CurrentRow["sc_PayrollDrawBalanceAdjustmentAmount"];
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
                    this.CurrentRow["sc_PayrollDrawBalanceAdjustmentAmount"] = value;
                }
                else
                {
                    this.CurrentRow["sc_PayrollDrawBalanceAdjustmentAmount"] = DBNull.Value;
                }
            }
        }

        /// <summary>
        /// sc_PayrollHours
        /// </summary>
        [Browsable(false),
         BusinessFieldDisplayInEditor(),
         Description("sc_PayrollHours"),
         DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
        public System.Single sc_PayrollHours
        {
            get
            {
                object loValue;
                loValue = this.CurrentRow["sc_PayrollHours"];
                if (loValue == DBNull.Value)
                {
                    return 0;
                }
                else
                {
                    return (System.Single)loValue;
                }
            }
            set
            {
                if (value != 0)
                {
                    this.CurrentRow["sc_PayrollHours"] = value;
                }
                else
                {
                    this.CurrentRow["sc_PayrollHours"] = DBNull.Value;
                }
            }
        }

        /// <summary>
        /// sc_PayrollWagePerHour
        /// </summary>
        [Browsable(false),
         BusinessFieldDisplayInEditor(),
         Description("sc_PayrollWagePerHour"),
         DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
        public System.Decimal sc_PayrollWagePerHour
        {
            get
            {
                object loValue;
                loValue = this.CurrentRow["sc_PayrollWagePerHour"];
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
                    this.CurrentRow["sc_PayrollWagePerHour"] = value;
                }
                else
                {
                    this.CurrentRow["sc_PayrollWagePerHour"] = DBNull.Value;
                }
            }
        }

        /// <summary>
        /// sc_PayrollHourlyWageTotal
        /// </summary>
        [Browsable(false),
         BusinessFieldDisplayInEditor(),
         Description("sc_PayrollHourlyWageTotal"),
         DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
        public System.Single sc_PayrollHourlyWageTotal
        {
            get
            {
                object loValue;
                loValue = this.CurrentRow["sc_PayrollHourlyWageTotal"];
                if (loValue == DBNull.Value)
                {
                    return 0;
                }
                else
                {
                    return (System.Single)loValue;
                }
            }
            set
            {
                if (value != 0)
                {
                    this.CurrentRow["sc_PayrollHourlyWageTotal"] = value;
                }
                else
                {
                    this.CurrentRow["sc_PayrollHourlyWageTotal"] = DBNull.Value;
                }
            }
        }

        /// <summary>
        /// sc_DrawBalanceAdjustmentAmount
        /// </summary>
        [Browsable(false),
         BusinessFieldDisplayInEditor(),
         Description("sc_DrawBalanceAdjustmentAmount"),
         DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
        public System.Decimal sc_DrawBalanceAdjustmentAmount
        {
            get
            {
                object loValue;
                loValue = this.CurrentRow["sc_DrawBalanceAdjustmentAmount"];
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
                    this.CurrentRow["sc_DrawBalanceAdjustmentAmount"] = value;
                }
                else
                {
                    this.CurrentRow["sc_DrawBalanceAdjustmentAmount"] = DBNull.Value;
                }
            }
        }

        /// <summary>
        /// sc_Note
        /// </summary>
        [Browsable(false),
         BusinessFieldDisplayInEditor(),
         Description("sc_Note"),
         DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
        public System.String sc_Note
        {
            get
            {
                object loValue;
                loValue = this.CurrentRow["sc_Note"];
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
                    this.CurrentRow["sc_Note"] = value;
                }
                else
                {
                    this.CurrentRow["sc_Note"] = DBNull.Value;
                }
            }
        }

        /// <summary>
        /// sc_sp_PK
        /// </summary>
        [Browsable(false),
         BusinessFieldDisplayInEditor(),
         Description("sc_sp_PK"),
         DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
        public System.Int32 sc_sp_PK
        {
            get
            {
                return (System.Int32)this.CurrentRow["sc_sp_PK"];
            }
            set
            {
                this.CurrentRow["sc_sp_PK"] = value;
            }
        }

        /// <summary>
        /// sc_sp_FirstName
        /// </summary>
        [Browsable(false),
         BusinessFieldDisplayInEditor(),
         Description("sc_sp_FirstName"),
         DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
        public System.String sc_sp_FirstName
        {
            get
            {
                object loValue;
                loValue = this.CurrentRow["sc_sp_FirstName"];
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
                    this.CurrentRow["sc_sp_FirstName"] = value;
                }
                else
                {
                    this.CurrentRow["sc_sp_FirstName"] = DBNull.Value;
                }
            }
        }

        /// <summary>
        /// sc_sp_LastName
        /// </summary>
        [Browsable(false),
         BusinessFieldDisplayInEditor(),
         Description("sc_sp_LastName"),
         DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
        public System.String sc_sp_LastName
        {
            get
            {
                object loValue;
                loValue = this.CurrentRow["sc_sp_LastName"];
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
                    this.CurrentRow["sc_sp_LastName"] = value;
                }
                else
                {
                    this.CurrentRow["sc_sp_LastName"] = DBNull.Value;
                }
            }
        }

        /// <summary>
        /// sc_sp_DisplayName
        /// </summary>
        [Browsable(false),
         BusinessFieldDisplayInEditor(),
         Description("sc_sp_DisplayName"),
         DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
        public System.String sc_sp_DisplayName
        {
            get
            {
                object loValue;
                loValue = this.CurrentRow["sc_sp_DisplayName"];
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
                    this.CurrentRow["sc_sp_DisplayName"] = value;
                }
                else
                {
                    this.CurrentRow["sc_sp_DisplayName"] = DBNull.Value;
                }
            }
        }

        /// <summary>
        /// sc_sp_EmployeeNumber
        /// </summary>
        [Browsable(false),
         BusinessFieldDisplayInEditor(),
         Description("sc_sp_EmployeeNumber"),
         DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
        public System.String sc_sp_EmployeeNumber
        {
            get
            {
                object loValue;
                loValue = this.CurrentRow["sc_sp_EmployeeNumber"];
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
                    this.CurrentRow["sc_sp_EmployeeNumber"] = value;
                }
                else
                {
                    this.CurrentRow["sc_sp_EmployeeNumber"] = DBNull.Value;
                }
            }
        }

        /// <summary>
        /// sc_sp_EmailAddress
        /// </summary>
        [Browsable(false),
         BusinessFieldDisplayInEditor(),
         Description("sc_sp_EmailAddress"),
         DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
        public System.String sc_sp_EmailAddress
        {
            get
            {
                object loValue;
                loValue = this.CurrentRow["sc_sp_EmailAddress"];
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
                    this.CurrentRow["sc_sp_EmailAddress"] = value;
                }
                else
                {
                    this.CurrentRow["sc_sp_EmailAddress"] = DBNull.Value;
                }
            }
        }

        /// <summary>
        /// sc_sp_loc_PK
        /// </summary>
        [Browsable(false),
         BusinessFieldDisplayInEditor(),
         Description("sc_sp_loc_PK"),
         DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
        public System.Int32 sc_sp_loc_PK
        {
            get
            {
                return (System.Int32)this.CurrentRow["sc_sp_loc_PK"];
            }
            set
            {
                this.CurrentRow["sc_sp_loc_PK"] = value;
            }
        }

        /// <summary>
        /// sc_sp_loc_Description
        /// </summary>
        [Browsable(false),
         BusinessFieldDisplayInEditor(),
         Description("sc_sp_loc_Description"),
         DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
        public System.String sc_sp_loc_Description
        {
            get
            {
                object loValue;
                loValue = this.CurrentRow["sc_sp_loc_Description"];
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
                    this.CurrentRow["sc_sp_loc_Description"] = value;
                }
                else
                {
                    this.CurrentRow["sc_sp_loc_Description"] = DBNull.Value;
                }
            }
        }

        /// <summary>
        /// sc_IsDoNotApplyPayrollDrawBalanceAdjustmentAmount
        /// </summary>
        [Browsable(false),
         BusinessFieldDisplayInEditor(),
         Description("sc_IsDoNotApplyPayrollDrawBalanceAdjustmentAmount"),
         DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
        public System.Boolean sc_IsDoNotApplyPayrollDrawBalanceAdjustmentAmount
        {
            get
            {
                return (System.Boolean)this.CurrentRow["sc_IsDoNotApplyPayrollDrawBalanceAdjustmentAmount"];
            }
            set
            {
                this.CurrentRow["sc_IsDoNotApplyPayrollDrawBalanceAdjustmentAmount"] = value;
            }
        }

        /// <summary>
        /// sc_PayrollSalaryAmount
        /// </summary>
        [Browsable(false),
         BusinessFieldDisplayInEditor(),
         Description("sc_PayrollSalaryAmount"),
         DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
        public System.Decimal sc_PayrollSalaryAmount
        {
            get
            {
                object loValue;
                loValue = this.CurrentRow["sc_PayrollSalaryAmount"];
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
                    this.CurrentRow["sc_PayrollSalaryAmount"] = value;
                }
                else
                {
                    this.CurrentRow["sc_PayrollSalaryAmount"] = DBNull.Value;
                }
            }
        }

        /// <summary>
        /// sc_PayrollTrainingSalaryAmount
        /// </summary>
        [Browsable(false),
         BusinessFieldDisplayInEditor(),
         Description("sc_PayrollTrainingSalaryAmount"),
         DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
        public System.Decimal sc_PayrollTrainingSalaryAmount
        {
            get
            {
                object loValue;
                loValue = this.CurrentRow["sc_PayrollTrainingSalaryAmount"];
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
                    this.CurrentRow["sc_PayrollTrainingSalaryAmount"] = value;
                }
                else
                {
                    this.CurrentRow["sc_PayrollTrainingSalaryAmount"] = DBNull.Value;
                }
            }
        }

        /// <summary>
        /// sc_PayrollBasePayDescription
        /// </summary>
        [Browsable(false),
         BusinessFieldDisplayInEditor(),
         Description("sc_PayrollBasePayDescription"),
         DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
        public System.String sc_PayrollBasePayDescription
        {
            get
            {
                object loValue;
                loValue = this.CurrentRow["sc_PayrollBasePayDescription"];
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
                    this.CurrentRow["sc_PayrollBasePayDescription"] = value;
                }
                else
                {
                    this.CurrentRow["sc_PayrollBasePayDescription"] = DBNull.Value;
                }
            }
        }

        /// <summary>
        /// sc_PayrollBasePay
        /// </summary>
        [Browsable(false),
         BusinessFieldDisplayInEditor(),
         Description("sc_PayrollBasePay"),
         DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
        public System.Int32 sc_PayrollBasePay
        {
            get
            {
                object loValue;
                loValue = this.CurrentRow["sc_PayrollBasePay"];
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
                    this.CurrentRow["sc_PayrollBasePay"] = value;
                }
                else
                {
                    this.CurrentRow["sc_PayrollBasePay"] = DBNull.Value;
                }
            }
        }

        /// <summary>
        /// sc_PayrollGrossPay
        /// </summary>
        [Browsable(false),
         BusinessFieldDisplayInEditor(),
         Description("sc_PayrollGrossPay"),
         DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
        public System.Int32 sc_PayrollGrossPay
        {
            get
            {
                object loValue;
                loValue = this.CurrentRow["sc_PayrollGrossPay"];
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
                    this.CurrentRow["sc_PayrollGrossPay"] = value;
                }
                else
                {
                    this.CurrentRow["sc_PayrollGrossPay"] = DBNull.Value;
                }
            }
        }

        /// <summary>
        /// sc_Details_ARTotal
        /// </summary>
        [Browsable(false),
         BusinessFieldDisplayInEditor(),
         Description("sc_Details_ARTotal"),
         DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
        public System.Int32 sc_Details_ARTotal
        {
            get
            {
                object loValue;
                loValue = this.CurrentRow["sc_Details_ARTotal"];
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
                    this.CurrentRow["sc_Details_ARTotal"] = value;
                }
                else
                {
                    this.CurrentRow["sc_Details_ARTotal"] = DBNull.Value;
                }
            }
        }

        /// <summary>
        /// sc_Details_SpiffTotal
        /// </summary>
        [Browsable(false),
         BusinessFieldDisplayInEditor(),
         Description("sc_Details_SpiffTotal"),
         DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
        public System.Int32 sc_Details_SpiffTotal
        {
            get
            {
                object loValue;
                loValue = this.CurrentRow["sc_Details_SpiffTotal"];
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
                    this.CurrentRow["sc_Details_SpiffTotal"] = value;
                }
                else
                {
                    this.CurrentRow["sc_Details_SpiffTotal"] = DBNull.Value;
                }
            }
        }

        /// <summary>
        /// sc_Details_MonthEndSpiffTotal
        /// </summary>
        [Browsable(false),
         BusinessFieldDisplayInEditor(),
         Description("sc_Details_MonthEndSpiffTotal"),
         DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
        public System.Int32 sc_Details_MonthEndSpiffTotal
        {
            get
            {
                object loValue;
                loValue = this.CurrentRow["sc_Details_MonthEndSpiffTotal"];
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
                    this.CurrentRow["sc_Details_MonthEndSpiffTotal"] = value;
                }
                else
                {
                    this.CurrentRow["sc_Details_MonthEndSpiffTotal"] = DBNull.Value;
                }
            }
        }

        /// <summary>
        /// sc_Details_SalesPersonCommissionsChristmasClubBalance
        /// </summary>
        [Browsable(false),
         BusinessFieldDisplayInEditor(),
         Description("sc_Details_SalesPersonCommissionsChristmasClubBalance"),
         DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
        public System.Int32 sc_Details_SalesPersonCommissionsChristmasClubBalance
        {
            get
            {
                object loValue;
                loValue = this.CurrentRow["sc_Details_SalesPersonCommissionsChristmasClubBalance"];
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
                    this.CurrentRow["sc_Details_SalesPersonCommissionsChristmasClubBalance"] = value;
                }
                else
                {
                    this.CurrentRow["sc_Details_SalesPersonCommissionsChristmasClubBalance"] = DBNull.Value;
                }
            }
        }

        /// <summary>
        /// sc_Details_CommissionsTotal
        /// </summary>
        [Browsable(false),
         BusinessFieldDisplayInEditor(),
         Description("sc_Details_CommissionsTotal"),
         DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
        public System.Int32 sc_Details_CommissionsTotal
        {
            get
            {
                object loValue;
                loValue = this.CurrentRow["sc_Details_CommissionsTotal"];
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
                    this.CurrentRow["sc_Details_CommissionsTotal"] = value;
                }
                else
                {
                    this.CurrentRow["sc_Details_CommissionsTotal"] = DBNull.Value;
                }
            }
        }

        /// <summary>
        /// sc_Details_CommissionsChristmasClubTotal
        /// </summary>
        [Browsable(false),
         BusinessFieldDisplayInEditor(),
         Description("sc_Details_CommissionsChristmasClubTotal"),
         DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
        public System.Int32 sc_Details_CommissionsChristmasClubTotal
        {
            get
            {
                object loValue;
                loValue = this.CurrentRow["sc_Details_CommissionsChristmasClubTotal"];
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
                    this.CurrentRow["sc_Details_CommissionsChristmasClubTotal"] = value;
                }
                else
                {
                    this.CurrentRow["sc_Details_CommissionsChristmasClubTotal"] = DBNull.Value;
                }
            }
        }

        /// <summary>
        /// sc_SalesPersonDrawBalanceAdjustmentAmountSum
        /// </summary>
        [Browsable(false),
         BusinessFieldDisplayInEditor(),
         Description("sc_SalesPersonDrawBalanceAdjustmentAmountSum"),
         DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
        public System.Int32 sc_SalesPersonDrawBalanceAdjustmentAmountSum
        {
            get
            {
                object loValue;
                loValue = this.CurrentRow["sc_SalesPersonDrawBalanceAdjustmentAmountSum"];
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
                    this.CurrentRow["sc_SalesPersonDrawBalanceAdjustmentAmountSum"] = value;
                }
                else
                {
                    this.CurrentRow["sc_SalesPersonDrawBalanceAdjustmentAmountSum"] = DBNull.Value;
                }
            }
        }

        /// <summary>
        /// sc_SalesPersonPreviousDrawBalanceAdjustmentAmountSum
        /// </summary>
        [Browsable(false),
         BusinessFieldDisplayInEditor(),
         Description("sc_SalesPersonPreviousDrawBalanceAdjustmentAmountSum"),
         DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
        public System.Int32 sc_SalesPersonPreviousDrawBalanceAdjustmentAmountSum
        {
            get
            {
                object loValue;
                loValue = this.CurrentRow["sc_SalesPersonPreviousDrawBalanceAdjustmentAmountSum"];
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
                    this.CurrentRow["sc_SalesPersonPreviousDrawBalanceAdjustmentAmountSum"] = value;
                }
                else
                {
                    this.CurrentRow["sc_SalesPersonPreviousDrawBalanceAdjustmentAmountSum"] = DBNull.Value;
                }
            }
        }

        /// <summary>
        /// sc_PayrollDrawMinusAdjustmentAmount
        /// </summary>
        [Browsable(false),
         BusinessFieldDisplayInEditor(),
         Description("sc_PayrollDrawMinusAdjustmentAmount"),
         DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
        public System.Int32 sc_PayrollDrawMinusAdjustmentAmount
        {
            get
            {
                object loValue;
                loValue = this.CurrentRow["sc_PayrollDrawMinusAdjustmentAmount"];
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
                    this.CurrentRow["sc_PayrollDrawMinusAdjustmentAmount"] = value;
                }
                else
                {
                    this.CurrentRow["sc_PayrollDrawMinusAdjustmentAmount"] = DBNull.Value;
                }
            }
        }

        /// <summary>
        /// sc_PayrollSalaryToIncludeCommissionsAmount
        /// </summary>
        [Browsable(false),
         BusinessFieldDisplayInEditor(),
         Description("sc_PayrollSalaryToIncludeCommissionsAmount"),
         DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
        public System.Decimal sc_PayrollSalaryToIncludeCommissionsAmount
        {
            get
            {
                object loValue;
                loValue = this.CurrentRow["sc_PayrollSalaryToIncludeCommissionsAmount"];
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
                    this.CurrentRow["sc_PayrollSalaryToIncludeCommissionsAmount"] = value;
                }
                else
                {
                    this.CurrentRow["sc_PayrollSalaryToIncludeCommissionsAmount"] = DBNull.Value;
                }
            }
        }

        /// <summary>
        /// sc_Details_SalesPersonSpiffsApplyToDrawBalanceTotal
        /// </summary>
        [Browsable(false),
         BusinessFieldDisplayInEditor(),
         Description("sc_Details_SalesPersonSpiffsApplyToDrawBalanceTotal"),
         DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
        public System.Int32 sc_Details_SalesPersonSpiffsApplyToDrawBalanceTotal
        {
            get
            {
                object loValue;
                loValue = this.CurrentRow["sc_Details_SalesPersonSpiffsApplyToDrawBalanceTotal"];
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
                    this.CurrentRow["sc_Details_SalesPersonSpiffsApplyToDrawBalanceTotal"] = value;
                }
                else
                {
                    this.CurrentRow["sc_Details_SalesPersonSpiffsApplyToDrawBalanceTotal"] = DBNull.Value;
                }
            }
        }

        /// <summary>
        /// sc_ChristmasClubAdjustmentAmount
        /// </summary>
        [Browsable(false),
         BusinessFieldDisplayInEditor(),
         Description("sc_ChristmasClubAdjustmentAmount"),
         DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
        public System.Decimal sc_ChristmasClubAdjustmentAmount
        {
            get
            {
                object loValue;
                loValue = this.CurrentRow["sc_ChristmasClubAdjustmentAmount"];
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
                    this.CurrentRow["sc_ChristmasClubAdjustmentAmount"] = value;
                }
                else
                {
                    this.CurrentRow["sc_ChristmasClubAdjustmentAmount"] = DBNull.Value;
                }
            }
        }

        /// <summary>
        /// sc_sp_InactiveDate
        /// </summary>
        [Browsable(false),
         BusinessFieldDisplayInEditor(),
         Description("sc_sp_InactiveDate"),
         DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
        public System.DateTime sc_sp_InactiveDate
        {
            get
            {
                object loValue;
                loValue = this.CurrentRow["sc_sp_InactiveDate"];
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
                    this.CurrentRow["sc_sp_InactiveDate"] = value;
                }
                else
                {
                    this.CurrentRow["sc_sp_InactiveDate"] = DBNull.Value;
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
        public enum SalesCompensationExportViewBOFieldNames
        {
            sc_PK,
            sc_PayrollDate,
            sc_PayrollDrawBalanceAdjustmentAmount,
            sc_PayrollHours,
            sc_PayrollWagePerHour,
            sc_PayrollHourlyWageTotal,
            sc_DrawBalanceAdjustmentAmount,
            sc_Note,
            sc_sp_PK,
            sc_sp_FirstName,
            sc_sp_LastName,
            sc_sp_DisplayName,
            sc_sp_EmployeeNumber,
            sc_sp_EmailAddress,
            sc_sp_loc_PK,
            sc_sp_loc_Description,
            sc_IsDoNotApplyPayrollDrawBalanceAdjustmentAmount,
            sc_PayrollSalaryAmount,
            sc_PayrollTrainingSalaryAmount,
            sc_PayrollBasePayDescription,
            sc_PayrollBasePay,
            sc_PayrollGrossPay,
            sc_Details_ARTotal,
            sc_Details_SpiffTotal,
            sc_Details_MonthEndSpiffTotal,
            sc_Details_SalesPersonCommissionsChristmasClubBalance,
            sc_Details_CommissionsTotal,
            sc_Details_CommissionsChristmasClubTotal,
            sc_SalesPersonDrawBalanceAdjustmentAmountSum,
            sc_SalesPersonPreviousDrawBalanceAdjustmentAmountSum,
            sc_PayrollDrawMinusAdjustmentAmount,
            sc_PayrollSalaryToIncludeCommissionsAmount,
            sc_Details_SalesPersonSpiffsApplyToDrawBalanceTotal,
            sc_ChristmasClubAdjustmentAmount,
            sc_sp_InactiveDate,
            CUSTOM_FIELD
        }

        /// <summary>
        /// Gets the System.Type of the enumeration that contains the field names for the business object.
        /// </summary>
        public override System.Type GetFieldEnumType()
        {
            return typeof(SalesCompensationExportViewBOFieldNames);
        }

        /// <summary>
        /// Creates a new CheckFieldSecurityEventArgs object that can be used with this business object type.
        /// </summary>
        protected override CheckFieldSecurityEventArgsBase CreateNewFieldSecurityEventArgs(System.Enum Field, string CustomField, string PermissionKey, PermissionInfo Perm)
        {
            return new CheckFieldSecurityEventArgs<SalesCompensationExportViewBOFieldNames>(Field, CustomField, PermissionKey, Perm);
        }

        /// <summary>
        /// Describes a method that will handle the CheckFieldScurity event.
        /// </summary>
        public delegate void CheckFieldSecurityEventHandler(object sender, CheckFieldSecurityEventArgs<SalesCompensationExportViewBOFieldNames> e);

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
                this.CheckFieldSecurity(this, (CheckFieldSecurityEventArgs<SalesCompensationExportViewBOFieldNames>)e);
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
        /// Initializes the static members of the SalesCompensationExportViewBO class.
        /// </summary>
        static SalesCompensationExportViewBO()
        {
            //-- Create the new shared dictionary and populate it with an 
            //   instance of each property descriptor
            _PropertyDescriptors = new PropertyDescriptorDictionary(40);
            _PropertyDescriptors.Add("sc_PK", new FieldDescriptor(SalesCompensationExportViewBOFieldNames.sc_PK, typeof(System.Int32)));
            _PropertyDescriptors.Add("sc_PayrollDate", new FieldDescriptor(SalesCompensationExportViewBOFieldNames.sc_PayrollDate, typeof(System.DateTime)));
            _PropertyDescriptors.Add("sc_PayrollDrawBalanceAdjustmentAmount", new FieldDescriptor(SalesCompensationExportViewBOFieldNames.sc_PayrollDrawBalanceAdjustmentAmount, typeof(System.Decimal)));
            _PropertyDescriptors.Add("sc_PayrollHours", new FieldDescriptor(SalesCompensationExportViewBOFieldNames.sc_PayrollHours, typeof(System.Single)));
            _PropertyDescriptors.Add("sc_PayrollWagePerHour", new FieldDescriptor(SalesCompensationExportViewBOFieldNames.sc_PayrollWagePerHour, typeof(System.Decimal)));
            _PropertyDescriptors.Add("sc_PayrollHourlyWageTotal", new FieldDescriptor(SalesCompensationExportViewBOFieldNames.sc_PayrollHourlyWageTotal, typeof(System.Single)));
            _PropertyDescriptors.Add("sc_DrawBalanceAdjustmentAmount", new FieldDescriptor(SalesCompensationExportViewBOFieldNames.sc_DrawBalanceAdjustmentAmount, typeof(System.Decimal)));
            _PropertyDescriptors.Add("sc_Note", new FieldDescriptor(SalesCompensationExportViewBOFieldNames.sc_Note, typeof(System.String)));
            _PropertyDescriptors.Add("sc_sp_PK", new FieldDescriptor(SalesCompensationExportViewBOFieldNames.sc_sp_PK, typeof(System.Int32)));
            _PropertyDescriptors.Add("sc_sp_FirstName", new FieldDescriptor(SalesCompensationExportViewBOFieldNames.sc_sp_FirstName, typeof(System.String)));
            _PropertyDescriptors.Add("sc_sp_LastName", new FieldDescriptor(SalesCompensationExportViewBOFieldNames.sc_sp_LastName, typeof(System.String)));
            _PropertyDescriptors.Add("sc_sp_DisplayName", new FieldDescriptor(SalesCompensationExportViewBOFieldNames.sc_sp_DisplayName, typeof(System.String)));
            _PropertyDescriptors.Add("sc_sp_EmployeeNumber", new FieldDescriptor(SalesCompensationExportViewBOFieldNames.sc_sp_EmployeeNumber, typeof(System.String)));
            _PropertyDescriptors.Add("sc_sp_EmailAddress", new FieldDescriptor(SalesCompensationExportViewBOFieldNames.sc_sp_EmailAddress, typeof(System.String)));
            _PropertyDescriptors.Add("sc_sp_loc_PK", new FieldDescriptor(SalesCompensationExportViewBOFieldNames.sc_sp_loc_PK, typeof(System.Int32)));
            _PropertyDescriptors.Add("sc_sp_loc_Description", new FieldDescriptor(SalesCompensationExportViewBOFieldNames.sc_sp_loc_Description, typeof(System.String)));
            _PropertyDescriptors.Add("sc_IsDoNotApplyPayrollDrawBalanceAdjustmentAmount", new FieldDescriptor(SalesCompensationExportViewBOFieldNames.sc_IsDoNotApplyPayrollDrawBalanceAdjustmentAmount, typeof(System.Boolean)));
            _PropertyDescriptors.Add("sc_PayrollSalaryAmount", new FieldDescriptor(SalesCompensationExportViewBOFieldNames.sc_PayrollSalaryAmount, typeof(System.Decimal)));
            _PropertyDescriptors.Add("sc_PayrollTrainingSalaryAmount", new FieldDescriptor(SalesCompensationExportViewBOFieldNames.sc_PayrollTrainingSalaryAmount, typeof(System.Decimal)));
            _PropertyDescriptors.Add("sc_PayrollBasePayDescription", new FieldDescriptor(SalesCompensationExportViewBOFieldNames.sc_PayrollBasePayDescription, typeof(System.String)));
            _PropertyDescriptors.Add("sc_PayrollBasePay", new FieldDescriptor(SalesCompensationExportViewBOFieldNames.sc_PayrollBasePay, typeof(System.Int32)));
            _PropertyDescriptors.Add("sc_PayrollGrossPay", new FieldDescriptor(SalesCompensationExportViewBOFieldNames.sc_PayrollGrossPay, typeof(System.Int32)));
            _PropertyDescriptors.Add("sc_Details_ARTotal", new FieldDescriptor(SalesCompensationExportViewBOFieldNames.sc_Details_ARTotal, typeof(System.Int32)));
            _PropertyDescriptors.Add("sc_Details_SpiffTotal", new FieldDescriptor(SalesCompensationExportViewBOFieldNames.sc_Details_SpiffTotal, typeof(System.Int32)));
            _PropertyDescriptors.Add("sc_Details_MonthEndSpiffTotal", new FieldDescriptor(SalesCompensationExportViewBOFieldNames.sc_Details_MonthEndSpiffTotal, typeof(System.Int32)));
            _PropertyDescriptors.Add("sc_Details_SalesPersonCommissionsChristmasClubBalance", new FieldDescriptor(SalesCompensationExportViewBOFieldNames.sc_Details_SalesPersonCommissionsChristmasClubBalance, typeof(System.Int32)));
            _PropertyDescriptors.Add("sc_Details_CommissionsTotal", new FieldDescriptor(SalesCompensationExportViewBOFieldNames.sc_Details_CommissionsTotal, typeof(System.Int32)));
            _PropertyDescriptors.Add("sc_Details_CommissionsChristmasClubTotal", new FieldDescriptor(SalesCompensationExportViewBOFieldNames.sc_Details_CommissionsChristmasClubTotal, typeof(System.Int32)));
            _PropertyDescriptors.Add("sc_SalesPersonDrawBalanceAdjustmentAmountSum", new FieldDescriptor(SalesCompensationExportViewBOFieldNames.sc_SalesPersonDrawBalanceAdjustmentAmountSum, typeof(System.Int32)));
            _PropertyDescriptors.Add("sc_SalesPersonPreviousDrawBalanceAdjustmentAmountSum", new FieldDescriptor(SalesCompensationExportViewBOFieldNames.sc_SalesPersonPreviousDrawBalanceAdjustmentAmountSum, typeof(System.Int32)));
            _PropertyDescriptors.Add("sc_PayrollDrawMinusAdjustmentAmount", new FieldDescriptor(SalesCompensationExportViewBOFieldNames.sc_PayrollDrawMinusAdjustmentAmount, typeof(System.Int32)));
            _PropertyDescriptors.Add("sc_PayrollSalaryToIncludeCommissionsAmount", new FieldDescriptor(SalesCompensationExportViewBOFieldNames.sc_PayrollSalaryToIncludeCommissionsAmount, typeof(System.Decimal)));
            _PropertyDescriptors.Add("sc_Details_SalesPersonSpiffsApplyToDrawBalanceTotal", new FieldDescriptor(SalesCompensationExportViewBOFieldNames.sc_Details_SalesPersonSpiffsApplyToDrawBalanceTotal, typeof(System.Int32)));
            _PropertyDescriptors.Add("sc_ChristmasClubAdjustmentAmount", new FieldDescriptor(SalesCompensationExportViewBOFieldNames.sc_ChristmasClubAdjustmentAmount, typeof(System.Decimal)));
            _PropertyDescriptors.Add("sc_sp_InactiveDate", new FieldDescriptor(SalesCompensationExportViewBOFieldNames.sc_sp_InactiveDate, typeof(System.DateTime)));

            _AllFieldsList = new List<string>(35);
            _AllFieldsList.Add("sc_PK");
            _AllFieldsList.Add("sc_PayrollDate");
            _AllFieldsList.Add("sc_PayrollDrawBalanceAdjustmentAmount");
            _AllFieldsList.Add("sc_PayrollHours");
            _AllFieldsList.Add("sc_PayrollWagePerHour");
            _AllFieldsList.Add("sc_PayrollHourlyWageTotal");
            _AllFieldsList.Add("sc_DrawBalanceAdjustmentAmount");
            _AllFieldsList.Add("sc_Note");
            _AllFieldsList.Add("sc_sp_PK");
            _AllFieldsList.Add("sc_sp_FirstName");
            _AllFieldsList.Add("sc_sp_LastName");
            _AllFieldsList.Add("sc_sp_DisplayName");
            _AllFieldsList.Add("sc_sp_EmployeeNumber");
            _AllFieldsList.Add("sc_sp_EmailAddress");
            _AllFieldsList.Add("sc_sp_loc_PK");
            _AllFieldsList.Add("sc_sp_loc_Description");
            _AllFieldsList.Add("sc_IsDoNotApplyPayrollDrawBalanceAdjustmentAmount");
            _AllFieldsList.Add("sc_PayrollSalaryAmount");
            _AllFieldsList.Add("sc_PayrollTrainingSalaryAmount");
            _AllFieldsList.Add("sc_PayrollBasePayDescription");
            _AllFieldsList.Add("sc_PayrollBasePay");
            _AllFieldsList.Add("sc_PayrollGrossPay");
            _AllFieldsList.Add("sc_Details_ARTotal");
            _AllFieldsList.Add("sc_Details_SpiffTotal");
            _AllFieldsList.Add("sc_Details_MonthEndSpiffTotal");
            _AllFieldsList.Add("sc_Details_SalesPersonCommissionsChristmasClubBalance");
            _AllFieldsList.Add("sc_Details_CommissionsTotal");
            _AllFieldsList.Add("sc_Details_CommissionsChristmasClubTotal");
            _AllFieldsList.Add("sc_SalesPersonDrawBalanceAdjustmentAmountSum");
            _AllFieldsList.Add("sc_SalesPersonPreviousDrawBalanceAdjustmentAmountSum");
            _AllFieldsList.Add("sc_PayrollDrawMinusAdjustmentAmount");
            _AllFieldsList.Add("sc_PayrollSalaryToIncludeCommissionsAmount");
            _AllFieldsList.Add("sc_Details_SalesPersonSpiffsApplyToDrawBalanceTotal");
            _AllFieldsList.Add("sc_ChristmasClubAdjustmentAmount");
            _AllFieldsList.Add("sc_sp_InactiveDate");

            _FieldDbTypes = new Dictionary<string, DbType>(35);
            _FieldDbTypes.Add("sc_PK", DbType.Int32);
            _FieldDbTypes.Add("sc_PayrollDate", DbType.DateTime);
            _FieldDbTypes.Add("sc_PayrollDrawBalanceAdjustmentAmount", DbType.Currency);
            _FieldDbTypes.Add("sc_PayrollHours", DbType.Single);
            _FieldDbTypes.Add("sc_PayrollWagePerHour", DbType.Currency);
            _FieldDbTypes.Add("sc_PayrollHourlyWageTotal", DbType.Single);
            _FieldDbTypes.Add("sc_DrawBalanceAdjustmentAmount", DbType.Currency);
            _FieldDbTypes.Add("sc_Note", DbType.String);
            _FieldDbTypes.Add("sc_sp_PK", DbType.Int32);
            _FieldDbTypes.Add("sc_sp_FirstName", DbType.String);
            _FieldDbTypes.Add("sc_sp_LastName", DbType.String);
            _FieldDbTypes.Add("sc_sp_DisplayName", DbType.String);
            _FieldDbTypes.Add("sc_sp_EmployeeNumber", DbType.String);
            _FieldDbTypes.Add("sc_sp_EmailAddress", DbType.String);
            _FieldDbTypes.Add("sc_sp_loc_PK", DbType.Int32);
            _FieldDbTypes.Add("sc_sp_loc_Description", DbType.String);
            _FieldDbTypes.Add("sc_IsDoNotApplyPayrollDrawBalanceAdjustmentAmount", DbType.Boolean);
            _FieldDbTypes.Add("sc_PayrollSalaryAmount", DbType.Currency);
            _FieldDbTypes.Add("sc_PayrollTrainingSalaryAmount", DbType.Currency);
            _FieldDbTypes.Add("sc_PayrollBasePayDescription", DbType.AnsiString);
            _FieldDbTypes.Add("sc_PayrollBasePay", DbType.Int32);
            _FieldDbTypes.Add("sc_PayrollGrossPay", DbType.Int32);
            _FieldDbTypes.Add("sc_Details_ARTotal", DbType.Int32);
            _FieldDbTypes.Add("sc_Details_SpiffTotal", DbType.Int32);
            _FieldDbTypes.Add("sc_Details_MonthEndSpiffTotal", DbType.Int32);
            _FieldDbTypes.Add("sc_Details_SalesPersonCommissionsChristmasClubBalance", DbType.Int32);
            _FieldDbTypes.Add("sc_Details_CommissionsTotal", DbType.Int32);
            _FieldDbTypes.Add("sc_Details_CommissionsChristmasClubTotal", DbType.Int32);
            _FieldDbTypes.Add("sc_SalesPersonDrawBalanceAdjustmentAmountSum", DbType.Int32);
            _FieldDbTypes.Add("sc_SalesPersonPreviousDrawBalanceAdjustmentAmountSum", DbType.Int32);
            _FieldDbTypes.Add("sc_PayrollDrawMinusAdjustmentAmount", DbType.Int32);
            _FieldDbTypes.Add("sc_PayrollSalaryToIncludeCommissionsAmount", DbType.Currency);
            _FieldDbTypes.Add("sc_Details_SalesPersonSpiffsApplyToDrawBalanceTotal", DbType.Int32);
            _FieldDbTypes.Add("sc_ChristmasClubAdjustmentAmount", DbType.Currency);
            _FieldDbTypes.Add("sc_sp_InactiveDate", DbType.DateTime);

            _FieldEnums = new BusinessLayerFieldEnumDictionary(36);
            _FieldEnums.Add("sc_PK", SalesCompensationExportViewBOFieldNames.sc_PK);
            _FieldEnums.Add("sc_PayrollDate", SalesCompensationExportViewBOFieldNames.sc_PayrollDate);
            _FieldEnums.Add("sc_PayrollDrawBalanceAdjustmentAmount", SalesCompensationExportViewBOFieldNames.sc_PayrollDrawBalanceAdjustmentAmount);
            _FieldEnums.Add("sc_PayrollHours", SalesCompensationExportViewBOFieldNames.sc_PayrollHours);
            _FieldEnums.Add("sc_PayrollWagePerHour", SalesCompensationExportViewBOFieldNames.sc_PayrollWagePerHour);
            _FieldEnums.Add("sc_PayrollHourlyWageTotal", SalesCompensationExportViewBOFieldNames.sc_PayrollHourlyWageTotal);
            _FieldEnums.Add("sc_DrawBalanceAdjustmentAmount", SalesCompensationExportViewBOFieldNames.sc_DrawBalanceAdjustmentAmount);
            _FieldEnums.Add("sc_Note", SalesCompensationExportViewBOFieldNames.sc_Note);
            _FieldEnums.Add("sc_sp_PK", SalesCompensationExportViewBOFieldNames.sc_sp_PK);
            _FieldEnums.Add("sc_sp_FirstName", SalesCompensationExportViewBOFieldNames.sc_sp_FirstName);
            _FieldEnums.Add("sc_sp_LastName", SalesCompensationExportViewBOFieldNames.sc_sp_LastName);
            _FieldEnums.Add("sc_sp_DisplayName", SalesCompensationExportViewBOFieldNames.sc_sp_DisplayName);
            _FieldEnums.Add("sc_sp_EmployeeNumber", SalesCompensationExportViewBOFieldNames.sc_sp_EmployeeNumber);
            _FieldEnums.Add("sc_sp_EmailAddress", SalesCompensationExportViewBOFieldNames.sc_sp_EmailAddress);
            _FieldEnums.Add("sc_sp_loc_PK", SalesCompensationExportViewBOFieldNames.sc_sp_loc_PK);
            _FieldEnums.Add("sc_sp_loc_Description", SalesCompensationExportViewBOFieldNames.sc_sp_loc_Description);
            _FieldEnums.Add("sc_IsDoNotApplyPayrollDrawBalanceAdjustmentAmount", SalesCompensationExportViewBOFieldNames.sc_IsDoNotApplyPayrollDrawBalanceAdjustmentAmount);
            _FieldEnums.Add("sc_PayrollSalaryAmount", SalesCompensationExportViewBOFieldNames.sc_PayrollSalaryAmount);
            _FieldEnums.Add("sc_PayrollTrainingSalaryAmount", SalesCompensationExportViewBOFieldNames.sc_PayrollTrainingSalaryAmount);
            _FieldEnums.Add("sc_PayrollBasePayDescription", SalesCompensationExportViewBOFieldNames.sc_PayrollBasePayDescription);
            _FieldEnums.Add("sc_PayrollBasePay", SalesCompensationExportViewBOFieldNames.sc_PayrollBasePay);
            _FieldEnums.Add("sc_PayrollGrossPay", SalesCompensationExportViewBOFieldNames.sc_PayrollGrossPay);
            _FieldEnums.Add("sc_Details_ARTotal", SalesCompensationExportViewBOFieldNames.sc_Details_ARTotal);
            _FieldEnums.Add("sc_Details_SpiffTotal", SalesCompensationExportViewBOFieldNames.sc_Details_SpiffTotal);
            _FieldEnums.Add("sc_Details_MonthEndSpiffTotal", SalesCompensationExportViewBOFieldNames.sc_Details_MonthEndSpiffTotal);
            _FieldEnums.Add("sc_Details_SalesPersonCommissionsChristmasClubBalance", SalesCompensationExportViewBOFieldNames.sc_Details_SalesPersonCommissionsChristmasClubBalance);
            _FieldEnums.Add("sc_Details_CommissionsTotal", SalesCompensationExportViewBOFieldNames.sc_Details_CommissionsTotal);
            _FieldEnums.Add("sc_Details_CommissionsChristmasClubTotal", SalesCompensationExportViewBOFieldNames.sc_Details_CommissionsChristmasClubTotal);
            _FieldEnums.Add("sc_SalesPersonDrawBalanceAdjustmentAmountSum", SalesCompensationExportViewBOFieldNames.sc_SalesPersonDrawBalanceAdjustmentAmountSum);
            _FieldEnums.Add("sc_SalesPersonPreviousDrawBalanceAdjustmentAmountSum", SalesCompensationExportViewBOFieldNames.sc_SalesPersonPreviousDrawBalanceAdjustmentAmountSum);
            _FieldEnums.Add("sc_PayrollDrawMinusAdjustmentAmount", SalesCompensationExportViewBOFieldNames.sc_PayrollDrawMinusAdjustmentAmount);
            _FieldEnums.Add("sc_PayrollSalaryToIncludeCommissionsAmount", SalesCompensationExportViewBOFieldNames.sc_PayrollSalaryToIncludeCommissionsAmount);
            _FieldEnums.Add("sc_Details_SalesPersonSpiffsApplyToDrawBalanceTotal", SalesCompensationExportViewBOFieldNames.sc_Details_SalesPersonSpiffsApplyToDrawBalanceTotal);
            _FieldEnums.Add("sc_ChristmasClubAdjustmentAmount", SalesCompensationExportViewBOFieldNames.sc_ChristmasClubAdjustmentAmount);
            _FieldEnums.Add("sc_sp_InactiveDate", SalesCompensationExportViewBOFieldNames.sc_sp_InactiveDate);
            _FieldEnums.Add("CUSTOM_FIELD", SalesCompensationExportViewBOFieldNames.CUSTOM_FIELD);

            _FieldLengths = new Dictionary<string, int>(35);
            _FieldLengths.Add("sc_PK", 0);
            _FieldLengths.Add("sc_PayrollDate", 0);
            _FieldLengths.Add("sc_PayrollDrawBalanceAdjustmentAmount", 0);
            _FieldLengths.Add("sc_PayrollHours", 0);
            _FieldLengths.Add("sc_PayrollWagePerHour", 0);
            _FieldLengths.Add("sc_PayrollHourlyWageTotal", 0);
            _FieldLengths.Add("sc_DrawBalanceAdjustmentAmount", 0);
            _FieldLengths.Add("sc_Note", -1);
            _FieldLengths.Add("sc_sp_PK", 0);
            _FieldLengths.Add("sc_sp_FirstName", 50);
            _FieldLengths.Add("sc_sp_LastName", 50);
            _FieldLengths.Add("sc_sp_DisplayName", 101);
            _FieldLengths.Add("sc_sp_EmployeeNumber", 50);
            _FieldLengths.Add("sc_sp_EmailAddress", 50);
            _FieldLengths.Add("sc_sp_loc_PK", 0);
            _FieldLengths.Add("sc_sp_loc_Description", 50);
            _FieldLengths.Add("sc_IsDoNotApplyPayrollDrawBalanceAdjustmentAmount", 0);
            _FieldLengths.Add("sc_PayrollSalaryAmount", 0);
            _FieldLengths.Add("sc_PayrollTrainingSalaryAmount", 0);
            _FieldLengths.Add("sc_PayrollBasePayDescription", 7);
            _FieldLengths.Add("sc_PayrollBasePay", 0);
            _FieldLengths.Add("sc_PayrollGrossPay", 0);
            _FieldLengths.Add("sc_Details_ARTotal", 0);
            _FieldLengths.Add("sc_Details_SpiffTotal", 0);
            _FieldLengths.Add("sc_Details_MonthEndSpiffTotal", 0);
            _FieldLengths.Add("sc_Details_SalesPersonCommissionsChristmasClubBalance", 0);
            _FieldLengths.Add("sc_Details_CommissionsTotal", 0);
            _FieldLengths.Add("sc_Details_CommissionsChristmasClubTotal", 0);
            _FieldLengths.Add("sc_SalesPersonDrawBalanceAdjustmentAmountSum", 0);
            _FieldLengths.Add("sc_SalesPersonPreviousDrawBalanceAdjustmentAmountSum", 0);
            _FieldLengths.Add("sc_PayrollDrawMinusAdjustmentAmount", 0);
            _FieldLengths.Add("sc_PayrollSalaryToIncludeCommissionsAmount", 0);
            _FieldLengths.Add("sc_Details_SalesPersonSpiffsApplyToDrawBalanceTotal", 0);
            _FieldLengths.Add("sc_ChristmasClubAdjustmentAmount", 0);
            _FieldLengths.Add("sc_sp_InactiveDate", 0);

            _FieldNativeDbTypes = new Dictionary<string, int>(35);
            _FieldNativeDbTypes.Add("sc_PK", (int)System.Data.SqlDbType.Int);
            _FieldNativeDbTypes.Add("sc_PayrollDate", (int)System.Data.SqlDbType.DateTime);
            _FieldNativeDbTypes.Add("sc_PayrollDrawBalanceAdjustmentAmount", (int)System.Data.SqlDbType.Money);
            _FieldNativeDbTypes.Add("sc_PayrollHours", (int)System.Data.SqlDbType.Real);
            _FieldNativeDbTypes.Add("sc_PayrollWagePerHour", (int)System.Data.SqlDbType.Money);
            _FieldNativeDbTypes.Add("sc_PayrollHourlyWageTotal", (int)System.Data.SqlDbType.Real);
            _FieldNativeDbTypes.Add("sc_DrawBalanceAdjustmentAmount", (int)System.Data.SqlDbType.Money);
            _FieldNativeDbTypes.Add("sc_Note", (int)System.Data.SqlDbType.NVarChar);
            _FieldNativeDbTypes.Add("sc_sp_PK", (int)System.Data.SqlDbType.Int);
            _FieldNativeDbTypes.Add("sc_sp_FirstName", (int)System.Data.SqlDbType.NVarChar);
            _FieldNativeDbTypes.Add("sc_sp_LastName", (int)System.Data.SqlDbType.NVarChar);
            _FieldNativeDbTypes.Add("sc_sp_DisplayName", (int)System.Data.SqlDbType.NVarChar);
            _FieldNativeDbTypes.Add("sc_sp_EmployeeNumber", (int)System.Data.SqlDbType.NVarChar);
            _FieldNativeDbTypes.Add("sc_sp_EmailAddress", (int)System.Data.SqlDbType.NVarChar);
            _FieldNativeDbTypes.Add("sc_sp_loc_PK", (int)System.Data.SqlDbType.Int);
            _FieldNativeDbTypes.Add("sc_sp_loc_Description", (int)System.Data.SqlDbType.NVarChar);
            _FieldNativeDbTypes.Add("sc_IsDoNotApplyPayrollDrawBalanceAdjustmentAmount", (int)System.Data.SqlDbType.Bit);
            _FieldNativeDbTypes.Add("sc_PayrollSalaryAmount", (int)System.Data.SqlDbType.Money);
            _FieldNativeDbTypes.Add("sc_PayrollTrainingSalaryAmount", (int)System.Data.SqlDbType.Money);
            _FieldNativeDbTypes.Add("sc_PayrollBasePayDescription", (int)System.Data.SqlDbType.VarChar);
            _FieldNativeDbTypes.Add("sc_PayrollBasePay", (int)System.Data.SqlDbType.Int);
            _FieldNativeDbTypes.Add("sc_PayrollGrossPay", (int)System.Data.SqlDbType.Int);
            _FieldNativeDbTypes.Add("sc_Details_ARTotal", (int)System.Data.SqlDbType.Int);
            _FieldNativeDbTypes.Add("sc_Details_SpiffTotal", (int)System.Data.SqlDbType.Int);
            _FieldNativeDbTypes.Add("sc_Details_MonthEndSpiffTotal", (int)System.Data.SqlDbType.Int);
            _FieldNativeDbTypes.Add("sc_Details_SalesPersonCommissionsChristmasClubBalance", (int)System.Data.SqlDbType.Int);
            _FieldNativeDbTypes.Add("sc_Details_CommissionsTotal", (int)System.Data.SqlDbType.Int);
            _FieldNativeDbTypes.Add("sc_Details_CommissionsChristmasClubTotal", (int)System.Data.SqlDbType.Int);
            _FieldNativeDbTypes.Add("sc_SalesPersonDrawBalanceAdjustmentAmountSum", (int)System.Data.SqlDbType.Int);
            _FieldNativeDbTypes.Add("sc_SalesPersonPreviousDrawBalanceAdjustmentAmountSum", (int)System.Data.SqlDbType.Int);
            _FieldNativeDbTypes.Add("sc_PayrollDrawMinusAdjustmentAmount", (int)System.Data.SqlDbType.Int);
            _FieldNativeDbTypes.Add("sc_PayrollSalaryToIncludeCommissionsAmount", (int)System.Data.SqlDbType.Money);
            _FieldNativeDbTypes.Add("sc_Details_SalesPersonSpiffsApplyToDrawBalanceTotal", (int)System.Data.SqlDbType.Int);
            _FieldNativeDbTypes.Add("sc_ChristmasClubAdjustmentAmount", (int)System.Data.SqlDbType.Money);
            _FieldNativeDbTypes.Add("sc_sp_InactiveDate", (int)System.Data.SqlDbType.DateTime);

            _FieldPermissionKeys = new Dictionary<string, string>(35);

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
        /// A PropertyDescriptor class used to Get and Set the value of fields within the SalesCompensationExportViewBO business object.
        /// </summary>
        private class FieldDescriptor :
        MicroFour.StrataFrame.Business.FieldPropertyDescriptor<SalesCompensationExportViewBOFieldNames>
        {
            public FieldDescriptor(SalesCompensationExportViewBOFieldNames field, Type fieldType) :
                base(field, fieldType) { }
            private static Type _ComponentType = typeof(SalesCompensationExportViewBO);
            public override object GetValue(object component)
            {
                switch (this.Field)
                {
                    case SalesCompensationExportViewBOFieldNames.sc_PK:
                        return ((SalesCompensationExportViewBO)component).sc_PK;
                    case SalesCompensationExportViewBOFieldNames.sc_PayrollDate:
                        return ((SalesCompensationExportViewBO)component).sc_PayrollDate;
                    case SalesCompensationExportViewBOFieldNames.sc_PayrollDrawBalanceAdjustmentAmount:
                        return ((SalesCompensationExportViewBO)component).sc_PayrollDrawBalanceAdjustmentAmount;
                    case SalesCompensationExportViewBOFieldNames.sc_PayrollHours:
                        return ((SalesCompensationExportViewBO)component).sc_PayrollHours;
                    case SalesCompensationExportViewBOFieldNames.sc_PayrollWagePerHour:
                        return ((SalesCompensationExportViewBO)component).sc_PayrollWagePerHour;
                    case SalesCompensationExportViewBOFieldNames.sc_PayrollHourlyWageTotal:
                        return ((SalesCompensationExportViewBO)component).sc_PayrollHourlyWageTotal;
                    case SalesCompensationExportViewBOFieldNames.sc_DrawBalanceAdjustmentAmount:
                        return ((SalesCompensationExportViewBO)component).sc_DrawBalanceAdjustmentAmount;
                    case SalesCompensationExportViewBOFieldNames.sc_Note:
                        return ((SalesCompensationExportViewBO)component).sc_Note;
                    case SalesCompensationExportViewBOFieldNames.sc_sp_PK:
                        return ((SalesCompensationExportViewBO)component).sc_sp_PK;
                    case SalesCompensationExportViewBOFieldNames.sc_sp_FirstName:
                        return ((SalesCompensationExportViewBO)component).sc_sp_FirstName;
                    case SalesCompensationExportViewBOFieldNames.sc_sp_LastName:
                        return ((SalesCompensationExportViewBO)component).sc_sp_LastName;
                    case SalesCompensationExportViewBOFieldNames.sc_sp_DisplayName:
                        return ((SalesCompensationExportViewBO)component).sc_sp_DisplayName;
                    case SalesCompensationExportViewBOFieldNames.sc_sp_EmployeeNumber:
                        return ((SalesCompensationExportViewBO)component).sc_sp_EmployeeNumber;
                    case SalesCompensationExportViewBOFieldNames.sc_sp_EmailAddress:
                        return ((SalesCompensationExportViewBO)component).sc_sp_EmailAddress;
                    case SalesCompensationExportViewBOFieldNames.sc_sp_loc_PK:
                        return ((SalesCompensationExportViewBO)component).sc_sp_loc_PK;
                    case SalesCompensationExportViewBOFieldNames.sc_sp_loc_Description:
                        return ((SalesCompensationExportViewBO)component).sc_sp_loc_Description;
                    case SalesCompensationExportViewBOFieldNames.sc_IsDoNotApplyPayrollDrawBalanceAdjustmentAmount:
                        return ((SalesCompensationExportViewBO)component).sc_IsDoNotApplyPayrollDrawBalanceAdjustmentAmount;
                    case SalesCompensationExportViewBOFieldNames.sc_PayrollSalaryAmount:
                        return ((SalesCompensationExportViewBO)component).sc_PayrollSalaryAmount;
                    case SalesCompensationExportViewBOFieldNames.sc_PayrollTrainingSalaryAmount:
                        return ((SalesCompensationExportViewBO)component).sc_PayrollTrainingSalaryAmount;
                    case SalesCompensationExportViewBOFieldNames.sc_PayrollBasePayDescription:
                        return ((SalesCompensationExportViewBO)component).sc_PayrollBasePayDescription;
                    case SalesCompensationExportViewBOFieldNames.sc_PayrollBasePay:
                        return ((SalesCompensationExportViewBO)component).sc_PayrollBasePay;
                    case SalesCompensationExportViewBOFieldNames.sc_PayrollGrossPay:
                        return ((SalesCompensationExportViewBO)component).sc_PayrollGrossPay;
                    case SalesCompensationExportViewBOFieldNames.sc_Details_ARTotal:
                        return ((SalesCompensationExportViewBO)component).sc_Details_ARTotal;
                    case SalesCompensationExportViewBOFieldNames.sc_Details_SpiffTotal:
                        return ((SalesCompensationExportViewBO)component).sc_Details_SpiffTotal;
                    case SalesCompensationExportViewBOFieldNames.sc_Details_MonthEndSpiffTotal:
                        return ((SalesCompensationExportViewBO)component).sc_Details_MonthEndSpiffTotal;
                    case SalesCompensationExportViewBOFieldNames.sc_Details_SalesPersonCommissionsChristmasClubBalance:
                        return ((SalesCompensationExportViewBO)component).sc_Details_SalesPersonCommissionsChristmasClubBalance;
                    case SalesCompensationExportViewBOFieldNames.sc_Details_CommissionsTotal:
                        return ((SalesCompensationExportViewBO)component).sc_Details_CommissionsTotal;
                    case SalesCompensationExportViewBOFieldNames.sc_Details_CommissionsChristmasClubTotal:
                        return ((SalesCompensationExportViewBO)component).sc_Details_CommissionsChristmasClubTotal;
                    case SalesCompensationExportViewBOFieldNames.sc_SalesPersonDrawBalanceAdjustmentAmountSum:
                        return ((SalesCompensationExportViewBO)component).sc_SalesPersonDrawBalanceAdjustmentAmountSum;
                    case SalesCompensationExportViewBOFieldNames.sc_SalesPersonPreviousDrawBalanceAdjustmentAmountSum:
                        return ((SalesCompensationExportViewBO)component).sc_SalesPersonPreviousDrawBalanceAdjustmentAmountSum;
                    case SalesCompensationExportViewBOFieldNames.sc_PayrollDrawMinusAdjustmentAmount:
                        return ((SalesCompensationExportViewBO)component).sc_PayrollDrawMinusAdjustmentAmount;
                    case SalesCompensationExportViewBOFieldNames.sc_PayrollSalaryToIncludeCommissionsAmount:
                        return ((SalesCompensationExportViewBO)component).sc_PayrollSalaryToIncludeCommissionsAmount;
                    case SalesCompensationExportViewBOFieldNames.sc_Details_SalesPersonSpiffsApplyToDrawBalanceTotal:
                        return ((SalesCompensationExportViewBO)component).sc_Details_SalesPersonSpiffsApplyToDrawBalanceTotal;
                    case SalesCompensationExportViewBOFieldNames.sc_ChristmasClubAdjustmentAmount:
                        return ((SalesCompensationExportViewBO)component).sc_ChristmasClubAdjustmentAmount;
                    case SalesCompensationExportViewBOFieldNames.sc_sp_InactiveDate:
                        return ((SalesCompensationExportViewBO)component).sc_sp_InactiveDate;
                    default:
                        throw new BusinessLayerException("Field not supported.");
                }
            }
            public override void SetValue(object component, object value)
            {
                switch (this.Field)
                {
                    case SalesCompensationExportViewBOFieldNames.sc_PK:
                        ((SalesCompensationExportViewBO)component).sc_PK = (System.Int32)value;
                        break;
                    case SalesCompensationExportViewBOFieldNames.sc_PayrollDate:
                        ((SalesCompensationExportViewBO)component).sc_PayrollDate = (System.DateTime)value;
                        break;
                    case SalesCompensationExportViewBOFieldNames.sc_PayrollDrawBalanceAdjustmentAmount:
                        ((SalesCompensationExportViewBO)component).sc_PayrollDrawBalanceAdjustmentAmount = (System.Decimal)value;
                        break;
                    case SalesCompensationExportViewBOFieldNames.sc_PayrollHours:
                        ((SalesCompensationExportViewBO)component).sc_PayrollHours = (System.Single)value;
                        break;
                    case SalesCompensationExportViewBOFieldNames.sc_PayrollWagePerHour:
                        ((SalesCompensationExportViewBO)component).sc_PayrollWagePerHour = (System.Decimal)value;
                        break;
                    case SalesCompensationExportViewBOFieldNames.sc_PayrollHourlyWageTotal:
                        ((SalesCompensationExportViewBO)component).sc_PayrollHourlyWageTotal = (System.Single)value;
                        break;
                    case SalesCompensationExportViewBOFieldNames.sc_DrawBalanceAdjustmentAmount:
                        ((SalesCompensationExportViewBO)component).sc_DrawBalanceAdjustmentAmount = (System.Decimal)value;
                        break;
                    case SalesCompensationExportViewBOFieldNames.sc_Note:
                        ((SalesCompensationExportViewBO)component).sc_Note = (System.String)value;
                        break;
                    case SalesCompensationExportViewBOFieldNames.sc_sp_PK:
                        ((SalesCompensationExportViewBO)component).sc_sp_PK = (System.Int32)value;
                        break;
                    case SalesCompensationExportViewBOFieldNames.sc_sp_FirstName:
                        ((SalesCompensationExportViewBO)component).sc_sp_FirstName = (System.String)value;
                        break;
                    case SalesCompensationExportViewBOFieldNames.sc_sp_LastName:
                        ((SalesCompensationExportViewBO)component).sc_sp_LastName = (System.String)value;
                        break;
                    case SalesCompensationExportViewBOFieldNames.sc_sp_DisplayName:
                        ((SalesCompensationExportViewBO)component).sc_sp_DisplayName = (System.String)value;
                        break;
                    case SalesCompensationExportViewBOFieldNames.sc_sp_EmployeeNumber:
                        ((SalesCompensationExportViewBO)component).sc_sp_EmployeeNumber = (System.String)value;
                        break;
                    case SalesCompensationExportViewBOFieldNames.sc_sp_EmailAddress:
                        ((SalesCompensationExportViewBO)component).sc_sp_EmailAddress = (System.String)value;
                        break;
                    case SalesCompensationExportViewBOFieldNames.sc_sp_loc_PK:
                        ((SalesCompensationExportViewBO)component).sc_sp_loc_PK = (System.Int32)value;
                        break;
                    case SalesCompensationExportViewBOFieldNames.sc_sp_loc_Description:
                        ((SalesCompensationExportViewBO)component).sc_sp_loc_Description = (System.String)value;
                        break;
                    case SalesCompensationExportViewBOFieldNames.sc_IsDoNotApplyPayrollDrawBalanceAdjustmentAmount:
                        ((SalesCompensationExportViewBO)component).sc_IsDoNotApplyPayrollDrawBalanceAdjustmentAmount = (System.Boolean)value;
                        break;
                    case SalesCompensationExportViewBOFieldNames.sc_PayrollSalaryAmount:
                        ((SalesCompensationExportViewBO)component).sc_PayrollSalaryAmount = (System.Decimal)value;
                        break;
                    case SalesCompensationExportViewBOFieldNames.sc_PayrollTrainingSalaryAmount:
                        ((SalesCompensationExportViewBO)component).sc_PayrollTrainingSalaryAmount = (System.Decimal)value;
                        break;
                    case SalesCompensationExportViewBOFieldNames.sc_PayrollBasePayDescription:
                        ((SalesCompensationExportViewBO)component).sc_PayrollBasePayDescription = (System.String)value;
                        break;
                    case SalesCompensationExportViewBOFieldNames.sc_PayrollBasePay:
                        ((SalesCompensationExportViewBO)component).sc_PayrollBasePay = (System.Int32)value;
                        break;
                    case SalesCompensationExportViewBOFieldNames.sc_PayrollGrossPay:
                        ((SalesCompensationExportViewBO)component).sc_PayrollGrossPay = (System.Int32)value;
                        break;
                    case SalesCompensationExportViewBOFieldNames.sc_Details_ARTotal:
                        ((SalesCompensationExportViewBO)component).sc_Details_ARTotal = (System.Int32)value;
                        break;
                    case SalesCompensationExportViewBOFieldNames.sc_Details_SpiffTotal:
                        ((SalesCompensationExportViewBO)component).sc_Details_SpiffTotal = (System.Int32)value;
                        break;
                    case SalesCompensationExportViewBOFieldNames.sc_Details_MonthEndSpiffTotal:
                        ((SalesCompensationExportViewBO)component).sc_Details_MonthEndSpiffTotal = (System.Int32)value;
                        break;
                    case SalesCompensationExportViewBOFieldNames.sc_Details_SalesPersonCommissionsChristmasClubBalance:
                        ((SalesCompensationExportViewBO)component).sc_Details_SalesPersonCommissionsChristmasClubBalance = (System.Int32)value;
                        break;
                    case SalesCompensationExportViewBOFieldNames.sc_Details_CommissionsTotal:
                        ((SalesCompensationExportViewBO)component).sc_Details_CommissionsTotal = (System.Int32)value;
                        break;
                    case SalesCompensationExportViewBOFieldNames.sc_Details_CommissionsChristmasClubTotal:
                        ((SalesCompensationExportViewBO)component).sc_Details_CommissionsChristmasClubTotal = (System.Int32)value;
                        break;
                    case SalesCompensationExportViewBOFieldNames.sc_SalesPersonDrawBalanceAdjustmentAmountSum:
                        ((SalesCompensationExportViewBO)component).sc_SalesPersonDrawBalanceAdjustmentAmountSum = (System.Int32)value;
                        break;
                    case SalesCompensationExportViewBOFieldNames.sc_SalesPersonPreviousDrawBalanceAdjustmentAmountSum:
                        ((SalesCompensationExportViewBO)component).sc_SalesPersonPreviousDrawBalanceAdjustmentAmountSum = (System.Int32)value;
                        break;
                    case SalesCompensationExportViewBOFieldNames.sc_PayrollDrawMinusAdjustmentAmount:
                        ((SalesCompensationExportViewBO)component).sc_PayrollDrawMinusAdjustmentAmount = (System.Int32)value;
                        break;
                    case SalesCompensationExportViewBOFieldNames.sc_PayrollSalaryToIncludeCommissionsAmount:
                        ((SalesCompensationExportViewBO)component).sc_PayrollSalaryToIncludeCommissionsAmount = (System.Decimal)value;
                        break;
                    case SalesCompensationExportViewBOFieldNames.sc_Details_SalesPersonSpiffsApplyToDrawBalanceTotal:
                        ((SalesCompensationExportViewBO)component).sc_Details_SalesPersonSpiffsApplyToDrawBalanceTotal = (System.Int32)value;
                        break;
                    case SalesCompensationExportViewBOFieldNames.sc_ChristmasClubAdjustmentAmount:
                        ((SalesCompensationExportViewBO)component).sc_ChristmasClubAdjustmentAmount = (System.Decimal)value;
                        break;
                    case SalesCompensationExportViewBOFieldNames.sc_sp_InactiveDate:
                        ((SalesCompensationExportViewBO)component).sc_sp_InactiveDate = (System.DateTime)value;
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
