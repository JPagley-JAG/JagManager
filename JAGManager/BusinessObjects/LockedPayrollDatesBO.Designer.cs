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
    partial class LockedPayrollDatesBO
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
            // LockedPayrollDates
            // 
            this.RowVersionOrTimestampColumn = "lpd_RowVersion";
            this.UpdateConcurrencyType = MicroFour.StrataFrame.Data.ConcurrencyTypeOptions.OptimisticRowVersion;
            this.BeforeSave += new MicroFour.StrataFrame.Business.BusinessLayer.BeforeSaveEventHandler(this.LockedPayrollDates_BeforeSave);
            this.CheckRulesOnCurrentRow += new MicroFour.StrataFrame.Business.BusinessLayer.CheckRulesOnCurrentRowEventHandler(this.LockedPayrollDates_CheckRulesOnCurrentRow);
            this.SetDefaultValues += new MicroFour.StrataFrame.Business.BusinessLayer.SetDefaultValuesEventHandler(this.LockedPayrollDates_SetDefaultValues);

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
                return "[lpd_PK],[lpd_Date],[lpd_IsLocked],[lpd_CreatedBy_us_PK],[lpd_CreatedAt],[lpd_ModifiedBy_us_PK],[lpd_ModifiedAt],[lpd_RowVersion]";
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

        private static string[] _PrimaryKeyFields = new string[] { "lpd_PK" };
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
                return "LockedPayrollDates";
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
new DataColumn("lpd_PK", typeof(System.Int32)),
new DataColumn("lpd_Date", typeof(System.DateTime)),
new DataColumn("lpd_IsLocked", typeof(System.Boolean)),
new DataColumn("lpd_CreatedBy_us_PK", typeof(System.Int32)),
new DataColumn("lpd_CreatedAt", typeof(System.DateTime)),
new DataColumn("lpd_ModifiedBy_us_PK", typeof(System.Int32)),
new DataColumn("lpd_ModifiedAt", typeof(System.DateTime)),
new DataColumn("lpd_RowVersion", typeof(System.Int32))};
        }

        /// <summary>
        /// Adds a broken rule to the business object's collection
        /// </summary>
        protected void AddBrokenRule(LockedPayrollDatesBOFieldNames Field, string ErrorMessage)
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
        protected void AddBrokenRuleByKey(LockedPayrollDatesBOFieldNames Field, string ErrorMessageKey)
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
        /// lpd_PK
        /// </summary>
        [Browsable(false),
         BusinessFieldDisplayInEditor(),
         Description("lpd_PK"),
         DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
        public System.Int32 lpd_PK
        {
            get
            {
                return (System.Int32)this.CurrentRow["lpd_PK"];
            }
            set
            {
                this.CurrentRow["lpd_PK"] = value;
            }
        }

        /// <summary>
        /// lpd_Date
        /// </summary>
        [Browsable(false),
         BusinessFieldDisplayInEditor(),
         Description("lpd_Date"),
         DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
        public System.DateTime lpd_Date
        {
            get
            {
                return (System.DateTime)this.CurrentRow["lpd_Date"];
            }
            set
            {
                this.CurrentRow["lpd_Date"] = value;
            }
        }

        /// <summary>
        /// lpd_IsLocked
        /// </summary>
        [Browsable(false),
         BusinessFieldDisplayInEditor(),
         Description("lpd_IsLocked"),
         DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
        public System.Boolean lpd_IsLocked
        {
            get
            {
                return (System.Boolean)this.CurrentRow["lpd_IsLocked"];
            }
            set
            {
                this.CurrentRow["lpd_IsLocked"] = value;
            }
        }

        /// <summary>
        /// lpd_CreatedBy_us_PK
        /// </summary>
        [Browsable(false),
         BusinessFieldDisplayInEditor(),
         Description("lpd_CreatedBy_us_PK"),
         DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
        public System.Int32 lpd_CreatedBy_us_PK
        {
            get
            {
                return (System.Int32)this.CurrentRow["lpd_CreatedBy_us_PK"];
            }
            set
            {
                this.CurrentRow["lpd_CreatedBy_us_PK"] = value;
            }
        }

        /// <summary>
        /// lpd_CreatedAt
        /// </summary>
        [Browsable(false),
         BusinessFieldDisplayInEditor(),
         Description("lpd_CreatedAt"),
         DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
        public System.DateTime lpd_CreatedAt
        {
            get
            {
                return (System.DateTime)this.CurrentRow["lpd_CreatedAt"];
            }
            set
            {
                this.CurrentRow["lpd_CreatedAt"] = value;
            }
        }

        /// <summary>
        /// lpd_ModifiedBy_us_PK
        /// </summary>
        [Browsable(false),
         BusinessFieldDisplayInEditor(),
         Description("lpd_ModifiedBy_us_PK"),
         DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
        public System.Int32 lpd_ModifiedBy_us_PK
        {
            get
            {
                return (System.Int32)this.CurrentRow["lpd_ModifiedBy_us_PK"];
            }
            set
            {
                this.CurrentRow["lpd_ModifiedBy_us_PK"] = value;
            }
        }

        /// <summary>
        /// lpd_ModifiedAt
        /// </summary>
        [Browsable(false),
         BusinessFieldDisplayInEditor(),
         Description("lpd_ModifiedAt"),
         DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
        public System.DateTime lpd_ModifiedAt
        {
            get
            {
                return (System.DateTime)this.CurrentRow["lpd_ModifiedAt"];
            }
            set
            {
                this.CurrentRow["lpd_ModifiedAt"] = value;
            }
        }

        /// <summary>
        /// lpd_RowVersion
        /// </summary>
        [Browsable(false),
         BusinessFieldDisplayInEditor(),
         Description("lpd_RowVersion"),
         DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
        public System.Int32 lpd_RowVersion
        {
            get
            {
                return (System.Int32)this.CurrentRow["lpd_RowVersion"];
            }
            set
            {
                this.CurrentRow["lpd_RowVersion"] = value;
            }
        }

        #endregion

        #region Field Property Events

        #endregion

        #region Nested Types & Field Security

        /// <summary>
        /// Contains all of the field names that belong to the business object.
        /// </summary>
        public enum LockedPayrollDatesBOFieldNames
        {
            lpd_PK,
            lpd_Date,
            lpd_IsLocked,
            lpd_CreatedBy_us_PK,
            lpd_CreatedAt,
            lpd_ModifiedBy_us_PK,
            lpd_ModifiedAt,
            lpd_RowVersion,
            CUSTOM_FIELD
        }

        /// <summary>
        /// Gets the System.Type of the enumeration that contains the field names for the business object.
        /// </summary>
        public override System.Type GetFieldEnumType()
        {
            return typeof(LockedPayrollDatesBOFieldNames);
        }

        /// <summary>
        /// Creates a new CheckFieldSecurityEventArgs object that can be used with this business object type.
        /// </summary>
        protected override CheckFieldSecurityEventArgsBase CreateNewFieldSecurityEventArgs(System.Enum Field, string CustomField, string PermissionKey, PermissionInfo Perm)
        {
            return new CheckFieldSecurityEventArgs<LockedPayrollDatesBOFieldNames>(Field, CustomField, PermissionKey, Perm);
        }

        /// <summary>
        /// Describes a method that will handle the CheckFieldScurity event.
        /// </summary>
        public delegate void CheckFieldSecurityEventHandler(object sender, CheckFieldSecurityEventArgs<LockedPayrollDatesBOFieldNames> e);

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
                this.CheckFieldSecurity(this, (CheckFieldSecurityEventArgs<LockedPayrollDatesBOFieldNames>)e);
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
        /// Initializes the static members of the LockedPayrollDatesBO class.
        /// </summary>
        static LockedPayrollDatesBO()
        {
            //-- Create the new shared dictionary and populate it with an 
            //   instance of each property descriptor
            _PropertyDescriptors = new PropertyDescriptorDictionary(13);
            _PropertyDescriptors.Add("lpd_PK", new FieldDescriptor(LockedPayrollDatesBOFieldNames.lpd_PK, typeof(System.Int32)));
            _PropertyDescriptors.Add("lpd_Date", new FieldDescriptor(LockedPayrollDatesBOFieldNames.lpd_Date, typeof(System.DateTime)));
            _PropertyDescriptors.Add("lpd_IsLocked", new FieldDescriptor(LockedPayrollDatesBOFieldNames.lpd_IsLocked, typeof(System.Boolean)));
            _PropertyDescriptors.Add("lpd_CreatedBy_us_PK", new FieldDescriptor(LockedPayrollDatesBOFieldNames.lpd_CreatedBy_us_PK, typeof(System.Int32)));
            _PropertyDescriptors.Add("lpd_CreatedAt", new FieldDescriptor(LockedPayrollDatesBOFieldNames.lpd_CreatedAt, typeof(System.DateTime)));
            _PropertyDescriptors.Add("lpd_ModifiedBy_us_PK", new FieldDescriptor(LockedPayrollDatesBOFieldNames.lpd_ModifiedBy_us_PK, typeof(System.Int32)));
            _PropertyDescriptors.Add("lpd_ModifiedAt", new FieldDescriptor(LockedPayrollDatesBOFieldNames.lpd_ModifiedAt, typeof(System.DateTime)));
            _PropertyDescriptors.Add("lpd_RowVersion", new FieldDescriptor(LockedPayrollDatesBOFieldNames.lpd_RowVersion, typeof(System.Int32)));

            _AllFieldsList = new List<string>(8);
            _AllFieldsList.Add("lpd_PK");
            _AllFieldsList.Add("lpd_Date");
            _AllFieldsList.Add("lpd_IsLocked");
            _AllFieldsList.Add("lpd_CreatedBy_us_PK");
            _AllFieldsList.Add("lpd_CreatedAt");
            _AllFieldsList.Add("lpd_ModifiedBy_us_PK");
            _AllFieldsList.Add("lpd_ModifiedAt");
            _AllFieldsList.Add("lpd_RowVersion");

            _FieldDbTypes = new Dictionary<string, DbType>(8);
            _FieldDbTypes.Add("lpd_PK", DbType.Int32);
            _FieldDbTypes.Add("lpd_Date", DbType.DateTime);
            _FieldDbTypes.Add("lpd_IsLocked", DbType.Boolean);
            _FieldDbTypes.Add("lpd_CreatedBy_us_PK", DbType.Int32);
            _FieldDbTypes.Add("lpd_CreatedAt", DbType.DateTime);
            _FieldDbTypes.Add("lpd_ModifiedBy_us_PK", DbType.Int32);
            _FieldDbTypes.Add("lpd_ModifiedAt", DbType.DateTime);
            _FieldDbTypes.Add("lpd_RowVersion", DbType.Int32);

            _FieldEnums = new BusinessLayerFieldEnumDictionary(9);
            _FieldEnums.Add("lpd_PK", LockedPayrollDatesBOFieldNames.lpd_PK);
            _FieldEnums.Add("lpd_Date", LockedPayrollDatesBOFieldNames.lpd_Date);
            _FieldEnums.Add("lpd_IsLocked", LockedPayrollDatesBOFieldNames.lpd_IsLocked);
            _FieldEnums.Add("lpd_CreatedBy_us_PK", LockedPayrollDatesBOFieldNames.lpd_CreatedBy_us_PK);
            _FieldEnums.Add("lpd_CreatedAt", LockedPayrollDatesBOFieldNames.lpd_CreatedAt);
            _FieldEnums.Add("lpd_ModifiedBy_us_PK", LockedPayrollDatesBOFieldNames.lpd_ModifiedBy_us_PK);
            _FieldEnums.Add("lpd_ModifiedAt", LockedPayrollDatesBOFieldNames.lpd_ModifiedAt);
            _FieldEnums.Add("lpd_RowVersion", LockedPayrollDatesBOFieldNames.lpd_RowVersion);
            _FieldEnums.Add("CUSTOM_FIELD", LockedPayrollDatesBOFieldNames.CUSTOM_FIELD);

            _FieldLengths = new Dictionary<string, int>(8);
            _FieldLengths.Add("lpd_PK", 0);
            _FieldLengths.Add("lpd_Date", 0);
            _FieldLengths.Add("lpd_IsLocked", 0);
            _FieldLengths.Add("lpd_CreatedBy_us_PK", 0);
            _FieldLengths.Add("lpd_CreatedAt", 0);
            _FieldLengths.Add("lpd_ModifiedBy_us_PK", 0);
            _FieldLengths.Add("lpd_ModifiedAt", 0);
            _FieldLengths.Add("lpd_RowVersion", 0);

            _FieldNativeDbTypes = new Dictionary<string, int>(8);
            _FieldNativeDbTypes.Add("lpd_PK", (int)System.Data.SqlDbType.Int);
            _FieldNativeDbTypes.Add("lpd_Date", (int)System.Data.SqlDbType.DateTime);
            _FieldNativeDbTypes.Add("lpd_IsLocked", (int)System.Data.SqlDbType.Bit);
            _FieldNativeDbTypes.Add("lpd_CreatedBy_us_PK", (int)System.Data.SqlDbType.Int);
            _FieldNativeDbTypes.Add("lpd_CreatedAt", (int)System.Data.SqlDbType.DateTime);
            _FieldNativeDbTypes.Add("lpd_ModifiedBy_us_PK", (int)System.Data.SqlDbType.Int);
            _FieldNativeDbTypes.Add("lpd_ModifiedAt", (int)System.Data.SqlDbType.DateTime);
            _FieldNativeDbTypes.Add("lpd_RowVersion", (int)System.Data.SqlDbType.Int);

            _FieldPermissionKeys = new Dictionary<string, string>(8);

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
        /// A PropertyDescriptor class used to Get and Set the value of fields within the LockedPayrollDatesBO business object.
        /// </summary>
        private class FieldDescriptor :
        MicroFour.StrataFrame.Business.FieldPropertyDescriptor<LockedPayrollDatesBOFieldNames>
        {
            public FieldDescriptor(LockedPayrollDatesBOFieldNames field, Type fieldType) :
                base(field, fieldType) { }
            private static Type _ComponentType = typeof(LockedPayrollDatesBO);
            public override object GetValue(object component)
            {
                switch (this.Field)
                {
                    case LockedPayrollDatesBOFieldNames.lpd_PK:
                        return ((LockedPayrollDatesBO)component).lpd_PK;
                    case LockedPayrollDatesBOFieldNames.lpd_Date:
                        return ((LockedPayrollDatesBO)component).lpd_Date;
                    case LockedPayrollDatesBOFieldNames.lpd_IsLocked:
                        return ((LockedPayrollDatesBO)component).lpd_IsLocked;
                    case LockedPayrollDatesBOFieldNames.lpd_CreatedBy_us_PK:
                        return ((LockedPayrollDatesBO)component).lpd_CreatedBy_us_PK;
                    case LockedPayrollDatesBOFieldNames.lpd_CreatedAt:
                        return ((LockedPayrollDatesBO)component).lpd_CreatedAt;
                    case LockedPayrollDatesBOFieldNames.lpd_ModifiedBy_us_PK:
                        return ((LockedPayrollDatesBO)component).lpd_ModifiedBy_us_PK;
                    case LockedPayrollDatesBOFieldNames.lpd_ModifiedAt:
                        return ((LockedPayrollDatesBO)component).lpd_ModifiedAt;
                    case LockedPayrollDatesBOFieldNames.lpd_RowVersion:
                        return ((LockedPayrollDatesBO)component).lpd_RowVersion;
                    default:
                        throw new BusinessLayerException("Field not supported.");
                }
            }
            public override void SetValue(object component, object value)
            {
                switch (this.Field)
                {
                    case LockedPayrollDatesBOFieldNames.lpd_PK:
                        ((LockedPayrollDatesBO)component).lpd_PK = (System.Int32)value;
                        break;
                    case LockedPayrollDatesBOFieldNames.lpd_Date:
                        ((LockedPayrollDatesBO)component).lpd_Date = (System.DateTime)value;
                        break;
                    case LockedPayrollDatesBOFieldNames.lpd_IsLocked:
                        ((LockedPayrollDatesBO)component).lpd_IsLocked = (System.Boolean)value;
                        break;
                    case LockedPayrollDatesBOFieldNames.lpd_CreatedBy_us_PK:
                        ((LockedPayrollDatesBO)component).lpd_CreatedBy_us_PK = (System.Int32)value;
                        break;
                    case LockedPayrollDatesBOFieldNames.lpd_CreatedAt:
                        ((LockedPayrollDatesBO)component).lpd_CreatedAt = (System.DateTime)value;
                        break;
                    case LockedPayrollDatesBOFieldNames.lpd_ModifiedBy_us_PK:
                        ((LockedPayrollDatesBO)component).lpd_ModifiedBy_us_PK = (System.Int32)value;
                        break;
                    case LockedPayrollDatesBOFieldNames.lpd_ModifiedAt:
                        ((LockedPayrollDatesBO)component).lpd_ModifiedAt = (System.DateTime)value;
                        break;
                    case LockedPayrollDatesBOFieldNames.lpd_RowVersion:
                        ((LockedPayrollDatesBO)component).lpd_RowVersion = (System.Int32)value;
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
