using JAGManager.Classes;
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
    public partial class SalesPeopleViewBO : MicroFour.StrataFrame.Business.BusinessLayer
    {

        #region Constructors

        /// <summary>
        /// Initializes a new instance of the BusinessObject1 class.
        /// </summary>
        public SalesPeopleViewBO()
            : base()
        {
            InitializeComponent();
        }

        /// <summary>
        /// Initializes a new instance of the BusinessObject1 class.
        /// </summary>
        /// <param name="container">The IContainer to which this business object will be added.</param>
        public SalesPeopleViewBO(IContainer container)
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
        protected SalesPeopleViewBO(SerializationInfo info, StreamingContext context)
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

        public void FillByPrimaryKeyValue(int primaryKeyValue)
        {
            using (SqlCommand cmd = new SqlCommand(String.Format("SELECT * FROM {0} WHERE {1} = {2} ", TableName, SalesPeopleViewBOFieldNames.sp_PK.ToString(), primaryKeyValue)))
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
                string loWhere = loLocBO.GetUserLocationsPermissionsWhereStatement(SalesPeopleViewBOFieldNames.sp_loc_PK.ToString());
                if (!String.IsNullOrEmpty(loWhere))
                {
                    loSB.Append("(");
                    loSB.Append(loWhere);
                    loSB.Append(") ");
                }
            }

            loSB.Append(string.Format("ORDER BY {0}", SalesPeopleViewBOFieldNames.sp_LastName.ToString()));

            //Console.WriteLine(loSB.ToString());

            using (SqlCommand cmd = new SqlCommand(loSB.ToString()))
            {
                this.FillDataTable(cmd);
            }
        }


        public void FillByActiveAndUserLocationsPermissionsAndOrderByLastName()
        {
            StringBuilder loSB = new StringBuilder();
            loSB.Append(string.Format("SELECT * FROM {0} WHERE ({1} IS NULL) ", TableName, SalesPeopleViewBOFieldNames.sp_InactiveDate));
            using (LocationsBO loLocBO = new LocationsBO())
            {
                loLocBO.FillByUserPermissions();
                //loSB.Append("WHERE (sp_loc_PK = 1) OR (sp_loc_PK = 3)");
                string loWhere = loLocBO.GetUserLocationsPermissionsWhereStatement(SalesPeopleViewBOFieldNames.sp_loc_PK.ToString());
                if (!String.IsNullOrEmpty(loWhere))
                {
                    loSB.Append(" AND (");
                    loSB.Append(loWhere);
                    loSB.Append(") ");
                }
            }

            loSB.Append(string.Format("ORDER BY {0}", SalesPeopleViewBOFieldNames.sp_LastName.ToString()));

            //Console.WriteLine(loSB.ToString());

            using (SqlCommand cmd = new SqlCommand(loSB.ToString()))
            {
                this.FillDataTable(cmd);
            }
        }


        public void FillByLastNameAndActiveAndUserLocationsPermissionsAndOrderByLastName(string lastName)
        {
            //string loSQL = string.Format("SELECT * FROM {0} WHERE {1} LIKE N'%{2}%'", TableName, SalesPeopleViewBOFieldNames.sp_LastName.ToString(), lastName); //       WHERE     (sp_LastName LIKE N'%snowman%')
            //using (SqlCommand cmd = new SqlCommand(loSQL))
            //{
            //    this.FillDataTable(cmd);
            //}

            StringBuilder loSB = new StringBuilder();
            loSB.Append(string.Format("SELECT * FROM {0} WHERE ({1} LIKE N'{2}%') AND ({3} IS NULL) ", TableName, SalesPeopleViewBOFieldNames.sp_LastName.ToString(), lastName, SalesPeopleViewBOFieldNames.sp_InactiveDate));
            using (LocationsBO loLocBO = new LocationsBO())
            {
                loLocBO.FillByUserPermissions();
                //loSB.Append("WHERE (sp_loc_PK = 1) OR (sp_loc_PK = 3)");
                string loWhere = loLocBO.GetUserLocationsPermissionsWhereStatement(SalesPeopleViewBOFieldNames.sp_loc_PK.ToString());
                if (!String.IsNullOrEmpty(loWhere))
                {
                    loSB.Append(" AND (");
                    loSB.Append(loWhere);
                    loSB.Append(") ");
                }
            }

            loSB.Append(string.Format("ORDER BY {0}", SalesPeopleViewBOFieldNames.sp_LastName.ToString()));

            //Console.WriteLine(loSB.ToString());

            using (SqlCommand cmd = new SqlCommand(loSB.ToString()))
            {
                this.FillDataTable(cmd);
            }
        }

        public void FillByActiveAndUserLocationsPermissionsWithoutIsServiceAndIsFinanceAndIsPartsAndIsBDCAndOrderByLastName()
        {

            StringBuilder loSB = new StringBuilder();
            loSB.Append(string.Format("SELECT * FROM {0} WHERE ({1} IS NULL) AND ({2} = 0) AND ({3} = 0) AND ({4} = 0) AND ({5} = 0)", TableName, SalesPeopleViewBOFieldNames.sp_InactiveDate.ToString(), SalesPeopleViewBOFieldNames.sp_IsFinance.ToString(), SalesPeopleViewBOFieldNames.sp_IsService.ToString(), SalesPeopleViewBOFieldNames.sp_IsParts.ToString(), SalesPeopleViewBOFieldNames.sp_IsBDC.ToString()));
            using (LocationsBO loLocBO = new LocationsBO())
            {
                loLocBO.FillByUserPermissions();
                //loSB.Append("WHERE (sp_loc_PK = 1) OR (sp_loc_PK = 3)");
                string loWhere = loLocBO.GetUserLocationsPermissionsWhereStatement(SalesPeopleViewBOFieldNames.sp_loc_PK.ToString());
                if (!String.IsNullOrEmpty(loWhere))
                {
                    loSB.Append(" AND (");
                    loSB.Append(loWhere);
                    loSB.Append(") ");
                }
            }

            loSB.Append(string.Format("ORDER BY {0}", SalesPeopleViewBOFieldNames.sp_LastName.ToString()));

            Console.WriteLine(loSB.ToString());

            using (SqlCommand cmd = new SqlCommand(loSB.ToString()))
            {
                this.FillDataTable(cmd);
            }
        }



        public void FillByEmployeeNumber(string employeeNumber)
        {
            string loSQL = string.Format("SELECT * FROM {0} WHERE {1} = N'{2}'", TableName, SalesPeopleViewBOFieldNames.sp_EmployeeNumber.ToString(), employeeNumber); //       WHERE     (sp_LastName LIKE N'%snowman%')
            using (SqlCommand cmd = new SqlCommand(loSQL))
            {
                this.FillDataTable(cmd);
            }
        }

        public void FillByEmployeeNumberAndUserLocationsPermissions(string employeeNumber)
        {
            //string loSQL = string.Format("SELECT * FROM {0} WHERE {1} LIKE N'%{2}%'", TableName, SalesPeopleViewBOFieldNames.sp_LastName.ToString(), lastName); //       WHERE     (sp_LastName LIKE N'%snowman%')
            //using (SqlCommand cmd = new SqlCommand(loSQL))
            //{
            //    this.FillDataTable(cmd);
            //}

            StringBuilder loSB = new StringBuilder();
            loSB.Append(string.Format("SELECT * FROM {0} WHERE ({1} = N'{2}') ", TableName, SalesPeopleViewBOFieldNames.sp_EmployeeNumber.ToString(), employeeNumber));
            using (LocationsBO loLocBO = new LocationsBO())
            {
                loLocBO.FillByUserPermissions();
                //loSB.Append("WHERE (sp_loc_PK = 1) OR (sp_loc_PK = 3)");
                string loWhere = loLocBO.GetUserLocationsPermissionsWhereStatement(SalesPeopleViewBOFieldNames.sp_loc_PK.ToString());
                if (!String.IsNullOrEmpty(loWhere))
                {
                    loSB.Append(" AND (");
                    loSB.Append(loWhere);
                    loSB.Append(")");
                }
            }

            //Console.WriteLine(loSB.ToString());

            using (SqlCommand cmd = new SqlCommand(loSB.ToString()))
            {
                this.FillDataTable(cmd);
            }
        }

        public void FillByEmployeeNumberAndActiveAndUserLocationsPermissions(string employeeNumber)
        {
            //string loSQL = string.Format("SELECT * FROM {0} WHERE {1} LIKE N'%{2}%'", TableName, SalesPeopleViewBOFieldNames.sp_LastName.ToString(), lastName); //       WHERE     (sp_LastName LIKE N'%snowman%')
            //using (SqlCommand cmd = new SqlCommand(loSQL))
            //{
            //    this.FillDataTable(cmd);
            //}

            StringBuilder loSB = new StringBuilder();
            loSB.Append(string.Format("SELECT * FROM {0} WHERE ({1} = N'{2}') AND ({3} IS NULL) ", TableName, SalesPeopleViewBOFieldNames.sp_EmployeeNumber.ToString(), employeeNumber, SalesPeopleViewBOFieldNames.sp_InactiveDate));
            using (LocationsBO loLocBO = new LocationsBO())
            {
                loLocBO.FillByUserPermissions();
                //loSB.Append("WHERE (sp_loc_PK = 1) OR (sp_loc_PK = 3)");
                string loWhere = loLocBO.GetUserLocationsPermissionsWhereStatement(SalesPeopleViewBOFieldNames.sp_loc_PK.ToString());
                if (!String.IsNullOrEmpty(loWhere))
                {
                    loSB.Append(" AND (");
                    loSB.Append(loWhere);
                    loSB.Append(")");
                }
            }

            //Console.WriteLine(loSB.ToString());

            using (SqlCommand cmd = new SqlCommand(loSB.ToString()))
            {
                this.FillDataTable(cmd);
            }
        }

        //public void FillAllOrderByDescription()
        //{
        //    using (SqlCommand cmd = new SqlCommand(String.Format("SELECT * FROM {0} ORDER BY {1} ", TableName, SalesPeopleViewBOFieldNames.sp_Description.ToString())))
        //    {
        //        this.FillDataTable(cmd);
        //    }
        //}

        //public void FillByActiveOrderByDescription()
        //{
        //    using (SqlCommand cmd = new SqlCommand(String.Format("SELECT * FROM {0} WHERE {1} = 0 ORDER BY {2}", TableName, SalesPeopleViewBOFieldNames.sp_IsInactive.ToString(), SalesPeopleViewBOFieldNames.sp_Description.ToString())))
        //    {
        //        this.FillDataTable(cmd);
        //    }
        //}

        public GlobalEnums.SalesPersonDepartment GetDepartmentEnum()
        {
            if (this.sp_IsBDC) return GlobalEnums.SalesPersonDepartment.BDC;
            if (this.sp_IsFinance) return GlobalEnums.SalesPersonDepartment.Finance;
            if (this.sp_IsParts) return GlobalEnums.SalesPersonDepartment.Parts;
            if (this.sp_IsService) return GlobalEnums.SalesPersonDepartment.Service;
            return GlobalEnums.SalesPersonDepartment.Sales;
        }

        #endregion

        #region Event Handlers

        /// <summary>
        /// Checks the business rules on the current row
        /// </summary>
        /// <param name="e"></param>
        /// <remarks></remarks>
        private void SalesPeopleViewBO_CheckRulesOnCurrentRow(CheckRulesEventArgs e)
        {

        }

        /// <summary>
        /// Sets the default values for a new row
        /// </summary>
        /// <remarks></remarks>
        private void SalesPeopleViewBO_SetDefaultValues()
        {

        }

        #endregion

    }
}
