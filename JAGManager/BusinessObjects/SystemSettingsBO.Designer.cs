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
    partial class SystemSettingsBO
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
            // SystemSettingsBO
            // 
            this.RowVersionOrTimestampColumn = "ss_RowVersion";
            this.UpdateConcurrencyType = MicroFour.StrataFrame.Data.ConcurrencyTypeOptions.OptimisticRowVersion;
            this.BeforeSave += new MicroFour.StrataFrame.Business.BusinessLayer.BeforeSaveEventHandler(this.SystemSettingsBO_BeforeSave);
            this.CheckRulesOnCurrentRow += new MicroFour.StrataFrame.Business.BusinessLayer.CheckRulesOnCurrentRowEventHandler(this.SystemSettingsBO_CheckRulesOnCurrentRow);
            this.SetDefaultValues += new MicroFour.StrataFrame.Business.BusinessLayer.SetDefaultValuesEventHandler(this.SystemSettingsBO_SetDefaultValues);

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
                return "[ss_PK],[ss_PayrollWagePerHour],[ss_CreatedBy_us_PK],[ss_CreatedAt],[ss_ModifiedBy_us_PK],[ss_ModifiedAt],[ss_RowVersion]";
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

        private static string[] _PrimaryKeyFields = new string[] { "ss_PK" };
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
                return "SystemSettings";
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
new DataColumn("ss_PK", typeof(System.Int32)),
new DataColumn("ss_PayrollWagePerHour", typeof(System.Decimal)),
new DataColumn("ss_CreatedBy_us_PK", typeof(System.Int32)),
new DataColumn("ss_CreatedAt", typeof(System.DateTime)),
new DataColumn("ss_ModifiedBy_us_PK", typeof(System.Int32)),
new DataColumn("ss_ModifiedAt", typeof(System.DateTime)),
new DataColumn("ss_RowVersion", typeof(System.Int32))};
        }

        /// <summary>
        /// Adds a broken rule to the business object's collection
        /// </summary>
        protected void AddBrokenRule(SystemSettingsBOFieldNames Field, string ErrorMessage)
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
        protected void AddBrokenRuleByKey(SystemSettingsBOFieldNames Field, string ErrorMessageKey)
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
        /// ss_PK
        /// </summary>
        [Browsable(false),
         BusinessFieldDisplayInEditor(),
         Description("ss_PK"),
         DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
        public System.Int32 ss_PK
        {
            get
            {
                return (System.Int32)this.CurrentRow["ss_PK"];
            }
            set
            {
                this.CurrentRow["ss_PK"] = value;
            }
        }

        /// <summary>
        /// ss_PayrollWagePerHour
        /// </summary>
        [Browsable(false),
         BusinessFieldDisplayInEditor(),
         Description("ss_PayrollWagePerHour"),
         DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
        public System.Decimal ss_PayrollWagePerHour
        {
            get
            {
                return (System.Decimal)this.CurrentRow["ss_PayrollWagePerHour"];
            }
            set
            {
                this.CurrentRow["ss_PayrollWagePerHour"] = value;
            }
        }

        /// <summary>
        /// ss_CreatedBy_us_PK
        /// </summary>
        [Browsable(false),
         BusinessFieldDisplayInEditor(),
         Description("ss_CreatedBy_us_PK"),
         DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
        public System.Int32 ss_CreatedBy_us_PK
        {
            get
            {
                return (System.Int32)this.CurrentRow["ss_CreatedBy_us_PK"];
            }
            set
            {
                this.CurrentRow["ss_CreatedBy_us_PK"] = value;
            }
        }

        /// <summary>
        /// ss_CreatedAt
        /// </summary>
        [Browsable(false),
         BusinessFieldDisplayInEditor(),
         Description("ss_CreatedAt"),
         DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
        public System.DateTime ss_CreatedAt
        {
            get
            {
                return (System.DateTime)this.CurrentRow["ss_CreatedAt"];
            }
            set
            {
                this.CurrentRow["ss_CreatedAt"] = value;
            }
        }

        /// <summary>
        /// ss_ModifiedBy_us_PK
        /// </summary>
        [Browsable(false),
         BusinessFieldDisplayInEditor(),
         Description("ss_ModifiedBy_us_PK"),
         DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
        public System.Int32 ss_ModifiedBy_us_PK
        {
            get
            {
                return (System.Int32)this.CurrentRow["ss_ModifiedBy_us_PK"];
            }
            set
            {
                this.CurrentRow["ss_ModifiedBy_us_PK"] = value;
            }
        }

        /// <summary>
        /// ss_ModifiedAt
        /// </summary>
        [Browsable(false),
         BusinessFieldDisplayInEditor(),
         Description("ss_ModifiedAt"),
         DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
        public System.DateTime ss_ModifiedAt
        {
            get
            {
                return (System.DateTime)this.CurrentRow["ss_ModifiedAt"];
            }
            set
            {
                this.CurrentRow["ss_ModifiedAt"] = value;
            }
        }

        /// <summary>
        /// ss_RowVersion
        /// </summary>
        [Browsable(false),
         BusinessFieldDisplayInEditor(),
         Description("ss_RowVersion"),
         DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
        public System.Int32 ss_RowVersion
        {
            get
            {
                return (System.Int32)this.CurrentRow["ss_RowVersion"];
            }
            set
            {
                this.CurrentRow["ss_RowVersion"] = value;
            }
        }

        #endregion

        #region Field Property Events

        #endregion

        #region Nested Types & Field Security

        /// <summary>
        /// Contains all of the field names that belong to the business object.
        /// </summary>
        public enum SystemSettingsBOFieldNames
        {
            ss_PK,
            ss_PayrollWagePerHour,
            ss_CreatedBy_us_PK,
            ss_CreatedAt,
            ss_ModifiedBy_us_PK,
            ss_ModifiedAt,
            ss_RowVersion,
            CUSTOM_FIELD
        }

        /// <summary>
        /// Gets the System.Type of the enumeration that contains the field names for the business object.
        /// </summary>
        public override System.Type GetFieldEnumType()
        {
            return typeof(SystemSettingsBOFieldNames);
        }

        /// <summary>
        /// Creates a new CheckFieldSecurityEventArgs object that can be used with this business object type.
        /// </summary>
        protected override CheckFieldSecurityEventArgsBase CreateNewFieldSecurityEventArgs(System.Enum Field, string CustomField, string PermissionKey, PermissionInfo Perm)
        {
            return new CheckFieldSecurityEventArgs<SystemSettingsBOFieldNames>(Field, CustomField, PermissionKey, Perm);
        }

        /// <summary>
        /// Describes a method that will handle the CheckFieldScurity event.
        /// </summary>
        public delegate void CheckFieldSecurityEventHandler(object sender, CheckFieldSecurityEventArgs<SystemSettingsBOFieldNames> e);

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
                this.CheckFieldSecurity(this, (CheckFieldSecurityEventArgs<SystemSettingsBOFieldNames>)e);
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
        /// Initializes the static members of the SystemSettingsBO class.
        /// </summary>
        static SystemSettingsBO()
        {
            //-- Create the new shared dictionary and populate it with an 
            //   instance of each property descriptor
            _PropertyDescriptors = new PropertyDescriptorDictionary(12);
            _PropertyDescriptors.Add("ss_PK", new FieldDescriptor(SystemSettingsBOFieldNames.ss_PK, typeof(System.Int32)));
            _PropertyDescriptors.Add("ss_PayrollWagePerHour", new FieldDescriptor(SystemSettingsBOFieldNames.ss_PayrollWagePerHour, typeof(System.Decimal)));
            _PropertyDescriptors.Add("ss_CreatedBy_us_PK", new FieldDescriptor(SystemSettingsBOFieldNames.ss_CreatedBy_us_PK, typeof(System.Int32)));
            _PropertyDescriptors.Add("ss_CreatedAt", new FieldDescriptor(SystemSettingsBOFieldNames.ss_CreatedAt, typeof(System.DateTime)));
            _PropertyDescriptors.Add("ss_ModifiedBy_us_PK", new FieldDescriptor(SystemSettingsBOFieldNames.ss_ModifiedBy_us_PK, typeof(System.Int32)));
            _PropertyDescriptors.Add("ss_ModifiedAt", new FieldDescriptor(SystemSettingsBOFieldNames.ss_ModifiedAt, typeof(System.DateTime)));
            _PropertyDescriptors.Add("ss_RowVersion", new FieldDescriptor(SystemSettingsBOFieldNames.ss_RowVersion, typeof(System.Int32)));

            _AllFieldsList = new List<string>(7);
            _AllFieldsList.Add("ss_PK");
            _AllFieldsList.Add("ss_PayrollWagePerHour");
            _AllFieldsList.Add("ss_CreatedBy_us_PK");
            _AllFieldsList.Add("ss_CreatedAt");
            _AllFieldsList.Add("ss_ModifiedBy_us_PK");
            _AllFieldsList.Add("ss_ModifiedAt");
            _AllFieldsList.Add("ss_RowVersion");

            _FieldDbTypes = new Dictionary<string, DbType>(7);
            _FieldDbTypes.Add("ss_PK", DbType.Int32);
            _FieldDbTypes.Add("ss_PayrollWagePerHour", DbType.Currency);
            _FieldDbTypes.Add("ss_CreatedBy_us_PK", DbType.Int32);
            _FieldDbTypes.Add("ss_CreatedAt", DbType.DateTime);
            _FieldDbTypes.Add("ss_ModifiedBy_us_PK", DbType.Int32);
            _FieldDbTypes.Add("ss_ModifiedAt", DbType.DateTime);
            _FieldDbTypes.Add("ss_RowVersion", DbType.Int32);

            _FieldEnums = new BusinessLayerFieldEnumDictionary(8);
            _FieldEnums.Add("ss_PK", SystemSettingsBOFieldNames.ss_PK);
            _FieldEnums.Add("ss_PayrollWagePerHour", SystemSettingsBOFieldNames.ss_PayrollWagePerHour);
            _FieldEnums.Add("ss_CreatedBy_us_PK", SystemSettingsBOFieldNames.ss_CreatedBy_us_PK);
            _FieldEnums.Add("ss_CreatedAt", SystemSettingsBOFieldNames.ss_CreatedAt);
            _FieldEnums.Add("ss_ModifiedBy_us_PK", SystemSettingsBOFieldNames.ss_ModifiedBy_us_PK);
            _FieldEnums.Add("ss_ModifiedAt", SystemSettingsBOFieldNames.ss_ModifiedAt);
            _FieldEnums.Add("ss_RowVersion", SystemSettingsBOFieldNames.ss_RowVersion);
            _FieldEnums.Add("CUSTOM_FIELD", SystemSettingsBOFieldNames.CUSTOM_FIELD);

            _FieldLengths = new Dictionary<string, int>(7);
            _FieldLengths.Add("ss_PK", 0);
            _FieldLengths.Add("ss_PayrollWagePerHour", 0);
            _FieldLengths.Add("ss_CreatedBy_us_PK", 0);
            _FieldLengths.Add("ss_CreatedAt", 0);
            _FieldLengths.Add("ss_ModifiedBy_us_PK", 0);
            _FieldLengths.Add("ss_ModifiedAt", 0);
            _FieldLengths.Add("ss_RowVersion", 0);

            _FieldNativeDbTypes = new Dictionary<string, int>(7);
            _FieldNativeDbTypes.Add("ss_PK", (int)System.Data.SqlDbType.Int);
            _FieldNativeDbTypes.Add("ss_PayrollWagePerHour", (int)System.Data.SqlDbType.Money);
            _FieldNativeDbTypes.Add("ss_CreatedBy_us_PK", (int)System.Data.SqlDbType.Int);
            _FieldNativeDbTypes.Add("ss_CreatedAt", (int)System.Data.SqlDbType.DateTime);
            _FieldNativeDbTypes.Add("ss_ModifiedBy_us_PK", (int)System.Data.SqlDbType.Int);
            _FieldNativeDbTypes.Add("ss_ModifiedAt", (int)System.Data.SqlDbType.DateTime);
            _FieldNativeDbTypes.Add("ss_RowVersion", (int)System.Data.SqlDbType.Int);

            _FieldPermissionKeys = new Dictionary<string, string>(7);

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
        /// A PropertyDescriptor class used to Get and Set the value of fields within the SystemSettingsBO business object.
        /// </summary>
        private class FieldDescriptor :
        MicroFour.StrataFrame.Business.FieldPropertyDescriptor<SystemSettingsBOFieldNames>
        {
            public FieldDescriptor(SystemSettingsBOFieldNames field, Type fieldType) :
                base(field, fieldType) { }
            private static Type _ComponentType = typeof(SystemSettingsBO);
            public override object GetValue(object component)
            {
                switch (this.Field)
                {
                    case SystemSettingsBOFieldNames.ss_PK:
                        return ((SystemSettingsBO)component).ss_PK;
                    case SystemSettingsBOFieldNames.ss_PayrollWagePerHour:
                        return ((SystemSettingsBO)component).ss_PayrollWagePerHour;
                    case SystemSettingsBOFieldNames.ss_CreatedBy_us_PK:
                        return ((SystemSettingsBO)component).ss_CreatedBy_us_PK;
                    case SystemSettingsBOFieldNames.ss_CreatedAt:
                        return ((SystemSettingsBO)component).ss_CreatedAt;
                    case SystemSettingsBOFieldNames.ss_ModifiedBy_us_PK:
                        return ((SystemSettingsBO)component).ss_ModifiedBy_us_PK;
                    case SystemSettingsBOFieldNames.ss_ModifiedAt:
                        return ((SystemSettingsBO)component).ss_ModifiedAt;
                    case SystemSettingsBOFieldNames.ss_RowVersion:
                        return ((SystemSettingsBO)component).ss_RowVersion;
                    default:
                        throw new BusinessLayerException("Field not supported.");
                }
            }
            public override void SetValue(object component, object value)
            {
                switch (this.Field)
                {
                    case SystemSettingsBOFieldNames.ss_PK:
                        ((SystemSettingsBO)component).ss_PK = (System.Int32)value;
                        break;
                    case SystemSettingsBOFieldNames.ss_PayrollWagePerHour:
                        ((SystemSettingsBO)component).ss_PayrollWagePerHour = (System.Decimal)value;
                        break;
                    case SystemSettingsBOFieldNames.ss_CreatedBy_us_PK:
                        ((SystemSettingsBO)component).ss_CreatedBy_us_PK = (System.Int32)value;
                        break;
                    case SystemSettingsBOFieldNames.ss_CreatedAt:
                        ((SystemSettingsBO)component).ss_CreatedAt = (System.DateTime)value;
                        break;
                    case SystemSettingsBOFieldNames.ss_ModifiedBy_us_PK:
                        ((SystemSettingsBO)component).ss_ModifiedBy_us_PK = (System.Int32)value;
                        break;
                    case SystemSettingsBOFieldNames.ss_ModifiedAt:
                        ((SystemSettingsBO)component).ss_ModifiedAt = (System.DateTime)value;
                        break;
                    case SystemSettingsBOFieldNames.ss_RowVersion:
                        ((SystemSettingsBO)component).ss_RowVersion = (System.Int32)value;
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
