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
    partial class SalesCompensationDetailsReportViewBO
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

            this.CheckRulesOnCurrentRow += new CheckRulesOnCurrentRowEventHandler(SalesCompensationDetailsReportViewBO_CheckRulesOnCurrentRow);
            this.SetDefaultValues += new SetDefaultValuesEventHandler(SalesCompensationDetailsReportViewBO_SetDefaultValues);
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
                return "[sc_PK],[sc_PayrollDate],[sc_PayrollDrawBalanceAdjustmentAmount],[sc_PayrollHours],[sc_PayrollWagePerHour],[sc_PayrollHourlyWageTotal],[sc_DrawBalanceAdjustmentAmount],[sc_Note],[sc_sp_PK],[sc_sp_FirstName],[sc_sp_LastName],[sc_sp_DisplayName],[sc_sp_EmployeeNumber],[sc_sp_EmailAddress],[sc_sp_loc_PK],[sc_sp_loc_Description],[scd_PK],[scd_sc_PK],[scd_DealNumber],[scd_CustomerName],[scd_Commission_NewVehicleAmount],[scd_Commission_UsedVehicleAmount],[scd_Commission_ChristmasClubAmount],[scd_SpiffAmount],[scd_ARAmount],[scd_Note],[scd_MonthEndSpiffAmount],[sc_IsDoNotApplyPayrollDrawBalanceAdjustmentAmount],[sc_PayrollSalaryAmount],[sc_PayrollTrainingSalaryAmount],[sc_PayrollBasePayDescription],[sc_PayrollBasePay],[sc_PayrollGrossPay],[sc_Details_ARTotal],[sc_Details_SpiffTotal],[sc_Details_MonthEndSpiffTotal],[sc_Details_SalesPersonCommissionsChristmasClubBalance],[sc_Details_CommissionsTotal],[sc_Details_CommissionsChristmasClubTotal],[sc_SalesPersonDrawBalanceAdjustmentAmountSum],[sc_SalesPersonPreviousDrawBalanceAdjustmentAmountSum],[sc_PayrollDrawMinusAdjustmentAmount],[sc_PayrollSalaryToIncludeCommissionsAmount],[scd_StockNumber],[sc_Details_SalesPersonSpiffsApplyToDrawBalanceTotal],[scd_Commission_SalesAmount],[scd_Commission_SalesGrossAmount],[sc_ChristmasClubAdjustmentAmount],[scd_CreatedAt],[scd_ModifiedAt],[sc_sp_InactiveDate]";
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
                return "SalesCompensationDetailsReportView";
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
new DataColumn("scd_PK", typeof(System.Int32)),
new DataColumn("scd_sc_PK", typeof(System.Int32)),
new DataColumn("scd_DealNumber", typeof(System.String)),
new DataColumn("scd_CustomerName", typeof(System.String)),
new DataColumn("scd_Commission_NewVehicleAmount", typeof(System.Decimal)),
new DataColumn("scd_Commission_UsedVehicleAmount", typeof(System.Decimal)),
new DataColumn("scd_Commission_ChristmasClubAmount", typeof(System.Decimal)),
new DataColumn("scd_SpiffAmount", typeof(System.Decimal)),
new DataColumn("scd_ARAmount", typeof(System.Decimal)),
new DataColumn("scd_Note", typeof(System.String)),
new DataColumn("scd_MonthEndSpiffAmount", typeof(System.Decimal)),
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
new DataColumn("scd_StockNumber", typeof(System.String)),
new DataColumn("sc_Details_SalesPersonSpiffsApplyToDrawBalanceTotal", typeof(System.Int32)),
new DataColumn("scd_Commission_SalesAmount", typeof(System.Decimal)),
new DataColumn("scd_Commission_SalesGrossAmount", typeof(System.Decimal)),
new DataColumn("sc_ChristmasClubAdjustmentAmount", typeof(System.Decimal)),
new DataColumn("scd_CreatedAt", typeof(System.DateTime)),
new DataColumn("scd_ModifiedAt", typeof(System.DateTime)),
new DataColumn("sc_sp_InactiveDate", typeof(System.DateTime))};
        }

        /// <summary>
        /// Adds a broken rule to the business object's collection
        /// </summary>
        protected void AddBrokenRule(SalesCompensationDetailsReportViewBOFieldNames Field, string ErrorMessage)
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
        protected void AddBrokenRuleByKey(SalesCompensationDetailsReportViewBOFieldNames Field, string ErrorMessageKey)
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
                object loValue;
                loValue = this.CurrentRow["sc_PK"];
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
                    this.CurrentRow["sc_PK"] = value;
                }
                else
                {
                    this.CurrentRow["sc_PK"] = DBNull.Value;
                }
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
                object loValue;
                loValue = this.CurrentRow["sc_sp_PK"];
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
                    this.CurrentRow["sc_sp_PK"] = value;
                }
                else
                {
                    this.CurrentRow["sc_sp_PK"] = DBNull.Value;
                }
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
                object loValue;
                loValue = this.CurrentRow["sc_sp_loc_PK"];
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
                    this.CurrentRow["sc_sp_loc_PK"] = value;
                }
                else
                {
                    this.CurrentRow["sc_sp_loc_PK"] = DBNull.Value;
                }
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
                object loValue;
                loValue = this.CurrentRow["scd_PK"];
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
                    this.CurrentRow["scd_PK"] = value;
                }
                else
                {
                    this.CurrentRow["scd_PK"] = DBNull.Value;
                }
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
                object loValue;
                loValue = this.CurrentRow["scd_sc_PK"];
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
                    this.CurrentRow["scd_sc_PK"] = value;
                }
                else
                {
                    this.CurrentRow["scd_sc_PK"] = DBNull.Value;
                }
            }
        }

        /// <summary>
        /// scd_DealNumber
        /// </summary>
        [Browsable(false),
         BusinessFieldDisplayInEditor(),
         Description("scd_DealNumber"),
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
        /// scd_CustomerName
        /// </summary>
        [Browsable(false),
         BusinessFieldDisplayInEditor(),
         Description("scd_CustomerName"),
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
        /// scd_Commission_NewVehicleAmount
        /// </summary>
        [Browsable(false),
         BusinessFieldDisplayInEditor(),
         Description("scd_Commission_NewVehicleAmount"),
         DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
        public System.Decimal scd_Commission_NewVehicleAmount
        {
            get
            {
                object loValue;
                loValue = this.CurrentRow["scd_Commission_NewVehicleAmount"];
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
                    this.CurrentRow["scd_Commission_NewVehicleAmount"] = value;
                }
                else
                {
                    this.CurrentRow["scd_Commission_NewVehicleAmount"] = DBNull.Value;
                }
            }
        }

        /// <summary>
        /// scd_Commission_UsedVehicleAmount
        /// </summary>
        [Browsable(false),
         BusinessFieldDisplayInEditor(),
         Description("scd_Commission_UsedVehicleAmount"),
         DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
        public System.Decimal scd_Commission_UsedVehicleAmount
        {
            get
            {
                object loValue;
                loValue = this.CurrentRow["scd_Commission_UsedVehicleAmount"];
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
                    this.CurrentRow["scd_Commission_UsedVehicleAmount"] = value;
                }
                else
                {
                    this.CurrentRow["scd_Commission_UsedVehicleAmount"] = DBNull.Value;
                }
            }
        }

        /// <summary>
        /// scd_Commission_ChristmasClubAmount
        /// </summary>
        [Browsable(false),
         BusinessFieldDisplayInEditor(),
         Description("scd_Commission_ChristmasClubAmount"),
         DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
        public System.Decimal scd_Commission_ChristmasClubAmount
        {
            get
            {
                object loValue;
                loValue = this.CurrentRow["scd_Commission_ChristmasClubAmount"];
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
                    this.CurrentRow["scd_Commission_ChristmasClubAmount"] = value;
                }
                else
                {
                    this.CurrentRow["scd_Commission_ChristmasClubAmount"] = DBNull.Value;
                }
            }
        }

        /// <summary>
        /// scd_SpiffAmount
        /// </summary>
        [Browsable(false),
         BusinessFieldDisplayInEditor(),
         Description("scd_SpiffAmount"),
         DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
        public System.Decimal scd_SpiffAmount
        {
            get
            {
                object loValue;
                loValue = this.CurrentRow["scd_SpiffAmount"];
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
                    this.CurrentRow["scd_SpiffAmount"] = value;
                }
                else
                {
                    this.CurrentRow["scd_SpiffAmount"] = DBNull.Value;
                }
            }
        }

        /// <summary>
        /// scd_ARAmount
        /// </summary>
        [Browsable(false),
         BusinessFieldDisplayInEditor(),
         Description("scd_ARAmount"),
         DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
        public System.Decimal scd_ARAmount
        {
            get
            {
                object loValue;
                loValue = this.CurrentRow["scd_ARAmount"];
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
                    this.CurrentRow["scd_ARAmount"] = value;
                }
                else
                {
                    this.CurrentRow["scd_ARAmount"] = DBNull.Value;
                }
            }
        }

        /// <summary>
        /// scd_Note
        /// </summary>
        [Browsable(false),
         BusinessFieldDisplayInEditor(),
         Description("scd_Note"),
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
        /// scd_MonthEndSpiffAmount
        /// </summary>
        [Browsable(false),
         BusinessFieldDisplayInEditor(),
         Description("scd_MonthEndSpiffAmount"),
         DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
        public System.Decimal scd_MonthEndSpiffAmount
        {
            get
            {
                object loValue;
                loValue = this.CurrentRow["scd_MonthEndSpiffAmount"];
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
                    this.CurrentRow["scd_MonthEndSpiffAmount"] = value;
                }
                else
                {
                    this.CurrentRow["scd_MonthEndSpiffAmount"] = DBNull.Value;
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
        /// scd_StockNumber
        /// </summary>
        [Browsable(false),
         BusinessFieldDisplayInEditor(),
         Description("scd_StockNumber"),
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
                return (System.Int32)this.CurrentRow["sc_Details_SalesPersonSpiffsApplyToDrawBalanceTotal"];
            }
            set
            {
                this.CurrentRow["sc_Details_SalesPersonSpiffsApplyToDrawBalanceTotal"] = value;
            }
        }

        /// <summary>
        /// scd_Commission_SalesAmount
        /// </summary>
        [Browsable(false),
         BusinessFieldDisplayInEditor(),
         Description("scd_Commission_SalesAmount"),
         DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
        public System.Decimal scd_Commission_SalesAmount
        {
            get
            {
                object loValue;
                loValue = this.CurrentRow["scd_Commission_SalesAmount"];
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
                    this.CurrentRow["scd_Commission_SalesAmount"] = value;
                }
                else
                {
                    this.CurrentRow["scd_Commission_SalesAmount"] = DBNull.Value;
                }
            }
        }

        /// <summary>
        /// scd_Commission_SalesGrossAmount
        /// </summary>
        [Browsable(false),
         BusinessFieldDisplayInEditor(),
         Description("scd_Commission_SalesGrossAmount"),
         DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
        public System.Decimal scd_Commission_SalesGrossAmount
        {
            get
            {
                object loValue;
                loValue = this.CurrentRow["scd_Commission_SalesGrossAmount"];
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
                    this.CurrentRow["scd_Commission_SalesGrossAmount"] = value;
                }
                else
                {
                    this.CurrentRow["scd_Commission_SalesGrossAmount"] = DBNull.Value;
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
                return (System.Decimal)this.CurrentRow["sc_ChristmasClubAdjustmentAmount"];
            }
            set
            {
                this.CurrentRow["sc_ChristmasClubAdjustmentAmount"] = value;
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
        public enum SalesCompensationDetailsReportViewBOFieldNames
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
            scd_PK,
            scd_sc_PK,
            scd_DealNumber,
            scd_CustomerName,
            scd_Commission_NewVehicleAmount,
            scd_Commission_UsedVehicleAmount,
            scd_Commission_ChristmasClubAmount,
            scd_SpiffAmount,
            scd_ARAmount,
            scd_Note,
            scd_MonthEndSpiffAmount,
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
            scd_StockNumber,
            sc_Details_SalesPersonSpiffsApplyToDrawBalanceTotal,
            scd_Commission_SalesAmount,
            scd_Commission_SalesGrossAmount,
            sc_ChristmasClubAdjustmentAmount,
            scd_CreatedAt,
            scd_ModifiedAt,
            sc_sp_InactiveDate,
            CUSTOM_FIELD
        }

        /// <summary>
        /// Gets the System.Type of the enumeration that contains the field names for the business object.
        /// </summary>
        public override System.Type GetFieldEnumType()
        {
            return typeof(SalesCompensationDetailsReportViewBOFieldNames);
        }

        /// <summary>
        /// Creates a new CheckFieldSecurityEventArgs object that can be used with this business object type.
        /// </summary>
        protected override CheckFieldSecurityEventArgsBase CreateNewFieldSecurityEventArgs(System.Enum Field, string CustomField, string PermissionKey, PermissionInfo Perm)
        {
            return new CheckFieldSecurityEventArgs<SalesCompensationDetailsReportViewBOFieldNames>(Field, CustomField, PermissionKey, Perm);
        }

        /// <summary>
        /// Describes a method that will handle the CheckFieldScurity event.
        /// </summary>
        public delegate void CheckFieldSecurityEventHandler(object sender, CheckFieldSecurityEventArgs<SalesCompensationDetailsReportViewBOFieldNames> e);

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
                this.CheckFieldSecurity(this, (CheckFieldSecurityEventArgs<SalesCompensationDetailsReportViewBOFieldNames>)e);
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
        /// Initializes the static members of the SalesCompensationDetailsReportViewBO class.
        /// </summary>
        static SalesCompensationDetailsReportViewBO()
        {
            //-- Create the new shared dictionary and populate it with an 
            //   instance of each property descriptor
            _PropertyDescriptors = new PropertyDescriptorDictionary(56);
            _PropertyDescriptors.Add("sc_PK", new FieldDescriptor(SalesCompensationDetailsReportViewBOFieldNames.sc_PK, typeof(System.Int32)));
            _PropertyDescriptors.Add("sc_PayrollDate", new FieldDescriptor(SalesCompensationDetailsReportViewBOFieldNames.sc_PayrollDate, typeof(System.DateTime)));
            _PropertyDescriptors.Add("sc_PayrollDrawBalanceAdjustmentAmount", new FieldDescriptor(SalesCompensationDetailsReportViewBOFieldNames.sc_PayrollDrawBalanceAdjustmentAmount, typeof(System.Decimal)));
            _PropertyDescriptors.Add("sc_PayrollHours", new FieldDescriptor(SalesCompensationDetailsReportViewBOFieldNames.sc_PayrollHours, typeof(System.Single)));
            _PropertyDescriptors.Add("sc_PayrollWagePerHour", new FieldDescriptor(SalesCompensationDetailsReportViewBOFieldNames.sc_PayrollWagePerHour, typeof(System.Decimal)));
            _PropertyDescriptors.Add("sc_PayrollHourlyWageTotal", new FieldDescriptor(SalesCompensationDetailsReportViewBOFieldNames.sc_PayrollHourlyWageTotal, typeof(System.Single)));
            _PropertyDescriptors.Add("sc_DrawBalanceAdjustmentAmount", new FieldDescriptor(SalesCompensationDetailsReportViewBOFieldNames.sc_DrawBalanceAdjustmentAmount, typeof(System.Decimal)));
            _PropertyDescriptors.Add("sc_Note", new FieldDescriptor(SalesCompensationDetailsReportViewBOFieldNames.sc_Note, typeof(System.String)));
            _PropertyDescriptors.Add("sc_sp_PK", new FieldDescriptor(SalesCompensationDetailsReportViewBOFieldNames.sc_sp_PK, typeof(System.Int32)));
            _PropertyDescriptors.Add("sc_sp_FirstName", new FieldDescriptor(SalesCompensationDetailsReportViewBOFieldNames.sc_sp_FirstName, typeof(System.String)));
            _PropertyDescriptors.Add("sc_sp_LastName", new FieldDescriptor(SalesCompensationDetailsReportViewBOFieldNames.sc_sp_LastName, typeof(System.String)));
            _PropertyDescriptors.Add("sc_sp_DisplayName", new FieldDescriptor(SalesCompensationDetailsReportViewBOFieldNames.sc_sp_DisplayName, typeof(System.String)));
            _PropertyDescriptors.Add("sc_sp_EmployeeNumber", new FieldDescriptor(SalesCompensationDetailsReportViewBOFieldNames.sc_sp_EmployeeNumber, typeof(System.String)));
            _PropertyDescriptors.Add("sc_sp_EmailAddress", new FieldDescriptor(SalesCompensationDetailsReportViewBOFieldNames.sc_sp_EmailAddress, typeof(System.String)));
            _PropertyDescriptors.Add("sc_sp_loc_PK", new FieldDescriptor(SalesCompensationDetailsReportViewBOFieldNames.sc_sp_loc_PK, typeof(System.Int32)));
            _PropertyDescriptors.Add("sc_sp_loc_Description", new FieldDescriptor(SalesCompensationDetailsReportViewBOFieldNames.sc_sp_loc_Description, typeof(System.String)));
            _PropertyDescriptors.Add("scd_PK", new FieldDescriptor(SalesCompensationDetailsReportViewBOFieldNames.scd_PK, typeof(System.Int32)));
            _PropertyDescriptors.Add("scd_sc_PK", new FieldDescriptor(SalesCompensationDetailsReportViewBOFieldNames.scd_sc_PK, typeof(System.Int32)));
            _PropertyDescriptors.Add("scd_DealNumber", new FieldDescriptor(SalesCompensationDetailsReportViewBOFieldNames.scd_DealNumber, typeof(System.String)));
            _PropertyDescriptors.Add("scd_CustomerName", new FieldDescriptor(SalesCompensationDetailsReportViewBOFieldNames.scd_CustomerName, typeof(System.String)));
            _PropertyDescriptors.Add("scd_Commission_NewVehicleAmount", new FieldDescriptor(SalesCompensationDetailsReportViewBOFieldNames.scd_Commission_NewVehicleAmount, typeof(System.Decimal)));
            _PropertyDescriptors.Add("scd_Commission_UsedVehicleAmount", new FieldDescriptor(SalesCompensationDetailsReportViewBOFieldNames.scd_Commission_UsedVehicleAmount, typeof(System.Decimal)));
            _PropertyDescriptors.Add("scd_Commission_ChristmasClubAmount", new FieldDescriptor(SalesCompensationDetailsReportViewBOFieldNames.scd_Commission_ChristmasClubAmount, typeof(System.Decimal)));
            _PropertyDescriptors.Add("scd_SpiffAmount", new FieldDescriptor(SalesCompensationDetailsReportViewBOFieldNames.scd_SpiffAmount, typeof(System.Decimal)));
            _PropertyDescriptors.Add("scd_ARAmount", new FieldDescriptor(SalesCompensationDetailsReportViewBOFieldNames.scd_ARAmount, typeof(System.Decimal)));
            _PropertyDescriptors.Add("scd_Note", new FieldDescriptor(SalesCompensationDetailsReportViewBOFieldNames.scd_Note, typeof(System.String)));
            _PropertyDescriptors.Add("scd_MonthEndSpiffAmount", new FieldDescriptor(SalesCompensationDetailsReportViewBOFieldNames.scd_MonthEndSpiffAmount, typeof(System.Decimal)));
            _PropertyDescriptors.Add("sc_IsDoNotApplyPayrollDrawBalanceAdjustmentAmount", new FieldDescriptor(SalesCompensationDetailsReportViewBOFieldNames.sc_IsDoNotApplyPayrollDrawBalanceAdjustmentAmount, typeof(System.Boolean)));
            _PropertyDescriptors.Add("sc_PayrollSalaryAmount", new FieldDescriptor(SalesCompensationDetailsReportViewBOFieldNames.sc_PayrollSalaryAmount, typeof(System.Decimal)));
            _PropertyDescriptors.Add("sc_PayrollTrainingSalaryAmount", new FieldDescriptor(SalesCompensationDetailsReportViewBOFieldNames.sc_PayrollTrainingSalaryAmount, typeof(System.Decimal)));
            _PropertyDescriptors.Add("sc_PayrollBasePayDescription", new FieldDescriptor(SalesCompensationDetailsReportViewBOFieldNames.sc_PayrollBasePayDescription, typeof(System.String)));
            _PropertyDescriptors.Add("sc_PayrollBasePay", new FieldDescriptor(SalesCompensationDetailsReportViewBOFieldNames.sc_PayrollBasePay, typeof(System.Int32)));
            _PropertyDescriptors.Add("sc_PayrollGrossPay", new FieldDescriptor(SalesCompensationDetailsReportViewBOFieldNames.sc_PayrollGrossPay, typeof(System.Int32)));
            _PropertyDescriptors.Add("sc_Details_ARTotal", new FieldDescriptor(SalesCompensationDetailsReportViewBOFieldNames.sc_Details_ARTotal, typeof(System.Int32)));
            _PropertyDescriptors.Add("sc_Details_SpiffTotal", new FieldDescriptor(SalesCompensationDetailsReportViewBOFieldNames.sc_Details_SpiffTotal, typeof(System.Int32)));
            _PropertyDescriptors.Add("sc_Details_MonthEndSpiffTotal", new FieldDescriptor(SalesCompensationDetailsReportViewBOFieldNames.sc_Details_MonthEndSpiffTotal, typeof(System.Int32)));
            _PropertyDescriptors.Add("sc_Details_SalesPersonCommissionsChristmasClubBalance", new FieldDescriptor(SalesCompensationDetailsReportViewBOFieldNames.sc_Details_SalesPersonCommissionsChristmasClubBalance, typeof(System.Int32)));
            _PropertyDescriptors.Add("sc_Details_CommissionsTotal", new FieldDescriptor(SalesCompensationDetailsReportViewBOFieldNames.sc_Details_CommissionsTotal, typeof(System.Int32)));
            _PropertyDescriptors.Add("sc_Details_CommissionsChristmasClubTotal", new FieldDescriptor(SalesCompensationDetailsReportViewBOFieldNames.sc_Details_CommissionsChristmasClubTotal, typeof(System.Int32)));
            _PropertyDescriptors.Add("sc_SalesPersonDrawBalanceAdjustmentAmountSum", new FieldDescriptor(SalesCompensationDetailsReportViewBOFieldNames.sc_SalesPersonDrawBalanceAdjustmentAmountSum, typeof(System.Int32)));
            _PropertyDescriptors.Add("sc_SalesPersonPreviousDrawBalanceAdjustmentAmountSum", new FieldDescriptor(SalesCompensationDetailsReportViewBOFieldNames.sc_SalesPersonPreviousDrawBalanceAdjustmentAmountSum, typeof(System.Int32)));
            _PropertyDescriptors.Add("sc_PayrollDrawMinusAdjustmentAmount", new FieldDescriptor(SalesCompensationDetailsReportViewBOFieldNames.sc_PayrollDrawMinusAdjustmentAmount, typeof(System.Int32)));
            _PropertyDescriptors.Add("sc_PayrollSalaryToIncludeCommissionsAmount", new FieldDescriptor(SalesCompensationDetailsReportViewBOFieldNames.sc_PayrollSalaryToIncludeCommissionsAmount, typeof(System.Decimal)));
            _PropertyDescriptors.Add("scd_StockNumber", new FieldDescriptor(SalesCompensationDetailsReportViewBOFieldNames.scd_StockNumber, typeof(System.String)));
            _PropertyDescriptors.Add("sc_Details_SalesPersonSpiffsApplyToDrawBalanceTotal", new FieldDescriptor(SalesCompensationDetailsReportViewBOFieldNames.sc_Details_SalesPersonSpiffsApplyToDrawBalanceTotal, typeof(System.Int32)));
            _PropertyDescriptors.Add("scd_Commission_SalesAmount", new FieldDescriptor(SalesCompensationDetailsReportViewBOFieldNames.scd_Commission_SalesAmount, typeof(System.Decimal)));
            _PropertyDescriptors.Add("scd_Commission_SalesGrossAmount", new FieldDescriptor(SalesCompensationDetailsReportViewBOFieldNames.scd_Commission_SalesGrossAmount, typeof(System.Decimal)));
            _PropertyDescriptors.Add("sc_ChristmasClubAdjustmentAmount", new FieldDescriptor(SalesCompensationDetailsReportViewBOFieldNames.sc_ChristmasClubAdjustmentAmount, typeof(System.Decimal)));
            _PropertyDescriptors.Add("scd_CreatedAt", new FieldDescriptor(SalesCompensationDetailsReportViewBOFieldNames.scd_CreatedAt, typeof(System.DateTime)));
            _PropertyDescriptors.Add("scd_ModifiedAt", new FieldDescriptor(SalesCompensationDetailsReportViewBOFieldNames.scd_ModifiedAt, typeof(System.DateTime)));
            _PropertyDescriptors.Add("sc_sp_InactiveDate", new FieldDescriptor(SalesCompensationDetailsReportViewBOFieldNames.sc_sp_InactiveDate, typeof(System.DateTime)));

            _AllFieldsList = new List<string>(51);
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
            _AllFieldsList.Add("scd_PK");
            _AllFieldsList.Add("scd_sc_PK");
            _AllFieldsList.Add("scd_DealNumber");
            _AllFieldsList.Add("scd_CustomerName");
            _AllFieldsList.Add("scd_Commission_NewVehicleAmount");
            _AllFieldsList.Add("scd_Commission_UsedVehicleAmount");
            _AllFieldsList.Add("scd_Commission_ChristmasClubAmount");
            _AllFieldsList.Add("scd_SpiffAmount");
            _AllFieldsList.Add("scd_ARAmount");
            _AllFieldsList.Add("scd_Note");
            _AllFieldsList.Add("scd_MonthEndSpiffAmount");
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
            _AllFieldsList.Add("scd_StockNumber");
            _AllFieldsList.Add("sc_Details_SalesPersonSpiffsApplyToDrawBalanceTotal");
            _AllFieldsList.Add("scd_Commission_SalesAmount");
            _AllFieldsList.Add("scd_Commission_SalesGrossAmount");
            _AllFieldsList.Add("sc_ChristmasClubAdjustmentAmount");
            _AllFieldsList.Add("scd_CreatedAt");
            _AllFieldsList.Add("scd_ModifiedAt");
            _AllFieldsList.Add("sc_sp_InactiveDate");

            _FieldDbTypes = new Dictionary<string, DbType>(51);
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
            _FieldDbTypes.Add("scd_PK", DbType.Int32);
            _FieldDbTypes.Add("scd_sc_PK", DbType.Int32);
            _FieldDbTypes.Add("scd_DealNumber", DbType.String);
            _FieldDbTypes.Add("scd_CustomerName", DbType.String);
            _FieldDbTypes.Add("scd_Commission_NewVehicleAmount", DbType.Currency);
            _FieldDbTypes.Add("scd_Commission_UsedVehicleAmount", DbType.Currency);
            _FieldDbTypes.Add("scd_Commission_ChristmasClubAmount", DbType.Currency);
            _FieldDbTypes.Add("scd_SpiffAmount", DbType.Currency);
            _FieldDbTypes.Add("scd_ARAmount", DbType.Currency);
            _FieldDbTypes.Add("scd_Note", DbType.String);
            _FieldDbTypes.Add("scd_MonthEndSpiffAmount", DbType.Currency);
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
            _FieldDbTypes.Add("scd_StockNumber", DbType.String);
            _FieldDbTypes.Add("sc_Details_SalesPersonSpiffsApplyToDrawBalanceTotal", DbType.Int32);
            _FieldDbTypes.Add("scd_Commission_SalesAmount", DbType.Currency);
            _FieldDbTypes.Add("scd_Commission_SalesGrossAmount", DbType.Currency);
            _FieldDbTypes.Add("sc_ChristmasClubAdjustmentAmount", DbType.Currency);
            _FieldDbTypes.Add("scd_CreatedAt", DbType.DateTime);
            _FieldDbTypes.Add("scd_ModifiedAt", DbType.DateTime);
            _FieldDbTypes.Add("sc_sp_InactiveDate", DbType.DateTime);

            _FieldEnums = new BusinessLayerFieldEnumDictionary(52);
            _FieldEnums.Add("sc_PK", SalesCompensationDetailsReportViewBOFieldNames.sc_PK);
            _FieldEnums.Add("sc_PayrollDate", SalesCompensationDetailsReportViewBOFieldNames.sc_PayrollDate);
            _FieldEnums.Add("sc_PayrollDrawBalanceAdjustmentAmount", SalesCompensationDetailsReportViewBOFieldNames.sc_PayrollDrawBalanceAdjustmentAmount);
            _FieldEnums.Add("sc_PayrollHours", SalesCompensationDetailsReportViewBOFieldNames.sc_PayrollHours);
            _FieldEnums.Add("sc_PayrollWagePerHour", SalesCompensationDetailsReportViewBOFieldNames.sc_PayrollWagePerHour);
            _FieldEnums.Add("sc_PayrollHourlyWageTotal", SalesCompensationDetailsReportViewBOFieldNames.sc_PayrollHourlyWageTotal);
            _FieldEnums.Add("sc_DrawBalanceAdjustmentAmount", SalesCompensationDetailsReportViewBOFieldNames.sc_DrawBalanceAdjustmentAmount);
            _FieldEnums.Add("sc_Note", SalesCompensationDetailsReportViewBOFieldNames.sc_Note);
            _FieldEnums.Add("sc_sp_PK", SalesCompensationDetailsReportViewBOFieldNames.sc_sp_PK);
            _FieldEnums.Add("sc_sp_FirstName", SalesCompensationDetailsReportViewBOFieldNames.sc_sp_FirstName);
            _FieldEnums.Add("sc_sp_LastName", SalesCompensationDetailsReportViewBOFieldNames.sc_sp_LastName);
            _FieldEnums.Add("sc_sp_DisplayName", SalesCompensationDetailsReportViewBOFieldNames.sc_sp_DisplayName);
            _FieldEnums.Add("sc_sp_EmployeeNumber", SalesCompensationDetailsReportViewBOFieldNames.sc_sp_EmployeeNumber);
            _FieldEnums.Add("sc_sp_EmailAddress", SalesCompensationDetailsReportViewBOFieldNames.sc_sp_EmailAddress);
            _FieldEnums.Add("sc_sp_loc_PK", SalesCompensationDetailsReportViewBOFieldNames.sc_sp_loc_PK);
            _FieldEnums.Add("sc_sp_loc_Description", SalesCompensationDetailsReportViewBOFieldNames.sc_sp_loc_Description);
            _FieldEnums.Add("scd_PK", SalesCompensationDetailsReportViewBOFieldNames.scd_PK);
            _FieldEnums.Add("scd_sc_PK", SalesCompensationDetailsReportViewBOFieldNames.scd_sc_PK);
            _FieldEnums.Add("scd_DealNumber", SalesCompensationDetailsReportViewBOFieldNames.scd_DealNumber);
            _FieldEnums.Add("scd_CustomerName", SalesCompensationDetailsReportViewBOFieldNames.scd_CustomerName);
            _FieldEnums.Add("scd_Commission_NewVehicleAmount", SalesCompensationDetailsReportViewBOFieldNames.scd_Commission_NewVehicleAmount);
            _FieldEnums.Add("scd_Commission_UsedVehicleAmount", SalesCompensationDetailsReportViewBOFieldNames.scd_Commission_UsedVehicleAmount);
            _FieldEnums.Add("scd_Commission_ChristmasClubAmount", SalesCompensationDetailsReportViewBOFieldNames.scd_Commission_ChristmasClubAmount);
            _FieldEnums.Add("scd_SpiffAmount", SalesCompensationDetailsReportViewBOFieldNames.scd_SpiffAmount);
            _FieldEnums.Add("scd_ARAmount", SalesCompensationDetailsReportViewBOFieldNames.scd_ARAmount);
            _FieldEnums.Add("scd_Note", SalesCompensationDetailsReportViewBOFieldNames.scd_Note);
            _FieldEnums.Add("scd_MonthEndSpiffAmount", SalesCompensationDetailsReportViewBOFieldNames.scd_MonthEndSpiffAmount);
            _FieldEnums.Add("sc_IsDoNotApplyPayrollDrawBalanceAdjustmentAmount", SalesCompensationDetailsReportViewBOFieldNames.sc_IsDoNotApplyPayrollDrawBalanceAdjustmentAmount);
            _FieldEnums.Add("sc_PayrollSalaryAmount", SalesCompensationDetailsReportViewBOFieldNames.sc_PayrollSalaryAmount);
            _FieldEnums.Add("sc_PayrollTrainingSalaryAmount", SalesCompensationDetailsReportViewBOFieldNames.sc_PayrollTrainingSalaryAmount);
            _FieldEnums.Add("sc_PayrollBasePayDescription", SalesCompensationDetailsReportViewBOFieldNames.sc_PayrollBasePayDescription);
            _FieldEnums.Add("sc_PayrollBasePay", SalesCompensationDetailsReportViewBOFieldNames.sc_PayrollBasePay);
            _FieldEnums.Add("sc_PayrollGrossPay", SalesCompensationDetailsReportViewBOFieldNames.sc_PayrollGrossPay);
            _FieldEnums.Add("sc_Details_ARTotal", SalesCompensationDetailsReportViewBOFieldNames.sc_Details_ARTotal);
            _FieldEnums.Add("sc_Details_SpiffTotal", SalesCompensationDetailsReportViewBOFieldNames.sc_Details_SpiffTotal);
            _FieldEnums.Add("sc_Details_MonthEndSpiffTotal", SalesCompensationDetailsReportViewBOFieldNames.sc_Details_MonthEndSpiffTotal);
            _FieldEnums.Add("sc_Details_SalesPersonCommissionsChristmasClubBalance", SalesCompensationDetailsReportViewBOFieldNames.sc_Details_SalesPersonCommissionsChristmasClubBalance);
            _FieldEnums.Add("sc_Details_CommissionsTotal", SalesCompensationDetailsReportViewBOFieldNames.sc_Details_CommissionsTotal);
            _FieldEnums.Add("sc_Details_CommissionsChristmasClubTotal", SalesCompensationDetailsReportViewBOFieldNames.sc_Details_CommissionsChristmasClubTotal);
            _FieldEnums.Add("sc_SalesPersonDrawBalanceAdjustmentAmountSum", SalesCompensationDetailsReportViewBOFieldNames.sc_SalesPersonDrawBalanceAdjustmentAmountSum);
            _FieldEnums.Add("sc_SalesPersonPreviousDrawBalanceAdjustmentAmountSum", SalesCompensationDetailsReportViewBOFieldNames.sc_SalesPersonPreviousDrawBalanceAdjustmentAmountSum);
            _FieldEnums.Add("sc_PayrollDrawMinusAdjustmentAmount", SalesCompensationDetailsReportViewBOFieldNames.sc_PayrollDrawMinusAdjustmentAmount);
            _FieldEnums.Add("sc_PayrollSalaryToIncludeCommissionsAmount", SalesCompensationDetailsReportViewBOFieldNames.sc_PayrollSalaryToIncludeCommissionsAmount);
            _FieldEnums.Add("scd_StockNumber", SalesCompensationDetailsReportViewBOFieldNames.scd_StockNumber);
            _FieldEnums.Add("sc_Details_SalesPersonSpiffsApplyToDrawBalanceTotal", SalesCompensationDetailsReportViewBOFieldNames.sc_Details_SalesPersonSpiffsApplyToDrawBalanceTotal);
            _FieldEnums.Add("scd_Commission_SalesAmount", SalesCompensationDetailsReportViewBOFieldNames.scd_Commission_SalesAmount);
            _FieldEnums.Add("scd_Commission_SalesGrossAmount", SalesCompensationDetailsReportViewBOFieldNames.scd_Commission_SalesGrossAmount);
            _FieldEnums.Add("sc_ChristmasClubAdjustmentAmount", SalesCompensationDetailsReportViewBOFieldNames.sc_ChristmasClubAdjustmentAmount);
            _FieldEnums.Add("scd_CreatedAt", SalesCompensationDetailsReportViewBOFieldNames.scd_CreatedAt);
            _FieldEnums.Add("scd_ModifiedAt", SalesCompensationDetailsReportViewBOFieldNames.scd_ModifiedAt);
            _FieldEnums.Add("sc_sp_InactiveDate", SalesCompensationDetailsReportViewBOFieldNames.sc_sp_InactiveDate);
            _FieldEnums.Add("CUSTOM_FIELD", SalesCompensationDetailsReportViewBOFieldNames.CUSTOM_FIELD);

            _FieldLengths = new Dictionary<string, int>(51);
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
            _FieldLengths.Add("scd_PK", 0);
            _FieldLengths.Add("scd_sc_PK", 0);
            _FieldLengths.Add("scd_DealNumber", 50);
            _FieldLengths.Add("scd_CustomerName", 1000);
            _FieldLengths.Add("scd_Commission_NewVehicleAmount", 0);
            _FieldLengths.Add("scd_Commission_UsedVehicleAmount", 0);
            _FieldLengths.Add("scd_Commission_ChristmasClubAmount", 0);
            _FieldLengths.Add("scd_SpiffAmount", 0);
            _FieldLengths.Add("scd_ARAmount", 0);
            _FieldLengths.Add("scd_Note", 1000);
            _FieldLengths.Add("scd_MonthEndSpiffAmount", 0);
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
            _FieldLengths.Add("scd_StockNumber", 1000);
            _FieldLengths.Add("sc_Details_SalesPersonSpiffsApplyToDrawBalanceTotal", 0);
            _FieldLengths.Add("scd_Commission_SalesAmount", 0);
            _FieldLengths.Add("scd_Commission_SalesGrossAmount", 0);
            _FieldLengths.Add("sc_ChristmasClubAdjustmentAmount", 0);
            _FieldLengths.Add("scd_CreatedAt", 0);
            _FieldLengths.Add("scd_ModifiedAt", 0);
            _FieldLengths.Add("sc_sp_InactiveDate", 0);

            _FieldNativeDbTypes = new Dictionary<string, int>(51);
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
            _FieldNativeDbTypes.Add("scd_PK", (int)System.Data.SqlDbType.Int);
            _FieldNativeDbTypes.Add("scd_sc_PK", (int)System.Data.SqlDbType.Int);
            _FieldNativeDbTypes.Add("scd_DealNumber", (int)System.Data.SqlDbType.NVarChar);
            _FieldNativeDbTypes.Add("scd_CustomerName", (int)System.Data.SqlDbType.NVarChar);
            _FieldNativeDbTypes.Add("scd_Commission_NewVehicleAmount", (int)System.Data.SqlDbType.Money);
            _FieldNativeDbTypes.Add("scd_Commission_UsedVehicleAmount", (int)System.Data.SqlDbType.Money);
            _FieldNativeDbTypes.Add("scd_Commission_ChristmasClubAmount", (int)System.Data.SqlDbType.Money);
            _FieldNativeDbTypes.Add("scd_SpiffAmount", (int)System.Data.SqlDbType.Money);
            _FieldNativeDbTypes.Add("scd_ARAmount", (int)System.Data.SqlDbType.Money);
            _FieldNativeDbTypes.Add("scd_Note", (int)System.Data.SqlDbType.NVarChar);
            _FieldNativeDbTypes.Add("scd_MonthEndSpiffAmount", (int)System.Data.SqlDbType.Money);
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
            _FieldNativeDbTypes.Add("scd_StockNumber", (int)System.Data.SqlDbType.NVarChar);
            _FieldNativeDbTypes.Add("sc_Details_SalesPersonSpiffsApplyToDrawBalanceTotal", (int)System.Data.SqlDbType.Int);
            _FieldNativeDbTypes.Add("scd_Commission_SalesAmount", (int)System.Data.SqlDbType.Money);
            _FieldNativeDbTypes.Add("scd_Commission_SalesGrossAmount", (int)System.Data.SqlDbType.Money);
            _FieldNativeDbTypes.Add("sc_ChristmasClubAdjustmentAmount", (int)System.Data.SqlDbType.Money);
            _FieldNativeDbTypes.Add("scd_CreatedAt", (int)System.Data.SqlDbType.DateTime);
            _FieldNativeDbTypes.Add("scd_ModifiedAt", (int)System.Data.SqlDbType.DateTime);
            _FieldNativeDbTypes.Add("sc_sp_InactiveDate", (int)System.Data.SqlDbType.DateTime);

            _FieldPermissionKeys = new Dictionary<string, string>(51);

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
        /// A PropertyDescriptor class used to Get and Set the value of fields within the SalesCompensationDetailsReportViewBO business object.
        /// </summary>
        private class FieldDescriptor :
        MicroFour.StrataFrame.Business.FieldPropertyDescriptor<SalesCompensationDetailsReportViewBOFieldNames>
        {
            public FieldDescriptor(SalesCompensationDetailsReportViewBOFieldNames field, Type fieldType) :
                base(field, fieldType) { }
            private static Type _ComponentType = typeof(SalesCompensationDetailsReportViewBO);
            public override object GetValue(object component)
            {
                switch (this.Field)
                {
                    case SalesCompensationDetailsReportViewBOFieldNames.sc_PK:
                        return ((SalesCompensationDetailsReportViewBO)component).sc_PK;
                    case SalesCompensationDetailsReportViewBOFieldNames.sc_PayrollDate:
                        return ((SalesCompensationDetailsReportViewBO)component).sc_PayrollDate;
                    case SalesCompensationDetailsReportViewBOFieldNames.sc_PayrollDrawBalanceAdjustmentAmount:
                        return ((SalesCompensationDetailsReportViewBO)component).sc_PayrollDrawBalanceAdjustmentAmount;
                    case SalesCompensationDetailsReportViewBOFieldNames.sc_PayrollHours:
                        return ((SalesCompensationDetailsReportViewBO)component).sc_PayrollHours;
                    case SalesCompensationDetailsReportViewBOFieldNames.sc_PayrollWagePerHour:
                        return ((SalesCompensationDetailsReportViewBO)component).sc_PayrollWagePerHour;
                    case SalesCompensationDetailsReportViewBOFieldNames.sc_PayrollHourlyWageTotal:
                        return ((SalesCompensationDetailsReportViewBO)component).sc_PayrollHourlyWageTotal;
                    case SalesCompensationDetailsReportViewBOFieldNames.sc_DrawBalanceAdjustmentAmount:
                        return ((SalesCompensationDetailsReportViewBO)component).sc_DrawBalanceAdjustmentAmount;
                    case SalesCompensationDetailsReportViewBOFieldNames.sc_Note:
                        return ((SalesCompensationDetailsReportViewBO)component).sc_Note;
                    case SalesCompensationDetailsReportViewBOFieldNames.sc_sp_PK:
                        return ((SalesCompensationDetailsReportViewBO)component).sc_sp_PK;
                    case SalesCompensationDetailsReportViewBOFieldNames.sc_sp_FirstName:
                        return ((SalesCompensationDetailsReportViewBO)component).sc_sp_FirstName;
                    case SalesCompensationDetailsReportViewBOFieldNames.sc_sp_LastName:
                        return ((SalesCompensationDetailsReportViewBO)component).sc_sp_LastName;
                    case SalesCompensationDetailsReportViewBOFieldNames.sc_sp_DisplayName:
                        return ((SalesCompensationDetailsReportViewBO)component).sc_sp_DisplayName;
                    case SalesCompensationDetailsReportViewBOFieldNames.sc_sp_EmployeeNumber:
                        return ((SalesCompensationDetailsReportViewBO)component).sc_sp_EmployeeNumber;
                    case SalesCompensationDetailsReportViewBOFieldNames.sc_sp_EmailAddress:
                        return ((SalesCompensationDetailsReportViewBO)component).sc_sp_EmailAddress;
                    case SalesCompensationDetailsReportViewBOFieldNames.sc_sp_loc_PK:
                        return ((SalesCompensationDetailsReportViewBO)component).sc_sp_loc_PK;
                    case SalesCompensationDetailsReportViewBOFieldNames.sc_sp_loc_Description:
                        return ((SalesCompensationDetailsReportViewBO)component).sc_sp_loc_Description;
                    case SalesCompensationDetailsReportViewBOFieldNames.scd_PK:
                        return ((SalesCompensationDetailsReportViewBO)component).scd_PK;
                    case SalesCompensationDetailsReportViewBOFieldNames.scd_sc_PK:
                        return ((SalesCompensationDetailsReportViewBO)component).scd_sc_PK;
                    case SalesCompensationDetailsReportViewBOFieldNames.scd_DealNumber:
                        return ((SalesCompensationDetailsReportViewBO)component).scd_DealNumber;
                    case SalesCompensationDetailsReportViewBOFieldNames.scd_CustomerName:
                        return ((SalesCompensationDetailsReportViewBO)component).scd_CustomerName;
                    case SalesCompensationDetailsReportViewBOFieldNames.scd_Commission_NewVehicleAmount:
                        return ((SalesCompensationDetailsReportViewBO)component).scd_Commission_NewVehicleAmount;
                    case SalesCompensationDetailsReportViewBOFieldNames.scd_Commission_UsedVehicleAmount:
                        return ((SalesCompensationDetailsReportViewBO)component).scd_Commission_UsedVehicleAmount;
                    case SalesCompensationDetailsReportViewBOFieldNames.scd_Commission_ChristmasClubAmount:
                        return ((SalesCompensationDetailsReportViewBO)component).scd_Commission_ChristmasClubAmount;
                    case SalesCompensationDetailsReportViewBOFieldNames.scd_SpiffAmount:
                        return ((SalesCompensationDetailsReportViewBO)component).scd_SpiffAmount;
                    case SalesCompensationDetailsReportViewBOFieldNames.scd_ARAmount:
                        return ((SalesCompensationDetailsReportViewBO)component).scd_ARAmount;
                    case SalesCompensationDetailsReportViewBOFieldNames.scd_Note:
                        return ((SalesCompensationDetailsReportViewBO)component).scd_Note;
                    case SalesCompensationDetailsReportViewBOFieldNames.scd_MonthEndSpiffAmount:
                        return ((SalesCompensationDetailsReportViewBO)component).scd_MonthEndSpiffAmount;
                    case SalesCompensationDetailsReportViewBOFieldNames.sc_IsDoNotApplyPayrollDrawBalanceAdjustmentAmount:
                        return ((SalesCompensationDetailsReportViewBO)component).sc_IsDoNotApplyPayrollDrawBalanceAdjustmentAmount;
                    case SalesCompensationDetailsReportViewBOFieldNames.sc_PayrollSalaryAmount:
                        return ((SalesCompensationDetailsReportViewBO)component).sc_PayrollSalaryAmount;
                    case SalesCompensationDetailsReportViewBOFieldNames.sc_PayrollTrainingSalaryAmount:
                        return ((SalesCompensationDetailsReportViewBO)component).sc_PayrollTrainingSalaryAmount;
                    case SalesCompensationDetailsReportViewBOFieldNames.sc_PayrollBasePayDescription:
                        return ((SalesCompensationDetailsReportViewBO)component).sc_PayrollBasePayDescription;
                    case SalesCompensationDetailsReportViewBOFieldNames.sc_PayrollBasePay:
                        return ((SalesCompensationDetailsReportViewBO)component).sc_PayrollBasePay;
                    case SalesCompensationDetailsReportViewBOFieldNames.sc_PayrollGrossPay:
                        return ((SalesCompensationDetailsReportViewBO)component).sc_PayrollGrossPay;
                    case SalesCompensationDetailsReportViewBOFieldNames.sc_Details_ARTotal:
                        return ((SalesCompensationDetailsReportViewBO)component).sc_Details_ARTotal;
                    case SalesCompensationDetailsReportViewBOFieldNames.sc_Details_SpiffTotal:
                        return ((SalesCompensationDetailsReportViewBO)component).sc_Details_SpiffTotal;
                    case SalesCompensationDetailsReportViewBOFieldNames.sc_Details_MonthEndSpiffTotal:
                        return ((SalesCompensationDetailsReportViewBO)component).sc_Details_MonthEndSpiffTotal;
                    case SalesCompensationDetailsReportViewBOFieldNames.sc_Details_SalesPersonCommissionsChristmasClubBalance:
                        return ((SalesCompensationDetailsReportViewBO)component).sc_Details_SalesPersonCommissionsChristmasClubBalance;
                    case SalesCompensationDetailsReportViewBOFieldNames.sc_Details_CommissionsTotal:
                        return ((SalesCompensationDetailsReportViewBO)component).sc_Details_CommissionsTotal;
                    case SalesCompensationDetailsReportViewBOFieldNames.sc_Details_CommissionsChristmasClubTotal:
                        return ((SalesCompensationDetailsReportViewBO)component).sc_Details_CommissionsChristmasClubTotal;
                    case SalesCompensationDetailsReportViewBOFieldNames.sc_SalesPersonDrawBalanceAdjustmentAmountSum:
                        return ((SalesCompensationDetailsReportViewBO)component).sc_SalesPersonDrawBalanceAdjustmentAmountSum;
                    case SalesCompensationDetailsReportViewBOFieldNames.sc_SalesPersonPreviousDrawBalanceAdjustmentAmountSum:
                        return ((SalesCompensationDetailsReportViewBO)component).sc_SalesPersonPreviousDrawBalanceAdjustmentAmountSum;
                    case SalesCompensationDetailsReportViewBOFieldNames.sc_PayrollDrawMinusAdjustmentAmount:
                        return ((SalesCompensationDetailsReportViewBO)component).sc_PayrollDrawMinusAdjustmentAmount;
                    case SalesCompensationDetailsReportViewBOFieldNames.sc_PayrollSalaryToIncludeCommissionsAmount:
                        return ((SalesCompensationDetailsReportViewBO)component).sc_PayrollSalaryToIncludeCommissionsAmount;
                    case SalesCompensationDetailsReportViewBOFieldNames.scd_StockNumber:
                        return ((SalesCompensationDetailsReportViewBO)component).scd_StockNumber;
                    case SalesCompensationDetailsReportViewBOFieldNames.sc_Details_SalesPersonSpiffsApplyToDrawBalanceTotal:
                        return ((SalesCompensationDetailsReportViewBO)component).sc_Details_SalesPersonSpiffsApplyToDrawBalanceTotal;
                    case SalesCompensationDetailsReportViewBOFieldNames.scd_Commission_SalesAmount:
                        return ((SalesCompensationDetailsReportViewBO)component).scd_Commission_SalesAmount;
                    case SalesCompensationDetailsReportViewBOFieldNames.scd_Commission_SalesGrossAmount:
                        return ((SalesCompensationDetailsReportViewBO)component).scd_Commission_SalesGrossAmount;
                    case SalesCompensationDetailsReportViewBOFieldNames.sc_ChristmasClubAdjustmentAmount:
                        return ((SalesCompensationDetailsReportViewBO)component).sc_ChristmasClubAdjustmentAmount;
                    case SalesCompensationDetailsReportViewBOFieldNames.scd_CreatedAt:
                        return ((SalesCompensationDetailsReportViewBO)component).scd_CreatedAt;
                    case SalesCompensationDetailsReportViewBOFieldNames.scd_ModifiedAt:
                        return ((SalesCompensationDetailsReportViewBO)component).scd_ModifiedAt;
                    case SalesCompensationDetailsReportViewBOFieldNames.sc_sp_InactiveDate:
                        return ((SalesCompensationDetailsReportViewBO)component).sc_sp_InactiveDate;
                    default:
                        throw new BusinessLayerException("Field not supported.");
                }
            }
            public override void SetValue(object component, object value)
            {
                switch (this.Field)
                {
                    case SalesCompensationDetailsReportViewBOFieldNames.sc_PK:
                        ((SalesCompensationDetailsReportViewBO)component).sc_PK = (System.Int32)value;
                        break;
                    case SalesCompensationDetailsReportViewBOFieldNames.sc_PayrollDate:
                        ((SalesCompensationDetailsReportViewBO)component).sc_PayrollDate = (System.DateTime)value;
                        break;
                    case SalesCompensationDetailsReportViewBOFieldNames.sc_PayrollDrawBalanceAdjustmentAmount:
                        ((SalesCompensationDetailsReportViewBO)component).sc_PayrollDrawBalanceAdjustmentAmount = (System.Decimal)value;
                        break;
                    case SalesCompensationDetailsReportViewBOFieldNames.sc_PayrollHours:
                        ((SalesCompensationDetailsReportViewBO)component).sc_PayrollHours = (System.Single)value;
                        break;
                    case SalesCompensationDetailsReportViewBOFieldNames.sc_PayrollWagePerHour:
                        ((SalesCompensationDetailsReportViewBO)component).sc_PayrollWagePerHour = (System.Decimal)value;
                        break;
                    case SalesCompensationDetailsReportViewBOFieldNames.sc_PayrollHourlyWageTotal:
                        ((SalesCompensationDetailsReportViewBO)component).sc_PayrollHourlyWageTotal = (System.Single)value;
                        break;
                    case SalesCompensationDetailsReportViewBOFieldNames.sc_DrawBalanceAdjustmentAmount:
                        ((SalesCompensationDetailsReportViewBO)component).sc_DrawBalanceAdjustmentAmount = (System.Decimal)value;
                        break;
                    case SalesCompensationDetailsReportViewBOFieldNames.sc_Note:
                        ((SalesCompensationDetailsReportViewBO)component).sc_Note = (System.String)value;
                        break;
                    case SalesCompensationDetailsReportViewBOFieldNames.sc_sp_PK:
                        ((SalesCompensationDetailsReportViewBO)component).sc_sp_PK = (System.Int32)value;
                        break;
                    case SalesCompensationDetailsReportViewBOFieldNames.sc_sp_FirstName:
                        ((SalesCompensationDetailsReportViewBO)component).sc_sp_FirstName = (System.String)value;
                        break;
                    case SalesCompensationDetailsReportViewBOFieldNames.sc_sp_LastName:
                        ((SalesCompensationDetailsReportViewBO)component).sc_sp_LastName = (System.String)value;
                        break;
                    case SalesCompensationDetailsReportViewBOFieldNames.sc_sp_DisplayName:
                        ((SalesCompensationDetailsReportViewBO)component).sc_sp_DisplayName = (System.String)value;
                        break;
                    case SalesCompensationDetailsReportViewBOFieldNames.sc_sp_EmployeeNumber:
                        ((SalesCompensationDetailsReportViewBO)component).sc_sp_EmployeeNumber = (System.String)value;
                        break;
                    case SalesCompensationDetailsReportViewBOFieldNames.sc_sp_EmailAddress:
                        ((SalesCompensationDetailsReportViewBO)component).sc_sp_EmailAddress = (System.String)value;
                        break;
                    case SalesCompensationDetailsReportViewBOFieldNames.sc_sp_loc_PK:
                        ((SalesCompensationDetailsReportViewBO)component).sc_sp_loc_PK = (System.Int32)value;
                        break;
                    case SalesCompensationDetailsReportViewBOFieldNames.sc_sp_loc_Description:
                        ((SalesCompensationDetailsReportViewBO)component).sc_sp_loc_Description = (System.String)value;
                        break;
                    case SalesCompensationDetailsReportViewBOFieldNames.scd_PK:
                        ((SalesCompensationDetailsReportViewBO)component).scd_PK = (System.Int32)value;
                        break;
                    case SalesCompensationDetailsReportViewBOFieldNames.scd_sc_PK:
                        ((SalesCompensationDetailsReportViewBO)component).scd_sc_PK = (System.Int32)value;
                        break;
                    case SalesCompensationDetailsReportViewBOFieldNames.scd_DealNumber:
                        ((SalesCompensationDetailsReportViewBO)component).scd_DealNumber = (System.String)value;
                        break;
                    case SalesCompensationDetailsReportViewBOFieldNames.scd_CustomerName:
                        ((SalesCompensationDetailsReportViewBO)component).scd_CustomerName = (System.String)value;
                        break;
                    case SalesCompensationDetailsReportViewBOFieldNames.scd_Commission_NewVehicleAmount:
                        ((SalesCompensationDetailsReportViewBO)component).scd_Commission_NewVehicleAmount = (System.Decimal)value;
                        break;
                    case SalesCompensationDetailsReportViewBOFieldNames.scd_Commission_UsedVehicleAmount:
                        ((SalesCompensationDetailsReportViewBO)component).scd_Commission_UsedVehicleAmount = (System.Decimal)value;
                        break;
                    case SalesCompensationDetailsReportViewBOFieldNames.scd_Commission_ChristmasClubAmount:
                        ((SalesCompensationDetailsReportViewBO)component).scd_Commission_ChristmasClubAmount = (System.Decimal)value;
                        break;
                    case SalesCompensationDetailsReportViewBOFieldNames.scd_SpiffAmount:
                        ((SalesCompensationDetailsReportViewBO)component).scd_SpiffAmount = (System.Decimal)value;
                        break;
                    case SalesCompensationDetailsReportViewBOFieldNames.scd_ARAmount:
                        ((SalesCompensationDetailsReportViewBO)component).scd_ARAmount = (System.Decimal)value;
                        break;
                    case SalesCompensationDetailsReportViewBOFieldNames.scd_Note:
                        ((SalesCompensationDetailsReportViewBO)component).scd_Note = (System.String)value;
                        break;
                    case SalesCompensationDetailsReportViewBOFieldNames.scd_MonthEndSpiffAmount:
                        ((SalesCompensationDetailsReportViewBO)component).scd_MonthEndSpiffAmount = (System.Decimal)value;
                        break;
                    case SalesCompensationDetailsReportViewBOFieldNames.sc_IsDoNotApplyPayrollDrawBalanceAdjustmentAmount:
                        ((SalesCompensationDetailsReportViewBO)component).sc_IsDoNotApplyPayrollDrawBalanceAdjustmentAmount = (System.Boolean)value;
                        break;
                    case SalesCompensationDetailsReportViewBOFieldNames.sc_PayrollSalaryAmount:
                        ((SalesCompensationDetailsReportViewBO)component).sc_PayrollSalaryAmount = (System.Decimal)value;
                        break;
                    case SalesCompensationDetailsReportViewBOFieldNames.sc_PayrollTrainingSalaryAmount:
                        ((SalesCompensationDetailsReportViewBO)component).sc_PayrollTrainingSalaryAmount = (System.Decimal)value;
                        break;
                    case SalesCompensationDetailsReportViewBOFieldNames.sc_PayrollBasePayDescription:
                        ((SalesCompensationDetailsReportViewBO)component).sc_PayrollBasePayDescription = (System.String)value;
                        break;
                    case SalesCompensationDetailsReportViewBOFieldNames.sc_PayrollBasePay:
                        ((SalesCompensationDetailsReportViewBO)component).sc_PayrollBasePay = (System.Int32)value;
                        break;
                    case SalesCompensationDetailsReportViewBOFieldNames.sc_PayrollGrossPay:
                        ((SalesCompensationDetailsReportViewBO)component).sc_PayrollGrossPay = (System.Int32)value;
                        break;
                    case SalesCompensationDetailsReportViewBOFieldNames.sc_Details_ARTotal:
                        ((SalesCompensationDetailsReportViewBO)component).sc_Details_ARTotal = (System.Int32)value;
                        break;
                    case SalesCompensationDetailsReportViewBOFieldNames.sc_Details_SpiffTotal:
                        ((SalesCompensationDetailsReportViewBO)component).sc_Details_SpiffTotal = (System.Int32)value;
                        break;
                    case SalesCompensationDetailsReportViewBOFieldNames.sc_Details_MonthEndSpiffTotal:
                        ((SalesCompensationDetailsReportViewBO)component).sc_Details_MonthEndSpiffTotal = (System.Int32)value;
                        break;
                    case SalesCompensationDetailsReportViewBOFieldNames.sc_Details_SalesPersonCommissionsChristmasClubBalance:
                        ((SalesCompensationDetailsReportViewBO)component).sc_Details_SalesPersonCommissionsChristmasClubBalance = (System.Int32)value;
                        break;
                    case SalesCompensationDetailsReportViewBOFieldNames.sc_Details_CommissionsTotal:
                        ((SalesCompensationDetailsReportViewBO)component).sc_Details_CommissionsTotal = (System.Int32)value;
                        break;
                    case SalesCompensationDetailsReportViewBOFieldNames.sc_Details_CommissionsChristmasClubTotal:
                        ((SalesCompensationDetailsReportViewBO)component).sc_Details_CommissionsChristmasClubTotal = (System.Int32)value;
                        break;
                    case SalesCompensationDetailsReportViewBOFieldNames.sc_SalesPersonDrawBalanceAdjustmentAmountSum:
                        ((SalesCompensationDetailsReportViewBO)component).sc_SalesPersonDrawBalanceAdjustmentAmountSum = (System.Int32)value;
                        break;
                    case SalesCompensationDetailsReportViewBOFieldNames.sc_SalesPersonPreviousDrawBalanceAdjustmentAmountSum:
                        ((SalesCompensationDetailsReportViewBO)component).sc_SalesPersonPreviousDrawBalanceAdjustmentAmountSum = (System.Int32)value;
                        break;
                    case SalesCompensationDetailsReportViewBOFieldNames.sc_PayrollDrawMinusAdjustmentAmount:
                        ((SalesCompensationDetailsReportViewBO)component).sc_PayrollDrawMinusAdjustmentAmount = (System.Int32)value;
                        break;
                    case SalesCompensationDetailsReportViewBOFieldNames.sc_PayrollSalaryToIncludeCommissionsAmount:
                        ((SalesCompensationDetailsReportViewBO)component).sc_PayrollSalaryToIncludeCommissionsAmount = (System.Decimal)value;
                        break;
                    case SalesCompensationDetailsReportViewBOFieldNames.scd_StockNumber:
                        ((SalesCompensationDetailsReportViewBO)component).scd_StockNumber = (System.String)value;
                        break;
                    case SalesCompensationDetailsReportViewBOFieldNames.sc_Details_SalesPersonSpiffsApplyToDrawBalanceTotal:
                        ((SalesCompensationDetailsReportViewBO)component).sc_Details_SalesPersonSpiffsApplyToDrawBalanceTotal = (System.Int32)value;
                        break;
                    case SalesCompensationDetailsReportViewBOFieldNames.scd_Commission_SalesAmount:
                        ((SalesCompensationDetailsReportViewBO)component).scd_Commission_SalesAmount = (System.Decimal)value;
                        break;
                    case SalesCompensationDetailsReportViewBOFieldNames.scd_Commission_SalesGrossAmount:
                        ((SalesCompensationDetailsReportViewBO)component).scd_Commission_SalesGrossAmount = (System.Decimal)value;
                        break;
                    case SalesCompensationDetailsReportViewBOFieldNames.sc_ChristmasClubAdjustmentAmount:
                        ((SalesCompensationDetailsReportViewBO)component).sc_ChristmasClubAdjustmentAmount = (System.Decimal)value;
                        break;
                    case SalesCompensationDetailsReportViewBOFieldNames.scd_CreatedAt:
                        ((SalesCompensationDetailsReportViewBO)component).scd_CreatedAt = (System.DateTime)value;
                        break;
                    case SalesCompensationDetailsReportViewBOFieldNames.scd_ModifiedAt:
                        ((SalesCompensationDetailsReportViewBO)component).scd_ModifiedAt = (System.DateTime)value;
                        break;
                    case SalesCompensationDetailsReportViewBOFieldNames.sc_sp_InactiveDate:
                        ((SalesCompensationDetailsReportViewBO)component).sc_sp_InactiveDate = (System.DateTime)value;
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
