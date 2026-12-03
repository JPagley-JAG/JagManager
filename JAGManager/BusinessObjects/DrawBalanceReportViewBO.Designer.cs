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
    partial class DrawBalanceReportViewBO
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

            this.CheckRulesOnCurrentRow += new CheckRulesOnCurrentRowEventHandler(DrawBalanceReportBO_CheckRulesOnCurrentRow);
            this.SetDefaultValues += new SetDefaultValuesEventHandler(DrawBalanceReportBO_SetDefaultValues);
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
                return "[sp_PK],[sp_DisplayName],[sp_DisplayNameFirstLast],[sp_EmployeeNumber],[sp_InactiveDate],[sp_IsShowOnDrawBalanceReport],[sp_loc_PK],[sp_loc_Description],[sc_PreviousSumOfPDBAA],[sc_PreviousSumOfDBAA],[sc_PreviousDrawBalance],[sc_CurrentSumOfPDBAA],[sc_CurrentSumOfDBAA],[sc_CurrentDrawBalance],[sc_PreviousPayrollDate],[sc_CurrentPayrollDate]";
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
                return "Report_DrawBalanceView";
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
new DataColumn("sp_DisplayName", typeof(System.String)),
new DataColumn("sp_DisplayNameFirstLast", typeof(System.String)),
new DataColumn("sp_EmployeeNumber", typeof(System.String)),
new DataColumn("sp_InactiveDate", typeof(System.DateTime)),
new DataColumn("sp_IsShowOnDrawBalanceReport", typeof(System.Boolean)),
new DataColumn("sp_loc_PK", typeof(System.Int32)),
new DataColumn("sp_loc_Description", typeof(System.String)),
new DataColumn("sc_PreviousSumOfPDBAA", typeof(System.Decimal)),
new DataColumn("sc_PreviousSumOfDBAA", typeof(System.Decimal)),
new DataColumn("sc_PreviousDrawBalance", typeof(System.Decimal)),
new DataColumn("sc_CurrentSumOfPDBAA", typeof(System.Decimal)),
new DataColumn("sc_CurrentSumOfDBAA", typeof(System.Decimal)),
new DataColumn("sc_CurrentDrawBalance", typeof(System.Decimal)),
new DataColumn("sc_PreviousPayrollDate", typeof(System.DateTime)),
new DataColumn("sc_CurrentPayrollDate", typeof(System.DateTime))};
        }

        /// <summary>
        /// Adds a broken rule to the business object's collection
        /// </summary>
        protected void AddBrokenRule(DrawBalanceReportViewBOFieldNames Field, string ErrorMessage)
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
        protected void AddBrokenRuleByKey(DrawBalanceReportViewBOFieldNames Field, string ErrorMessageKey)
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
        /// sp_DisplayNameFirstLast
        /// </summary>
        [Browsable(false),
         BusinessFieldDisplayInEditor(),
         Description("sp_DisplayNameFirstLast"),
         DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
        public System.String sp_DisplayNameFirstLast
        {
            get
            {
                return (System.String)this.CurrentRow["sp_DisplayNameFirstLast"];
            }
            set
            {
                this.CurrentRow["sp_DisplayNameFirstLast"] = value;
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
                return (System.String)this.CurrentRow["sp_EmployeeNumber"];
            }
            set
            {
                this.CurrentRow["sp_EmployeeNumber"] = value;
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
                return (System.DateTime)this.CurrentRow["sp_InactiveDate"];
            }
            set
            {
                this.CurrentRow["sp_InactiveDate"] = value;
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
        /// sc_PreviousSumOfPDBAA
        /// </summary>
        [Browsable(false),
         BusinessFieldDisplayInEditor(),
         Description("sc_PreviousSumOfPDBAA"),
         DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
        public System.Decimal sc_PreviousSumOfPDBAA
        {
            get
            {
                return (System.Decimal)this.CurrentRow["sc_PreviousSumOfPDBAA"];
            }
            set
            {
                this.CurrentRow["sc_PreviousSumOfPDBAA"] = value;
            }
        }

        /// <summary>
        /// sc_PreviousSumOfDBAA
        /// </summary>
        [Browsable(false),
         BusinessFieldDisplayInEditor(),
         Description("sc_PreviousSumOfDBAA"),
         DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
        public System.Decimal sc_PreviousSumOfDBAA
        {
            get
            {
                return (System.Decimal)this.CurrentRow["sc_PreviousSumOfDBAA"];
            }
            set
            {
                this.CurrentRow["sc_PreviousSumOfDBAA"] = value;
            }
        }

        /// <summary>
        /// sc_PreviousDrawBalance
        /// </summary>
        [Browsable(false),
         BusinessFieldDisplayInEditor(),
         Description("sc_PreviousDrawBalance"),
         DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
        public System.Decimal sc_PreviousDrawBalance
        {
            get
            {
                return (System.Decimal)this.CurrentRow["sc_PreviousDrawBalance"];
            }
            set
            {
                this.CurrentRow["sc_PreviousDrawBalance"] = value;
            }
        }

        /// <summary>
        /// sc_CurrentSumOfPDBAA
        /// </summary>
        [Browsable(false),
         BusinessFieldDisplayInEditor(),
         Description("sc_CurrentSumOfPDBAA"),
         DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
        public System.Decimal sc_CurrentSumOfPDBAA
        {
            get
            {
                return (System.Decimal)this.CurrentRow["sc_CurrentSumOfPDBAA"];
            }
            set
            {
                this.CurrentRow["sc_CurrentSumOfPDBAA"] = value;
            }
        }

        /// <summary>
        /// sc_CurrentSumOfDBAA
        /// </summary>
        [Browsable(false),
         BusinessFieldDisplayInEditor(),
         Description("sc_CurrentSumOfDBAA"),
         DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
        public System.Decimal sc_CurrentSumOfDBAA
        {
            get
            {
                return (System.Decimal)this.CurrentRow["sc_CurrentSumOfDBAA"];
            }
            set
            {
                this.CurrentRow["sc_CurrentSumOfDBAA"] = value;
            }
        }

        /// <summary>
        /// sc_CurrentDrawBalance
        /// </summary>
        [Browsable(false),
         BusinessFieldDisplayInEditor(),
         Description("sc_CurrentDrawBalance"),
         DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
        public System.Decimal sc_CurrentDrawBalance
        {
            get
            {
                return (System.Decimal)this.CurrentRow["sc_CurrentDrawBalance"];
            }
            set
            {
                this.CurrentRow["sc_CurrentDrawBalance"] = value;
            }
        }

        /// <summary>
        /// sc_PreviousPayrollDate
        /// </summary>
        [Browsable(false),
         BusinessFieldDisplayInEditor(),
         Description("sc_PreviousPayrollDate"),
         DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
        public System.DateTime sc_PreviousPayrollDate
        {
            get
            {
                return (System.DateTime)this.CurrentRow["sc_PreviousPayrollDate"];
            }
            set
            {
                this.CurrentRow["sc_PreviousPayrollDate"] = value;
            }
        }

        /// <summary>
        /// sc_CurrentPayrollDate
        /// </summary>
        [Browsable(false),
         BusinessFieldDisplayInEditor(),
         Description("sc_CurrentPayrollDate"),
         DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
        public System.DateTime sc_CurrentPayrollDate
        {
            get
            {
                return (System.DateTime)this.CurrentRow["sc_CurrentPayrollDate"];
            }
            set
            {
                this.CurrentRow["sc_CurrentPayrollDate"] = value;
            }
        }

        #endregion

        #region Field Property Events

        #endregion

        #region Nested Types & Field Security

        /// <summary>
        /// Contains all of the field names that belong to the business object.
        /// </summary>
        public enum DrawBalanceReportViewBOFieldNames
        {
            sp_PK,
            sp_DisplayName,
            sp_DisplayNameFirstLast,
            sp_EmployeeNumber,
            sp_InactiveDate,
            sp_IsShowOnDrawBalanceReport,
            sp_loc_PK,
            sp_loc_Description,
            sc_PreviousSumOfPDBAA,
            sc_PreviousSumOfDBAA,
            sc_PreviousDrawBalance,
            sc_CurrentSumOfPDBAA,
            sc_CurrentSumOfDBAA,
            sc_CurrentDrawBalance,
            sc_PreviousPayrollDate,
            sc_CurrentPayrollDate,
            CUSTOM_FIELD
        }

        /// <summary>
        /// Gets the System.Type of the enumeration that contains the field names for the business object.
        /// </summary>
        public override System.Type GetFieldEnumType()
        {
            return typeof(DrawBalanceReportViewBOFieldNames);
        }

        /// <summary>
        /// Creates a new CheckFieldSecurityEventArgs object that can be used with this business object type.
        /// </summary>
        protected override CheckFieldSecurityEventArgsBase CreateNewFieldSecurityEventArgs(System.Enum Field, string CustomField, string PermissionKey, PermissionInfo Perm)
        {
            return new CheckFieldSecurityEventArgs<DrawBalanceReportViewBOFieldNames>(Field, CustomField, PermissionKey, Perm);
        }

        /// <summary>
        /// Describes a method that will handle the CheckFieldScurity event.
        /// </summary>
        public delegate void CheckFieldSecurityEventHandler(object sender, CheckFieldSecurityEventArgs<DrawBalanceReportViewBOFieldNames> e);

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
                this.CheckFieldSecurity(this, (CheckFieldSecurityEventArgs<DrawBalanceReportViewBOFieldNames>)e);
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
        /// Initializes the static members of the DrawBalanceReportViewBO class.
        /// </summary>
        static DrawBalanceReportViewBO()
        {
            //-- Create the new shared dictionary and populate it with an 
            //   instance of each property descriptor
            _PropertyDescriptors = new PropertyDescriptorDictionary(21);
            _PropertyDescriptors.Add("sp_PK", new FieldDescriptor(DrawBalanceReportViewBOFieldNames.sp_PK, typeof(System.Int32)));
            _PropertyDescriptors.Add("sp_DisplayName", new FieldDescriptor(DrawBalanceReportViewBOFieldNames.sp_DisplayName, typeof(System.String)));
            _PropertyDescriptors.Add("sp_DisplayNameFirstLast", new FieldDescriptor(DrawBalanceReportViewBOFieldNames.sp_DisplayNameFirstLast, typeof(System.String)));
            _PropertyDescriptors.Add("sp_EmployeeNumber", new FieldDescriptor(DrawBalanceReportViewBOFieldNames.sp_EmployeeNumber, typeof(System.String)));
            _PropertyDescriptors.Add("sp_InactiveDate", new FieldDescriptor(DrawBalanceReportViewBOFieldNames.sp_InactiveDate, typeof(System.DateTime)));
            _PropertyDescriptors.Add("sp_IsShowOnDrawBalanceReport", new FieldDescriptor(DrawBalanceReportViewBOFieldNames.sp_IsShowOnDrawBalanceReport, typeof(System.Boolean)));
            _PropertyDescriptors.Add("sp_loc_PK", new FieldDescriptor(DrawBalanceReportViewBOFieldNames.sp_loc_PK, typeof(System.Int32)));
            _PropertyDescriptors.Add("sp_loc_Description", new FieldDescriptor(DrawBalanceReportViewBOFieldNames.sp_loc_Description, typeof(System.String)));
            _PropertyDescriptors.Add("sc_PreviousSumOfPDBAA", new FieldDescriptor(DrawBalanceReportViewBOFieldNames.sc_PreviousSumOfPDBAA, typeof(System.Decimal)));
            _PropertyDescriptors.Add("sc_PreviousSumOfDBAA", new FieldDescriptor(DrawBalanceReportViewBOFieldNames.sc_PreviousSumOfDBAA, typeof(System.Decimal)));
            _PropertyDescriptors.Add("sc_PreviousDrawBalance", new FieldDescriptor(DrawBalanceReportViewBOFieldNames.sc_PreviousDrawBalance, typeof(System.Decimal)));
            _PropertyDescriptors.Add("sc_CurrentSumOfPDBAA", new FieldDescriptor(DrawBalanceReportViewBOFieldNames.sc_CurrentSumOfPDBAA, typeof(System.Decimal)));
            _PropertyDescriptors.Add("sc_CurrentSumOfDBAA", new FieldDescriptor(DrawBalanceReportViewBOFieldNames.sc_CurrentSumOfDBAA, typeof(System.Decimal)));
            _PropertyDescriptors.Add("sc_CurrentDrawBalance", new FieldDescriptor(DrawBalanceReportViewBOFieldNames.sc_CurrentDrawBalance, typeof(System.Decimal)));
            _PropertyDescriptors.Add("sc_PreviousPayrollDate", new FieldDescriptor(DrawBalanceReportViewBOFieldNames.sc_PreviousPayrollDate, typeof(System.DateTime)));
            _PropertyDescriptors.Add("sc_CurrentPayrollDate", new FieldDescriptor(DrawBalanceReportViewBOFieldNames.sc_CurrentPayrollDate, typeof(System.DateTime)));

            _AllFieldsList = new List<string>(16);
            _AllFieldsList.Add("sp_PK");
            _AllFieldsList.Add("sp_DisplayName");
            _AllFieldsList.Add("sp_DisplayNameFirstLast");
            _AllFieldsList.Add("sp_EmployeeNumber");
            _AllFieldsList.Add("sp_InactiveDate");
            _AllFieldsList.Add("sp_IsShowOnDrawBalanceReport");
            _AllFieldsList.Add("sp_loc_PK");
            _AllFieldsList.Add("sp_loc_Description");
            _AllFieldsList.Add("sc_PreviousSumOfPDBAA");
            _AllFieldsList.Add("sc_PreviousSumOfDBAA");
            _AllFieldsList.Add("sc_PreviousDrawBalance");
            _AllFieldsList.Add("sc_CurrentSumOfPDBAA");
            _AllFieldsList.Add("sc_CurrentSumOfDBAA");
            _AllFieldsList.Add("sc_CurrentDrawBalance");
            _AllFieldsList.Add("sc_PreviousPayrollDate");
            _AllFieldsList.Add("sc_CurrentPayrollDate");

            _FieldDbTypes = new Dictionary<string, DbType>(16);
            _FieldDbTypes.Add("sp_PK", DbType.Int32);
            _FieldDbTypes.Add("sp_DisplayName", DbType.String);
            _FieldDbTypes.Add("sp_DisplayNameFirstLast", DbType.String);
            _FieldDbTypes.Add("sp_EmployeeNumber", DbType.String);
            _FieldDbTypes.Add("sp_InactiveDate", DbType.DateTime);
            _FieldDbTypes.Add("sp_IsShowOnDrawBalanceReport", DbType.Boolean);
            _FieldDbTypes.Add("sp_loc_PK", DbType.Int32);
            _FieldDbTypes.Add("sp_loc_Description", DbType.String);
            _FieldDbTypes.Add("sc_PreviousSumOfPDBAA", DbType.Currency);
            _FieldDbTypes.Add("sc_PreviousSumOfDBAA", DbType.Currency);
            _FieldDbTypes.Add("sc_PreviousDrawBalance", DbType.Currency);
            _FieldDbTypes.Add("sc_CurrentSumOfPDBAA", DbType.Currency);
            _FieldDbTypes.Add("sc_CurrentSumOfDBAA", DbType.Currency);
            _FieldDbTypes.Add("sc_CurrentDrawBalance", DbType.Currency);
            _FieldDbTypes.Add("sc_PreviousPayrollDate", DbType.DateTime);
            _FieldDbTypes.Add("sc_CurrentPayrollDate", DbType.DateTime);

            _FieldEnums = new BusinessLayerFieldEnumDictionary(17);
            _FieldEnums.Add("sp_PK", DrawBalanceReportViewBOFieldNames.sp_PK);
            _FieldEnums.Add("sp_DisplayName", DrawBalanceReportViewBOFieldNames.sp_DisplayName);
            _FieldEnums.Add("sp_DisplayNameFirstLast", DrawBalanceReportViewBOFieldNames.sp_DisplayNameFirstLast);
            _FieldEnums.Add("sp_EmployeeNumber", DrawBalanceReportViewBOFieldNames.sp_EmployeeNumber);
            _FieldEnums.Add("sp_InactiveDate", DrawBalanceReportViewBOFieldNames.sp_InactiveDate);
            _FieldEnums.Add("sp_IsShowOnDrawBalanceReport", DrawBalanceReportViewBOFieldNames.sp_IsShowOnDrawBalanceReport);
            _FieldEnums.Add("sp_loc_PK", DrawBalanceReportViewBOFieldNames.sp_loc_PK);
            _FieldEnums.Add("sp_loc_Description", DrawBalanceReportViewBOFieldNames.sp_loc_Description);
            _FieldEnums.Add("sc_PreviousSumOfPDBAA", DrawBalanceReportViewBOFieldNames.sc_PreviousSumOfPDBAA);
            _FieldEnums.Add("sc_PreviousSumOfDBAA", DrawBalanceReportViewBOFieldNames.sc_PreviousSumOfDBAA);
            _FieldEnums.Add("sc_PreviousDrawBalance", DrawBalanceReportViewBOFieldNames.sc_PreviousDrawBalance);
            _FieldEnums.Add("sc_CurrentSumOfPDBAA", DrawBalanceReportViewBOFieldNames.sc_CurrentSumOfPDBAA);
            _FieldEnums.Add("sc_CurrentSumOfDBAA", DrawBalanceReportViewBOFieldNames.sc_CurrentSumOfDBAA);
            _FieldEnums.Add("sc_CurrentDrawBalance", DrawBalanceReportViewBOFieldNames.sc_CurrentDrawBalance);
            _FieldEnums.Add("sc_PreviousPayrollDate", DrawBalanceReportViewBOFieldNames.sc_PreviousPayrollDate);
            _FieldEnums.Add("sc_CurrentPayrollDate", DrawBalanceReportViewBOFieldNames.sc_CurrentPayrollDate);
            _FieldEnums.Add("CUSTOM_FIELD", DrawBalanceReportViewBOFieldNames.CUSTOM_FIELD);

            _FieldLengths = new Dictionary<string, int>(16);
            _FieldLengths.Add("sp_PK", 0);
            _FieldLengths.Add("sp_DisplayName", 102);
            _FieldLengths.Add("sp_DisplayNameFirstLast", 101);
            _FieldLengths.Add("sp_EmployeeNumber", 50);
            _FieldLengths.Add("sp_InactiveDate", 0);
            _FieldLengths.Add("sp_IsShowOnDrawBalanceReport", 0);
            _FieldLengths.Add("sp_loc_PK", 0);
            _FieldLengths.Add("sp_loc_Description", 50);
            _FieldLengths.Add("sc_PreviousSumOfPDBAA", 0);
            _FieldLengths.Add("sc_PreviousSumOfDBAA", 0);
            _FieldLengths.Add("sc_PreviousDrawBalance", 0);
            _FieldLengths.Add("sc_CurrentSumOfPDBAA", 0);
            _FieldLengths.Add("sc_CurrentSumOfDBAA", 0);
            _FieldLengths.Add("sc_CurrentDrawBalance", 0);
            _FieldLengths.Add("sc_PreviousPayrollDate", 0);
            _FieldLengths.Add("sc_CurrentPayrollDate", 0);

            _FieldNativeDbTypes = new Dictionary<string, int>(16);
            _FieldNativeDbTypes.Add("sp_PK", (int)System.Data.SqlDbType.Int);
            _FieldNativeDbTypes.Add("sp_DisplayName", (int)System.Data.SqlDbType.NVarChar);
            _FieldNativeDbTypes.Add("sp_DisplayNameFirstLast", (int)System.Data.SqlDbType.NVarChar);
            _FieldNativeDbTypes.Add("sp_EmployeeNumber", (int)System.Data.SqlDbType.NVarChar);
            _FieldNativeDbTypes.Add("sp_InactiveDate", (int)System.Data.SqlDbType.DateTime);
            _FieldNativeDbTypes.Add("sp_IsShowOnDrawBalanceReport", (int)System.Data.SqlDbType.Bit);
            _FieldNativeDbTypes.Add("sp_loc_PK", (int)System.Data.SqlDbType.Int);
            _FieldNativeDbTypes.Add("sp_loc_Description", (int)System.Data.SqlDbType.NVarChar);
            _FieldNativeDbTypes.Add("sc_PreviousSumOfPDBAA", (int)System.Data.SqlDbType.Money);
            _FieldNativeDbTypes.Add("sc_PreviousSumOfDBAA", (int)System.Data.SqlDbType.Money);
            _FieldNativeDbTypes.Add("sc_PreviousDrawBalance", (int)System.Data.SqlDbType.Money);
            _FieldNativeDbTypes.Add("sc_CurrentSumOfPDBAA", (int)System.Data.SqlDbType.Money);
            _FieldNativeDbTypes.Add("sc_CurrentSumOfDBAA", (int)System.Data.SqlDbType.Money);
            _FieldNativeDbTypes.Add("sc_CurrentDrawBalance", (int)System.Data.SqlDbType.Money);
            _FieldNativeDbTypes.Add("sc_PreviousPayrollDate", (int)System.Data.SqlDbType.DateTime);
            _FieldNativeDbTypes.Add("sc_CurrentPayrollDate", (int)System.Data.SqlDbType.DateTime);

            _FieldPermissionKeys = new Dictionary<string, string>(16);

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
        /// A PropertyDescriptor class used to Get and Set the value of fields within the DrawBalanceReportViewBO business object.
        /// </summary>
        private class FieldDescriptor :
        MicroFour.StrataFrame.Business.FieldPropertyDescriptor<DrawBalanceReportViewBOFieldNames>
        {
            public FieldDescriptor(DrawBalanceReportViewBOFieldNames field, Type fieldType) :
                base(field, fieldType) { }
            private static Type _ComponentType = typeof(DrawBalanceReportViewBO);
            public override object GetValue(object component)
            {
                switch (this.Field)
                {
                    case DrawBalanceReportViewBOFieldNames.sp_PK:
                        return ((DrawBalanceReportViewBO)component).sp_PK;
                    case DrawBalanceReportViewBOFieldNames.sp_DisplayName:
                        return ((DrawBalanceReportViewBO)component).sp_DisplayName;
                    case DrawBalanceReportViewBOFieldNames.sp_DisplayNameFirstLast:
                        return ((DrawBalanceReportViewBO)component).sp_DisplayNameFirstLast;
                    case DrawBalanceReportViewBOFieldNames.sp_EmployeeNumber:
                        return ((DrawBalanceReportViewBO)component).sp_EmployeeNumber;
                    case DrawBalanceReportViewBOFieldNames.sp_InactiveDate:
                        return ((DrawBalanceReportViewBO)component).sp_InactiveDate;
                    case DrawBalanceReportViewBOFieldNames.sp_IsShowOnDrawBalanceReport:
                        return ((DrawBalanceReportViewBO)component).sp_IsShowOnDrawBalanceReport;
                    case DrawBalanceReportViewBOFieldNames.sp_loc_PK:
                        return ((DrawBalanceReportViewBO)component).sp_loc_PK;
                    case DrawBalanceReportViewBOFieldNames.sp_loc_Description:
                        return ((DrawBalanceReportViewBO)component).sp_loc_Description;
                    case DrawBalanceReportViewBOFieldNames.sc_PreviousSumOfPDBAA:
                        return ((DrawBalanceReportViewBO)component).sc_PreviousSumOfPDBAA;
                    case DrawBalanceReportViewBOFieldNames.sc_PreviousSumOfDBAA:
                        return ((DrawBalanceReportViewBO)component).sc_PreviousSumOfDBAA;
                    case DrawBalanceReportViewBOFieldNames.sc_PreviousDrawBalance:
                        return ((DrawBalanceReportViewBO)component).sc_PreviousDrawBalance;
                    case DrawBalanceReportViewBOFieldNames.sc_CurrentSumOfPDBAA:
                        return ((DrawBalanceReportViewBO)component).sc_CurrentSumOfPDBAA;
                    case DrawBalanceReportViewBOFieldNames.sc_CurrentSumOfDBAA:
                        return ((DrawBalanceReportViewBO)component).sc_CurrentSumOfDBAA;
                    case DrawBalanceReportViewBOFieldNames.sc_CurrentDrawBalance:
                        return ((DrawBalanceReportViewBO)component).sc_CurrentDrawBalance;
                    case DrawBalanceReportViewBOFieldNames.sc_PreviousPayrollDate:
                        return ((DrawBalanceReportViewBO)component).sc_PreviousPayrollDate;
                    case DrawBalanceReportViewBOFieldNames.sc_CurrentPayrollDate:
                        return ((DrawBalanceReportViewBO)component).sc_CurrentPayrollDate;
                    default:
                        throw new BusinessLayerException("Field not supported.");
                }
            }
            public override void SetValue(object component, object value)
            {
                switch (this.Field)
                {
                    case DrawBalanceReportViewBOFieldNames.sp_PK:
                        ((DrawBalanceReportViewBO)component).sp_PK = (System.Int32)value;
                        break;
                    case DrawBalanceReportViewBOFieldNames.sp_DisplayName:
                        ((DrawBalanceReportViewBO)component).sp_DisplayName = (System.String)value;
                        break;
                    case DrawBalanceReportViewBOFieldNames.sp_DisplayNameFirstLast:
                        ((DrawBalanceReportViewBO)component).sp_DisplayNameFirstLast = (System.String)value;
                        break;
                    case DrawBalanceReportViewBOFieldNames.sp_EmployeeNumber:
                        ((DrawBalanceReportViewBO)component).sp_EmployeeNumber = (System.String)value;
                        break;
                    case DrawBalanceReportViewBOFieldNames.sp_InactiveDate:
                        ((DrawBalanceReportViewBO)component).sp_InactiveDate = (System.DateTime)value;
                        break;
                    case DrawBalanceReportViewBOFieldNames.sp_IsShowOnDrawBalanceReport:
                        ((DrawBalanceReportViewBO)component).sp_IsShowOnDrawBalanceReport = (System.Boolean)value;
                        break;
                    case DrawBalanceReportViewBOFieldNames.sp_loc_PK:
                        ((DrawBalanceReportViewBO)component).sp_loc_PK = (System.Int32)value;
                        break;
                    case DrawBalanceReportViewBOFieldNames.sp_loc_Description:
                        ((DrawBalanceReportViewBO)component).sp_loc_Description = (System.String)value;
                        break;
                    case DrawBalanceReportViewBOFieldNames.sc_PreviousSumOfPDBAA:
                        ((DrawBalanceReportViewBO)component).sc_PreviousSumOfPDBAA = (System.Decimal)value;
                        break;
                    case DrawBalanceReportViewBOFieldNames.sc_PreviousSumOfDBAA:
                        ((DrawBalanceReportViewBO)component).sc_PreviousSumOfDBAA = (System.Decimal)value;
                        break;
                    case DrawBalanceReportViewBOFieldNames.sc_PreviousDrawBalance:
                        ((DrawBalanceReportViewBO)component).sc_PreviousDrawBalance = (System.Decimal)value;
                        break;
                    case DrawBalanceReportViewBOFieldNames.sc_CurrentSumOfPDBAA:
                        ((DrawBalanceReportViewBO)component).sc_CurrentSumOfPDBAA = (System.Decimal)value;
                        break;
                    case DrawBalanceReportViewBOFieldNames.sc_CurrentSumOfDBAA:
                        ((DrawBalanceReportViewBO)component).sc_CurrentSumOfDBAA = (System.Decimal)value;
                        break;
                    case DrawBalanceReportViewBOFieldNames.sc_CurrentDrawBalance:
                        ((DrawBalanceReportViewBO)component).sc_CurrentDrawBalance = (System.Decimal)value;
                        break;
                    case DrawBalanceReportViewBOFieldNames.sc_PreviousPayrollDate:
                        ((DrawBalanceReportViewBO)component).sc_PreviousPayrollDate = (System.DateTime)value;
                        break;
                    case DrawBalanceReportViewBOFieldNames.sc_CurrentPayrollDate:
                        ((DrawBalanceReportViewBO)component).sc_CurrentPayrollDate = (System.DateTime)value;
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
