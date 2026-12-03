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
    partial class DataDeletedViewBO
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

            this.CheckRulesOnCurrentRow += new CheckRulesOnCurrentRowEventHandler(DataDeletedViewBO_CheckRulesOnCurrentRow);
            this.SetDefaultValues += new SetDefaultValuesEventHandler(DataDeletedViewBO_SetDefaultValues);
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
                return "[dd_PK],[dd_us_PK_DeletedBy],[dd_us_PK_DeletedBy_Name],[dd_DeletedAt],[dd_us_PK_Owner],[dd_us_PK_Owner_Name],[dd_Description],[dd_TableName],[dd_Parent_PK]";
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
                return "DataDeletedView";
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
new DataColumn("dd_PK", typeof(System.Int32)),
new DataColumn("dd_us_PK_DeletedBy", typeof(System.Int32)),
new DataColumn("dd_us_PK_DeletedBy_Name", typeof(System.String)),
new DataColumn("dd_DeletedAt", typeof(System.DateTime)),
new DataColumn("dd_us_PK_Owner", typeof(System.Int32)),
new DataColumn("dd_us_PK_Owner_Name", typeof(System.String)),
new DataColumn("dd_Description", typeof(System.String)),
new DataColumn("dd_TableName", typeof(System.String)),
new DataColumn("dd_Parent_PK", typeof(System.Int32))};
        }

        /// <summary>
        /// Adds a broken rule to the business object's collection
        /// </summary>
        protected void AddBrokenRule(DataDeletedViewBOFieldNames Field, string ErrorMessage)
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
        protected void AddBrokenRuleByKey(DataDeletedViewBOFieldNames Field, string ErrorMessageKey)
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
        /// dd_PK
        /// </summary>
        [Browsable(false),
         BusinessFieldDisplayInEditor(),
         Description("dd_PK"),
         DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
        public System.Int32 dd_PK
        {
            get
            {
                return (System.Int32)this.CurrentRow["dd_PK"];
            }
            set
            {
                this.CurrentRow["dd_PK"] = value;
            }
        }

        /// <summary>
        /// dd_us_PK_DeletedBy
        /// </summary>
        [Browsable(false),
         BusinessFieldDisplayInEditor(),
         Description("dd_us_PK_DeletedBy"),
         DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
        public System.Int32 dd_us_PK_DeletedBy
        {
            get
            {
                return (System.Int32)this.CurrentRow["dd_us_PK_DeletedBy"];
            }
            set
            {
                this.CurrentRow["dd_us_PK_DeletedBy"] = value;
            }
        }

        /// <summary>
        /// dd_us_PK_DeletedBy_Name
        /// </summary>
        [Browsable(false),
         BusinessFieldDisplayInEditor(),
         Description("dd_us_PK_DeletedBy_Name"),
         DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
        public System.String dd_us_PK_DeletedBy_Name
        {
            get
            {
                return (System.String)this.CurrentRow["dd_us_PK_DeletedBy_Name"];
            }
            set
            {
                this.CurrentRow["dd_us_PK_DeletedBy_Name"] = value;
            }
        }

        /// <summary>
        /// dd_DeletedAt
        /// </summary>
        [Browsable(false),
         BusinessFieldDisplayInEditor(),
         Description("dd_DeletedAt"),
         DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
        public System.DateTime dd_DeletedAt
        {
            get
            {
                return (System.DateTime)this.CurrentRow["dd_DeletedAt"];
            }
            set
            {
                this.CurrentRow["dd_DeletedAt"] = value;
            }
        }

        /// <summary>
        /// dd_us_PK_Owner
        /// </summary>
        [Browsable(false),
         BusinessFieldDisplayInEditor(),
         Description("dd_us_PK_Owner"),
         DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
        public System.Int32 dd_us_PK_Owner
        {
            get
            {
                return (System.Int32)this.CurrentRow["dd_us_PK_Owner"];
            }
            set
            {
                this.CurrentRow["dd_us_PK_Owner"] = value;
            }
        }

        /// <summary>
        /// dd_us_PK_Owner_Name
        /// </summary>
        [Browsable(false),
         BusinessFieldDisplayInEditor(),
         Description("dd_us_PK_Owner_Name"),
         DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
        public System.String dd_us_PK_Owner_Name
        {
            get
            {
                return (System.String)this.CurrentRow["dd_us_PK_Owner_Name"];
            }
            set
            {
                this.CurrentRow["dd_us_PK_Owner_Name"] = value;
            }
        }

        /// <summary>
        /// dd_Description
        /// </summary>
        [Browsable(false),
         BusinessFieldDisplayInEditor(),
         Description("dd_Description"),
         DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
        public System.String dd_Description
        {
            get
            {
                return (System.String)this.CurrentRow["dd_Description"];
            }
            set
            {
                this.CurrentRow["dd_Description"] = value;
            }
        }

        /// <summary>
        /// dd_TableName
        /// </summary>
        [Browsable(false),
         BusinessFieldDisplayInEditor(),
         Description("dd_TableName"),
         DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
        public System.String dd_TableName
        {
            get
            {
                return (System.String)this.CurrentRow["dd_TableName"];
            }
            set
            {
                this.CurrentRow["dd_TableName"] = value;
            }
        }

        /// <summary>
        /// dd_Parent_PK
        /// </summary>
        [Browsable(false),
         BusinessFieldDisplayInEditor(),
         Description("dd_Parent_PK"),
         DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
        public System.Int32 dd_Parent_PK
        {
            get
            {
                return (System.Int32)this.CurrentRow["dd_Parent_PK"];
            }
            set
            {
                this.CurrentRow["dd_Parent_PK"] = value;
            }
        }

        #endregion

        #region Field Property Events

        #endregion

        #region Nested Types & Field Security

        /// <summary>
        /// Contains all of the field names that belong to the business object.
        /// </summary>
        public enum DataDeletedViewBOFieldNames
        {
            dd_PK,
            dd_us_PK_DeletedBy,
            dd_us_PK_DeletedBy_Name,
            dd_DeletedAt,
            dd_us_PK_Owner,
            dd_us_PK_Owner_Name,
            dd_Description,
            dd_TableName,
            dd_Parent_PK,
            CUSTOM_FIELD
        }

        /// <summary>
        /// Gets the System.Type of the enumeration that contains the field names for the business object.
        /// </summary>
        public override System.Type GetFieldEnumType()
        {
            return typeof(DataDeletedViewBOFieldNames);
        }

        /// <summary>
        /// Creates a new CheckFieldSecurityEventArgs object that can be used with this business object type.
        /// </summary>
        protected override CheckFieldSecurityEventArgsBase CreateNewFieldSecurityEventArgs(System.Enum Field, string CustomField, string PermissionKey, PermissionInfo Perm)
        {
            return new CheckFieldSecurityEventArgs<DataDeletedViewBOFieldNames>(Field, CustomField, PermissionKey, Perm);
        }

        /// <summary>
        /// Describes a method that will handle the CheckFieldScurity event.
        /// </summary>
        public delegate void CheckFieldSecurityEventHandler(object sender, CheckFieldSecurityEventArgs<DataDeletedViewBOFieldNames> e);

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
                this.CheckFieldSecurity(this, (CheckFieldSecurityEventArgs<DataDeletedViewBOFieldNames>)e);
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
        /// Initializes the static members of the DataDeletedViewBO class.
        /// </summary>
        static DataDeletedViewBO()
        {
            //-- Create the new shared dictionary and populate it with an 
            //   instance of each property descriptor
            _PropertyDescriptors = new PropertyDescriptorDictionary(14);
            _PropertyDescriptors.Add("dd_PK", new FieldDescriptor(DataDeletedViewBOFieldNames.dd_PK, typeof(System.Int32)));
            _PropertyDescriptors.Add("dd_us_PK_DeletedBy", new FieldDescriptor(DataDeletedViewBOFieldNames.dd_us_PK_DeletedBy, typeof(System.Int32)));
            _PropertyDescriptors.Add("dd_us_PK_DeletedBy_Name", new FieldDescriptor(DataDeletedViewBOFieldNames.dd_us_PK_DeletedBy_Name, typeof(System.String)));
            _PropertyDescriptors.Add("dd_DeletedAt", new FieldDescriptor(DataDeletedViewBOFieldNames.dd_DeletedAt, typeof(System.DateTime)));
            _PropertyDescriptors.Add("dd_us_PK_Owner", new FieldDescriptor(DataDeletedViewBOFieldNames.dd_us_PK_Owner, typeof(System.Int32)));
            _PropertyDescriptors.Add("dd_us_PK_Owner_Name", new FieldDescriptor(DataDeletedViewBOFieldNames.dd_us_PK_Owner_Name, typeof(System.String)));
            _PropertyDescriptors.Add("dd_Description", new FieldDescriptor(DataDeletedViewBOFieldNames.dd_Description, typeof(System.String)));
            _PropertyDescriptors.Add("dd_TableName", new FieldDescriptor(DataDeletedViewBOFieldNames.dd_TableName, typeof(System.String)));
            _PropertyDescriptors.Add("dd_Parent_PK", new FieldDescriptor(DataDeletedViewBOFieldNames.dd_Parent_PK, typeof(System.Int32)));

            _AllFieldsList = new List<string>(9);
            _AllFieldsList.Add("dd_PK");
            _AllFieldsList.Add("dd_us_PK_DeletedBy");
            _AllFieldsList.Add("dd_us_PK_DeletedBy_Name");
            _AllFieldsList.Add("dd_DeletedAt");
            _AllFieldsList.Add("dd_us_PK_Owner");
            _AllFieldsList.Add("dd_us_PK_Owner_Name");
            _AllFieldsList.Add("dd_Description");
            _AllFieldsList.Add("dd_TableName");
            _AllFieldsList.Add("dd_Parent_PK");

            _FieldDbTypes = new Dictionary<string, DbType>(9);
            _FieldDbTypes.Add("dd_PK", DbType.Int32);
            _FieldDbTypes.Add("dd_us_PK_DeletedBy", DbType.Int32);
            _FieldDbTypes.Add("dd_us_PK_DeletedBy_Name", DbType.String);
            _FieldDbTypes.Add("dd_DeletedAt", DbType.DateTime);
            _FieldDbTypes.Add("dd_us_PK_Owner", DbType.Int32);
            _FieldDbTypes.Add("dd_us_PK_Owner_Name", DbType.String);
            _FieldDbTypes.Add("dd_Description", DbType.String);
            _FieldDbTypes.Add("dd_TableName", DbType.String);
            _FieldDbTypes.Add("dd_Parent_PK", DbType.Int32);

            _FieldEnums = new BusinessLayerFieldEnumDictionary(10);
            _FieldEnums.Add("dd_PK", DataDeletedViewBOFieldNames.dd_PK);
            _FieldEnums.Add("dd_us_PK_DeletedBy", DataDeletedViewBOFieldNames.dd_us_PK_DeletedBy);
            _FieldEnums.Add("dd_us_PK_DeletedBy_Name", DataDeletedViewBOFieldNames.dd_us_PK_DeletedBy_Name);
            _FieldEnums.Add("dd_DeletedAt", DataDeletedViewBOFieldNames.dd_DeletedAt);
            _FieldEnums.Add("dd_us_PK_Owner", DataDeletedViewBOFieldNames.dd_us_PK_Owner);
            _FieldEnums.Add("dd_us_PK_Owner_Name", DataDeletedViewBOFieldNames.dd_us_PK_Owner_Name);
            _FieldEnums.Add("dd_Description", DataDeletedViewBOFieldNames.dd_Description);
            _FieldEnums.Add("dd_TableName", DataDeletedViewBOFieldNames.dd_TableName);
            _FieldEnums.Add("dd_Parent_PK", DataDeletedViewBOFieldNames.dd_Parent_PK);
            _FieldEnums.Add("CUSTOM_FIELD", DataDeletedViewBOFieldNames.CUSTOM_FIELD);

            _FieldLengths = new Dictionary<string, int>(9);
            _FieldLengths.Add("dd_PK", 0);
            _FieldLengths.Add("dd_us_PK_DeletedBy", 0);
            _FieldLengths.Add("dd_us_PK_DeletedBy_Name", 102);
            _FieldLengths.Add("dd_DeletedAt", 0);
            _FieldLengths.Add("dd_us_PK_Owner", 0);
            _FieldLengths.Add("dd_us_PK_Owner_Name", 102);
            _FieldLengths.Add("dd_Description", -1);
            _FieldLengths.Add("dd_TableName", 100);
            _FieldLengths.Add("dd_Parent_PK", 0);

            _FieldNativeDbTypes = new Dictionary<string, int>(9);
            _FieldNativeDbTypes.Add("dd_PK", (int)System.Data.SqlDbType.Int);
            _FieldNativeDbTypes.Add("dd_us_PK_DeletedBy", (int)System.Data.SqlDbType.Int);
            _FieldNativeDbTypes.Add("dd_us_PK_DeletedBy_Name", (int)System.Data.SqlDbType.NVarChar);
            _FieldNativeDbTypes.Add("dd_DeletedAt", (int)System.Data.SqlDbType.DateTime);
            _FieldNativeDbTypes.Add("dd_us_PK_Owner", (int)System.Data.SqlDbType.Int);
            _FieldNativeDbTypes.Add("dd_us_PK_Owner_Name", (int)System.Data.SqlDbType.NVarChar);
            _FieldNativeDbTypes.Add("dd_Description", (int)System.Data.SqlDbType.NVarChar);
            _FieldNativeDbTypes.Add("dd_TableName", (int)System.Data.SqlDbType.NVarChar);
            _FieldNativeDbTypes.Add("dd_Parent_PK", (int)System.Data.SqlDbType.Int);

            _FieldPermissionKeys = new Dictionary<string, string>(9);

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
        /// A PropertyDescriptor class used to Get and Set the value of fields within the DataDeletedViewBO business object.
        /// </summary>
        private class FieldDescriptor :
        MicroFour.StrataFrame.Business.FieldPropertyDescriptor<DataDeletedViewBOFieldNames>
        {
            public FieldDescriptor(DataDeletedViewBOFieldNames field, Type fieldType) :
                base(field, fieldType) { }
            private static Type _ComponentType = typeof(DataDeletedViewBO);
            public override object GetValue(object component)
            {
                switch (this.Field)
                {
                    case DataDeletedViewBOFieldNames.dd_PK:
                        return ((DataDeletedViewBO)component).dd_PK;
                    case DataDeletedViewBOFieldNames.dd_us_PK_DeletedBy:
                        return ((DataDeletedViewBO)component).dd_us_PK_DeletedBy;
                    case DataDeletedViewBOFieldNames.dd_us_PK_DeletedBy_Name:
                        return ((DataDeletedViewBO)component).dd_us_PK_DeletedBy_Name;
                    case DataDeletedViewBOFieldNames.dd_DeletedAt:
                        return ((DataDeletedViewBO)component).dd_DeletedAt;
                    case DataDeletedViewBOFieldNames.dd_us_PK_Owner:
                        return ((DataDeletedViewBO)component).dd_us_PK_Owner;
                    case DataDeletedViewBOFieldNames.dd_us_PK_Owner_Name:
                        return ((DataDeletedViewBO)component).dd_us_PK_Owner_Name;
                    case DataDeletedViewBOFieldNames.dd_Description:
                        return ((DataDeletedViewBO)component).dd_Description;
                    case DataDeletedViewBOFieldNames.dd_TableName:
                        return ((DataDeletedViewBO)component).dd_TableName;
                    case DataDeletedViewBOFieldNames.dd_Parent_PK:
                        return ((DataDeletedViewBO)component).dd_Parent_PK;
                    default:
                        throw new BusinessLayerException("Field not supported.");
                }
            }
            public override void SetValue(object component, object value)
            {
                switch (this.Field)
                {
                    case DataDeletedViewBOFieldNames.dd_PK:
                        ((DataDeletedViewBO)component).dd_PK = (System.Int32)value;
                        break;
                    case DataDeletedViewBOFieldNames.dd_us_PK_DeletedBy:
                        ((DataDeletedViewBO)component).dd_us_PK_DeletedBy = (System.Int32)value;
                        break;
                    case DataDeletedViewBOFieldNames.dd_us_PK_DeletedBy_Name:
                        ((DataDeletedViewBO)component).dd_us_PK_DeletedBy_Name = (System.String)value;
                        break;
                    case DataDeletedViewBOFieldNames.dd_DeletedAt:
                        ((DataDeletedViewBO)component).dd_DeletedAt = (System.DateTime)value;
                        break;
                    case DataDeletedViewBOFieldNames.dd_us_PK_Owner:
                        ((DataDeletedViewBO)component).dd_us_PK_Owner = (System.Int32)value;
                        break;
                    case DataDeletedViewBOFieldNames.dd_us_PK_Owner_Name:
                        ((DataDeletedViewBO)component).dd_us_PK_Owner_Name = (System.String)value;
                        break;
                    case DataDeletedViewBOFieldNames.dd_Description:
                        ((DataDeletedViewBO)component).dd_Description = (System.String)value;
                        break;
                    case DataDeletedViewBOFieldNames.dd_TableName:
                        ((DataDeletedViewBO)component).dd_TableName = (System.String)value;
                        break;
                    case DataDeletedViewBOFieldNames.dd_Parent_PK:
                        ((DataDeletedViewBO)component).dd_Parent_PK = (System.Int32)value;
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
