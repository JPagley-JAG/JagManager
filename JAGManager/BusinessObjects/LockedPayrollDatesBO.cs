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
    public partial class LockedPayrollDatesBO : MicroFour.StrataFrame.Business.BusinessLayer
    {

        #region Constructors

        /// <summary>
        /// Initializes a new instance of the BusinessObject1 class.
        /// </summary>
        public LockedPayrollDatesBO()
            : base()
        {
            InitializeComponent();
        }

        /// <summary>
        /// Initializes a new instance of the BusinessObject1 class.
        /// </summary>
        /// <param name="container">The IContainer to which this business object will be added.</param>
        public LockedPayrollDatesBO(IContainer container)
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
        protected LockedPayrollDatesBO(SerializationInfo info, StreamingContext context)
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

        #endregion

        #region Event Handlers

        private void LockedPayrollDates_BeforeSave(MicroFour.StrataFrame.Data.BeforeSaveUndoEventArgs e)
        {
            this.lpd_ModifiedAt = DateTime.Now;
            this.lpd_ModifiedBy_us_PK = MicroFour.StrataFrame.Security.SecurityBasics.CurrentUser.UserPK;
        }

        /// <summary>
        /// Checks the business rules on the current row
        /// </summary>
        /// <param name="e"></param>
        /// <remarks></remarks>
        private void LockedPayrollDates_CheckRulesOnCurrentRow(CheckRulesEventArgs e)
        {

        }

        /// <summary>
        /// Sets the default values for a new row
        /// </summary>
        /// <remarks></remarks>
        private void LockedPayrollDates_SetDefaultValues()
        {
            this.lpd_CreatedAt = DateTime.Now;
            this.lpd_CreatedBy_us_PK = MicroFour.StrataFrame.Security.SecurityBasics.CurrentUser.UserPK;
            this.lpd_Date = new DateTime(1800,1,1);
            this.lpd_IsLocked = true;
        }

        #endregion



    }
}
