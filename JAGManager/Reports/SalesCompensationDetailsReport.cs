using System;
using System.Drawing;
using System.Collections;
using System.ComponentModel;
using DevExpress.XtraReports.UI;
using System.Data;
using JAGManager.BusinessObjects;
using System.Windows.Forms;

namespace JAGManager.Reports
{
    public partial class SalesCompensationDetailsReport : DevExpress.XtraReports.UI.XtraReport
    {
        public SalesCompensationDetailsReport()
        {
            InitializeComponent();

            GroupField grp = new GroupField(SalesCompensationDetailsReportViewBO.SalesCompensationDetailsReportViewBOFieldNames.sc_sp_LastName.ToString());
            grp.SortOrder = XRColumnSortOrder.Ascending;
            groupHeaderBand1.GroupFields.Add(grp);

        }

        private DataTable GetDt()
        {
            DataTable dt = (DataTable)this.DataSource;
            return dt;
        }

        private void lbl_RecordID_BeforePrint(object sender, System.Drawing.Printing.PrintEventArgs e)
        {
            //DataTable dt = (DataTable)this.DataSource;

            //JAGManager.Classes.Queries.DisplayGridView(dt, "Report");

            //System.Data.DataRow loDR;
            //loDR = dt.dt.GetDataRow(0);
            //object loColumnValueObj = loDR[SalesCompensationDetailsReportViewBO.SalesCompensationDetailsReportViewBOFieldNames.sc_PK.ToString()];

            //this.lbl_RecordID.Text = loColumnValueObj.ToString();// "Jeff";
        }

        private void groupHeaderBand1_BeforePrint(object sender, System.Drawing.Printing.PrintEventArgs e)
        {
            //DataTable dt = GetDt();
            ////System.Data.DataRow loDR;
            //object loColumnValueObj;
            //foreach (DataRow row in dt.Rows)
            //{
            //    loColumnValueObj = row[SalesCompensationDetailsReportViewBO.SalesCompensationDetailsReportViewBOFieldNames.sc_PK.ToString()];
            //    this.lbl_RecordID.Text = string.Format("Record ID {0}", loColumnValueObj);
            //    continue;
            //}
        }

        private void reportHeaderBand1_BeforePrint(object sender, System.Drawing.Printing.PrintEventArgs e)
        {

        }

        private void SalesCompensationDetailsReport_BeforePrint(object sender, System.Drawing.Printing.PrintEventArgs e)
        {
            //DataTable dt = (DataTable)this.DataSource;
            ////System.Data.DataRow loDR;
            //object loColumnValueObj;
            //foreach (DataRow row in dt.Rows)
            //{
            //    loColumnValueObj = row[SalesCompensationDetailsReportViewBO.SalesCompensationDetailsReportViewBOFieldNames.sc_PK.ToString()];
            //    this.lbl_RecordID.Text = string.Format("Record ID {0}",loColumnValueObj);
            //    continue;
            //}

               //if (loColumnValueObj != null)
                //{
                //    if (Convert.ToInt32(loColumnValueObj) == integerColumnFieldValue)
                //        colValues.Add(loDR[columnValueFieldName]);
                //}
            //}
            //    return colValues;

            //dt.Rows.Count

            //JAGManager.Classes.Queries.DisplayGridView(dt, "Report");
        }

        private void groupHeaderBand1_AfterPrint(object sender, EventArgs e)
        {

        }

        private void groupHeaderBand2_BeforePrint(object sender, System.Drawing.Printing.PrintEventArgs e)
        {

        }

        private void groupFooterBand2_AfterPrint(object sender, EventArgs e)
        {
            //MessageBox.Show(string.Format("groupFooterBand2_AfterPrint RecordID = {0}", this.lbl_sc_PK.Text));
            //this.lbl_RecordID.Text = this.lbl_sc_PK.Text;


        }

    }
}
