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
    partial class InternetSalesDetailsViewBO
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

            this.CheckRulesOnCurrentRow += new CheckRulesOnCurrentRowEventHandler(InternetSalesDetailsViewBO_CheckRulesOnCurrentRow);
            this.SetDefaultValues += new SetDefaultValuesEventHandler(InternetSalesDetailsViewBO_SetDefaultValues);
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
                return "[isd_PK],[isd_is_PK],[isd_Date],[isd_CustomerFirstName],[isd_CustomerLastName],[isd_NewUsedVehicle_dtfv_PK],[isd_NewUsedVehicle_dtfv_Description],[isd_NewUsedVehicle_dtfv_IsNewVehicle],[isd_VehicleYear],[isd_VehicleStockNumber],[isd_VehicleMake],[isd_VehicleModel],[isd_VehicleTrade],[isd_SalesPerson],[isd_DealNumber],[isd_FrontEndAmount],[isd_BackEndAmount],[isd_RollsAmount],[isd_ADPSalesStatus_dtfv_PK],[isd_ADPSalesStatus_dtfv_Description],[isd_ApprovalStatus_dtfv_PK],[isd_ApprovalStatus_dtfv_Description],[isd_ApprovalStatus_dtfv_IsIncludedInSalesTotals],[isd_Notes],[isd_CreatedAt],[isd_CreatedBy_us_PK],[isd_CreatedBy_us_DisplayName],[isd_ModifiedAt],[isd_ModifiedBy_us_PK],[isd_ModifiedBy_us_DisplayName],[isd_GrossTotalAmount],[isd_is_loc_Description],[isd_FrontBackEndAmount],[isd_GrossCommissionAmount],[isd_NetCommissionAmount],[isd_Source],[isd_SourceType_dtfv_PK],[isd_SourceType_dtfv_Description]";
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
                return "InternetSalesDetailsView";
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
new DataColumn("isd_PK", typeof(System.Int32)),
new DataColumn("isd_is_PK", typeof(System.Int32)),
new DataColumn("isd_Date", typeof(System.DateTime)),
new DataColumn("isd_CustomerFirstName", typeof(System.String)),
new DataColumn("isd_CustomerLastName", typeof(System.String)),
new DataColumn("isd_NewUsedVehicle_dtfv_PK", typeof(System.Int32)),
new DataColumn("isd_NewUsedVehicle_dtfv_Description", typeof(System.String)),
new DataColumn("isd_NewUsedVehicle_dtfv_IsNewVehicle", typeof(System.Boolean)),
new DataColumn("isd_VehicleYear", typeof(System.String)),
new DataColumn("isd_VehicleStockNumber", typeof(System.String)),
new DataColumn("isd_VehicleMake", typeof(System.String)),
new DataColumn("isd_VehicleModel", typeof(System.String)),
new DataColumn("isd_VehicleTrade", typeof(System.String)),
new DataColumn("isd_SalesPerson", typeof(System.String)),
new DataColumn("isd_DealNumber", typeof(System.String)),
new DataColumn("isd_FrontEndAmount", typeof(System.Decimal)),
new DataColumn("isd_BackEndAmount", typeof(System.Decimal)),
new DataColumn("isd_RollsAmount", typeof(System.Decimal)),
new DataColumn("isd_ADPSalesStatus_dtfv_PK", typeof(System.Int32)),
new DataColumn("isd_ADPSalesStatus_dtfv_Description", typeof(System.String)),
new DataColumn("isd_ApprovalStatus_dtfv_PK", typeof(System.Int32)),
new DataColumn("isd_ApprovalStatus_dtfv_Description", typeof(System.String)),
new DataColumn("isd_ApprovalStatus_dtfv_IsIncludedInSalesTotals", typeof(System.Boolean)),
new DataColumn("isd_Notes", typeof(System.String)),
new DataColumn("isd_CreatedAt", typeof(System.DateTime)),
new DataColumn("isd_CreatedBy_us_PK", typeof(System.Int32)),
new DataColumn("isd_CreatedBy_us_DisplayName", typeof(System.String)),
new DataColumn("isd_ModifiedAt", typeof(System.DateTime)),
new DataColumn("isd_ModifiedBy_us_PK", typeof(System.Int32)),
new DataColumn("isd_ModifiedBy_us_DisplayName", typeof(System.String)),
new DataColumn("isd_GrossTotalAmount", typeof(System.Decimal)),
new DataColumn("isd_is_loc_Description", typeof(System.String)),
new DataColumn("isd_FrontBackEndAmount", typeof(System.Decimal)),
new DataColumn("isd_GrossCommissionAmount", typeof(System.Decimal)),
new DataColumn("isd_NetCommissionAmount", typeof(System.Decimal)),
new DataColumn("isd_Source", typeof(System.String)),
new DataColumn("isd_SourceType_dtfv_PK", typeof(System.Int32)),
new DataColumn("isd_SourceType_dtfv_Description", typeof(System.String))};
        }

        /// <summary>
        /// Adds a broken rule to the business object's collection
        /// </summary>
        protected void AddBrokenRule(InternetSalesDetailsViewBOFieldNames Field, string ErrorMessage)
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
        protected void AddBrokenRuleByKey(InternetSalesDetailsViewBOFieldNames Field, string ErrorMessageKey)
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
        /// isd_PK
        /// </summary>
        [Browsable(false),
         BusinessFieldDisplayInEditor(),
         Description("isd_PK"),
         DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
        public System.Int32 isd_PK
        {
            get
            {
                return (System.Int32)this.CurrentRow["isd_PK"];
            }
            set
            {
                this.CurrentRow["isd_PK"] = value;
            }
        }

        /// <summary>
        /// isd_is_PK
        /// </summary>
        [Browsable(false),
         BusinessFieldDisplayInEditor(),
         Description("isd_is_PK"),
         DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
        public System.Int32 isd_is_PK
        {
            get
            {
                return (System.Int32)this.CurrentRow["isd_is_PK"];
            }
            set
            {
                this.CurrentRow["isd_is_PK"] = value;
            }
        }

        /// <summary>
        /// isd_Date
        /// </summary>
        [Browsable(false),
         BusinessFieldDisplayInEditor(),
         Description("isd_Date"),
         DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
        public System.DateTime isd_Date
        {
            get
            {
                return (System.DateTime)this.CurrentRow["isd_Date"];
            }
            set
            {
                this.CurrentRow["isd_Date"] = value;
            }
        }

        /// <summary>
        /// isd_CustomerFirstName
        /// </summary>
        [Browsable(false),
         BusinessFieldDisplayInEditor(),
         Description("isd_CustomerFirstName"),
         DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
        public System.String isd_CustomerFirstName
        {
            get
            {
                object loValue;
                loValue = this.CurrentRow["isd_CustomerFirstName"];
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
                    this.CurrentRow["isd_CustomerFirstName"] = value;
                }
                else
                {
                    this.CurrentRow["isd_CustomerFirstName"] = DBNull.Value;
                }
            }
        }

        /// <summary>
        /// isd_CustomerLastName
        /// </summary>
        [Browsable(false),
         BusinessFieldDisplayInEditor(),
         Description("isd_CustomerLastName"),
         DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
        public System.String isd_CustomerLastName
        {
            get
            {
                object loValue;
                loValue = this.CurrentRow["isd_CustomerLastName"];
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
                    this.CurrentRow["isd_CustomerLastName"] = value;
                }
                else
                {
                    this.CurrentRow["isd_CustomerLastName"] = DBNull.Value;
                }
            }
        }

        /// <summary>
        /// isd_NewUsedVehicle_dtfv_PK
        /// </summary>
        [Browsable(false),
         BusinessFieldDisplayInEditor(),
         Description("isd_NewUsedVehicle_dtfv_PK"),
         DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
        public System.Int32 isd_NewUsedVehicle_dtfv_PK
        {
            get
            {
                return (System.Int32)this.CurrentRow["isd_NewUsedVehicle_dtfv_PK"];
            }
            set
            {
                this.CurrentRow["isd_NewUsedVehicle_dtfv_PK"] = value;
            }
        }

        /// <summary>
        /// isd_NewUsedVehicle_dtfv_Description
        /// </summary>
        [Browsable(false),
         BusinessFieldDisplayInEditor(),
         Description("isd_NewUsedVehicle_dtfv_Description"),
         DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
        public System.String isd_NewUsedVehicle_dtfv_Description
        {
            get
            {
                object loValue;
                loValue = this.CurrentRow["isd_NewUsedVehicle_dtfv_Description"];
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
                    this.CurrentRow["isd_NewUsedVehicle_dtfv_Description"] = value;
                }
                else
                {
                    this.CurrentRow["isd_NewUsedVehicle_dtfv_Description"] = DBNull.Value;
                }
            }
        }

        /// <summary>
        /// isd_NewUsedVehicle_dtfv_IsNewVehicle
        /// </summary>
        [Browsable(false),
         BusinessFieldDisplayInEditor(),
         Description("isd_NewUsedVehicle_dtfv_IsNewVehicle"),
         DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
        public System.Boolean isd_NewUsedVehicle_dtfv_IsNewVehicle
        {
            get
            {
                return (System.Boolean)this.CurrentRow["isd_NewUsedVehicle_dtfv_IsNewVehicle"];
            }
            set
            {
                this.CurrentRow["isd_NewUsedVehicle_dtfv_IsNewVehicle"] = value;
            }
        }

        /// <summary>
        /// isd_VehicleYear
        /// </summary>
        [Browsable(false),
         BusinessFieldDisplayInEditor(),
         Description("isd_VehicleYear"),
         DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
        public System.String isd_VehicleYear
        {
            get
            {
                object loValue;
                loValue = this.CurrentRow["isd_VehicleYear"];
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
                    this.CurrentRow["isd_VehicleYear"] = value;
                }
                else
                {
                    this.CurrentRow["isd_VehicleYear"] = DBNull.Value;
                }
            }
        }

        /// <summary>
        /// isd_VehicleStockNumber
        /// </summary>
        [Browsable(false),
         BusinessFieldDisplayInEditor(),
         Description("isd_VehicleStockNumber"),
         DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
        public System.String isd_VehicleStockNumber
        {
            get
            {
                object loValue;
                loValue = this.CurrentRow["isd_VehicleStockNumber"];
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
                    this.CurrentRow["isd_VehicleStockNumber"] = value;
                }
                else
                {
                    this.CurrentRow["isd_VehicleStockNumber"] = DBNull.Value;
                }
            }
        }

        /// <summary>
        /// isd_VehicleMake
        /// </summary>
        [Browsable(false),
         BusinessFieldDisplayInEditor(),
         Description("isd_VehicleMake"),
         DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
        public System.String isd_VehicleMake
        {
            get
            {
                object loValue;
                loValue = this.CurrentRow["isd_VehicleMake"];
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
                    this.CurrentRow["isd_VehicleMake"] = value;
                }
                else
                {
                    this.CurrentRow["isd_VehicleMake"] = DBNull.Value;
                }
            }
        }

        /// <summary>
        /// isd_VehicleModel
        /// </summary>
        [Browsable(false),
         BusinessFieldDisplayInEditor(),
         Description("isd_VehicleModel"),
         DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
        public System.String isd_VehicleModel
        {
            get
            {
                object loValue;
                loValue = this.CurrentRow["isd_VehicleModel"];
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
                    this.CurrentRow["isd_VehicleModel"] = value;
                }
                else
                {
                    this.CurrentRow["isd_VehicleModel"] = DBNull.Value;
                }
            }
        }

        /// <summary>
        /// isd_VehicleTrade
        /// </summary>
        [Browsable(false),
         BusinessFieldDisplayInEditor(),
         Description("isd_VehicleTrade"),
         DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
        public System.String isd_VehicleTrade
        {
            get
            {
                object loValue;
                loValue = this.CurrentRow["isd_VehicleTrade"];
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
                    this.CurrentRow["isd_VehicleTrade"] = value;
                }
                else
                {
                    this.CurrentRow["isd_VehicleTrade"] = DBNull.Value;
                }
            }
        }

        /// <summary>
        /// isd_SalesPerson
        /// </summary>
        [Browsable(false),
         BusinessFieldDisplayInEditor(),
         Description("isd_SalesPerson"),
         DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
        public System.String isd_SalesPerson
        {
            get
            {
                object loValue;
                loValue = this.CurrentRow["isd_SalesPerson"];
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
                    this.CurrentRow["isd_SalesPerson"] = value;
                }
                else
                {
                    this.CurrentRow["isd_SalesPerson"] = DBNull.Value;
                }
            }
        }

        /// <summary>
        /// isd_DealNumber
        /// </summary>
        [Browsable(false),
         BusinessFieldDisplayInEditor(),
         Description("isd_DealNumber"),
         DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
        public System.String isd_DealNumber
        {
            get
            {
                object loValue;
                loValue = this.CurrentRow["isd_DealNumber"];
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
                    this.CurrentRow["isd_DealNumber"] = value;
                }
                else
                {
                    this.CurrentRow["isd_DealNumber"] = DBNull.Value;
                }
            }
        }

        /// <summary>
        /// isd_FrontEndAmount
        /// </summary>
        [Browsable(false),
         BusinessFieldDisplayInEditor(),
         Description("isd_FrontEndAmount"),
         DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
        public System.Decimal isd_FrontEndAmount
        {
            get
            {
                object loValue;
                loValue = this.CurrentRow["isd_FrontEndAmount"];
                if (loValue == DBNull.Value)
                {
                    return 0;
                }
                else
                {
                    return (System.Decimal)loValue;
                }
            }
            set
            {
                if (value != 0)
                {
                    this.CurrentRow["isd_FrontEndAmount"] = value;
                }
                else
                {
                    this.CurrentRow["isd_FrontEndAmount"] = DBNull.Value;
                }
            }
        }

        /// <summary>
        /// isd_BackEndAmount
        /// </summary>
        [Browsable(false),
         BusinessFieldDisplayInEditor(),
         Description("isd_BackEndAmount"),
         DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
        public System.Decimal isd_BackEndAmount
        {
            get
            {
                object loValue;
                loValue = this.CurrentRow["isd_BackEndAmount"];
                if (loValue == DBNull.Value)
                {
                    return 0;
                }
                else
                {
                    return (System.Decimal)loValue;
                }
            }
            set
            {
                if (value != 0)
                {
                    this.CurrentRow["isd_BackEndAmount"] = value;
                }
                else
                {
                    this.CurrentRow["isd_BackEndAmount"] = DBNull.Value;
                }
            }
        }

        /// <summary>
        /// isd_RollsAmount
        /// </summary>
        [Browsable(false),
         BusinessFieldDisplayInEditor(),
         Description("isd_RollsAmount"),
         DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
        public System.Decimal isd_RollsAmount
        {
            get
            {
                object loValue;
                loValue = this.CurrentRow["isd_RollsAmount"];
                if (loValue == DBNull.Value)
                {
                    return 0;
                }
                else
                {
                    return (System.Decimal)loValue;
                }
            }
            set
            {
                if (value != 0)
                {
                    this.CurrentRow["isd_RollsAmount"] = value;
                }
                else
                {
                    this.CurrentRow["isd_RollsAmount"] = DBNull.Value;
                }
            }
        }

        /// <summary>
        /// isd_ADPSalesStatus_dtfv_PK
        /// </summary>
        [Browsable(false),
         BusinessFieldDisplayInEditor(),
         Description("isd_ADPSalesStatus_dtfv_PK"),
         DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
        public System.Int32 isd_ADPSalesStatus_dtfv_PK
        {
            get
            {
                object loValue;
                loValue = this.CurrentRow["isd_ADPSalesStatus_dtfv_PK"];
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
                    this.CurrentRow["isd_ADPSalesStatus_dtfv_PK"] = value;
                }
                else
                {
                    this.CurrentRow["isd_ADPSalesStatus_dtfv_PK"] = DBNull.Value;
                }
            }
        }

        /// <summary>
        /// isd_ADPSalesStatus_dtfv_Description
        /// </summary>
        [Browsable(false),
         BusinessFieldDisplayInEditor(),
         Description("isd_ADPSalesStatus_dtfv_Description"),
         DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
        public System.String isd_ADPSalesStatus_dtfv_Description
        {
            get
            {
                object loValue;
                loValue = this.CurrentRow["isd_ADPSalesStatus_dtfv_Description"];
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
                    this.CurrentRow["isd_ADPSalesStatus_dtfv_Description"] = value;
                }
                else
                {
                    this.CurrentRow["isd_ADPSalesStatus_dtfv_Description"] = DBNull.Value;
                }
            }
        }

        /// <summary>
        /// isd_ApprovalStatus_dtfv_PK
        /// </summary>
        [Browsable(false),
         BusinessFieldDisplayInEditor(),
         Description("isd_ApprovalStatus_dtfv_PK"),
         DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
        public System.Int32 isd_ApprovalStatus_dtfv_PK
        {
            get
            {
                object loValue;
                loValue = this.CurrentRow["isd_ApprovalStatus_dtfv_PK"];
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
                    this.CurrentRow["isd_ApprovalStatus_dtfv_PK"] = value;
                }
                else
                {
                    this.CurrentRow["isd_ApprovalStatus_dtfv_PK"] = DBNull.Value;
                }
            }
        }

        /// <summary>
        /// isd_ApprovalStatus_dtfv_Description
        /// </summary>
        [Browsable(false),
         BusinessFieldDisplayInEditor(),
         Description("isd_ApprovalStatus_dtfv_Description"),
         DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
        public System.String isd_ApprovalStatus_dtfv_Description
        {
            get
            {
                object loValue;
                loValue = this.CurrentRow["isd_ApprovalStatus_dtfv_Description"];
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
                    this.CurrentRow["isd_ApprovalStatus_dtfv_Description"] = value;
                }
                else
                {
                    this.CurrentRow["isd_ApprovalStatus_dtfv_Description"] = DBNull.Value;
                }
            }
        }

        /// <summary>
        /// isd_ApprovalStatus_dtfv_IsIncludedInSalesTotals
        /// </summary>
        [Browsable(false),
         BusinessFieldDisplayInEditor(),
         Description("isd_ApprovalStatus_dtfv_IsIncludedInSalesTotals"),
         DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
        public System.Boolean isd_ApprovalStatus_dtfv_IsIncludedInSalesTotals
        {
            get
            {
                return (System.Boolean)this.CurrentRow["isd_ApprovalStatus_dtfv_IsIncludedInSalesTotals"];
            }
            set
            {
                this.CurrentRow["isd_ApprovalStatus_dtfv_IsIncludedInSalesTotals"] = value;
            }
        }

        /// <summary>
        /// isd_Notes
        /// </summary>
        [Browsable(false),
         BusinessFieldDisplayInEditor(),
         Description("isd_Notes"),
         DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
        public System.String isd_Notes
        {
            get
            {
                object loValue;
                loValue = this.CurrentRow["isd_Notes"];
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
                    this.CurrentRow["isd_Notes"] = value;
                }
                else
                {
                    this.CurrentRow["isd_Notes"] = DBNull.Value;
                }
            }
        }

        /// <summary>
        /// isd_CreatedAt
        /// </summary>
        [Browsable(false),
         BusinessFieldDisplayInEditor(),
         Description("isd_CreatedAt"),
         DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
        public System.DateTime isd_CreatedAt
        {
            get
            {
                return (System.DateTime)this.CurrentRow["isd_CreatedAt"];
            }
            set
            {
                this.CurrentRow["isd_CreatedAt"] = value;
            }
        }

        /// <summary>
        /// isd_CreatedBy_us_PK
        /// </summary>
        [Browsable(false),
         BusinessFieldDisplayInEditor(),
         Description("isd_CreatedBy_us_PK"),
         DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
        public System.Int32 isd_CreatedBy_us_PK
        {
            get
            {
                return (System.Int32)this.CurrentRow["isd_CreatedBy_us_PK"];
            }
            set
            {
                this.CurrentRow["isd_CreatedBy_us_PK"] = value;
            }
        }

        /// <summary>
        /// isd_CreatedBy_us_DisplayName
        /// </summary>
        [Browsable(false),
         BusinessFieldDisplayInEditor(),
         Description("isd_CreatedBy_us_DisplayName"),
         DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
        public System.String isd_CreatedBy_us_DisplayName
        {
            get
            {
                return (System.String)this.CurrentRow["isd_CreatedBy_us_DisplayName"];
            }
            set
            {
                this.CurrentRow["isd_CreatedBy_us_DisplayName"] = value;
            }
        }

        /// <summary>
        /// isd_ModifiedAt
        /// </summary>
        [Browsable(false),
         BusinessFieldDisplayInEditor(),
         Description("isd_ModifiedAt"),
         DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
        public System.DateTime isd_ModifiedAt
        {
            get
            {
                return (System.DateTime)this.CurrentRow["isd_ModifiedAt"];
            }
            set
            {
                this.CurrentRow["isd_ModifiedAt"] = value;
            }
        }

        /// <summary>
        /// isd_ModifiedBy_us_PK
        /// </summary>
        [Browsable(false),
         BusinessFieldDisplayInEditor(),
         Description("isd_ModifiedBy_us_PK"),
         DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
        public System.Int32 isd_ModifiedBy_us_PK
        {
            get
            {
                return (System.Int32)this.CurrentRow["isd_ModifiedBy_us_PK"];
            }
            set
            {
                this.CurrentRow["isd_ModifiedBy_us_PK"] = value;
            }
        }

        /// <summary>
        /// isd_ModifiedBy_us_DisplayName
        /// </summary>
        [Browsable(false),
         BusinessFieldDisplayInEditor(),
         Description("isd_ModifiedBy_us_DisplayName"),
         DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
        public System.String isd_ModifiedBy_us_DisplayName
        {
            get
            {
                return (System.String)this.CurrentRow["isd_ModifiedBy_us_DisplayName"];
            }
            set
            {
                this.CurrentRow["isd_ModifiedBy_us_DisplayName"] = value;
            }
        }

        /// <summary>
        /// isd_GrossTotalAmount
        /// </summary>
        [Browsable(false),
         BusinessFieldDisplayInEditor(),
         Description("isd_GrossTotalAmount"),
         DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
        public System.Decimal isd_GrossTotalAmount
        {
            get
            {
                object loValue;
                loValue = this.CurrentRow["isd_GrossTotalAmount"];
                if (loValue == DBNull.Value)
                {
                    return 0;
                }
                else
                {
                    return (System.Decimal)loValue;
                }
            }
            set
            {
                if (value != 0)
                {
                    this.CurrentRow["isd_GrossTotalAmount"] = value;
                }
                else
                {
                    this.CurrentRow["isd_GrossTotalAmount"] = DBNull.Value;
                }
            }
        }

        /// <summary>
        /// isd_is_loc_Description
        /// </summary>
        [Browsable(false),
         BusinessFieldDisplayInEditor(),
         Description("isd_is_loc_Description"),
         DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
        public System.String isd_is_loc_Description
        {
            get
            {
                object loValue;
                loValue = this.CurrentRow["isd_is_loc_Description"];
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
                    this.CurrentRow["isd_is_loc_Description"] = value;
                }
                else
                {
                    this.CurrentRow["isd_is_loc_Description"] = DBNull.Value;
                }
            }
        }

        /// <summary>
        /// isd_FrontBackEndAmount
        /// </summary>
        [Browsable(false),
         BusinessFieldDisplayInEditor(),
         Description("isd_FrontBackEndAmount"),
         DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
        public System.Decimal isd_FrontBackEndAmount
        {
            get
            {
                object loValue;
                loValue = this.CurrentRow["isd_FrontBackEndAmount"];
                if (loValue == DBNull.Value)
                {
                    return 0;
                }
                else
                {
                    return (System.Decimal)loValue;
                }
            }
            set
            {
                if (value != 0)
                {
                    this.CurrentRow["isd_FrontBackEndAmount"] = value;
                }
                else
                {
                    this.CurrentRow["isd_FrontBackEndAmount"] = DBNull.Value;
                }
            }
        }

        /// <summary>
        /// isd_GrossCommissionAmount
        /// </summary>
        [Browsable(false),
         BusinessFieldDisplayInEditor(),
         Description("isd_GrossCommissionAmount"),
         DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
        public System.Decimal isd_GrossCommissionAmount
        {
            get
            {
                object loValue;
                loValue = this.CurrentRow["isd_GrossCommissionAmount"];
                if (loValue == DBNull.Value)
                {
                    return 0;
                }
                else
                {
                    return (System.Decimal)loValue;
                }
            }
            set
            {
                if (value != 0)
                {
                    this.CurrentRow["isd_GrossCommissionAmount"] = value;
                }
                else
                {
                    this.CurrentRow["isd_GrossCommissionAmount"] = DBNull.Value;
                }
            }
        }

        /// <summary>
        /// isd_NetCommissionAmount
        /// </summary>
        [Browsable(false),
         BusinessFieldDisplayInEditor(),
         Description("isd_NetCommissionAmount"),
         DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
        public System.Decimal isd_NetCommissionAmount
        {
            get
            {
                object loValue;
                loValue = this.CurrentRow["isd_NetCommissionAmount"];
                if (loValue == DBNull.Value)
                {
                    return 0;
                }
                else
                {
                    return (System.Decimal)loValue;
                }
            }
            set
            {
                if (value != 0)
                {
                    this.CurrentRow["isd_NetCommissionAmount"] = value;
                }
                else
                {
                    this.CurrentRow["isd_NetCommissionAmount"] = DBNull.Value;
                }
            }
        }

        /// <summary>
        /// isd_Source
        /// </summary>
        [Browsable(false),
         BusinessFieldDisplayInEditor(),
         Description("isd_Source"),
         DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
        public System.String isd_Source
        {
            get
            {
                object loValue;
                loValue = this.CurrentRow["isd_Source"];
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
                    this.CurrentRow["isd_Source"] = value;
                }
                else
                {
                    this.CurrentRow["isd_Source"] = DBNull.Value;
                }
            }
        }

        /// <summary>
        /// isd_SourceType_dtfv_PK
        /// </summary>
        [Browsable(false),
         BusinessFieldDisplayInEditor(),
         Description("isd_SourceType_dtfv_PK"),
         DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
        public System.Int32 isd_SourceType_dtfv_PK
        {
            get
            {
                object loValue;
                loValue = this.CurrentRow["isd_SourceType_dtfv_PK"];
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
                    this.CurrentRow["isd_SourceType_dtfv_PK"] = value;
                }
                else
                {
                    this.CurrentRow["isd_SourceType_dtfv_PK"] = DBNull.Value;
                }
            }
        }

        /// <summary>
        /// isd_SourceType_dtfv_Description
        /// </summary>
        [Browsable(false),
         BusinessFieldDisplayInEditor(),
         Description("isd_SourceType_dtfv_Description"),
         DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
        public System.String isd_SourceType_dtfv_Description
        {
            get
            {
                object loValue;
                loValue = this.CurrentRow["isd_SourceType_dtfv_Description"];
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
                    this.CurrentRow["isd_SourceType_dtfv_Description"] = value;
                }
                else
                {
                    this.CurrentRow["isd_SourceType_dtfv_Description"] = DBNull.Value;
                }
            }
        }

        #endregion

        #region Field Property Events

        #endregion

        #region Nested Types & Field Security

        /// <summary>
        /// Contains all of the field names that belong to the business object.
        /// </summary>
        public enum InternetSalesDetailsViewBOFieldNames
        {
            isd_PK,
            isd_is_PK,
            isd_Date,
            isd_CustomerFirstName,
            isd_CustomerLastName,
            isd_NewUsedVehicle_dtfv_PK,
            isd_NewUsedVehicle_dtfv_Description,
            isd_NewUsedVehicle_dtfv_IsNewVehicle,
            isd_VehicleYear,
            isd_VehicleStockNumber,
            isd_VehicleMake,
            isd_VehicleModel,
            isd_VehicleTrade,
            isd_SalesPerson,
            isd_DealNumber,
            isd_FrontEndAmount,
            isd_BackEndAmount,
            isd_RollsAmount,
            isd_ADPSalesStatus_dtfv_PK,
            isd_ADPSalesStatus_dtfv_Description,
            isd_ApprovalStatus_dtfv_PK,
            isd_ApprovalStatus_dtfv_Description,
            isd_ApprovalStatus_dtfv_IsIncludedInSalesTotals,
            isd_Notes,
            isd_CreatedAt,
            isd_CreatedBy_us_PK,
            isd_CreatedBy_us_DisplayName,
            isd_ModifiedAt,
            isd_ModifiedBy_us_PK,
            isd_ModifiedBy_us_DisplayName,
            isd_GrossTotalAmount,
            isd_is_loc_Description,
            isd_FrontBackEndAmount,
            isd_GrossCommissionAmount,
            isd_NetCommissionAmount,
            isd_Source,
            isd_SourceType_dtfv_PK,
            isd_SourceType_dtfv_Description,
            CUSTOM_FIELD
        }

        /// <summary>
        /// Gets the System.Type of the enumeration that contains the field names for the business object.
        /// </summary>
        public override System.Type GetFieldEnumType()
        {
            return typeof(InternetSalesDetailsViewBOFieldNames);
        }

        /// <summary>
        /// Creates a new CheckFieldSecurityEventArgs object that can be used with this business object type.
        /// </summary>
        protected override CheckFieldSecurityEventArgsBase CreateNewFieldSecurityEventArgs(System.Enum Field, string CustomField, string PermissionKey, PermissionInfo Perm)
        {
            return new CheckFieldSecurityEventArgs<InternetSalesDetailsViewBOFieldNames>(Field, CustomField, PermissionKey, Perm);
        }

        /// <summary>
        /// Describes a method that will handle the CheckFieldScurity event.
        /// </summary>
        public delegate void CheckFieldSecurityEventHandler(object sender, CheckFieldSecurityEventArgs<InternetSalesDetailsViewBOFieldNames> e);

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
                this.CheckFieldSecurity(this, (CheckFieldSecurityEventArgs<InternetSalesDetailsViewBOFieldNames>)e);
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
        /// Initializes the static members of the InternetSalesDetailsViewBO class.
        /// </summary>
        static InternetSalesDetailsViewBO()
        {
            //-- Create the new shared dictionary and populate it with an 
            //   instance of each property descriptor
            _PropertyDescriptors = new PropertyDescriptorDictionary(43);
            _PropertyDescriptors.Add("isd_PK", new FieldDescriptor(InternetSalesDetailsViewBOFieldNames.isd_PK, typeof(System.Int32)));
            _PropertyDescriptors.Add("isd_is_PK", new FieldDescriptor(InternetSalesDetailsViewBOFieldNames.isd_is_PK, typeof(System.Int32)));
            _PropertyDescriptors.Add("isd_Date", new FieldDescriptor(InternetSalesDetailsViewBOFieldNames.isd_Date, typeof(System.DateTime)));
            _PropertyDescriptors.Add("isd_CustomerFirstName", new FieldDescriptor(InternetSalesDetailsViewBOFieldNames.isd_CustomerFirstName, typeof(System.String)));
            _PropertyDescriptors.Add("isd_CustomerLastName", new FieldDescriptor(InternetSalesDetailsViewBOFieldNames.isd_CustomerLastName, typeof(System.String)));
            _PropertyDescriptors.Add("isd_NewUsedVehicle_dtfv_PK", new FieldDescriptor(InternetSalesDetailsViewBOFieldNames.isd_NewUsedVehicle_dtfv_PK, typeof(System.Int32)));
            _PropertyDescriptors.Add("isd_NewUsedVehicle_dtfv_Description", new FieldDescriptor(InternetSalesDetailsViewBOFieldNames.isd_NewUsedVehicle_dtfv_Description, typeof(System.String)));
            _PropertyDescriptors.Add("isd_NewUsedVehicle_dtfv_IsNewVehicle", new FieldDescriptor(InternetSalesDetailsViewBOFieldNames.isd_NewUsedVehicle_dtfv_IsNewVehicle, typeof(System.Boolean)));
            _PropertyDescriptors.Add("isd_VehicleYear", new FieldDescriptor(InternetSalesDetailsViewBOFieldNames.isd_VehicleYear, typeof(System.String)));
            _PropertyDescriptors.Add("isd_VehicleStockNumber", new FieldDescriptor(InternetSalesDetailsViewBOFieldNames.isd_VehicleStockNumber, typeof(System.String)));
            _PropertyDescriptors.Add("isd_VehicleMake", new FieldDescriptor(InternetSalesDetailsViewBOFieldNames.isd_VehicleMake, typeof(System.String)));
            _PropertyDescriptors.Add("isd_VehicleModel", new FieldDescriptor(InternetSalesDetailsViewBOFieldNames.isd_VehicleModel, typeof(System.String)));
            _PropertyDescriptors.Add("isd_VehicleTrade", new FieldDescriptor(InternetSalesDetailsViewBOFieldNames.isd_VehicleTrade, typeof(System.String)));
            _PropertyDescriptors.Add("isd_SalesPerson", new FieldDescriptor(InternetSalesDetailsViewBOFieldNames.isd_SalesPerson, typeof(System.String)));
            _PropertyDescriptors.Add("isd_DealNumber", new FieldDescriptor(InternetSalesDetailsViewBOFieldNames.isd_DealNumber, typeof(System.String)));
            _PropertyDescriptors.Add("isd_FrontEndAmount", new FieldDescriptor(InternetSalesDetailsViewBOFieldNames.isd_FrontEndAmount, typeof(System.Decimal)));
            _PropertyDescriptors.Add("isd_BackEndAmount", new FieldDescriptor(InternetSalesDetailsViewBOFieldNames.isd_BackEndAmount, typeof(System.Decimal)));
            _PropertyDescriptors.Add("isd_RollsAmount", new FieldDescriptor(InternetSalesDetailsViewBOFieldNames.isd_RollsAmount, typeof(System.Decimal)));
            _PropertyDescriptors.Add("isd_ADPSalesStatus_dtfv_PK", new FieldDescriptor(InternetSalesDetailsViewBOFieldNames.isd_ADPSalesStatus_dtfv_PK, typeof(System.Int32)));
            _PropertyDescriptors.Add("isd_ADPSalesStatus_dtfv_Description", new FieldDescriptor(InternetSalesDetailsViewBOFieldNames.isd_ADPSalesStatus_dtfv_Description, typeof(System.String)));
            _PropertyDescriptors.Add("isd_ApprovalStatus_dtfv_PK", new FieldDescriptor(InternetSalesDetailsViewBOFieldNames.isd_ApprovalStatus_dtfv_PK, typeof(System.Int32)));
            _PropertyDescriptors.Add("isd_ApprovalStatus_dtfv_Description", new FieldDescriptor(InternetSalesDetailsViewBOFieldNames.isd_ApprovalStatus_dtfv_Description, typeof(System.String)));
            _PropertyDescriptors.Add("isd_ApprovalStatus_dtfv_IsIncludedInSalesTotals", new FieldDescriptor(InternetSalesDetailsViewBOFieldNames.isd_ApprovalStatus_dtfv_IsIncludedInSalesTotals, typeof(System.Boolean)));
            _PropertyDescriptors.Add("isd_Notes", new FieldDescriptor(InternetSalesDetailsViewBOFieldNames.isd_Notes, typeof(System.String)));
            _PropertyDescriptors.Add("isd_CreatedAt", new FieldDescriptor(InternetSalesDetailsViewBOFieldNames.isd_CreatedAt, typeof(System.DateTime)));
            _PropertyDescriptors.Add("isd_CreatedBy_us_PK", new FieldDescriptor(InternetSalesDetailsViewBOFieldNames.isd_CreatedBy_us_PK, typeof(System.Int32)));
            _PropertyDescriptors.Add("isd_CreatedBy_us_DisplayName", new FieldDescriptor(InternetSalesDetailsViewBOFieldNames.isd_CreatedBy_us_DisplayName, typeof(System.String)));
            _PropertyDescriptors.Add("isd_ModifiedAt", new FieldDescriptor(InternetSalesDetailsViewBOFieldNames.isd_ModifiedAt, typeof(System.DateTime)));
            _PropertyDescriptors.Add("isd_ModifiedBy_us_PK", new FieldDescriptor(InternetSalesDetailsViewBOFieldNames.isd_ModifiedBy_us_PK, typeof(System.Int32)));
            _PropertyDescriptors.Add("isd_ModifiedBy_us_DisplayName", new FieldDescriptor(InternetSalesDetailsViewBOFieldNames.isd_ModifiedBy_us_DisplayName, typeof(System.String)));
            _PropertyDescriptors.Add("isd_GrossTotalAmount", new FieldDescriptor(InternetSalesDetailsViewBOFieldNames.isd_GrossTotalAmount, typeof(System.Decimal)));
            _PropertyDescriptors.Add("isd_is_loc_Description", new FieldDescriptor(InternetSalesDetailsViewBOFieldNames.isd_is_loc_Description, typeof(System.String)));
            _PropertyDescriptors.Add("isd_FrontBackEndAmount", new FieldDescriptor(InternetSalesDetailsViewBOFieldNames.isd_FrontBackEndAmount, typeof(System.Decimal)));
            _PropertyDescriptors.Add("isd_GrossCommissionAmount", new FieldDescriptor(InternetSalesDetailsViewBOFieldNames.isd_GrossCommissionAmount, typeof(System.Decimal)));
            _PropertyDescriptors.Add("isd_NetCommissionAmount", new FieldDescriptor(InternetSalesDetailsViewBOFieldNames.isd_NetCommissionAmount, typeof(System.Decimal)));
            _PropertyDescriptors.Add("isd_Source", new FieldDescriptor(InternetSalesDetailsViewBOFieldNames.isd_Source, typeof(System.String)));
            _PropertyDescriptors.Add("isd_SourceType_dtfv_PK", new FieldDescriptor(InternetSalesDetailsViewBOFieldNames.isd_SourceType_dtfv_PK, typeof(System.Int32)));
            _PropertyDescriptors.Add("isd_SourceType_dtfv_Description", new FieldDescriptor(InternetSalesDetailsViewBOFieldNames.isd_SourceType_dtfv_Description, typeof(System.String)));

            _AllFieldsList = new List<string>(38);
            _AllFieldsList.Add("isd_PK");
            _AllFieldsList.Add("isd_is_PK");
            _AllFieldsList.Add("isd_Date");
            _AllFieldsList.Add("isd_CustomerFirstName");
            _AllFieldsList.Add("isd_CustomerLastName");
            _AllFieldsList.Add("isd_NewUsedVehicle_dtfv_PK");
            _AllFieldsList.Add("isd_NewUsedVehicle_dtfv_Description");
            _AllFieldsList.Add("isd_NewUsedVehicle_dtfv_IsNewVehicle");
            _AllFieldsList.Add("isd_VehicleYear");
            _AllFieldsList.Add("isd_VehicleStockNumber");
            _AllFieldsList.Add("isd_VehicleMake");
            _AllFieldsList.Add("isd_VehicleModel");
            _AllFieldsList.Add("isd_VehicleTrade");
            _AllFieldsList.Add("isd_SalesPerson");
            _AllFieldsList.Add("isd_DealNumber");
            _AllFieldsList.Add("isd_FrontEndAmount");
            _AllFieldsList.Add("isd_BackEndAmount");
            _AllFieldsList.Add("isd_RollsAmount");
            _AllFieldsList.Add("isd_ADPSalesStatus_dtfv_PK");
            _AllFieldsList.Add("isd_ADPSalesStatus_dtfv_Description");
            _AllFieldsList.Add("isd_ApprovalStatus_dtfv_PK");
            _AllFieldsList.Add("isd_ApprovalStatus_dtfv_Description");
            _AllFieldsList.Add("isd_ApprovalStatus_dtfv_IsIncludedInSalesTotals");
            _AllFieldsList.Add("isd_Notes");
            _AllFieldsList.Add("isd_CreatedAt");
            _AllFieldsList.Add("isd_CreatedBy_us_PK");
            _AllFieldsList.Add("isd_CreatedBy_us_DisplayName");
            _AllFieldsList.Add("isd_ModifiedAt");
            _AllFieldsList.Add("isd_ModifiedBy_us_PK");
            _AllFieldsList.Add("isd_ModifiedBy_us_DisplayName");
            _AllFieldsList.Add("isd_GrossTotalAmount");
            _AllFieldsList.Add("isd_is_loc_Description");
            _AllFieldsList.Add("isd_FrontBackEndAmount");
            _AllFieldsList.Add("isd_GrossCommissionAmount");
            _AllFieldsList.Add("isd_NetCommissionAmount");
            _AllFieldsList.Add("isd_Source");
            _AllFieldsList.Add("isd_SourceType_dtfv_PK");
            _AllFieldsList.Add("isd_SourceType_dtfv_Description");

            _FieldDbTypes = new Dictionary<string, DbType>(38);
            _FieldDbTypes.Add("isd_PK", DbType.Int32);
            _FieldDbTypes.Add("isd_is_PK", DbType.Int32);
            _FieldDbTypes.Add("isd_Date", DbType.DateTime);
            _FieldDbTypes.Add("isd_CustomerFirstName", DbType.String);
            _FieldDbTypes.Add("isd_CustomerLastName", DbType.String);
            _FieldDbTypes.Add("isd_NewUsedVehicle_dtfv_PK", DbType.Int32);
            _FieldDbTypes.Add("isd_NewUsedVehicle_dtfv_Description", DbType.String);
            _FieldDbTypes.Add("isd_NewUsedVehicle_dtfv_IsNewVehicle", DbType.Boolean);
            _FieldDbTypes.Add("isd_VehicleYear", DbType.String);
            _FieldDbTypes.Add("isd_VehicleStockNumber", DbType.String);
            _FieldDbTypes.Add("isd_VehicleMake", DbType.String);
            _FieldDbTypes.Add("isd_VehicleModel", DbType.String);
            _FieldDbTypes.Add("isd_VehicleTrade", DbType.String);
            _FieldDbTypes.Add("isd_SalesPerson", DbType.String);
            _FieldDbTypes.Add("isd_DealNumber", DbType.String);
            _FieldDbTypes.Add("isd_FrontEndAmount", DbType.Currency);
            _FieldDbTypes.Add("isd_BackEndAmount", DbType.Currency);
            _FieldDbTypes.Add("isd_RollsAmount", DbType.Currency);
            _FieldDbTypes.Add("isd_ADPSalesStatus_dtfv_PK", DbType.Int32);
            _FieldDbTypes.Add("isd_ADPSalesStatus_dtfv_Description", DbType.String);
            _FieldDbTypes.Add("isd_ApprovalStatus_dtfv_PK", DbType.Int32);
            _FieldDbTypes.Add("isd_ApprovalStatus_dtfv_Description", DbType.String);
            _FieldDbTypes.Add("isd_ApprovalStatus_dtfv_IsIncludedInSalesTotals", DbType.Boolean);
            _FieldDbTypes.Add("isd_Notes", DbType.String);
            _FieldDbTypes.Add("isd_CreatedAt", DbType.DateTime);
            _FieldDbTypes.Add("isd_CreatedBy_us_PK", DbType.Int32);
            _FieldDbTypes.Add("isd_CreatedBy_us_DisplayName", DbType.String);
            _FieldDbTypes.Add("isd_ModifiedAt", DbType.DateTime);
            _FieldDbTypes.Add("isd_ModifiedBy_us_PK", DbType.Int32);
            _FieldDbTypes.Add("isd_ModifiedBy_us_DisplayName", DbType.String);
            _FieldDbTypes.Add("isd_GrossTotalAmount", DbType.Currency);
            _FieldDbTypes.Add("isd_is_loc_Description", DbType.String);
            _FieldDbTypes.Add("isd_FrontBackEndAmount", DbType.Currency);
            _FieldDbTypes.Add("isd_GrossCommissionAmount", DbType.Currency);
            _FieldDbTypes.Add("isd_NetCommissionAmount", DbType.Currency);
            _FieldDbTypes.Add("isd_Source", DbType.String);
            _FieldDbTypes.Add("isd_SourceType_dtfv_PK", DbType.Int32);
            _FieldDbTypes.Add("isd_SourceType_dtfv_Description", DbType.String);

            _FieldEnums = new BusinessLayerFieldEnumDictionary(39);
            _FieldEnums.Add("isd_PK", InternetSalesDetailsViewBOFieldNames.isd_PK);
            _FieldEnums.Add("isd_is_PK", InternetSalesDetailsViewBOFieldNames.isd_is_PK);
            _FieldEnums.Add("isd_Date", InternetSalesDetailsViewBOFieldNames.isd_Date);
            _FieldEnums.Add("isd_CustomerFirstName", InternetSalesDetailsViewBOFieldNames.isd_CustomerFirstName);
            _FieldEnums.Add("isd_CustomerLastName", InternetSalesDetailsViewBOFieldNames.isd_CustomerLastName);
            _FieldEnums.Add("isd_NewUsedVehicle_dtfv_PK", InternetSalesDetailsViewBOFieldNames.isd_NewUsedVehicle_dtfv_PK);
            _FieldEnums.Add("isd_NewUsedVehicle_dtfv_Description", InternetSalesDetailsViewBOFieldNames.isd_NewUsedVehicle_dtfv_Description);
            _FieldEnums.Add("isd_NewUsedVehicle_dtfv_IsNewVehicle", InternetSalesDetailsViewBOFieldNames.isd_NewUsedVehicle_dtfv_IsNewVehicle);
            _FieldEnums.Add("isd_VehicleYear", InternetSalesDetailsViewBOFieldNames.isd_VehicleYear);
            _FieldEnums.Add("isd_VehicleStockNumber", InternetSalesDetailsViewBOFieldNames.isd_VehicleStockNumber);
            _FieldEnums.Add("isd_VehicleMake", InternetSalesDetailsViewBOFieldNames.isd_VehicleMake);
            _FieldEnums.Add("isd_VehicleModel", InternetSalesDetailsViewBOFieldNames.isd_VehicleModel);
            _FieldEnums.Add("isd_VehicleTrade", InternetSalesDetailsViewBOFieldNames.isd_VehicleTrade);
            _FieldEnums.Add("isd_SalesPerson", InternetSalesDetailsViewBOFieldNames.isd_SalesPerson);
            _FieldEnums.Add("isd_DealNumber", InternetSalesDetailsViewBOFieldNames.isd_DealNumber);
            _FieldEnums.Add("isd_FrontEndAmount", InternetSalesDetailsViewBOFieldNames.isd_FrontEndAmount);
            _FieldEnums.Add("isd_BackEndAmount", InternetSalesDetailsViewBOFieldNames.isd_BackEndAmount);
            _FieldEnums.Add("isd_RollsAmount", InternetSalesDetailsViewBOFieldNames.isd_RollsAmount);
            _FieldEnums.Add("isd_ADPSalesStatus_dtfv_PK", InternetSalesDetailsViewBOFieldNames.isd_ADPSalesStatus_dtfv_PK);
            _FieldEnums.Add("isd_ADPSalesStatus_dtfv_Description", InternetSalesDetailsViewBOFieldNames.isd_ADPSalesStatus_dtfv_Description);
            _FieldEnums.Add("isd_ApprovalStatus_dtfv_PK", InternetSalesDetailsViewBOFieldNames.isd_ApprovalStatus_dtfv_PK);
            _FieldEnums.Add("isd_ApprovalStatus_dtfv_Description", InternetSalesDetailsViewBOFieldNames.isd_ApprovalStatus_dtfv_Description);
            _FieldEnums.Add("isd_ApprovalStatus_dtfv_IsIncludedInSalesTotals", InternetSalesDetailsViewBOFieldNames.isd_ApprovalStatus_dtfv_IsIncludedInSalesTotals);
            _FieldEnums.Add("isd_Notes", InternetSalesDetailsViewBOFieldNames.isd_Notes);
            _FieldEnums.Add("isd_CreatedAt", InternetSalesDetailsViewBOFieldNames.isd_CreatedAt);
            _FieldEnums.Add("isd_CreatedBy_us_PK", InternetSalesDetailsViewBOFieldNames.isd_CreatedBy_us_PK);
            _FieldEnums.Add("isd_CreatedBy_us_DisplayName", InternetSalesDetailsViewBOFieldNames.isd_CreatedBy_us_DisplayName);
            _FieldEnums.Add("isd_ModifiedAt", InternetSalesDetailsViewBOFieldNames.isd_ModifiedAt);
            _FieldEnums.Add("isd_ModifiedBy_us_PK", InternetSalesDetailsViewBOFieldNames.isd_ModifiedBy_us_PK);
            _FieldEnums.Add("isd_ModifiedBy_us_DisplayName", InternetSalesDetailsViewBOFieldNames.isd_ModifiedBy_us_DisplayName);
            _FieldEnums.Add("isd_GrossTotalAmount", InternetSalesDetailsViewBOFieldNames.isd_GrossTotalAmount);
            _FieldEnums.Add("isd_is_loc_Description", InternetSalesDetailsViewBOFieldNames.isd_is_loc_Description);
            _FieldEnums.Add("isd_FrontBackEndAmount", InternetSalesDetailsViewBOFieldNames.isd_FrontBackEndAmount);
            _FieldEnums.Add("isd_GrossCommissionAmount", InternetSalesDetailsViewBOFieldNames.isd_GrossCommissionAmount);
            _FieldEnums.Add("isd_NetCommissionAmount", InternetSalesDetailsViewBOFieldNames.isd_NetCommissionAmount);
            _FieldEnums.Add("isd_Source", InternetSalesDetailsViewBOFieldNames.isd_Source);
            _FieldEnums.Add("isd_SourceType_dtfv_PK", InternetSalesDetailsViewBOFieldNames.isd_SourceType_dtfv_PK);
            _FieldEnums.Add("isd_SourceType_dtfv_Description", InternetSalesDetailsViewBOFieldNames.isd_SourceType_dtfv_Description);
            _FieldEnums.Add("CUSTOM_FIELD", InternetSalesDetailsViewBOFieldNames.CUSTOM_FIELD);

            _FieldLengths = new Dictionary<string, int>(38);
            _FieldLengths.Add("isd_PK", 0);
            _FieldLengths.Add("isd_is_PK", 0);
            _FieldLengths.Add("isd_Date", 0);
            _FieldLengths.Add("isd_CustomerFirstName", 50);
            _FieldLengths.Add("isd_CustomerLastName", 50);
            _FieldLengths.Add("isd_NewUsedVehicle_dtfv_PK", 0);
            _FieldLengths.Add("isd_NewUsedVehicle_dtfv_Description", 50);
            _FieldLengths.Add("isd_NewUsedVehicle_dtfv_IsNewVehicle", 0);
            _FieldLengths.Add("isd_VehicleYear", 50);
            _FieldLengths.Add("isd_VehicleStockNumber", 50);
            _FieldLengths.Add("isd_VehicleMake", 50);
            _FieldLengths.Add("isd_VehicleModel", 50);
            _FieldLengths.Add("isd_VehicleTrade", 50);
            _FieldLengths.Add("isd_SalesPerson", 50);
            _FieldLengths.Add("isd_DealNumber", 50);
            _FieldLengths.Add("isd_FrontEndAmount", 0);
            _FieldLengths.Add("isd_BackEndAmount", 0);
            _FieldLengths.Add("isd_RollsAmount", 0);
            _FieldLengths.Add("isd_ADPSalesStatus_dtfv_PK", 0);
            _FieldLengths.Add("isd_ADPSalesStatus_dtfv_Description", 50);
            _FieldLengths.Add("isd_ApprovalStatus_dtfv_PK", 0);
            _FieldLengths.Add("isd_ApprovalStatus_dtfv_Description", 50);
            _FieldLengths.Add("isd_ApprovalStatus_dtfv_IsIncludedInSalesTotals", 0);
            _FieldLengths.Add("isd_Notes", 50);
            _FieldLengths.Add("isd_CreatedAt", 0);
            _FieldLengths.Add("isd_CreatedBy_us_PK", 0);
            _FieldLengths.Add("isd_CreatedBy_us_DisplayName", 101);
            _FieldLengths.Add("isd_ModifiedAt", 0);
            _FieldLengths.Add("isd_ModifiedBy_us_PK", 0);
            _FieldLengths.Add("isd_ModifiedBy_us_DisplayName", 101);
            _FieldLengths.Add("isd_GrossTotalAmount", 0);
            _FieldLengths.Add("isd_is_loc_Description", 50);
            _FieldLengths.Add("isd_FrontBackEndAmount", 0);
            _FieldLengths.Add("isd_GrossCommissionAmount", 0);
            _FieldLengths.Add("isd_NetCommissionAmount", 0);
            _FieldLengths.Add("isd_Source", 50);
            _FieldLengths.Add("isd_SourceType_dtfv_PK", 0);
            _FieldLengths.Add("isd_SourceType_dtfv_Description", 50);

            _FieldNativeDbTypes = new Dictionary<string, int>(38);
            _FieldNativeDbTypes.Add("isd_PK", (int)System.Data.SqlDbType.Int);
            _FieldNativeDbTypes.Add("isd_is_PK", (int)System.Data.SqlDbType.Int);
            _FieldNativeDbTypes.Add("isd_Date", (int)System.Data.SqlDbType.DateTime);
            _FieldNativeDbTypes.Add("isd_CustomerFirstName", (int)System.Data.SqlDbType.NVarChar);
            _FieldNativeDbTypes.Add("isd_CustomerLastName", (int)System.Data.SqlDbType.NVarChar);
            _FieldNativeDbTypes.Add("isd_NewUsedVehicle_dtfv_PK", (int)System.Data.SqlDbType.Int);
            _FieldNativeDbTypes.Add("isd_NewUsedVehicle_dtfv_Description", (int)System.Data.SqlDbType.NVarChar);
            _FieldNativeDbTypes.Add("isd_NewUsedVehicle_dtfv_IsNewVehicle", (int)System.Data.SqlDbType.Bit);
            _FieldNativeDbTypes.Add("isd_VehicleYear", (int)System.Data.SqlDbType.NVarChar);
            _FieldNativeDbTypes.Add("isd_VehicleStockNumber", (int)System.Data.SqlDbType.NVarChar);
            _FieldNativeDbTypes.Add("isd_VehicleMake", (int)System.Data.SqlDbType.NVarChar);
            _FieldNativeDbTypes.Add("isd_VehicleModel", (int)System.Data.SqlDbType.NVarChar);
            _FieldNativeDbTypes.Add("isd_VehicleTrade", (int)System.Data.SqlDbType.NVarChar);
            _FieldNativeDbTypes.Add("isd_SalesPerson", (int)System.Data.SqlDbType.NVarChar);
            _FieldNativeDbTypes.Add("isd_DealNumber", (int)System.Data.SqlDbType.NVarChar);
            _FieldNativeDbTypes.Add("isd_FrontEndAmount", (int)System.Data.SqlDbType.Money);
            _FieldNativeDbTypes.Add("isd_BackEndAmount", (int)System.Data.SqlDbType.Money);
            _FieldNativeDbTypes.Add("isd_RollsAmount", (int)System.Data.SqlDbType.Money);
            _FieldNativeDbTypes.Add("isd_ADPSalesStatus_dtfv_PK", (int)System.Data.SqlDbType.Int);
            _FieldNativeDbTypes.Add("isd_ADPSalesStatus_dtfv_Description", (int)System.Data.SqlDbType.NVarChar);
            _FieldNativeDbTypes.Add("isd_ApprovalStatus_dtfv_PK", (int)System.Data.SqlDbType.Int);
            _FieldNativeDbTypes.Add("isd_ApprovalStatus_dtfv_Description", (int)System.Data.SqlDbType.NVarChar);
            _FieldNativeDbTypes.Add("isd_ApprovalStatus_dtfv_IsIncludedInSalesTotals", (int)System.Data.SqlDbType.Bit);
            _FieldNativeDbTypes.Add("isd_Notes", (int)System.Data.SqlDbType.NVarChar);
            _FieldNativeDbTypes.Add("isd_CreatedAt", (int)System.Data.SqlDbType.DateTime);
            _FieldNativeDbTypes.Add("isd_CreatedBy_us_PK", (int)System.Data.SqlDbType.Int);
            _FieldNativeDbTypes.Add("isd_CreatedBy_us_DisplayName", (int)System.Data.SqlDbType.NVarChar);
            _FieldNativeDbTypes.Add("isd_ModifiedAt", (int)System.Data.SqlDbType.DateTime);
            _FieldNativeDbTypes.Add("isd_ModifiedBy_us_PK", (int)System.Data.SqlDbType.Int);
            _FieldNativeDbTypes.Add("isd_ModifiedBy_us_DisplayName", (int)System.Data.SqlDbType.NVarChar);
            _FieldNativeDbTypes.Add("isd_GrossTotalAmount", (int)System.Data.SqlDbType.Money);
            _FieldNativeDbTypes.Add("isd_is_loc_Description", (int)System.Data.SqlDbType.NVarChar);
            _FieldNativeDbTypes.Add("isd_FrontBackEndAmount", (int)System.Data.SqlDbType.Money);
            _FieldNativeDbTypes.Add("isd_GrossCommissionAmount", (int)System.Data.SqlDbType.Money);
            _FieldNativeDbTypes.Add("isd_NetCommissionAmount", (int)System.Data.SqlDbType.Money);
            _FieldNativeDbTypes.Add("isd_Source", (int)System.Data.SqlDbType.NVarChar);
            _FieldNativeDbTypes.Add("isd_SourceType_dtfv_PK", (int)System.Data.SqlDbType.Int);
            _FieldNativeDbTypes.Add("isd_SourceType_dtfv_Description", (int)System.Data.SqlDbType.NVarChar);

            _FieldPermissionKeys = new Dictionary<string, string>(38);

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
        /// A PropertyDescriptor class used to Get and Set the value of fields within the InternetSalesDetailsViewBO business object.
        /// </summary>
        private class FieldDescriptor :
        MicroFour.StrataFrame.Business.FieldPropertyDescriptor<InternetSalesDetailsViewBOFieldNames>
        {
            public FieldDescriptor(InternetSalesDetailsViewBOFieldNames field, Type fieldType) :
                base(field, fieldType) { }
            private static Type _ComponentType = typeof(InternetSalesDetailsViewBO);
            public override object GetValue(object component)
            {
                switch (this.Field)
                {
                    case InternetSalesDetailsViewBOFieldNames.isd_PK:
                        return ((InternetSalesDetailsViewBO)component).isd_PK;
                    case InternetSalesDetailsViewBOFieldNames.isd_is_PK:
                        return ((InternetSalesDetailsViewBO)component).isd_is_PK;
                    case InternetSalesDetailsViewBOFieldNames.isd_Date:
                        return ((InternetSalesDetailsViewBO)component).isd_Date;
                    case InternetSalesDetailsViewBOFieldNames.isd_CustomerFirstName:
                        return ((InternetSalesDetailsViewBO)component).isd_CustomerFirstName;
                    case InternetSalesDetailsViewBOFieldNames.isd_CustomerLastName:
                        return ((InternetSalesDetailsViewBO)component).isd_CustomerLastName;
                    case InternetSalesDetailsViewBOFieldNames.isd_NewUsedVehicle_dtfv_PK:
                        return ((InternetSalesDetailsViewBO)component).isd_NewUsedVehicle_dtfv_PK;
                    case InternetSalesDetailsViewBOFieldNames.isd_NewUsedVehicle_dtfv_Description:
                        return ((InternetSalesDetailsViewBO)component).isd_NewUsedVehicle_dtfv_Description;
                    case InternetSalesDetailsViewBOFieldNames.isd_NewUsedVehicle_dtfv_IsNewVehicle:
                        return ((InternetSalesDetailsViewBO)component).isd_NewUsedVehicle_dtfv_IsNewVehicle;
                    case InternetSalesDetailsViewBOFieldNames.isd_VehicleYear:
                        return ((InternetSalesDetailsViewBO)component).isd_VehicleYear;
                    case InternetSalesDetailsViewBOFieldNames.isd_VehicleStockNumber:
                        return ((InternetSalesDetailsViewBO)component).isd_VehicleStockNumber;
                    case InternetSalesDetailsViewBOFieldNames.isd_VehicleMake:
                        return ((InternetSalesDetailsViewBO)component).isd_VehicleMake;
                    case InternetSalesDetailsViewBOFieldNames.isd_VehicleModel:
                        return ((InternetSalesDetailsViewBO)component).isd_VehicleModel;
                    case InternetSalesDetailsViewBOFieldNames.isd_VehicleTrade:
                        return ((InternetSalesDetailsViewBO)component).isd_VehicleTrade;
                    case InternetSalesDetailsViewBOFieldNames.isd_SalesPerson:
                        return ((InternetSalesDetailsViewBO)component).isd_SalesPerson;
                    case InternetSalesDetailsViewBOFieldNames.isd_DealNumber:
                        return ((InternetSalesDetailsViewBO)component).isd_DealNumber;
                    case InternetSalesDetailsViewBOFieldNames.isd_FrontEndAmount:
                        return ((InternetSalesDetailsViewBO)component).isd_FrontEndAmount;
                    case InternetSalesDetailsViewBOFieldNames.isd_BackEndAmount:
                        return ((InternetSalesDetailsViewBO)component).isd_BackEndAmount;
                    case InternetSalesDetailsViewBOFieldNames.isd_RollsAmount:
                        return ((InternetSalesDetailsViewBO)component).isd_RollsAmount;
                    case InternetSalesDetailsViewBOFieldNames.isd_ADPSalesStatus_dtfv_PK:
                        return ((InternetSalesDetailsViewBO)component).isd_ADPSalesStatus_dtfv_PK;
                    case InternetSalesDetailsViewBOFieldNames.isd_ADPSalesStatus_dtfv_Description:
                        return ((InternetSalesDetailsViewBO)component).isd_ADPSalesStatus_dtfv_Description;
                    case InternetSalesDetailsViewBOFieldNames.isd_ApprovalStatus_dtfv_PK:
                        return ((InternetSalesDetailsViewBO)component).isd_ApprovalStatus_dtfv_PK;
                    case InternetSalesDetailsViewBOFieldNames.isd_ApprovalStatus_dtfv_Description:
                        return ((InternetSalesDetailsViewBO)component).isd_ApprovalStatus_dtfv_Description;
                    case InternetSalesDetailsViewBOFieldNames.isd_ApprovalStatus_dtfv_IsIncludedInSalesTotals:
                        return ((InternetSalesDetailsViewBO)component).isd_ApprovalStatus_dtfv_IsIncludedInSalesTotals;
                    case InternetSalesDetailsViewBOFieldNames.isd_Notes:
                        return ((InternetSalesDetailsViewBO)component).isd_Notes;
                    case InternetSalesDetailsViewBOFieldNames.isd_CreatedAt:
                        return ((InternetSalesDetailsViewBO)component).isd_CreatedAt;
                    case InternetSalesDetailsViewBOFieldNames.isd_CreatedBy_us_PK:
                        return ((InternetSalesDetailsViewBO)component).isd_CreatedBy_us_PK;
                    case InternetSalesDetailsViewBOFieldNames.isd_CreatedBy_us_DisplayName:
                        return ((InternetSalesDetailsViewBO)component).isd_CreatedBy_us_DisplayName;
                    case InternetSalesDetailsViewBOFieldNames.isd_ModifiedAt:
                        return ((InternetSalesDetailsViewBO)component).isd_ModifiedAt;
                    case InternetSalesDetailsViewBOFieldNames.isd_ModifiedBy_us_PK:
                        return ((InternetSalesDetailsViewBO)component).isd_ModifiedBy_us_PK;
                    case InternetSalesDetailsViewBOFieldNames.isd_ModifiedBy_us_DisplayName:
                        return ((InternetSalesDetailsViewBO)component).isd_ModifiedBy_us_DisplayName;
                    case InternetSalesDetailsViewBOFieldNames.isd_GrossTotalAmount:
                        return ((InternetSalesDetailsViewBO)component).isd_GrossTotalAmount;
                    case InternetSalesDetailsViewBOFieldNames.isd_is_loc_Description:
                        return ((InternetSalesDetailsViewBO)component).isd_is_loc_Description;
                    case InternetSalesDetailsViewBOFieldNames.isd_FrontBackEndAmount:
                        return ((InternetSalesDetailsViewBO)component).isd_FrontBackEndAmount;
                    case InternetSalesDetailsViewBOFieldNames.isd_GrossCommissionAmount:
                        return ((InternetSalesDetailsViewBO)component).isd_GrossCommissionAmount;
                    case InternetSalesDetailsViewBOFieldNames.isd_NetCommissionAmount:
                        return ((InternetSalesDetailsViewBO)component).isd_NetCommissionAmount;
                    case InternetSalesDetailsViewBOFieldNames.isd_Source:
                        return ((InternetSalesDetailsViewBO)component).isd_Source;
                    case InternetSalesDetailsViewBOFieldNames.isd_SourceType_dtfv_PK:
                        return ((InternetSalesDetailsViewBO)component).isd_SourceType_dtfv_PK;
                    case InternetSalesDetailsViewBOFieldNames.isd_SourceType_dtfv_Description:
                        return ((InternetSalesDetailsViewBO)component).isd_SourceType_dtfv_Description;
                    default:
                        throw new BusinessLayerException("Field not supported.");
                }
            }
            public override void SetValue(object component, object value)
            {
                switch (this.Field)
                {
                    case InternetSalesDetailsViewBOFieldNames.isd_PK:
                        ((InternetSalesDetailsViewBO)component).isd_PK = (System.Int32)value;
                        break;
                    case InternetSalesDetailsViewBOFieldNames.isd_is_PK:
                        ((InternetSalesDetailsViewBO)component).isd_is_PK = (System.Int32)value;
                        break;
                    case InternetSalesDetailsViewBOFieldNames.isd_Date:
                        ((InternetSalesDetailsViewBO)component).isd_Date = (System.DateTime)value;
                        break;
                    case InternetSalesDetailsViewBOFieldNames.isd_CustomerFirstName:
                        ((InternetSalesDetailsViewBO)component).isd_CustomerFirstName = (System.String)value;
                        break;
                    case InternetSalesDetailsViewBOFieldNames.isd_CustomerLastName:
                        ((InternetSalesDetailsViewBO)component).isd_CustomerLastName = (System.String)value;
                        break;
                    case InternetSalesDetailsViewBOFieldNames.isd_NewUsedVehicle_dtfv_PK:
                        ((InternetSalesDetailsViewBO)component).isd_NewUsedVehicle_dtfv_PK = (System.Int32)value;
                        break;
                    case InternetSalesDetailsViewBOFieldNames.isd_NewUsedVehicle_dtfv_Description:
                        ((InternetSalesDetailsViewBO)component).isd_NewUsedVehicle_dtfv_Description = (System.String)value;
                        break;
                    case InternetSalesDetailsViewBOFieldNames.isd_NewUsedVehicle_dtfv_IsNewVehicle:
                        ((InternetSalesDetailsViewBO)component).isd_NewUsedVehicle_dtfv_IsNewVehicle = (System.Boolean)value;
                        break;
                    case InternetSalesDetailsViewBOFieldNames.isd_VehicleYear:
                        ((InternetSalesDetailsViewBO)component).isd_VehicleYear = (System.String)value;
                        break;
                    case InternetSalesDetailsViewBOFieldNames.isd_VehicleStockNumber:
                        ((InternetSalesDetailsViewBO)component).isd_VehicleStockNumber = (System.String)value;
                        break;
                    case InternetSalesDetailsViewBOFieldNames.isd_VehicleMake:
                        ((InternetSalesDetailsViewBO)component).isd_VehicleMake = (System.String)value;
                        break;
                    case InternetSalesDetailsViewBOFieldNames.isd_VehicleModel:
                        ((InternetSalesDetailsViewBO)component).isd_VehicleModel = (System.String)value;
                        break;
                    case InternetSalesDetailsViewBOFieldNames.isd_VehicleTrade:
                        ((InternetSalesDetailsViewBO)component).isd_VehicleTrade = (System.String)value;
                        break;
                    case InternetSalesDetailsViewBOFieldNames.isd_SalesPerson:
                        ((InternetSalesDetailsViewBO)component).isd_SalesPerson = (System.String)value;
                        break;
                    case InternetSalesDetailsViewBOFieldNames.isd_DealNumber:
                        ((InternetSalesDetailsViewBO)component).isd_DealNumber = (System.String)value;
                        break;
                    case InternetSalesDetailsViewBOFieldNames.isd_FrontEndAmount:
                        ((InternetSalesDetailsViewBO)component).isd_FrontEndAmount = (System.Decimal)value;
                        break;
                    case InternetSalesDetailsViewBOFieldNames.isd_BackEndAmount:
                        ((InternetSalesDetailsViewBO)component).isd_BackEndAmount = (System.Decimal)value;
                        break;
                    case InternetSalesDetailsViewBOFieldNames.isd_RollsAmount:
                        ((InternetSalesDetailsViewBO)component).isd_RollsAmount = (System.Decimal)value;
                        break;
                    case InternetSalesDetailsViewBOFieldNames.isd_ADPSalesStatus_dtfv_PK:
                        ((InternetSalesDetailsViewBO)component).isd_ADPSalesStatus_dtfv_PK = (System.Int32)value;
                        break;
                    case InternetSalesDetailsViewBOFieldNames.isd_ADPSalesStatus_dtfv_Description:
                        ((InternetSalesDetailsViewBO)component).isd_ADPSalesStatus_dtfv_Description = (System.String)value;
                        break;
                    case InternetSalesDetailsViewBOFieldNames.isd_ApprovalStatus_dtfv_PK:
                        ((InternetSalesDetailsViewBO)component).isd_ApprovalStatus_dtfv_PK = (System.Int32)value;
                        break;
                    case InternetSalesDetailsViewBOFieldNames.isd_ApprovalStatus_dtfv_Description:
                        ((InternetSalesDetailsViewBO)component).isd_ApprovalStatus_dtfv_Description = (System.String)value;
                        break;
                    case InternetSalesDetailsViewBOFieldNames.isd_ApprovalStatus_dtfv_IsIncludedInSalesTotals:
                        ((InternetSalesDetailsViewBO)component).isd_ApprovalStatus_dtfv_IsIncludedInSalesTotals = (System.Boolean)value;
                        break;
                    case InternetSalesDetailsViewBOFieldNames.isd_Notes:
                        ((InternetSalesDetailsViewBO)component).isd_Notes = (System.String)value;
                        break;
                    case InternetSalesDetailsViewBOFieldNames.isd_CreatedAt:
                        ((InternetSalesDetailsViewBO)component).isd_CreatedAt = (System.DateTime)value;
                        break;
                    case InternetSalesDetailsViewBOFieldNames.isd_CreatedBy_us_PK:
                        ((InternetSalesDetailsViewBO)component).isd_CreatedBy_us_PK = (System.Int32)value;
                        break;
                    case InternetSalesDetailsViewBOFieldNames.isd_CreatedBy_us_DisplayName:
                        ((InternetSalesDetailsViewBO)component).isd_CreatedBy_us_DisplayName = (System.String)value;
                        break;
                    case InternetSalesDetailsViewBOFieldNames.isd_ModifiedAt:
                        ((InternetSalesDetailsViewBO)component).isd_ModifiedAt = (System.DateTime)value;
                        break;
                    case InternetSalesDetailsViewBOFieldNames.isd_ModifiedBy_us_PK:
                        ((InternetSalesDetailsViewBO)component).isd_ModifiedBy_us_PK = (System.Int32)value;
                        break;
                    case InternetSalesDetailsViewBOFieldNames.isd_ModifiedBy_us_DisplayName:
                        ((InternetSalesDetailsViewBO)component).isd_ModifiedBy_us_DisplayName = (System.String)value;
                        break;
                    case InternetSalesDetailsViewBOFieldNames.isd_GrossTotalAmount:
                        ((InternetSalesDetailsViewBO)component).isd_GrossTotalAmount = (System.Decimal)value;
                        break;
                    case InternetSalesDetailsViewBOFieldNames.isd_is_loc_Description:
                        ((InternetSalesDetailsViewBO)component).isd_is_loc_Description = (System.String)value;
                        break;
                    case InternetSalesDetailsViewBOFieldNames.isd_FrontBackEndAmount:
                        ((InternetSalesDetailsViewBO)component).isd_FrontBackEndAmount = (System.Decimal)value;
                        break;
                    case InternetSalesDetailsViewBOFieldNames.isd_GrossCommissionAmount:
                        ((InternetSalesDetailsViewBO)component).isd_GrossCommissionAmount = (System.Decimal)value;
                        break;
                    case InternetSalesDetailsViewBOFieldNames.isd_NetCommissionAmount:
                        ((InternetSalesDetailsViewBO)component).isd_NetCommissionAmount = (System.Decimal)value;
                        break;
                    case InternetSalesDetailsViewBOFieldNames.isd_Source:
                        ((InternetSalesDetailsViewBO)component).isd_Source = (System.String)value;
                        break;
                    case InternetSalesDetailsViewBOFieldNames.isd_SourceType_dtfv_PK:
                        ((InternetSalesDetailsViewBO)component).isd_SourceType_dtfv_PK = (System.Int32)value;
                        break;
                    case InternetSalesDetailsViewBOFieldNames.isd_SourceType_dtfv_Description:
                        ((InternetSalesDetailsViewBO)component).isd_SourceType_dtfv_Description = (System.String)value;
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
