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
    public partial class DatabaseTablesFieldsValuesBO : MicroFour.StrataFrame.Business.BusinessLayer
    {

        #region Constructors

        /// <summary>
        /// Initializes a new instance of the BusinessObject1 class.
        /// </summary>
        public DatabaseTablesFieldsValuesBO()
            : base()
        {
            InitializeComponent();
        }

        /// <summary>
        /// Initializes a new instance of the BusinessObject1 class.
        /// </summary>
        /// <param name="container">The IContainer to which this business object will be added.</param>
        public DatabaseTablesFieldsValuesBO(IContainer container)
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
        protected DatabaseTablesFieldsValuesBO(SerializationInfo info, StreamingContext context)
            : base(info, context)
        {
            InitializeComponent();
        }

        #endregion

        #region Data Retrieval Methods

        public void FillByFieldName(string fieldNameValue)
        {
            string loSQL = String.Format("SELECT * FROM {0} WHERE {1} = @fieldNameValue ", TableName, DatabaseTablesFieldsValuesBOFieldNames.dtfv_TableFieldName.ToString());
            Console.WriteLine(loSQL);
            using (SqlCommand cmd = new SqlCommand(loSQL))
            {
                cmd.Parameters.AddWithValue("@fieldNameValue", fieldNameValue).SqlDbType = SqlDbType.NVarChar;
                this.FillDataTable(cmd);
            }
        }

        public void FillByFieldNameAndByBooleanFieldValue(string fieldNameValue, string booleanFieldName, bool booleanFieldValue)
        {
            string loSQL = String.Format("SELECT * FROM {0} WHERE {1} = @fieldNameValue AND ({2} = @booleanFieldValue) ", TableName, DatabaseTablesFieldsValuesBOFieldNames.dtfv_TableFieldName.ToString(), booleanFieldName);
            Console.WriteLine(loSQL);
            using (SqlCommand cmd = new SqlCommand(loSQL))
            {
                cmd.Parameters.AddWithValue("@fieldNameValue", fieldNameValue).SqlDbType = SqlDbType.NVarChar;
                cmd.Parameters.AddWithValue("@booleanFieldValue", booleanFieldValue).SqlDbType = SqlDbType.Bit;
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
        private void DatabaseTablesFieldsValuesBO_CheckRulesOnCurrentRow(CheckRulesEventArgs e)
        {

        }

        /// <summary>
        /// Sets the default values for a new row
        /// </summary>
        /// <remarks></remarks>
        private void DatabaseTablesFieldsValuesBO_SetDefaultValues()
        {

        }

        #endregion

    }
}
