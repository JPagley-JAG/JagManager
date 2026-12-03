using MicroFour.StrataFrame.Business;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Data.SqlClient;
using System.Runtime.Serialization;
using System.Text;

namespace JAGManager.BusinessObjects
{
    [Serializable()]
    public partial class SalesPeopleBO : BaseBO // MicroFour.StrataFrame.Business.BusinessLayer
    {

        #region Constructors

        /// <summary>
        /// Initializes a new instance of the BusinessObject1 class.
        /// </summary>
        public SalesPeopleBO()
            : base()
        {
            InitializeComponent();
        }

        /// <summary>
        /// Initializes a new instance of the BusinessObject1 class.
        /// </summary>
        /// <param name="container">The IContainer to which this business object will be added.</param>
        public SalesPeopleBO(IContainer container)
            : base()
        {
            container.Add(this);

            InitializeComponent();
        }

        /// <summary>
        /// Initializes a new instance of the BusinessObject1 class.
        /// </summary>
        /// <param name="info">The SerializationInfo for the object to create.</param>
        /// <param name="context">The StreamingContext for the source stream.</param>
        protected SalesPeopleBO(SerializationInfo info, StreamingContext context)
            : base(info, context)
        {
            InitializeComponent();
        }

        #endregion

        #region Data Retrieval Methods

        public void FillAll()
        {
            using (SqlCommand cmd = new SqlCommand("SELECT * FROM " + TableName))
            {
                this.FillDataTable(cmd);
            }
        }

        public void FillByUserLocationsPermissionsAndOrderByLastName()
        {
            StringBuilder loSB = new StringBuilder();
            loSB.Append(string.Format("SELECT * FROM {0} WHERE ", TableName));
            using (LocationsBO loLocBO = new LocationsBO())
            {
                loLocBO.FillByUserPermissions();
                //loSB.Append("WHERE (sp_loc_PK = 1) OR (sp_loc_PK = 3)");
                string loWhere = loLocBO.GetUserLocationsPermissionsWhereStatement(SalesPeopleBOFieldNames.sp_loc_PK.ToString());
                if (!String.IsNullOrEmpty(loWhere))
                {
                    loSB.Append("(");
                    loSB.Append(loWhere);
                    loSB.Append(") ");
                }
            }

            loSB.Append(string.Format("ORDER BY {0}", SalesPeopleBOFieldNames.sp_LastName.ToString()));

            //Console.WriteLine(loSB.ToString());

            using (SqlCommand cmd = new SqlCommand(loSB.ToString()))
            {
                this.FillDataTable(cmd);
            }
        }

        public void FillByIsSalesManager()
        {
            string loSQL = string.Format("SELECT * FROM {0} WHERE {1} = 1", TableName, SalesPeopleBOFieldNames.sp_IsSalesManager.ToString()); //       WHERE     (sp_LastName LIKE N'%snowman%')
            using (SqlCommand cmd = new SqlCommand(loSQL))
            {
                this.FillDataTable(cmd);
            }
        }

        //public void FillAllAndOrderByLastName()
        //{
        //    using (SqlCommand cmd = new SqlCommand("SELECT * FROM " + TableName + " ORDER BY " + SalesPeopleBOFieldNames.sp_LastName.ToString()))
        //    {
        //        this.FillDataTable(cmd);
        //    }
        //}

        public void FillByEmployeeNumber(string employeeNumber)
        {
            string loSQL = string.Format("SELECT * FROM {0} WHERE {1} = N'{2}'", TableName, SalesPeopleBOFieldNames.sp_EmployeeNumber.ToString(), employeeNumber); //       WHERE     (sp_LastName LIKE N'%snowman%')
            using (SqlCommand cmd = new SqlCommand(loSQL))
            {
                this.FillDataTable(cmd);
            }
        }

        public void FillByEmployeeNumberAndNotEqualToPrimaryKeyValue(string employeeNumber, int primaryKeyValue)
        {
            string loSQL = string.Format("SELECT * FROM {0} WHERE {1} = N'{2}' AND {3} <> {4}", TableName, SalesPeopleBOFieldNames.sp_EmployeeNumber.ToString(), employeeNumber, SalesPeopleBOFieldNames.sp_PK, primaryKeyValue); //       WHERE     (sp_LastName LIKE N'%snowman%')
            using (SqlCommand cmd = new SqlCommand(loSQL))
            {
                this.FillDataTable(cmd);
            }
        }

        //public void FillAllOrderByDescription()
        //{
        //    using (SqlCommand cmd = new SqlCommand(String.Format("SELECT * FROM {0} ORDER BY {1} ", TableName, SalesPeopleBOFieldNames.sp_Description.ToString())))
        //    {
        //        this.FillDataTable(cmd);
        //    }
        //}

        //public void FillByActiveOrderByDescription()
        //{
        //    using (SqlCommand cmd = new SqlCommand(String.Format("SELECT * FROM {0} WHERE {1} = 0 ORDER BY {2}", TableName, SalesPeopleBOFieldNames.sp_IsInactive.ToString(), SalesPeopleBOFieldNames.sp_Description.ToString())))
        //    {
        //        this.FillDataTable(cmd);
        //    }
        //}

        #endregion

        #region Event Handlers

        private void SalesPeopleBO_BeforeSave(MicroFour.StrataFrame.Data.BeforeSaveUndoEventArgs e)
        {
            this.sp_ModifiedAt = DateTime.Now;
            this.sp_ModifiedBy_us_PK = MicroFour.StrataFrame.Security.SecurityBasics.CurrentUser.UserPK;
        }

        /// <summary>
        /// Checks the business rules on the current row
        /// </summary>
        /// <param name="e"></param>
        /// <remarks></remarks>
        private void SalesPeopleBO_CheckRulesOnCurrentRow(CheckRulesEventArgs e)
        {
            // Set this variable to control how unbound controls clear if there is an error.
            string loErrorMessage = "This field requires a value.";

            if (String.IsNullOrEmpty(this.sp_FirstName))
            {
                AddBrokenRule(SalesPeopleBOFieldNames.sp_FirstName, loErrorMessage);
            }

            if (String.IsNullOrEmpty(this.sp_LastName))
            {
                AddBrokenRule(SalesPeopleBOFieldNames.sp_LastName, loErrorMessage);
            }

            
            if (String.IsNullOrEmpty(this.sp_EmployeeNumber))
            {
                AddBrokenRule(SalesPeopleBOFieldNames.sp_EmployeeNumber, loErrorMessage);
            }


            if (sp_loc_PK == 0)
            {
                AddBrokenRule(SalesPeopleBOFieldNames.sp_loc_PK, loErrorMessage);
            }

        }

        /// <summary>
        /// Sets the default values for a new row
        /// </summary>
        /// <remarks></remarks>
        private void SalesPeopleBO_SetDefaultValues()
        {
            this.sp_CreatedAt = DateTime.Now;
            this.sp_CreatedBy_us_PK = MicroFour.StrataFrame.Security.SecurityBasics.CurrentUser.UserPK;
            this.sp_FirstName = string.Empty;
            this.sp_LastName = string.Empty;
            this.sp_EmployeeNumber = string.Empty;
            this.sp_loc_PK = 0;
            this.sp_EmailAddress = string.Empty;
            this.sp_IsSalesManager = false;
            this.sp_us_PK = 0;
            this.sp_IsBDC = false;
            this.sp_SalesCompensationDefaultSetting_IsDoNotApplyPayrollDrawBalanceAdjustmentAmount = false;
            this.sp_SalesCompensationDefaultSetting_PayrollSalaryAmount = 0;
            this.sp_SalesCompensationDefaultSetting_PayrollSalaryToIncludeCommissionsAmount = 0;
            this.sp_IsService = false;
            this.sp_IsFinance = false;
            this.sp_IsParts = false;
            this.sp_IsShowOnDrawBalanceReport = false;
            this.sp_SalesCompensationNote = string.Empty;
            this.sp_InactiveDate = new DateTime(1800, 1, 1);
        }

        #endregion



    }
}
