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
    partial class SalesCompensationDetailsViewBO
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

            this.CheckRulesOnCurrentRow += new CheckRulesOnCurrentRowEventHandler(SalesCompensationDetailsViewBO_CheckRulesOnCurrentRow);
            this.SetDefaultValues += new SetDefaultValuesEventHandler(SalesCompensationDetailsViewBO_SetDefaultValues);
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
                return "[sc_PK],[sc_sp_PK],[sc_sp_loc_PK],[sc_sp_DisplayName],[sc_sp_EmployeeNumber],[sc_PayrollDate],[scd_PK],[scd_DealNumber],[scd_CustomerName],[scd_Commission_NewVehicleAmount],[scd_Commission_UsedVehicleAmount],[scd_Commission_ChristmasClubAmount],[scd_SpiffAmount],[scd_spif_PK],[scd_ARAmount],[scd_MonthEndSpiffAmount],[scd_StockNumber],[scd_IsSpiffAmountApplyToPayrollDraw],[scd_Commission_SalesAmount],[scd_Commission_SalesGrossAmount]";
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
                return "SalesCompensationDetailsView";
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
new DataColumn("sc_PK", typeof(System.Int32)),
new DataColumn("sc_sp_PK", typeof(System.Int32)),
new DataColumn("sc_sp_loc_PK", typeof(System.Int32)),
new DataColumn("sc_sp_DisplayName", typeof(System.String)),
new DataColumn("sc_sp_EmployeeNumber", typeof(System.String)),
new DataColumn("sc_PayrollDate", typeof(System.DateTime)),
new DataColumn("scd_PK", typeof(System.Int32)),
new DataColumn("scd_DealNumber", typeof(System.String)),
new DataColumn("scd_CustomerName", typeof(System.String)),
new DataColumn("scd_Commission_NewVehicleAmount", typeof(System.Decimal)),
new DataColumn("scd_Commission_UsedVehicleAmount", typeof(System.Decimal)),
new DataColumn("scd_Commission_ChristmasClubAmount", typeof(System.Decimal)),
new DataColumn("scd_SpiffAmount", typeof(System.Decimal)),
new DataColumn("scd_spif_PK", typeof(System.Int32)),
new DataColumn("scd_ARAmount", typeof(System.Decimal)),
new DataColumn("scd_MonthEndSpiffAmount", typeof(System.Decimal)),
new DataColumn("scd_StockNumber", typeof(System.String)),
new DataColumn("scd_IsSpiffAmountApplyToPayrollDraw", typeof(System.Boolean)),
new DataColumn("scd_Commission_SalesAmount", typeof(System.Decimal)),
new DataColumn("scd_Commission_SalesGrossAmount", typeof(System.Decimal))};
        }

        /// <summary>
        /// Adds a broken rule to the business object's collection
        /// </summary>
        protected void AddBrokenRule(SalesCompensationDetailsViewBOFieldNames Field, string ErrorMessage)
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
        protected void AddBrokenRuleByKey(SalesCompensationDetailsViewBOFieldNames Field, string ErrorMessageKey)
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
        /// sc_PK
        /// </summary>
        [Browsable(false),
         BusinessFieldDisplayInEditor(),
         Description("sc_PK"),
         DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
        public System.Int32 sc_PK
        {
            get
            {
                return (System.Int32)this.CurrentRow["sc_PK"];
            }
            set
            {
                this.CurrentRow["sc_PK"] = value;
            }
        }

        /// <summary>
        /// sc_sp_PK
        /// </summary>
        [Browsable(false),
         BusinessFieldDisplayInEditor(),
         Description("sc_sp_PK"),
         DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
        public System.Int32 sc_sp_PK
        {
            get
            {
                return (System.Int32)this.CurrentRow["sc_sp_PK"];
            }
            set
            {
                this.CurrentRow["sc_sp_PK"] = value;
            }
        }

        /// <summary>
        /// sc_sp_loc_PK
        /// </summary>
        [Browsable(false),
         BusinessFieldDisplayInEditor(),
         Description("sc_sp_loc_PK"),
         DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
        public System.Int32 sc_sp_loc_PK
        {
            get
            {
                return (System.Int32)this.CurrentRow["sc_sp_loc_PK"];
            }
            set
            {
                this.CurrentRow["sc_sp_loc_PK"] = value;
            }
        }

        /// <summary>
        /// sc_sp_DisplayName
        /// </summary>
        [Browsable(false),
         BusinessFieldDisplayInEditor(),
         Description("sc_sp_DisplayName"),
         DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
        public System.String sc_sp_DisplayName
        {
            get
            {
                return (System.String)this.CurrentRow["sc_sp_DisplayName"];
            }
            set
            {
                this.CurrentRow["sc_sp_DisplayName"] = value;
            }
        }

        /// <summary>
        /// sc_sp_EmployeeNumber
        /// </summary>
        [Browsable(false),
         BusinessFieldDisplayInEditor(),
         Description("sc_sp_EmployeeNumber"),
         DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
        public System.String sc_sp_EmployeeNumber
        {
            get
            {
                return (System.String)this.CurrentRow["sc_sp_EmployeeNumber"];
            }
            set
            {
                this.CurrentRow["sc_sp_EmployeeNumber"] = value;
            }
        }

        /// <summary>
        /// sc_PayrollDate
        /// </summary>
        [Browsable(false),
         BusinessFieldDisplayInEditor(),
         Description("sc_PayrollDate"),
         DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
        public System.DateTime sc_PayrollDate
        {
            get
            {
                return (System.DateTime)this.CurrentRow["sc_PayrollDate"];
            }
            set
            {
                this.CurrentRow["sc_PayrollDate"] = value;
            }
        }

        /// <summary>
        /// scd_PK
        /// </summary>
        [Browsable(false),
         BusinessFieldDisplayInEditor(),
         Description("scd_PK"),
         DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
        public System.Int32 scd_PK
        {
            get
            {
                return (System.Int32)this.CurrentRow["scd_PK"];
            }
            set
            {
                this.CurrentRow["scd_PK"] = value;
            }
        }

        /// <summary>
        /// scd_DealNumber
        /// </summary>
        [Browsable(false),
         BusinessFieldDisplayInEditor(),
         Description("scd_DealNumber"),
         DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
        public System.String scd_DealNumber
        {
            get
            {
                return (System.String)this.CurrentRow["scd_DealNumber"];
            }
            set
            {
                this.CurrentRow["scd_DealNumber"] = value;
            }
        }

        /// <summary>
        /// scd_CustomerName
        /// </summary>
        [Browsable(false),
         BusinessFieldDisplayInEditor(),
         Description("scd_CustomerName"),
         DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
        public System.String scd_CustomerName
        {
            get
            {
                return (System.String)this.CurrentRow["scd_CustomerName"];
            }
            set
            {
                this.CurrentRow["scd_CustomerName"] = value;
            }
        }

        /// <summary>
        /// scd_Commission_NewVehicleAmount
        /// </summary>
        [Browsable(false),
         BusinessFieldDisplayInEditor(),
         Description("scd_Commission_NewVehicleAmount"),
         DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
        public System.Decimal scd_Commission_NewVehicleAmount
        {
            get
            {
                return (System.Decimal)this.CurrentRow["scd_Commission_NewVehicleAmount"];
            }
            set
            {
                this.CurrentRow["scd_Commission_NewVehicleAmount"] = value;
            }
        }

        /// <summary>
        /// scd_Commission_UsedVehicleAmount
        /// </summary>
        [Browsable(false),
         BusinessFieldDisplayInEditor(),
         Description("scd_Commission_UsedVehicleAmount"),
         DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
        public System.Decimal scd_Commission_UsedVehicleAmount
        {
            get
            {
                return (System.Decimal)this.CurrentRow["scd_Commission_UsedVehicleAmount"];
            }
            set
            {
                this.CurrentRow["scd_Commission_UsedVehicleAmount"] = value;
            }
        }

        /// <summary>
        /// scd_Commission_ChristmasClubAmount
        /// </summary>
        [Browsable(false),
         BusinessFieldDisplayInEditor(),
         Description("scd_Commission_ChristmasClubAmount"),
         DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
        public System.Decimal scd_Commission_ChristmasClubAmount
        {
            get
            {
                return (System.Decimal)this.CurrentRow["scd_Commission_ChristmasClubAmount"];
            }
            set
            {
                this.CurrentRow["scd_Commission_ChristmasClubAmount"] = value;
            }
        }

        /// <summary>
        /// scd_SpiffAmount
        /// </summary>
        [Browsable(false),
         BusinessFieldDisplayInEditor(),
         Description("scd_SpiffAmount"),
         DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
        public System.Decimal scd_SpiffAmount
        {
            get
            {
                return (System.Decimal)this.CurrentRow["scd_SpiffAmount"];
            }
            set
            {
                this.CurrentRow["scd_SpiffAmount"] = value;
            }
        }

        /// <summary>
        /// scd_spif_PK
        /// </summary>
        [Browsable(false),
         BusinessFieldDisplayInEditor(),
         Description("scd_spif_PK"),
         DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
        public System.Int32 scd_spif_PK
        {
            get
            {
                return (System.Int32)this.CurrentRow["scd_spif_PK"];
            }
            set
            {
                this.CurrentRow["scd_spif_PK"] = value;
            }
        }

        /// <summary>
        /// scd_ARAmount
        /// </summary>
        [Browsable(false),
         BusinessFieldDisplayInEditor(),
         Description("scd_ARAmount"),
         DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
        public System.Decimal scd_ARAmount
        {
            get
            {
                return (System.Decimal)this.CurrentRow["scd_ARAmount"];
            }
            set
            {
                this.CurrentRow["scd_ARAmount"] = value;
            }
        }

        /// <summary>
        /// scd_MonthEndSpiffAmount
        /// </summary>
        [Browsable(false),
         BusinessFieldDisplayInEditor(),
         Description("scd_MonthEndSpiffAmount"),
         DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
        public System.Decimal scd_MonthEndSpiffAmount
        {
            get
            {
                return (System.Decimal)this.CurrentRow["scd_MonthEndSpiffAmount"];
            }
            set
            {
                this.CurrentRow["scd_MonthEndSpiffAmount"] = value;
            }
        }

        /// <summary>
        /// scd_StockNumber
        /// </summary>
        [Browsable(false),
         BusinessFieldDisplayInEditor(),
         Description("scd_StockNumber"),
         DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
        public System.String scd_StockNumber
        {
            get
            {
                object loValue;
                loValue = this.CurrentRow["scd_StockNumber"];
                if (loValue == DBNull.Value)
                {
                    return string.Empty;
                }
                else
                {
                    return (System.String)loValue;
                }
            }
            set
            {
                if (value != string.Empty)
                {
                    this.CurrentRow["scd_StockNumber"] = value;
                }
                else
                {
                    this.CurrentRow["scd_StockNumber"] = DBNull.Value;
                }
            }
        }

        /// <summary>
        /// scd_IsSpiffAmountApplyToPayrollDraw
        /// </summary>
        [Browsable(false),
         BusinessFieldDisplayInEditor(),
         Description("scd_IsSpiffAmountApplyToPayrollDraw"),
         DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
        public System.Boolean scd_IsSpiffAmountApplyToPayrollDraw
        {
            get
            {
                return (System.Boolean)this.CurrentRow["scd_IsSpiffAmountApplyToPayrollDraw"];
            }
            set
            {
                this.CurrentRow["scd_IsSpiffAmountApplyToPayrollDraw"] = value;
            }
        }

        /// <summary>
        /// scd_Commission_SalesAmount
        /// </summary>
        [Browsable(false),
         BusinessFieldDisplayInEditor(),
         Description("scd_Commission_SalesAmount"),
         DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
        public System.Decimal scd_Commission_SalesAmount
        {
            get
            {
                return (System.Decimal)this.CurrentRow["scd_Commission_SalesAmount"];
            }
            set
            {
                this.CurrentRow["scd_Commission_SalesAmount"] = value;
            }
        }

        /// <summary>
        /// scd_Commission_SalesGrossAmount
        /// </summary>
        [Browsable(false),
         BusinessFieldDisplayInEditor(),
         Description("scd_Commission_SalesGrossAmount"),
         DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
        public System.Decimal scd_Commission_SalesGrossAmount
        {
            get
            {
                return (System.Decimal)this.CurrentRow["scd_Commission_SalesGrossAmount"];
            }
            set
            {
                this.CurrentRow["scd_Commission_SalesGrossAmount"] = value;
            }
        }

        #endregion

        #region Field Property Events

        #endregion

        #region Nested Types & Field Security

        /// <summary>
        /// Contains all of the field names that belong to the business object.
        /// </summary>
        public enum SalesCompensationDetailsViewBOFieldNames
        {
            sc_PK,
            sc_sp_PK,
            sc_sp_loc_PK,
            sc_sp_DisplayName,
            sc_sp_EmployeeNumber,
            sc_PayrollDate,
            scd_PK,
            scd_DealNumber,
            scd_CustomerName,
            scd_Commission_NewVehicleAmount,
            scd_Commission_UsedVehicleAmount,
            scd_Commission_ChristmasClubAmount,
            scd_SpiffAmount,
            scd_spif_PK,
            scd_ARAmount,
            scd_MonthEndSpiffAmount,
            scd_StockNumber,
            scd_IsSpiffAmountApplyToPayrollDraw,
            scd_Commission_SalesAmount,
            scd_Commission_SalesGrossAmount,
            CUSTOM_FIELD
        }

        /// <summary>
        /// Gets the System.Type of the enumeration that contains the field names for the business object.
        /// </summary>
        public override System.Type GetFieldEnumType()
        {
            return typeof(SalesCompensationDetailsViewBOFieldNames);
        }

        /// <summary>
        /// Creates a new CheckFieldSecurityEventArgs object that can be used with this business object type.
        /// </summary>
        protected override CheckFieldSecurityEventArgsBase CreateNewFieldSecurityEventArgs(System.Enum Field, string CustomField, string PermissionKey, PermissionInfo Perm)
        {
            return new CheckFieldSecurityEventArgs<SalesCompensationDetailsViewBOFieldNames>(Field, CustomField, PermissionKey, Perm);
        }

        /// <summary>
        /// Describes a method that will handle the CheckFieldScurity event.
        /// </summary>
        public delegate void CheckFieldSecurityEventHandler(object sender, CheckFieldSecurityEventArgs<SalesCompensationDetailsViewBOFieldNames> e);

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
                this.CheckFieldSecurity(this, (CheckFieldSecurityEventArgs<SalesCompensationDetailsViewBOFieldNames>)e);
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
        /// Initializes the static members of the SalesCompensationDetailsViewBO class.
        /// </summary>
        static SalesCompensationDetailsViewBO()
        {
            //-- Create the new shared dictionary and populate it with an 
            //   instance of each property descriptor
            _PropertyDescriptors = new PropertyDescriptorDictionary(25);
            _PropertyDescriptors.Add("sc_PK", new FieldDescriptor(SalesCompensationDetailsViewBOFieldNames.sc_PK, typeof(System.Int32)));
            _PropertyDescriptors.Add("sc_sp_PK", new FieldDescriptor(SalesCompensationDetailsViewBOFieldNames.sc_sp_PK, typeof(System.Int32)));
            _PropertyDescriptors.Add("sc_sp_loc_PK", new FieldDescriptor(SalesCompensationDetailsViewBOFieldNames.sc_sp_loc_PK, typeof(System.Int32)));
            _PropertyDescriptors.Add("sc_sp_DisplayName", new FieldDescriptor(SalesCompensationDetailsViewBOFieldNames.sc_sp_DisplayName, typeof(System.String)));
            _PropertyDescriptors.Add("sc_sp_EmployeeNumber", new FieldDescriptor(SalesCompensationDetailsViewBOFieldNames.sc_sp_EmployeeNumber, typeof(System.String)));
            _PropertyDescriptors.Add("sc_PayrollDate", new FieldDescriptor(SalesCompensationDetailsViewBOFieldNames.sc_PayrollDate, typeof(System.DateTime)));
            _PropertyDescriptors.Add("scd_PK", new FieldDescriptor(SalesCompensationDetailsViewBOFieldNames.scd_PK, typeof(System.Int32)));
            _PropertyDescriptors.Add("scd_DealNumber", new FieldDescriptor(SalesCompensationDetailsViewBOFieldNames.scd_DealNumber, typeof(System.String)));
            _PropertyDescriptors.Add("scd_CustomerName", new FieldDescriptor(SalesCompensationDetailsViewBOFieldNames.scd_CustomerName, typeof(System.String)));
            _PropertyDescriptors.Add("scd_Commission_NewVehicleAmount", new FieldDescriptor(SalesCompensationDetailsViewBOFieldNames.scd_Commission_NewVehicleAmount, typeof(System.Decimal)));
            _PropertyDescriptors.Add("scd_Commission_UsedVehicleAmount", new FieldDescriptor(SalesCompensationDetailsViewBOFieldNames.scd_Commission_UsedVehicleAmount, typeof(System.Decimal)));
            _PropertyDescriptors.Add("scd_Commission_ChristmasClubAmount", new FieldDescriptor(SalesCompensationDetailsViewBOFieldNames.scd_Commission_ChristmasClubAmount, typeof(System.Decimal)));
            _PropertyDescriptors.Add("scd_SpiffAmount", new FieldDescriptor(SalesCompensationDetailsViewBOFieldNames.scd_SpiffAmount, typeof(System.Decimal)));
            _PropertyDescriptors.Add("scd_spif_PK", new FieldDescriptor(SalesCompensationDetailsViewBOFieldNames.scd_spif_PK, typeof(System.Int32)));
            _PropertyDescriptors.Add("scd_ARAmount", new FieldDescriptor(SalesCompensationDetailsViewBOFieldNames.scd_ARAmount, typeof(System.Decimal)));
            _PropertyDescriptors.Add("scd_MonthEndSpiffAmount", new FieldDescriptor(SalesCompensationDetailsViewBOFieldNames.scd_MonthEndSpiffAmount, typeof(System.Decimal)));
            _PropertyDescriptors.Add("scd_StockNumber", new FieldDescriptor(SalesCompensationDetailsViewBOFieldNames.scd_StockNumber, typeof(System.String)));
            _PropertyDescriptors.Add("scd_IsSpiffAmountApplyToPayrollDraw", new FieldDescriptor(SalesCompensationDetailsViewBOFieldNames.scd_IsSpiffAmountApplyToPayrollDraw, typeof(System.Boolean)));
            _PropertyDescriptors.Add("scd_Commission_SalesAmount", new FieldDescriptor(SalesCompensationDetailsViewBOFieldNames.scd_Commission_SalesAmount, typeof(System.Decimal)));
            _PropertyDescriptors.Add("scd_Commission_SalesGrossAmount", new FieldDescriptor(SalesCompensationDetailsViewBOFieldNames.scd_Commission_SalesGrossAmount, typeof(System.Decimal)));

            _AllFieldsList = new List<string>(20);
            _AllFieldsList.Add("sc_PK");
            _AllFieldsList.Add("sc_sp_PK");
            _AllFieldsList.Add("sc_sp_loc_PK");
            _AllFieldsList.Add("sc_sp_DisplayName");
            _AllFieldsList.Add("sc_sp_EmployeeNumber");
            _AllFieldsList.Add("sc_PayrollDate");
            _AllFieldsList.Add("scd_PK");
            _AllFieldsList.Add("scd_DealNumber");
            _AllFieldsList.Add("scd_CustomerName");
            _AllFieldsList.Add("scd_Commission_NewVehicleAmount");
            _AllFieldsList.Add("scd_Commission_UsedVehicleAmount");
            _AllFieldsList.Add("scd_Commission_ChristmasClubAmount");
            _AllFieldsList.Add("scd_SpiffAmount");
            _AllFieldsList.Add("scd_spif_PK");
            _AllFieldsList.Add("scd_ARAmount");
            _AllFieldsList.Add("scd_MonthEndSpiffAmount");
            _AllFieldsList.Add("scd_StockNumber");
            _AllFieldsList.Add("scd_IsSpiffAmountApplyToPayrollDraw");
            _AllFieldsList.Add("scd_Commission_SalesAmount");
            _AllFieldsList.Add("scd_Commission_SalesGrossAmount");

            _FieldDbTypes = new Dictionary<string, DbType>(20);
            _FieldDbTypes.Add("sc_PK", DbType.Int32);
            _FieldDbTypes.Add("sc_sp_PK", DbType.Int32);
            _FieldDbTypes.Add("sc_sp_loc_PK", DbType.Int32);
            _FieldDbTypes.Add("sc_sp_DisplayName", DbType.String);
            _FieldDbTypes.Add("sc_sp_EmployeeNumber", DbType.String);
            _FieldDbTypes.Add("sc_PayrollDate", DbType.DateTime);
            _FieldDbTypes.Add("scd_PK", DbType.Int32);
            _FieldDbTypes.Add("scd_DealNumber", DbType.String);
            _FieldDbTypes.Add("scd_CustomerName", DbType.String);
            _FieldDbTypes.Add("scd_Commission_NewVehicleAmount", DbType.Currency);
            _FieldDbTypes.Add("scd_Commission_UsedVehicleAmount", DbType.Currency);
            _FieldDbTypes.Add("scd_Commission_ChristmasClubAmount", DbType.Currency);
            _FieldDbTypes.Add("scd_SpiffAmount", DbType.Currency);
            _FieldDbTypes.Add("scd_spif_PK", DbType.Int32);
            _FieldDbTypes.Add("scd_ARAmount", DbType.Currency);
            _FieldDbTypes.Add("scd_MonthEndSpiffAmount", DbType.Currency);
            _FieldDbTypes.Add("scd_StockNumber", DbType.String);
            _FieldDbTypes.Add("scd_IsSpiffAmountApplyToPayrollDraw", DbType.Boolean);
            _FieldDbTypes.Add("scd_Commission_SalesAmount", DbType.Currency);
            _FieldDbTypes.Add("scd_Commission_SalesGrossAmount", DbType.Currency);

            _FieldEnums = new BusinessLayerFieldEnumDictionary(21);
            _FieldEnums.Add("sc_PK", SalesCompensationDetailsViewBOFieldNames.sc_PK);
            _FieldEnums.Add("sc_sp_PK", SalesCompensationDetailsViewBOFieldNames.sc_sp_PK);
            _FieldEnums.Add("sc_sp_loc_PK", SalesCompensationDetailsViewBOFieldNames.sc_sp_loc_PK);
            _FieldEnums.Add("sc_sp_DisplayName", SalesCompensationDetailsViewBOFieldNames.sc_sp_DisplayName);
            _FieldEnums.Add("sc_sp_EmployeeNumber", SalesCompensationDetailsViewBOFieldNames.sc_sp_EmployeeNumber);
            _FieldEnums.Add("sc_PayrollDate", SalesCompensationDetailsViewBOFieldNames.sc_PayrollDate);
            _FieldEnums.Add("scd_PK", SalesCompensationDetailsViewBOFieldNames.scd_PK);
            _FieldEnums.Add("scd_DealNumber", SalesCompensationDetailsViewBOFieldNames.scd_DealNumber);
            _FieldEnums.Add("scd_CustomerName", SalesCompensationDetailsViewBOFieldNames.scd_CustomerName);
            _FieldEnums.Add("scd_Commission_NewVehicleAmount", SalesCompensationDetailsViewBOFieldNames.scd_Commission_NewVehicleAmount);
            _FieldEnums.Add("scd_Commission_UsedVehicleAmount", SalesCompensationDetailsViewBOFieldNames.scd_Commission_UsedVehicleAmount);
            _FieldEnums.Add("scd_Commission_ChristmasClubAmount", SalesCompensationDetailsViewBOFieldNames.scd_Commission_ChristmasClubAmount);
            _FieldEnums.Add("scd_SpiffAmount", SalesCompensationDetailsViewBOFieldNames.scd_SpiffAmount);
            _FieldEnums.Add("scd_spif_PK", SalesCompensationDetailsViewBOFieldNames.scd_spif_PK);
            _FieldEnums.Add("scd_ARAmount", SalesCompensationDetailsViewBOFieldNames.scd_ARAmount);
            _FieldEnums.Add("scd_MonthEndSpiffAmount", SalesCompensationDetailsViewBOFieldNames.scd_MonthEndSpiffAmount);
            _FieldEnums.Add("scd_StockNumber", SalesCompensationDetailsViewBOFieldNames.scd_StockNumber);
            _FieldEnums.Add("scd_IsSpiffAmountApplyToPayrollDraw", SalesCompensationDetailsViewBOFieldNames.scd_IsSpiffAmountApplyToPayrollDraw);
            _FieldEnums.Add("scd_Commission_SalesAmount", SalesCompensationDetailsViewBOFieldNames.scd_Commission_SalesAmount);
            _FieldEnums.Add("scd_Commission_SalesGrossAmount", SalesCompensationDetailsViewBOFieldNames.scd_Commission_SalesGrossAmount);
            _FieldEnums.Add("CUSTOM_FIELD", SalesCompensationDetailsViewBOFieldNames.CUSTOM_FIELD);

            _FieldLengths = new Dictionary<string, int>(20);
            _FieldLengths.Add("sc_PK", 0);
            _FieldLengths.Add("sc_sp_PK", 0);
            _FieldLengths.Add("sc_sp_loc_PK", 0);
            _FieldLengths.Add("sc_sp_DisplayName", 102);
            _FieldLengths.Add("sc_sp_EmployeeNumber", 50);
            _FieldLengths.Add("sc_PayrollDate", 0);
            _FieldLengths.Add("scd_PK", 0);
            _FieldLengths.Add("scd_DealNumber", 50);
            _FieldLengths.Add("scd_CustomerName", 1000);
            _FieldLengths.Add("scd_Commission_NewVehicleAmount", 0);
            _FieldLengths.Add("scd_Commission_UsedVehicleAmount", 0);
            _FieldLengths.Add("scd_Commission_ChristmasClubAmount", 0);
            _FieldLengths.Add("scd_SpiffAmount", 0);
            _FieldLengths.Add("scd_spif_PK", 0);
            _FieldLengths.Add("scd_ARAmount", 0);
            _FieldLengths.Add("scd_MonthEndSpiffAmount", 0);
            _FieldLengths.Add("scd_StockNumber", 1000);
            _FieldLengths.Add("scd_IsSpiffAmountApplyToPayrollDraw", 0);
            _FieldLengths.Add("scd_Commission_SalesAmount", 0);
            _FieldLengths.Add("scd_Commission_SalesGrossAmount", 0);

            _FieldNativeDbTypes = new Dictionary<string, int>(20);
            _FieldNativeDbTypes.Add("sc_PK", (int)System.Data.SqlDbType.Int);
            _FieldNativeDbTypes.Add("sc_sp_PK", (int)System.Data.SqlDbType.Int);
            _FieldNativeDbTypes.Add("sc_sp_loc_PK", (int)System.Data.SqlDbType.Int);
            _FieldNativeDbTypes.Add("sc_sp_DisplayName", (int)System.Data.SqlDbType.NVarChar);
            _FieldNativeDbTypes.Add("sc_sp_EmployeeNumber", (int)System.Data.SqlDbType.NVarChar);
            _FieldNativeDbTypes.Add("sc_PayrollDate", (int)System.Data.SqlDbType.DateTime);
            _FieldNativeDbTypes.Add("scd_PK", (int)System.Data.SqlDbType.Int);
            _FieldNativeDbTypes.Add("scd_DealNumber", (int)System.Data.SqlDbType.NVarChar);
            _FieldNativeDbTypes.Add("scd_CustomerName", (int)System.Data.SqlDbType.NVarChar);
            _FieldNativeDbTypes.Add("scd_Commission_NewVehicleAmount", (int)System.Data.SqlDbType.Money);
            _FieldNativeDbTypes.Add("scd_Commission_UsedVehicleAmount", (int)System.Data.SqlDbType.Money);
            _FieldNativeDbTypes.Add("scd_Commission_ChristmasClubAmount", (int)System.Data.SqlDbType.Money);
            _FieldNativeDbTypes.Add("scd_SpiffAmount", (int)System.Data.SqlDbType.Money);
            _FieldNativeDbTypes.Add("scd_spif_PK", (int)System.Data.SqlDbType.Int);
            _FieldNativeDbTypes.Add("scd_ARAmount", (int)System.Data.SqlDbType.Money);
            _FieldNativeDbTypes.Add("scd_MonthEndSpiffAmount", (int)System.Data.SqlDbType.Money);
            _FieldNativeDbTypes.Add("scd_StockNumber", (int)System.Data.SqlDbType.NVarChar);
            _FieldNativeDbTypes.Add("scd_IsSpiffAmountApplyToPayrollDraw", (int)System.Data.SqlDbType.Bit);
            _FieldNativeDbTypes.Add("scd_Commission_SalesAmount", (int)System.Data.SqlDbType.Money);
            _FieldNativeDbTypes.Add("scd_Commission_SalesGrossAmount", (int)System.Data.SqlDbType.Money);

            _FieldPermissionKeys = new Dictionary<string, string>(20);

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
        /// A PropertyDescriptor class used to Get and Set the value of fields within the SalesCompensationDetailsViewBO business object.
        /// </summary>
        private class FieldDescriptor :
        MicroFour.StrataFrame.Business.FieldPropertyDescriptor<SalesCompensationDetailsViewBOFieldNames>
        {
            public FieldDescriptor(SalesCompensationDetailsViewBOFieldNames field, Type fieldType) :
                base(field, fieldType) { }
            private static Type _ComponentType = typeof(SalesCompensationDetailsViewBO);
            public override object GetValue(object component)
            {
                switch (this.Field)
                {
                    case SalesCompensationDetailsViewBOFieldNames.sc_PK:
                        return ((SalesCompensationDetailsViewBO)component).sc_PK;
                    case SalesCompensationDetailsViewBOFieldNames.sc_sp_PK:
                        return ((SalesCompensationDetailsViewBO)component).sc_sp_PK;
                    case SalesCompensationDetailsViewBOFieldNames.sc_sp_loc_PK:
                        return ((SalesCompensationDetailsViewBO)component).sc_sp_loc_PK;
                    case SalesCompensationDetailsViewBOFieldNames.sc_sp_DisplayName:
                        return ((SalesCompensationDetailsViewBO)component).sc_sp_DisplayName;
                    case SalesCompensationDetailsViewBOFieldNames.sc_sp_EmployeeNumber:
                        return ((SalesCompensationDetailsViewBO)component).sc_sp_EmployeeNumber;
                    case SalesCompensationDetailsViewBOFieldNames.sc_PayrollDate:
                        return ((SalesCompensationDetailsViewBO)component).sc_PayrollDate;
                    case SalesCompensationDetailsViewBOFieldNames.scd_PK:
                        return ((SalesCompensationDetailsViewBO)component).scd_PK;
                    case SalesCompensationDetailsViewBOFieldNames.scd_DealNumber:
                        return ((SalesCompensationDetailsViewBO)component).scd_DealNumber;
                    case SalesCompensationDetailsViewBOFieldNames.scd_CustomerName:
                        return ((SalesCompensationDetailsViewBO)component).scd_CustomerName;
                    case SalesCompensationDetailsViewBOFieldNames.scd_Commission_NewVehicleAmount:
                        return ((SalesCompensationDetailsViewBO)component).scd_Commission_NewVehicleAmount;
                    case SalesCompensationDetailsViewBOFieldNames.scd_Commission_UsedVehicleAmount:
                        return ((SalesCompensationDetailsViewBO)component).scd_Commission_UsedVehicleAmount;
                    case SalesCompensationDetailsViewBOFieldNames.scd_Commission_ChristmasClubAmount:
                        return ((SalesCompensationDetailsViewBO)component).scd_Commission_ChristmasClubAmount;
                    case SalesCompensationDetailsViewBOFieldNames.scd_SpiffAmount:
                        return ((SalesCompensationDetailsViewBO)component).scd_SpiffAmount;
                    case SalesCompensationDetailsViewBOFieldNames.scd_spif_PK:
                        return ((SalesCompensationDetailsViewBO)component).scd_spif_PK;
                    case SalesCompensationDetailsViewBOFieldNames.scd_ARAmount:
                        return ((SalesCompensationDetailsViewBO)component).scd_ARAmount;
                    case SalesCompensationDetailsViewBOFieldNames.scd_MonthEndSpiffAmount:
                        return ((SalesCompensationDetailsViewBO)component).scd_MonthEndSpiffAmount;
                    case SalesCompensationDetailsViewBOFieldNames.scd_StockNumber:
                        return ((SalesCompensationDetailsViewBO)component).scd_StockNumber;
                    case SalesCompensationDetailsViewBOFieldNames.scd_IsSpiffAmountApplyToPayrollDraw:
                        return ((SalesCompensationDetailsViewBO)component).scd_IsSpiffAmountApplyToPayrollDraw;
                    case SalesCompensationDetailsViewBOFieldNames.scd_Commission_SalesAmount:
                        return ((SalesCompensationDetailsViewBO)component).scd_Commission_SalesAmount;
                    case SalesCompensationDetailsViewBOFieldNames.scd_Commission_SalesGrossAmount:
                        return ((SalesCompensationDetailsViewBO)component).scd_Commission_SalesGrossAmount;
                    default:
                        throw new BusinessLayerException("Field not supported.");
                }
            }
            public override void SetValue(object component, object value)
            {
                switch (this.Field)
                {
                    case SalesCompensationDetailsViewBOFieldNames.sc_PK:
                        ((SalesCompensationDetailsViewBO)component).sc_PK = (System.Int32)value;
                        break;
                    case SalesCompensationDetailsViewBOFieldNames.sc_sp_PK:
                        ((SalesCompensationDetailsViewBO)component).sc_sp_PK = (System.Int32)value;
                        break;
                    case SalesCompensationDetailsViewBOFieldNames.sc_sp_loc_PK:
                        ((SalesCompensationDetailsViewBO)component).sc_sp_loc_PK = (System.Int32)value;
                        break;
                    case SalesCompensationDetailsViewBOFieldNames.sc_sp_DisplayName:
                        ((SalesCompensationDetailsViewBO)component).sc_sp_DisplayName = (System.String)value;
                        break;
                    case SalesCompensationDetailsViewBOFieldNames.sc_sp_EmployeeNumber:
                        ((SalesCompensationDetailsViewBO)component).sc_sp_EmployeeNumber = (System.String)value;
                        break;
                    case SalesCompensationDetailsViewBOFieldNames.sc_PayrollDate:
                        ((SalesCompensationDetailsViewBO)component).sc_PayrollDate = (System.DateTime)value;
                        break;
                    case SalesCompensationDetailsViewBOFieldNames.scd_PK:
                        ((SalesCompensationDetailsViewBO)component).scd_PK = (System.Int32)value;
                        break;
                    case SalesCompensationDetailsViewBOFieldNames.scd_DealNumber:
                        ((SalesCompensationDetailsViewBO)component).scd_DealNumber = (System.String)value;
                        break;
                    case SalesCompensationDetailsViewBOFieldNames.scd_CustomerName:
                        ((SalesCompensationDetailsViewBO)component).scd_CustomerName = (System.String)value;
                        break;
                    case SalesCompensationDetailsViewBOFieldNames.scd_Commission_NewVehicleAmount:
                        ((SalesCompensationDetailsViewBO)component).scd_Commission_NewVehicleAmount = (System.Decimal)value;
                        break;
                    case SalesCompensationDetailsViewBOFieldNames.scd_Commission_UsedVehicleAmount:
                        ((SalesCompensationDetailsViewBO)component).scd_Commission_UsedVehicleAmount = (System.Decimal)value;
                        break;
                    case SalesCompensationDetailsViewBOFieldNames.scd_Commission_ChristmasClubAmount:
                        ((SalesCompensationDetailsViewBO)component).scd_Commission_ChristmasClubAmount = (System.Decimal)value;
                        break;
                    case SalesCompensationDetailsViewBOFieldNames.scd_SpiffAmount:
                        ((SalesCompensationDetailsViewBO)component).scd_SpiffAmount = (System.Decimal)value;
                        break;
                    case SalesCompensationDetailsViewBOFieldNames.scd_spif_PK:
                        ((SalesCompensationDetailsViewBO)component).scd_spif_PK = (System.Int32)value;
                        break;
                    case SalesCompensationDetailsViewBOFieldNames.scd_ARAmount:
                        ((SalesCompensationDetailsViewBO)component).scd_ARAmount = (System.Decimal)value;
                        break;
                    case SalesCompensationDetailsViewBOFieldNames.scd_MonthEndSpiffAmount:
                        ((SalesCompensationDetailsViewBO)component).scd_MonthEndSpiffAmount = (System.Decimal)value;
                        break;
                    case SalesCompensationDetailsViewBOFieldNames.scd_StockNumber:
                        ((SalesCompensationDetailsViewBO)component).scd_StockNumber = (System.String)value;
                        break;
                    case SalesCompensationDetailsViewBOFieldNames.scd_IsSpiffAmountApplyToPayrollDraw:
                        ((SalesCompensationDetailsViewBO)component).scd_IsSpiffAmountApplyToPayrollDraw = (System.Boolean)value;
                        break;
                    case SalesCompensationDetailsViewBOFieldNames.scd_Commission_SalesAmount:
                        ((SalesCompensationDetailsViewBO)component).scd_Commission_SalesAmount = (System.Decimal)value;
                        break;
                    case SalesCompensationDetailsViewBOFieldNames.scd_Commission_SalesGrossAmount:
                        ((SalesCompensationDetailsViewBO)component).scd_Commission_SalesGrossAmount = (System.Decimal)value;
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
