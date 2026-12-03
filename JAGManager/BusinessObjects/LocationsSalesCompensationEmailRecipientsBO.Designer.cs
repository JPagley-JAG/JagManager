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
    partial class LocationsSalesCompensationEmailRecipientsBO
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
            MicroFour.StrataFrame.Business.BusinessParentRelationship businessParentRelationship1 = new MicroFour.StrataFrame.Business.BusinessParentRelationship();
            // 
            // LocationsSalesCompensationEmailRecipientsBO
            // 
            businessParentRelationship1.ForeignKeyField = new string[] {
        "lscer_loc_PK"};
            businessParentRelationship1.ParentBusinessObjectType = "JAGManager.BusinessObjects.LocationsBO";
            businessParentRelationship1.ParentPrimaryKeyField = new string[] {
        "loc_PK"};
            this.ParentRelationship = businessParentRelationship1;
            this.RowVersionOrTimestampColumn = "lscer_RowVersion";
            this.UpdateConcurrencyType = MicroFour.StrataFrame.Data.ConcurrencyTypeOptions.OptimisticRowVersion;
            this.BeforeSave += new MicroFour.StrataFrame.Business.BusinessLayer.BeforeSaveEventHandler(this.LocationsSalesCompensationEmailRecipientsBO_BeforeSave);
            this.CheckRulesOnCurrentRow += new MicroFour.StrataFrame.Business.BusinessLayer.CheckRulesOnCurrentRowEventHandler(this.LocationsSalesCompensationEmailRecipientsBO_CheckRulesOnCurrentRow);
            this.SetDefaultValues += new MicroFour.StrataFrame.Business.BusinessLayer.SetDefaultValuesEventHandler(this.LocationsSalesCompensationEmailRecipientsBO_SetDefaultValues);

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
                return "[lscer_PK],[lscer_loc_PK],[lscer_Description],[lscer_EmailAddress],[lscer_CreatedBy_us_PK],[lscer_CreatedAt],[lscer_ModifiedBy_us_PK],[lscer_ModifiedAt],[lscer_RowVersion]";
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

        private static string[] _PrimaryKeyFields = new string[] { "lscer_PK" };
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
                return "LocationsSalesCompensationEmailRecipients";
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
new DataColumn("lscer_PK", typeof(System.Int32)),
new DataColumn("lscer_loc_PK", typeof(System.Int32)),
new DataColumn("lscer_Description", typeof(System.String)),
new DataColumn("lscer_EmailAddress", typeof(System.String)),
new DataColumn("lscer_CreatedBy_us_PK", typeof(System.Int32)),
new DataColumn("lscer_CreatedAt", typeof(System.DateTime)),
new DataColumn("lscer_ModifiedBy_us_PK", typeof(System.Int32)),
new DataColumn("lscer_ModifiedAt", typeof(System.DateTime)),
new DataColumn("lscer_RowVersion", typeof(System.Int32))};
        }

        /// <summary>
        /// Adds a broken rule to the business object's collection
        /// </summary>
        protected void AddBrokenRule(LocationsSalesCompensationEmailRecipientsBOFieldNames Field, string ErrorMessage)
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
        protected void AddBrokenRuleByKey(LocationsSalesCompensationEmailRecipientsBOFieldNames Field, string ErrorMessageKey)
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
        /// lscer_PK
        /// </summary>
        [Browsable(false),
         BusinessFieldDisplayInEditor(),
         Description("lscer_PK"),
         DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
        public System.Int32 lscer_PK
        {
            get
            {
                return (System.Int32)this.CurrentRow["lscer_PK"];
            }
            set
            {
                this.CurrentRow["lscer_PK"] = value;
            }
        }

        /// <summary>
        /// lscer_loc_PK
        /// </summary>
        [Browsable(false),
         BusinessFieldDisplayInEditor(),
         Description("lscer_loc_PK"),
         DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
        public System.Int32 lscer_loc_PK
        {
            get
            {
                return (System.Int32)this.CurrentRow["lscer_loc_PK"];
            }
            set
            {
                this.CurrentRow["lscer_loc_PK"] = value;
            }
        }

        /// <summary>
        /// lscer_Description
        /// </summary>
        [Browsable(false),
         BusinessFieldDisplayInEditor(),
         Description("lscer_Description"),
         DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
        public System.String lscer_Description
        {
            get
            {
                return (System.String)this.CurrentRow["lscer_Description"];
            }
            set
            {
                this.CurrentRow["lscer_Description"] = value;
            }
        }

        /// <summary>
        /// lscer_EmailAddress
        /// </summary>
        [Browsable(false),
         BusinessFieldDisplayInEditor(),
         Description("lscer_EmailAddress"),
         DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
        public System.String lscer_EmailAddress
        {
            get
            {
                return (System.String)this.CurrentRow["lscer_EmailAddress"];
            }
            set
            {
                this.CurrentRow["lscer_EmailAddress"] = value;
            }
        }

        /// <summary>
        /// lscer_CreatedBy_us_PK
        /// </summary>
        [Browsable(false),
         BusinessFieldDisplayInEditor(),
         Description("lscer_CreatedBy_us_PK"),
         DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
        public System.Int32 lscer_CreatedBy_us_PK
        {
            get
            {
                return (System.Int32)this.CurrentRow["lscer_CreatedBy_us_PK"];
            }
            set
            {
                this.CurrentRow["lscer_CreatedBy_us_PK"] = value;
            }
        }

        /// <summary>
        /// lscer_CreatedAt
        /// </summary>
        [Browsable(false),
         BusinessFieldDisplayInEditor(),
         Description("lscer_CreatedAt"),
         DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
        public System.DateTime lscer_CreatedAt
        {
            get
            {
                return (System.DateTime)this.CurrentRow["lscer_CreatedAt"];
            }
            set
            {
                this.CurrentRow["lscer_CreatedAt"] = value;
            }
        }

        /// <summary>
        /// lscer_ModifiedBy_us_PK
        /// </summary>
        [Browsable(false),
         BusinessFieldDisplayInEditor(),
         Description("lscer_ModifiedBy_us_PK"),
         DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
        public System.Int32 lscer_ModifiedBy_us_PK
        {
            get
            {
                return (System.Int32)this.CurrentRow["lscer_ModifiedBy_us_PK"];
            }
            set
            {
                this.CurrentRow["lscer_ModifiedBy_us_PK"] = value;
            }
        }

        /// <summary>
        /// lscer_ModifiedAt
        /// </summary>
        [Browsable(false),
         BusinessFieldDisplayInEditor(),
         Description("lscer_ModifiedAt"),
         DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
        public System.DateTime lscer_ModifiedAt
        {
            get
            {
                return (System.DateTime)this.CurrentRow["lscer_ModifiedAt"];
            }
            set
            {
                this.CurrentRow["lscer_ModifiedAt"] = value;
            }
        }

        /// <summary>
        /// lscer_RowVersion
        /// </summary>
        [Browsable(false),
         BusinessFieldDisplayInEditor(),
         Description("lscer_RowVersion"),
         DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
        public System.Int32 lscer_RowVersion
        {
            get
            {
                return (System.Int32)this.CurrentRow["lscer_RowVersion"];
            }
            set
            {
                this.CurrentRow["lscer_RowVersion"] = value;
            }
        }

        #endregion

        #region Field Property Events

        #endregion

        #region Nested Types & Field Security

        /// <summary>
        /// Contains all of the field names that belong to the business object.
        /// </summary>
        public enum LocationsSalesCompensationEmailRecipientsBOFieldNames
        {
            lscer_PK,
            lscer_loc_PK,
            lscer_Description,
            lscer_EmailAddress,
            lscer_CreatedBy_us_PK,
            lscer_CreatedAt,
            lscer_ModifiedBy_us_PK,
            lscer_ModifiedAt,
            lscer_RowVersion,
            CUSTOM_FIELD
        }

        /// <summary>
        /// Gets the System.Type of the enumeration that contains the field names for the business object.
        /// </summary>
        public override System.Type GetFieldEnumType()
        {
            return typeof(LocationsSalesCompensationEmailRecipientsBOFieldNames);
        }

        /// <summary>
        /// Creates a new CheckFieldSecurityEventArgs object that can be used with this business object type.
        /// </summary>
        protected override CheckFieldSecurityEventArgsBase CreateNewFieldSecurityEventArgs(System.Enum Field, string CustomField, string PermissionKey, PermissionInfo Perm)
        {
            return new CheckFieldSecurityEventArgs<LocationsSalesCompensationEmailRecipientsBOFieldNames>(Field, CustomField, PermissionKey, Perm);
        }

        /// <summary>
        /// Describes a method that will handle the CheckFieldScurity event.
        /// </summary>
        public delegate void CheckFieldSecurityEventHandler(object sender, CheckFieldSecurityEventArgs<LocationsSalesCompensationEmailRecipientsBOFieldNames> e);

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
                this.CheckFieldSecurity(this, (CheckFieldSecurityEventArgs<LocationsSalesCompensationEmailRecipientsBOFieldNames>)e);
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
        /// Initializes the static members of the LocationsSalesCompensationEmailRecipientsBO class.
        /// </summary>
        static LocationsSalesCompensationEmailRecipientsBO()
        {
            //-- Create the new shared dictionary and populate it with an 
            //   instance of each property descriptor
            _PropertyDescriptors = new PropertyDescriptorDictionary(14);
            _PropertyDescriptors.Add("lscer_PK", new FieldDescriptor(LocationsSalesCompensationEmailRecipientsBOFieldNames.lscer_PK, typeof(System.Int32)));
            _PropertyDescriptors.Add("lscer_loc_PK", new FieldDescriptor(LocationsSalesCompensationEmailRecipientsBOFieldNames.lscer_loc_PK, typeof(System.Int32)));
            _PropertyDescriptors.Add("lscer_Description", new FieldDescriptor(LocationsSalesCompensationEmailRecipientsBOFieldNames.lscer_Description, typeof(System.String)));
            _PropertyDescriptors.Add("lscer_EmailAddress", new FieldDescriptor(LocationsSalesCompensationEmailRecipientsBOFieldNames.lscer_EmailAddress, typeof(System.String)));
            _PropertyDescriptors.Add("lscer_CreatedBy_us_PK", new FieldDescriptor(LocationsSalesCompensationEmailRecipientsBOFieldNames.lscer_CreatedBy_us_PK, typeof(System.Int32)));
            _PropertyDescriptors.Add("lscer_CreatedAt", new FieldDescriptor(LocationsSalesCompensationEmailRecipientsBOFieldNames.lscer_CreatedAt, typeof(System.DateTime)));
            _PropertyDescriptors.Add("lscer_ModifiedBy_us_PK", new FieldDescriptor(LocationsSalesCompensationEmailRecipientsBOFieldNames.lscer_ModifiedBy_us_PK, typeof(System.Int32)));
            _PropertyDescriptors.Add("lscer_ModifiedAt", new FieldDescriptor(LocationsSalesCompensationEmailRecipientsBOFieldNames.lscer_ModifiedAt, typeof(System.DateTime)));
            _PropertyDescriptors.Add("lscer_RowVersion", new FieldDescriptor(LocationsSalesCompensationEmailRecipientsBOFieldNames.lscer_RowVersion, typeof(System.Int32)));

            _AllFieldsList = new List<string>(9);
            _AllFieldsList.Add("lscer_PK");
            _AllFieldsList.Add("lscer_loc_PK");
            _AllFieldsList.Add("lscer_Description");
            _AllFieldsList.Add("lscer_EmailAddress");
            _AllFieldsList.Add("lscer_CreatedBy_us_PK");
            _AllFieldsList.Add("lscer_CreatedAt");
            _AllFieldsList.Add("lscer_ModifiedBy_us_PK");
            _AllFieldsList.Add("lscer_ModifiedAt");
            _AllFieldsList.Add("lscer_RowVersion");

            _FieldDbTypes = new Dictionary<string, DbType>(9);
            _FieldDbTypes.Add("lscer_PK", DbType.Int32);
            _FieldDbTypes.Add("lscer_loc_PK", DbType.Int32);
            _FieldDbTypes.Add("lscer_Description", DbType.String);
            _FieldDbTypes.Add("lscer_EmailAddress", DbType.String);
            _FieldDbTypes.Add("lscer_CreatedBy_us_PK", DbType.Int32);
            _FieldDbTypes.Add("lscer_CreatedAt", DbType.DateTime);
            _FieldDbTypes.Add("lscer_ModifiedBy_us_PK", DbType.Int32);
            _FieldDbTypes.Add("lscer_ModifiedAt", DbType.DateTime);
            _FieldDbTypes.Add("lscer_RowVersion", DbType.Int32);

            _FieldEnums = new BusinessLayerFieldEnumDictionary(10);
            _FieldEnums.Add("lscer_PK", LocationsSalesCompensationEmailRecipientsBOFieldNames.lscer_PK);
            _FieldEnums.Add("lscer_loc_PK", LocationsSalesCompensationEmailRecipientsBOFieldNames.lscer_loc_PK);
            _FieldEnums.Add("lscer_Description", LocationsSalesCompensationEmailRecipientsBOFieldNames.lscer_Description);
            _FieldEnums.Add("lscer_EmailAddress", LocationsSalesCompensationEmailRecipientsBOFieldNames.lscer_EmailAddress);
            _FieldEnums.Add("lscer_CreatedBy_us_PK", LocationsSalesCompensationEmailRecipientsBOFieldNames.lscer_CreatedBy_us_PK);
            _FieldEnums.Add("lscer_CreatedAt", LocationsSalesCompensationEmailRecipientsBOFieldNames.lscer_CreatedAt);
            _FieldEnums.Add("lscer_ModifiedBy_us_PK", LocationsSalesCompensationEmailRecipientsBOFieldNames.lscer_ModifiedBy_us_PK);
            _FieldEnums.Add("lscer_ModifiedAt", LocationsSalesCompensationEmailRecipientsBOFieldNames.lscer_ModifiedAt);
            _FieldEnums.Add("lscer_RowVersion", LocationsSalesCompensationEmailRecipientsBOFieldNames.lscer_RowVersion);
            _FieldEnums.Add("CUSTOM_FIELD", LocationsSalesCompensationEmailRecipientsBOFieldNames.CUSTOM_FIELD);

            _FieldLengths = new Dictionary<string, int>(9);
            _FieldLengths.Add("lscer_PK", 0);
            _FieldLengths.Add("lscer_loc_PK", 0);
            _FieldLengths.Add("lscer_Description", 50);
            _FieldLengths.Add("lscer_EmailAddress", 50);
            _FieldLengths.Add("lscer_CreatedBy_us_PK", 0);
            _FieldLengths.Add("lscer_CreatedAt", 0);
            _FieldLengths.Add("lscer_ModifiedBy_us_PK", 0);
            _FieldLengths.Add("lscer_ModifiedAt", 0);
            _FieldLengths.Add("lscer_RowVersion", 0);

            _FieldNativeDbTypes = new Dictionary<string, int>(9);
            _FieldNativeDbTypes.Add("lscer_PK", (int)System.Data.SqlDbType.Int);
            _FieldNativeDbTypes.Add("lscer_loc_PK", (int)System.Data.SqlDbType.Int);
            _FieldNativeDbTypes.Add("lscer_Description", (int)System.Data.SqlDbType.NVarChar);
            _FieldNativeDbTypes.Add("lscer_EmailAddress", (int)System.Data.SqlDbType.NVarChar);
            _FieldNativeDbTypes.Add("lscer_CreatedBy_us_PK", (int)System.Data.SqlDbType.Int);
            _FieldNativeDbTypes.Add("lscer_CreatedAt", (int)System.Data.SqlDbType.DateTime);
            _FieldNativeDbTypes.Add("lscer_ModifiedBy_us_PK", (int)System.Data.SqlDbType.Int);
            _FieldNativeDbTypes.Add("lscer_ModifiedAt", (int)System.Data.SqlDbType.DateTime);
            _FieldNativeDbTypes.Add("lscer_RowVersion", (int)System.Data.SqlDbType.Int);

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
        /// A PropertyDescriptor class used to Get and Set the value of fields within the LocationsSalesCompensationEmailRecipientsBO business object.
        /// </summary>
        private class FieldDescriptor :
        MicroFour.StrataFrame.Business.FieldPropertyDescriptor<LocationsSalesCompensationEmailRecipientsBOFieldNames>
        {
            public FieldDescriptor(LocationsSalesCompensationEmailRecipientsBOFieldNames field, Type fieldType) :
                base(field, fieldType) { }
            private static Type _ComponentType = typeof(LocationsSalesCompensationEmailRecipientsBO);
            public override object GetValue(object component)
            {
                switch (this.Field)
                {
                    case LocationsSalesCompensationEmailRecipientsBOFieldNames.lscer_PK:
                        return ((LocationsSalesCompensationEmailRecipientsBO)component).lscer_PK;
                    case LocationsSalesCompensationEmailRecipientsBOFieldNames.lscer_loc_PK:
                        return ((LocationsSalesCompensationEmailRecipientsBO)component).lscer_loc_PK;
                    case LocationsSalesCompensationEmailRecipientsBOFieldNames.lscer_Description:
                        return ((LocationsSalesCompensationEmailRecipientsBO)component).lscer_Description;
                    case LocationsSalesCompensationEmailRecipientsBOFieldNames.lscer_EmailAddress:
                        return ((LocationsSalesCompensationEmailRecipientsBO)component).lscer_EmailAddress;
                    case LocationsSalesCompensationEmailRecipientsBOFieldNames.lscer_CreatedBy_us_PK:
                        return ((LocationsSalesCompensationEmailRecipientsBO)component).lscer_CreatedBy_us_PK;
                    case LocationsSalesCompensationEmailRecipientsBOFieldNames.lscer_CreatedAt:
                        return ((LocationsSalesCompensationEmailRecipientsBO)component).lscer_CreatedAt;
                    case LocationsSalesCompensationEmailRecipientsBOFieldNames.lscer_ModifiedBy_us_PK:
                        return ((LocationsSalesCompensationEmailRecipientsBO)component).lscer_ModifiedBy_us_PK;
                    case LocationsSalesCompensationEmailRecipientsBOFieldNames.lscer_ModifiedAt:
                        return ((LocationsSalesCompensationEmailRecipientsBO)component).lscer_ModifiedAt;
                    case LocationsSalesCompensationEmailRecipientsBOFieldNames.lscer_RowVersion:
                        return ((LocationsSalesCompensationEmailRecipientsBO)component).lscer_RowVersion;
                    default:
                        throw new BusinessLayerException("Field not supported.");
                }
            }
            public override void SetValue(object component, object value)
            {
                switch (this.Field)
                {
                    case LocationsSalesCompensationEmailRecipientsBOFieldNames.lscer_PK:
                        ((LocationsSalesCompensationEmailRecipientsBO)component).lscer_PK = (System.Int32)value;
                        break;
                    case LocationsSalesCompensationEmailRecipientsBOFieldNames.lscer_loc_PK:
                        ((LocationsSalesCompensationEmailRecipientsBO)component).lscer_loc_PK = (System.Int32)value;
                        break;
                    case LocationsSalesCompensationEmailRecipientsBOFieldNames.lscer_Description:
                        ((LocationsSalesCompensationEmailRecipientsBO)component).lscer_Description = (System.String)value;
                        break;
                    case LocationsSalesCompensationEmailRecipientsBOFieldNames.lscer_EmailAddress:
                        ((LocationsSalesCompensationEmailRecipientsBO)component).lscer_EmailAddress = (System.String)value;
                        break;
                    case LocationsSalesCompensationEmailRecipientsBOFieldNames.lscer_CreatedBy_us_PK:
                        ((LocationsSalesCompensationEmailRecipientsBO)component).lscer_CreatedBy_us_PK = (System.Int32)value;
                        break;
                    case LocationsSalesCompensationEmailRecipientsBOFieldNames.lscer_CreatedAt:
                        ((LocationsSalesCompensationEmailRecipientsBO)component).lscer_CreatedAt = (System.DateTime)value;
                        break;
                    case LocationsSalesCompensationEmailRecipientsBOFieldNames.lscer_ModifiedBy_us_PK:
                        ((LocationsSalesCompensationEmailRecipientsBO)component).lscer_ModifiedBy_us_PK = (System.Int32)value;
                        break;
                    case LocationsSalesCompensationEmailRecipientsBOFieldNames.lscer_ModifiedAt:
                        ((LocationsSalesCompensationEmailRecipientsBO)component).lscer_ModifiedAt = (System.DateTime)value;
                        break;
                    case LocationsSalesCompensationEmailRecipientsBOFieldNames.lscer_RowVersion:
                        ((LocationsSalesCompensationEmailRecipientsBO)component).lscer_RowVersion = (System.Int32)value;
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
