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
    partial class SalesSourceTypesBO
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
            // SalesSourceTypesBO
            // 
            this.RowVersionOrTimestampColumn = "sst_RowVersion";
            this.UpdateConcurrencyType = MicroFour.StrataFrame.Data.ConcurrencyTypeOptions.OptimisticRowVersion;
            this.CheckRulesOnCurrentRow += new MicroFour.StrataFrame.Business.BusinessLayer.CheckRulesOnCurrentRowEventHandler(this.SalesSourceTypesBO_CheckRulesOnCurrentRow);
            this.SetDefaultValues += new MicroFour.StrataFrame.Business.BusinessLayer.SetDefaultValuesEventHandler(this.SalesSourceTypesBO_SetDefaultValues);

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
                return "[sst_PK],[sst_Description],[sst_CreatedAt],[sst_CreatedBy_us_PK],[sst_ModifiedAt],[sst_ModifiedBy_us_PK],[sst_RowVersion]";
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

        private static string[] _PrimaryKeyFields = new string[] { "sst_PK" };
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
                return "SalesSourceTypes";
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
new DataColumn("sst_PK", typeof(System.Int32)),
new DataColumn("sst_Description", typeof(System.String)),
new DataColumn("sst_CreatedAt", typeof(System.DateTime)),
new DataColumn("sst_CreatedBy_us_PK", typeof(System.Int32)),
new DataColumn("sst_ModifiedAt", typeof(System.DateTime)),
new DataColumn("sst_ModifiedBy_us_PK", typeof(System.Int32)),
new DataColumn("sst_RowVersion", typeof(System.Int32))};
        }

        /// <summary>
        /// Adds a broken rule to the business object's collection
        /// </summary>
        protected void AddBrokenRule(SalesSourceTypesBOFieldNames Field, string ErrorMessage)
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
        protected void AddBrokenRuleByKey(SalesSourceTypesBOFieldNames Field, string ErrorMessageKey)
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
        /// sst_PK
        /// </summary>
        [Browsable(false),
         BusinessFieldDisplayInEditor(),
         Description("sst_PK"),
         DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
        public System.Int32 sst_PK
        {
            get
            {
                return (System.Int32)this.CurrentRow["sst_PK"];
            }
            set
            {
                this.CurrentRow["sst_PK"] = value;
            }
        }

        /// <summary>
        /// sst_Description
        /// </summary>
        [Browsable(false),
         BusinessFieldDisplayInEditor(),
         Description("sst_Description"),
         DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
        public System.String sst_Description
        {
            get
            {
                return (System.String)this.CurrentRow["sst_Description"];
            }
            set
            {
                this.CurrentRow["sst_Description"] = value;
            }
        }

        /// <summary>
        /// sst_CreatedAt
        /// </summary>
        [Browsable(false),
         BusinessFieldDisplayInEditor(),
         Description("sst_CreatedAt"),
         DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
        public System.DateTime sst_CreatedAt
        {
            get
            {
                return (System.DateTime)this.CurrentRow["sst_CreatedAt"];
            }
            set
            {
                this.CurrentRow["sst_CreatedAt"] = value;
            }
        }

        /// <summary>
        /// sst_CreatedBy_us_PK
        /// </summary>
        [Browsable(false),
         BusinessFieldDisplayInEditor(),
         Description("sst_CreatedBy_us_PK"),
         DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
        public System.Int32 sst_CreatedBy_us_PK
        {
            get
            {
                return (System.Int32)this.CurrentRow["sst_CreatedBy_us_PK"];
            }
            set
            {
                this.CurrentRow["sst_CreatedBy_us_PK"] = value;
            }
        }

        /// <summary>
        /// sst_ModifiedAt
        /// </summary>
        [Browsable(false),
         BusinessFieldDisplayInEditor(),
         Description("sst_ModifiedAt"),
         DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
        public System.DateTime sst_ModifiedAt
        {
            get
            {
                return (System.DateTime)this.CurrentRow["sst_ModifiedAt"];
            }
            set
            {
                this.CurrentRow["sst_ModifiedAt"] = value;
            }
        }

        /// <summary>
        /// sst_ModifiedBy_us_PK
        /// </summary>
        [Browsable(false),
         BusinessFieldDisplayInEditor(),
         Description("sst_ModifiedBy_us_PK"),
         DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
        public System.Int32 sst_ModifiedBy_us_PK
        {
            get
            {
                return (System.Int32)this.CurrentRow["sst_ModifiedBy_us_PK"];
            }
            set
            {
                this.CurrentRow["sst_ModifiedBy_us_PK"] = value;
            }
        }

        /// <summary>
        /// sst_RowVersion
        /// </summary>
        [Browsable(false),
         BusinessFieldDisplayInEditor(),
         Description("sst_RowVersion"),
         DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
        public System.Int32 sst_RowVersion
        {
            get
            {
                return (System.Int32)this.CurrentRow["sst_RowVersion"];
            }
            set
            {
                this.CurrentRow["sst_RowVersion"] = value;
            }
        }

        #endregion

        #region Field Property Events

        #endregion

        #region Nested Types & Field Security

        /// <summary>
        /// Contains all of the field names that belong to the business object.
        /// </summary>
        public enum SalesSourceTypesBOFieldNames
        {
            sst_PK,
            sst_Description,
            sst_CreatedAt,
            sst_CreatedBy_us_PK,
            sst_ModifiedAt,
            sst_ModifiedBy_us_PK,
            sst_RowVersion,
            CUSTOM_FIELD
        }

        /// <summary>
        /// Gets the System.Type of the enumeration that contains the field names for the business object.
        /// </summary>
        public override System.Type GetFieldEnumType()
        {
            return typeof(SalesSourceTypesBOFieldNames);
        }

        /// <summary>
        /// Creates a new CheckFieldSecurityEventArgs object that can be used with this business object type.
        /// </summary>
        protected override CheckFieldSecurityEventArgsBase CreateNewFieldSecurityEventArgs(System.Enum Field, string CustomField, string PermissionKey, PermissionInfo Perm)
        {
            return new CheckFieldSecurityEventArgs<SalesSourceTypesBOFieldNames>(Field, CustomField, PermissionKey, Perm);
        }

        /// <summary>
        /// Describes a method that will handle the CheckFieldScurity event.
        /// </summary>
        public delegate void CheckFieldSecurityEventHandler(object sender, CheckFieldSecurityEventArgs<SalesSourceTypesBOFieldNames> e);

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
                this.CheckFieldSecurity(this, (CheckFieldSecurityEventArgs<SalesSourceTypesBOFieldNames>)e);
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
        /// Initializes the static members of the SalesSourceTypesBO class.
        /// </summary>
        static SalesSourceTypesBO()
        {
            //-- Create the new shared dictionary and populate it with an 
            //   instance of each property descriptor
            _PropertyDescriptors = new PropertyDescriptorDictionary(12);
            _PropertyDescriptors.Add("sst_PK", new FieldDescriptor(SalesSourceTypesBOFieldNames.sst_PK, typeof(System.Int32)));
            _PropertyDescriptors.Add("sst_Description", new FieldDescriptor(SalesSourceTypesBOFieldNames.sst_Description, typeof(System.String)));
            _PropertyDescriptors.Add("sst_CreatedAt", new FieldDescriptor(SalesSourceTypesBOFieldNames.sst_CreatedAt, typeof(System.DateTime)));
            _PropertyDescriptors.Add("sst_CreatedBy_us_PK", new FieldDescriptor(SalesSourceTypesBOFieldNames.sst_CreatedBy_us_PK, typeof(System.Int32)));
            _PropertyDescriptors.Add("sst_ModifiedAt", new FieldDescriptor(SalesSourceTypesBOFieldNames.sst_ModifiedAt, typeof(System.DateTime)));
            _PropertyDescriptors.Add("sst_ModifiedBy_us_PK", new FieldDescriptor(SalesSourceTypesBOFieldNames.sst_ModifiedBy_us_PK, typeof(System.Int32)));
            _PropertyDescriptors.Add("sst_RowVersion", new FieldDescriptor(SalesSourceTypesBOFieldNames.sst_RowVersion, typeof(System.Int32)));

            _AllFieldsList = new List<string>(7);
            _AllFieldsList.Add("sst_PK");
            _AllFieldsList.Add("sst_Description");
            _AllFieldsList.Add("sst_CreatedAt");
            _AllFieldsList.Add("sst_CreatedBy_us_PK");
            _AllFieldsList.Add("sst_ModifiedAt");
            _AllFieldsList.Add("sst_ModifiedBy_us_PK");
            _AllFieldsList.Add("sst_RowVersion");

            _FieldDbTypes = new Dictionary<string, DbType>(7);
            _FieldDbTypes.Add("sst_PK", DbType.Int32);
            _FieldDbTypes.Add("sst_Description", DbType.String);
            _FieldDbTypes.Add("sst_CreatedAt", DbType.DateTime);
            _FieldDbTypes.Add("sst_CreatedBy_us_PK", DbType.Int32);
            _FieldDbTypes.Add("sst_ModifiedAt", DbType.DateTime);
            _FieldDbTypes.Add("sst_ModifiedBy_us_PK", DbType.Int32);
            _FieldDbTypes.Add("sst_RowVersion", DbType.Int32);

            _FieldEnums = new BusinessLayerFieldEnumDictionary(8);
            _FieldEnums.Add("sst_PK", SalesSourceTypesBOFieldNames.sst_PK);
            _FieldEnums.Add("sst_Description", SalesSourceTypesBOFieldNames.sst_Description);
            _FieldEnums.Add("sst_CreatedAt", SalesSourceTypesBOFieldNames.sst_CreatedAt);
            _FieldEnums.Add("sst_CreatedBy_us_PK", SalesSourceTypesBOFieldNames.sst_CreatedBy_us_PK);
            _FieldEnums.Add("sst_ModifiedAt", SalesSourceTypesBOFieldNames.sst_ModifiedAt);
            _FieldEnums.Add("sst_ModifiedBy_us_PK", SalesSourceTypesBOFieldNames.sst_ModifiedBy_us_PK);
            _FieldEnums.Add("sst_RowVersion", SalesSourceTypesBOFieldNames.sst_RowVersion);
            _FieldEnums.Add("CUSTOM_FIELD", SalesSourceTypesBOFieldNames.CUSTOM_FIELD);

            _FieldLengths = new Dictionary<string, int>(7);
            _FieldLengths.Add("sst_PK", 0);
            _FieldLengths.Add("sst_Description", 50);
            _FieldLengths.Add("sst_CreatedAt", 0);
            _FieldLengths.Add("sst_CreatedBy_us_PK", 0);
            _FieldLengths.Add("sst_ModifiedAt", 0);
            _FieldLengths.Add("sst_ModifiedBy_us_PK", 0);
            _FieldLengths.Add("sst_RowVersion", 0);

            _FieldNativeDbTypes = new Dictionary<string, int>(7);
            _FieldNativeDbTypes.Add("sst_PK", (int)System.Data.SqlDbType.Int);
            _FieldNativeDbTypes.Add("sst_Description", (int)System.Data.SqlDbType.NVarChar);
            _FieldNativeDbTypes.Add("sst_CreatedAt", (int)System.Data.SqlDbType.DateTime);
            _FieldNativeDbTypes.Add("sst_CreatedBy_us_PK", (int)System.Data.SqlDbType.Int);
            _FieldNativeDbTypes.Add("sst_ModifiedAt", (int)System.Data.SqlDbType.DateTime);
            _FieldNativeDbTypes.Add("sst_ModifiedBy_us_PK", (int)System.Data.SqlDbType.Int);
            _FieldNativeDbTypes.Add("sst_RowVersion", (int)System.Data.SqlDbType.Int);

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
        /// A PropertyDescriptor class used to Get and Set the value of fields within the SalesSourceTypesBO business object.
        /// </summary>
        private class FieldDescriptor :
        MicroFour.StrataFrame.Business.FieldPropertyDescriptor<SalesSourceTypesBOFieldNames>
        {
            public FieldDescriptor(SalesSourceTypesBOFieldNames field, Type fieldType) :
                base(field, fieldType) { }
            private static Type _ComponentType = typeof(SalesSourceTypesBO);
            public override object GetValue(object component)
            {
                switch (this.Field)
                {
                    case SalesSourceTypesBOFieldNames.sst_PK:
                        return ((SalesSourceTypesBO)component).sst_PK;
                    case SalesSourceTypesBOFieldNames.sst_Description:
                        return ((SalesSourceTypesBO)component).sst_Description;
                    case SalesSourceTypesBOFieldNames.sst_CreatedAt:
                        return ((SalesSourceTypesBO)component).sst_CreatedAt;
                    case SalesSourceTypesBOFieldNames.sst_CreatedBy_us_PK:
                        return ((SalesSourceTypesBO)component).sst_CreatedBy_us_PK;
                    case SalesSourceTypesBOFieldNames.sst_ModifiedAt:
                        return ((SalesSourceTypesBO)component).sst_ModifiedAt;
                    case SalesSourceTypesBOFieldNames.sst_ModifiedBy_us_PK:
                        return ((SalesSourceTypesBO)component).sst_ModifiedBy_us_PK;
                    case SalesSourceTypesBOFieldNames.sst_RowVersion:
                        return ((SalesSourceTypesBO)component).sst_RowVersion;
                    default:
                        throw new BusinessLayerException("Field not supported.");
                }
            }
            public override void SetValue(object component, object value)
            {
                switch (this.Field)
                {
                    case SalesSourceTypesBOFieldNames.sst_PK:
                        ((SalesSourceTypesBO)component).sst_PK = (System.Int32)value;
                        break;
                    case SalesSourceTypesBOFieldNames.sst_Description:
                        ((SalesSourceTypesBO)component).sst_Description = (System.String)value;
                        break;
                    case SalesSourceTypesBOFieldNames.sst_CreatedAt:
                        ((SalesSourceTypesBO)component).sst_CreatedAt = (System.DateTime)value;
                        break;
                    case SalesSourceTypesBOFieldNames.sst_CreatedBy_us_PK:
                        ((SalesSourceTypesBO)component).sst_CreatedBy_us_PK = (System.Int32)value;
                        break;
                    case SalesSourceTypesBOFieldNames.sst_ModifiedAt:
                        ((SalesSourceTypesBO)component).sst_ModifiedAt = (System.DateTime)value;
                        break;
                    case SalesSourceTypesBOFieldNames.sst_ModifiedBy_us_PK:
                        ((SalesSourceTypesBO)component).sst_ModifiedBy_us_PK = (System.Int32)value;
                        break;
                    case SalesSourceTypesBOFieldNames.sst_RowVersion:
                        ((SalesSourceTypesBO)component).sst_RowVersion = (System.Int32)value;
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
