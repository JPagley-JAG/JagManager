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
    partial class InternetSalesLockedMonthDatesBO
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
            // InternetSalesLockedMonthDatesBO
            // 
            this.BeforeSave += new MicroFour.StrataFrame.Business.BusinessLayer.BeforeSaveEventHandler(this.InternetSalesLockedMonthDatesBO_BeforeSave);
            this.CheckRulesOnCurrentRow += new MicroFour.StrataFrame.Business.BusinessLayer.CheckRulesOnCurrentRowEventHandler(this.InternetSalesLockedMonthDatesBO_CheckRulesOnCurrentRow);
            this.SetDefaultValues += new MicroFour.StrataFrame.Business.BusinessLayer.SetDefaultValuesEventHandler(this.InternetSalesLockedMonthDatesBO_SetDefaultValues);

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
                return "[islmd_PK],[islmd_MonthDate],[islmd_IsLocked],[islmd_CreatedAt],[islmd_CreatedBy_us_PK],[islmd_ModifiedAt],[islmd_ModifiedBy_us_PK]";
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

        private static string[] _PrimaryKeyFields = new string[] { "islmd_PK" };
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
                return "InternetSalesLockedMonthDates";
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
new DataColumn("islmd_PK", typeof(System.Int32)),
new DataColumn("islmd_MonthDate", typeof(System.DateTime)),
new DataColumn("islmd_IsLocked", typeof(System.Boolean)),
new DataColumn("islmd_CreatedAt", typeof(System.DateTime)),
new DataColumn("islmd_CreatedBy_us_PK", typeof(System.Int32)),
new DataColumn("islmd_ModifiedAt", typeof(System.DateTime)),
new DataColumn("islmd_ModifiedBy_us_PK", typeof(System.Int32))};
        }

        /// <summary>
        /// Adds a broken rule to the business object's collection
        /// </summary>
        protected void AddBrokenRule(InternetSalesLockedMonthDatesBOFieldNames Field, string ErrorMessage)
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
        protected void AddBrokenRuleByKey(InternetSalesLockedMonthDatesBOFieldNames Field, string ErrorMessageKey)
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
        /// islmd_PK
        /// </summary>
        [Browsable(false),
         BusinessFieldDisplayInEditor(),
         Description("islmd_PK"),
         DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
        public System.Int32 islmd_PK
        {
            get
            {
                return (System.Int32)this.CurrentRow["islmd_PK"];
            }
            set
            {
                this.CurrentRow["islmd_PK"] = value;
            }
        }

        /// <summary>
        /// islmd_MonthDate
        /// </summary>
        [Browsable(false),
         BusinessFieldDisplayInEditor(),
         Description("islmd_MonthDate"),
         DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
        public System.DateTime islmd_MonthDate
        {
            get
            {
                return (System.DateTime)this.CurrentRow["islmd_MonthDate"];
            }
            set
            {
                this.CurrentRow["islmd_MonthDate"] = value;
            }
        }

        /// <summary>
        /// islmd_IsLocked
        /// </summary>
        [Browsable(false),
         BusinessFieldDisplayInEditor(),
         Description("islmd_IsLocked"),
         DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
        public System.Boolean islmd_IsLocked
        {
            get
            {
                return (System.Boolean)this.CurrentRow["islmd_IsLocked"];
            }
            set
            {
                this.CurrentRow["islmd_IsLocked"] = value;
            }
        }

        /// <summary>
        /// islmd_CreatedAt
        /// </summary>
        [Browsable(false),
         BusinessFieldDisplayInEditor(),
         Description("islmd_CreatedAt"),
         DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
        public System.DateTime islmd_CreatedAt
        {
            get
            {
                return (System.DateTime)this.CurrentRow["islmd_CreatedAt"];
            }
            set
            {
                this.CurrentRow["islmd_CreatedAt"] = value;
            }
        }

        /// <summary>
        /// islmd_CreatedBy_us_PK
        /// </summary>
        [Browsable(false),
         BusinessFieldDisplayInEditor(),
         Description("islmd_CreatedBy_us_PK"),
         DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
        public System.Int32 islmd_CreatedBy_us_PK
        {
            get
            {
                return (System.Int32)this.CurrentRow["islmd_CreatedBy_us_PK"];
            }
            set
            {
                this.CurrentRow["islmd_CreatedBy_us_PK"] = value;
            }
        }

        /// <summary>
        /// islmd_ModifiedAt
        /// </summary>
        [Browsable(false),
         BusinessFieldDisplayInEditor(),
         Description("islmd_ModifiedAt"),
         DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
        public System.DateTime islmd_ModifiedAt
        {
            get
            {
                return (System.DateTime)this.CurrentRow["islmd_ModifiedAt"];
            }
            set
            {
                this.CurrentRow["islmd_ModifiedAt"] = value;
            }
        }

        /// <summary>
        /// islmd_ModifiedBy_us_PK
        /// </summary>
        [Browsable(false),
         BusinessFieldDisplayInEditor(),
         Description("islmd_ModifiedBy_us_PK"),
         DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
        public System.Int32 islmd_ModifiedBy_us_PK
        {
            get
            {
                return (System.Int32)this.CurrentRow["islmd_ModifiedBy_us_PK"];
            }
            set
            {
                this.CurrentRow["islmd_ModifiedBy_us_PK"] = value;
            }
        }

        #endregion

        #region Field Property Events

        #endregion

        #region Nested Types & Field Security

        /// <summary>
        /// Contains all of the field names that belong to the business object.
        /// </summary>
        public enum InternetSalesLockedMonthDatesBOFieldNames
        {
            islmd_PK,
            islmd_MonthDate,
            islmd_IsLocked,
            islmd_CreatedAt,
            islmd_CreatedBy_us_PK,
            islmd_ModifiedAt,
            islmd_ModifiedBy_us_PK,
            CUSTOM_FIELD
        }

        /// <summary>
        /// Gets the System.Type of the enumeration that contains the field names for the business object.
        /// </summary>
        public override System.Type GetFieldEnumType()
        {
            return typeof(InternetSalesLockedMonthDatesBOFieldNames);
        }

        /// <summary>
        /// Creates a new CheckFieldSecurityEventArgs object that can be used with this business object type.
        /// </summary>
        protected override CheckFieldSecurityEventArgsBase CreateNewFieldSecurityEventArgs(System.Enum Field, string CustomField, string PermissionKey, PermissionInfo Perm)
        {
            return new CheckFieldSecurityEventArgs<InternetSalesLockedMonthDatesBOFieldNames>(Field, CustomField, PermissionKey, Perm);
        }

        /// <summary>
        /// Describes a method that will handle the CheckFieldScurity event.
        /// </summary>
        public delegate void CheckFieldSecurityEventHandler(object sender, CheckFieldSecurityEventArgs<InternetSalesLockedMonthDatesBOFieldNames> e);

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
                this.CheckFieldSecurity(this, (CheckFieldSecurityEventArgs<InternetSalesLockedMonthDatesBOFieldNames>)e);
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
        /// Initializes the static members of the InternetSalesLockedMonthDatesBO class.
        /// </summary>
        static InternetSalesLockedMonthDatesBO()
        {
            //-- Create the new shared dictionary and populate it with an 
            //   instance of each property descriptor
            _PropertyDescriptors = new PropertyDescriptorDictionary(12);
            _PropertyDescriptors.Add("islmd_PK", new FieldDescriptor(InternetSalesLockedMonthDatesBOFieldNames.islmd_PK, typeof(System.Int32)));
            _PropertyDescriptors.Add("islmd_MonthDate", new FieldDescriptor(InternetSalesLockedMonthDatesBOFieldNames.islmd_MonthDate, typeof(System.DateTime)));
            _PropertyDescriptors.Add("islmd_IsLocked", new FieldDescriptor(InternetSalesLockedMonthDatesBOFieldNames.islmd_IsLocked, typeof(System.Boolean)));
            _PropertyDescriptors.Add("islmd_CreatedAt", new FieldDescriptor(InternetSalesLockedMonthDatesBOFieldNames.islmd_CreatedAt, typeof(System.DateTime)));
            _PropertyDescriptors.Add("islmd_CreatedBy_us_PK", new FieldDescriptor(InternetSalesLockedMonthDatesBOFieldNames.islmd_CreatedBy_us_PK, typeof(System.Int32)));
            _PropertyDescriptors.Add("islmd_ModifiedAt", new FieldDescriptor(InternetSalesLockedMonthDatesBOFieldNames.islmd_ModifiedAt, typeof(System.DateTime)));
            _PropertyDescriptors.Add("islmd_ModifiedBy_us_PK", new FieldDescriptor(InternetSalesLockedMonthDatesBOFieldNames.islmd_ModifiedBy_us_PK, typeof(System.Int32)));

            _AllFieldsList = new List<string>(7);
            _AllFieldsList.Add("islmd_PK");
            _AllFieldsList.Add("islmd_MonthDate");
            _AllFieldsList.Add("islmd_IsLocked");
            _AllFieldsList.Add("islmd_CreatedAt");
            _AllFieldsList.Add("islmd_CreatedBy_us_PK");
            _AllFieldsList.Add("islmd_ModifiedAt");
            _AllFieldsList.Add("islmd_ModifiedBy_us_PK");

            _FieldDbTypes = new Dictionary<string, DbType>(7);
            _FieldDbTypes.Add("islmd_PK", DbType.Int32);
            _FieldDbTypes.Add("islmd_MonthDate", DbType.Date);
            _FieldDbTypes.Add("islmd_IsLocked", DbType.Boolean);
            _FieldDbTypes.Add("islmd_CreatedAt", DbType.DateTime);
            _FieldDbTypes.Add("islmd_CreatedBy_us_PK", DbType.Int32);
            _FieldDbTypes.Add("islmd_ModifiedAt", DbType.DateTime);
            _FieldDbTypes.Add("islmd_ModifiedBy_us_PK", DbType.Int32);

            _FieldEnums = new BusinessLayerFieldEnumDictionary(8);
            _FieldEnums.Add("islmd_PK", InternetSalesLockedMonthDatesBOFieldNames.islmd_PK);
            _FieldEnums.Add("islmd_MonthDate", InternetSalesLockedMonthDatesBOFieldNames.islmd_MonthDate);
            _FieldEnums.Add("islmd_IsLocked", InternetSalesLockedMonthDatesBOFieldNames.islmd_IsLocked);
            _FieldEnums.Add("islmd_CreatedAt", InternetSalesLockedMonthDatesBOFieldNames.islmd_CreatedAt);
            _FieldEnums.Add("islmd_CreatedBy_us_PK", InternetSalesLockedMonthDatesBOFieldNames.islmd_CreatedBy_us_PK);
            _FieldEnums.Add("islmd_ModifiedAt", InternetSalesLockedMonthDatesBOFieldNames.islmd_ModifiedAt);
            _FieldEnums.Add("islmd_ModifiedBy_us_PK", InternetSalesLockedMonthDatesBOFieldNames.islmd_ModifiedBy_us_PK);
            _FieldEnums.Add("CUSTOM_FIELD", InternetSalesLockedMonthDatesBOFieldNames.CUSTOM_FIELD);

            _FieldLengths = new Dictionary<string, int>(7);
            _FieldLengths.Add("islmd_PK", 0);
            _FieldLengths.Add("islmd_MonthDate", 0);
            _FieldLengths.Add("islmd_IsLocked", 0);
            _FieldLengths.Add("islmd_CreatedAt", 0);
            _FieldLengths.Add("islmd_CreatedBy_us_PK", 0);
            _FieldLengths.Add("islmd_ModifiedAt", 0);
            _FieldLengths.Add("islmd_ModifiedBy_us_PK", 0);

            _FieldNativeDbTypes = new Dictionary<string, int>(7);
            _FieldNativeDbTypes.Add("islmd_PK", (int)System.Data.SqlDbType.Int);
            _FieldNativeDbTypes.Add("islmd_MonthDate", (int)System.Data.SqlDbType.Date);
            _FieldNativeDbTypes.Add("islmd_IsLocked", (int)System.Data.SqlDbType.Bit);
            _FieldNativeDbTypes.Add("islmd_CreatedAt", (int)System.Data.SqlDbType.DateTime);
            _FieldNativeDbTypes.Add("islmd_CreatedBy_us_PK", (int)System.Data.SqlDbType.Int);
            _FieldNativeDbTypes.Add("islmd_ModifiedAt", (int)System.Data.SqlDbType.DateTime);
            _FieldNativeDbTypes.Add("islmd_ModifiedBy_us_PK", (int)System.Data.SqlDbType.Int);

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
        /// A PropertyDescriptor class used to Get and Set the value of fields within the InternetSalesLockedMonthDatesBO business object.
        /// </summary>
        private class FieldDescriptor :
        MicroFour.StrataFrame.Business.FieldPropertyDescriptor<InternetSalesLockedMonthDatesBOFieldNames>
        {
            public FieldDescriptor(InternetSalesLockedMonthDatesBOFieldNames field, Type fieldType) :
                base(field, fieldType) { }
            private static Type _ComponentType = typeof(InternetSalesLockedMonthDatesBO);
            public override object GetValue(object component)
            {
                switch (this.Field)
                {
                    case InternetSalesLockedMonthDatesBOFieldNames.islmd_PK:
                        return ((InternetSalesLockedMonthDatesBO)component).islmd_PK;
                    case InternetSalesLockedMonthDatesBOFieldNames.islmd_MonthDate:
                        return ((InternetSalesLockedMonthDatesBO)component).islmd_MonthDate;
                    case InternetSalesLockedMonthDatesBOFieldNames.islmd_IsLocked:
                        return ((InternetSalesLockedMonthDatesBO)component).islmd_IsLocked;
                    case InternetSalesLockedMonthDatesBOFieldNames.islmd_CreatedAt:
                        return ((InternetSalesLockedMonthDatesBO)component).islmd_CreatedAt;
                    case InternetSalesLockedMonthDatesBOFieldNames.islmd_CreatedBy_us_PK:
                        return ((InternetSalesLockedMonthDatesBO)component).islmd_CreatedBy_us_PK;
                    case InternetSalesLockedMonthDatesBOFieldNames.islmd_ModifiedAt:
                        return ((InternetSalesLockedMonthDatesBO)component).islmd_ModifiedAt;
                    case InternetSalesLockedMonthDatesBOFieldNames.islmd_ModifiedBy_us_PK:
                        return ((InternetSalesLockedMonthDatesBO)component).islmd_ModifiedBy_us_PK;
                    default:
                        throw new BusinessLayerException("Field not supported.");
                }
            }
            public override void SetValue(object component, object value)
            {
                switch (this.Field)
                {
                    case InternetSalesLockedMonthDatesBOFieldNames.islmd_PK:
                        ((InternetSalesLockedMonthDatesBO)component).islmd_PK = (System.Int32)value;
                        break;
                    case InternetSalesLockedMonthDatesBOFieldNames.islmd_MonthDate:
                        ((InternetSalesLockedMonthDatesBO)component).islmd_MonthDate = (System.DateTime)value;
                        break;
                    case InternetSalesLockedMonthDatesBOFieldNames.islmd_IsLocked:
                        ((InternetSalesLockedMonthDatesBO)component).islmd_IsLocked = (System.Boolean)value;
                        break;
                    case InternetSalesLockedMonthDatesBOFieldNames.islmd_CreatedAt:
                        ((InternetSalesLockedMonthDatesBO)component).islmd_CreatedAt = (System.DateTime)value;
                        break;
                    case InternetSalesLockedMonthDatesBOFieldNames.islmd_CreatedBy_us_PK:
                        ((InternetSalesLockedMonthDatesBO)component).islmd_CreatedBy_us_PK = (System.Int32)value;
                        break;
                    case InternetSalesLockedMonthDatesBOFieldNames.islmd_ModifiedAt:
                        ((InternetSalesLockedMonthDatesBO)component).islmd_ModifiedAt = (System.DateTime)value;
                        break;
                    case InternetSalesLockedMonthDatesBOFieldNames.islmd_ModifiedBy_us_PK:
                        ((InternetSalesLockedMonthDatesBO)component).islmd_ModifiedBy_us_PK = (System.Int32)value;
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
