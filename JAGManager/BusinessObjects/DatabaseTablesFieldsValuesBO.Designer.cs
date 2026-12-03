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
    partial class DatabaseTablesFieldsValuesBO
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

            this.CheckRulesOnCurrentRow += new CheckRulesOnCurrentRowEventHandler(DatabaseTablesFieldsValuesBO_CheckRulesOnCurrentRow);
            this.SetDefaultValues += new SetDefaultValuesEventHandler(DatabaseTablesFieldsValuesBO_SetDefaultValues);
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
                return "[dtfv_PK],[dtfv_TableName],[dtfv_TableFieldName],[dtfv_Description],[dtfv_IsNewVehicle],[dtfv_IsIncludedInSalesTotals],[dtfv_IsWarning],[dtfv_IsRBSPermission],[dtfv_CreatedAt],[dtfv_CreatedBy_us_PK],[dtfv_ModifiedAt],[dtfv_ModifiedBy_us_PK],[dtfv_RowVersion]";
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

        private static string[] _PrimaryKeyFields = new string[] { "dtfv_PK" };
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
                return "DatabaseTablesFieldsValues";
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
new DataColumn("dtfv_PK", typeof(System.Int32)),
new DataColumn("dtfv_TableName", typeof(System.String)),
new DataColumn("dtfv_TableFieldName", typeof(System.String)),
new DataColumn("dtfv_Description", typeof(System.String)),
new DataColumn("dtfv_IsNewVehicle", typeof(System.Boolean)),
new DataColumn("dtfv_IsIncludedInSalesTotals", typeof(System.Boolean)),
new DataColumn("dtfv_IsWarning", typeof(System.Boolean)),
new DataColumn("dtfv_IsRBSPermission", typeof(System.Boolean)),
new DataColumn("dtfv_CreatedAt", typeof(System.DateTime)),
new DataColumn("dtfv_CreatedBy_us_PK", typeof(System.Int32)),
new DataColumn("dtfv_ModifiedAt", typeof(System.DateTime)),
new DataColumn("dtfv_ModifiedBy_us_PK", typeof(System.Int32)),
new DataColumn("dtfv_RowVersion", typeof(System.Int32))};
        }

        /// <summary>
        /// Adds a broken rule to the business object's collection
        /// </summary>
        protected void AddBrokenRule(DatabaseTablesFieldsValuesBOFieldNames Field, string ErrorMessage)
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
        protected void AddBrokenRuleByKey(DatabaseTablesFieldsValuesBOFieldNames Field, string ErrorMessageKey)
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
        /// dtfv_PK
        /// </summary>
        [Browsable(false),
         BusinessFieldDisplayInEditor(),
         Description("dtfv_PK"),
         DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
        public System.Int32 dtfv_PK
        {
            get
            {
                return (System.Int32)this.CurrentRow["dtfv_PK"];
            }
            set
            {
                this.CurrentRow["dtfv_PK"] = value;
            }
        }

        /// <summary>
        /// dtfv_TableName
        /// </summary>
        [Browsable(false),
         BusinessFieldDisplayInEditor(),
         Description("dtfv_TableName"),
         DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
        public System.String dtfv_TableName
        {
            get
            {
                return (System.String)this.CurrentRow["dtfv_TableName"];
            }
            set
            {
                this.CurrentRow["dtfv_TableName"] = value;
            }
        }

        /// <summary>
        /// dtfv_TableFieldName
        /// </summary>
        [Browsable(false),
         BusinessFieldDisplayInEditor(),
         Description("dtfv_TableFieldName"),
         DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
        public System.String dtfv_TableFieldName
        {
            get
            {
                return (System.String)this.CurrentRow["dtfv_TableFieldName"];
            }
            set
            {
                this.CurrentRow["dtfv_TableFieldName"] = value;
            }
        }

        /// <summary>
        /// dtfv_Description
        /// </summary>
        [Browsable(false),
         BusinessFieldDisplayInEditor(),
         Description("dtfv_Description"),
         DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
        public System.String dtfv_Description
        {
            get
            {
                return (System.String)this.CurrentRow["dtfv_Description"];
            }
            set
            {
                this.CurrentRow["dtfv_Description"] = value;
            }
        }

        /// <summary>
        /// dtfv_IsNewVehicle
        /// </summary>
        [Browsable(false),
         BusinessFieldDisplayInEditor(),
         Description("dtfv_IsNewVehicle"),
         DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
        public System.Boolean dtfv_IsNewVehicle
        {
            get
            {
                return (System.Boolean)this.CurrentRow["dtfv_IsNewVehicle"];
            }
            set
            {
                this.CurrentRow["dtfv_IsNewVehicle"] = value;
            }
        }

        /// <summary>
        /// dtfv_IsIncludedInSalesTotals
        /// </summary>
        [Browsable(false),
         BusinessFieldDisplayInEditor(),
         Description("dtfv_IsIncludedInSalesTotals"),
         DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
        public System.Boolean dtfv_IsIncludedInSalesTotals
        {
            get
            {
                return (System.Boolean)this.CurrentRow["dtfv_IsIncludedInSalesTotals"];
            }
            set
            {
                this.CurrentRow["dtfv_IsIncludedInSalesTotals"] = value;
            }
        }

        /// <summary>
        /// dtfv_IsWarning
        /// </summary>
        [Browsable(false),
         BusinessFieldDisplayInEditor(),
         Description("dtfv_IsWarning"),
         DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
        public System.Boolean dtfv_IsWarning
        {
            get
            {
                return (System.Boolean)this.CurrentRow["dtfv_IsWarning"];
            }
            set
            {
                this.CurrentRow["dtfv_IsWarning"] = value;
            }
        }

        /// <summary>
        /// dtfv_IsRBSPermission
        /// </summary>
        [Browsable(false),
         BusinessFieldDisplayInEditor(),
         Description("dtfv_IsRBSPermission"),
         DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
        public System.Boolean dtfv_IsRBSPermission
        {
            get
            {
                return (System.Boolean)this.CurrentRow["dtfv_IsRBSPermission"];
            }
            set
            {
                this.CurrentRow["dtfv_IsRBSPermission"] = value;
            }
        }

        /// <summary>
        /// dtfv_CreatedAt
        /// </summary>
        [Browsable(false),
         BusinessFieldDisplayInEditor(),
         Description("dtfv_CreatedAt"),
         DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
        public System.DateTime dtfv_CreatedAt
        {
            get
            {
                return (System.DateTime)this.CurrentRow["dtfv_CreatedAt"];
            }
            set
            {
                this.CurrentRow["dtfv_CreatedAt"] = value;
            }
        }

        /// <summary>
        /// dtfv_CreatedBy_us_PK
        /// </summary>
        [Browsable(false),
         BusinessFieldDisplayInEditor(),
         Description("dtfv_CreatedBy_us_PK"),
         DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
        public System.Int32 dtfv_CreatedBy_us_PK
        {
            get
            {
                return (System.Int32)this.CurrentRow["dtfv_CreatedBy_us_PK"];
            }
            set
            {
                this.CurrentRow["dtfv_CreatedBy_us_PK"] = value;
            }
        }

        /// <summary>
        /// dtfv_ModifiedAt
        /// </summary>
        [Browsable(false),
         BusinessFieldDisplayInEditor(),
         Description("dtfv_ModifiedAt"),
         DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
        public System.DateTime dtfv_ModifiedAt
        {
            get
            {
                return (System.DateTime)this.CurrentRow["dtfv_ModifiedAt"];
            }
            set
            {
                this.CurrentRow["dtfv_ModifiedAt"] = value;
            }
        }

        /// <summary>
        /// dtfv_ModifiedBy_us_PK
        /// </summary>
        [Browsable(false),
         BusinessFieldDisplayInEditor(),
         Description("dtfv_ModifiedBy_us_PK"),
         DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
        public System.Int32 dtfv_ModifiedBy_us_PK
        {
            get
            {
                return (System.Int32)this.CurrentRow["dtfv_ModifiedBy_us_PK"];
            }
            set
            {
                this.CurrentRow["dtfv_ModifiedBy_us_PK"] = value;
            }
        }

        /// <summary>
        /// dtfv_RowVersion
        /// </summary>
        [Browsable(false),
         BusinessFieldDisplayInEditor(),
         Description("dtfv_RowVersion"),
         DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
        public System.Int32 dtfv_RowVersion
        {
            get
            {
                return (System.Int32)this.CurrentRow["dtfv_RowVersion"];
            }
            set
            {
                this.CurrentRow["dtfv_RowVersion"] = value;
            }
        }

        #endregion

        #region Field Property Events

        #endregion

        #region Nested Types & Field Security

        /// <summary>
        /// Contains all of the field names that belong to the business object.
        /// </summary>
        public enum DatabaseTablesFieldsValuesBOFieldNames
        {
            dtfv_PK,
            dtfv_TableName,
            dtfv_TableFieldName,
            dtfv_Description,
            dtfv_IsNewVehicle,
            dtfv_IsIncludedInSalesTotals,
            dtfv_IsWarning,
            dtfv_IsRBSPermission,
            dtfv_CreatedAt,
            dtfv_CreatedBy_us_PK,
            dtfv_ModifiedAt,
            dtfv_ModifiedBy_us_PK,
            dtfv_RowVersion,
            CUSTOM_FIELD
        }

        /// <summary>
        /// Gets the System.Type of the enumeration that contains the field names for the business object.
        /// </summary>
        public override System.Type GetFieldEnumType()
        {
            return typeof(DatabaseTablesFieldsValuesBOFieldNames);
        }

        /// <summary>
        /// Creates a new CheckFieldSecurityEventArgs object that can be used with this business object type.
        /// </summary>
        protected override CheckFieldSecurityEventArgsBase CreateNewFieldSecurityEventArgs(System.Enum Field, string CustomField, string PermissionKey, PermissionInfo Perm)
        {
            return new CheckFieldSecurityEventArgs<DatabaseTablesFieldsValuesBOFieldNames>(Field, CustomField, PermissionKey, Perm);
        }

        /// <summary>
        /// Describes a method that will handle the CheckFieldScurity event.
        /// </summary>
        public delegate void CheckFieldSecurityEventHandler(object sender, CheckFieldSecurityEventArgs<DatabaseTablesFieldsValuesBOFieldNames> e);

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
                this.CheckFieldSecurity(this, (CheckFieldSecurityEventArgs<DatabaseTablesFieldsValuesBOFieldNames>)e);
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
        /// Initializes the static members of the DatabaseTablesFieldsValuesBO class.
        /// </summary>
        static DatabaseTablesFieldsValuesBO()
        {
            //-- Create the new shared dictionary and populate it with an 
            //   instance of each property descriptor
            _PropertyDescriptors = new PropertyDescriptorDictionary(18);
            _PropertyDescriptors.Add("dtfv_PK", new FieldDescriptor(DatabaseTablesFieldsValuesBOFieldNames.dtfv_PK, typeof(System.Int32)));
            _PropertyDescriptors.Add("dtfv_TableName", new FieldDescriptor(DatabaseTablesFieldsValuesBOFieldNames.dtfv_TableName, typeof(System.String)));
            _PropertyDescriptors.Add("dtfv_TableFieldName", new FieldDescriptor(DatabaseTablesFieldsValuesBOFieldNames.dtfv_TableFieldName, typeof(System.String)));
            _PropertyDescriptors.Add("dtfv_Description", new FieldDescriptor(DatabaseTablesFieldsValuesBOFieldNames.dtfv_Description, typeof(System.String)));
            _PropertyDescriptors.Add("dtfv_IsNewVehicle", new FieldDescriptor(DatabaseTablesFieldsValuesBOFieldNames.dtfv_IsNewVehicle, typeof(System.Boolean)));
            _PropertyDescriptors.Add("dtfv_IsIncludedInSalesTotals", new FieldDescriptor(DatabaseTablesFieldsValuesBOFieldNames.dtfv_IsIncludedInSalesTotals, typeof(System.Boolean)));
            _PropertyDescriptors.Add("dtfv_IsWarning", new FieldDescriptor(DatabaseTablesFieldsValuesBOFieldNames.dtfv_IsWarning, typeof(System.Boolean)));
            _PropertyDescriptors.Add("dtfv_IsRBSPermission", new FieldDescriptor(DatabaseTablesFieldsValuesBOFieldNames.dtfv_IsRBSPermission, typeof(System.Boolean)));
            _PropertyDescriptors.Add("dtfv_CreatedAt", new FieldDescriptor(DatabaseTablesFieldsValuesBOFieldNames.dtfv_CreatedAt, typeof(System.DateTime)));
            _PropertyDescriptors.Add("dtfv_CreatedBy_us_PK", new FieldDescriptor(DatabaseTablesFieldsValuesBOFieldNames.dtfv_CreatedBy_us_PK, typeof(System.Int32)));
            _PropertyDescriptors.Add("dtfv_ModifiedAt", new FieldDescriptor(DatabaseTablesFieldsValuesBOFieldNames.dtfv_ModifiedAt, typeof(System.DateTime)));
            _PropertyDescriptors.Add("dtfv_ModifiedBy_us_PK", new FieldDescriptor(DatabaseTablesFieldsValuesBOFieldNames.dtfv_ModifiedBy_us_PK, typeof(System.Int32)));
            _PropertyDescriptors.Add("dtfv_RowVersion", new FieldDescriptor(DatabaseTablesFieldsValuesBOFieldNames.dtfv_RowVersion, typeof(System.Int32)));

            _AllFieldsList = new List<string>(13);
            _AllFieldsList.Add("dtfv_PK");
            _AllFieldsList.Add("dtfv_TableName");
            _AllFieldsList.Add("dtfv_TableFieldName");
            _AllFieldsList.Add("dtfv_Description");
            _AllFieldsList.Add("dtfv_IsNewVehicle");
            _AllFieldsList.Add("dtfv_IsIncludedInSalesTotals");
            _AllFieldsList.Add("dtfv_IsWarning");
            _AllFieldsList.Add("dtfv_IsRBSPermission");
            _AllFieldsList.Add("dtfv_CreatedAt");
            _AllFieldsList.Add("dtfv_CreatedBy_us_PK");
            _AllFieldsList.Add("dtfv_ModifiedAt");
            _AllFieldsList.Add("dtfv_ModifiedBy_us_PK");
            _AllFieldsList.Add("dtfv_RowVersion");

            _FieldDbTypes = new Dictionary<string, DbType>(13);
            _FieldDbTypes.Add("dtfv_PK", DbType.Int32);
            _FieldDbTypes.Add("dtfv_TableName", DbType.String);
            _FieldDbTypes.Add("dtfv_TableFieldName", DbType.String);
            _FieldDbTypes.Add("dtfv_Description", DbType.String);
            _FieldDbTypes.Add("dtfv_IsNewVehicle", DbType.Boolean);
            _FieldDbTypes.Add("dtfv_IsIncludedInSalesTotals", DbType.Boolean);
            _FieldDbTypes.Add("dtfv_IsWarning", DbType.Boolean);
            _FieldDbTypes.Add("dtfv_IsRBSPermission", DbType.Boolean);
            _FieldDbTypes.Add("dtfv_CreatedAt", DbType.DateTime);
            _FieldDbTypes.Add("dtfv_CreatedBy_us_PK", DbType.Int32);
            _FieldDbTypes.Add("dtfv_ModifiedAt", DbType.DateTime);
            _FieldDbTypes.Add("dtfv_ModifiedBy_us_PK", DbType.Int32);
            _FieldDbTypes.Add("dtfv_RowVersion", DbType.Int32);

            _FieldEnums = new BusinessLayerFieldEnumDictionary(14);
            _FieldEnums.Add("dtfv_PK", DatabaseTablesFieldsValuesBOFieldNames.dtfv_PK);
            _FieldEnums.Add("dtfv_TableName", DatabaseTablesFieldsValuesBOFieldNames.dtfv_TableName);
            _FieldEnums.Add("dtfv_TableFieldName", DatabaseTablesFieldsValuesBOFieldNames.dtfv_TableFieldName);
            _FieldEnums.Add("dtfv_Description", DatabaseTablesFieldsValuesBOFieldNames.dtfv_Description);
            _FieldEnums.Add("dtfv_IsNewVehicle", DatabaseTablesFieldsValuesBOFieldNames.dtfv_IsNewVehicle);
            _FieldEnums.Add("dtfv_IsIncludedInSalesTotals", DatabaseTablesFieldsValuesBOFieldNames.dtfv_IsIncludedInSalesTotals);
            _FieldEnums.Add("dtfv_IsWarning", DatabaseTablesFieldsValuesBOFieldNames.dtfv_IsWarning);
            _FieldEnums.Add("dtfv_IsRBSPermission", DatabaseTablesFieldsValuesBOFieldNames.dtfv_IsRBSPermission);
            _FieldEnums.Add("dtfv_CreatedAt", DatabaseTablesFieldsValuesBOFieldNames.dtfv_CreatedAt);
            _FieldEnums.Add("dtfv_CreatedBy_us_PK", DatabaseTablesFieldsValuesBOFieldNames.dtfv_CreatedBy_us_PK);
            _FieldEnums.Add("dtfv_ModifiedAt", DatabaseTablesFieldsValuesBOFieldNames.dtfv_ModifiedAt);
            _FieldEnums.Add("dtfv_ModifiedBy_us_PK", DatabaseTablesFieldsValuesBOFieldNames.dtfv_ModifiedBy_us_PK);
            _FieldEnums.Add("dtfv_RowVersion", DatabaseTablesFieldsValuesBOFieldNames.dtfv_RowVersion);
            _FieldEnums.Add("CUSTOM_FIELD", DatabaseTablesFieldsValuesBOFieldNames.CUSTOM_FIELD);

            _FieldLengths = new Dictionary<string, int>(13);
            _FieldLengths.Add("dtfv_PK", 0);
            _FieldLengths.Add("dtfv_TableName", 50);
            _FieldLengths.Add("dtfv_TableFieldName", 50);
            _FieldLengths.Add("dtfv_Description", 50);
            _FieldLengths.Add("dtfv_IsNewVehicle", 0);
            _FieldLengths.Add("dtfv_IsIncludedInSalesTotals", 0);
            _FieldLengths.Add("dtfv_IsWarning", 0);
            _FieldLengths.Add("dtfv_IsRBSPermission", 0);
            _FieldLengths.Add("dtfv_CreatedAt", 0);
            _FieldLengths.Add("dtfv_CreatedBy_us_PK", 0);
            _FieldLengths.Add("dtfv_ModifiedAt", 0);
            _FieldLengths.Add("dtfv_ModifiedBy_us_PK", 0);
            _FieldLengths.Add("dtfv_RowVersion", 0);

            _FieldNativeDbTypes = new Dictionary<string, int>(13);
            _FieldNativeDbTypes.Add("dtfv_PK", (int)System.Data.SqlDbType.Int);
            _FieldNativeDbTypes.Add("dtfv_TableName", (int)System.Data.SqlDbType.NVarChar);
            _FieldNativeDbTypes.Add("dtfv_TableFieldName", (int)System.Data.SqlDbType.NVarChar);
            _FieldNativeDbTypes.Add("dtfv_Description", (int)System.Data.SqlDbType.NVarChar);
            _FieldNativeDbTypes.Add("dtfv_IsNewVehicle", (int)System.Data.SqlDbType.Bit);
            _FieldNativeDbTypes.Add("dtfv_IsIncludedInSalesTotals", (int)System.Data.SqlDbType.Bit);
            _FieldNativeDbTypes.Add("dtfv_IsWarning", (int)System.Data.SqlDbType.Bit);
            _FieldNativeDbTypes.Add("dtfv_IsRBSPermission", (int)System.Data.SqlDbType.Bit);
            _FieldNativeDbTypes.Add("dtfv_CreatedAt", (int)System.Data.SqlDbType.DateTime);
            _FieldNativeDbTypes.Add("dtfv_CreatedBy_us_PK", (int)System.Data.SqlDbType.Int);
            _FieldNativeDbTypes.Add("dtfv_ModifiedAt", (int)System.Data.SqlDbType.DateTime);
            _FieldNativeDbTypes.Add("dtfv_ModifiedBy_us_PK", (int)System.Data.SqlDbType.Int);
            _FieldNativeDbTypes.Add("dtfv_RowVersion", (int)System.Data.SqlDbType.Int);

            _FieldPermissionKeys = new Dictionary<string, string>(13);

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
        /// A PropertyDescriptor class used to Get and Set the value of fields within the DatabaseTablesFieldsValuesBO business object.
        /// </summary>
        private class FieldDescriptor :
        MicroFour.StrataFrame.Business.FieldPropertyDescriptor<DatabaseTablesFieldsValuesBOFieldNames>
        {
            public FieldDescriptor(DatabaseTablesFieldsValuesBOFieldNames field, Type fieldType) :
                base(field, fieldType) { }
            private static Type _ComponentType = typeof(DatabaseTablesFieldsValuesBO);
            public override object GetValue(object component)
            {
                switch (this.Field)
                {
                    case DatabaseTablesFieldsValuesBOFieldNames.dtfv_PK:
                        return ((DatabaseTablesFieldsValuesBO)component).dtfv_PK;
                    case DatabaseTablesFieldsValuesBOFieldNames.dtfv_TableName:
                        return ((DatabaseTablesFieldsValuesBO)component).dtfv_TableName;
                    case DatabaseTablesFieldsValuesBOFieldNames.dtfv_TableFieldName:
                        return ((DatabaseTablesFieldsValuesBO)component).dtfv_TableFieldName;
                    case DatabaseTablesFieldsValuesBOFieldNames.dtfv_Description:
                        return ((DatabaseTablesFieldsValuesBO)component).dtfv_Description;
                    case DatabaseTablesFieldsValuesBOFieldNames.dtfv_IsNewVehicle:
                        return ((DatabaseTablesFieldsValuesBO)component).dtfv_IsNewVehicle;
                    case DatabaseTablesFieldsValuesBOFieldNames.dtfv_IsIncludedInSalesTotals:
                        return ((DatabaseTablesFieldsValuesBO)component).dtfv_IsIncludedInSalesTotals;
                    case DatabaseTablesFieldsValuesBOFieldNames.dtfv_IsWarning:
                        return ((DatabaseTablesFieldsValuesBO)component).dtfv_IsWarning;
                    case DatabaseTablesFieldsValuesBOFieldNames.dtfv_IsRBSPermission:
                        return ((DatabaseTablesFieldsValuesBO)component).dtfv_IsRBSPermission;
                    case DatabaseTablesFieldsValuesBOFieldNames.dtfv_CreatedAt:
                        return ((DatabaseTablesFieldsValuesBO)component).dtfv_CreatedAt;
                    case DatabaseTablesFieldsValuesBOFieldNames.dtfv_CreatedBy_us_PK:
                        return ((DatabaseTablesFieldsValuesBO)component).dtfv_CreatedBy_us_PK;
                    case DatabaseTablesFieldsValuesBOFieldNames.dtfv_ModifiedAt:
                        return ((DatabaseTablesFieldsValuesBO)component).dtfv_ModifiedAt;
                    case DatabaseTablesFieldsValuesBOFieldNames.dtfv_ModifiedBy_us_PK:
                        return ((DatabaseTablesFieldsValuesBO)component).dtfv_ModifiedBy_us_PK;
                    case DatabaseTablesFieldsValuesBOFieldNames.dtfv_RowVersion:
                        return ((DatabaseTablesFieldsValuesBO)component).dtfv_RowVersion;
                    default:
                        throw new BusinessLayerException("Field not supported.");
                }
            }
            public override void SetValue(object component, object value)
            {
                switch (this.Field)
                {
                    case DatabaseTablesFieldsValuesBOFieldNames.dtfv_PK:
                        ((DatabaseTablesFieldsValuesBO)component).dtfv_PK = (System.Int32)value;
                        break;
                    case DatabaseTablesFieldsValuesBOFieldNames.dtfv_TableName:
                        ((DatabaseTablesFieldsValuesBO)component).dtfv_TableName = (System.String)value;
                        break;
                    case DatabaseTablesFieldsValuesBOFieldNames.dtfv_TableFieldName:
                        ((DatabaseTablesFieldsValuesBO)component).dtfv_TableFieldName = (System.String)value;
                        break;
                    case DatabaseTablesFieldsValuesBOFieldNames.dtfv_Description:
                        ((DatabaseTablesFieldsValuesBO)component).dtfv_Description = (System.String)value;
                        break;
                    case DatabaseTablesFieldsValuesBOFieldNames.dtfv_IsNewVehicle:
                        ((DatabaseTablesFieldsValuesBO)component).dtfv_IsNewVehicle = (System.Boolean)value;
                        break;
                    case DatabaseTablesFieldsValuesBOFieldNames.dtfv_IsIncludedInSalesTotals:
                        ((DatabaseTablesFieldsValuesBO)component).dtfv_IsIncludedInSalesTotals = (System.Boolean)value;
                        break;
                    case DatabaseTablesFieldsValuesBOFieldNames.dtfv_IsWarning:
                        ((DatabaseTablesFieldsValuesBO)component).dtfv_IsWarning = (System.Boolean)value;
                        break;
                    case DatabaseTablesFieldsValuesBOFieldNames.dtfv_IsRBSPermission:
                        ((DatabaseTablesFieldsValuesBO)component).dtfv_IsRBSPermission = (System.Boolean)value;
                        break;
                    case DatabaseTablesFieldsValuesBOFieldNames.dtfv_CreatedAt:
                        ((DatabaseTablesFieldsValuesBO)component).dtfv_CreatedAt = (System.DateTime)value;
                        break;
                    case DatabaseTablesFieldsValuesBOFieldNames.dtfv_CreatedBy_us_PK:
                        ((DatabaseTablesFieldsValuesBO)component).dtfv_CreatedBy_us_PK = (System.Int32)value;
                        break;
                    case DatabaseTablesFieldsValuesBOFieldNames.dtfv_ModifiedAt:
                        ((DatabaseTablesFieldsValuesBO)component).dtfv_ModifiedAt = (System.DateTime)value;
                        break;
                    case DatabaseTablesFieldsValuesBOFieldNames.dtfv_ModifiedBy_us_PK:
                        ((DatabaseTablesFieldsValuesBO)component).dtfv_ModifiedBy_us_PK = (System.Int32)value;
                        break;
                    case DatabaseTablesFieldsValuesBOFieldNames.dtfv_RowVersion:
                        ((DatabaseTablesFieldsValuesBO)component).dtfv_RowVersion = (System.Int32)value;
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
