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
    partial class InternetSalesDetailsBO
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
            // InternetSalesDetailsBO
            // 
            businessParentRelationship1.ForeignKeyField = new string[] {
        "isd_is_PK"};
            businessParentRelationship1.ParentBusinessObjectType = "JAGManager.BusinessObjects.InternetSalesBO";
            businessParentRelationship1.ParentPrimaryKeyField = new string[] {
        "is_PK"};
            this.ParentRelationship = businessParentRelationship1;
            this.RowVersionOrTimestampColumn = "isd_RowVersion";
            this.UpdateConcurrencyType = MicroFour.StrataFrame.Data.ConcurrencyTypeOptions.OptimisticRowVersion;
            this.CheckRulesOnCurrentRow += new MicroFour.StrataFrame.Business.BusinessLayer.CheckRulesOnCurrentRowEventHandler(this.InternetSalesDetailsBO_CheckRulesOnCurrentRow);
            this.SetDefaultValues += new MicroFour.StrataFrame.Business.BusinessLayer.SetDefaultValuesEventHandler(this.InternetSalesDetailsBO_SetDefaultValues);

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
                return "[isd_PK],[isd_is_PK],[isd_Date],[isd_CustomerFirstName],[isd_CustomerLastName],[isd_NewUsedVehicle_dtfv_PK],[isd_VehicleYear],[isd_VehicleStockNumber],[isd_VehicleMake],[isd_VehicleModel],[isd_VehicleTrade],[isd_SalesPerson],[isd_DealNumber],[isd_FrontEndAmount],[isd_BackEndAmount],[isd_RollsAmount],[isd_GrossCommissionAmount],[isd_Source],[isd_SourceType_dtfv_PK],[isd_ADPSalesStatus_dtfv_PK],[isd_ApprovalStatus_dtfv_PK],[isd_Notes],[isd_CreatedAt],[isd_CreatedBy_us_PK],[isd_ModifiedAt],[isd_ModifiedBy_us_PK],[isd_RowVersion]";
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

        private static string[] _PrimaryKeyFields = new string[] { "isd_PK" };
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
                return "InternetSalesDetails";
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
new DataColumn("isd_GrossCommissionAmount", typeof(System.Decimal)),
new DataColumn("isd_Source", typeof(System.String)),
new DataColumn("isd_SourceType_dtfv_PK", typeof(System.Int32)),
new DataColumn("isd_ADPSalesStatus_dtfv_PK", typeof(System.Int32)),
new DataColumn("isd_ApprovalStatus_dtfv_PK", typeof(System.Int32)),
new DataColumn("isd_Notes", typeof(System.String)),
new DataColumn("isd_CreatedAt", typeof(System.DateTime)),
new DataColumn("isd_CreatedBy_us_PK", typeof(System.Int32)),
new DataColumn("isd_ModifiedAt", typeof(System.DateTime)),
new DataColumn("isd_ModifiedBy_us_PK", typeof(System.Int32)),
new DataColumn("isd_RowVersion", typeof(System.Int32))};
        }

        /// <summary>
        /// Adds a broken rule to the business object's collection
        /// </summary>
        protected void AddBrokenRule(InternetSalesDetailsBOFieldNames Field, string ErrorMessage)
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
        protected void AddBrokenRuleByKey(InternetSalesDetailsBOFieldNames Field, string ErrorMessageKey)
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
        /// Sales Date
        /// </summary>
        [Browsable(false),
         BusinessFieldDisplayInEditor(),
         Description("Sales Date"),
         DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
        public System.DateTime isd_Date
        {
            get
            {
                object loValue;
                loValue = this.CurrentRow["isd_Date"];
                if (loValue == DBNull.Value)
                {
                    return new DateTime(1800, 1, 1);
                }
                else
                {
                    return (System.DateTime)loValue;
                }
            }
            set
            {
                if (value != new DateTime(1800, 1, 1))
                {
                    this.CurrentRow["isd_Date"] = value;
                }
                else
                {
                    this.CurrentRow["isd_Date"] = DBNull.Value;
                }
            }
        }

        /// <summary>
        /// Customer First Name
        /// </summary>
        [Browsable(false),
         BusinessFieldDisplayInEditor(),
         Description("Customer First Name"),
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
        /// Customer Last Name
        /// </summary>
        [Browsable(false),
         BusinessFieldDisplayInEditor(),
         Description("Customer Last Name"),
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
        /// New/Used Vehicle ID
        /// </summary>
        [Browsable(false),
         BusinessFieldDisplayInEditor(),
         Description("New/Used Vehicle ID"),
         DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
        public System.Int32 isd_NewUsedVehicle_dtfv_PK
        {
            get
            {
                object loValue;
                loValue = this.CurrentRow["isd_NewUsedVehicle_dtfv_PK"];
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
                    this.CurrentRow["isd_NewUsedVehicle_dtfv_PK"] = value;
                }
                else
                {
                    this.CurrentRow["isd_NewUsedVehicle_dtfv_PK"] = DBNull.Value;
                }
            }
        }

        /// <summary>
        /// Vehicle Year
        /// </summary>
        [Browsable(false),
         BusinessFieldDisplayInEditor(),
         Description("Vehicle Year"),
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
        /// Vehicle Stock Number
        /// </summary>
        [Browsable(false),
         BusinessFieldDisplayInEditor(),
         Description("Vehicle Stock Number"),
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
        /// Vehicle Make
        /// </summary>
        [Browsable(false),
         BusinessFieldDisplayInEditor(),
         Description("Vehicle Make"),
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
        /// Vehilce Model
        /// </summary>
        [Browsable(false),
         BusinessFieldDisplayInEditor(),
         Description("Vehilce Model"),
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
        /// Vehicle Trade
        /// </summary>
        [Browsable(false),
         BusinessFieldDisplayInEditor(),
         Description("Vehicle Trade"),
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
        /// Sales Person
        /// </summary>
        [Browsable(false),
         BusinessFieldDisplayInEditor(),
         Description("Sales Person"),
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
        /// Deal Number
        /// </summary>
        [Browsable(false),
         BusinessFieldDisplayInEditor(),
         Description("Deal Number"),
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
        /// Front End Amount
        /// </summary>
        [Browsable(false),
         BusinessFieldDisplayInEditor(),
         Description("Front End Amount"),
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
        /// Back End Amount
        /// </summary>
        [Browsable(false),
         BusinessFieldDisplayInEditor(),
         Description("Back End Amount"),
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
        /// Rolls Amount
        /// </summary>
        [Browsable(false),
         BusinessFieldDisplayInEditor(),
         Description("Rolls Amount"),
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
        /// Source
        /// </summary>
        [Browsable(false),
         BusinessFieldDisplayInEditor(),
         Description("Source"),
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
        /// Source Type
        /// </summary>
        [Browsable(false),
         BusinessFieldDisplayInEditor(),
         Description("Source Type"),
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
        /// ADP Sales Status ID
        /// </summary>
        [Browsable(false),
         BusinessFieldDisplayInEditor(),
         Description("ADP Sales Status ID"),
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
        /// Approval Status ID
        /// </summary>
        [Browsable(false),
         BusinessFieldDisplayInEditor(),
         Description("Approval Status ID"),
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
        /// Notes
        /// </summary>
        [Browsable(false),
         BusinessFieldDisplayInEditor(),
         Description("Notes"),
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
        /// isd_RowVersion
        /// </summary>
        [Browsable(false),
         BusinessFieldDisplayInEditor(),
         Description("isd_RowVersion"),
         DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
        public System.Int32 isd_RowVersion
        {
            get
            {
                return (System.Int32)this.CurrentRow["isd_RowVersion"];
            }
            set
            {
                this.CurrentRow["isd_RowVersion"] = value;
            }
        }

        #endregion

        #region Field Property Events

        #endregion

        #region Nested Types & Field Security

        /// <summary>
        /// Contains all of the field names that belong to the business object.
        /// </summary>
        public enum InternetSalesDetailsBOFieldNames
        {
            isd_PK,
            isd_is_PK,
            isd_Date,
            isd_CustomerFirstName,
            isd_CustomerLastName,
            isd_NewUsedVehicle_dtfv_PK,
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
            isd_GrossCommissionAmount,
            isd_Source,
            isd_SourceType_dtfv_PK,
            isd_ADPSalesStatus_dtfv_PK,
            isd_ApprovalStatus_dtfv_PK,
            isd_Notes,
            isd_CreatedAt,
            isd_CreatedBy_us_PK,
            isd_ModifiedAt,
            isd_ModifiedBy_us_PK,
            isd_RowVersion,
            CUSTOM_FIELD
        }

        /// <summary>
        /// Gets the System.Type of the enumeration that contains the field names for the business object.
        /// </summary>
        public override System.Type GetFieldEnumType()
        {
            return typeof(InternetSalesDetailsBOFieldNames);
        }

        /// <summary>
        /// Creates a new CheckFieldSecurityEventArgs object that can be used with this business object type.
        /// </summary>
        protected override CheckFieldSecurityEventArgsBase CreateNewFieldSecurityEventArgs(System.Enum Field, string CustomField, string PermissionKey, PermissionInfo Perm)
        {
            return new CheckFieldSecurityEventArgs<InternetSalesDetailsBOFieldNames>(Field, CustomField, PermissionKey, Perm);
        }

        /// <summary>
        /// Describes a method that will handle the CheckFieldScurity event.
        /// </summary>
        public delegate void CheckFieldSecurityEventHandler(object sender, CheckFieldSecurityEventArgs<InternetSalesDetailsBOFieldNames> e);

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
                this.CheckFieldSecurity(this, (CheckFieldSecurityEventArgs<InternetSalesDetailsBOFieldNames>)e);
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
        /// Initializes the static members of the InternetSalesDetailsBO class.
        /// </summary>
        static InternetSalesDetailsBO()
        {
            //-- Create the new shared dictionary and populate it with an 
            //   instance of each property descriptor
            _PropertyDescriptors = new PropertyDescriptorDictionary(32);
            _PropertyDescriptors.Add("isd_PK", new FieldDescriptor(InternetSalesDetailsBOFieldNames.isd_PK, typeof(System.Int32)));
            _PropertyDescriptors.Add("isd_is_PK", new FieldDescriptor(InternetSalesDetailsBOFieldNames.isd_is_PK, typeof(System.Int32)));
            _PropertyDescriptors.Add("isd_Date", new FieldDescriptor(InternetSalesDetailsBOFieldNames.isd_Date, typeof(System.DateTime)));
            _PropertyDescriptors.Add("isd_CustomerFirstName", new FieldDescriptor(InternetSalesDetailsBOFieldNames.isd_CustomerFirstName, typeof(System.String)));
            _PropertyDescriptors.Add("isd_CustomerLastName", new FieldDescriptor(InternetSalesDetailsBOFieldNames.isd_CustomerLastName, typeof(System.String)));
            _PropertyDescriptors.Add("isd_NewUsedVehicle_dtfv_PK", new FieldDescriptor(InternetSalesDetailsBOFieldNames.isd_NewUsedVehicle_dtfv_PK, typeof(System.Int32)));
            _PropertyDescriptors.Add("isd_VehicleYear", new FieldDescriptor(InternetSalesDetailsBOFieldNames.isd_VehicleYear, typeof(System.String)));
            _PropertyDescriptors.Add("isd_VehicleStockNumber", new FieldDescriptor(InternetSalesDetailsBOFieldNames.isd_VehicleStockNumber, typeof(System.String)));
            _PropertyDescriptors.Add("isd_VehicleMake", new FieldDescriptor(InternetSalesDetailsBOFieldNames.isd_VehicleMake, typeof(System.String)));
            _PropertyDescriptors.Add("isd_VehicleModel", new FieldDescriptor(InternetSalesDetailsBOFieldNames.isd_VehicleModel, typeof(System.String)));
            _PropertyDescriptors.Add("isd_VehicleTrade", new FieldDescriptor(InternetSalesDetailsBOFieldNames.isd_VehicleTrade, typeof(System.String)));
            _PropertyDescriptors.Add("isd_SalesPerson", new FieldDescriptor(InternetSalesDetailsBOFieldNames.isd_SalesPerson, typeof(System.String)));
            _PropertyDescriptors.Add("isd_DealNumber", new FieldDescriptor(InternetSalesDetailsBOFieldNames.isd_DealNumber, typeof(System.String)));
            _PropertyDescriptors.Add("isd_FrontEndAmount", new FieldDescriptor(InternetSalesDetailsBOFieldNames.isd_FrontEndAmount, typeof(System.Decimal)));
            _PropertyDescriptors.Add("isd_BackEndAmount", new FieldDescriptor(InternetSalesDetailsBOFieldNames.isd_BackEndAmount, typeof(System.Decimal)));
            _PropertyDescriptors.Add("isd_RollsAmount", new FieldDescriptor(InternetSalesDetailsBOFieldNames.isd_RollsAmount, typeof(System.Decimal)));
            _PropertyDescriptors.Add("isd_GrossCommissionAmount", new FieldDescriptor(InternetSalesDetailsBOFieldNames.isd_GrossCommissionAmount, typeof(System.Decimal)));
            _PropertyDescriptors.Add("isd_Source", new FieldDescriptor(InternetSalesDetailsBOFieldNames.isd_Source, typeof(System.String)));
            _PropertyDescriptors.Add("isd_SourceType_dtfv_PK", new FieldDescriptor(InternetSalesDetailsBOFieldNames.isd_SourceType_dtfv_PK, typeof(System.Int32)));
            _PropertyDescriptors.Add("isd_ADPSalesStatus_dtfv_PK", new FieldDescriptor(InternetSalesDetailsBOFieldNames.isd_ADPSalesStatus_dtfv_PK, typeof(System.Int32)));
            _PropertyDescriptors.Add("isd_ApprovalStatus_dtfv_PK", new FieldDescriptor(InternetSalesDetailsBOFieldNames.isd_ApprovalStatus_dtfv_PK, typeof(System.Int32)));
            _PropertyDescriptors.Add("isd_Notes", new FieldDescriptor(InternetSalesDetailsBOFieldNames.isd_Notes, typeof(System.String)));
            _PropertyDescriptors.Add("isd_CreatedAt", new FieldDescriptor(InternetSalesDetailsBOFieldNames.isd_CreatedAt, typeof(System.DateTime)));
            _PropertyDescriptors.Add("isd_CreatedBy_us_PK", new FieldDescriptor(InternetSalesDetailsBOFieldNames.isd_CreatedBy_us_PK, typeof(System.Int32)));
            _PropertyDescriptors.Add("isd_ModifiedAt", new FieldDescriptor(InternetSalesDetailsBOFieldNames.isd_ModifiedAt, typeof(System.DateTime)));
            _PropertyDescriptors.Add("isd_ModifiedBy_us_PK", new FieldDescriptor(InternetSalesDetailsBOFieldNames.isd_ModifiedBy_us_PK, typeof(System.Int32)));
            _PropertyDescriptors.Add("isd_RowVersion", new FieldDescriptor(InternetSalesDetailsBOFieldNames.isd_RowVersion, typeof(System.Int32)));

            _AllFieldsList = new List<string>(27);
            _AllFieldsList.Add("isd_PK");
            _AllFieldsList.Add("isd_is_PK");
            _AllFieldsList.Add("isd_Date");
            _AllFieldsList.Add("isd_CustomerFirstName");
            _AllFieldsList.Add("isd_CustomerLastName");
            _AllFieldsList.Add("isd_NewUsedVehicle_dtfv_PK");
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
            _AllFieldsList.Add("isd_GrossCommissionAmount");
            _AllFieldsList.Add("isd_Source");
            _AllFieldsList.Add("isd_SourceType_dtfv_PK");
            _AllFieldsList.Add("isd_ADPSalesStatus_dtfv_PK");
            _AllFieldsList.Add("isd_ApprovalStatus_dtfv_PK");
            _AllFieldsList.Add("isd_Notes");
            _AllFieldsList.Add("isd_CreatedAt");
            _AllFieldsList.Add("isd_CreatedBy_us_PK");
            _AllFieldsList.Add("isd_ModifiedAt");
            _AllFieldsList.Add("isd_ModifiedBy_us_PK");
            _AllFieldsList.Add("isd_RowVersion");

            _FieldDbTypes = new Dictionary<string, DbType>(27);
            _FieldDbTypes.Add("isd_PK", DbType.Int32);
            _FieldDbTypes.Add("isd_is_PK", DbType.Int32);
            _FieldDbTypes.Add("isd_Date", DbType.DateTime);
            _FieldDbTypes.Add("isd_CustomerFirstName", DbType.String);
            _FieldDbTypes.Add("isd_CustomerLastName", DbType.String);
            _FieldDbTypes.Add("isd_NewUsedVehicle_dtfv_PK", DbType.Int32);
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
            _FieldDbTypes.Add("isd_GrossCommissionAmount", DbType.Currency);
            _FieldDbTypes.Add("isd_Source", DbType.String);
            _FieldDbTypes.Add("isd_SourceType_dtfv_PK", DbType.Int32);
            _FieldDbTypes.Add("isd_ADPSalesStatus_dtfv_PK", DbType.Int32);
            _FieldDbTypes.Add("isd_ApprovalStatus_dtfv_PK", DbType.Int32);
            _FieldDbTypes.Add("isd_Notes", DbType.String);
            _FieldDbTypes.Add("isd_CreatedAt", DbType.DateTime);
            _FieldDbTypes.Add("isd_CreatedBy_us_PK", DbType.Int32);
            _FieldDbTypes.Add("isd_ModifiedAt", DbType.DateTime);
            _FieldDbTypes.Add("isd_ModifiedBy_us_PK", DbType.Int32);
            _FieldDbTypes.Add("isd_RowVersion", DbType.Int32);

            _FieldEnums = new BusinessLayerFieldEnumDictionary(28);
            _FieldEnums.Add("isd_PK", InternetSalesDetailsBOFieldNames.isd_PK);
            _FieldEnums.Add("isd_is_PK", InternetSalesDetailsBOFieldNames.isd_is_PK);
            _FieldEnums.Add("isd_Date", InternetSalesDetailsBOFieldNames.isd_Date);
            _FieldEnums.Add("isd_CustomerFirstName", InternetSalesDetailsBOFieldNames.isd_CustomerFirstName);
            _FieldEnums.Add("isd_CustomerLastName", InternetSalesDetailsBOFieldNames.isd_CustomerLastName);
            _FieldEnums.Add("isd_NewUsedVehicle_dtfv_PK", InternetSalesDetailsBOFieldNames.isd_NewUsedVehicle_dtfv_PK);
            _FieldEnums.Add("isd_VehicleYear", InternetSalesDetailsBOFieldNames.isd_VehicleYear);
            _FieldEnums.Add("isd_VehicleStockNumber", InternetSalesDetailsBOFieldNames.isd_VehicleStockNumber);
            _FieldEnums.Add("isd_VehicleMake", InternetSalesDetailsBOFieldNames.isd_VehicleMake);
            _FieldEnums.Add("isd_VehicleModel", InternetSalesDetailsBOFieldNames.isd_VehicleModel);
            _FieldEnums.Add("isd_VehicleTrade", InternetSalesDetailsBOFieldNames.isd_VehicleTrade);
            _FieldEnums.Add("isd_SalesPerson", InternetSalesDetailsBOFieldNames.isd_SalesPerson);
            _FieldEnums.Add("isd_DealNumber", InternetSalesDetailsBOFieldNames.isd_DealNumber);
            _FieldEnums.Add("isd_FrontEndAmount", InternetSalesDetailsBOFieldNames.isd_FrontEndAmount);
            _FieldEnums.Add("isd_BackEndAmount", InternetSalesDetailsBOFieldNames.isd_BackEndAmount);
            _FieldEnums.Add("isd_RollsAmount", InternetSalesDetailsBOFieldNames.isd_RollsAmount);
            _FieldEnums.Add("isd_GrossCommissionAmount", InternetSalesDetailsBOFieldNames.isd_GrossCommissionAmount);
            _FieldEnums.Add("isd_Source", InternetSalesDetailsBOFieldNames.isd_Source);
            _FieldEnums.Add("isd_SourceType_dtfv_PK", InternetSalesDetailsBOFieldNames.isd_SourceType_dtfv_PK);
            _FieldEnums.Add("isd_ADPSalesStatus_dtfv_PK", InternetSalesDetailsBOFieldNames.isd_ADPSalesStatus_dtfv_PK);
            _FieldEnums.Add("isd_ApprovalStatus_dtfv_PK", InternetSalesDetailsBOFieldNames.isd_ApprovalStatus_dtfv_PK);
            _FieldEnums.Add("isd_Notes", InternetSalesDetailsBOFieldNames.isd_Notes);
            _FieldEnums.Add("isd_CreatedAt", InternetSalesDetailsBOFieldNames.isd_CreatedAt);
            _FieldEnums.Add("isd_CreatedBy_us_PK", InternetSalesDetailsBOFieldNames.isd_CreatedBy_us_PK);
            _FieldEnums.Add("isd_ModifiedAt", InternetSalesDetailsBOFieldNames.isd_ModifiedAt);
            _FieldEnums.Add("isd_ModifiedBy_us_PK", InternetSalesDetailsBOFieldNames.isd_ModifiedBy_us_PK);
            _FieldEnums.Add("isd_RowVersion", InternetSalesDetailsBOFieldNames.isd_RowVersion);
            _FieldEnums.Add("CUSTOM_FIELD", InternetSalesDetailsBOFieldNames.CUSTOM_FIELD);

            _FieldLengths = new Dictionary<string, int>(27);
            _FieldLengths.Add("isd_PK", 0);
            _FieldLengths.Add("isd_is_PK", 0);
            _FieldLengths.Add("isd_Date", 0);
            _FieldLengths.Add("isd_CustomerFirstName", 50);
            _FieldLengths.Add("isd_CustomerLastName", 50);
            _FieldLengths.Add("isd_NewUsedVehicle_dtfv_PK", 0);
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
            _FieldLengths.Add("isd_GrossCommissionAmount", 0);
            _FieldLengths.Add("isd_Source", 50);
            _FieldLengths.Add("isd_SourceType_dtfv_PK", 0);
            _FieldLengths.Add("isd_ADPSalesStatus_dtfv_PK", 0);
            _FieldLengths.Add("isd_ApprovalStatus_dtfv_PK", 0);
            _FieldLengths.Add("isd_Notes", 200);
            _FieldLengths.Add("isd_CreatedAt", 0);
            _FieldLengths.Add("isd_CreatedBy_us_PK", 0);
            _FieldLengths.Add("isd_ModifiedAt", 0);
            _FieldLengths.Add("isd_ModifiedBy_us_PK", 0);
            _FieldLengths.Add("isd_RowVersion", 0);

            _FieldNativeDbTypes = new Dictionary<string, int>(27);
            _FieldNativeDbTypes.Add("isd_PK", (int)System.Data.SqlDbType.Int);
            _FieldNativeDbTypes.Add("isd_is_PK", (int)System.Data.SqlDbType.Int);
            _FieldNativeDbTypes.Add("isd_Date", (int)System.Data.SqlDbType.DateTime);
            _FieldNativeDbTypes.Add("isd_CustomerFirstName", (int)System.Data.SqlDbType.NVarChar);
            _FieldNativeDbTypes.Add("isd_CustomerLastName", (int)System.Data.SqlDbType.NVarChar);
            _FieldNativeDbTypes.Add("isd_NewUsedVehicle_dtfv_PK", (int)System.Data.SqlDbType.Int);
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
            _FieldNativeDbTypes.Add("isd_GrossCommissionAmount", (int)System.Data.SqlDbType.Money);
            _FieldNativeDbTypes.Add("isd_Source", (int)System.Data.SqlDbType.NVarChar);
            _FieldNativeDbTypes.Add("isd_SourceType_dtfv_PK", (int)System.Data.SqlDbType.Int);
            _FieldNativeDbTypes.Add("isd_ADPSalesStatus_dtfv_PK", (int)System.Data.SqlDbType.Int);
            _FieldNativeDbTypes.Add("isd_ApprovalStatus_dtfv_PK", (int)System.Data.SqlDbType.Int);
            _FieldNativeDbTypes.Add("isd_Notes", (int)System.Data.SqlDbType.NVarChar);
            _FieldNativeDbTypes.Add("isd_CreatedAt", (int)System.Data.SqlDbType.DateTime);
            _FieldNativeDbTypes.Add("isd_CreatedBy_us_PK", (int)System.Data.SqlDbType.Int);
            _FieldNativeDbTypes.Add("isd_ModifiedAt", (int)System.Data.SqlDbType.DateTime);
            _FieldNativeDbTypes.Add("isd_ModifiedBy_us_PK", (int)System.Data.SqlDbType.Int);
            _FieldNativeDbTypes.Add("isd_RowVersion", (int)System.Data.SqlDbType.Int);

            _FieldPermissionKeys = new Dictionary<string, string>(27);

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
        /// A PropertyDescriptor class used to Get and Set the value of fields within the InternetSalesDetailsBO business object.
        /// </summary>
        private class FieldDescriptor :
        MicroFour.StrataFrame.Business.FieldPropertyDescriptor<InternetSalesDetailsBOFieldNames>
        {
            public FieldDescriptor(InternetSalesDetailsBOFieldNames field, Type fieldType) :
                base(field, fieldType) { }
            private static Type _ComponentType = typeof(InternetSalesDetailsBO);
            public override object GetValue(object component)
            {
                switch (this.Field)
                {
                    case InternetSalesDetailsBOFieldNames.isd_PK:
                        return ((InternetSalesDetailsBO)component).isd_PK;
                    case InternetSalesDetailsBOFieldNames.isd_is_PK:
                        return ((InternetSalesDetailsBO)component).isd_is_PK;
                    case InternetSalesDetailsBOFieldNames.isd_Date:
                        return ((InternetSalesDetailsBO)component).isd_Date;
                    case InternetSalesDetailsBOFieldNames.isd_CustomerFirstName:
                        return ((InternetSalesDetailsBO)component).isd_CustomerFirstName;
                    case InternetSalesDetailsBOFieldNames.isd_CustomerLastName:
                        return ((InternetSalesDetailsBO)component).isd_CustomerLastName;
                    case InternetSalesDetailsBOFieldNames.isd_NewUsedVehicle_dtfv_PK:
                        return ((InternetSalesDetailsBO)component).isd_NewUsedVehicle_dtfv_PK;
                    case InternetSalesDetailsBOFieldNames.isd_VehicleYear:
                        return ((InternetSalesDetailsBO)component).isd_VehicleYear;
                    case InternetSalesDetailsBOFieldNames.isd_VehicleStockNumber:
                        return ((InternetSalesDetailsBO)component).isd_VehicleStockNumber;
                    case InternetSalesDetailsBOFieldNames.isd_VehicleMake:
                        return ((InternetSalesDetailsBO)component).isd_VehicleMake;
                    case InternetSalesDetailsBOFieldNames.isd_VehicleModel:
                        return ((InternetSalesDetailsBO)component).isd_VehicleModel;
                    case InternetSalesDetailsBOFieldNames.isd_VehicleTrade:
                        return ((InternetSalesDetailsBO)component).isd_VehicleTrade;
                    case InternetSalesDetailsBOFieldNames.isd_SalesPerson:
                        return ((InternetSalesDetailsBO)component).isd_SalesPerson;
                    case InternetSalesDetailsBOFieldNames.isd_DealNumber:
                        return ((InternetSalesDetailsBO)component).isd_DealNumber;
                    case InternetSalesDetailsBOFieldNames.isd_FrontEndAmount:
                        return ((InternetSalesDetailsBO)component).isd_FrontEndAmount;
                    case InternetSalesDetailsBOFieldNames.isd_BackEndAmount:
                        return ((InternetSalesDetailsBO)component).isd_BackEndAmount;
                    case InternetSalesDetailsBOFieldNames.isd_RollsAmount:
                        return ((InternetSalesDetailsBO)component).isd_RollsAmount;
                    case InternetSalesDetailsBOFieldNames.isd_GrossCommissionAmount:
                        return ((InternetSalesDetailsBO)component).isd_GrossCommissionAmount;
                    case InternetSalesDetailsBOFieldNames.isd_Source:
                        return ((InternetSalesDetailsBO)component).isd_Source;
                    case InternetSalesDetailsBOFieldNames.isd_SourceType_dtfv_PK:
                        return ((InternetSalesDetailsBO)component).isd_SourceType_dtfv_PK;
                    case InternetSalesDetailsBOFieldNames.isd_ADPSalesStatus_dtfv_PK:
                        return ((InternetSalesDetailsBO)component).isd_ADPSalesStatus_dtfv_PK;
                    case InternetSalesDetailsBOFieldNames.isd_ApprovalStatus_dtfv_PK:
                        return ((InternetSalesDetailsBO)component).isd_ApprovalStatus_dtfv_PK;
                    case InternetSalesDetailsBOFieldNames.isd_Notes:
                        return ((InternetSalesDetailsBO)component).isd_Notes;
                    case InternetSalesDetailsBOFieldNames.isd_CreatedAt:
                        return ((InternetSalesDetailsBO)component).isd_CreatedAt;
                    case InternetSalesDetailsBOFieldNames.isd_CreatedBy_us_PK:
                        return ((InternetSalesDetailsBO)component).isd_CreatedBy_us_PK;
                    case InternetSalesDetailsBOFieldNames.isd_ModifiedAt:
                        return ((InternetSalesDetailsBO)component).isd_ModifiedAt;
                    case InternetSalesDetailsBOFieldNames.isd_ModifiedBy_us_PK:
                        return ((InternetSalesDetailsBO)component).isd_ModifiedBy_us_PK;
                    case InternetSalesDetailsBOFieldNames.isd_RowVersion:
                        return ((InternetSalesDetailsBO)component).isd_RowVersion;
                    default:
                        throw new BusinessLayerException("Field not supported.");
                }
            }
            public override void SetValue(object component, object value)
            {
                switch (this.Field)
                {
                    case InternetSalesDetailsBOFieldNames.isd_PK:
                        ((InternetSalesDetailsBO)component).isd_PK = (System.Int32)value;
                        break;
                    case InternetSalesDetailsBOFieldNames.isd_is_PK:
                        ((InternetSalesDetailsBO)component).isd_is_PK = (System.Int32)value;
                        break;
                    case InternetSalesDetailsBOFieldNames.isd_Date:
                        ((InternetSalesDetailsBO)component).isd_Date = (System.DateTime)value;
                        break;
                    case InternetSalesDetailsBOFieldNames.isd_CustomerFirstName:
                        ((InternetSalesDetailsBO)component).isd_CustomerFirstName = (System.String)value;
                        break;
                    case InternetSalesDetailsBOFieldNames.isd_CustomerLastName:
                        ((InternetSalesDetailsBO)component).isd_CustomerLastName = (System.String)value;
                        break;
                    case InternetSalesDetailsBOFieldNames.isd_NewUsedVehicle_dtfv_PK:
                        ((InternetSalesDetailsBO)component).isd_NewUsedVehicle_dtfv_PK = (System.Int32)value;
                        break;
                    case InternetSalesDetailsBOFieldNames.isd_VehicleYear:
                        ((InternetSalesDetailsBO)component).isd_VehicleYear = (System.String)value;
                        break;
                    case InternetSalesDetailsBOFieldNames.isd_VehicleStockNumber:
                        ((InternetSalesDetailsBO)component).isd_VehicleStockNumber = (System.String)value;
                        break;
                    case InternetSalesDetailsBOFieldNames.isd_VehicleMake:
                        ((InternetSalesDetailsBO)component).isd_VehicleMake = (System.String)value;
                        break;
                    case InternetSalesDetailsBOFieldNames.isd_VehicleModel:
                        ((InternetSalesDetailsBO)component).isd_VehicleModel = (System.String)value;
                        break;
                    case InternetSalesDetailsBOFieldNames.isd_VehicleTrade:
                        ((InternetSalesDetailsBO)component).isd_VehicleTrade = (System.String)value;
                        break;
                    case InternetSalesDetailsBOFieldNames.isd_SalesPerson:
                        ((InternetSalesDetailsBO)component).isd_SalesPerson = (System.String)value;
                        break;
                    case InternetSalesDetailsBOFieldNames.isd_DealNumber:
                        ((InternetSalesDetailsBO)component).isd_DealNumber = (System.String)value;
                        break;
                    case InternetSalesDetailsBOFieldNames.isd_FrontEndAmount:
                        ((InternetSalesDetailsBO)component).isd_FrontEndAmount = (System.Decimal)value;
                        break;
                    case InternetSalesDetailsBOFieldNames.isd_BackEndAmount:
                        ((InternetSalesDetailsBO)component).isd_BackEndAmount = (System.Decimal)value;
                        break;
                    case InternetSalesDetailsBOFieldNames.isd_RollsAmount:
                        ((InternetSalesDetailsBO)component).isd_RollsAmount = (System.Decimal)value;
                        break;
                    case InternetSalesDetailsBOFieldNames.isd_GrossCommissionAmount:
                        ((InternetSalesDetailsBO)component).isd_GrossCommissionAmount = (System.Decimal)value;
                        break;
                    case InternetSalesDetailsBOFieldNames.isd_Source:
                        ((InternetSalesDetailsBO)component).isd_Source = (System.String)value;
                        break;
                    case InternetSalesDetailsBOFieldNames.isd_SourceType_dtfv_PK:
                        ((InternetSalesDetailsBO)component).isd_SourceType_dtfv_PK = (System.Int32)value;
                        break;
                    case InternetSalesDetailsBOFieldNames.isd_ADPSalesStatus_dtfv_PK:
                        ((InternetSalesDetailsBO)component).isd_ADPSalesStatus_dtfv_PK = (System.Int32)value;
                        break;
                    case InternetSalesDetailsBOFieldNames.isd_ApprovalStatus_dtfv_PK:
                        ((InternetSalesDetailsBO)component).isd_ApprovalStatus_dtfv_PK = (System.Int32)value;
                        break;
                    case InternetSalesDetailsBOFieldNames.isd_Notes:
                        ((InternetSalesDetailsBO)component).isd_Notes = (System.String)value;
                        break;
                    case InternetSalesDetailsBOFieldNames.isd_CreatedAt:
                        ((InternetSalesDetailsBO)component).isd_CreatedAt = (System.DateTime)value;
                        break;
                    case InternetSalesDetailsBOFieldNames.isd_CreatedBy_us_PK:
                        ((InternetSalesDetailsBO)component).isd_CreatedBy_us_PK = (System.Int32)value;
                        break;
                    case InternetSalesDetailsBOFieldNames.isd_ModifiedAt:
                        ((InternetSalesDetailsBO)component).isd_ModifiedAt = (System.DateTime)value;
                        break;
                    case InternetSalesDetailsBOFieldNames.isd_ModifiedBy_us_PK:
                        ((InternetSalesDetailsBO)component).isd_ModifiedBy_us_PK = (System.Int32)value;
                        break;
                    case InternetSalesDetailsBOFieldNames.isd_RowVersion:
                        ((InternetSalesDetailsBO)component).isd_RowVersion = (System.Int32)value;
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
