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
    partial class DataAuditsViewBO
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

            this.CheckRulesOnCurrentRow += new CheckRulesOnCurrentRowEventHandler(DataAuditsViewBO_CheckRulesOnCurrentRow);
            this.SetDefaultValues += new SetDefaultValuesEventHandler(DataAuditsViewBO_SetDefaultValues);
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
                return "[da_PK],[da_Record_PK],[da_us_pk_ModifiedBy],[da_us_pk_ModifiedBy_Name],[da_ModifiedAt],[da_TableName],[da_FieldName],[da_FieldDescription],[da_OldValue],[da_NewValue]";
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
                return "DataAuditsView";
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
new DataColumn("da_PK", typeof(System.Int32)),
new DataColumn("da_Record_PK", typeof(System.Int32)),
new DataColumn("da_us_pk_ModifiedBy", typeof(System.Int32)),
new DataColumn("da_us_pk_ModifiedBy_Name", typeof(System.String)),
new DataColumn("da_ModifiedAt", typeof(System.DateTime)),
new DataColumn("da_TableName", typeof(System.String)),
new DataColumn("da_FieldName", typeof(System.String)),
new DataColumn("da_FieldDescription", typeof(System.String)),
new DataColumn("da_OldValue", typeof(System.String)),
new DataColumn("da_NewValue", typeof(System.String))};
        }

        /// <summary>
        /// Adds a broken rule to the business object's collection
        /// </summary>
        protected void AddBrokenRule(DataAuditsViewBOFieldNames Field, string ErrorMessage)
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
        protected void AddBrokenRuleByKey(DataAuditsViewBOFieldNames Field, string ErrorMessageKey)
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
        /// da_PK
        /// </summary>
        [Browsable(false),
         BusinessFieldDisplayInEditor(),
         Description("da_PK"),
         DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
        public System.Int32 da_PK
        {
            get
            {
                return (System.Int32)this.CurrentRow["da_PK"];
            }
            set
            {
                this.CurrentRow["da_PK"] = value;
            }
        }

        /// <summary>
        /// da_Record_PK
        /// </summary>
        [Browsable(false),
         BusinessFieldDisplayInEditor(),
         Description("da_Record_PK"),
         DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
        public System.Int32 da_Record_PK
        {
            get
            {
                return (System.Int32)this.CurrentRow["da_Record_PK"];
            }
            set
            {
                this.CurrentRow["da_Record_PK"] = value;
            }
        }

        /// <summary>
        /// da_us_pk_ModifiedBy
        /// </summary>
        [Browsable(false),
         BusinessFieldDisplayInEditor(),
         Description("da_us_pk_ModifiedBy"),
         DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
        public System.Int32 da_us_pk_ModifiedBy
        {
            get
            {
                return (System.Int32)this.CurrentRow["da_us_pk_ModifiedBy"];
            }
            set
            {
                this.CurrentRow["da_us_pk_ModifiedBy"] = value;
            }
        }

        /// <summary>
        /// da_us_pk_ModifiedBy_Name
        /// </summary>
        [Browsable(false),
         BusinessFieldDisplayInEditor(),
         Description("da_us_pk_ModifiedBy_Name"),
         DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
        public System.String da_us_pk_ModifiedBy_Name
        {
            get
            {
                return (System.String)this.CurrentRow["da_us_pk_ModifiedBy_Name"];
            }
            set
            {
                this.CurrentRow["da_us_pk_ModifiedBy_Name"] = value;
            }
        }

        /// <summary>
        /// da_ModifiedAt
        /// </summary>
        [Browsable(false),
         BusinessFieldDisplayInEditor(),
         Description("da_ModifiedAt"),
         DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
        public System.DateTime da_ModifiedAt
        {
            get
            {
                return (System.DateTime)this.CurrentRow["da_ModifiedAt"];
            }
            set
            {
                this.CurrentRow["da_ModifiedAt"] = value;
            }
        }

        /// <summary>
        /// da_TableName
        /// </summary>
        [Browsable(false),
         BusinessFieldDisplayInEditor(),
         Description("da_TableName"),
         DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
        public System.String da_TableName
        {
            get
            {
                return (System.String)this.CurrentRow["da_TableName"];
            }
            set
            {
                this.CurrentRow["da_TableName"] = value;
            }
        }

        /// <summary>
        /// da_FieldName
        /// </summary>
        [Browsable(false),
         BusinessFieldDisplayInEditor(),
         Description("da_FieldName"),
         DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
        public System.String da_FieldName
        {
            get
            {
                return (System.String)this.CurrentRow["da_FieldName"];
            }
            set
            {
                this.CurrentRow["da_FieldName"] = value;
            }
        }

        /// <summary>
        /// da_FieldDescription
        /// </summary>
        [Browsable(false),
         BusinessFieldDisplayInEditor(),
         Description("da_FieldDescription"),
         DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
        public System.String da_FieldDescription
        {
            get
            {
                return (System.String)this.CurrentRow["da_FieldDescription"];
            }
            set
            {
                this.CurrentRow["da_FieldDescription"] = value;
            }
        }

        /// <summary>
        /// da_OldValue
        /// </summary>
        [Browsable(false),
         BusinessFieldDisplayInEditor(),
         Description("da_OldValue"),
         DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
        public System.String da_OldValue
        {
            get
            {
                return (System.String)this.CurrentRow["da_OldValue"];
            }
            set
            {
                this.CurrentRow["da_OldValue"] = value;
            }
        }

        /// <summary>
        /// da_NewValue
        /// </summary>
        [Browsable(false),
         BusinessFieldDisplayInEditor(),
         Description("da_NewValue"),
         DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
        public System.String da_NewValue
        {
            get
            {
                return (System.String)this.CurrentRow["da_NewValue"];
            }
            set
            {
                this.CurrentRow["da_NewValue"] = value;
            }
        }

        #endregion

        #region Field Property Events

        #endregion

        #region Nested Types & Field Security

        /// <summary>
        /// Contains all of the field names that belong to the business object.
        /// </summary>
        public enum DataAuditsViewBOFieldNames
        {
            da_PK,
            da_Record_PK,
            da_us_pk_ModifiedBy,
            da_us_pk_ModifiedBy_Name,
            da_ModifiedAt,
            da_TableName,
            da_FieldName,
            da_FieldDescription,
            da_OldValue,
            da_NewValue,
            CUSTOM_FIELD
        }

        /// <summary>
        /// Gets the System.Type of the enumeration that contains the field names for the business object.
        /// </summary>
        public override System.Type GetFieldEnumType()
        {
            return typeof(DataAuditsViewBOFieldNames);
        }

        /// <summary>
        /// Creates a new CheckFieldSecurityEventArgs object that can be used with this business object type.
        /// </summary>
        protected override CheckFieldSecurityEventArgsBase CreateNewFieldSecurityEventArgs(System.Enum Field, string CustomField, string PermissionKey, PermissionInfo Perm)
        {
            return new CheckFieldSecurityEventArgs<DataAuditsViewBOFieldNames>(Field, CustomField, PermissionKey, Perm);
        }

        /// <summary>
        /// Describes a method that will handle the CheckFieldScurity event.
        /// </summary>
        public delegate void CheckFieldSecurityEventHandler(object sender, CheckFieldSecurityEventArgs<DataAuditsViewBOFieldNames> e);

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
                this.CheckFieldSecurity(this, (CheckFieldSecurityEventArgs<DataAuditsViewBOFieldNames>)e);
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
        /// Initializes the static members of the DataAuditsViewBO class.
        /// </summary>
        static DataAuditsViewBO()
        {
            //-- Create the new shared dictionary and populate it with an 
            //   instance of each property descriptor
            _PropertyDescriptors = new PropertyDescriptorDictionary(15);
            _PropertyDescriptors.Add("da_PK", new FieldDescriptor(DataAuditsViewBOFieldNames.da_PK, typeof(System.Int32)));
            _PropertyDescriptors.Add("da_Record_PK", new FieldDescriptor(DataAuditsViewBOFieldNames.da_Record_PK, typeof(System.Int32)));
            _PropertyDescriptors.Add("da_us_pk_ModifiedBy", new FieldDescriptor(DataAuditsViewBOFieldNames.da_us_pk_ModifiedBy, typeof(System.Int32)));
            _PropertyDescriptors.Add("da_us_pk_ModifiedBy_Name", new FieldDescriptor(DataAuditsViewBOFieldNames.da_us_pk_ModifiedBy_Name, typeof(System.String)));
            _PropertyDescriptors.Add("da_ModifiedAt", new FieldDescriptor(DataAuditsViewBOFieldNames.da_ModifiedAt, typeof(System.DateTime)));
            _PropertyDescriptors.Add("da_TableName", new FieldDescriptor(DataAuditsViewBOFieldNames.da_TableName, typeof(System.String)));
            _PropertyDescriptors.Add("da_FieldName", new FieldDescriptor(DataAuditsViewBOFieldNames.da_FieldName, typeof(System.String)));
            _PropertyDescriptors.Add("da_FieldDescription", new FieldDescriptor(DataAuditsViewBOFieldNames.da_FieldDescription, typeof(System.String)));
            _PropertyDescriptors.Add("da_OldValue", new FieldDescriptor(DataAuditsViewBOFieldNames.da_OldValue, typeof(System.String)));
            _PropertyDescriptors.Add("da_NewValue", new FieldDescriptor(DataAuditsViewBOFieldNames.da_NewValue, typeof(System.String)));

            _AllFieldsList = new List<string>(10);
            _AllFieldsList.Add("da_PK");
            _AllFieldsList.Add("da_Record_PK");
            _AllFieldsList.Add("da_us_pk_ModifiedBy");
            _AllFieldsList.Add("da_us_pk_ModifiedBy_Name");
            _AllFieldsList.Add("da_ModifiedAt");
            _AllFieldsList.Add("da_TableName");
            _AllFieldsList.Add("da_FieldName");
            _AllFieldsList.Add("da_FieldDescription");
            _AllFieldsList.Add("da_OldValue");
            _AllFieldsList.Add("da_NewValue");

            _FieldDbTypes = new Dictionary<string, DbType>(10);
            _FieldDbTypes.Add("da_PK", DbType.Int32);
            _FieldDbTypes.Add("da_Record_PK", DbType.Int32);
            _FieldDbTypes.Add("da_us_pk_ModifiedBy", DbType.Int32);
            _FieldDbTypes.Add("da_us_pk_ModifiedBy_Name", DbType.String);
            _FieldDbTypes.Add("da_ModifiedAt", DbType.DateTime);
            _FieldDbTypes.Add("da_TableName", DbType.String);
            _FieldDbTypes.Add("da_FieldName", DbType.String);
            _FieldDbTypes.Add("da_FieldDescription", DbType.String);
            _FieldDbTypes.Add("da_OldValue", DbType.String);
            _FieldDbTypes.Add("da_NewValue", DbType.String);

            _FieldEnums = new BusinessLayerFieldEnumDictionary(11);
            _FieldEnums.Add("da_PK", DataAuditsViewBOFieldNames.da_PK);
            _FieldEnums.Add("da_Record_PK", DataAuditsViewBOFieldNames.da_Record_PK);
            _FieldEnums.Add("da_us_pk_ModifiedBy", DataAuditsViewBOFieldNames.da_us_pk_ModifiedBy);
            _FieldEnums.Add("da_us_pk_ModifiedBy_Name", DataAuditsViewBOFieldNames.da_us_pk_ModifiedBy_Name);
            _FieldEnums.Add("da_ModifiedAt", DataAuditsViewBOFieldNames.da_ModifiedAt);
            _FieldEnums.Add("da_TableName", DataAuditsViewBOFieldNames.da_TableName);
            _FieldEnums.Add("da_FieldName", DataAuditsViewBOFieldNames.da_FieldName);
            _FieldEnums.Add("da_FieldDescription", DataAuditsViewBOFieldNames.da_FieldDescription);
            _FieldEnums.Add("da_OldValue", DataAuditsViewBOFieldNames.da_OldValue);
            _FieldEnums.Add("da_NewValue", DataAuditsViewBOFieldNames.da_NewValue);
            _FieldEnums.Add("CUSTOM_FIELD", DataAuditsViewBOFieldNames.CUSTOM_FIELD);

            _FieldLengths = new Dictionary<string, int>(10);
            _FieldLengths.Add("da_PK", 0);
            _FieldLengths.Add("da_Record_PK", 0);
            _FieldLengths.Add("da_us_pk_ModifiedBy", 0);
            _FieldLengths.Add("da_us_pk_ModifiedBy_Name", 102);
            _FieldLengths.Add("da_ModifiedAt", 0);
            _FieldLengths.Add("da_TableName", 100);
            _FieldLengths.Add("da_FieldName", 100);
            _FieldLengths.Add("da_FieldDescription", -1);
            _FieldLengths.Add("da_OldValue", -1);
            _FieldLengths.Add("da_NewValue", -1);

            _FieldNativeDbTypes = new Dictionary<string, int>(10);
            _FieldNativeDbTypes.Add("da_PK", (int)System.Data.SqlDbType.Int);
            _FieldNativeDbTypes.Add("da_Record_PK", (int)System.Data.SqlDbType.Int);
            _FieldNativeDbTypes.Add("da_us_pk_ModifiedBy", (int)System.Data.SqlDbType.Int);
            _FieldNativeDbTypes.Add("da_us_pk_ModifiedBy_Name", (int)System.Data.SqlDbType.NVarChar);
            _FieldNativeDbTypes.Add("da_ModifiedAt", (int)System.Data.SqlDbType.DateTime);
            _FieldNativeDbTypes.Add("da_TableName", (int)System.Data.SqlDbType.NVarChar);
            _FieldNativeDbTypes.Add("da_FieldName", (int)System.Data.SqlDbType.NVarChar);
            _FieldNativeDbTypes.Add("da_FieldDescription", (int)System.Data.SqlDbType.NVarChar);
            _FieldNativeDbTypes.Add("da_OldValue", (int)System.Data.SqlDbType.NVarChar);
            _FieldNativeDbTypes.Add("da_NewValue", (int)System.Data.SqlDbType.NVarChar);

            _FieldPermissionKeys = new Dictionary<string, string>(10);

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
        /// A PropertyDescriptor class used to Get and Set the value of fields within the DataAuditsViewBO business object.
        /// </summary>
        private class FieldDescriptor :
        MicroFour.StrataFrame.Business.FieldPropertyDescriptor<DataAuditsViewBOFieldNames>
        {
            public FieldDescriptor(DataAuditsViewBOFieldNames field, Type fieldType) :
                base(field, fieldType) { }
            private static Type _ComponentType = typeof(DataAuditsViewBO);
            public override object GetValue(object component)
            {
                switch (this.Field)
                {
                    case DataAuditsViewBOFieldNames.da_PK:
                        return ((DataAuditsViewBO)component).da_PK;
                    case DataAuditsViewBOFieldNames.da_Record_PK:
                        return ((DataAuditsViewBO)component).da_Record_PK;
                    case DataAuditsViewBOFieldNames.da_us_pk_ModifiedBy:
                        return ((DataAuditsViewBO)component).da_us_pk_ModifiedBy;
                    case DataAuditsViewBOFieldNames.da_us_pk_ModifiedBy_Name:
                        return ((DataAuditsViewBO)component).da_us_pk_ModifiedBy_Name;
                    case DataAuditsViewBOFieldNames.da_ModifiedAt:
                        return ((DataAuditsViewBO)component).da_ModifiedAt;
                    case DataAuditsViewBOFieldNames.da_TableName:
                        return ((DataAuditsViewBO)component).da_TableName;
                    case DataAuditsViewBOFieldNames.da_FieldName:
                        return ((DataAuditsViewBO)component).da_FieldName;
                    case DataAuditsViewBOFieldNames.da_FieldDescription:
                        return ((DataAuditsViewBO)component).da_FieldDescription;
                    case DataAuditsViewBOFieldNames.da_OldValue:
                        return ((DataAuditsViewBO)component).da_OldValue;
                    case DataAuditsViewBOFieldNames.da_NewValue:
                        return ((DataAuditsViewBO)component).da_NewValue;
                    default:
                        throw new BusinessLayerException("Field not supported.");
                }
            }
            public override void SetValue(object component, object value)
            {
                switch (this.Field)
                {
                    case DataAuditsViewBOFieldNames.da_PK:
                        ((DataAuditsViewBO)component).da_PK = (System.Int32)value;
                        break;
                    case DataAuditsViewBOFieldNames.da_Record_PK:
                        ((DataAuditsViewBO)component).da_Record_PK = (System.Int32)value;
                        break;
                    case DataAuditsViewBOFieldNames.da_us_pk_ModifiedBy:
                        ((DataAuditsViewBO)component).da_us_pk_ModifiedBy = (System.Int32)value;
                        break;
                    case DataAuditsViewBOFieldNames.da_us_pk_ModifiedBy_Name:
                        ((DataAuditsViewBO)component).da_us_pk_ModifiedBy_Name = (System.String)value;
                        break;
                    case DataAuditsViewBOFieldNames.da_ModifiedAt:
                        ((DataAuditsViewBO)component).da_ModifiedAt = (System.DateTime)value;
                        break;
                    case DataAuditsViewBOFieldNames.da_TableName:
                        ((DataAuditsViewBO)component).da_TableName = (System.String)value;
                        break;
                    case DataAuditsViewBOFieldNames.da_FieldName:
                        ((DataAuditsViewBO)component).da_FieldName = (System.String)value;
                        break;
                    case DataAuditsViewBOFieldNames.da_FieldDescription:
                        ((DataAuditsViewBO)component).da_FieldDescription = (System.String)value;
                        break;
                    case DataAuditsViewBOFieldNames.da_OldValue:
                        ((DataAuditsViewBO)component).da_OldValue = (System.String)value;
                        break;
                    case DataAuditsViewBOFieldNames.da_NewValue:
                        ((DataAuditsViewBO)component).da_NewValue = (System.String)value;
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
