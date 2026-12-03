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
    public partial class DataDeletedBO : MicroFour.StrataFrame.Business.BusinessLayer
    {

        #region Constructors

        /// <summary>
        /// Initializes a new instance of the BusinessObject1 class.
        /// </summary>
        public DataDeletedBO()
            : base()
        {
            InitializeComponent();
        }

        /// <summary>
        /// Initializes a new instance of the BusinessObject1 class.
        /// </summary>
        /// <param name="container">The IContainer to which this business object will be added.</param>
        public DataDeletedBO(IContainer container)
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
        protected DataDeletedBO(SerializationInfo info, StreamingContext context)
            : base(info, context)
        {
            InitializeComponent();
        }

        #endregion

        #region Data Retrieval Methods

        public void FillByParentPKAndTableName(int parentPK, string tableName)
        {
            using (SqlCommand cmd = new SqlCommand("SELECT * FROM " + TableName + " WHERE dd_Parent_PK = @parentPK AND dd_TableName = @tableName"))
            {
                cmd.Parameters.AddWithValue("@parentPK", parentPK).SqlDbType = SqlDbType.Int;
                cmd.Parameters.AddWithValue("@tableName", tableName).SqlDbType = SqlDbType.VarChar;
                this.FillDataTable(cmd);
            }
        }

        public void FillByParentPKAndTableNames(int parentPK, string tableName1, string tableName2)
        {
            using (SqlCommand cmd = new SqlCommand("SELECT * FROM " + TableName + " WHERE dd_Parent_PK = @parentPK AND ((dd_TableName = @tableName1) OR (dd_TableName = @tableName2))"))
            {
                cmd.Parameters.AddWithValue("@parentPK", parentPK).SqlDbType = SqlDbType.Int;
                cmd.Parameters.AddWithValue("@tableName1", tableName1).SqlDbType = SqlDbType.VarChar;
                cmd.Parameters.AddWithValue("@tableName2", tableName2).SqlDbType = SqlDbType.VarChar;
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
        private void DataDeletedBO_CheckRulesOnCurrentRow(CheckRulesEventArgs e)
        {

        }

        /// <summary>
        /// Sets the default values for a new row
        /// </summary>
        /// <remarks></remarks>
        private void DataDeletedBO_SetDefaultValues()
        {

        }

        #endregion

    }
}
