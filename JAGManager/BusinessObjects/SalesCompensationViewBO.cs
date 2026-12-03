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
    public partial class SalesCompensationViewBO : MicroFour.StrataFrame.Business.BusinessLayer
    {

        #region Constructors

        /// <summary>
        /// Initializes a new instance of the BusinessObject1 class.
        /// </summary>
        public SalesCompensationViewBO()
            : base()
        {
            InitializeComponent();
        }

        /// <summary>
        /// Initializes a new instance of the BusinessObject1 class.
        /// </summary>
        /// <param name="container">The IContainer to which this business object will be added.</param>
        public SalesCompensationViewBO(IContainer container)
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
        protected SalesCompensationViewBO(SerializationInfo info, StreamingContext context)
            : base(info, context)
        {
            InitializeComponent();
        }

        #endregion

        #region Data Retrieval Methods

        //public void FillAll()
        //{
        //    using (SqlCommand cmd = new SqlCommand("SELECT * FROM " + TableName))
        //    {
        //        this.FillDataTable(cmd);
        //    }
        //}

        public void FillByPayrollDate(DateTime payrollDate)
        {
            string loSQL = String.Format("SELECT * FROM {0} WHERE {1} = @payrollDate ", TableName, SalesCompensationViewBOFieldNames.sc_PayrollDate.ToString());
            using (SqlCommand cmd = new SqlCommand(loSQL))
            {
                cmd.Parameters.AddWithValue("@payrollDate", payrollDate).SqlDbType = SqlDbType.DateTime;
                this.FillDataTable(cmd);
            }
        }


        public void FillByPrimaryKeyValue(int primaryKeyValue)
        {
            string loSQL = String.Format("SELECT * FROM {0} WHERE {1} = {2} ", TableName, SalesCompensationViewBOFieldNames.sc_PK.ToString(), primaryKeyValue);

            using (SqlCommand cmd = new SqlCommand(loSQL))
            {
                this.FillDataTable(cmd);
            }
        }

        public void FillByUserLocationsPermissions()
        {
            StringBuilder loSB = new StringBuilder();
            loSB.Append(string.Format("SELECT * FROM {0} WHERE ", TableName));
            using (LocationsBO loLocBO = new LocationsBO())
            {
                loLocBO.FillByUserPermissions();
                //loSB.Append("WHERE (sp_loc_PK = 1) OR (sp_loc_PK = 3)");
                string loWhere = loLocBO.GetUserLocationsPermissionsWhereStatement(SalesCompensationViewBOFieldNames.sc_sp_loc_PK.ToString());
                if (!String.IsNullOrEmpty(loWhere))
                {
                    loSB.Append("(");
                    loSB.Append(loWhere);
                    loSB.Append(") ");
                }
            }

            //Console.WriteLine(loSB.ToString());

            using (SqlCommand cmd = new SqlCommand(loSB.ToString()))
            {
                this.FillDataTable(cmd);
            }
        }

        public void FillByUserLocationsPermissionsAndPayrollDateRange(DateTime startDate, DateTime endDate)
        {

            DateTime loStartDateValue = startDate.AddDays(-1);
            DateTime loEndDateValue = endDate.AddDays(1);
            StringBuilder loSB = new StringBuilder();
      
            loSB.Append(String.Format("SELECT * FROM {0} WHERE ({1} > @startDateValue AND {1} < @endDateValue) ", TableName, SalesCompensationViewBOFieldNames.sc_PayrollDate.ToString()));

            using (LocationsBO loLocBO = new LocationsBO())
            {
                loLocBO.FillByUserPermissions();
                //loSB.Append("WHERE (sp_loc_PK = 1) OR (sp_loc_PK = 3)");
                string loWhere = loLocBO.GetUserLocationsPermissionsWhereStatement(SalesCompensationViewBOFieldNames.sc_sp_loc_PK.ToString());
                if (!String.IsNullOrEmpty(loWhere))
                {
                    loSB.Append("AND (");
                    loSB.Append(loWhere);
                    loSB.Append(") ");
                }
            }

            //Console.WriteLine(loSB.ToString());

            using (SqlCommand cmd = new SqlCommand(loSB.ToString()))
            {
                cmd.Parameters.AddWithValue("@startDateValue", loStartDateValue).SqlDbType = SqlDbType.DateTime;
                cmd.Parameters.AddWithValue("@endDateValue", loEndDateValue).SqlDbType = SqlDbType.DateTime;
                this.FillDataTable(cmd);
            }
        }

        public void FillBySalesPersonPKAndLessThanPayrollDate(int salesPersonPK, DateTime payrollDate)
        {
            string loSQL = String.Format("SELECT * FROM {0} WHERE {1} = @salesPersonPK AND {2} < @payrollDate ", TableName, SalesCompensationViewBOFieldNames.sc_sp_PK.ToString(), SalesCompensationViewBOFieldNames.sc_PayrollDate.ToString());
            using (SqlCommand cmd = new SqlCommand(loSQL))
            {
                cmd.Parameters.AddWithValue("@salesPersonPK", salesPersonPK).SqlDbType = SqlDbType.Int;
                cmd.Parameters.AddWithValue("@payrollDate", payrollDate).SqlDbType = SqlDbType.DateTime;
                this.FillDataTable(cmd);
            }
        }

        public void FillBySalesPersonPKAndOnOrBeforePayrollDate(int salesPersonPK, DateTime payrollDate)
        {
            DateTime loDateValue = payrollDate.AddDays(1);
            string loSQL = String.Format("SELECT * FROM {0} WHERE {1} = @salesPersonPK AND {2} < @dateValue ", TableName, SalesCompensationViewBOFieldNames.sc_sp_PK.ToString(), SalesCompensationViewBOFieldNames.sc_PayrollDate.ToString());

            using (SqlCommand cmd = new SqlCommand(loSQL))
            {
                cmd.Parameters.AddWithValue("@salesPersonPK", salesPersonPK).SqlDbType = SqlDbType.Int;
                cmd.Parameters.AddWithValue("@dateValue", loDateValue).SqlDbType = SqlDbType.DateTime;
                this.FillDataTable(cmd);
            }
        }

        #endregion

        #region Event Handlers

        /// <summary>
        /// Checks the business rules on the current row
        /// </summary>
        /// <param name="e"></param>
        /// <remarks></remarks>
        private void SalesCompensationViewBO_CheckRulesOnCurrentRow(CheckRulesEventArgs e)
        {

        }

        /// <summary>
        /// Sets the default values for a new row
        /// </summary>
        /// <remarks></remarks>
        private void SalesCompensationViewBO_SetDefaultValues()
        {

        }

        #endregion


        #region Methods

        public bool IsSalesPersonFound(int salesPersonPK)
        {
            foreach (SalesCompensationViewBO loBOItem in this.GetEnumerable())
            {
                if (loBOItem.sc_sp_PK == salesPersonPK)
                    return true;

            }
            return false;
        }

        #endregion

    }
}
