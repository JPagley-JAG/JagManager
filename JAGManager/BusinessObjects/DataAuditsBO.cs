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
    public partial class DataAuditsBO : MicroFour.StrataFrame.Business.BusinessLayer
    {

        #region Constructors

        /// <summary>
        /// Initializes a new instance of the BusinessObject1 class.
        /// </summary>
        public DataAuditsBO()
            : base()
        {
            InitializeComponent();
        }

        /// <summary>
        /// Initializes a new instance of the BusinessObject1 class.
        /// </summary>
        /// <param name="container">The IContainer to which this business object will be added.</param>
        public DataAuditsBO(IContainer container)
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
        protected DataAuditsBO(SerializationInfo info, StreamingContext context)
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


        public void FillByRecordPK(int recordPK)
        {
            using (SqlCommand cmd = new SqlCommand("SELECT * FROM " + TableName + " WHERE da_Record_PK = @recordPK"))
            {
                cmd.Parameters.AddWithValue("@recordPK", recordPK).SqlDbType = SqlDbType.Int;
                this.FillDataTable(cmd);
            }
        }

        public void DeleteByRecordPK(int recordPK, string recordTableName)
        {
            string loSQL = String.Format("DELETE FROM {0} WHERE (da_Record_PK = {1} AND da_TableName = N'{2}')", TableName, recordPK, recordTableName);
            Queries.ExecuteSQL(loSQL);
        }


        public void FillByRecordPKAndTableName(int recordPK, string tableName)
        {
            using (SqlCommand cmd = new SqlCommand("SELECT * FROM " + TableName + " WHERE da_Record_PK = @recordPK AND da_TableName = @tableName"))
            {
                cmd.Parameters.AddWithValue("@recordPK", recordPK).SqlDbType = SqlDbType.Int;
                cmd.Parameters.AddWithValue("@tableName", tableName).SqlDbType = SqlDbType.VarChar;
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
        private void DataAudits_CheckRulesOnCurrentRow(CheckRulesEventArgs e)
        {

        }

        /// <summary>
        /// Sets the default values for a new row
        /// </summary>
        /// <remarks></remarks>
        private void DataAudits_SetDefaultValues()
        {

        }

        #endregion

    }
}
