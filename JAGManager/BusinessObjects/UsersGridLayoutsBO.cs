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
    public partial class UsersGridLayoutsBO : MicroFour.StrataFrame.Business.BusinessLayer
    {

        #region Constructors

        /// <summary>
        /// Initializes a new instance of the BusinessObject1 class.
        /// </summary>
        public UsersGridLayoutsBO()
            : base()
        {
            InitializeComponent();
        }

        /// <summary>
        /// Initializes a new instance of the BusinessObject1 class.
        /// </summary>
        /// <param name="container">The IContainer to which this business object will be added.</param>
        public UsersGridLayoutsBO(IContainer container)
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
        protected UsersGridLayoutsBO(SerializationInfo info, StreamingContext context)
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

        public void FillByUserPKAndFormGridID(int userPK, GlobalEnums.FormGridID formGridIDValue)
        {
                int loFormGridID = (int)formGridIDValue;
                using (SqlCommand cmd = new SqlCommand(String.Format("SELECT * FROM {0} WHERE (ugl_us_PK = @userPK) AND (ugl_FormGridID = @formGridID)", TableName)))
                {
                    cmd.Parameters.AddWithValue("@userPK", userPK).SqlDbType = SqlDbType.Int;
                    cmd.Parameters.AddWithValue("@formGridID", loFormGridID).SqlDbType = SqlDbType.Int;
                    this.FillDataTable(cmd);
                }
        }
        //public void FillByUserPKAndFormGridID(int userPK, GlobalEnums.FormGridID formGridID)

        //}

        public void FillByUserPKAndDescriptionAndFormGridID(int userPK, string description, GlobalEnums.FormGridID formGridID)
        {
            int loFormGridID = (int)formGridID;
            using (SqlCommand cmd = new SqlCommand(String.Format("SELECT * FROM {0} WHERE (ugl_us_PK = @userPK) AND (ugl_FormGridID = @formGridID) AND (ugl_Description = @description)", TableName)))
            {
                cmd.Parameters.AddWithValue("@userPK", userPK).SqlDbType = SqlDbType.Int;
                cmd.Parameters.AddWithValue("@formGridID", loFormGridID).SqlDbType = SqlDbType.Int;
                cmd.Parameters.AddWithValue("@description", description).SqlDbType = SqlDbType.NVarChar;
                this.FillDataTable(cmd);
            }
        }

        public void FillByDescriptionAndFormGridID(string description, GlobalEnums.FormGridID formGridID)
        {
            int loFormGridID = (int)formGridID;
            using (SqlCommand cmd = new SqlCommand(String.Format("SELECT * FROM {0} WHERE (ugl_FormGridID = @formGridID) AND (ugl_Description = @description)", TableName)))
            {
                cmd.Parameters.AddWithValue("@formGridID", loFormGridID).SqlDbType = SqlDbType.Int;
                cmd.Parameters.AddWithValue("@description", description).SqlDbType = SqlDbType.NVarChar;
                this.FillDataTable(cmd);
            }
        }

        #endregion

        #region Event Handlers

        private void UsersGridLayoutsBO_BeforeSave(MicroFour.StrataFrame.Data.BeforeSaveUndoEventArgs e)
        {
            this.ugl_ModifiedAt = DateTime.Now;
        }

        /// <summary>
        /// Checks the business rules on the current row
        /// </summary>
        /// <param name="e"></param>
        /// <remarks></remarks>
        private void UsersGridLayoutsBO_CheckRulesOnCurrentRow(CheckRulesEventArgs e)
        {

        }

        /// <summary>
        /// Sets the default values for a new row
        /// </summary>
        /// <remarks></remarks>
        private void UsersGridLayoutsBO_SetDefaultValues()
        {
            this.ugl_ModifiedAt = DateTime.Now;
        }

        #endregion

    }
}
