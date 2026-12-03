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
    partial class UsersGridLayoutsBO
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
            // UsersGridLayoutsBO
            // 
            this.BeforeSave += new MicroFour.StrataFrame.Business.BusinessLayer.BeforeSaveEventHandler(this.UsersGridLayoutsBO_BeforeSave);
            this.CheckRulesOnCurrentRow += new MicroFour.StrataFrame.Business.BusinessLayer.CheckRulesOnCurrentRowEventHandler(this.UsersGridLayoutsBO_CheckRulesOnCurrentRow);
            this.SetDefaultValues += new MicroFour.StrataFrame.Business.BusinessLayer.SetDefaultValuesEventHandler(this.UsersGridLayoutsBO_SetDefaultValues);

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
                return "[ugl_PK],[ugl_us_PK],[ugl_Description],[ugl_FormGridID],[ugl_Data],[ugl_ModifiedAt]";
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

        private static string[] _PrimaryKeyFields = new string[] { "ugl_PK" };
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
                return "UsersGridLayouts";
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
new DataColumn("ugl_PK", typeof(System.Int32)),
new DataColumn("ugl_us_PK", typeof(System.Int32)),
new DataColumn("ugl_Description", typeof(System.String)),
new DataColumn("ugl_FormGridID", typeof(System.Int32)),
new DataColumn("ugl_Data", typeof(System.Byte[])),
new DataColumn("ugl_ModifiedAt", typeof(System.DateTime))};
        }

        /// <summary>
        /// Adds a broken rule to the business object's collection
        /// </summary>
        protected void AddBrokenRule(UsersGridLayoutsBOFieldNames Field, string ErrorMessage)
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
        protected void AddBrokenRuleByKey(UsersGridLayoutsBOFieldNames Field, string ErrorMessageKey)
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
        /// ugl_PK
        /// </summary>
        [Browsable(false),
         BusinessFieldDisplayInEditor(),
         Description("ugl_PK"),
         DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
        public System.Int32 ugl_PK
        {
            get
            {
                return (System.Int32)this.CurrentRow["ugl_PK"];
            }
            set
            {
                this.CurrentRow["ugl_PK"] = value;
            }
        }

        /// <summary>
        /// ugl_us_PK
        /// </summary>
        [Browsable(false),
         BusinessFieldDisplayInEditor(),
         Description("ugl_us_PK"),
         DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
        public System.Int32 ugl_us_PK
        {
            get
            {
                object loValue;
                loValue = this.CurrentRow["ugl_us_PK"];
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
                    this.CurrentRow["ugl_us_PK"] = value;
                }
                else
                {
                    this.CurrentRow["ugl_us_PK"] = DBNull.Value;
                }
            }
        }

        /// <summary>
        /// ugl_Description
        /// </summary>
        [Browsable(false),
         BusinessFieldDisplayInEditor(),
         Description("ugl_Description"),
         DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
        public System.String ugl_Description
        {
            get
            {
                return (System.String)this.CurrentRow["ugl_Description"];
            }
            set
            {
                this.CurrentRow["ugl_Description"] = value;
            }
        }

        /// <summary>
        /// ugl_FormGridID
        /// </summary>
        [Browsable(false),
         BusinessFieldDisplayInEditor(),
         Description("ugl_FormGridID"),
         DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
        public System.Int32 ugl_FormGridID
        {
            get
            {
                return (System.Int32)this.CurrentRow["ugl_FormGridID"];
            }
            set
            {
                this.CurrentRow["ugl_FormGridID"] = value;
            }
        }

        /// <summary>
        /// ugl_Data
        /// </summary>
        [Browsable(false),
         BusinessFieldDisplayInEditor(),
         Description("ugl_Data"),
         DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
        public System.Byte[] ugl_Data
        {
            get
            {
                object loValue;
                loValue = this.CurrentRow["ugl_Data"];
                if (loValue == DBNull.Value)
                {
                    return null;
                }
                else
                {
                    return (System.Byte[])loValue;
                }
            }
            set
            {
                if (value != null)
                {
                    this.CurrentRow["ugl_Data"] = value;
                }
                else
                {
                    this.CurrentRow["ugl_Data"] = DBNull.Value;
                }
            }
        }

        /// <summary>
        /// ugl_ModifiedAt
        /// </summary>
        [Browsable(false),
         BusinessFieldDisplayInEditor(),
         Description("ugl_ModifiedAt"),
         DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
        public System.DateTime ugl_ModifiedAt
        {
            get
            {
                return (System.DateTime)this.CurrentRow["ugl_ModifiedAt"];
            }
            set
            {
                this.CurrentRow["ugl_ModifiedAt"] = value;
            }
        }

        #endregion

        #region Field Property Events

        #endregion

        #region Nested Types & Field Security

        /// <summary>
        /// Contains all of the field names that belong to the business object.
        /// </summary>
        public enum UsersGridLayoutsBOFieldNames
        {
            ugl_PK,
            ugl_us_PK,
            ugl_Description,
            ugl_FormGridID,
            ugl_Data,
            ugl_ModifiedAt,
            CUSTOM_FIELD
        }

        /// <summary>
        /// Gets the System.Type of the enumeration that contains the field names for the business object.
        /// </summary>
        public override System.Type GetFieldEnumType()
        {
            return typeof(UsersGridLayoutsBOFieldNames);
        }

        /// <summary>
        /// Creates a new CheckFieldSecurityEventArgs object that can be used with this business object type.
        /// </summary>
        protected override CheckFieldSecurityEventArgsBase CreateNewFieldSecurityEventArgs(System.Enum Field, string CustomField, string PermissionKey, PermissionInfo Perm)
        {
            return new CheckFieldSecurityEventArgs<UsersGridLayoutsBOFieldNames>(Field, CustomField, PermissionKey, Perm);
        }

        /// <summary>
        /// Describes a method that will handle the CheckFieldScurity event.
        /// </summary>
        public delegate void CheckFieldSecurityEventHandler(object sender, CheckFieldSecurityEventArgs<UsersGridLayoutsBOFieldNames> e);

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
                this.CheckFieldSecurity(this, (CheckFieldSecurityEventArgs<UsersGridLayoutsBOFieldNames>)e);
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
        /// Initializes the static members of the UsersGridLayoutsBO class.
        /// </summary>
        static UsersGridLayoutsBO()
        {
            //-- Create the new shared dictionary and populate it with an 
            //   instance of each property descriptor
            _PropertyDescriptors = new PropertyDescriptorDictionary(11);
            _PropertyDescriptors.Add("ugl_PK", new FieldDescriptor(UsersGridLayoutsBOFieldNames.ugl_PK, typeof(System.Int32)));
            _PropertyDescriptors.Add("ugl_us_PK", new FieldDescriptor(UsersGridLayoutsBOFieldNames.ugl_us_PK, typeof(System.Int32)));
            _PropertyDescriptors.Add("ugl_Description", new FieldDescriptor(UsersGridLayoutsBOFieldNames.ugl_Description, typeof(System.String)));
            _PropertyDescriptors.Add("ugl_FormGridID", new FieldDescriptor(UsersGridLayoutsBOFieldNames.ugl_FormGridID, typeof(System.Int32)));
            _PropertyDescriptors.Add("ugl_Data", new FieldDescriptor(UsersGridLayoutsBOFieldNames.ugl_Data, typeof(System.Byte[])));
            _PropertyDescriptors.Add("ugl_ModifiedAt", new FieldDescriptor(UsersGridLayoutsBOFieldNames.ugl_ModifiedAt, typeof(System.DateTime)));

            _AllFieldsList = new List<string>(6);
            _AllFieldsList.Add("ugl_PK");
            _AllFieldsList.Add("ugl_us_PK");
            _AllFieldsList.Add("ugl_Description");
            _AllFieldsList.Add("ugl_FormGridID");
            _AllFieldsList.Add("ugl_Data");
            _AllFieldsList.Add("ugl_ModifiedAt");

            _FieldDbTypes = new Dictionary<string, DbType>(6);
            _FieldDbTypes.Add("ugl_PK", DbType.Int32);
            _FieldDbTypes.Add("ugl_us_PK", DbType.Int32);
            _FieldDbTypes.Add("ugl_Description", DbType.String);
            _FieldDbTypes.Add("ugl_FormGridID", DbType.Int32);
            _FieldDbTypes.Add("ugl_Data", DbType.Binary);
            _FieldDbTypes.Add("ugl_ModifiedAt", DbType.DateTime);

            _FieldEnums = new BusinessLayerFieldEnumDictionary(7);
            _FieldEnums.Add("ugl_PK", UsersGridLayoutsBOFieldNames.ugl_PK);
            _FieldEnums.Add("ugl_us_PK", UsersGridLayoutsBOFieldNames.ugl_us_PK);
            _FieldEnums.Add("ugl_Description", UsersGridLayoutsBOFieldNames.ugl_Description);
            _FieldEnums.Add("ugl_FormGridID", UsersGridLayoutsBOFieldNames.ugl_FormGridID);
            _FieldEnums.Add("ugl_Data", UsersGridLayoutsBOFieldNames.ugl_Data);
            _FieldEnums.Add("ugl_ModifiedAt", UsersGridLayoutsBOFieldNames.ugl_ModifiedAt);
            _FieldEnums.Add("CUSTOM_FIELD", UsersGridLayoutsBOFieldNames.CUSTOM_FIELD);

            _FieldLengths = new Dictionary<string, int>(6);
            _FieldLengths.Add("ugl_PK", 0);
            _FieldLengths.Add("ugl_us_PK", 0);
            _FieldLengths.Add("ugl_Description", 50);
            _FieldLengths.Add("ugl_FormGridID", 0);
            _FieldLengths.Add("ugl_Data", 2147483647);
            _FieldLengths.Add("ugl_ModifiedAt", 0);

            _FieldNativeDbTypes = new Dictionary<string, int>(6);
            _FieldNativeDbTypes.Add("ugl_PK", (int)System.Data.SqlDbType.Int);
            _FieldNativeDbTypes.Add("ugl_us_PK", (int)System.Data.SqlDbType.Int);
            _FieldNativeDbTypes.Add("ugl_Description", (int)System.Data.SqlDbType.NVarChar);
            _FieldNativeDbTypes.Add("ugl_FormGridID", (int)System.Data.SqlDbType.Int);
            _FieldNativeDbTypes.Add("ugl_Data", (int)System.Data.SqlDbType.Image);
            _FieldNativeDbTypes.Add("ugl_ModifiedAt", (int)System.Data.SqlDbType.DateTime);

            _FieldPermissionKeys = new Dictionary<string, string>(6);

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
        /// A PropertyDescriptor class used to Get and Set the value of fields within the UsersGridLayoutsBO business object.
        /// </summary>
        private class FieldDescriptor :
        MicroFour.StrataFrame.Business.FieldPropertyDescriptor<UsersGridLayoutsBOFieldNames>
        {
            public FieldDescriptor(UsersGridLayoutsBOFieldNames field, Type fieldType) :
                base(field, fieldType) { }
            private static Type _ComponentType = typeof(UsersGridLayoutsBO);
            public override object GetValue(object component)
            {
                switch (this.Field)
                {
                    case UsersGridLayoutsBOFieldNames.ugl_PK:
                        return ((UsersGridLayoutsBO)component).ugl_PK;
                    case UsersGridLayoutsBOFieldNames.ugl_us_PK:
                        return ((UsersGridLayoutsBO)component).ugl_us_PK;
                    case UsersGridLayoutsBOFieldNames.ugl_Description:
                        return ((UsersGridLayoutsBO)component).ugl_Description;
                    case UsersGridLayoutsBOFieldNames.ugl_FormGridID:
                        return ((UsersGridLayoutsBO)component).ugl_FormGridID;
                    case UsersGridLayoutsBOFieldNames.ugl_Data:
                        return ((UsersGridLayoutsBO)component).ugl_Data;
                    case UsersGridLayoutsBOFieldNames.ugl_ModifiedAt:
                        return ((UsersGridLayoutsBO)component).ugl_ModifiedAt;
                    default:
                        throw new BusinessLayerException("Field not supported.");
                }
            }
            public override void SetValue(object component, object value)
            {
                switch (this.Field)
                {
                    case UsersGridLayoutsBOFieldNames.ugl_PK:
                        ((UsersGridLayoutsBO)component).ugl_PK = (System.Int32)value;
                        break;
                    case UsersGridLayoutsBOFieldNames.ugl_us_PK:
                        ((UsersGridLayoutsBO)component).ugl_us_PK = (System.Int32)value;
                        break;
                    case UsersGridLayoutsBOFieldNames.ugl_Description:
                        ((UsersGridLayoutsBO)component).ugl_Description = (System.String)value;
                        break;
                    case UsersGridLayoutsBOFieldNames.ugl_FormGridID:
                        ((UsersGridLayoutsBO)component).ugl_FormGridID = (System.Int32)value;
                        break;
                    case UsersGridLayoutsBOFieldNames.ugl_Data:
                        ((UsersGridLayoutsBO)component).ugl_Data = (System.Byte[])value;
                        break;
                    case UsersGridLayoutsBOFieldNames.ugl_ModifiedAt:
                        ((UsersGridLayoutsBO)component).ugl_ModifiedAt = (System.DateTime)value;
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
