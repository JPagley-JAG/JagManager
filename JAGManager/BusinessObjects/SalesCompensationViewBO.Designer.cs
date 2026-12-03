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
    partial class SalesCompensationViewBO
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

            this.CheckRulesOnCurrentRow += new CheckRulesOnCurrentRowEventHandler(SalesCompensationViewBO_CheckRulesOnCurrentRow);
            this.SetDefaultValues += new SetDefaultValuesEventHandler(SalesCompensationViewBO_SetDefaultValues);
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
                return "[sc_PK],[sc_sp_loc_PK],[sc_sp_loc_Description],[sc_sp_PK],[sc_sp_DisplayName],[sc_sp_EmployeeNumber],[sc_PayrollDate],[sc_PayrollDrawBalanceAdjustmentAmount],[sc_PayrollWagePerHour],[sc_PayrollHours],[sc_CreatedBy_us_PK],[sc_CreatedBy_us_DisplayName],[sc_CreatedAt],[sc_ModifiedBy_us_PK],[sc_ModifiedBy_us_DisplayName],[sc_ModifiedAt],[sc_RowVersion],[sc_DrawBalanceAdjustmentAmount],[sc_ChristmasClubAdjustmentAmount],[sc_Note],[sc_sp_InactiveDate]";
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
                return "SalesCompensationView";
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
new DataColumn("sc_sp_loc_PK", typeof(System.Int32)),
new DataColumn("sc_sp_loc_Description", typeof(System.String)),
new DataColumn("sc_sp_PK", typeof(System.Int32)),
new DataColumn("sc_sp_DisplayName", typeof(System.String)),
new DataColumn("sc_sp_EmployeeNumber", typeof(System.String)),
new DataColumn("sc_PayrollDate", typeof(System.DateTime)),
new DataColumn("sc_PayrollDrawBalanceAdjustmentAmount", typeof(System.Decimal)),
new DataColumn("sc_PayrollWagePerHour", typeof(System.Decimal)),
new DataColumn("sc_PayrollHours", typeof(System.Single)),
new DataColumn("sc_CreatedBy_us_PK", typeof(System.Int32)),
new DataColumn("sc_CreatedBy_us_DisplayName", typeof(System.String)),
new DataColumn("sc_CreatedAt", typeof(System.DateTime)),
new DataColumn("sc_ModifiedBy_us_PK", typeof(System.Int32)),
new DataColumn("sc_ModifiedBy_us_DisplayName", typeof(System.String)),
new DataColumn("sc_ModifiedAt", typeof(System.DateTime)),
new DataColumn("sc_RowVersion", typeof(System.Int32)),
new DataColumn("sc_DrawBalanceAdjustmentAmount", typeof(System.Decimal)),
new DataColumn("sc_ChristmasClubAdjustmentAmount", typeof(System.Decimal)),
new DataColumn("sc_Note", typeof(System.String)),
new DataColumn("sc_sp_InactiveDate", typeof(System.DateTime))};
        }

        /// <summary>
        /// Adds a broken rule to the business object's collection
        /// </summary>
        protected void AddBrokenRule(SalesCompensationViewBOFieldNames Field, string ErrorMessage)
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
        protected void AddBrokenRuleByKey(SalesCompensationViewBOFieldNames Field, string ErrorMessageKey)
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
                return (System.String)this.CurrentRow["sc_sp_loc_Description"];
            }
            set
            {
                this.CurrentRow["sc_sp_loc_Description"] = value;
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
                return (System.String)this.CurrentRow["sc_sp_DisplayName"];
            }
            set
            {
                this.CurrentRow["sc_sp_DisplayName"] = value;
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
                return (System.String)this.CurrentRow["sc_sp_EmployeeNumber"];
            }
            set
            {
                this.CurrentRow["sc_sp_EmployeeNumber"] = value;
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
                return (System.Decimal)this.CurrentRow["sc_PayrollDrawBalanceAdjustmentAmount"];
            }
            set
            {
                this.CurrentRow["sc_PayrollDrawBalanceAdjustmentAmount"] = value;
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
                return (System.Decimal)this.CurrentRow["sc_PayrollWagePerHour"];
            }
            set
            {
                this.CurrentRow["sc_PayrollWagePerHour"] = value;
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
                return (System.Single)this.CurrentRow["sc_PayrollHours"];
            }
            set
            {
                this.CurrentRow["sc_PayrollHours"] = value;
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
        /// sc_CreatedBy_us_DisplayName
        /// </summary>
        [Browsable(false),
         BusinessFieldDisplayInEditor(),
         Description("sc_CreatedBy_us_DisplayName"),
         DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
        public System.String sc_CreatedBy_us_DisplayName
        {
            get
            {
                return (System.String)this.CurrentRow["sc_CreatedBy_us_DisplayName"];
            }
            set
            {
                this.CurrentRow["sc_CreatedBy_us_DisplayName"] = value;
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
        /// sc_ModifiedBy_us_DisplayName
        /// </summary>
        [Browsable(false),
         BusinessFieldDisplayInEditor(),
         Description("sc_ModifiedBy_us_DisplayName"),
         DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
        public System.String sc_ModifiedBy_us_DisplayName
        {
            get
            {
                return (System.String)this.CurrentRow["sc_ModifiedBy_us_DisplayName"];
            }
            set
            {
                this.CurrentRow["sc_ModifiedBy_us_DisplayName"] = value;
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
                return (System.Decimal)this.CurrentRow["sc_DrawBalanceAdjustmentAmount"];
            }
            set
            {
                this.CurrentRow["sc_DrawBalanceAdjustmentAmount"] = value;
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
        public enum SalesCompensationViewBOFieldNames
        {
            sc_PK,
            sc_sp_loc_PK,
            sc_sp_loc_Description,
            sc_sp_PK,
            sc_sp_DisplayName,
            sc_sp_EmployeeNumber,
            sc_PayrollDate,
            sc_PayrollDrawBalanceAdjustmentAmount,
            sc_PayrollWagePerHour,
            sc_PayrollHours,
            sc_CreatedBy_us_PK,
            sc_CreatedBy_us_DisplayName,
            sc_CreatedAt,
            sc_ModifiedBy_us_PK,
            sc_ModifiedBy_us_DisplayName,
            sc_ModifiedAt,
            sc_RowVersion,
            sc_DrawBalanceAdjustmentAmount,
            sc_ChristmasClubAdjustmentAmount,
            sc_Note,
            sc_sp_InactiveDate,
            CUSTOM_FIELD
        }

        /// <summary>
        /// Gets the System.Type of the enumeration that contains the field names for the business object.
        /// </summary>
        public override System.Type GetFieldEnumType()
        {
            return typeof(SalesCompensationViewBOFieldNames);
        }

        /// <summary>
        /// Creates a new CheckFieldSecurityEventArgs object that can be used with this business object type.
        /// </summary>
        protected override CheckFieldSecurityEventArgsBase CreateNewFieldSecurityEventArgs(System.Enum Field, string CustomField, string PermissionKey, PermissionInfo Perm)
        {
            return new CheckFieldSecurityEventArgs<SalesCompensationViewBOFieldNames>(Field, CustomField, PermissionKey, Perm);
        }

        /// <summary>
        /// Describes a method that will handle the CheckFieldScurity event.
        /// </summary>
        public delegate void CheckFieldSecurityEventHandler(object sender, CheckFieldSecurityEventArgs<SalesCompensationViewBOFieldNames> e);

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
                this.CheckFieldSecurity(this, (CheckFieldSecurityEventArgs<SalesCompensationViewBOFieldNames>)e);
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
        /// Initializes the static members of the SalesCompensationViewBO class.
        /// </summary>
        static SalesCompensationViewBO()
        {
            //-- Create the new shared dictionary and populate it with an 
            //   instance of each property descriptor
            _PropertyDescriptors = new PropertyDescriptorDictionary(26);
            _PropertyDescriptors.Add("sc_PK", new FieldDescriptor(SalesCompensationViewBOFieldNames.sc_PK, typeof(System.Int32)));
            _PropertyDescriptors.Add("sc_sp_loc_PK", new FieldDescriptor(SalesCompensationViewBOFieldNames.sc_sp_loc_PK, typeof(System.Int32)));
            _PropertyDescriptors.Add("sc_sp_loc_Description", new FieldDescriptor(SalesCompensationViewBOFieldNames.sc_sp_loc_Description, typeof(System.String)));
            _PropertyDescriptors.Add("sc_sp_PK", new FieldDescriptor(SalesCompensationViewBOFieldNames.sc_sp_PK, typeof(System.Int32)));
            _PropertyDescriptors.Add("sc_sp_DisplayName", new FieldDescriptor(SalesCompensationViewBOFieldNames.sc_sp_DisplayName, typeof(System.String)));
            _PropertyDescriptors.Add("sc_sp_EmployeeNumber", new FieldDescriptor(SalesCompensationViewBOFieldNames.sc_sp_EmployeeNumber, typeof(System.String)));
            _PropertyDescriptors.Add("sc_PayrollDate", new FieldDescriptor(SalesCompensationViewBOFieldNames.sc_PayrollDate, typeof(System.DateTime)));
            _PropertyDescriptors.Add("sc_PayrollDrawBalanceAdjustmentAmount", new FieldDescriptor(SalesCompensationViewBOFieldNames.sc_PayrollDrawBalanceAdjustmentAmount, typeof(System.Decimal)));
            _PropertyDescriptors.Add("sc_PayrollWagePerHour", new FieldDescriptor(SalesCompensationViewBOFieldNames.sc_PayrollWagePerHour, typeof(System.Decimal)));
            _PropertyDescriptors.Add("sc_PayrollHours", new FieldDescriptor(SalesCompensationViewBOFieldNames.sc_PayrollHours, typeof(System.Single)));
            _PropertyDescriptors.Add("sc_CreatedBy_us_PK", new FieldDescriptor(SalesCompensationViewBOFieldNames.sc_CreatedBy_us_PK, typeof(System.Int32)));
            _PropertyDescriptors.Add("sc_CreatedBy_us_DisplayName", new FieldDescriptor(SalesCompensationViewBOFieldNames.sc_CreatedBy_us_DisplayName, typeof(System.String)));
            _PropertyDescriptors.Add("sc_CreatedAt", new FieldDescriptor(SalesCompensationViewBOFieldNames.sc_CreatedAt, typeof(System.DateTime)));
            _PropertyDescriptors.Add("sc_ModifiedBy_us_PK", new FieldDescriptor(SalesCompensationViewBOFieldNames.sc_ModifiedBy_us_PK, typeof(System.Int32)));
            _PropertyDescriptors.Add("sc_ModifiedBy_us_DisplayName", new FieldDescriptor(SalesCompensationViewBOFieldNames.sc_ModifiedBy_us_DisplayName, typeof(System.String)));
            _PropertyDescriptors.Add("sc_ModifiedAt", new FieldDescriptor(SalesCompensationViewBOFieldNames.sc_ModifiedAt, typeof(System.DateTime)));
            _PropertyDescriptors.Add("sc_RowVersion", new FieldDescriptor(SalesCompensationViewBOFieldNames.sc_RowVersion, typeof(System.Int32)));
            _PropertyDescriptors.Add("sc_DrawBalanceAdjustmentAmount", new FieldDescriptor(SalesCompensationViewBOFieldNames.sc_DrawBalanceAdjustmentAmount, typeof(System.Decimal)));
            _PropertyDescriptors.Add("sc_ChristmasClubAdjustmentAmount", new FieldDescriptor(SalesCompensationViewBOFieldNames.sc_ChristmasClubAdjustmentAmount, typeof(System.Decimal)));
            _PropertyDescriptors.Add("sc_Note", new FieldDescriptor(SalesCompensationViewBOFieldNames.sc_Note, typeof(System.String)));
            _PropertyDescriptors.Add("sc_sp_InactiveDate", new FieldDescriptor(SalesCompensationViewBOFieldNames.sc_sp_InactiveDate, typeof(System.DateTime)));

            _AllFieldsList = new List<string>(21);
            _AllFieldsList.Add("sc_PK");
            _AllFieldsList.Add("sc_sp_loc_PK");
            _AllFieldsList.Add("sc_sp_loc_Description");
            _AllFieldsList.Add("sc_sp_PK");
            _AllFieldsList.Add("sc_sp_DisplayName");
            _AllFieldsList.Add("sc_sp_EmployeeNumber");
            _AllFieldsList.Add("sc_PayrollDate");
            _AllFieldsList.Add("sc_PayrollDrawBalanceAdjustmentAmount");
            _AllFieldsList.Add("sc_PayrollWagePerHour");
            _AllFieldsList.Add("sc_PayrollHours");
            _AllFieldsList.Add("sc_CreatedBy_us_PK");
            _AllFieldsList.Add("sc_CreatedBy_us_DisplayName");
            _AllFieldsList.Add("sc_CreatedAt");
            _AllFieldsList.Add("sc_ModifiedBy_us_PK");
            _AllFieldsList.Add("sc_ModifiedBy_us_DisplayName");
            _AllFieldsList.Add("sc_ModifiedAt");
            _AllFieldsList.Add("sc_RowVersion");
            _AllFieldsList.Add("sc_DrawBalanceAdjustmentAmount");
            _AllFieldsList.Add("sc_ChristmasClubAdjustmentAmount");
            _AllFieldsList.Add("sc_Note");
            _AllFieldsList.Add("sc_sp_InactiveDate");

            _FieldDbTypes = new Dictionary<string, DbType>(21);
            _FieldDbTypes.Add("sc_PK", DbType.Int32);
            _FieldDbTypes.Add("sc_sp_loc_PK", DbType.Int32);
            _FieldDbTypes.Add("sc_sp_loc_Description", DbType.String);
            _FieldDbTypes.Add("sc_sp_PK", DbType.Int32);
            _FieldDbTypes.Add("sc_sp_DisplayName", DbType.String);
            _FieldDbTypes.Add("sc_sp_EmployeeNumber", DbType.String);
            _FieldDbTypes.Add("sc_PayrollDate", DbType.DateTime);
            _FieldDbTypes.Add("sc_PayrollDrawBalanceAdjustmentAmount", DbType.Currency);
            _FieldDbTypes.Add("sc_PayrollWagePerHour", DbType.Currency);
            _FieldDbTypes.Add("sc_PayrollHours", DbType.Single);
            _FieldDbTypes.Add("sc_CreatedBy_us_PK", DbType.Int32);
            _FieldDbTypes.Add("sc_CreatedBy_us_DisplayName", DbType.String);
            _FieldDbTypes.Add("sc_CreatedAt", DbType.DateTime);
            _FieldDbTypes.Add("sc_ModifiedBy_us_PK", DbType.Int32);
            _FieldDbTypes.Add("sc_ModifiedBy_us_DisplayName", DbType.String);
            _FieldDbTypes.Add("sc_ModifiedAt", DbType.DateTime);
            _FieldDbTypes.Add("sc_RowVersion", DbType.Int32);
            _FieldDbTypes.Add("sc_DrawBalanceAdjustmentAmount", DbType.Currency);
            _FieldDbTypes.Add("sc_ChristmasClubAdjustmentAmount", DbType.Currency);
            _FieldDbTypes.Add("sc_Note", DbType.String);
            _FieldDbTypes.Add("sc_sp_InactiveDate", DbType.DateTime);

            _FieldEnums = new BusinessLayerFieldEnumDictionary(22);
            _FieldEnums.Add("sc_PK", SalesCompensationViewBOFieldNames.sc_PK);
            _FieldEnums.Add("sc_sp_loc_PK", SalesCompensationViewBOFieldNames.sc_sp_loc_PK);
            _FieldEnums.Add("sc_sp_loc_Description", SalesCompensationViewBOFieldNames.sc_sp_loc_Description);
            _FieldEnums.Add("sc_sp_PK", SalesCompensationViewBOFieldNames.sc_sp_PK);
            _FieldEnums.Add("sc_sp_DisplayName", SalesCompensationViewBOFieldNames.sc_sp_DisplayName);
            _FieldEnums.Add("sc_sp_EmployeeNumber", SalesCompensationViewBOFieldNames.sc_sp_EmployeeNumber);
            _FieldEnums.Add("sc_PayrollDate", SalesCompensationViewBOFieldNames.sc_PayrollDate);
            _FieldEnums.Add("sc_PayrollDrawBalanceAdjustmentAmount", SalesCompensationViewBOFieldNames.sc_PayrollDrawBalanceAdjustmentAmount);
            _FieldEnums.Add("sc_PayrollWagePerHour", SalesCompensationViewBOFieldNames.sc_PayrollWagePerHour);
            _FieldEnums.Add("sc_PayrollHours", SalesCompensationViewBOFieldNames.sc_PayrollHours);
            _FieldEnums.Add("sc_CreatedBy_us_PK", SalesCompensationViewBOFieldNames.sc_CreatedBy_us_PK);
            _FieldEnums.Add("sc_CreatedBy_us_DisplayName", SalesCompensationViewBOFieldNames.sc_CreatedBy_us_DisplayName);
            _FieldEnums.Add("sc_CreatedAt", SalesCompensationViewBOFieldNames.sc_CreatedAt);
            _FieldEnums.Add("sc_ModifiedBy_us_PK", SalesCompensationViewBOFieldNames.sc_ModifiedBy_us_PK);
            _FieldEnums.Add("sc_ModifiedBy_us_DisplayName", SalesCompensationViewBOFieldNames.sc_ModifiedBy_us_DisplayName);
            _FieldEnums.Add("sc_ModifiedAt", SalesCompensationViewBOFieldNames.sc_ModifiedAt);
            _FieldEnums.Add("sc_RowVersion", SalesCompensationViewBOFieldNames.sc_RowVersion);
            _FieldEnums.Add("sc_DrawBalanceAdjustmentAmount", SalesCompensationViewBOFieldNames.sc_DrawBalanceAdjustmentAmount);
            _FieldEnums.Add("sc_ChristmasClubAdjustmentAmount", SalesCompensationViewBOFieldNames.sc_ChristmasClubAdjustmentAmount);
            _FieldEnums.Add("sc_Note", SalesCompensationViewBOFieldNames.sc_Note);
            _FieldEnums.Add("sc_sp_InactiveDate", SalesCompensationViewBOFieldNames.sc_sp_InactiveDate);
            _FieldEnums.Add("CUSTOM_FIELD", SalesCompensationViewBOFieldNames.CUSTOM_FIELD);

            _FieldLengths = new Dictionary<string, int>(21);
            _FieldLengths.Add("sc_PK", 0);
            _FieldLengths.Add("sc_sp_loc_PK", 0);
            _FieldLengths.Add("sc_sp_loc_Description", 50);
            _FieldLengths.Add("sc_sp_PK", 0);
            _FieldLengths.Add("sc_sp_DisplayName", 102);
            _FieldLengths.Add("sc_sp_EmployeeNumber", 50);
            _FieldLengths.Add("sc_PayrollDate", 0);
            _FieldLengths.Add("sc_PayrollDrawBalanceAdjustmentAmount", 0);
            _FieldLengths.Add("sc_PayrollWagePerHour", 0);
            _FieldLengths.Add("sc_PayrollHours", 0);
            _FieldLengths.Add("sc_CreatedBy_us_PK", 0);
            _FieldLengths.Add("sc_CreatedBy_us_DisplayName", 101);
            _FieldLengths.Add("sc_CreatedAt", 0);
            _FieldLengths.Add("sc_ModifiedBy_us_PK", 0);
            _FieldLengths.Add("sc_ModifiedBy_us_DisplayName", 101);
            _FieldLengths.Add("sc_ModifiedAt", 0);
            _FieldLengths.Add("sc_RowVersion", 0);
            _FieldLengths.Add("sc_DrawBalanceAdjustmentAmount", 0);
            _FieldLengths.Add("sc_ChristmasClubAdjustmentAmount", 0);
            _FieldLengths.Add("sc_Note", -1);
            _FieldLengths.Add("sc_sp_InactiveDate", 0);

            _FieldNativeDbTypes = new Dictionary<string, int>(21);
            _FieldNativeDbTypes.Add("sc_PK", (int)System.Data.SqlDbType.Int);
            _FieldNativeDbTypes.Add("sc_sp_loc_PK", (int)System.Data.SqlDbType.Int);
            _FieldNativeDbTypes.Add("sc_sp_loc_Description", (int)System.Data.SqlDbType.NVarChar);
            _FieldNativeDbTypes.Add("sc_sp_PK", (int)System.Data.SqlDbType.Int);
            _FieldNativeDbTypes.Add("sc_sp_DisplayName", (int)System.Data.SqlDbType.NVarChar);
            _FieldNativeDbTypes.Add("sc_sp_EmployeeNumber", (int)System.Data.SqlDbType.NVarChar);
            _FieldNativeDbTypes.Add("sc_PayrollDate", (int)System.Data.SqlDbType.DateTime);
            _FieldNativeDbTypes.Add("sc_PayrollDrawBalanceAdjustmentAmount", (int)System.Data.SqlDbType.Money);
            _FieldNativeDbTypes.Add("sc_PayrollWagePerHour", (int)System.Data.SqlDbType.Money);
            _FieldNativeDbTypes.Add("sc_PayrollHours", (int)System.Data.SqlDbType.Real);
            _FieldNativeDbTypes.Add("sc_CreatedBy_us_PK", (int)System.Data.SqlDbType.Int);
            _FieldNativeDbTypes.Add("sc_CreatedBy_us_DisplayName", (int)System.Data.SqlDbType.NVarChar);
            _FieldNativeDbTypes.Add("sc_CreatedAt", (int)System.Data.SqlDbType.DateTime);
            _FieldNativeDbTypes.Add("sc_ModifiedBy_us_PK", (int)System.Data.SqlDbType.Int);
            _FieldNativeDbTypes.Add("sc_ModifiedBy_us_DisplayName", (int)System.Data.SqlDbType.NVarChar);
            _FieldNativeDbTypes.Add("sc_ModifiedAt", (int)System.Data.SqlDbType.DateTime);
            _FieldNativeDbTypes.Add("sc_RowVersion", (int)System.Data.SqlDbType.Int);
            _FieldNativeDbTypes.Add("sc_DrawBalanceAdjustmentAmount", (int)System.Data.SqlDbType.Money);
            _FieldNativeDbTypes.Add("sc_ChristmasClubAdjustmentAmount", (int)System.Data.SqlDbType.Money);
            _FieldNativeDbTypes.Add("sc_Note", (int)System.Data.SqlDbType.NVarChar);
            _FieldNativeDbTypes.Add("sc_sp_InactiveDate", (int)System.Data.SqlDbType.DateTime);

            _FieldPermissionKeys = new Dictionary<string, string>(21);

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
        /// A PropertyDescriptor class used to Get and Set the value of fields within the SalesCompensationViewBO business object.
        /// </summary>
        private class FieldDescriptor :
        MicroFour.StrataFrame.Business.FieldPropertyDescriptor<SalesCompensationViewBOFieldNames>
        {
            public FieldDescriptor(SalesCompensationViewBOFieldNames field, Type fieldType) :
                base(field, fieldType) { }
            private static Type _ComponentType = typeof(SalesCompensationViewBO);
            public override object GetValue(object component)
            {
                switch (this.Field)
                {
                    case SalesCompensationViewBOFieldNames.sc_PK:
                        return ((SalesCompensationViewBO)component).sc_PK;
                    case SalesCompensationViewBOFieldNames.sc_sp_loc_PK:
                        return ((SalesCompensationViewBO)component).sc_sp_loc_PK;
                    case SalesCompensationViewBOFieldNames.sc_sp_loc_Description:
                        return ((SalesCompensationViewBO)component).sc_sp_loc_Description;
                    case SalesCompensationViewBOFieldNames.sc_sp_PK:
                        return ((SalesCompensationViewBO)component).sc_sp_PK;
                    case SalesCompensationViewBOFieldNames.sc_sp_DisplayName:
                        return ((SalesCompensationViewBO)component).sc_sp_DisplayName;
                    case SalesCompensationViewBOFieldNames.sc_sp_EmployeeNumber:
                        return ((SalesCompensationViewBO)component).sc_sp_EmployeeNumber;
                    case SalesCompensationViewBOFieldNames.sc_PayrollDate:
                        return ((SalesCompensationViewBO)component).sc_PayrollDate;
                    case SalesCompensationViewBOFieldNames.sc_PayrollDrawBalanceAdjustmentAmount:
                        return ((SalesCompensationViewBO)component).sc_PayrollDrawBalanceAdjustmentAmount;
                    case SalesCompensationViewBOFieldNames.sc_PayrollWagePerHour:
                        return ((SalesCompensationViewBO)component).sc_PayrollWagePerHour;
                    case SalesCompensationViewBOFieldNames.sc_PayrollHours:
                        return ((SalesCompensationViewBO)component).sc_PayrollHours;
                    case SalesCompensationViewBOFieldNames.sc_CreatedBy_us_PK:
                        return ((SalesCompensationViewBO)component).sc_CreatedBy_us_PK;
                    case SalesCompensationViewBOFieldNames.sc_CreatedBy_us_DisplayName:
                        return ((SalesCompensationViewBO)component).sc_CreatedBy_us_DisplayName;
                    case SalesCompensationViewBOFieldNames.sc_CreatedAt:
                        return ((SalesCompensationViewBO)component).sc_CreatedAt;
                    case SalesCompensationViewBOFieldNames.sc_ModifiedBy_us_PK:
                        return ((SalesCompensationViewBO)component).sc_ModifiedBy_us_PK;
                    case SalesCompensationViewBOFieldNames.sc_ModifiedBy_us_DisplayName:
                        return ((SalesCompensationViewBO)component).sc_ModifiedBy_us_DisplayName;
                    case SalesCompensationViewBOFieldNames.sc_ModifiedAt:
                        return ((SalesCompensationViewBO)component).sc_ModifiedAt;
                    case SalesCompensationViewBOFieldNames.sc_RowVersion:
                        return ((SalesCompensationViewBO)component).sc_RowVersion;
                    case SalesCompensationViewBOFieldNames.sc_DrawBalanceAdjustmentAmount:
                        return ((SalesCompensationViewBO)component).sc_DrawBalanceAdjustmentAmount;
                    case SalesCompensationViewBOFieldNames.sc_ChristmasClubAdjustmentAmount:
                        return ((SalesCompensationViewBO)component).sc_ChristmasClubAdjustmentAmount;
                    case SalesCompensationViewBOFieldNames.sc_Note:
                        return ((SalesCompensationViewBO)component).sc_Note;
                    case SalesCompensationViewBOFieldNames.sc_sp_InactiveDate:
                        return ((SalesCompensationViewBO)component).sc_sp_InactiveDate;
                    default:
                        throw new BusinessLayerException("Field not supported.");
                }
            }
            public override void SetValue(object component, object value)
            {
                switch (this.Field)
                {
                    case SalesCompensationViewBOFieldNames.sc_PK:
                        ((SalesCompensationViewBO)component).sc_PK = (System.Int32)value;
                        break;
                    case SalesCompensationViewBOFieldNames.sc_sp_loc_PK:
                        ((SalesCompensationViewBO)component).sc_sp_loc_PK = (System.Int32)value;
                        break;
                    case SalesCompensationViewBOFieldNames.sc_sp_loc_Description:
                        ((SalesCompensationViewBO)component).sc_sp_loc_Description = (System.String)value;
                        break;
                    case SalesCompensationViewBOFieldNames.sc_sp_PK:
                        ((SalesCompensationViewBO)component).sc_sp_PK = (System.Int32)value;
                        break;
                    case SalesCompensationViewBOFieldNames.sc_sp_DisplayName:
                        ((SalesCompensationViewBO)component).sc_sp_DisplayName = (System.String)value;
                        break;
                    case SalesCompensationViewBOFieldNames.sc_sp_EmployeeNumber:
                        ((SalesCompensationViewBO)component).sc_sp_EmployeeNumber = (System.String)value;
                        break;
                    case SalesCompensationViewBOFieldNames.sc_PayrollDate:
                        ((SalesCompensationViewBO)component).sc_PayrollDate = (System.DateTime)value;
                        break;
                    case SalesCompensationViewBOFieldNames.sc_PayrollDrawBalanceAdjustmentAmount:
                        ((SalesCompensationViewBO)component).sc_PayrollDrawBalanceAdjustmentAmount = (System.Decimal)value;
                        break;
                    case SalesCompensationViewBOFieldNames.sc_PayrollWagePerHour:
                        ((SalesCompensationViewBO)component).sc_PayrollWagePerHour = (System.Decimal)value;
                        break;
                    case SalesCompensationViewBOFieldNames.sc_PayrollHours:
                        ((SalesCompensationViewBO)component).sc_PayrollHours = (System.Single)value;
                        break;
                    case SalesCompensationViewBOFieldNames.sc_CreatedBy_us_PK:
                        ((SalesCompensationViewBO)component).sc_CreatedBy_us_PK = (System.Int32)value;
                        break;
                    case SalesCompensationViewBOFieldNames.sc_CreatedBy_us_DisplayName:
                        ((SalesCompensationViewBO)component).sc_CreatedBy_us_DisplayName = (System.String)value;
                        break;
                    case SalesCompensationViewBOFieldNames.sc_CreatedAt:
                        ((SalesCompensationViewBO)component).sc_CreatedAt = (System.DateTime)value;
                        break;
                    case SalesCompensationViewBOFieldNames.sc_ModifiedBy_us_PK:
                        ((SalesCompensationViewBO)component).sc_ModifiedBy_us_PK = (System.Int32)value;
                        break;
                    case SalesCompensationViewBOFieldNames.sc_ModifiedBy_us_DisplayName:
                        ((SalesCompensationViewBO)component).sc_ModifiedBy_us_DisplayName = (System.String)value;
                        break;
                    case SalesCompensationViewBOFieldNames.sc_ModifiedAt:
                        ((SalesCompensationViewBO)component).sc_ModifiedAt = (System.DateTime)value;
                        break;
                    case SalesCompensationViewBOFieldNames.sc_RowVersion:
                        ((SalesCompensationViewBO)component).sc_RowVersion = (System.Int32)value;
                        break;
                    case SalesCompensationViewBOFieldNames.sc_DrawBalanceAdjustmentAmount:
                        ((SalesCompensationViewBO)component).sc_DrawBalanceAdjustmentAmount = (System.Decimal)value;
                        break;
                    case SalesCompensationViewBOFieldNames.sc_ChristmasClubAdjustmentAmount:
                        ((SalesCompensationViewBO)component).sc_ChristmasClubAdjustmentAmount = (System.Decimal)value;
                        break;
                    case SalesCompensationViewBOFieldNames.sc_Note:
                        ((SalesCompensationViewBO)component).sc_Note = (System.String)value;
                        break;
                    case SalesCompensationViewBOFieldNames.sc_sp_InactiveDate:
                        ((SalesCompensationViewBO)component).sc_sp_InactiveDate = (System.DateTime)value;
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
