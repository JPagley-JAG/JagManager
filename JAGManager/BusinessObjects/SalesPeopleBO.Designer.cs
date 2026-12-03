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
    partial class SalesPeopleBO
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
            // SalesPeopleBO
            // 
            this.RowVersionOrTimestampColumn = "sp_RowVersion";
            this.UpdateConcurrencyType = MicroFour.StrataFrame.Data.ConcurrencyTypeOptions.OptimisticRowVersion;
            this.BeforeSave += new MicroFour.StrataFrame.Business.BusinessLayer.BeforeSaveEventHandler(this.SalesPeopleBO_BeforeSave);
            this.CheckRulesOnCurrentRow += new MicroFour.StrataFrame.Business.BusinessLayer.CheckRulesOnCurrentRowEventHandler(this.SalesPeopleBO_CheckRulesOnCurrentRow);
            this.SetDefaultValues += new MicroFour.StrataFrame.Business.BusinessLayer.SetDefaultValuesEventHandler(this.SalesPeopleBO_SetDefaultValues);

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
                return "[sp_PK],[sp_FirstName],[sp_LastName],[sp_EmployeeNumber],[sp_loc_PK],[sp_EmailAddress],[sp_IsSalesManager],[sp_IsBDC],[sp_IsService],[sp_IsFinance],[sp_IsParts],[sp_SalesCompensationDefaultSetting_IsDoNotApplyPayrollDrawBalanceAdjustmentAmount],[sp_SalesCompensationDefaultSetting_PayrollSalaryAmount],[sp_SalesCompensationDefaultSetting_PayrollSalaryToIncludeCommissionsAmount],[sp_us_PK],[sp_IsShowOnDrawBalanceReport],[sp_CreatedBy_us_PK],[sp_CreatedAt],[sp_ModifiedBy_us_PK],[sp_ModifiedAt],[sp_RowVersion],[sp_SalesCompensationNote],[sp_InactiveDate]";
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

        private static string[] _PrimaryKeyFields = new string[] { "sp_PK" };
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
                return "SalesPeople";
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
new DataColumn("sp_EmailAddress", typeof(System.String)),
new DataColumn("sp_IsSalesManager", typeof(System.Boolean)),
new DataColumn("sp_IsBDC", typeof(System.Boolean)),
new DataColumn("sp_IsService", typeof(System.Boolean)),
new DataColumn("sp_IsFinance", typeof(System.Boolean)),
new DataColumn("sp_IsParts", typeof(System.Boolean)),
new DataColumn("sp_SalesCompensationDefaultSetting_IsDoNotApplyPayrollDrawBalanceAdjustmentAmount", typeof(System.Boolean)),
new DataColumn("sp_SalesCompensationDefaultSetting_PayrollSalaryAmount", typeof(System.Decimal)),
new DataColumn("sp_SalesCompensationDefaultSetting_PayrollSalaryToIncludeCommissionsAmount", typeof(System.Decimal)),
new DataColumn("sp_us_PK", typeof(System.Int32)),
new DataColumn("sp_IsShowOnDrawBalanceReport", typeof(System.Boolean)),
new DataColumn("sp_CreatedBy_us_PK", typeof(System.Int32)),
new DataColumn("sp_CreatedAt", typeof(System.DateTime)),
new DataColumn("sp_ModifiedBy_us_PK", typeof(System.Int32)),
new DataColumn("sp_ModifiedAt", typeof(System.DateTime)),
new DataColumn("sp_RowVersion", typeof(System.Int32)),
new DataColumn("sp_SalesCompensationNote", typeof(System.String)),
new DataColumn("sp_InactiveDate", typeof(System.DateTime))};
        }

        /// <summary>
        /// Adds a broken rule to the business object's collection
        /// </summary>
        protected void AddBrokenRule(SalesPeopleBOFieldNames Field, string ErrorMessage)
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
        protected void AddBrokenRuleByKey(SalesPeopleBOFieldNames Field, string ErrorMessageKey)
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
        /// First Name
        /// </summary>
        [Browsable(false),
         BusinessFieldDisplayInEditor(),
         Description("First Name"),
         DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
        public System.String sp_FirstName
        {
            get
            {
                return (System.String)this.CurrentRow["sp_FirstName"];
            }
            set
            {
                this.CurrentRow["sp_FirstName"] = value;
            }
        }

        /// <summary>
        /// Last Name
        /// </summary>
        [Browsable(false),
         BusinessFieldDisplayInEditor(),
         Description("Last Name"),
         DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
        public System.String sp_LastName
        {
            get
            {
                return (System.String)this.CurrentRow["sp_LastName"];
            }
            set
            {
                this.CurrentRow["sp_LastName"] = value;
            }
        }

        /// <summary>
        /// Employee Number
        /// </summary>
        [Browsable(false),
         BusinessFieldDisplayInEditor(),
         Description("Employee Number"),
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
        /// Location ID
        /// </summary>
        [Browsable(false),
         BusinessFieldDisplayInEditor(),
         Description("Location ID"),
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
        /// Email Address
        /// </summary>
        [Browsable(false),
         BusinessFieldDisplayInEditor(),
         Description("Email Address"),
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
        /// Is Sales Manager
        /// </summary>
        [Browsable(false),
         BusinessFieldDisplayInEditor(),
         Description("Is Sales Manager"),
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
        /// Is BDC
        /// </summary>
        [Browsable(false),
         BusinessFieldDisplayInEditor(),
         Description("Is BDC"),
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
        /// Is Service
        /// </summary>
        [Browsable(false),
         BusinessFieldDisplayInEditor(),
         Description("Is Service"),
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
        /// Is Finance
        /// </summary>
        [Browsable(false),
         BusinessFieldDisplayInEditor(),
         Description("Is Finance"),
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
        /// Is Parts
        /// </summary>
        [Browsable(false),
         BusinessFieldDisplayInEditor(),
         Description("Is Parts"),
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
        /// Is Do Not Appy Payrall Draw
        /// </summary>
        [Browsable(false),
         BusinessFieldDisplayInEditor(),
         Description("Is Do Not Appy Payrall Draw"),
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
        /// Payroll Salary Amount
        /// </summary>
        [Browsable(false),
         BusinessFieldDisplayInEditor(),
         Description("Payroll Salary Amount"),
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
        /// Payroll Salary To Include Commisions
        /// </summary>
        [Browsable(false),
         BusinessFieldDisplayInEditor(),
         Description("Payroll Salary To Include Commisions"),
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
        /// User ID
        /// </summary>
        [Browsable(false),
         BusinessFieldDisplayInEditor(),
         Description("User ID"),
         DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
        public System.Int32 sp_us_PK
        {
            get
            {
                object loValue;
                loValue = this.CurrentRow["sp_us_PK"];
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
                    this.CurrentRow["sp_us_PK"] = value;
                }
                else
                {
                    this.CurrentRow["sp_us_PK"] = DBNull.Value;
                }
            }
        }

        /// <summary>
        /// Is Show On Draw Balance
        /// </summary>
        [Browsable(false),
         BusinessFieldDisplayInEditor(),
         Description("Is Show On Draw Balance"),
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
        /// sp_RowVersion
        /// </summary>
        [Browsable(false),
         BusinessFieldDisplayInEditor(),
         Description("sp_RowVersion"),
         DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
        public System.Int32 sp_RowVersion
        {
            get
            {
                return (System.Int32)this.CurrentRow["sp_RowVersion"];
            }
            set
            {
                this.CurrentRow["sp_RowVersion"] = value;
            }
        }

        /// <summary>
        /// Sales Compensation Note
        /// </summary>
        [Browsable(false),
         BusinessFieldDisplayInEditor(),
         Description("Sales Compensation Note"),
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
        /// Inactive Date
        /// </summary>
        [Browsable(false),
         BusinessFieldDisplayInEditor(),
         Description("Inactive Date"),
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
        public enum SalesPeopleBOFieldNames
        {
            sp_PK,
            sp_FirstName,
            sp_LastName,
            sp_EmployeeNumber,
            sp_loc_PK,
            sp_EmailAddress,
            sp_IsSalesManager,
            sp_IsBDC,
            sp_IsService,
            sp_IsFinance,
            sp_IsParts,
            sp_SalesCompensationDefaultSetting_IsDoNotApplyPayrollDrawBalanceAdjustmentAmount,
            sp_SalesCompensationDefaultSetting_PayrollSalaryAmount,
            sp_SalesCompensationDefaultSetting_PayrollSalaryToIncludeCommissionsAmount,
            sp_us_PK,
            sp_IsShowOnDrawBalanceReport,
            sp_CreatedBy_us_PK,
            sp_CreatedAt,
            sp_ModifiedBy_us_PK,
            sp_ModifiedAt,
            sp_RowVersion,
            sp_SalesCompensationNote,
            sp_InactiveDate,
            CUSTOM_FIELD
        }

        /// <summary>
        /// Gets the System.Type of the enumeration that contains the field names for the business object.
        /// </summary>
        public override System.Type GetFieldEnumType()
        {
            return typeof(SalesPeopleBOFieldNames);
        }

        /// <summary>
        /// Creates a new CheckFieldSecurityEventArgs object that can be used with this business object type.
        /// </summary>
        protected override CheckFieldSecurityEventArgsBase CreateNewFieldSecurityEventArgs(System.Enum Field, string CustomField, string PermissionKey, PermissionInfo Perm)
        {
            return new CheckFieldSecurityEventArgs<SalesPeopleBOFieldNames>(Field, CustomField, PermissionKey, Perm);
        }

        /// <summary>
        /// Describes a method that will handle the CheckFieldScurity event.
        /// </summary>
        public delegate void CheckFieldSecurityEventHandler(object sender, CheckFieldSecurityEventArgs<SalesPeopleBOFieldNames> e);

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
                this.CheckFieldSecurity(this, (CheckFieldSecurityEventArgs<SalesPeopleBOFieldNames>)e);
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
        /// Initializes the static members of the SalesPeopleBO class.
        /// </summary>
        static SalesPeopleBO()
        {
            //-- Create the new shared dictionary and populate it with an 
            //   instance of each property descriptor
            _PropertyDescriptors = new PropertyDescriptorDictionary(28);
            _PropertyDescriptors.Add("sp_PK", new FieldDescriptor(SalesPeopleBOFieldNames.sp_PK, typeof(System.Int32)));
            _PropertyDescriptors.Add("sp_FirstName", new FieldDescriptor(SalesPeopleBOFieldNames.sp_FirstName, typeof(System.String)));
            _PropertyDescriptors.Add("sp_LastName", new FieldDescriptor(SalesPeopleBOFieldNames.sp_LastName, typeof(System.String)));
            _PropertyDescriptors.Add("sp_EmployeeNumber", new FieldDescriptor(SalesPeopleBOFieldNames.sp_EmployeeNumber, typeof(System.String)));
            _PropertyDescriptors.Add("sp_loc_PK", new FieldDescriptor(SalesPeopleBOFieldNames.sp_loc_PK, typeof(System.Int32)));
            _PropertyDescriptors.Add("sp_EmailAddress", new FieldDescriptor(SalesPeopleBOFieldNames.sp_EmailAddress, typeof(System.String)));
            _PropertyDescriptors.Add("sp_IsSalesManager", new FieldDescriptor(SalesPeopleBOFieldNames.sp_IsSalesManager, typeof(System.Boolean)));
            _PropertyDescriptors.Add("sp_IsBDC", new FieldDescriptor(SalesPeopleBOFieldNames.sp_IsBDC, typeof(System.Boolean)));
            _PropertyDescriptors.Add("sp_IsService", new FieldDescriptor(SalesPeopleBOFieldNames.sp_IsService, typeof(System.Boolean)));
            _PropertyDescriptors.Add("sp_IsFinance", new FieldDescriptor(SalesPeopleBOFieldNames.sp_IsFinance, typeof(System.Boolean)));
            _PropertyDescriptors.Add("sp_IsParts", new FieldDescriptor(SalesPeopleBOFieldNames.sp_IsParts, typeof(System.Boolean)));
            _PropertyDescriptors.Add("sp_SalesCompensationDefaultSetting_IsDoNotApplyPayrollDrawBalanceAdjustmentAmount", new FieldDescriptor(SalesPeopleBOFieldNames.sp_SalesCompensationDefaultSetting_IsDoNotApplyPayrollDrawBalanceAdjustmentAmount, typeof(System.Boolean)));
            _PropertyDescriptors.Add("sp_SalesCompensationDefaultSetting_PayrollSalaryAmount", new FieldDescriptor(SalesPeopleBOFieldNames.sp_SalesCompensationDefaultSetting_PayrollSalaryAmount, typeof(System.Decimal)));
            _PropertyDescriptors.Add("sp_SalesCompensationDefaultSetting_PayrollSalaryToIncludeCommissionsAmount", new FieldDescriptor(SalesPeopleBOFieldNames.sp_SalesCompensationDefaultSetting_PayrollSalaryToIncludeCommissionsAmount, typeof(System.Decimal)));
            _PropertyDescriptors.Add("sp_us_PK", new FieldDescriptor(SalesPeopleBOFieldNames.sp_us_PK, typeof(System.Int32)));
            _PropertyDescriptors.Add("sp_IsShowOnDrawBalanceReport", new FieldDescriptor(SalesPeopleBOFieldNames.sp_IsShowOnDrawBalanceReport, typeof(System.Boolean)));
            _PropertyDescriptors.Add("sp_CreatedBy_us_PK", new FieldDescriptor(SalesPeopleBOFieldNames.sp_CreatedBy_us_PK, typeof(System.Int32)));
            _PropertyDescriptors.Add("sp_CreatedAt", new FieldDescriptor(SalesPeopleBOFieldNames.sp_CreatedAt, typeof(System.DateTime)));
            _PropertyDescriptors.Add("sp_ModifiedBy_us_PK", new FieldDescriptor(SalesPeopleBOFieldNames.sp_ModifiedBy_us_PK, typeof(System.Int32)));
            _PropertyDescriptors.Add("sp_ModifiedAt", new FieldDescriptor(SalesPeopleBOFieldNames.sp_ModifiedAt, typeof(System.DateTime)));
            _PropertyDescriptors.Add("sp_RowVersion", new FieldDescriptor(SalesPeopleBOFieldNames.sp_RowVersion, typeof(System.Int32)));
            _PropertyDescriptors.Add("sp_SalesCompensationNote", new FieldDescriptor(SalesPeopleBOFieldNames.sp_SalesCompensationNote, typeof(System.String)));
            _PropertyDescriptors.Add("sp_InactiveDate", new FieldDescriptor(SalesPeopleBOFieldNames.sp_InactiveDate, typeof(System.DateTime)));

            _AllFieldsList = new List<string>(23);
            _AllFieldsList.Add("sp_PK");
            _AllFieldsList.Add("sp_FirstName");
            _AllFieldsList.Add("sp_LastName");
            _AllFieldsList.Add("sp_EmployeeNumber");
            _AllFieldsList.Add("sp_loc_PK");
            _AllFieldsList.Add("sp_EmailAddress");
            _AllFieldsList.Add("sp_IsSalesManager");
            _AllFieldsList.Add("sp_IsBDC");
            _AllFieldsList.Add("sp_IsService");
            _AllFieldsList.Add("sp_IsFinance");
            _AllFieldsList.Add("sp_IsParts");
            _AllFieldsList.Add("sp_SalesCompensationDefaultSetting_IsDoNotApplyPayrollDrawBalanceAdjustmentAmount");
            _AllFieldsList.Add("sp_SalesCompensationDefaultSetting_PayrollSalaryAmount");
            _AllFieldsList.Add("sp_SalesCompensationDefaultSetting_PayrollSalaryToIncludeCommissionsAmount");
            _AllFieldsList.Add("sp_us_PK");
            _AllFieldsList.Add("sp_IsShowOnDrawBalanceReport");
            _AllFieldsList.Add("sp_CreatedBy_us_PK");
            _AllFieldsList.Add("sp_CreatedAt");
            _AllFieldsList.Add("sp_ModifiedBy_us_PK");
            _AllFieldsList.Add("sp_ModifiedAt");
            _AllFieldsList.Add("sp_RowVersion");
            _AllFieldsList.Add("sp_SalesCompensationNote");
            _AllFieldsList.Add("sp_InactiveDate");

            _FieldDbTypes = new Dictionary<string, DbType>(23);
            _FieldDbTypes.Add("sp_PK", DbType.Int32);
            _FieldDbTypes.Add("sp_FirstName", DbType.String);
            _FieldDbTypes.Add("sp_LastName", DbType.String);
            _FieldDbTypes.Add("sp_EmployeeNumber", DbType.String);
            _FieldDbTypes.Add("sp_loc_PK", DbType.Int32);
            _FieldDbTypes.Add("sp_EmailAddress", DbType.String);
            _FieldDbTypes.Add("sp_IsSalesManager", DbType.Boolean);
            _FieldDbTypes.Add("sp_IsBDC", DbType.Boolean);
            _FieldDbTypes.Add("sp_IsService", DbType.Boolean);
            _FieldDbTypes.Add("sp_IsFinance", DbType.Boolean);
            _FieldDbTypes.Add("sp_IsParts", DbType.Boolean);
            _FieldDbTypes.Add("sp_SalesCompensationDefaultSetting_IsDoNotApplyPayrollDrawBalanceAdjustmentAmount", DbType.Boolean);
            _FieldDbTypes.Add("sp_SalesCompensationDefaultSetting_PayrollSalaryAmount", DbType.Currency);
            _FieldDbTypes.Add("sp_SalesCompensationDefaultSetting_PayrollSalaryToIncludeCommissionsAmount", DbType.Currency);
            _FieldDbTypes.Add("sp_us_PK", DbType.Int32);
            _FieldDbTypes.Add("sp_IsShowOnDrawBalanceReport", DbType.Boolean);
            _FieldDbTypes.Add("sp_CreatedBy_us_PK", DbType.Int32);
            _FieldDbTypes.Add("sp_CreatedAt", DbType.DateTime);
            _FieldDbTypes.Add("sp_ModifiedBy_us_PK", DbType.Int32);
            _FieldDbTypes.Add("sp_ModifiedAt", DbType.DateTime);
            _FieldDbTypes.Add("sp_RowVersion", DbType.Int32);
            _FieldDbTypes.Add("sp_SalesCompensationNote", DbType.String);
            _FieldDbTypes.Add("sp_InactiveDate", DbType.DateTime);

            _FieldEnums = new BusinessLayerFieldEnumDictionary(24);
            _FieldEnums.Add("sp_PK", SalesPeopleBOFieldNames.sp_PK);
            _FieldEnums.Add("sp_FirstName", SalesPeopleBOFieldNames.sp_FirstName);
            _FieldEnums.Add("sp_LastName", SalesPeopleBOFieldNames.sp_LastName);
            _FieldEnums.Add("sp_EmployeeNumber", SalesPeopleBOFieldNames.sp_EmployeeNumber);
            _FieldEnums.Add("sp_loc_PK", SalesPeopleBOFieldNames.sp_loc_PK);
            _FieldEnums.Add("sp_EmailAddress", SalesPeopleBOFieldNames.sp_EmailAddress);
            _FieldEnums.Add("sp_IsSalesManager", SalesPeopleBOFieldNames.sp_IsSalesManager);
            _FieldEnums.Add("sp_IsBDC", SalesPeopleBOFieldNames.sp_IsBDC);
            _FieldEnums.Add("sp_IsService", SalesPeopleBOFieldNames.sp_IsService);
            _FieldEnums.Add("sp_IsFinance", SalesPeopleBOFieldNames.sp_IsFinance);
            _FieldEnums.Add("sp_IsParts", SalesPeopleBOFieldNames.sp_IsParts);
            _FieldEnums.Add("sp_SalesCompensationDefaultSetting_IsDoNotApplyPayrollDrawBalanceAdjustmentAmount", SalesPeopleBOFieldNames.sp_SalesCompensationDefaultSetting_IsDoNotApplyPayrollDrawBalanceAdjustmentAmount);
            _FieldEnums.Add("sp_SalesCompensationDefaultSetting_PayrollSalaryAmount", SalesPeopleBOFieldNames.sp_SalesCompensationDefaultSetting_PayrollSalaryAmount);
            _FieldEnums.Add("sp_SalesCompensationDefaultSetting_PayrollSalaryToIncludeCommissionsAmount", SalesPeopleBOFieldNames.sp_SalesCompensationDefaultSetting_PayrollSalaryToIncludeCommissionsAmount);
            _FieldEnums.Add("sp_us_PK", SalesPeopleBOFieldNames.sp_us_PK);
            _FieldEnums.Add("sp_IsShowOnDrawBalanceReport", SalesPeopleBOFieldNames.sp_IsShowOnDrawBalanceReport);
            _FieldEnums.Add("sp_CreatedBy_us_PK", SalesPeopleBOFieldNames.sp_CreatedBy_us_PK);
            _FieldEnums.Add("sp_CreatedAt", SalesPeopleBOFieldNames.sp_CreatedAt);
            _FieldEnums.Add("sp_ModifiedBy_us_PK", SalesPeopleBOFieldNames.sp_ModifiedBy_us_PK);
            _FieldEnums.Add("sp_ModifiedAt", SalesPeopleBOFieldNames.sp_ModifiedAt);
            _FieldEnums.Add("sp_RowVersion", SalesPeopleBOFieldNames.sp_RowVersion);
            _FieldEnums.Add("sp_SalesCompensationNote", SalesPeopleBOFieldNames.sp_SalesCompensationNote);
            _FieldEnums.Add("sp_InactiveDate", SalesPeopleBOFieldNames.sp_InactiveDate);
            _FieldEnums.Add("CUSTOM_FIELD", SalesPeopleBOFieldNames.CUSTOM_FIELD);

            _FieldLengths = new Dictionary<string, int>(23);
            _FieldLengths.Add("sp_PK", 0);
            _FieldLengths.Add("sp_FirstName", 50);
            _FieldLengths.Add("sp_LastName", 50);
            _FieldLengths.Add("sp_EmployeeNumber", 50);
            _FieldLengths.Add("sp_loc_PK", 0);
            _FieldLengths.Add("sp_EmailAddress", 50);
            _FieldLengths.Add("sp_IsSalesManager", 0);
            _FieldLengths.Add("sp_IsBDC", 0);
            _FieldLengths.Add("sp_IsService", 0);
            _FieldLengths.Add("sp_IsFinance", 0);
            _FieldLengths.Add("sp_IsParts", 0);
            _FieldLengths.Add("sp_SalesCompensationDefaultSetting_IsDoNotApplyPayrollDrawBalanceAdjustmentAmount", 0);
            _FieldLengths.Add("sp_SalesCompensationDefaultSetting_PayrollSalaryAmount", 0);
            _FieldLengths.Add("sp_SalesCompensationDefaultSetting_PayrollSalaryToIncludeCommissionsAmount", 0);
            _FieldLengths.Add("sp_us_PK", 0);
            _FieldLengths.Add("sp_IsShowOnDrawBalanceReport", 0);
            _FieldLengths.Add("sp_CreatedBy_us_PK", 0);
            _FieldLengths.Add("sp_CreatedAt", 0);
            _FieldLengths.Add("sp_ModifiedBy_us_PK", 0);
            _FieldLengths.Add("sp_ModifiedAt", 0);
            _FieldLengths.Add("sp_RowVersion", 0);
            _FieldLengths.Add("sp_SalesCompensationNote", -1);
            _FieldLengths.Add("sp_InactiveDate", 0);

            _FieldNativeDbTypes = new Dictionary<string, int>(23);
            _FieldNativeDbTypes.Add("sp_PK", (int)System.Data.SqlDbType.Int);
            _FieldNativeDbTypes.Add("sp_FirstName", (int)System.Data.SqlDbType.NVarChar);
            _FieldNativeDbTypes.Add("sp_LastName", (int)System.Data.SqlDbType.NVarChar);
            _FieldNativeDbTypes.Add("sp_EmployeeNumber", (int)System.Data.SqlDbType.NVarChar);
            _FieldNativeDbTypes.Add("sp_loc_PK", (int)System.Data.SqlDbType.Int);
            _FieldNativeDbTypes.Add("sp_EmailAddress", (int)System.Data.SqlDbType.NVarChar);
            _FieldNativeDbTypes.Add("sp_IsSalesManager", (int)System.Data.SqlDbType.Bit);
            _FieldNativeDbTypes.Add("sp_IsBDC", (int)System.Data.SqlDbType.Bit);
            _FieldNativeDbTypes.Add("sp_IsService", (int)System.Data.SqlDbType.Bit);
            _FieldNativeDbTypes.Add("sp_IsFinance", (int)System.Data.SqlDbType.Bit);
            _FieldNativeDbTypes.Add("sp_IsParts", (int)System.Data.SqlDbType.Bit);
            _FieldNativeDbTypes.Add("sp_SalesCompensationDefaultSetting_IsDoNotApplyPayrollDrawBalanceAdjustmentAmount", (int)System.Data.SqlDbType.Bit);
            _FieldNativeDbTypes.Add("sp_SalesCompensationDefaultSetting_PayrollSalaryAmount", (int)System.Data.SqlDbType.Money);
            _FieldNativeDbTypes.Add("sp_SalesCompensationDefaultSetting_PayrollSalaryToIncludeCommissionsAmount", (int)System.Data.SqlDbType.Money);
            _FieldNativeDbTypes.Add("sp_us_PK", (int)System.Data.SqlDbType.Int);
            _FieldNativeDbTypes.Add("sp_IsShowOnDrawBalanceReport", (int)System.Data.SqlDbType.Bit);
            _FieldNativeDbTypes.Add("sp_CreatedBy_us_PK", (int)System.Data.SqlDbType.Int);
            _FieldNativeDbTypes.Add("sp_CreatedAt", (int)System.Data.SqlDbType.DateTime);
            _FieldNativeDbTypes.Add("sp_ModifiedBy_us_PK", (int)System.Data.SqlDbType.Int);
            _FieldNativeDbTypes.Add("sp_ModifiedAt", (int)System.Data.SqlDbType.DateTime);
            _FieldNativeDbTypes.Add("sp_RowVersion", (int)System.Data.SqlDbType.Int);
            _FieldNativeDbTypes.Add("sp_SalesCompensationNote", (int)System.Data.SqlDbType.NVarChar);
            _FieldNativeDbTypes.Add("sp_InactiveDate", (int)System.Data.SqlDbType.DateTime);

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
        /// A PropertyDescriptor class used to Get and Set the value of fields within the SalesPeopleBO business object.
        /// </summary>
        private class FieldDescriptor :
        MicroFour.StrataFrame.Business.FieldPropertyDescriptor<SalesPeopleBOFieldNames>
        {
            public FieldDescriptor(SalesPeopleBOFieldNames field, Type fieldType) :
                base(field, fieldType) { }
            private static Type _ComponentType = typeof(SalesPeopleBO);
            public override object GetValue(object component)
            {
                switch (this.Field)
                {
                    case SalesPeopleBOFieldNames.sp_PK:
                        return ((SalesPeopleBO)component).sp_PK;
                    case SalesPeopleBOFieldNames.sp_FirstName:
                        return ((SalesPeopleBO)component).sp_FirstName;
                    case SalesPeopleBOFieldNames.sp_LastName:
                        return ((SalesPeopleBO)component).sp_LastName;
                    case SalesPeopleBOFieldNames.sp_EmployeeNumber:
                        return ((SalesPeopleBO)component).sp_EmployeeNumber;
                    case SalesPeopleBOFieldNames.sp_loc_PK:
                        return ((SalesPeopleBO)component).sp_loc_PK;
                    case SalesPeopleBOFieldNames.sp_EmailAddress:
                        return ((SalesPeopleBO)component).sp_EmailAddress;
                    case SalesPeopleBOFieldNames.sp_IsSalesManager:
                        return ((SalesPeopleBO)component).sp_IsSalesManager;
                    case SalesPeopleBOFieldNames.sp_IsBDC:
                        return ((SalesPeopleBO)component).sp_IsBDC;
                    case SalesPeopleBOFieldNames.sp_IsService:
                        return ((SalesPeopleBO)component).sp_IsService;
                    case SalesPeopleBOFieldNames.sp_IsFinance:
                        return ((SalesPeopleBO)component).sp_IsFinance;
                    case SalesPeopleBOFieldNames.sp_IsParts:
                        return ((SalesPeopleBO)component).sp_IsParts;
                    case SalesPeopleBOFieldNames.sp_SalesCompensationDefaultSetting_IsDoNotApplyPayrollDrawBalanceAdjustmentAmount:
                        return ((SalesPeopleBO)component).sp_SalesCompensationDefaultSetting_IsDoNotApplyPayrollDrawBalanceAdjustmentAmount;
                    case SalesPeopleBOFieldNames.sp_SalesCompensationDefaultSetting_PayrollSalaryAmount:
                        return ((SalesPeopleBO)component).sp_SalesCompensationDefaultSetting_PayrollSalaryAmount;
                    case SalesPeopleBOFieldNames.sp_SalesCompensationDefaultSetting_PayrollSalaryToIncludeCommissionsAmount:
                        return ((SalesPeopleBO)component).sp_SalesCompensationDefaultSetting_PayrollSalaryToIncludeCommissionsAmount;
                    case SalesPeopleBOFieldNames.sp_us_PK:
                        return ((SalesPeopleBO)component).sp_us_PK;
                    case SalesPeopleBOFieldNames.sp_IsShowOnDrawBalanceReport:
                        return ((SalesPeopleBO)component).sp_IsShowOnDrawBalanceReport;
                    case SalesPeopleBOFieldNames.sp_CreatedBy_us_PK:
                        return ((SalesPeopleBO)component).sp_CreatedBy_us_PK;
                    case SalesPeopleBOFieldNames.sp_CreatedAt:
                        return ((SalesPeopleBO)component).sp_CreatedAt;
                    case SalesPeopleBOFieldNames.sp_ModifiedBy_us_PK:
                        return ((SalesPeopleBO)component).sp_ModifiedBy_us_PK;
                    case SalesPeopleBOFieldNames.sp_ModifiedAt:
                        return ((SalesPeopleBO)component).sp_ModifiedAt;
                    case SalesPeopleBOFieldNames.sp_RowVersion:
                        return ((SalesPeopleBO)component).sp_RowVersion;
                    case SalesPeopleBOFieldNames.sp_SalesCompensationNote:
                        return ((SalesPeopleBO)component).sp_SalesCompensationNote;
                    case SalesPeopleBOFieldNames.sp_InactiveDate:
                        return ((SalesPeopleBO)component).sp_InactiveDate;
                    default:
                        throw new BusinessLayerException("Field not supported.");
                }
            }
            public override void SetValue(object component, object value)
            {
                switch (this.Field)
                {
                    case SalesPeopleBOFieldNames.sp_PK:
                        ((SalesPeopleBO)component).sp_PK = (System.Int32)value;
                        break;
                    case SalesPeopleBOFieldNames.sp_FirstName:
                        ((SalesPeopleBO)component).sp_FirstName = (System.String)value;
                        break;
                    case SalesPeopleBOFieldNames.sp_LastName:
                        ((SalesPeopleBO)component).sp_LastName = (System.String)value;
                        break;
                    case SalesPeopleBOFieldNames.sp_EmployeeNumber:
                        ((SalesPeopleBO)component).sp_EmployeeNumber = (System.String)value;
                        break;
                    case SalesPeopleBOFieldNames.sp_loc_PK:
                        ((SalesPeopleBO)component).sp_loc_PK = (System.Int32)value;
                        break;
                    case SalesPeopleBOFieldNames.sp_EmailAddress:
                        ((SalesPeopleBO)component).sp_EmailAddress = (System.String)value;
                        break;
                    case SalesPeopleBOFieldNames.sp_IsSalesManager:
                        ((SalesPeopleBO)component).sp_IsSalesManager = (System.Boolean)value;
                        break;
                    case SalesPeopleBOFieldNames.sp_IsBDC:
                        ((SalesPeopleBO)component).sp_IsBDC = (System.Boolean)value;
                        break;
                    case SalesPeopleBOFieldNames.sp_IsService:
                        ((SalesPeopleBO)component).sp_IsService = (System.Boolean)value;
                        break;
                    case SalesPeopleBOFieldNames.sp_IsFinance:
                        ((SalesPeopleBO)component).sp_IsFinance = (System.Boolean)value;
                        break;
                    case SalesPeopleBOFieldNames.sp_IsParts:
                        ((SalesPeopleBO)component).sp_IsParts = (System.Boolean)value;
                        break;
                    case SalesPeopleBOFieldNames.sp_SalesCompensationDefaultSetting_IsDoNotApplyPayrollDrawBalanceAdjustmentAmount:
                        ((SalesPeopleBO)component).sp_SalesCompensationDefaultSetting_IsDoNotApplyPayrollDrawBalanceAdjustmentAmount = (System.Boolean)value;
                        break;
                    case SalesPeopleBOFieldNames.sp_SalesCompensationDefaultSetting_PayrollSalaryAmount:
                        ((SalesPeopleBO)component).sp_SalesCompensationDefaultSetting_PayrollSalaryAmount = (System.Decimal)value;
                        break;
                    case SalesPeopleBOFieldNames.sp_SalesCompensationDefaultSetting_PayrollSalaryToIncludeCommissionsAmount:
                        ((SalesPeopleBO)component).sp_SalesCompensationDefaultSetting_PayrollSalaryToIncludeCommissionsAmount = (System.Decimal)value;
                        break;
                    case SalesPeopleBOFieldNames.sp_us_PK:
                        ((SalesPeopleBO)component).sp_us_PK = (System.Int32)value;
                        break;
                    case SalesPeopleBOFieldNames.sp_IsShowOnDrawBalanceReport:
                        ((SalesPeopleBO)component).sp_IsShowOnDrawBalanceReport = (System.Boolean)value;
                        break;
                    case SalesPeopleBOFieldNames.sp_CreatedBy_us_PK:
                        ((SalesPeopleBO)component).sp_CreatedBy_us_PK = (System.Int32)value;
                        break;
                    case SalesPeopleBOFieldNames.sp_CreatedAt:
                        ((SalesPeopleBO)component).sp_CreatedAt = (System.DateTime)value;
                        break;
                    case SalesPeopleBOFieldNames.sp_ModifiedBy_us_PK:
                        ((SalesPeopleBO)component).sp_ModifiedBy_us_PK = (System.Int32)value;
                        break;
                    case SalesPeopleBOFieldNames.sp_ModifiedAt:
                        ((SalesPeopleBO)component).sp_ModifiedAt = (System.DateTime)value;
                        break;
                    case SalesPeopleBOFieldNames.sp_RowVersion:
                        ((SalesPeopleBO)component).sp_RowVersion = (System.Int32)value;
                        break;
                    case SalesPeopleBOFieldNames.sp_SalesCompensationNote:
                        ((SalesPeopleBO)component).sp_SalesCompensationNote = (System.String)value;
                        break;
                    case SalesPeopleBOFieldNames.sp_InactiveDate:
                        ((SalesPeopleBO)component).sp_InactiveDate = (System.DateTime)value;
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
