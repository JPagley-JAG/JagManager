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
    public partial class SalesCompensationDetailsViewBO : MicroFour.StrataFrame.Business.BusinessLayer
    {

        #region Constructors

        /// <summary>
        /// Initializes a new instance of the BusinessObject1 class.
        /// </summary>
        public SalesCompensationDetailsViewBO()
            : base()
        {
            InitializeComponent();
        }

        /// <summary>
        /// Initializes a new instance of the BusinessObject1 class.
        /// </summary>
        /// <param name="container">The IContainer to which this business object will be added.</param>
        public SalesCompensationDetailsViewBO(IContainer container)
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
        protected SalesCompensationDetailsViewBO(SerializationInfo info, StreamingContext context)
            : base(info, context)
        {
            InitializeComponent();
        }

        #endregion

        #region Data Retrieval Methods

        public void FillBySalesPersonPK(int salesPersonPK)
        {
            using (SqlCommand cmd = new SqlCommand(String.Format("SELECT * FROM {0} WHERE {1} = {2} ", TableName, SalesCompensationDetailsViewBOFieldNames.sc_sp_PK.ToString(), salesPersonPK)))
            {
                this.FillDataTable(cmd);
            }
        }

        public void FillBySalesPersonPKAndOnOrBeforePayrollDate(int salesPersonPK, DateTime payrollDate)
        {
            DateTime loDateValue = payrollDate.AddDays(1);
            string loSQL = String.Format("SELECT * FROM {0} WHERE {1} = @salesPersonPK AND {2} < @dateValue ", TableName, SalesCompensationDetailsViewBOFieldNames.sc_sp_PK.ToString(), SalesCompensationDetailsViewBOFieldNames.sc_PayrollDate.ToString());

            using (SqlCommand cmd = new SqlCommand(loSQL))
            {
                cmd.Parameters.AddWithValue("@salesPersonPK", salesPersonPK).SqlDbType = SqlDbType.Int;
                cmd.Parameters.AddWithValue("@dateValue", loDateValue).SqlDbType = SqlDbType.DateTime;
                this.FillDataTable(cmd);
            }
        }

        public void FillBySalesCompensationPrimaryKeyValue(int salesCompensationPrimaryKeyValue)
        {
            using (SqlCommand cmd = new SqlCommand(String.Format("SELECT * FROM {0} WHERE {1} = {2} ", TableName, SalesCompensationDetailsViewBOFieldNames.sc_PK.ToString(), salesCompensationPrimaryKeyValue)))
            {
                this.FillDataTable(cmd);
            }
        }

        public void FillBySalesCompensationPrimaryKeyValueAndIsApplyToPayrollDraw(int salesCompensationPrimaryKeyValue)
        {
            using (SqlCommand cmd = new SqlCommand(String.Format("SELECT * FROM {0} WHERE {1} = {2} AND {3} = 1", TableName, SalesCompensationDetailsViewBOFieldNames.sc_PK.ToString(), salesCompensationPrimaryKeyValue, SalesCompensationDetailsViewBOFieldNames.scd_IsSpiffAmountApplyToPayrollDraw.ToString())))
            {
                this.FillDataTable(cmd);
            }
        }

        public void FillBySalesPersonPKAndIsSpiffAmountApplyToPayrollDrawAndBeforePayrollDate(int salesPersonPK, DateTime payrollDate)
        {
            string loSQL = String.Format("SELECT * FROM {0} WHERE {1} = @salesPersonPK AND {2} < @payrollDate AND {3} = 1 ", TableName, SalesCompensationDetailsViewBOFieldNames.sc_sp_PK.ToString(), SalesCompensationDetailsViewBOFieldNames.sc_PayrollDate.ToString(), SalesCompensationDetailsViewBOFieldNames.scd_IsSpiffAmountApplyToPayrollDraw.ToString());
            using (SqlCommand cmd = new SqlCommand(loSQL))
            {
                cmd.Parameters.AddWithValue("@salesPersonPK", salesPersonPK).SqlDbType = SqlDbType.Int;
                cmd.Parameters.AddWithValue("@payrollDate", payrollDate).SqlDbType = SqlDbType.DateTime;
                this.FillDataTable(cmd);
            }
        }

        public void FillBySalesCompensationPrimaryKeyValueAndChristmasClubIsZero(int salesCompensationPrimaryKeyValue)
        {
            using (SqlCommand cmd = new SqlCommand(String.Format("SELECT * FROM {0} WHERE ({1} = {2}) AND ({3} = 0) ", TableName, SalesCompensationDetailsViewBOFieldNames.sc_PK.ToString(), salesCompensationPrimaryKeyValue, SalesCompensationDetailsViewBOFieldNames.scd_Commission_ChristmasClubAmount.ToString())))
            {
                this.FillDataTable(cmd);
            }
        }

        public void FillBySalesCompensationPrimaryKeyValueAndUsedNewAmountGreaterThan500(int salesCompensationPrimaryKeyValue)
        {
            //WHERE        (scd_Commission_NewVehicleAmount > 500) AND (sc_PK = 14) OR
            //             (scd_Commission_UsedVehicleAmount > 500) AND (sc_PK = 14)

            StringBuilder loSQL = new StringBuilder();
            loSQL.Append(String.Format("SELECT * FROM {0} ", TableName));
            loSQL.Append(String.Format("WHERE ({0} > 499) AND ({1} = {2}) OR ", SalesCompensationDetailsViewBOFieldNames.scd_Commission_NewVehicleAmount.ToString(), SalesCompensationDetailsViewBOFieldNames.sc_PK.ToString(), salesCompensationPrimaryKeyValue));
            loSQL.Append(String.Format("({0} > 499) AND ({1} = {2})", SalesCompensationDetailsViewBOFieldNames.scd_Commission_UsedVehicleAmount.ToString(), SalesCompensationDetailsViewBOFieldNames.sc_PK.ToString(), salesCompensationPrimaryKeyValue));
            
            using (SqlCommand cmd = new SqlCommand(loSQL.ToString()))
            {
                this.FillDataTable(cmd);
            }
        }

        public void FillBySalesPersonDuplicateDealNumber(int scd_PK, int sc_sp_PK, string scd_DealNumber)
        {
            //WHERE     (scd_PK <> 13) AND (sc_sp_PK = 4) AND (scd_DealNumber = N'12345')

            string loSQL = String.Format("SELECT * FROM {0} WHERE ({1} <> @scd_PK) AND ({2} = @sc_sp_PK) AND ({3} = @scd_DealNumber) ", 
                                TableName,
                                SalesCompensationDetailsViewBOFieldNames.scd_PK.ToString(),
                                SalesCompensationDetailsViewBOFieldNames.sc_sp_PK.ToString(), 
                                SalesCompensationDetailsViewBOFieldNames.scd_DealNumber.ToString());

            using (SqlCommand cmd = new SqlCommand(loSQL))
            {
                cmd.Parameters.AddWithValue("@scd_PK", scd_PK).SqlDbType = SqlDbType.Int;
                cmd.Parameters.AddWithValue("@sc_sp_PK", sc_sp_PK).SqlDbType = SqlDbType.Int;
                cmd.Parameters.AddWithValue("@scd_DealNumber", scd_DealNumber).SqlDbType = SqlDbType.NVarChar;
                this.FillDataTable(cmd);
            }

        }

        public void FillBySalesPersonDuplicateStockNumber(int scd_PK, int sc_sp_PK, string scd_StockNumber)
        {
            //WHERE     (scd_PK <> 13) AND (sc_sp_PK = 4) AND (scd_DealNumber = N'12345')

            string loSQL = String.Format("SELECT * FROM {0} WHERE ({1} <> @scd_PK) AND ({2} = @sc_sp_PK) AND ({3} = @scd_StockNumber) ",
                                TableName,
                                SalesCompensationDetailsViewBOFieldNames.scd_PK.ToString(),
                                SalesCompensationDetailsViewBOFieldNames.sc_sp_PK.ToString(),
                                SalesCompensationDetailsViewBOFieldNames.scd_StockNumber.ToString());

            using (SqlCommand cmd = new SqlCommand(loSQL))
            {
                cmd.Parameters.AddWithValue("@scd_PK", scd_PK).SqlDbType = SqlDbType.Int;
                cmd.Parameters.AddWithValue("@sc_sp_PK", sc_sp_PK).SqlDbType = SqlDbType.Int;
                cmd.Parameters.AddWithValue("@scd_StockNumber", scd_StockNumber).SqlDbType = SqlDbType.NVarChar;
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
        private void SalesCompensationDetailsViewBO_CheckRulesOnCurrentRow(CheckRulesEventArgs e)
        {

        }

        /// <summary>
        /// Sets the default values for a new row
        /// </summary>
        /// <remarks></remarks>
        private void SalesCompensationDetailsViewBO_SetDefaultValues()
        {

        }

        #endregion

    }
}
