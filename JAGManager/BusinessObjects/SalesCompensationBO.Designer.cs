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
    partial class SalesCompensationBO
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
            // SalesCommissionsBO
            // 
            this.RowVersionOrTimestampColumn = "sc_RowVersion";
            this.UpdateConcurrencyType = MicroFour.StrataFrame.Data.ConcurrencyTypeOptions.OptimisticRowVersion;
            this.BeforeSave += new MicroFour.StrataFrame.Business.BusinessLayer.BeforeSaveEventHandler(this.SalesCommissionsBO_BeforeSave);
            this.CheckRulesOnCurrentRow += new MicroFour.StrataFrame.Business.BusinessLayer.CheckRulesOnCurrentRowEventHandler(this.SalesCommissionsBO_CheckRulesOnCurrentRow);
            this.SetDefaultValues += new MicroFour.StrataFrame.Business.BusinessLayer.SetDefaultValuesEventHandler(this.SalesCommissionsBO_SetDefaultValues);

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
                return "[sc_PK],[sc_sp_PK],[sc_PayrollDate],[sc_PayrollDrawBalanceAdjustmentAmount],[sc_IsDoNotApplyPayrollDrawBalanceAdjustmentAmount],[sc_PayrollWagePerHour],[sc_PayrollHours],[sc_PayrollSalaryAmount],[sc_PayrollSalaryToIncludeCommissionsAmount],[sc_PayrollTrainingSalaryAmount],[sc_DrawBalanceAdjustmentAmount],[sc_ChristmasClubAdjustmentAmount],[sc_Note],[sc_CreatedBy_us_PK],[sc_CreatedAt],[sc_ModifiedBy_us_PK],[sc_ModifiedAt],[sc_RowVersion]";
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

        private static string[] _PrimaryKeyFields = new string[] { "sc_PK" };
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
                return "SalesCompensation";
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
new DataColumn("sc_sp_PK", typeof(System.Int32)),
new DataColumn("sc_PayrollDate", typeof(System.DateTime)),
new DataColumn("sc_PayrollDrawBalanceAdjustmentAmount", typeof(System.Decimal)),
new DataColumn("sc_IsDoNotApplyPayrollDrawBalanceAdjustmentAmount", typeof(System.Boolean)),
new DataColumn("sc_PayrollWagePerHour", typeof(System.Decimal)),
new DataColumn("sc_PayrollHours", typeof(System.Single)),
new DataColumn("sc_PayrollSalaryAmount", typeof(System.Decimal)),
new DataColumn("sc_PayrollSalaryToIncludeCommissionsAmount", typeof(System.Decimal)),
new DataColumn("sc_PayrollTrainingSalaryAmount", typeof(System.Decimal)),
new DataColumn("sc_DrawBalanceAdjustmentAmount", typeof(System.Decimal)),
new DataColumn("sc_ChristmasClubAdjustmentAmount", typeof(System.Decimal)),
new DataColumn("sc_Note", typeof(System.String)),
new DataColumn("sc_CreatedBy_us_PK", typeof(System.Int32)),
new DataColumn("sc_CreatedAt", typeof(System.DateTime)),
new DataColumn("sc_ModifiedBy_us_PK", typeof(System.Int32)),
new DataColumn("sc_ModifiedAt", typeof(System.DateTime)),
new DataColumn("sc_RowVersion", typeof(System.Int32))};
        }

        /// <summary>
        /// Adds a broken rule to the business object's collection
        /// </summary>
        protected void AddBrokenRule(SalesCompensationBOFieldNames Field, string ErrorMessage)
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
        protected void AddBrokenRuleByKey(SalesCompensationBOFieldNames Field, string ErrorMessageKey)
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
        /// Payroll Date
        /// </summary>
        [Browsable(false),
         BusinessFieldDisplayInEditor(),
         Description("Payroll Date"),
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
        /// Payroll Draw Balance Adjustment Amount
        /// </summary>
        [Browsable(false),
         BusinessFieldDisplayInEditor(),
         Description("Payroll Draw Balance Adjustment Amount"),
         DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
        public System.Decimal sc_PayrollDrawBalanceAdjustmentAmount
        {
            get
            {
                return (System.Decimal)this.CurrentRow["sc_PayrollDrawBalanceAdjustmentAmount"];
            }
            set
            {
                this.CurrentRow["sc_PayrollDrawBalanceAdjustmentAmount"] = value;
            }
        }

        /// <summary>
        /// Do Not Apply Payroll Draw Balance Adjustment Amount
        /// </summary>
        [Browsable(false),
         BusinessFieldDisplayInEditor(),
         Description("Do Not Apply Payroll Draw Balance Adjustment Amount"),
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
        /// Payroll Wage Per Hour
        /// </summary>
        [Browsable(false),
         BusinessFieldDisplayInEditor(),
         Description("Payroll Wage Per Hour"),
         DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
        public System.Decimal sc_PayrollWagePerHour
        {
            get
            {
                return (System.Decimal)this.CurrentRow["sc_PayrollWagePerHour"];
            }
            set
            {
                this.CurrentRow["sc_PayrollWagePerHour"] = value;
            }
        }

        /// <summary>
        /// Payroll Hours
        /// </summary>
        [Browsable(false),
         BusinessFieldDisplayInEditor(),
         Description("Payroll Hours"),
         DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
        public System.Single sc_PayrollHours
        {
            get
            {
                return (System.Single)this.CurrentRow["sc_PayrollHours"];
            }
            set
            {
                this.CurrentRow["sc_PayrollHours"] = value;
            }
        }

        /// <summary>
        /// Payroll Salary Amount
        /// </summary>
        [Browsable(false),
         BusinessFieldDisplayInEditor(),
         Description("Payroll Salary Amount"),
         DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
        public System.Decimal sc_PayrollSalaryAmount
        {
            get
            {
                return (System.Decimal)this.CurrentRow["sc_PayrollSalaryAmount"];
            }
            set
            {
                this.CurrentRow["sc_PayrollSalaryAmount"] = value;
            }
        }

        /// <summary>
        /// Payroll Salary To Include Commissions
        /// </summary>
        [Browsable(false),
         BusinessFieldDisplayInEditor(),
         Description("Payroll Salary To Include Commissions"),
         DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
        public System.Decimal sc_PayrollSalaryToIncludeCommissionsAmount
        {
            get
            {
                return (System.Decimal)this.CurrentRow["sc_PayrollSalaryToIncludeCommissionsAmount"];
            }
            set
            {
                this.CurrentRow["sc_PayrollSalaryToIncludeCommissionsAmount"] = value;
            }
        }

        /// <summary>
        /// Payroll Training Salary Amount
        /// </summary>
        [Browsable(false),
         BusinessFieldDisplayInEditor(),
         Description("Payroll Training Salary Amount"),
         DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
        public System.Decimal sc_PayrollTrainingSalaryAmount
        {
            get
            {
                return (System.Decimal)this.CurrentRow["sc_PayrollTrainingSalaryAmount"];
            }
            set
            {
                this.CurrentRow["sc_PayrollTrainingSalaryAmount"] = value;
            }
        }

        /// <summary>
        /// Draw Balance Adjustment Amount
        /// </summary>
        [Browsable(false),
         BusinessFieldDisplayInEditor(),
         Description("Draw Balance Adjustment Amount"),
         DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
        public System.Decimal sc_DrawBalanceAdjustmentAmount
        {
            get
            {
                return (System.Decimal)this.CurrentRow["sc_DrawBalanceAdjustmentAmount"];
            }
            set
            {
                this.CurrentRow["sc_DrawBalanceAdjustmentAmount"] = value;
            }
        }

        /// <summary>
        /// Christmas Club Adjustment Amount
        /// </summary>
        [Browsable(false),
         BusinessFieldDisplayInEditor(),
         Description("Christmas Club Adjustment Amount"),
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
        /// Note
        /// </summary>
        [Browsable(false),
         BusinessFieldDisplayInEditor(),
         Description("Note"),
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
        /// sc_CreatedBy_us_PK
        /// </summary>
        [Browsable(false),
         BusinessFieldDisplayInEditor(),
         Description("sc_CreatedBy_us_PK"),
         DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
        public System.Int32 sc_CreatedBy_us_PK
        {
            get
            {
                return (System.Int32)this.CurrentRow["sc_CreatedBy_us_PK"];
            }
            set
            {
                this.CurrentRow["sc_CreatedBy_us_PK"] = value;
            }
        }

        /// <summary>
        /// sc_CreatedAt
        /// </summary>
        [Browsable(false),
         BusinessFieldDisplayInEditor(),
         Description("sc_CreatedAt"),
         DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
        public System.DateTime sc_CreatedAt
        {
            get
            {
                return (System.DateTime)this.CurrentRow["sc_CreatedAt"];
            }
            set
            {
                this.CurrentRow["sc_CreatedAt"] = value;
            }
        }

        /// <summary>
        /// sc_ModifiedBy_us_PK
        /// </summary>
        [Browsable(false),
         BusinessFieldDisplayInEditor(),
         Description("sc_ModifiedBy_us_PK"),
         DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
        public System.Int32 sc_ModifiedBy_us_PK
        {
            get
            {
                return (System.Int32)this.CurrentRow["sc_ModifiedBy_us_PK"];
            }
            set
            {
                this.CurrentRow["sc_ModifiedBy_us_PK"] = value;
            }
        }

        /// <summary>
        /// sc_ModifiedAt
        /// </summary>
        [Browsable(false),
         BusinessFieldDisplayInEditor(),
         Description("sc_ModifiedAt"),
         DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
        public System.DateTime sc_ModifiedAt
        {
            get
            {
                return (System.DateTime)this.CurrentRow["sc_ModifiedAt"];
            }
            set
            {
                this.CurrentRow["sc_ModifiedAt"] = value;
            }
        }

        /// <summary>
        /// sc_RowVersion
        /// </summary>
        [Browsable(false),
         BusinessFieldDisplayInEditor(),
         Description("sc_RowVersion"),
         DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
        public System.Int32 sc_RowVersion
        {
            get
            {
                return (System.Int32)this.CurrentRow["sc_RowVersion"];
            }
            set
            {
                this.CurrentRow["sc_RowVersion"] = value;
            }
        }

        #endregion

        #region Field Property Events

        #endregion

        #region Nested Types & Field Security

        /// <summary>
        /// Contains all of the field names that belong to the business object.
        /// </summary>
        public enum SalesCompensationBOFieldNames
        {
            sc_PK,
            sc_sp_PK,
            sc_PayrollDate,
            sc_PayrollDrawBalanceAdjustmentAmount,
            sc_IsDoNotApplyPayrollDrawBalanceAdjustmentAmount,
            sc_PayrollWagePerHour,
            sc_PayrollHours,
            sc_PayrollSalaryAmount,
            sc_PayrollSalaryToIncludeCommissionsAmount,
            sc_PayrollTrainingSalaryAmount,
            sc_DrawBalanceAdjustmentAmount,
            sc_ChristmasClubAdjustmentAmount,
            sc_Note,
            sc_CreatedBy_us_PK,
            sc_CreatedAt,
            sc_ModifiedBy_us_PK,
            sc_ModifiedAt,
            sc_RowVersion,
            CUSTOM_FIELD
        }

        /// <summary>
        /// Gets the System.Type of the enumeration that contains the field names for the business object.
        /// </summary>
        public override System.Type GetFieldEnumType()
        {
            return typeof(SalesCompensationBOFieldNames);
        }

        /// <summary>
        /// Creates a new CheckFieldSecurityEventArgs object that can be used with this business object type.
        /// </summary>
        protected override CheckFieldSecurityEventArgsBase CreateNewFieldSecurityEventArgs(System.Enum Field, string CustomField, string PermissionKey, PermissionInfo Perm)
        {
            return new CheckFieldSecurityEventArgs<SalesCompensationBOFieldNames>(Field, CustomField, PermissionKey, Perm);
        }

        /// <summary>
        /// Describes a method that will handle the CheckFieldScurity event.
        /// </summary>
        public delegate void CheckFieldSecurityEventHandler(object sender, CheckFieldSecurityEventArgs<SalesCompensationBOFieldNames> e);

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
                this.CheckFieldSecurity(this, (CheckFieldSecurityEventArgs<SalesCompensationBOFieldNames>)e);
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
        /// Initializes the static members of the SalesCompensationBO class.
        /// </summary>
        static SalesCompensationBO()
        {
            //-- Create the new shared dictionary and populate it with an 
            //   instance of each property descriptor
            _PropertyDescriptors = new PropertyDescriptorDictionary(23);
            _PropertyDescriptors.Add("sc_PK", new FieldDescriptor(SalesCompensationBOFieldNames.sc_PK, typeof(System.Int32)));
            _PropertyDescriptors.Add("sc_sp_PK", new FieldDescriptor(SalesCompensationBOFieldNames.sc_sp_PK, typeof(System.Int32)));
            _PropertyDescriptors.Add("sc_PayrollDate", new FieldDescriptor(SalesCompensationBOFieldNames.sc_PayrollDate, typeof(System.DateTime)));
            _PropertyDescriptors.Add("sc_PayrollDrawBalanceAdjustmentAmount", new FieldDescriptor(SalesCompensationBOFieldNames.sc_PayrollDrawBalanceAdjustmentAmount, typeof(System.Decimal)));
            _PropertyDescriptors.Add("sc_IsDoNotApplyPayrollDrawBalanceAdjustmentAmount", new FieldDescriptor(SalesCompensationBOFieldNames.sc_IsDoNotApplyPayrollDrawBalanceAdjustmentAmount, typeof(System.Boolean)));
            _PropertyDescriptors.Add("sc_PayrollWagePerHour", new FieldDescriptor(SalesCompensationBOFieldNames.sc_PayrollWagePerHour, typeof(System.Decimal)));
            _PropertyDescriptors.Add("sc_PayrollHours", new FieldDescriptor(SalesCompensationBOFieldNames.sc_PayrollHours, typeof(System.Single)));
            _PropertyDescriptors.Add("sc_PayrollSalaryAmount", new FieldDescriptor(SalesCompensationBOFieldNames.sc_PayrollSalaryAmount, typeof(System.Decimal)));
            _PropertyDescriptors.Add("sc_PayrollSalaryToIncludeCommissionsAmount", new FieldDescriptor(SalesCompensationBOFieldNames.sc_PayrollSalaryToIncludeCommissionsAmount, typeof(System.Decimal)));
            _PropertyDescriptors.Add("sc_PayrollTrainingSalaryAmount", new FieldDescriptor(SalesCompensationBOFieldNames.sc_PayrollTrainingSalaryAmount, typeof(System.Decimal)));
            _PropertyDescriptors.Add("sc_DrawBalanceAdjustmentAmount", new FieldDescriptor(SalesCompensationBOFieldNames.sc_DrawBalanceAdjustmentAmount, typeof(System.Decimal)));
            _PropertyDescriptors.Add("sc_ChristmasClubAdjustmentAmount", new FieldDescriptor(SalesCompensationBOFieldNames.sc_ChristmasClubAdjustmentAmount, typeof(System.Decimal)));
            _PropertyDescriptors.Add("sc_Note", new FieldDescriptor(SalesCompensationBOFieldNames.sc_Note, typeof(System.String)));
            _PropertyDescriptors.Add("sc_CreatedBy_us_PK", new FieldDescriptor(SalesCompensationBOFieldNames.sc_CreatedBy_us_PK, typeof(System.Int32)));
            _PropertyDescriptors.Add("sc_CreatedAt", new FieldDescriptor(SalesCompensationBOFieldNames.sc_CreatedAt, typeof(System.DateTime)));
            _PropertyDescriptors.Add("sc_ModifiedBy_us_PK", new FieldDescriptor(SalesCompensationBOFieldNames.sc_ModifiedBy_us_PK, typeof(System.Int32)));
            _PropertyDescriptors.Add("sc_ModifiedAt", new FieldDescriptor(SalesCompensationBOFieldNames.sc_ModifiedAt, typeof(System.DateTime)));
            _PropertyDescriptors.Add("sc_RowVersion", new FieldDescriptor(SalesCompensationBOFieldNames.sc_RowVersion, typeof(System.Int32)));

            _AllFieldsList = new List<string>(18);
            _AllFieldsList.Add("sc_PK");
            _AllFieldsList.Add("sc_sp_PK");
            _AllFieldsList.Add("sc_PayrollDate");
            _AllFieldsList.Add("sc_PayrollDrawBalanceAdjustmentAmount");
            _AllFieldsList.Add("sc_IsDoNotApplyPayrollDrawBalanceAdjustmentAmount");
            _AllFieldsList.Add("sc_PayrollWagePerHour");
            _AllFieldsList.Add("sc_PayrollHours");
            _AllFieldsList.Add("sc_PayrollSalaryAmount");
            _AllFieldsList.Add("sc_PayrollSalaryToIncludeCommissionsAmount");
            _AllFieldsList.Add("sc_PayrollTrainingSalaryAmount");
            _AllFieldsList.Add("sc_DrawBalanceAdjustmentAmount");
            _AllFieldsList.Add("sc_ChristmasClubAdjustmentAmount");
            _AllFieldsList.Add("sc_Note");
            _AllFieldsList.Add("sc_CreatedBy_us_PK");
            _AllFieldsList.Add("sc_CreatedAt");
            _AllFieldsList.Add("sc_ModifiedBy_us_PK");
            _AllFieldsList.Add("sc_ModifiedAt");
            _AllFieldsList.Add("sc_RowVersion");

            _FieldDbTypes = new Dictionary<string, DbType>(18);
            _FieldDbTypes.Add("sc_PK", DbType.Int32);
            _FieldDbTypes.Add("sc_sp_PK", DbType.Int32);
            _FieldDbTypes.Add("sc_PayrollDate", DbType.DateTime);
            _FieldDbTypes.Add("sc_PayrollDrawBalanceAdjustmentAmount", DbType.Currency);
            _FieldDbTypes.Add("sc_IsDoNotApplyPayrollDrawBalanceAdjustmentAmount", DbType.Boolean);
            _FieldDbTypes.Add("sc_PayrollWagePerHour", DbType.Currency);
            _FieldDbTypes.Add("sc_PayrollHours", DbType.Single);
            _FieldDbTypes.Add("sc_PayrollSalaryAmount", DbType.Currency);
            _FieldDbTypes.Add("sc_PayrollSalaryToIncludeCommissionsAmount", DbType.Currency);
            _FieldDbTypes.Add("sc_PayrollTrainingSalaryAmount", DbType.Currency);
            _FieldDbTypes.Add("sc_DrawBalanceAdjustmentAmount", DbType.Currency);
            _FieldDbTypes.Add("sc_ChristmasClubAdjustmentAmount", DbType.Currency);
            _FieldDbTypes.Add("sc_Note", DbType.String);
            _FieldDbTypes.Add("sc_CreatedBy_us_PK", DbType.Int32);
            _FieldDbTypes.Add("sc_CreatedAt", DbType.DateTime);
            _FieldDbTypes.Add("sc_ModifiedBy_us_PK", DbType.Int32);
            _FieldDbTypes.Add("sc_ModifiedAt", DbType.DateTime);
            _FieldDbTypes.Add("sc_RowVersion", DbType.Int32);

            _FieldEnums = new BusinessLayerFieldEnumDictionary(19);
            _FieldEnums.Add("sc_PK", SalesCompensationBOFieldNames.sc_PK);
            _FieldEnums.Add("sc_sp_PK", SalesCompensationBOFieldNames.sc_sp_PK);
            _FieldEnums.Add("sc_PayrollDate", SalesCompensationBOFieldNames.sc_PayrollDate);
            _FieldEnums.Add("sc_PayrollDrawBalanceAdjustmentAmount", SalesCompensationBOFieldNames.sc_PayrollDrawBalanceAdjustmentAmount);
            _FieldEnums.Add("sc_IsDoNotApplyPayrollDrawBalanceAdjustmentAmount", SalesCompensationBOFieldNames.sc_IsDoNotApplyPayrollDrawBalanceAdjustmentAmount);
            _FieldEnums.Add("sc_PayrollWagePerHour", SalesCompensationBOFieldNames.sc_PayrollWagePerHour);
            _FieldEnums.Add("sc_PayrollHours", SalesCompensationBOFieldNames.sc_PayrollHours);
            _FieldEnums.Add("sc_PayrollSalaryAmount", SalesCompensationBOFieldNames.sc_PayrollSalaryAmount);
            _FieldEnums.Add("sc_PayrollSalaryToIncludeCommissionsAmount", SalesCompensationBOFieldNames.sc_PayrollSalaryToIncludeCommissionsAmount);
            _FieldEnums.Add("sc_PayrollTrainingSalaryAmount", SalesCompensationBOFieldNames.sc_PayrollTrainingSalaryAmount);
            _FieldEnums.Add("sc_DrawBalanceAdjustmentAmount", SalesCompensationBOFieldNames.sc_DrawBalanceAdjustmentAmount);
            _FieldEnums.Add("sc_ChristmasClubAdjustmentAmount", SalesCompensationBOFieldNames.sc_ChristmasClubAdjustmentAmount);
            _FieldEnums.Add("sc_Note", SalesCompensationBOFieldNames.sc_Note);
            _FieldEnums.Add("sc_CreatedBy_us_PK", SalesCompensationBOFieldNames.sc_CreatedBy_us_PK);
            _FieldEnums.Add("sc_CreatedAt", SalesCompensationBOFieldNames.sc_CreatedAt);
            _FieldEnums.Add("sc_ModifiedBy_us_PK", SalesCompensationBOFieldNames.sc_ModifiedBy_us_PK);
            _FieldEnums.Add("sc_ModifiedAt", SalesCompensationBOFieldNames.sc_ModifiedAt);
            _FieldEnums.Add("sc_RowVersion", SalesCompensationBOFieldNames.sc_RowVersion);
            _FieldEnums.Add("CUSTOM_FIELD", SalesCompensationBOFieldNames.CUSTOM_FIELD);

            _FieldLengths = new Dictionary<string, int>(18);
            _FieldLengths.Add("sc_PK", 0);
            _FieldLengths.Add("sc_sp_PK", 0);
            _FieldLengths.Add("sc_PayrollDate", 0);
            _FieldLengths.Add("sc_PayrollDrawBalanceAdjustmentAmount", 0);
            _FieldLengths.Add("sc_IsDoNotApplyPayrollDrawBalanceAdjustmentAmount", 0);
            _FieldLengths.Add("sc_PayrollWagePerHour", 0);
            _FieldLengths.Add("sc_PayrollHours", 0);
            _FieldLengths.Add("sc_PayrollSalaryAmount", 0);
            _FieldLengths.Add("sc_PayrollSalaryToIncludeCommissionsAmount", 0);
            _FieldLengths.Add("sc_PayrollTrainingSalaryAmount", 0);
            _FieldLengths.Add("sc_DrawBalanceAdjustmentAmount", 0);
            _FieldLengths.Add("sc_ChristmasClubAdjustmentAmount", 0);
            _FieldLengths.Add("sc_Note", -1);
            _FieldLengths.Add("sc_CreatedBy_us_PK", 0);
            _FieldLengths.Add("sc_CreatedAt", 0);
            _FieldLengths.Add("sc_ModifiedBy_us_PK", 0);
            _FieldLengths.Add("sc_ModifiedAt", 0);
            _FieldLengths.Add("sc_RowVersion", 0);

            _FieldNativeDbTypes = new Dictionary<string, int>(18);
            _FieldNativeDbTypes.Add("sc_PK", (int)System.Data.SqlDbType.Int);
            _FieldNativeDbTypes.Add("sc_sp_PK", (int)System.Data.SqlDbType.Int);
            _FieldNativeDbTypes.Add("sc_PayrollDate", (int)System.Data.SqlDbType.DateTime);
            _FieldNativeDbTypes.Add("sc_PayrollDrawBalanceAdjustmentAmount", (int)System.Data.SqlDbType.Money);
            _FieldNativeDbTypes.Add("sc_IsDoNotApplyPayrollDrawBalanceAdjustmentAmount", (int)System.Data.SqlDbType.Bit);
            _FieldNativeDbTypes.Add("sc_PayrollWagePerHour", (int)System.Data.SqlDbType.Money);
            _FieldNativeDbTypes.Add("sc_PayrollHours", (int)System.Data.SqlDbType.Real);
            _FieldNativeDbTypes.Add("sc_PayrollSalaryAmount", (int)System.Data.SqlDbType.Money);
            _FieldNativeDbTypes.Add("sc_PayrollSalaryToIncludeCommissionsAmount", (int)System.Data.SqlDbType.Money);
            _FieldNativeDbTypes.Add("sc_PayrollTrainingSalaryAmount", (int)System.Data.SqlDbType.Money);
            _FieldNativeDbTypes.Add("sc_DrawBalanceAdjustmentAmount", (int)System.Data.SqlDbType.Money);
            _FieldNativeDbTypes.Add("sc_ChristmasClubAdjustmentAmount", (int)System.Data.SqlDbType.Money);
            _FieldNativeDbTypes.Add("sc_Note", (int)System.Data.SqlDbType.NVarChar);
            _FieldNativeDbTypes.Add("sc_CreatedBy_us_PK", (int)System.Data.SqlDbType.Int);
            _FieldNativeDbTypes.Add("sc_CreatedAt", (int)System.Data.SqlDbType.DateTime);
            _FieldNativeDbTypes.Add("sc_ModifiedBy_us_PK", (int)System.Data.SqlDbType.Int);
            _FieldNativeDbTypes.Add("sc_ModifiedAt", (int)System.Data.SqlDbType.DateTime);
            _FieldNativeDbTypes.Add("sc_RowVersion", (int)System.Data.SqlDbType.Int);

            _FieldPermissionKeys = new Dictionary<string, string>(18);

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
        /// A PropertyDescriptor class used to Get and Set the value of fields within the SalesCompensationBO business object.
        /// </summary>
        private class FieldDescriptor :
        MicroFour.StrataFrame.Business.FieldPropertyDescriptor<SalesCompensationBOFieldNames>
        {
            public FieldDescriptor(SalesCompensationBOFieldNames field, Type fieldType) :
                base(field, fieldType) { }
            private static Type _ComponentType = typeof(SalesCompensationBO);
            public override object GetValue(object component)
            {
                switch (this.Field)
                {
                    case SalesCompensationBOFieldNames.sc_PK:
                        return ((SalesCompensationBO)component).sc_PK;
                    case SalesCompensationBOFieldNames.sc_sp_PK:
                        return ((SalesCompensationBO)component).sc_sp_PK;
                    case SalesCompensationBOFieldNames.sc_PayrollDate:
                        return ((SalesCompensationBO)component).sc_PayrollDate;
                    case SalesCompensationBOFieldNames.sc_PayrollDrawBalanceAdjustmentAmount:
                        return ((SalesCompensationBO)component).sc_PayrollDrawBalanceAdjustmentAmount;
                    case SalesCompensationBOFieldNames.sc_IsDoNotApplyPayrollDrawBalanceAdjustmentAmount:
                        return ((SalesCompensationBO)component).sc_IsDoNotApplyPayrollDrawBalanceAdjustmentAmount;
                    case SalesCompensationBOFieldNames.sc_PayrollWagePerHour:
                        return ((SalesCompensationBO)component).sc_PayrollWagePerHour;
                    case SalesCompensationBOFieldNames.sc_PayrollHours:
                        return ((SalesCompensationBO)component).sc_PayrollHours;
                    case SalesCompensationBOFieldNames.sc_PayrollSalaryAmount:
                        return ((SalesCompensationBO)component).sc_PayrollSalaryAmount;
                    case SalesCompensationBOFieldNames.sc_PayrollSalaryToIncludeCommissionsAmount:
                        return ((SalesCompensationBO)component).sc_PayrollSalaryToIncludeCommissionsAmount;
                    case SalesCompensationBOFieldNames.sc_PayrollTrainingSalaryAmount:
                        return ((SalesCompensationBO)component).sc_PayrollTrainingSalaryAmount;
                    case SalesCompensationBOFieldNames.sc_DrawBalanceAdjustmentAmount:
                        return ((SalesCompensationBO)component).sc_DrawBalanceAdjustmentAmount;
                    case SalesCompensationBOFieldNames.sc_ChristmasClubAdjustmentAmount:
                        return ((SalesCompensationBO)component).sc_ChristmasClubAdjustmentAmount;
                    case SalesCompensationBOFieldNames.sc_Note:
                        return ((SalesCompensationBO)component).sc_Note;
                    case SalesCompensationBOFieldNames.sc_CreatedBy_us_PK:
                        return ((SalesCompensationBO)component).sc_CreatedBy_us_PK;
                    case SalesCompensationBOFieldNames.sc_CreatedAt:
                        return ((SalesCompensationBO)component).sc_CreatedAt;
                    case SalesCompensationBOFieldNames.sc_ModifiedBy_us_PK:
                        return ((SalesCompensationBO)component).sc_ModifiedBy_us_PK;
                    case SalesCompensationBOFieldNames.sc_ModifiedAt:
                        return ((SalesCompensationBO)component).sc_ModifiedAt;
                    case SalesCompensationBOFieldNames.sc_RowVersion:
                        return ((SalesCompensationBO)component).sc_RowVersion;
                    default:
                        throw new BusinessLayerException("Field not supported.");
                }
            }
            public override void SetValue(object component, object value)
            {
                switch (this.Field)
                {
                    case SalesCompensationBOFieldNames.sc_PK:
                        ((SalesCompensationBO)component).sc_PK = (System.Int32)value;
                        break;
                    case SalesCompensationBOFieldNames.sc_sp_PK:
                        ((SalesCompensationBO)component).sc_sp_PK = (System.Int32)value;
                        break;
                    case SalesCompensationBOFieldNames.sc_PayrollDate:
                        ((SalesCompensationBO)component).sc_PayrollDate = (System.DateTime)value;
                        break;
                    case SalesCompensationBOFieldNames.sc_PayrollDrawBalanceAdjustmentAmount:
                        ((SalesCompensationBO)component).sc_PayrollDrawBalanceAdjustmentAmount = (System.Decimal)value;
                        break;
                    case SalesCompensationBOFieldNames.sc_IsDoNotApplyPayrollDrawBalanceAdjustmentAmount:
                        ((SalesCompensationBO)component).sc_IsDoNotApplyPayrollDrawBalanceAdjustmentAmount = (System.Boolean)value;
                        break;
                    case SalesCompensationBOFieldNames.sc_PayrollWagePerHour:
                        ((SalesCompensationBO)component).sc_PayrollWagePerHour = (System.Decimal)value;
                        break;
                    case SalesCompensationBOFieldNames.sc_PayrollHours:
                        ((SalesCompensationBO)component).sc_PayrollHours = (System.Single)value;
                        break;
                    case SalesCompensationBOFieldNames.sc_PayrollSalaryAmount:
                        ((SalesCompensationBO)component).sc_PayrollSalaryAmount = (System.Decimal)value;
                        break;
                    case SalesCompensationBOFieldNames.sc_PayrollSalaryToIncludeCommissionsAmount:
                        ((SalesCompensationBO)component).sc_PayrollSalaryToIncludeCommissionsAmount = (System.Decimal)value;
                        break;
                    case SalesCompensationBOFieldNames.sc_PayrollTrainingSalaryAmount:
                        ((SalesCompensationBO)component).sc_PayrollTrainingSalaryAmount = (System.Decimal)value;
                        break;
                    case SalesCompensationBOFieldNames.sc_DrawBalanceAdjustmentAmount:
                        ((SalesCompensationBO)component).sc_DrawBalanceAdjustmentAmount = (System.Decimal)value;
                        break;
                    case SalesCompensationBOFieldNames.sc_ChristmasClubAdjustmentAmount:
                        ((SalesCompensationBO)component).sc_ChristmasClubAdjustmentAmount = (System.Decimal)value;
                        break;
                    case SalesCompensationBOFieldNames.sc_Note:
                        ((SalesCompensationBO)component).sc_Note = (System.String)value;
                        break;
                    case SalesCompensationBOFieldNames.sc_CreatedBy_us_PK:
                        ((SalesCompensationBO)component).sc_CreatedBy_us_PK = (System.Int32)value;
                        break;
                    case SalesCompensationBOFieldNames.sc_CreatedAt:
                        ((SalesCompensationBO)component).sc_CreatedAt = (System.DateTime)value;
                        break;
                    case SalesCompensationBOFieldNames.sc_ModifiedBy_us_PK:
                        ((SalesCompensationBO)component).sc_ModifiedBy_us_PK = (System.Int32)value;
                        break;
                    case SalesCompensationBOFieldNames.sc_ModifiedAt:
                        ((SalesCompensationBO)component).sc_ModifiedAt = (System.DateTime)value;
                        break;
                    case SalesCompensationBOFieldNames.sc_RowVersion:
                        ((SalesCompensationBO)component).sc_RowVersion = (System.Int32)value;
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
