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
    public partial class DrawBalanceReportViewBO : MicroFour.StrataFrame.Business.BusinessLayer
    {

        #region Constructors

        /// <summary>
        /// Initializes a new instance of the BusinessObject1 class.
        /// </summary>
        public DrawBalanceReportViewBO()
            : base()
        {
            InitializeComponent();
        }

        /// <summary>
        /// Initializes a new instance of the BusinessObject1 class.
        /// </summary>
        /// <param name="container">The IContainer to which this business object will be added.</param>
        public DrawBalanceReportViewBO(IContainer container)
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
        protected DrawBalanceReportViewBO(SerializationInfo info, StreamingContext context)
            : base(info, context)
        {
            InitializeComponent();
        }

        #endregion

        #region Data Retrieval Methods

        public void FillByPayrollDate(DateTime payrollDate)
        {
            using (SqlCommand cmd = new SqlCommand())
            {
                cmd.CommandType = CommandType.StoredProcedure;
                cmd.CommandText = "Reort_DrawBalance_ByPayrollDate_Select";
                cmd.Parameters.AddWithValue("@PayrollDate", payrollDate).SqlDbType = SqlDbType.DateTime;
                this.FillDataTable(cmd);
            }
        }

        public void FillByPayrollDateAndLocationPK(DateTime payrollDate, int locationPK)
        {
            using (SqlCommand cmd = new SqlCommand())
            {
                cmd.CommandType = CommandType.StoredProcedure;
                cmd.CommandText = "Reort_DrawBalance_ByPayrollDateAndLocationPK_Select";
                cmd.Parameters.AddWithValue("@PayrollDate", payrollDate).SqlDbType = SqlDbType.DateTime;
                cmd.Parameters.AddWithValue("@LocationPK", locationPK).SqlDbType = SqlDbType.Int;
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
        private void DrawBalanceReportBO_CheckRulesOnCurrentRow(CheckRulesEventArgs e)
        {

        }

        /// <summary>
        /// Sets the default values for a new row
        /// </summary>
        /// <remarks></remarks>
        private void DrawBalanceReportBO_SetDefaultValues()
        {

        }

        #endregion


    //        Public Sub FillByCallBackTop1ByCampaignIDAndUserIDAndDateRange(ByVal campaignID As Integer, ByVal userID As Integer, _
    // ByVal startDate As Date, ByVal endDate As Date, ByVal campaignMaximumCallTries As Integer)

    //    Using cmd As New SqlCommand
    //        cmd.CommandType = CommandType.StoredProcedure
    //        cmd.CommandText = "CampaignContactsWithCampaignSalesView_CallBack_Top1_ByCampaignIDUserIDStartEndDate_Select"
    //        cmd.Parameters.AddWithValue("@CampaignID", campaignID).SqlDbType = SqlDbType.Int
    //        cmd.Parameters.AddWithValue("@UserID", userID).SqlDbType = SqlDbType.Int
    //        cmd.Parameters.AddWithValue("@StartDate", startDate).SqlDbType = SqlDbType.SmallDateTime
    //        cmd.Parameters.AddWithValue("@EndDate", endDate).SqlDbType = SqlDbType.SmallDateTime
    //        cmd.Parameters.AddWithValue("@CampaignMaximumCallTries", campaignMaximumCallTries).SqlDbType = SqlDbType.SmallInt
    //        Me.FillDataTable(cmd)
    //    End Using

    //End Sub
    }
}
