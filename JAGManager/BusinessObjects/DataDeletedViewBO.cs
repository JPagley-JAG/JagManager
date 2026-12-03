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
    public partial class DataDeletedViewBO : MicroFour.StrataFrame.Business.BusinessLayer
    {

        #region Constructors

        /// <summary>
        /// Initializes a new instance of the BusinessObject1 class.
        /// </summary>
        public DataDeletedViewBO()
            : base()
        {
            InitializeComponent();
        }

        /// <summary>
        /// Initializes a new instance of the BusinessObject1 class.
        /// </summary>
        /// <param name="container">The IContainer to which this business object will be added.</param>
        public DataDeletedViewBO(IContainer container)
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
        protected DataDeletedViewBO(SerializationInfo info, StreamingContext context)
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

        public void FillByOwnerPKAndTableName(int ownerPK, string tableName)
        {
            using (SqlCommand cmd = new SqlCommand("SELECT * FROM " + TableName + " WHERE dd_us_PK_Owner = @ownerPK AND dd_TableName = @tableName"))
            {
                cmd.Parameters.AddWithValue("@ownerPK", ownerPK).SqlDbType = SqlDbType.Int;
                cmd.Parameters.AddWithValue("@tableName", tableName).SqlDbType = SqlDbType.VarChar;
                this.FillDataTable(cmd);
            }
        }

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

        public void FillByUserLocationsPermissionsAndOrderByDeletedAtDESC(string tableNameValue)
        {
            StringBuilder loSB = new StringBuilder();
            loSB.Append(string.Format("SELECT * FROM {0} WHERE (dd_TableName = @tableName) ", TableName));
            using (LocationsBO loLocBO = new LocationsBO())
            {
                loLocBO.FillByUserPermissions();
                //loSB.Append("WHERE (sp_loc_PK = 1) OR (sp_loc_PK = 3)");
                string loWhere = loLocBO.GetUserLocationsPermissionsWhereStatement(DataDeletedViewBO.DataDeletedViewBOFieldNames.dd_Parent_PK.ToString());
                if (!String.IsNullOrEmpty(loWhere))
                {
                    loSB.Append(" AND ");
                    loSB.Append("(");
                    loSB.Append(loWhere);
                    loSB.Append(") ");
                }
            }

            loSB.Append(string.Format("ORDER BY {0} DESC", DataDeletedViewBO.DataDeletedViewBOFieldNames.dd_DeletedAt.ToString()));

            //Console.WriteLine(loSB.ToString());


            using (SqlCommand cmd = new SqlCommand(loSB.ToString()))
            {
                cmd.Parameters.AddWithValue("@tableName", tableNameValue).SqlDbType = SqlDbType.VarChar;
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
        private void DataDeletedViewBO_CheckRulesOnCurrentRow(CheckRulesEventArgs e)
        {

        }

        /// <summary>
        /// Sets the default values for a new row
        /// </summary>
        /// <remarks></remarks>
        private void DataDeletedViewBO_SetDefaultValues()
        {

        }

        #endregion

    }
}
