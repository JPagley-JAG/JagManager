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
    partial class LocationsViewBO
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

            this.CheckRulesOnCurrentRow += new CheckRulesOnCurrentRowEventHandler(LocationsViewBO_CheckRulesOnCurrentRow);
            this.SetDefaultValues += new SetDefaultValuesEventHandler(LocationsViewBO_SetDefaultValues);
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
                return "[loc_PK],[loc_Description],[loc_MinimumHourlyWage],[loc_IsInactive],[loc_CreatedBy_us_PK],[loc_CreatedAt],[loc_ModifiedBy_us_PK],[loc_ModifiedAt],[loc_RowVersion],[loc_CreatedBy_us_DisplayName],[loc_ModifiedBy_us_DisplayName]";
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
                return "LocationsView";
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
new DataColumn("loc_PK", typeof(System.Int32)),
new DataColumn("loc_Description", typeof(System.String)),
new DataColumn("loc_MinimumHourlyWage", typeof(System.Decimal)),
new DataColumn("loc_IsInactive", typeof(System.Boolean)),
new DataColumn("loc_CreatedBy_us_PK", typeof(System.Int32)),
new DataColumn("loc_CreatedAt", typeof(System.DateTime)),
new DataColumn("loc_ModifiedBy_us_PK", typeof(System.Int32)),
new DataColumn("loc_ModifiedAt", typeof(System.DateTime)),
new DataColumn("loc_RowVersion", typeof(System.Int32)),
new DataColumn("loc_CreatedBy_us_DisplayName", typeof(System.String)),
new DataColumn("loc_ModifiedBy_us_DisplayName", typeof(System.String))};
        }

        /// <summary>
        /// Adds a broken rule to the business object's collection
        /// </summary>
        protected void AddBrokenRule(LocationsViewBOFieldNames Field, string ErrorMessage)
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
        protected void AddBrokenRuleByKey(LocationsViewBOFieldNames Field, string ErrorMessageKey)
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
        /// loc_PK
        /// </summary>
        [Browsable(false),
         BusinessFieldDisplayInEditor(),
         Description("loc_PK"),
         DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
        public System.Int32 loc_PK
        {
            get
            {
                return (System.Int32)this.CurrentRow["loc_PK"];
            }
            set
            {
                this.CurrentRow["loc_PK"] = value;
            }
        }

        /// <summary>
        /// loc_Description
        /// </summary>
        [Browsable(false),
         BusinessFieldDisplayInEditor(),
         Description("loc_Description"),
         DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
        public System.String loc_Description
        {
            get
            {
                return (System.String)this.CurrentRow["loc_Description"];
            }
            set
            {
                this.CurrentRow["loc_Description"] = value;
            }
        }

        /// <summary>
        /// loc_MinimumHourlyWage
        /// </summary>
        [Browsable(false),
         BusinessFieldDisplayInEditor(),
         Description("loc_MinimumHourlyWage"),
         DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
        public System.Decimal loc_MinimumHourlyWage
        {
            get
            {
                return (System.Decimal)this.CurrentRow["loc_MinimumHourlyWage"];
            }
            set
            {
                this.CurrentRow["loc_MinimumHourlyWage"] = value;
            }
        }

        /// <summary>
        /// loc_IsInactive
        /// </summary>
        [Browsable(false),
         BusinessFieldDisplayInEditor(),
         Description("loc_IsInactive"),
         DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
        public System.Boolean loc_IsInactive
        {
            get
            {
                return (System.Boolean)this.CurrentRow["loc_IsInactive"];
            }
            set
            {
                this.CurrentRow["loc_IsInactive"] = value;
            }
        }

        /// <summary>
        /// loc_CreatedBy_us_PK
        /// </summary>
        [Browsable(false),
         BusinessFieldDisplayInEditor(),
         Description("loc_CreatedBy_us_PK"),
         DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
        public System.Int32 loc_CreatedBy_us_PK
        {
            get
            {
                return (System.Int32)this.CurrentRow["loc_CreatedBy_us_PK"];
            }
            set
            {
                this.CurrentRow["loc_CreatedBy_us_PK"] = value;
            }
        }

        /// <summary>
        /// loc_CreatedAt
        /// </summary>
        [Browsable(false),
         BusinessFieldDisplayInEditor(),
         Description("loc_CreatedAt"),
         DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
        public System.DateTime loc_CreatedAt
        {
            get
            {
                return (System.DateTime)this.CurrentRow["loc_CreatedAt"];
            }
            set
            {
                this.CurrentRow["loc_CreatedAt"] = value;
            }
        }

        /// <summary>
        /// loc_ModifiedBy_us_PK
        /// </summary>
        [Browsable(false),
         BusinessFieldDisplayInEditor(),
         Description("loc_ModifiedBy_us_PK"),
         DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
        public System.Int32 loc_ModifiedBy_us_PK
        {
            get
            {
                return (System.Int32)this.CurrentRow["loc_ModifiedBy_us_PK"];
            }
            set
            {
                this.CurrentRow["loc_ModifiedBy_us_PK"] = value;
            }
        }

        /// <summary>
        /// loc_ModifiedAt
        /// </summary>
        [Browsable(false),
         BusinessFieldDisplayInEditor(),
         Description("loc_ModifiedAt"),
         DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
        public System.DateTime loc_ModifiedAt
        {
            get
            {
                return (System.DateTime)this.CurrentRow["loc_ModifiedAt"];
            }
            set
            {
                this.CurrentRow["loc_ModifiedAt"] = value;
            }
        }

        /// <summary>
        /// loc_RowVersion
        /// </summary>
        [Browsable(false),
         BusinessFieldDisplayInEditor(),
         Description("loc_RowVersion"),
         DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
        public System.Int32 loc_RowVersion
        {
            get
            {
                return (System.Int32)this.CurrentRow["loc_RowVersion"];
            }
            set
            {
                this.CurrentRow["loc_RowVersion"] = value;
            }
        }

        /// <summary>
        /// loc_CreatedBy_us_DisplayName
        /// </summary>
        [Browsable(false),
         BusinessFieldDisplayInEditor(),
         Description("loc_CreatedBy_us_DisplayName"),
         DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
        public System.String loc_CreatedBy_us_DisplayName
        {
            get
            {
                return (System.String)this.CurrentRow["loc_CreatedBy_us_DisplayName"];
            }
            set
            {
                this.CurrentRow["loc_CreatedBy_us_DisplayName"] = value;
            }
        }

        /// <summary>
        /// loc_ModifiedBy_us_DisplayName
        /// </summary>
        [Browsable(false),
         BusinessFieldDisplayInEditor(),
         Description("loc_ModifiedBy_us_DisplayName"),
         DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
        public System.String loc_ModifiedBy_us_DisplayName
        {
            get
            {
                return (System.String)this.CurrentRow["loc_ModifiedBy_us_DisplayName"];
            }
            set
            {
                this.CurrentRow["loc_ModifiedBy_us_DisplayName"] = value;
            }
        }

        #endregion

        #region Field Property Events

        #endregion

        #region Nested Types & Field Security

        /// <summary>
        /// Contains all of the field names that belong to the business object.
        /// </summary>
        public enum LocationsViewBOFieldNames
        {
            loc_PK,
            loc_Description,
            loc_MinimumHourlyWage,
            loc_IsInactive,
            loc_CreatedBy_us_PK,
            loc_CreatedAt,
            loc_ModifiedBy_us_PK,
            loc_ModifiedAt,
            loc_RowVersion,
            loc_CreatedBy_us_DisplayName,
            loc_ModifiedBy_us_DisplayName,
            CUSTOM_FIELD
        }

        /// <summary>
        /// Gets the System.Type of the enumeration that contains the field names for the business object.
        /// </summary>
        public override System.Type GetFieldEnumType()
        {
            return typeof(LocationsViewBOFieldNames);
        }

        /// <summary>
        /// Creates a new CheckFieldSecurityEventArgs object that can be used with this business object type.
        /// </summary>
        protected override CheckFieldSecurityEventArgsBase CreateNewFieldSecurityEventArgs(System.Enum Field, string CustomField, string PermissionKey, PermissionInfo Perm)
        {
            return new CheckFieldSecurityEventArgs<LocationsViewBOFieldNames>(Field, CustomField, PermissionKey, Perm);
        }

        /// <summary>
        /// Describes a method that will handle the CheckFieldScurity event.
        /// </summary>
        public delegate void CheckFieldSecurityEventHandler(object sender, CheckFieldSecurityEventArgs<LocationsViewBOFieldNames> e);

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
                this.CheckFieldSecurity(this, (CheckFieldSecurityEventArgs<LocationsViewBOFieldNames>)e);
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
        /// Initializes the static members of the LocationsViewBO class.
        /// </summary>
        static LocationsViewBO()
        {
            //-- Create the new shared dictionary and populate it with an 
            //   instance of each property descriptor
            _PropertyDescriptors = new PropertyDescriptorDictionary(16);
            _PropertyDescriptors.Add("loc_PK", new FieldDescriptor(LocationsViewBOFieldNames.loc_PK, typeof(System.Int32)));
            _PropertyDescriptors.Add("loc_Description", new FieldDescriptor(LocationsViewBOFieldNames.loc_Description, typeof(System.String)));
            _PropertyDescriptors.Add("loc_MinimumHourlyWage", new FieldDescriptor(LocationsViewBOFieldNames.loc_MinimumHourlyWage, typeof(System.Decimal)));
            _PropertyDescriptors.Add("loc_IsInactive", new FieldDescriptor(LocationsViewBOFieldNames.loc_IsInactive, typeof(System.Boolean)));
            _PropertyDescriptors.Add("loc_CreatedBy_us_PK", new FieldDescriptor(LocationsViewBOFieldNames.loc_CreatedBy_us_PK, typeof(System.Int32)));
            _PropertyDescriptors.Add("loc_CreatedAt", new FieldDescriptor(LocationsViewBOFieldNames.loc_CreatedAt, typeof(System.DateTime)));
            _PropertyDescriptors.Add("loc_ModifiedBy_us_PK", new FieldDescriptor(LocationsViewBOFieldNames.loc_ModifiedBy_us_PK, typeof(System.Int32)));
            _PropertyDescriptors.Add("loc_ModifiedAt", new FieldDescriptor(LocationsViewBOFieldNames.loc_ModifiedAt, typeof(System.DateTime)));
            _PropertyDescriptors.Add("loc_RowVersion", new FieldDescriptor(LocationsViewBOFieldNames.loc_RowVersion, typeof(System.Int32)));
            _PropertyDescriptors.Add("loc_CreatedBy_us_DisplayName", new FieldDescriptor(LocationsViewBOFieldNames.loc_CreatedBy_us_DisplayName, typeof(System.String)));
            _PropertyDescriptors.Add("loc_ModifiedBy_us_DisplayName", new FieldDescriptor(LocationsViewBOFieldNames.loc_ModifiedBy_us_DisplayName, typeof(System.String)));

            _AllFieldsList = new List<string>(11);
            _AllFieldsList.Add("loc_PK");
            _AllFieldsList.Add("loc_Description");
            _AllFieldsList.Add("loc_MinimumHourlyWage");
            _AllFieldsList.Add("loc_IsInactive");
            _AllFieldsList.Add("loc_CreatedBy_us_PK");
            _AllFieldsList.Add("loc_CreatedAt");
            _AllFieldsList.Add("loc_ModifiedBy_us_PK");
            _AllFieldsList.Add("loc_ModifiedAt");
            _AllFieldsList.Add("loc_RowVersion");
            _AllFieldsList.Add("loc_CreatedBy_us_DisplayName");
            _AllFieldsList.Add("loc_ModifiedBy_us_DisplayName");

            _FieldDbTypes = new Dictionary<string, DbType>(11);
            _FieldDbTypes.Add("loc_PK", DbType.Int32);
            _FieldDbTypes.Add("loc_Description", DbType.String);
            _FieldDbTypes.Add("loc_MinimumHourlyWage", DbType.Currency);
            _FieldDbTypes.Add("loc_IsInactive", DbType.Boolean);
            _FieldDbTypes.Add("loc_CreatedBy_us_PK", DbType.Int32);
            _FieldDbTypes.Add("loc_CreatedAt", DbType.DateTime);
            _FieldDbTypes.Add("loc_ModifiedBy_us_PK", DbType.Int32);
            _FieldDbTypes.Add("loc_ModifiedAt", DbType.DateTime);
            _FieldDbTypes.Add("loc_RowVersion", DbType.Int32);
            _FieldDbTypes.Add("loc_CreatedBy_us_DisplayName", DbType.String);
            _FieldDbTypes.Add("loc_ModifiedBy_us_DisplayName", DbType.String);

            _FieldEnums = new BusinessLayerFieldEnumDictionary(12);
            _FieldEnums.Add("loc_PK", LocationsViewBOFieldNames.loc_PK);
            _FieldEnums.Add("loc_Description", LocationsViewBOFieldNames.loc_Description);
            _FieldEnums.Add("loc_MinimumHourlyWage", LocationsViewBOFieldNames.loc_MinimumHourlyWage);
            _FieldEnums.Add("loc_IsInactive", LocationsViewBOFieldNames.loc_IsInactive);
            _FieldEnums.Add("loc_CreatedBy_us_PK", LocationsViewBOFieldNames.loc_CreatedBy_us_PK);
            _FieldEnums.Add("loc_CreatedAt", LocationsViewBOFieldNames.loc_CreatedAt);
            _FieldEnums.Add("loc_ModifiedBy_us_PK", LocationsViewBOFieldNames.loc_ModifiedBy_us_PK);
            _FieldEnums.Add("loc_ModifiedAt", LocationsViewBOFieldNames.loc_ModifiedAt);
            _FieldEnums.Add("loc_RowVersion", LocationsViewBOFieldNames.loc_RowVersion);
            _FieldEnums.Add("loc_CreatedBy_us_DisplayName", LocationsViewBOFieldNames.loc_CreatedBy_us_DisplayName);
            _FieldEnums.Add("loc_ModifiedBy_us_DisplayName", LocationsViewBOFieldNames.loc_ModifiedBy_us_DisplayName);
            _FieldEnums.Add("CUSTOM_FIELD", LocationsViewBOFieldNames.CUSTOM_FIELD);

            _FieldLengths = new Dictionary<string, int>(11);
            _FieldLengths.Add("loc_PK", 0);
            _FieldLengths.Add("loc_Description", 50);
            _FieldLengths.Add("loc_MinimumHourlyWage", 0);
            _FieldLengths.Add("loc_IsInactive", 0);
            _FieldLengths.Add("loc_CreatedBy_us_PK", 0);
            _FieldLengths.Add("loc_CreatedAt", 0);
            _FieldLengths.Add("loc_ModifiedBy_us_PK", 0);
            _FieldLengths.Add("loc_ModifiedAt", 0);
            _FieldLengths.Add("loc_RowVersion", 0);
            _FieldLengths.Add("loc_CreatedBy_us_DisplayName", 101);
            _FieldLengths.Add("loc_ModifiedBy_us_DisplayName", 101);

            _FieldNativeDbTypes = new Dictionary<string, int>(11);
            _FieldNativeDbTypes.Add("loc_PK", (int)System.Data.SqlDbType.Int);
            _FieldNativeDbTypes.Add("loc_Description", (int)System.Data.SqlDbType.NVarChar);
            _FieldNativeDbTypes.Add("loc_MinimumHourlyWage", (int)System.Data.SqlDbType.Money);
            _FieldNativeDbTypes.Add("loc_IsInactive", (int)System.Data.SqlDbType.Bit);
            _FieldNativeDbTypes.Add("loc_CreatedBy_us_PK", (int)System.Data.SqlDbType.Int);
            _FieldNativeDbTypes.Add("loc_CreatedAt", (int)System.Data.SqlDbType.DateTime);
            _FieldNativeDbTypes.Add("loc_ModifiedBy_us_PK", (int)System.Data.SqlDbType.Int);
            _FieldNativeDbTypes.Add("loc_ModifiedAt", (int)System.Data.SqlDbType.DateTime);
            _FieldNativeDbTypes.Add("loc_RowVersion", (int)System.Data.SqlDbType.Int);
            _FieldNativeDbTypes.Add("loc_CreatedBy_us_DisplayName", (int)System.Data.SqlDbType.NVarChar);
            _FieldNativeDbTypes.Add("loc_ModifiedBy_us_DisplayName", (int)System.Data.SqlDbType.NVarChar);

            _FieldPermissionKeys = new Dictionary<string, string>(11);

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
        /// A PropertyDescriptor class used to Get and Set the value of fields within the LocationsViewBO business object.
        /// </summary>
        private class FieldDescriptor :
        MicroFour.StrataFrame.Business.FieldPropertyDescriptor<LocationsViewBOFieldNames>
        {
            public FieldDescriptor(LocationsViewBOFieldNames field, Type fieldType) :
                base(field, fieldType) { }
            private static Type _ComponentType = typeof(LocationsViewBO);
            public override object GetValue(object component)
            {
                switch (this.Field)
                {
                    case LocationsViewBOFieldNames.loc_PK:
                        return ((LocationsViewBO)component).loc_PK;
                    case LocationsViewBOFieldNames.loc_Description:
                        return ((LocationsViewBO)component).loc_Description;
                    case LocationsViewBOFieldNames.loc_MinimumHourlyWage:
                        return ((LocationsViewBO)component).loc_MinimumHourlyWage;
                    case LocationsViewBOFieldNames.loc_IsInactive:
                        return ((LocationsViewBO)component).loc_IsInactive;
                    case LocationsViewBOFieldNames.loc_CreatedBy_us_PK:
                        return ((LocationsViewBO)component).loc_CreatedBy_us_PK;
                    case LocationsViewBOFieldNames.loc_CreatedAt:
                        return ((LocationsViewBO)component).loc_CreatedAt;
                    case LocationsViewBOFieldNames.loc_ModifiedBy_us_PK:
                        return ((LocationsViewBO)component).loc_ModifiedBy_us_PK;
                    case LocationsViewBOFieldNames.loc_ModifiedAt:
                        return ((LocationsViewBO)component).loc_ModifiedAt;
                    case LocationsViewBOFieldNames.loc_RowVersion:
                        return ((LocationsViewBO)component).loc_RowVersion;
                    case LocationsViewBOFieldNames.loc_CreatedBy_us_DisplayName:
                        return ((LocationsViewBO)component).loc_CreatedBy_us_DisplayName;
                    case LocationsViewBOFieldNames.loc_ModifiedBy_us_DisplayName:
                        return ((LocationsViewBO)component).loc_ModifiedBy_us_DisplayName;
                    default:
                        throw new BusinessLayerException("Field not supported.");
                }
            }
            public override void SetValue(object component, object value)
            {
                switch (this.Field)
                {
                    case LocationsViewBOFieldNames.loc_PK:
                        ((LocationsViewBO)component).loc_PK = (System.Int32)value;
                        break;
                    case LocationsViewBOFieldNames.loc_Description:
                        ((LocationsViewBO)component).loc_Description = (System.String)value;
                        break;
                    case LocationsViewBOFieldNames.loc_MinimumHourlyWage:
                        ((LocationsViewBO)component).loc_MinimumHourlyWage = (System.Decimal)value;
                        break;
                    case LocationsViewBOFieldNames.loc_IsInactive:
                        ((LocationsViewBO)component).loc_IsInactive = (System.Boolean)value;
                        break;
                    case LocationsViewBOFieldNames.loc_CreatedBy_us_PK:
                        ((LocationsViewBO)component).loc_CreatedBy_us_PK = (System.Int32)value;
                        break;
                    case LocationsViewBOFieldNames.loc_CreatedAt:
                        ((LocationsViewBO)component).loc_CreatedAt = (System.DateTime)value;
                        break;
                    case LocationsViewBOFieldNames.loc_ModifiedBy_us_PK:
                        ((LocationsViewBO)component).loc_ModifiedBy_us_PK = (System.Int32)value;
                        break;
                    case LocationsViewBOFieldNames.loc_ModifiedAt:
                        ((LocationsViewBO)component).loc_ModifiedAt = (System.DateTime)value;
                        break;
                    case LocationsViewBOFieldNames.loc_RowVersion:
                        ((LocationsViewBO)component).loc_RowVersion = (System.Int32)value;
                        break;
                    case LocationsViewBOFieldNames.loc_CreatedBy_us_DisplayName:
                        ((LocationsViewBO)component).loc_CreatedBy_us_DisplayName = (System.String)value;
                        break;
                    case LocationsViewBOFieldNames.loc_ModifiedBy_us_DisplayName:
                        ((LocationsViewBO)component).loc_ModifiedBy_us_DisplayName = (System.String)value;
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
