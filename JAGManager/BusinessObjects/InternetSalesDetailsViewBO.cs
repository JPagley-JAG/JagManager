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
    public partial class InternetSalesDetailsViewBO : MicroFour.StrataFrame.Business.BusinessLayer
    {

        #region Constructors

        /// <summary>
        /// Initializes a new instance of the BusinessObject1 class.
        /// </summary>
        public InternetSalesDetailsViewBO()
            : base()
        {
            InitializeComponent();
        }

        /// <summary>
        /// Initializes a new instance of the BusinessObject1 class.
        /// </summary>
        /// <param name="container">The IContainer to which this business object will be added.</param>
        public InternetSalesDetailsViewBO(IContainer container)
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
        protected InternetSalesDetailsViewBO(SerializationInfo info, StreamingContext context)
            : base(info, context)
        {
            InitializeComponent();
        }

        #endregion


        #region Data Retrieval Methods

        public void FillByDealNumberAndIsIncludedInSalesTotals(string dealNumber)
        {
            string loSQL = String.Format("SELECT * FROM {0} WHERE ({1} = N'{2}') AND (({3} IS NULL) OR ({4} = 1)) ", TableName, InternetSalesDetailsViewBOFieldNames.isd_DealNumber.ToString(), dealNumber,
                                                                InternetSalesDetailsViewBOFieldNames.isd_ApprovalStatus_dtfv_PK.ToString(),
                                                                InternetSalesDetailsViewBOFieldNames.isd_ApprovalStatus_dtfv_IsIncludedInSalesTotals.ToString());
            Console.WriteLine(loSQL);

            using (SqlCommand cmd = new SqlCommand(loSQL))
            {                
                this.FillDataTable(cmd);
            }
        }


        public void FillByInternetSalesPKAndIsIncludedInSalesTotals(int internetSalesPK, DateTime startDateValue, DateTime endDateValue)
        {

            //SELECT        isd_PK, isd_TotalAmount, isd_ApprovalStatus_dtfv_PK, isd_ApprovalStatus_dtfv_IsIncludedInSalesTotals
            //FROM            dbo.InternetSalesDetailsView
            //WHERE  (isd_is_PK = 1) AND ((isd_ApprovalStatus_dtfv_PK IS NULL) OR
            //             (isd_ApprovalStatus_dtfv_IsIncludedInSalesTotals = 1))

            //using (SqlCommand cmd = new SqlCommand(String.Format("SELECT * FROM {0} WHERE ({1} = {2}) AND (({3} IS NULL) OR ({4} = 1)) ", TableName, InternetSalesDetailsViewBOFieldNames.isd_is_PK.ToString(), internetSalesPK,
            //                                                    InternetSalesDetailsViewBOFieldNames.isd_ApprovalStatus_dtfv_PK.ToString(),
            //                                                    InternetSalesDetailsViewBOFieldNames.isd_ApprovalStatus_dtfv_IsIncludedInSalesTotals.ToString())))
            //{                
            //    this.FillDataTable(cmd);
            //}

            if (startDateValue < new DateTime(1900, 1, 1))
                startDateValue = DateTime.Now;
            if (endDateValue < new DateTime(1900, 1, 1))
                endDateValue = DateTime.Now;

            DateTime loSQLStartDate = startDateValue.AddDays(-1);
            DateTime loSQLEndDate = endDateValue.AddDays(1);
            StringBuilder loSB = new StringBuilder();

            loSB.Append(String.Format("SELECT * FROM {0} ", TableName));
            loSB.Append(String.Format("WHERE ({0} > @startDateValue AND {0} < @endDateValue)", InternetSalesDetailsViewBO.InternetSalesDetailsViewBOFieldNames.isd_Date.ToString()));
            loSB.Append(String.Format(" AND ({0} = {1})", InternetSalesDetailsViewBOFieldNames.isd_is_PK.ToString(), internetSalesPK));
            loSB.Append(String.Format(" AND (({0} IS NULL) OR ({1} = 1)) ", InternetSalesDetailsViewBOFieldNames.isd_ApprovalStatus_dtfv_PK.ToString(),
                                                                InternetSalesDetailsViewBOFieldNames.isd_ApprovalStatus_dtfv_IsIncludedInSalesTotals.ToString()));
            using (SqlCommand cmd = new SqlCommand(loSB.ToString()))
            {
                cmd.Parameters.AddWithValue("@startDateValue", loSQLStartDate).SqlDbType = SqlDbType.DateTime;
                cmd.Parameters.AddWithValue("@endDateValue", loSQLEndDate).SqlDbType = SqlDbType.DateTime;
                this.FillDataTable(cmd);
            }
        }

        public void FillByInternetSalesPKAndIsNewOrUsedVehicleAndIsIncludedInSalesTotals(int internetSalesPK, DateTime startDateValue, DateTime endDateValue, bool isNewVehicle)
        {
            int loIsNewVehicle = (isNewVehicle == true ? 1 : 0);
            // SELECT isd_PK, isd_TotalAmount, isd_ApprovalStatus_dtfv_PK, isd_ApprovalStatus_dtfv_IsIncludedInSalesTotals, isd_NewUsedVehicle_dtfv_IsNewVehicle
            // FROM            dbo.InternetSalesDetailsView
            // WHERE  (isd_is_PK = 1 AND isd_NewUsedVehicle_dtfv_IsNewVehicle = 1) AND ((isd_ApprovalStatus_dtfv_PK IS NULL) OR
            //            (isd_ApprovalStatus_dtfv_IsIncludedInSalesTotals = 1))

            //using (SqlCommand cmd = new SqlCommand(String.Format("SELECT * FROM {0} WHERE ({1} = {2} AND {3} = {4}) AND (({5} IS NULL) OR ({6} = 1)) ",
            //                                                    TableName,
            //                                                    InternetSalesDetailsViewBOFieldNames.isd_is_PK.ToString(), internetSalesPK,
            //                                                    InternetSalesDetailsViewBOFieldNames.isd_NewUsedVehicle_dtfv_IsNewVehicle.ToString(), loIsNewVehicle,
            //                                                    InternetSalesDetailsViewBOFieldNames.isd_ApprovalStatus_dtfv_PK.ToString(),
            //                                                    InternetSalesDetailsViewBOFieldNames.isd_ApprovalStatus_dtfv_IsIncludedInSalesTotals.ToString())))
            //{
            //    this.FillDataTable(cmd);
            //}

            if (startDateValue < new DateTime(1900, 1, 1))
                startDateValue = DateTime.Now;
            if (endDateValue < new DateTime(1900, 1, 1))
                endDateValue = DateTime.Now;

            DateTime loSQLStartDate = startDateValue.AddDays(-1);
            DateTime loSQLEndDate = endDateValue.AddDays(1);
            StringBuilder loSB = new StringBuilder();

            loSB.Append(String.Format("SELECT * FROM {0} ", TableName));
            loSB.Append(String.Format("WHERE ({0} > @startDateValue AND {0} < @endDateValue)", InternetSalesDetailsViewBO.InternetSalesDetailsViewBOFieldNames.isd_Date.ToString()));
            loSB.Append(String.Format(" AND ({0} = {1} AND {2} = {3})", InternetSalesDetailsViewBOFieldNames.isd_is_PK.ToString(), internetSalesPK, InternetSalesDetailsViewBOFieldNames.isd_NewUsedVehicle_dtfv_IsNewVehicle.ToString(), loIsNewVehicle));
            loSB.Append(String.Format(" AND (({0} IS NULL) OR ({1} = 1)) ", InternetSalesDetailsViewBOFieldNames.isd_ApprovalStatus_dtfv_PK.ToString(),
                                                                InternetSalesDetailsViewBOFieldNames.isd_ApprovalStatus_dtfv_IsIncludedInSalesTotals.ToString()));
            using (SqlCommand cmd = new SqlCommand(loSB.ToString()))
            {
                cmd.Parameters.AddWithValue("@startDateValue", loSQLStartDate).SqlDbType = SqlDbType.DateTime;
                cmd.Parameters.AddWithValue("@endDateValue", loSQLEndDate).SqlDbType = SqlDbType.DateTime;
                this.FillDataTable(cmd);
            }
        }

        public void FillByInternetSalesPKAndIs_Not_IncludedInSalesTotals(int internetSalesPK, DateTime startDateValue, DateTime endDateValue)
        {
            //SELECT        isd_PK, isd_TotalAmount, isd_ApprovalStatus_dtfv_PK, isd_ApprovalStatus_dtfv_IsIncludedInSalesTotals, isd_NewUsedVehicle_dtfv_IsNewVehicle
            //FROM            dbo.InternetSalesDetailsView
            //WHERE  (isd_is_PK = 1) AND (isd_ApprovalStatus_dtfv_IsIncludedInSalesTotals <> 1)

            //using (SqlCommand cmd = new SqlCommand(String.Format("SELECT * FROM {0} WHERE ({1} = {2}) AND ({3} <> 1) ", 
            //                    TableName, 
            //                    InternetSalesDetailsViewBOFieldNames.isd_is_PK.ToString(), 
            //                    internetSalesPK,
            //                    InternetSalesDetailsViewBOFieldNames.isd_ApprovalStatus_dtfv_IsIncludedInSalesTotals.ToString())))
            //{
            //    this.FillDataTable(cmd);
            //}

            if (startDateValue < new DateTime(1900, 1, 1))
                startDateValue = DateTime.Now;
            if (endDateValue < new DateTime(1900, 1, 1))
                endDateValue = DateTime.Now;

            DateTime loSQLStartDate = startDateValue.AddDays(-1);
            DateTime loSQLEndDate = endDateValue.AddDays(1);
            StringBuilder loSB = new StringBuilder();

            loSB.Append(String.Format("SELECT * FROM {0} ", TableName));
            loSB.Append(String.Format("WHERE ({0} > @startDateValue AND {0} < @endDateValue)", InternetSalesDetailsViewBO.InternetSalesDetailsViewBOFieldNames.isd_Date.ToString()));
            loSB.Append(String.Format(" AND ({0} = {1}) AND ({2} <> 1)", InternetSalesDetailsViewBOFieldNames.isd_is_PK.ToString(), internetSalesPK, InternetSalesDetailsViewBOFieldNames.isd_ApprovalStatus_dtfv_IsIncludedInSalesTotals.ToString()));
            using (SqlCommand cmd = new SqlCommand(loSB.ToString()))
            {
                cmd.Parameters.AddWithValue("@startDateValue", loSQLStartDate).SqlDbType = SqlDbType.DateTime;
                cmd.Parameters.AddWithValue("@endDateValue", loSQLEndDate).SqlDbType = SqlDbType.DateTime;
                this.FillDataTable(cmd);
            }


        }




//        SELECT        isd_PK, isd_TotalAmount, isd_ApprovalStatus_dtfv_PK, isd_ApprovalStatus_dtfv_IsIncludedInSalesTotals, isd_NewUsedVehicle_dtfv_IsNewVehicle
//FROM            dbo.InternetSalesDetailsView
//WHERE  (isd_is_PK = 1) AND (isd_ApprovalStatus_dtfv_IsIncludedInSalesTotals <> 1)

        #endregion

        #region Event Handlers

        /// <summary>
        /// Checks the business rules on the current row
        /// </summary>
        /// <param name="e"></param>
        /// <remarks></remarks>
        private void InternetSalesDetailsViewBO_CheckRulesOnCurrentRow(CheckRulesEventArgs e)
        {

        }

        /// <summary>
        /// Sets the default values for a new row
        /// </summary>
        /// <remarks></remarks>
        private void InternetSalesDetailsViewBO_SetDefaultValues()
        {

        }

        #endregion

    }
}
