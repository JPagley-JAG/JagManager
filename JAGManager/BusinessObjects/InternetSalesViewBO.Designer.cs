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
    partial class InternetSalesViewBO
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

            this.CheckRulesOnCurrentRow += new CheckRulesOnCurrentRowEventHandler(InternetSalesViewBO_CheckRulesOnCurrentRow);
            this.SetDefaultValues += new SetDefaultValuesEventHandler(InternetSalesViewBO_SetDefaultValues);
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
                return "[is_PK],[is_MonthDate],[is_loc_PK],[is_loc_Description],[is_Leads],[is_SubprimeLeads],[is_LeadsTotal],[is_Appointments],[is_AppointmentShows],[is_StoreSalesPercentage],[is_InboundCalls],[is_OutboundCalls],[is_ClosingRatioGoal],[is_AppointmentsSetRatioGoal],[is_AppointmentsShowRatioGoal],[is_AppointmentsSoldRatioGoal],[is_Notes],[is_CreatedAt],[is_CreatedBy_us_PK],[is_CreatedBy_us_DisplayName],[is_ModifiedAt],[is_ModifiedBy_us_PK],[is_ModifiedBy_us_DisplayName],[is_RowVersion],[is_MonthDateString]";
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
                return "InternetSalesView";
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
new DataColumn("is_PK", typeof(System.Int32)),
new DataColumn("is_MonthDate", typeof(System.DateTime)),
new DataColumn("is_loc_PK", typeof(System.Int32)),
new DataColumn("is_loc_Description", typeof(System.String)),
new DataColumn("is_Leads", typeof(System.Int32)),
new DataColumn("is_SubprimeLeads", typeof(System.Int32)),
new DataColumn("is_LeadsTotal", typeof(System.Int32)),
new DataColumn("is_Appointments", typeof(System.Int32)),
new DataColumn("is_AppointmentShows", typeof(System.Int32)),
new DataColumn("is_StoreSalesPercentage", typeof(System.Int32)),
new DataColumn("is_InboundCalls", typeof(System.Int32)),
new DataColumn("is_OutboundCalls", typeof(System.Int32)),
new DataColumn("is_ClosingRatioGoal", typeof(System.Int32)),
new DataColumn("is_AppointmentsSetRatioGoal", typeof(System.Int32)),
new DataColumn("is_AppointmentsShowRatioGoal", typeof(System.Int32)),
new DataColumn("is_AppointmentsSoldRatioGoal", typeof(System.Int32)),
new DataColumn("is_Notes", typeof(System.String)),
new DataColumn("is_CreatedAt", typeof(System.DateTime)),
new DataColumn("is_CreatedBy_us_PK", typeof(System.Int32)),
new DataColumn("is_CreatedBy_us_DisplayName", typeof(System.String)),
new DataColumn("is_ModifiedAt", typeof(System.DateTime)),
new DataColumn("is_ModifiedBy_us_PK", typeof(System.Int32)),
new DataColumn("is_ModifiedBy_us_DisplayName", typeof(System.String)),
new DataColumn("is_RowVersion", typeof(System.Int32)),
new DataColumn("is_MonthDateString", typeof(System.String))};
        }

        /// <summary>
        /// Adds a broken rule to the business object's collection
        /// </summary>
        protected void AddBrokenRule(InternetSalesViewBOFieldNames Field, string ErrorMessage)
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
        protected void AddBrokenRuleByKey(InternetSalesViewBOFieldNames Field, string ErrorMessageKey)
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
        /// is_PK
        /// </summary>
        [Browsable(false),
         BusinessFieldDisplayInEditor(),
         Description("is_PK"),
         DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
        public System.Int32 is_PK
        {
            get
            {
                return (System.Int32)this.CurrentRow["is_PK"];
            }
            set
            {
                this.CurrentRow["is_PK"] = value;
            }
        }

        /// <summary>
        /// is_MonthDate
        /// </summary>
        [Browsable(false),
         BusinessFieldDisplayInEditor(),
         Description("is_MonthDate"),
         DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
        public System.DateTime is_MonthDate
        {
            get
            {
                object loValue;
                loValue = this.CurrentRow["is_MonthDate"];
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
                    this.CurrentRow["is_MonthDate"] = value;
                }
                else
                {
                    this.CurrentRow["is_MonthDate"] = DBNull.Value;
                }
            }
        }

        /// <summary>
        /// is_loc_PK
        /// </summary>
        [Browsable(false),
         BusinessFieldDisplayInEditor(),
         Description("is_loc_PK"),
         DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
        public System.Int32 is_loc_PK
        {
            get
            {
                object loValue;
                loValue = this.CurrentRow["is_loc_PK"];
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
                    this.CurrentRow["is_loc_PK"] = value;
                }
                else
                {
                    this.CurrentRow["is_loc_PK"] = DBNull.Value;
                }
            }
        }

        /// <summary>
        /// is_loc_Description
        /// </summary>
        [Browsable(false),
         BusinessFieldDisplayInEditor(),
         Description("is_loc_Description"),
         DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
        public System.String is_loc_Description
        {
            get
            {
                object loValue;
                loValue = this.CurrentRow["is_loc_Description"];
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
                    this.CurrentRow["is_loc_Description"] = value;
                }
                else
                {
                    this.CurrentRow["is_loc_Description"] = DBNull.Value;
                }
            }
        }

        /// <summary>
        /// is_Leads
        /// </summary>
        [Browsable(false),
         BusinessFieldDisplayInEditor(),
         Description("is_Leads"),
         DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
        public System.Int32 is_Leads
        {
            get
            {
                object loValue;
                loValue = this.CurrentRow["is_Leads"];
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
                    this.CurrentRow["is_Leads"] = value;
                }
                else
                {
                    this.CurrentRow["is_Leads"] = DBNull.Value;
                }
            }
        }

        /// <summary>
        /// is_SubprimeLeads
        /// </summary>
        [Browsable(false),
         BusinessFieldDisplayInEditor(),
         Description("is_SubprimeLeads"),
         DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
        public System.Int32 is_SubprimeLeads
        {
            get
            {
                object loValue;
                loValue = this.CurrentRow["is_SubprimeLeads"];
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
                    this.CurrentRow["is_SubprimeLeads"] = value;
                }
                else
                {
                    this.CurrentRow["is_SubprimeLeads"] = DBNull.Value;
                }
            }
        }

        /// <summary>
        /// is_LeadsTotal
        /// </summary>
        [Browsable(false),
         BusinessFieldDisplayInEditor(),
         Description("is_LeadsTotal"),
         DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
        public System.Int32 is_LeadsTotal
        {
            get
            {
                return (System.Int32)this.CurrentRow["is_LeadsTotal"];
            }
            set
            {
                this.CurrentRow["is_LeadsTotal"] = value;
            }
        }

        /// <summary>
        /// is_Appointments
        /// </summary>
        [Browsable(false),
         BusinessFieldDisplayInEditor(),
         Description("is_Appointments"),
         DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
        public System.Int32 is_Appointments
        {
            get
            {
                object loValue;
                loValue = this.CurrentRow["is_Appointments"];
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
                    this.CurrentRow["is_Appointments"] = value;
                }
                else
                {
                    this.CurrentRow["is_Appointments"] = DBNull.Value;
                }
            }
        }

        /// <summary>
        /// is_AppointmentShows
        /// </summary>
        [Browsable(false),
         BusinessFieldDisplayInEditor(),
         Description("is_AppointmentShows"),
         DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
        public System.Int32 is_AppointmentShows
        {
            get
            {
                object loValue;
                loValue = this.CurrentRow["is_AppointmentShows"];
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
                    this.CurrentRow["is_AppointmentShows"] = value;
                }
                else
                {
                    this.CurrentRow["is_AppointmentShows"] = DBNull.Value;
                }
            }
        }

        /// <summary>
        /// is_StoreSalesPercentage
        /// </summary>
        [Browsable(false),
         BusinessFieldDisplayInEditor(),
         Description("is_StoreSalesPercentage"),
         DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
        public System.Int32 is_StoreSalesPercentage
        {
            get
            {
                object loValue;
                loValue = this.CurrentRow["is_StoreSalesPercentage"];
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
                    this.CurrentRow["is_StoreSalesPercentage"] = value;
                }
                else
                {
                    this.CurrentRow["is_StoreSalesPercentage"] = DBNull.Value;
                }
            }
        }

        /// <summary>
        /// is_InboundCalls
        /// </summary>
        [Browsable(false),
         BusinessFieldDisplayInEditor(),
         Description("is_InboundCalls"),
         DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
        public System.Int32 is_InboundCalls
        {
            get
            {
                object loValue;
                loValue = this.CurrentRow["is_InboundCalls"];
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
                    this.CurrentRow["is_InboundCalls"] = value;
                }
                else
                {
                    this.CurrentRow["is_InboundCalls"] = DBNull.Value;
                }
            }
        }

        /// <summary>
        /// is_OutboundCalls
        /// </summary>
        [Browsable(false),
         BusinessFieldDisplayInEditor(),
         Description("is_OutboundCalls"),
         DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
        public System.Int32 is_OutboundCalls
        {
            get
            {
                object loValue;
                loValue = this.CurrentRow["is_OutboundCalls"];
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
                    this.CurrentRow["is_OutboundCalls"] = value;
                }
                else
                {
                    this.CurrentRow["is_OutboundCalls"] = DBNull.Value;
                }
            }
        }

        /// <summary>
        /// is_ClosingRatioGoal
        /// </summary>
        [Browsable(false),
         BusinessFieldDisplayInEditor(),
         Description("is_ClosingRatioGoal"),
         DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
        public System.Int32 is_ClosingRatioGoal
        {
            get
            {
                object loValue;
                loValue = this.CurrentRow["is_ClosingRatioGoal"];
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
                    this.CurrentRow["is_ClosingRatioGoal"] = value;
                }
                else
                {
                    this.CurrentRow["is_ClosingRatioGoal"] = DBNull.Value;
                }
            }
        }

        /// <summary>
        /// is_AppointmentsSetRatioGoal
        /// </summary>
        [Browsable(false),
         BusinessFieldDisplayInEditor(),
         Description("is_AppointmentsSetRatioGoal"),
         DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
        public System.Int32 is_AppointmentsSetRatioGoal
        {
            get
            {
                object loValue;
                loValue = this.CurrentRow["is_AppointmentsSetRatioGoal"];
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
                    this.CurrentRow["is_AppointmentsSetRatioGoal"] = value;
                }
                else
                {
                    this.CurrentRow["is_AppointmentsSetRatioGoal"] = DBNull.Value;
                }
            }
        }

        /// <summary>
        /// is_AppointmentsShowRatioGoal
        /// </summary>
        [Browsable(false),
         BusinessFieldDisplayInEditor(),
         Description("is_AppointmentsShowRatioGoal"),
         DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
        public System.Int32 is_AppointmentsShowRatioGoal
        {
            get
            {
                object loValue;
                loValue = this.CurrentRow["is_AppointmentsShowRatioGoal"];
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
                    this.CurrentRow["is_AppointmentsShowRatioGoal"] = value;
                }
                else
                {
                    this.CurrentRow["is_AppointmentsShowRatioGoal"] = DBNull.Value;
                }
            }
        }

        /// <summary>
        /// is_AppointmentsSoldRatioGoal
        /// </summary>
        [Browsable(false),
         BusinessFieldDisplayInEditor(),
         Description("is_AppointmentsSoldRatioGoal"),
         DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
        public System.Int32 is_AppointmentsSoldRatioGoal
        {
            get
            {
                object loValue;
                loValue = this.CurrentRow["is_AppointmentsSoldRatioGoal"];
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
                    this.CurrentRow["is_AppointmentsSoldRatioGoal"] = value;
                }
                else
                {
                    this.CurrentRow["is_AppointmentsSoldRatioGoal"] = DBNull.Value;
                }
            }
        }

        /// <summary>
        /// is_Notes
        /// </summary>
        [Browsable(false),
         BusinessFieldDisplayInEditor(),
         Description("is_Notes"),
         DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
        public System.String is_Notes
        {
            get
            {
                object loValue;
                loValue = this.CurrentRow["is_Notes"];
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
                    this.CurrentRow["is_Notes"] = value;
                }
                else
                {
                    this.CurrentRow["is_Notes"] = DBNull.Value;
                }
            }
        }

        /// <summary>
        /// is_CreatedAt
        /// </summary>
        [Browsable(false),
         BusinessFieldDisplayInEditor(),
         Description("is_CreatedAt"),
         DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
        public System.DateTime is_CreatedAt
        {
            get
            {
                return (System.DateTime)this.CurrentRow["is_CreatedAt"];
            }
            set
            {
                this.CurrentRow["is_CreatedAt"] = value;
            }
        }

        /// <summary>
        /// is_CreatedBy_us_PK
        /// </summary>
        [Browsable(false),
         BusinessFieldDisplayInEditor(),
         Description("is_CreatedBy_us_PK"),
         DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
        public System.Int32 is_CreatedBy_us_PK
        {
            get
            {
                return (System.Int32)this.CurrentRow["is_CreatedBy_us_PK"];
            }
            set
            {
                this.CurrentRow["is_CreatedBy_us_PK"] = value;
            }
        }

        /// <summary>
        /// is_CreatedBy_us_DisplayName
        /// </summary>
        [Browsable(false),
         BusinessFieldDisplayInEditor(),
         Description("is_CreatedBy_us_DisplayName"),
         DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
        public System.String is_CreatedBy_us_DisplayName
        {
            get
            {
                return (System.String)this.CurrentRow["is_CreatedBy_us_DisplayName"];
            }
            set
            {
                this.CurrentRow["is_CreatedBy_us_DisplayName"] = value;
            }
        }

        /// <summary>
        /// is_ModifiedAt
        /// </summary>
        [Browsable(false),
         BusinessFieldDisplayInEditor(),
         Description("is_ModifiedAt"),
         DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
        public System.DateTime is_ModifiedAt
        {
            get
            {
                return (System.DateTime)this.CurrentRow["is_ModifiedAt"];
            }
            set
            {
                this.CurrentRow["is_ModifiedAt"] = value;
            }
        }

        /// <summary>
        /// is_ModifiedBy_us_PK
        /// </summary>
        [Browsable(false),
         BusinessFieldDisplayInEditor(),
         Description("is_ModifiedBy_us_PK"),
         DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
        public System.Int32 is_ModifiedBy_us_PK
        {
            get
            {
                return (System.Int32)this.CurrentRow["is_ModifiedBy_us_PK"];
            }
            set
            {
                this.CurrentRow["is_ModifiedBy_us_PK"] = value;
            }
        }

        /// <summary>
        /// is_ModifiedBy_us_DisplayName
        /// </summary>
        [Browsable(false),
         BusinessFieldDisplayInEditor(),
         Description("is_ModifiedBy_us_DisplayName"),
         DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
        public System.String is_ModifiedBy_us_DisplayName
        {
            get
            {
                return (System.String)this.CurrentRow["is_ModifiedBy_us_DisplayName"];
            }
            set
            {
                this.CurrentRow["is_ModifiedBy_us_DisplayName"] = value;
            }
        }

        /// <summary>
        /// is_RowVersion
        /// </summary>
        [Browsable(false),
         BusinessFieldDisplayInEditor(),
         Description("is_RowVersion"),
         DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
        public System.Int32 is_RowVersion
        {
            get
            {
                return (System.Int32)this.CurrentRow["is_RowVersion"];
            }
            set
            {
                this.CurrentRow["is_RowVersion"] = value;
            }
        }

        /// <summary>
        /// is_MonthDateString
        /// </summary>
        [Browsable(false),
         BusinessFieldDisplayInEditor(),
         Description("is_MonthDateString"),
         DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
        public System.String is_MonthDateString
        {
            get
            {
                return (System.String)this.CurrentRow["is_MonthDateString"];
            }
            set
            {
                this.CurrentRow["is_MonthDateString"] = value;
            }
        }

        #endregion

        #region Field Property Events

        #endregion

        #region Nested Types & Field Security

        /// <summary>
        /// Contains all of the field names that belong to the business object.
        /// </summary>
        public enum InternetSalesViewBOFieldNames
        {
            is_PK,
            is_MonthDate,
            is_loc_PK,
            is_loc_Description,
            is_Leads,
            is_SubprimeLeads,
            is_LeadsTotal,
            is_Appointments,
            is_AppointmentShows,
            is_StoreSalesPercentage,
            is_InboundCalls,
            is_OutboundCalls,
            is_ClosingRatioGoal,
            is_AppointmentsSetRatioGoal,
            is_AppointmentsShowRatioGoal,
            is_AppointmentsSoldRatioGoal,
            is_Notes,
            is_CreatedAt,
            is_CreatedBy_us_PK,
            is_CreatedBy_us_DisplayName,
            is_ModifiedAt,
            is_ModifiedBy_us_PK,
            is_ModifiedBy_us_DisplayName,
            is_RowVersion,
            is_MonthDateString,
            CUSTOM_FIELD
        }

        /// <summary>
        /// Gets the System.Type of the enumeration that contains the field names for the business object.
        /// </summary>
        public override System.Type GetFieldEnumType()
        {
            return typeof(InternetSalesViewBOFieldNames);
        }

        /// <summary>
        /// Creates a new CheckFieldSecurityEventArgs object that can be used with this business object type.
        /// </summary>
        protected override CheckFieldSecurityEventArgsBase CreateNewFieldSecurityEventArgs(System.Enum Field, string CustomField, string PermissionKey, PermissionInfo Perm)
        {
            return new CheckFieldSecurityEventArgs<InternetSalesViewBOFieldNames>(Field, CustomField, PermissionKey, Perm);
        }

        /// <summary>
        /// Describes a method that will handle the CheckFieldScurity event.
        /// </summary>
        public delegate void CheckFieldSecurityEventHandler(object sender, CheckFieldSecurityEventArgs<InternetSalesViewBOFieldNames> e);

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
                this.CheckFieldSecurity(this, (CheckFieldSecurityEventArgs<InternetSalesViewBOFieldNames>)e);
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
        /// Initializes the static members of the InternetSalesViewBO class.
        /// </summary>
        static InternetSalesViewBO()
        {
            //-- Create the new shared dictionary and populate it with an 
            //   instance of each property descriptor
            _PropertyDescriptors = new PropertyDescriptorDictionary(30);
            _PropertyDescriptors.Add("is_PK", new FieldDescriptor(InternetSalesViewBOFieldNames.is_PK, typeof(System.Int32)));
            _PropertyDescriptors.Add("is_MonthDate", new FieldDescriptor(InternetSalesViewBOFieldNames.is_MonthDate, typeof(System.DateTime)));
            _PropertyDescriptors.Add("is_loc_PK", new FieldDescriptor(InternetSalesViewBOFieldNames.is_loc_PK, typeof(System.Int32)));
            _PropertyDescriptors.Add("is_loc_Description", new FieldDescriptor(InternetSalesViewBOFieldNames.is_loc_Description, typeof(System.String)));
            _PropertyDescriptors.Add("is_Leads", new FieldDescriptor(InternetSalesViewBOFieldNames.is_Leads, typeof(System.Int32)));
            _PropertyDescriptors.Add("is_SubprimeLeads", new FieldDescriptor(InternetSalesViewBOFieldNames.is_SubprimeLeads, typeof(System.Int32)));
            _PropertyDescriptors.Add("is_LeadsTotal", new FieldDescriptor(InternetSalesViewBOFieldNames.is_LeadsTotal, typeof(System.Int32)));
            _PropertyDescriptors.Add("is_Appointments", new FieldDescriptor(InternetSalesViewBOFieldNames.is_Appointments, typeof(System.Int32)));
            _PropertyDescriptors.Add("is_AppointmentShows", new FieldDescriptor(InternetSalesViewBOFieldNames.is_AppointmentShows, typeof(System.Int32)));
            _PropertyDescriptors.Add("is_StoreSalesPercentage", new FieldDescriptor(InternetSalesViewBOFieldNames.is_StoreSalesPercentage, typeof(System.Int32)));
            _PropertyDescriptors.Add("is_InboundCalls", new FieldDescriptor(InternetSalesViewBOFieldNames.is_InboundCalls, typeof(System.Int32)));
            _PropertyDescriptors.Add("is_OutboundCalls", new FieldDescriptor(InternetSalesViewBOFieldNames.is_OutboundCalls, typeof(System.Int32)));
            _PropertyDescriptors.Add("is_ClosingRatioGoal", new FieldDescriptor(InternetSalesViewBOFieldNames.is_ClosingRatioGoal, typeof(System.Int32)));
            _PropertyDescriptors.Add("is_AppointmentsSetRatioGoal", new FieldDescriptor(InternetSalesViewBOFieldNames.is_AppointmentsSetRatioGoal, typeof(System.Int32)));
            _PropertyDescriptors.Add("is_AppointmentsShowRatioGoal", new FieldDescriptor(InternetSalesViewBOFieldNames.is_AppointmentsShowRatioGoal, typeof(System.Int32)));
            _PropertyDescriptors.Add("is_AppointmentsSoldRatioGoal", new FieldDescriptor(InternetSalesViewBOFieldNames.is_AppointmentsSoldRatioGoal, typeof(System.Int32)));
            _PropertyDescriptors.Add("is_Notes", new FieldDescriptor(InternetSalesViewBOFieldNames.is_Notes, typeof(System.String)));
            _PropertyDescriptors.Add("is_CreatedAt", new FieldDescriptor(InternetSalesViewBOFieldNames.is_CreatedAt, typeof(System.DateTime)));
            _PropertyDescriptors.Add("is_CreatedBy_us_PK", new FieldDescriptor(InternetSalesViewBOFieldNames.is_CreatedBy_us_PK, typeof(System.Int32)));
            _PropertyDescriptors.Add("is_CreatedBy_us_DisplayName", new FieldDescriptor(InternetSalesViewBOFieldNames.is_CreatedBy_us_DisplayName, typeof(System.String)));
            _PropertyDescriptors.Add("is_ModifiedAt", new FieldDescriptor(InternetSalesViewBOFieldNames.is_ModifiedAt, typeof(System.DateTime)));
            _PropertyDescriptors.Add("is_ModifiedBy_us_PK", new FieldDescriptor(InternetSalesViewBOFieldNames.is_ModifiedBy_us_PK, typeof(System.Int32)));
            _PropertyDescriptors.Add("is_ModifiedBy_us_DisplayName", new FieldDescriptor(InternetSalesViewBOFieldNames.is_ModifiedBy_us_DisplayName, typeof(System.String)));
            _PropertyDescriptors.Add("is_RowVersion", new FieldDescriptor(InternetSalesViewBOFieldNames.is_RowVersion, typeof(System.Int32)));
            _PropertyDescriptors.Add("is_MonthDateString", new FieldDescriptor(InternetSalesViewBOFieldNames.is_MonthDateString, typeof(System.String)));

            _AllFieldsList = new List<string>(25);
            _AllFieldsList.Add("is_PK");
            _AllFieldsList.Add("is_MonthDate");
            _AllFieldsList.Add("is_loc_PK");
            _AllFieldsList.Add("is_loc_Description");
            _AllFieldsList.Add("is_Leads");
            _AllFieldsList.Add("is_SubprimeLeads");
            _AllFieldsList.Add("is_LeadsTotal");
            _AllFieldsList.Add("is_Appointments");
            _AllFieldsList.Add("is_AppointmentShows");
            _AllFieldsList.Add("is_StoreSalesPercentage");
            _AllFieldsList.Add("is_InboundCalls");
            _AllFieldsList.Add("is_OutboundCalls");
            _AllFieldsList.Add("is_ClosingRatioGoal");
            _AllFieldsList.Add("is_AppointmentsSetRatioGoal");
            _AllFieldsList.Add("is_AppointmentsShowRatioGoal");
            _AllFieldsList.Add("is_AppointmentsSoldRatioGoal");
            _AllFieldsList.Add("is_Notes");
            _AllFieldsList.Add("is_CreatedAt");
            _AllFieldsList.Add("is_CreatedBy_us_PK");
            _AllFieldsList.Add("is_CreatedBy_us_DisplayName");
            _AllFieldsList.Add("is_ModifiedAt");
            _AllFieldsList.Add("is_ModifiedBy_us_PK");
            _AllFieldsList.Add("is_ModifiedBy_us_DisplayName");
            _AllFieldsList.Add("is_RowVersion");
            _AllFieldsList.Add("is_MonthDateString");

            _FieldDbTypes = new Dictionary<string, DbType>(25);
            _FieldDbTypes.Add("is_PK", DbType.Int32);
            _FieldDbTypes.Add("is_MonthDate", DbType.DateTime);
            _FieldDbTypes.Add("is_loc_PK", DbType.Int32);
            _FieldDbTypes.Add("is_loc_Description", DbType.String);
            _FieldDbTypes.Add("is_Leads", DbType.Int32);
            _FieldDbTypes.Add("is_SubprimeLeads", DbType.Int32);
            _FieldDbTypes.Add("is_LeadsTotal", DbType.Int32);
            _FieldDbTypes.Add("is_Appointments", DbType.Int32);
            _FieldDbTypes.Add("is_AppointmentShows", DbType.Int32);
            _FieldDbTypes.Add("is_StoreSalesPercentage", DbType.Int32);
            _FieldDbTypes.Add("is_InboundCalls", DbType.Int32);
            _FieldDbTypes.Add("is_OutboundCalls", DbType.Int32);
            _FieldDbTypes.Add("is_ClosingRatioGoal", DbType.Int32);
            _FieldDbTypes.Add("is_AppointmentsSetRatioGoal", DbType.Int32);
            _FieldDbTypes.Add("is_AppointmentsShowRatioGoal", DbType.Int32);
            _FieldDbTypes.Add("is_AppointmentsSoldRatioGoal", DbType.Int32);
            _FieldDbTypes.Add("is_Notes", DbType.String);
            _FieldDbTypes.Add("is_CreatedAt", DbType.DateTime);
            _FieldDbTypes.Add("is_CreatedBy_us_PK", DbType.Int32);
            _FieldDbTypes.Add("is_CreatedBy_us_DisplayName", DbType.String);
            _FieldDbTypes.Add("is_ModifiedAt", DbType.DateTime);
            _FieldDbTypes.Add("is_ModifiedBy_us_PK", DbType.Int32);
            _FieldDbTypes.Add("is_ModifiedBy_us_DisplayName", DbType.String);
            _FieldDbTypes.Add("is_RowVersion", DbType.Int32);
            _FieldDbTypes.Add("is_MonthDateString", DbType.String);

            _FieldEnums = new BusinessLayerFieldEnumDictionary(26);
            _FieldEnums.Add("is_PK", InternetSalesViewBOFieldNames.is_PK);
            _FieldEnums.Add("is_MonthDate", InternetSalesViewBOFieldNames.is_MonthDate);
            _FieldEnums.Add("is_loc_PK", InternetSalesViewBOFieldNames.is_loc_PK);
            _FieldEnums.Add("is_loc_Description", InternetSalesViewBOFieldNames.is_loc_Description);
            _FieldEnums.Add("is_Leads", InternetSalesViewBOFieldNames.is_Leads);
            _FieldEnums.Add("is_SubprimeLeads", InternetSalesViewBOFieldNames.is_SubprimeLeads);
            _FieldEnums.Add("is_LeadsTotal", InternetSalesViewBOFieldNames.is_LeadsTotal);
            _FieldEnums.Add("is_Appointments", InternetSalesViewBOFieldNames.is_Appointments);
            _FieldEnums.Add("is_AppointmentShows", InternetSalesViewBOFieldNames.is_AppointmentShows);
            _FieldEnums.Add("is_StoreSalesPercentage", InternetSalesViewBOFieldNames.is_StoreSalesPercentage);
            _FieldEnums.Add("is_InboundCalls", InternetSalesViewBOFieldNames.is_InboundCalls);
            _FieldEnums.Add("is_OutboundCalls", InternetSalesViewBOFieldNames.is_OutboundCalls);
            _FieldEnums.Add("is_ClosingRatioGoal", InternetSalesViewBOFieldNames.is_ClosingRatioGoal);
            _FieldEnums.Add("is_AppointmentsSetRatioGoal", InternetSalesViewBOFieldNames.is_AppointmentsSetRatioGoal);
            _FieldEnums.Add("is_AppointmentsShowRatioGoal", InternetSalesViewBOFieldNames.is_AppointmentsShowRatioGoal);
            _FieldEnums.Add("is_AppointmentsSoldRatioGoal", InternetSalesViewBOFieldNames.is_AppointmentsSoldRatioGoal);
            _FieldEnums.Add("is_Notes", InternetSalesViewBOFieldNames.is_Notes);
            _FieldEnums.Add("is_CreatedAt", InternetSalesViewBOFieldNames.is_CreatedAt);
            _FieldEnums.Add("is_CreatedBy_us_PK", InternetSalesViewBOFieldNames.is_CreatedBy_us_PK);
            _FieldEnums.Add("is_CreatedBy_us_DisplayName", InternetSalesViewBOFieldNames.is_CreatedBy_us_DisplayName);
            _FieldEnums.Add("is_ModifiedAt", InternetSalesViewBOFieldNames.is_ModifiedAt);
            _FieldEnums.Add("is_ModifiedBy_us_PK", InternetSalesViewBOFieldNames.is_ModifiedBy_us_PK);
            _FieldEnums.Add("is_ModifiedBy_us_DisplayName", InternetSalesViewBOFieldNames.is_ModifiedBy_us_DisplayName);
            _FieldEnums.Add("is_RowVersion", InternetSalesViewBOFieldNames.is_RowVersion);
            _FieldEnums.Add("is_MonthDateString", InternetSalesViewBOFieldNames.is_MonthDateString);
            _FieldEnums.Add("CUSTOM_FIELD", InternetSalesViewBOFieldNames.CUSTOM_FIELD);

            _FieldLengths = new Dictionary<string, int>(25);
            _FieldLengths.Add("is_PK", 0);
            _FieldLengths.Add("is_MonthDate", 0);
            _FieldLengths.Add("is_loc_PK", 0);
            _FieldLengths.Add("is_loc_Description", 50);
            _FieldLengths.Add("is_Leads", 0);
            _FieldLengths.Add("is_SubprimeLeads", 0);
            _FieldLengths.Add("is_LeadsTotal", 0);
            _FieldLengths.Add("is_Appointments", 0);
            _FieldLengths.Add("is_AppointmentShows", 0);
            _FieldLengths.Add("is_StoreSalesPercentage", 0);
            _FieldLengths.Add("is_InboundCalls", 0);
            _FieldLengths.Add("is_OutboundCalls", 0);
            _FieldLengths.Add("is_ClosingRatioGoal", 0);
            _FieldLengths.Add("is_AppointmentsSetRatioGoal", 0);
            _FieldLengths.Add("is_AppointmentsShowRatioGoal", 0);
            _FieldLengths.Add("is_AppointmentsSoldRatioGoal", 0);
            _FieldLengths.Add("is_Notes", 1000);
            _FieldLengths.Add("is_CreatedAt", 0);
            _FieldLengths.Add("is_CreatedBy_us_PK", 0);
            _FieldLengths.Add("is_CreatedBy_us_DisplayName", 101);
            _FieldLengths.Add("is_ModifiedAt", 0);
            _FieldLengths.Add("is_ModifiedBy_us_PK", 0);
            _FieldLengths.Add("is_ModifiedBy_us_DisplayName", 101);
            _FieldLengths.Add("is_RowVersion", 0);
            _FieldLengths.Add("is_MonthDateString", 21);

            _FieldNativeDbTypes = new Dictionary<string, int>(25);
            _FieldNativeDbTypes.Add("is_PK", (int)System.Data.SqlDbType.Int);
            _FieldNativeDbTypes.Add("is_MonthDate", (int)System.Data.SqlDbType.DateTime);
            _FieldNativeDbTypes.Add("is_loc_PK", (int)System.Data.SqlDbType.Int);
            _FieldNativeDbTypes.Add("is_loc_Description", (int)System.Data.SqlDbType.NVarChar);
            _FieldNativeDbTypes.Add("is_Leads", (int)System.Data.SqlDbType.Int);
            _FieldNativeDbTypes.Add("is_SubprimeLeads", (int)System.Data.SqlDbType.Int);
            _FieldNativeDbTypes.Add("is_LeadsTotal", (int)System.Data.SqlDbType.Int);
            _FieldNativeDbTypes.Add("is_Appointments", (int)System.Data.SqlDbType.Int);
            _FieldNativeDbTypes.Add("is_AppointmentShows", (int)System.Data.SqlDbType.Int);
            _FieldNativeDbTypes.Add("is_StoreSalesPercentage", (int)System.Data.SqlDbType.Int);
            _FieldNativeDbTypes.Add("is_InboundCalls", (int)System.Data.SqlDbType.Int);
            _FieldNativeDbTypes.Add("is_OutboundCalls", (int)System.Data.SqlDbType.Int);
            _FieldNativeDbTypes.Add("is_ClosingRatioGoal", (int)System.Data.SqlDbType.Int);
            _FieldNativeDbTypes.Add("is_AppointmentsSetRatioGoal", (int)System.Data.SqlDbType.Int);
            _FieldNativeDbTypes.Add("is_AppointmentsShowRatioGoal", (int)System.Data.SqlDbType.Int);
            _FieldNativeDbTypes.Add("is_AppointmentsSoldRatioGoal", (int)System.Data.SqlDbType.Int);
            _FieldNativeDbTypes.Add("is_Notes", (int)System.Data.SqlDbType.NVarChar);
            _FieldNativeDbTypes.Add("is_CreatedAt", (int)System.Data.SqlDbType.DateTime);
            _FieldNativeDbTypes.Add("is_CreatedBy_us_PK", (int)System.Data.SqlDbType.Int);
            _FieldNativeDbTypes.Add("is_CreatedBy_us_DisplayName", (int)System.Data.SqlDbType.NVarChar);
            _FieldNativeDbTypes.Add("is_ModifiedAt", (int)System.Data.SqlDbType.DateTime);
            _FieldNativeDbTypes.Add("is_ModifiedBy_us_PK", (int)System.Data.SqlDbType.Int);
            _FieldNativeDbTypes.Add("is_ModifiedBy_us_DisplayName", (int)System.Data.SqlDbType.NVarChar);
            _FieldNativeDbTypes.Add("is_RowVersion", (int)System.Data.SqlDbType.Int);
            _FieldNativeDbTypes.Add("is_MonthDateString", (int)System.Data.SqlDbType.NVarChar);

            _FieldPermissionKeys = new Dictionary<string, string>(25);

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
        /// A PropertyDescriptor class used to Get and Set the value of fields within the InternetSalesViewBO business object.
        /// </summary>
        private class FieldDescriptor :
        MicroFour.StrataFrame.Business.FieldPropertyDescriptor<InternetSalesViewBOFieldNames>
        {
            public FieldDescriptor(InternetSalesViewBOFieldNames field, Type fieldType) :
                base(field, fieldType) { }
            private static Type _ComponentType = typeof(InternetSalesViewBO);
            public override object GetValue(object component)
            {
                switch (this.Field)
                {
                    case InternetSalesViewBOFieldNames.is_PK:
                        return ((InternetSalesViewBO)component).is_PK;
                    case InternetSalesViewBOFieldNames.is_MonthDate:
                        return ((InternetSalesViewBO)component).is_MonthDate;
                    case InternetSalesViewBOFieldNames.is_loc_PK:
                        return ((InternetSalesViewBO)component).is_loc_PK;
                    case InternetSalesViewBOFieldNames.is_loc_Description:
                        return ((InternetSalesViewBO)component).is_loc_Description;
                    case InternetSalesViewBOFieldNames.is_Leads:
                        return ((InternetSalesViewBO)component).is_Leads;
                    case InternetSalesViewBOFieldNames.is_SubprimeLeads:
                        return ((InternetSalesViewBO)component).is_SubprimeLeads;
                    case InternetSalesViewBOFieldNames.is_LeadsTotal:
                        return ((InternetSalesViewBO)component).is_LeadsTotal;
                    case InternetSalesViewBOFieldNames.is_Appointments:
                        return ((InternetSalesViewBO)component).is_Appointments;
                    case InternetSalesViewBOFieldNames.is_AppointmentShows:
                        return ((InternetSalesViewBO)component).is_AppointmentShows;
                    case InternetSalesViewBOFieldNames.is_StoreSalesPercentage:
                        return ((InternetSalesViewBO)component).is_StoreSalesPercentage;
                    case InternetSalesViewBOFieldNames.is_InboundCalls:
                        return ((InternetSalesViewBO)component).is_InboundCalls;
                    case InternetSalesViewBOFieldNames.is_OutboundCalls:
                        return ((InternetSalesViewBO)component).is_OutboundCalls;
                    case InternetSalesViewBOFieldNames.is_ClosingRatioGoal:
                        return ((InternetSalesViewBO)component).is_ClosingRatioGoal;
                    case InternetSalesViewBOFieldNames.is_AppointmentsSetRatioGoal:
                        return ((InternetSalesViewBO)component).is_AppointmentsSetRatioGoal;
                    case InternetSalesViewBOFieldNames.is_AppointmentsShowRatioGoal:
                        return ((InternetSalesViewBO)component).is_AppointmentsShowRatioGoal;
                    case InternetSalesViewBOFieldNames.is_AppointmentsSoldRatioGoal:
                        return ((InternetSalesViewBO)component).is_AppointmentsSoldRatioGoal;
                    case InternetSalesViewBOFieldNames.is_Notes:
                        return ((InternetSalesViewBO)component).is_Notes;
                    case InternetSalesViewBOFieldNames.is_CreatedAt:
                        return ((InternetSalesViewBO)component).is_CreatedAt;
                    case InternetSalesViewBOFieldNames.is_CreatedBy_us_PK:
                        return ((InternetSalesViewBO)component).is_CreatedBy_us_PK;
                    case InternetSalesViewBOFieldNames.is_CreatedBy_us_DisplayName:
                        return ((InternetSalesViewBO)component).is_CreatedBy_us_DisplayName;
                    case InternetSalesViewBOFieldNames.is_ModifiedAt:
                        return ((InternetSalesViewBO)component).is_ModifiedAt;
                    case InternetSalesViewBOFieldNames.is_ModifiedBy_us_PK:
                        return ((InternetSalesViewBO)component).is_ModifiedBy_us_PK;
                    case InternetSalesViewBOFieldNames.is_ModifiedBy_us_DisplayName:
                        return ((InternetSalesViewBO)component).is_ModifiedBy_us_DisplayName;
                    case InternetSalesViewBOFieldNames.is_RowVersion:
                        return ((InternetSalesViewBO)component).is_RowVersion;
                    case InternetSalesViewBOFieldNames.is_MonthDateString:
                        return ((InternetSalesViewBO)component).is_MonthDateString;
                    default:
                        throw new BusinessLayerException("Field not supported.");
                }
            }
            public override void SetValue(object component, object value)
            {
                switch (this.Field)
                {
                    case InternetSalesViewBOFieldNames.is_PK:
                        ((InternetSalesViewBO)component).is_PK = (System.Int32)value;
                        break;
                    case InternetSalesViewBOFieldNames.is_MonthDate:
                        ((InternetSalesViewBO)component).is_MonthDate = (System.DateTime)value;
                        break;
                    case InternetSalesViewBOFieldNames.is_loc_PK:
                        ((InternetSalesViewBO)component).is_loc_PK = (System.Int32)value;
                        break;
                    case InternetSalesViewBOFieldNames.is_loc_Description:
                        ((InternetSalesViewBO)component).is_loc_Description = (System.String)value;
                        break;
                    case InternetSalesViewBOFieldNames.is_Leads:
                        ((InternetSalesViewBO)component).is_Leads = (System.Int32)value;
                        break;
                    case InternetSalesViewBOFieldNames.is_SubprimeLeads:
                        ((InternetSalesViewBO)component).is_SubprimeLeads = (System.Int32)value;
                        break;
                    case InternetSalesViewBOFieldNames.is_LeadsTotal:
                        ((InternetSalesViewBO)component).is_LeadsTotal = (System.Int32)value;
                        break;
                    case InternetSalesViewBOFieldNames.is_Appointments:
                        ((InternetSalesViewBO)component).is_Appointments = (System.Int32)value;
                        break;
                    case InternetSalesViewBOFieldNames.is_AppointmentShows:
                        ((InternetSalesViewBO)component).is_AppointmentShows = (System.Int32)value;
                        break;
                    case InternetSalesViewBOFieldNames.is_StoreSalesPercentage:
                        ((InternetSalesViewBO)component).is_StoreSalesPercentage = (System.Int32)value;
                        break;
                    case InternetSalesViewBOFieldNames.is_InboundCalls:
                        ((InternetSalesViewBO)component).is_InboundCalls = (System.Int32)value;
                        break;
                    case InternetSalesViewBOFieldNames.is_OutboundCalls:
                        ((InternetSalesViewBO)component).is_OutboundCalls = (System.Int32)value;
                        break;
                    case InternetSalesViewBOFieldNames.is_ClosingRatioGoal:
                        ((InternetSalesViewBO)component).is_ClosingRatioGoal = (System.Int32)value;
                        break;
                    case InternetSalesViewBOFieldNames.is_AppointmentsSetRatioGoal:
                        ((InternetSalesViewBO)component).is_AppointmentsSetRatioGoal = (System.Int32)value;
                        break;
                    case InternetSalesViewBOFieldNames.is_AppointmentsShowRatioGoal:
                        ((InternetSalesViewBO)component).is_AppointmentsShowRatioGoal = (System.Int32)value;
                        break;
                    case InternetSalesViewBOFieldNames.is_AppointmentsSoldRatioGoal:
                        ((InternetSalesViewBO)component).is_AppointmentsSoldRatioGoal = (System.Int32)value;
                        break;
                    case InternetSalesViewBOFieldNames.is_Notes:
                        ((InternetSalesViewBO)component).is_Notes = (System.String)value;
                        break;
                    case InternetSalesViewBOFieldNames.is_CreatedAt:
                        ((InternetSalesViewBO)component).is_CreatedAt = (System.DateTime)value;
                        break;
                    case InternetSalesViewBOFieldNames.is_CreatedBy_us_PK:
                        ((InternetSalesViewBO)component).is_CreatedBy_us_PK = (System.Int32)value;
                        break;
                    case InternetSalesViewBOFieldNames.is_CreatedBy_us_DisplayName:
                        ((InternetSalesViewBO)component).is_CreatedBy_us_DisplayName = (System.String)value;
                        break;
                    case InternetSalesViewBOFieldNames.is_ModifiedAt:
                        ((InternetSalesViewBO)component).is_ModifiedAt = (System.DateTime)value;
                        break;
                    case InternetSalesViewBOFieldNames.is_ModifiedBy_us_PK:
                        ((InternetSalesViewBO)component).is_ModifiedBy_us_PK = (System.Int32)value;
                        break;
                    case InternetSalesViewBOFieldNames.is_ModifiedBy_us_DisplayName:
                        ((InternetSalesViewBO)component).is_ModifiedBy_us_DisplayName = (System.String)value;
                        break;
                    case InternetSalesViewBOFieldNames.is_RowVersion:
                        ((InternetSalesViewBO)component).is_RowVersion = (System.Int32)value;
                        break;
                    case InternetSalesViewBOFieldNames.is_MonthDateString:
                        ((InternetSalesViewBO)component).is_MonthDateString = (System.String)value;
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
