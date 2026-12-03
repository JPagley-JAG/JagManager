using JAGManager.BusinessObjects;
using JAGManager.Classes;
using MicroFour.StrataFrame.Data;
using MicroFour.StrataFrame.Security;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Data.SqlClient;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace JAGManager.Classes
{
    class Queries
    {

        //private ProjectsShippingOrdersReport GetReport(int primmaryKeyValue)
        //{

        //    this.Cursor = Cursors.WaitCursor;

        //    // Establish locals
        //    string loCityStateZip;
        //    ProjectsShippingOrdersReport loReport = new ProjectsShippingOrdersReport();

        //    // Set report labels for Project Header information
        //    loReport.SalesDisplayName_Label.Text = this.txtProjectSalesUserDisplayName.Text;
        //    loReport.AccountManagerDisplayName_Label.Text = this.txtProjectAccountMgrUserDisplayName.Text;

        //    using (ProjectsShippingOrdersViewBO loBO = new ProjectsShippingOrdersViewBO())
        //    {
        //        loBO.FillByPK(primmaryKeyValue);

        //        if (loBO.Count == 1)
        //        {
        //            loReport.RevisionNumber_Label.Text = this.GetRevisionReportText(loBO.pso_RowVersion);

        //            // Set report Outbound Delivery address labels from the form's control values and the form's BO record
        //            loReport.OutboundCarrierDescription_Label.Text = loBO.pso_Outbound_carr_Description;
        //            loCityStateZip = String.Format("{0},  {1}  {2}", loBO.pso_OutboundDeliveryCity, loBO.pso_OutboundDeliveryState, loBO.pso_OutboundDeliveryPostalCode);
        //            loReport.OutboundDeliveryLine1_Label.Text = loBO.pso_OutboundDeliveryAddress1;
        //            loReport.OutboundDeliveryLine2_Label.Text = loBO.pso_OutboundDeliveryAddress2;
        //            loReport.OutboundDeliveryLine3_Label.Text = loBO.pso_OutboundDeliveryAddress3;
        //            loReport.OutboundDeliveryLine4_Label.Text = String.Empty;

        //            // Determine what lines are blanked to know where to place the city state and zipcode
        //            if (String.IsNullOrEmpty(loBO.pso_OutboundDeliveryAddress2) & String.IsNullOrEmpty(loBO.pso_OutboundDeliveryAddress3))
        //            {
        //                loReport.OutboundDeliveryLine2_Label.Text = loCityStateZip;
        //            }
        //            else if (String.IsNullOrEmpty(loBO.pso_OutboundDeliveryAddress3))
        //            {
        //                loReport.OutboundDeliveryLine3_Label.Text = loCityStateZip;
        //            }
        //            else
        //            {
        //                loReport.OutboundDeliveryLine4_Label.Text = loCityStateZip;
        //            }

        //            // Set Outbound Pickup address labels from the form's control values and the form's BO record
        //            loCityStateZip = String.Format("{0},  {1}  {2}", loBO.pso_OutboundPickupCity, loBO.pso_OutboundPickupState, loBO.pso_OutboundPickupPostalCode);
        //            loReport.OutboundPickupLine1_Label.Text = loBO.pso_OutboundPickupAddress1;
        //            loReport.OutboundPickupLine2_Label.Text = loBO.pso_OutboundPickupAddress2;
        //            loReport.OutboundPickupLine3_Label.Text = loBO.pso_OutboundPickupAddress3;
        //            loReport.OutboundPickupLine4_Label.Text = String.Empty;

        //            // Determine what lines are blanked to know where to place the city state and zipcode
        //            if (String.IsNullOrEmpty(loBO.pso_OutboundPickupAddress2) & String.IsNullOrEmpty(loBO.pso_OutboundPickupAddress3))
        //            {
        //                loReport.OutboundPickupLine2_Label.Text = loCityStateZip;
        //            }
        //            else if (String.IsNullOrEmpty(loBO.pso_OutboundPickupAddress3))
        //            {
        //                loReport.OutboundPickupLine3_Label.Text = loCityStateZip;
        //            }
        //            else
        //            {
        //                loReport.OutboundPickupLine4_Label.Text = loCityStateZip;
        //            }


        //            // Set Inbound Delivery address labels from the form's control values and the form's BO record
        //            loReport.InboundCarrierDescription_Label.Text = loBO.pso_Inbound_carr_Description;
        //            loCityStateZip = String.Format("{0},  {1}  {2}", loBO.pso_InboundDeliveryCity, loBO.pso_InboundDeliveryState, loBO.pso_InboundDeliveryPostalCode);
        //            loReport.InboundDeliveryLine1_Label.Text = loBO.pso_InboundDeliveryAddress1;
        //            loReport.InboundDeliveryLine2_Label.Text = loBO.pso_InboundDeliveryAddress2;
        //            loReport.InboundDeliveryLine3_Label.Text = loBO.pso_InboundDeliveryAddress3;
        //            loReport.InboundDeliveryLine4_Label.Text = String.Empty;

        //            // Determine what lines are blanked to know where to place the city state and zipcode
        //            if (String.IsNullOrEmpty(loBO.pso_InboundDeliveryAddress2) & String.IsNullOrEmpty(loBO.pso_InboundDeliveryAddress3))
        //            {
        //                loReport.InboundDeliveryLine2_Label.Text = loCityStateZip;
        //            }
        //            else if (String.IsNullOrEmpty(loBO.pso_InboundDeliveryAddress3))
        //            {
        //                loReport.InboundDeliveryLine3_Label.Text = loCityStateZip;
        //            }
        //            else
        //            {
        //                loReport.InboundDeliveryLine4_Label.Text = loCityStateZip;
        //            }

        //            // Set Inbound Pickup address labels from the form's control values and the form's BO record
        //            loCityStateZip = String.Format("{0},  {1}  {2}", loBO.pso_InboundPickupCity, loBO.pso_InboundPickupState, loBO.pso_InboundPickupPostalCode);
        //            loReport.InboundPickupLine1_Label.Text = loBO.pso_InboundPickupAddress1;
        //            loReport.InboundPickupLine2_Label.Text = loBO.pso_InboundPickupAddress2;
        //            loReport.InboundPickupLine3_Label.Text = loBO.pso_InboundPickupAddress3;
        //            loReport.InboundPickupLine4_Label.Text = String.Empty;

        //            // Determine what lines are blanked to know where to place the city state and zipcode
        //            if (String.IsNullOrEmpty(loBO.pso_InboundPickupAddress2) & String.IsNullOrEmpty(loBO.pso_InboundPickupAddress3))
        //            {
        //                loReport.InboundPickupLine2_Label.Text = loCityStateZip;
        //            }
        //            else if (String.IsNullOrEmpty(loBO.pso_InboundPickupAddress3))
        //            {
        //                loReport.InboundPickupLine3_Label.Text = loCityStateZip;
        //            }
        //            else
        //            {
        //                loReport.InboundPickupLine4_Label.Text = loCityStateZip;
        //            }

        //            // Set the report name
        //            loReport.Name = "CEI Shipping Order Form";

        //            // Set the report record source
        //            loReport.DataSource = loBO.CurrentDataTable;
        //        }
        //    }

        //    this.Cursor = Cursors.Default;

        //    return loReport;
        //}

        public class ProjectsDetailsNotesViewDataSet : DataSet
        {
            public ProjectsDetailsNotesViewDataSet(string primaryKeyFieldName)
                : base()
            {
                DataTable table = new DataTable("ProjectsDetailsNotesView");

                DataSetName = "ProjectsDetailsNotesViewDataSet";

                //table.Columns.Add(ProjectsDetailsNotesUsersViewBO.ProjectsDetailsNotesUsersViewBOFieldNames.pdnu_pdn_PK.ToString(), typeof(Int32));
                //table.Columns.Add(ProjectsDetailsNotesViewBO.ProjectsDetailsNotesViewBOFieldNames.pdn_PK.ToString(), typeof(Int32));
                //table.Columns.Add(ProjectsDetailsNotesViewBO.ProjectsDetailsNotesViewBOFieldNames.pdn_proj_PK.ToString(), typeof(Int32));
                //table.Columns.Add(ProjectsDetailsNotesViewBO.ProjectsDetailsNotesViewBOFieldNames.pdn_Note.ToString(), typeof(string));
                //table.Columns.Add(ProjectsDetailsNotesViewBO.ProjectsDetailsNotesViewBOFieldNames.pdn_WorkflowDepartmentsDistributionList.ToString(), typeof(string));
                //table.Columns.Add(ProjectsDetailsNotesViewBO.ProjectsDetailsNotesViewBOFieldNames.pdn_EmailRecipients.ToString(), typeof(string));
                //table.Columns.Add(ProjectsDetailsNotesViewBO.ProjectsDetailsNotesViewBOFieldNames.pdn_ModifiedAt.ToString(), typeof(DateTime));
                //table.Columns.Add(ProjectsDetailsNotesViewBO.ProjectsDetailsNotesViewBOFieldNames.pdn_ModifiedBy_DisplayName.ToString(), typeof(string));
                //table.Columns.Add(ProjectsDetailsNotesViewBO.ProjectsDetailsNotesViewBOFieldNames.pdn_DistributedAt.ToString(), typeof(DateTime));
                //table.Columns.Add(ProjectsDetailsNotesViewBO.ProjectsDetailsNotesViewBOFieldNames.pdn_DistributedBy_us_DisplayName.ToString(), typeof(string));
                //table.Columns.Add(ProjectsDetailsNotesViewBO.ProjectsDetailsNotesViewBOFieldNames.pdn_cust_Company.ToString(), typeof(string));
                //table.Columns.Add(ProjectsDetailsNotesViewBO.ProjectsDetailsNotesViewBOFieldNames.pdn_proj_Description.ToString(), typeof(string));
                //table.Columns.Add(ProjectsDetailsNotesViewBO.ProjectsDetailsNotesViewBOFieldNames.pdn_FollowUpDate.ToString(), typeof(DateTime));

                //table.Constraints.Add("IDPK", table.Columns["pdn_PK"], true);

                //table.Constraints.Add("IDPK", table.Columns[primaryKeyFieldName], true);

                Tables.AddRange(new DataTable[] { table });
            }

            //private static string OpenByteDocumentToRTF(byte[] openByteDocument)
            //{
            //    RichEditDocumentServer loRichTextEditControl = new RichEditDocumentServer();

            //    loRichTextEditControl.OpenXmlBytes = openByteDocument;

            //    //unprotect and remove the secure sections
            //    loRichTextEditControl.Document.Unprotect();
            //    RangePermissionCollection rangePermissions = loRichTextEditControl.Document.BeginUpdateRangePermissions(); // Document.BeginUpdateRangePermissions();
            //    rangePermissions.Clear();
            //    loRichTextEditControl.Document.EndUpdateRangePermissions(rangePermissions); // Document.EndUpdateRangePermissions(rangePermissions);

            //    string rtf = loRichTextEditControl.RtfText;
            //    return rtf;
            //}

            public static ProjectsDetailsNotesViewDataSet FillByDetailNotePK(int detailNotePKValue, string primaryKeyFieldName)
            {
                ProjectsDetailsNotesViewDataSet ds = new ProjectsDetailsNotesViewDataSet(primaryKeyFieldName);
                DataTable table = ds.Tables["ProjectsDetailsNotesView"];

                //using (ProjectsDetailsNotesViewBO loBO = new ProjectsDetailsNotesViewBO())
                //{
                //    loBO.FillByDetailNotePK(detailNotePKValue);
                //    if (loBO.Count == 1)
                //    {
                //        //object loF1 = new object();
                //        //loF1 = 0;
                //        //object loF2 = new object();
                //        //loF2 = loBO.pdn_PK;
                //        //object loF3 = new object();
                //        //loF3 = loBO.pdn_proj_PK;
                //        //object loF4 = new object();
                //        //loF4 = DevExpressMethods.RichEditControlConvertByteArrayToRTF(loBO.pdn_Note);
                //        //object loF5 = new object();
                //        //loF5 = loBO.pdn_WorkflowDepartmentsDistributionList;
                //        //object loF6 = new object();
                //        //loF6 = loBO.pdn_EmailRecipients;
                //        //object loF7 = new object();
                //        //loF7 = loBO.pdn_ModifiedAt;
                //        //object loF8 = new object();
                //        //loF8 = loBO.pdn_ModifiedBy_DisplayName;
                //        //object loF9 = new object();
                //        //loF9 = loBO.pdn_DistributedAt;
                //        //object loF10 = new object();
                //        //loF10 = loBO.pdn_DistributedBy_DisplayName;
                //        //object loF11 = new object();
                //        //loF11 = loBO.pdn_cust_Company;
                //        //object loF12 = new object();
                //        //loF12 = loBO.pdn_proj_Description;
                //        //object loF13 = new object();
                //        //loF13 = loBO.pdn_FollowUpDate;

                //        //table.Rows.Add(new object[] { loF1, loF2, loF3, loF4, loF5, loF6, 
                //        //    loF7, loF8, loF9, loF10, loF11, loF12, loF13});

                //        table.Rows.Add(new object[] { 0, loBO.pdn_PK, loBO.pdn_proj_PK, DevExpressMethods.RichEditControlConvertByteArrayToRTF(loBO.pdn_Note), loBO.pdn_WorkflowDepartmentsDistributionList, loBO.pdn_EmailRecipients, 
                //            loBO.pdn_ModifiedAt, loBO.pdn_ModifiedBy_DisplayName, loBO.pdn_DistributedAt, loBO.pdn_DistributedBy_us_DisplayName, loBO.pdn_cust_Company, loBO.pdn_proj_Description, loBO.pdn_FollowUpDate });
                //    }
                //}
                return ds;
            }

            public static ProjectsDetailsNotesViewDataSet FillByProjectPKAndWorkflowDepartmentPK(int projectPK, int workflowDeptPK, string primaryKeyFieldName)
            {

                ProjectsDetailsNotesViewDataSet ds = new ProjectsDetailsNotesViewDataSet(primaryKeyFieldName);
                DataTable table = ds.Tables["ProjectsDetailsNotesView"];

                //using (ProjectsDetailsNotesViewBO loBO = new ProjectsDetailsNotesViewBO())
                //{
                //    // Determine if multiple departments have been selected for the note
                //    if (workflowDeptPK == (int)Enums.ProjectDetailNoteWorkflowDepartmentType.All)
                //    {
                //        loBO.FillByProjectPKAndIsPending(projectPK, false);
                //        if (loBO.Count > 0)
                //        {
                //            foreach (ProjectsDetailsNotesViewBO loBOItem in loBO.GetEnumerable())
                //            {
                //                table.Rows.Add(new object[] {  0, loBOItem.pdn_PK, loBOItem.pdn_proj_PK, DevExpressMethods.RichEditControlConvertByteArrayToRTF(loBOItem.pdn_Note), loBOItem.pdn_WorkflowDepartmentsDistributionList, loBOItem.pdn_EmailRecipients, 
                //                loBOItem.pdn_ModifiedAt, loBOItem.pdn_ModifiedBy_DisplayName, loBO.pdn_DistributedAt, loBO.pdn_DistributedBy_us_DisplayName, loBOItem.pdn_cust_Company, loBOItem.pdn_proj_Description, loBOItem.pdn_FollowUpDate });
                //            }
                //        }

                //    }
                //    // Determine if this is a pending note
                //    else if (workflowDeptPK == (int)Enums.ProjectDetailNoteWorkflowDepartmentType.Pending)
                //    {
                //        loBO.FillByProjectPKAndIsPending(projectPK, true);
                //        if (loBO.Count > 0)
                //        {
                //            foreach (ProjectsDetailsNotesViewBO loBOItem in loBO.GetEnumerable())
                //            {
                //                table.Rows.Add(new object[] { 0, loBOItem.pdn_PK, loBOItem.pdn_proj_PK, DevExpressMethods.RichEditControlConvertByteArrayToRTF(loBOItem.pdn_Note), loBOItem.pdn_WorkflowDepartmentsDistributionList, loBOItem.pdn_EmailRecipients, 
                //                loBOItem.pdn_ModifiedAt, loBOItem.pdn_ModifiedBy_DisplayName, loBOItem.pdn_DistributedAt, loBOItem.pdn_DistributedBy_us_DisplayName, loBOItem.pdn_cust_Company, loBOItem.pdn_proj_Description, loBOItem.pdn_FollowUpDate });
                //            }
                //        }
                //    }
                //    else
                //    {
                //        using (ProjectsDetailsNotesWorkflowDepartmentsViewBO loWDBO = new ProjectsDetailsNotesWorkflowDepartmentsViewBO())
                //        {
                //            loWDBO.FillByProjectPKAndWorkflowDepartmentPK(projectPK, workflowDeptPK);
                //            if (loWDBO.Count > 0)
                //            {

                //                //using (Form frm = new Form())
                //                //{
                //                //    DataGridView grd = new DataGridView();
                //                //    grd.Dock = DockStyle.Fill;
                //                //    grd.DataSource = loWDBO.CurrentDataTable;
                //                //    frm.Controls.Add(grd);
                //                //    frm.ShowDialog();
                //                //}

                //                foreach (ProjectsDetailsNotesWorkflowDepartmentsViewBO loWDBOItem in loWDBO.GetEnumerable())
                //                {
                //                    table.Rows.Add(new object[] { 0, loWDBOItem.pdn_PK, loWDBOItem.pdn_proj_PK, DevExpressMethods.RichEditControlConvertByteArrayToRTF(loWDBOItem.pdn_Note), loWDBOItem.pdn_WorkflowDepartmentsDistributionList, loWDBOItem.pdn_EmailRecipients, 
                //                    loWDBOItem.pdn_ModifiedAt, loWDBOItem.pdn_ModifiedBy_DisplayName, loWDBOItem.pdn_DistributedAt, loWDBOItem.pdn_DistributedBy_DisplayName, loWDBOItem.pdn_cust_Company, loWDBOItem.pdn_proj_Description, loWDBOItem.pdn_FollowUpDate });
                //                }
                //            }
                //        }
                //    }
                //}
                return ds;
            }

            public static ProjectsDetailsNotesViewDataSet FillByProjectPKAndUserPK(int projectPK, int userPK, string primaryKeyFieldName)
            {
                ProjectsDetailsNotesViewDataSet ds = new ProjectsDetailsNotesViewDataSet(primaryKeyFieldName);
                DataTable table = ds.Tables["ProjectsDetailsNotesView"];

                //using (ProjectsDetailsNotesUsersViewBO loBO = new ProjectsDetailsNotesUsersViewBO())
                //{
                //    loBO.FillByProjectPKAndUserPK(projectPK, userPK);
                //    foreach (ProjectsDetailsNotesUsersViewBO loBOItem in loBO.GetEnumerable())
                //    {
                //        table.Rows.Add(new object[] { loBOItem.pdnu_pdn_PK, 0, loBOItem.pdnu_pdn_proj_PK, DevExpressMethods.RichEditControlConvertByteArrayToRTF(loBOItem.pdnu_pdn_Note), loBOItem.pdnu_pdn_WorkflowDepartmentsDistributionList, loBOItem.pdnu_pdn_EmailRecipients, 
                //                loBOItem.pdnu_pdn_ModifiedAt, loBOItem.pdnu_pdn_ModifiedBy_DisplayName, loBOItem.pdnu_pdn_DistributedAt, loBOItem.pdnu_pdn_DistributedBy_us_DisplayName, loBOItem.pdnu_pdn_cust_Company, loBOItem.pdnu_pdn_proj_Description, loBOItem.pdnu_pdn_FollowUpDate });
                //    }
                //}
                return ds;
            }

            public static ProjectsDetailsNotesViewDataSet FillBySQLStatement(string sqlStatement, string primaryKeyFieldName)
            {
                ProjectsDetailsNotesViewDataSet ds = new ProjectsDetailsNotesViewDataSet(primaryKeyFieldName);
                DataTable table = ds.Tables["ProjectsDetailsNotesView"];

                //using (ProjectsDetailsNotesViewBO loBO = new ProjectsDetailsNotesViewBO())
                //{
                //    loBO.FillBySQLStatement(sqlStatement);                        //object loF1 = new object();

                //    //object loF1 = new object();
                //    //object loF2 = new object();
                //    //object loF3 = new object();
                //    //object loF4 = new object();
                //    //object loF5 = new object();
                //    //object loF6 = new object();
                //    //object loF7 = new object();
                //    //object loF8 = new object();
                //    //object loF9 = new object();
                //    //object loF10 = new object();
                //    //object loF11 = new object();
                //    //object loF12 = new object();
                //    //object loF13 = new object();

                //    foreach (ProjectsDetailsNotesViewBO loBOItem in loBO.GetEnumerable())
                //    {


                //        //loF1 = 0;
                //        //loF2 = loBO.pdn_PK;
                //        //loF3 = loBO.pdn_proj_PK;
                //        //loF4 = DevExpressMethods.RichEditControlConvertByteArrayToRTF(loBO.pdn_Note);
                //        //loF5 = loBO.pdn_WorkflowDepartmentsDistributionList;
                //        //loF6 = loBO.pdn_EmailRecipients;
                //        //loF7 = loBO.pdn_ModifiedAt;
                //        //loF8 = loBO.pdn_ModifiedBy_DisplayName;
                //        //loF9 = loBO.pdn_DistributedAt;
                //        //loF10 = loBO.pdn_DistributedBy_DisplayName;
                //        //loF11 = loBO.pdn_cust_Company;
                //        //loF12 = loBO.pdn_proj_Description;
                //        //loF13 = loBO.pdn_FollowUpDate;

                //        //table.Rows.Add(new object[] { loF1, loF2, loF3, loF4, loF5, loF6, 
                //        //    loF7, loF8, loF9, loF10, loF11, loF12, loF13});


                //        table.Rows.Add(new object[] { loBOItem.pdn_PK, 0 , loBOItem.pdn_proj_PK, DevExpressMethods.RichEditControlConvertByteArrayToRTF(loBOItem.pdn_Note), loBOItem.pdn_WorkflowDepartmentsDistributionList, loBOItem.pdn_EmailRecipients, 
                //                loBOItem.pdn_ModifiedAt, loBOItem.pdn_ModifiedBy_DisplayName, loBOItem.pdn_DistributedAt, loBOItem.pdn_DistributedBy_us_DisplayName, loBOItem.pdn_cust_Company, loBOItem.pdn_proj_Description, loBOItem.pdn_FollowUpDate });
                //    }
                //}
                return ds;
            }

            public static ProjectsDetailsNotesViewDataSet FillUsersBySQLStatement(string sqlStatement, string primaryKeyFieldName)
            {
                ProjectsDetailsNotesViewDataSet ds = new ProjectsDetailsNotesViewDataSet(primaryKeyFieldName);
                DataTable table = ds.Tables["ProjectsDetailsNotesView"];

                //using (ProjectsDetailsNotesUsersViewBO loBO = new ProjectsDetailsNotesUsersViewBO())
                //{
                //    loBO.FillBySQLStatement(sqlStatement);                        //object loF1 = new object();

                //    //object loF1 = new object();
                //    //object loF2 = new object();
                //    //object loF3 = new object();
                //    //object loF4 = new object();
                //    //object loF5 = new object();
                //    //object loF6 = new object();
                //    //object loF7 = new object();
                //    //object loF8 = new object();
                //    //object loF9 = new object();
                //    //object loF10 = new object();
                //    //object loF11 = new object();
                //    //object loF12 = new object();
                //    //object loF13 = new object();

                //    foreach (ProjectsDetailsNotesUsersViewBO loBOItem in loBO.GetEnumerable())
                //    {


                //        //loF1 = 0;
                //        //loF2 = loBO.pdn_PK;
                //        //loF3 = loBO.pdn_proj_PK;
                //        //loF4 = DevExpressMethods.RichEditControlConvertByteArrayToRTF(loBO.pdn_Note);
                //        //loF5 = loBO.pdn_WorkflowDepartmentsDistributionList;
                //        //loF6 = loBO.pdn_EmailRecipients;
                //        //loF7 = loBO.pdn_ModifiedAt;
                //        //loF8 = loBO.pdn_ModifiedBy_DisplayName;
                //        //loF9 = loBO.pdn_DistributedAt;
                //        //loF10 = loBO.pdn_DistributedBy_DisplayName;
                //        //loF11 = loBO.pdn_cust_Company;
                //        //loF12 = loBO.pdn_proj_Description;
                //        //loF13 = loBO.pdn_FollowUpDate;

                //        //table.Rows.Add(new object[] { loF1, loF2, loF3, loF4, loF5, loF6, 
                //        //    loF7, loF8, loF9, loF10, loF11, loF12, loF13});


                //        table.Rows.Add(new object[] { loBOItem.pdnu_pdn_PK, 0 , loBOItem.pdnu_pdn_proj_PK, DevExpressMethods.RichEditControlConvertByteArrayToRTF(loBOItem.pdnu_pdn_Note), loBOItem.pdnu_pdn_WorkflowDepartmentsDistributionList, loBOItem.pdnu_pdn_EmailRecipients, 
                //                loBOItem.pdnu_pdn_ModifiedAt, loBOItem.pdnu_pdn_ModifiedBy_DisplayName, loBOItem.pdnu_pdn_DistributedAt, loBOItem.pdnu_pdn_DistributedBy_us_DisplayName, loBOItem.pdnu_pdn_cust_Company, loBOItem.pdnu_pdn_proj_Description, loBOItem.pdnu_pdn_FollowUpDate });
                //    }
                //}
                return ds;
            }


            #region Disable Serialization for Tables and Relations
            [DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
            public new DataTableCollection Tables
            {
                get { return base.Tables; }
            }

            [DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
            public new DataRelationCollection Relations
            {
                get { return base.Relations; }
            }
            #endregion Disable Serialization for Tables and Relations
        }

        /// <summary>
        /// DisplayGridView
        /// </summary>
        /// <param name="dt"></param>
        public static void DisplayGridView(DataTable dataTable, string formCaption)
        {
            using (Form frm = new Form())
            {
                DataGridView grd = new DataGridView();
                grd.Dock = DockStyle.Fill;
                grd.DataSource = dataTable;
                frm.Text = formCaption;
                frm.Controls.Add(grd);
                frm.ShowDialog();
            }
        }

        public static DataTable GetDataTableBySQL(string sql)
        {
            using (SqlCommand cmd = new SqlCommand())
            {
                DataTable dt = new DataTable();

                cmd.CommandType = CommandType.Text;
                cmd.CommandText = sql;

                dt = DataBasics.DataSources[""].GetDataTable(cmd, null);       //DataSources("").ExecuteScalar(cmd);

                //using (Form frm = new Form())
                //{
                //    DataGridView grd = new DataGridView();
                //    grd.Dock = DockStyle.Fill;
                //    grd.DataSource = dt;
                //    frm.Controls.Add(grd);
                //    frm.ShowDialog();
                //}

                return dt;

            }
        }


        public static bool ExecuteSQL(string sql)
        {
            try
            {
                DataBasics.DataSources[""].ExecuteScalar(sql);
                return true;
            }
            catch (SqlException ex)
            {
                StringBuilder errMsg = new StringBuilder();
                errMsg.AppendLine("Unexpected Error. SQL Statement failed.");
                errMsg.AppendLine("SQL Statement: ");
                errMsg.AppendLine(sql);
                errMsg.AppendLine("Function: Queries.ExecuteSQL()");
                MessageBox.Show(String.Format("{0} {1}", errMsg.ToString(), ex));
                return false;
                //throw;
            }
        }

        public static string ExecuteSQLReturnString(string sql)
        {
            try
            {
                object loObjString = DataBasics.DataSources[""].ExecuteScalar(sql);
                if (loObjString == null)
                    return string.Empty;
                else
                    return loObjString.ToString();
            }
            catch (SqlException ex)
            {
                StringBuilder errMsg = new StringBuilder();
                errMsg.AppendLine("Unexpected Error. SQL Statement failed.");
                errMsg.AppendLine("SQL Statement: ");
                errMsg.AppendLine(sql);
                errMsg.AppendLine("Function: Queries.ExecuteSQLReturnString()");
                MessageBox.Show(String.Format("{0} {1}", errMsg.ToString(), ex));
                return string.Empty;
                //throw;
            }
        }


        public static string GetSelectSQLStatementByIntValueAndFieldNameDictionary(Dictionary<int, string> dictionary, string tableName)
        {

            // Select SQL Statement Example
            //SELECT     *
            //FROM         TimeEventsUnionView
            //WHERE     (teu_te_PK = 271 OR
            //          teu_te_PK = 272 OR
            //          teu_te_PK = 273)

            // Establish locals
            StringBuilder loSQL = new StringBuilder();
            int loItemCount = 0;
            int loRecordsCount = dictionary.Count;

            // Build sql statement
            loSQL.Append("Select * FROM ");
            loSQL.Append(tableName);
            loSQL.Append(" ");
            loSQL.Append("WHERE ");
            loSQL.Append("( ");



            foreach (KeyValuePair<int, string> loPair in dictionary)
            {
                loItemCount += 1;

                //loSQL.Append(keyFieldName);
                loSQL.Append(loPair.Value);
                loSQL.Append(" = ");
                loSQL.Append(String.Format("{0}", loPair.Key));

                // If this is the last item do not append the string.
                if ((loItemCount != loRecordsCount))
                {
                    loSQL.Append(" OR ");
                }
            }

            loSQL.Append(")");


            // Return sql string
            return loSQL.ToString();
        }


 

        //public static string GetBulkInsertIntoDataAuditsSQLStatement(Dictionary<int, string> dictionary, string tableName,
        //    string fieldName, string fieldNameDescription, string newValue)
        //{

        //    //INSERT INTO DataAudits
        //    //         (da_Record_PK, da_us_pk_ModifiedBy, da_ModifiedAt, da_TableName, da_FieldName, da_FieldDescription, da_OldValue, da_NewValue)
        //    //           VALUES     (1, 45, GETDATE(), N'TimeEventsJournal', N'tej_proj_PK', N'JobNumber', dbo.GetJournalProjectNumber_Function(129), N'1000')

        //    // Establish locals
        //    StringBuilder loSQL = new StringBuilder();
        //    string loFunctionForCurrentValue = string.Empty;

        //    // Enumerate through dictionary to build the SQL statement
        //    foreach (KeyValuePair<int, string> loPair in dictionary)
        //    {
        //        // Determine if field to update is the project number
        //        if (fieldName == TimeEventsJournalBO.TimeEventsJournalBOFieldNames.tej_proj_PK.ToString())
        //        {
        //            // Uses the SQL function to retrieve the current project number before over writing it.
        //            loFunctionForCurrentValue = String.Format("dbo.GetJournalProjectNumber_Function({0})", loPair.Key);
        //        }
        //        else if (fieldName == TimeEventsJournalBO.TimeEventsJournalBOFieldNames.tej_cc_PK.ToString())
        //        {
        //            // Uses the SQL function to retrieve the current project number before over writing it.
        //            loFunctionForCurrentValue = String.Format("dbo.GetJournalCostCenterPK_Function({0})", loPair.Key);
        //        }

        //        else
        //        {
        //            loFunctionForCurrentValue = string.Empty;
        //        }

        //        loSQL.Append("INSERT INTO DataAudits ");
        //        loSQL.Append("(da_Record_PK, da_us_pk_ModifiedBy, da_ModifiedAt, da_TableName, da_FieldName, da_FieldDescription, da_OldValue, da_NewValue) ");
        //        loSQL.Append(String.Format("VALUES ({0}, {1}, GETDATE(), N'{2}', N'{3}', N'{4}', {5}, N'{6}')",
        //            loPair.Key,
        //            MicroFour.StrataFrame.Security.SecurityBasics.CurrentUser.UserPK,
        //            tableName,
        //            fieldName,
        //            fieldNameDescription,
        //            loFunctionForCurrentValue,
        //            newValue));
        //    }

        //    return loSQL.ToString();

        //}

        public static string GetUpdateSQLStatementByKeyField(string tableName,
            string keyFieldName,
            int keyFieldValue,
            string updateFieldName,
            object updateValue,
            System.Type updateValueType,
            string modifiedByFieldName,
            int modifiedByValue,
            string modifiedAtFieldName)
        {

            // Declare locals
            StringBuilder loSQL = new StringBuilder();

            loSQL.Append("Update ");
            loSQL.Append(tableName);
            loSQL.Append(" SET ");
            loSQL.Append(updateFieldName);
            loSQL.Append(" = ");

            // Determine the data type
            if (updateValueType == System.Type.GetType("System.DBNull"))
            {
                loSQL.Append(" NULL ");
            }

            if (updateValueType == System.Type.GetType("System.Int32"))
            {
                loSQL.Append(updateValue.ToString());
            }
            else if (updateValueType == System.Type.GetType("System.DateTime"))
            {
                loSQL.Append(String.Format("CONVERT(DATETIME, '{0}', 102)", updateValue.ToString()));
            }
            else if (updateValueType == System.Type.GetType("System.String"))
            {
                loSQL.Append(String.Format("'{0}'", updateValue.ToString()));
            }

            loSQL.Append(", ");
            loSQL.Append(modifiedAtFieldName);
            loSQL.Append(" = GetDate(), ");
            loSQL.Append(modifiedByFieldName);
            loSQL.Append(" = ");
            loSQL.Append(String.Format("{0}", modifiedByValue));
            loSQL.Append(" ");
            loSQL.Append("WHERE (");
            loSQL.Append(keyFieldName);
            loSQL.Append(" = ");
            loSQL.Append(String.Format("{0}", keyFieldValue));
            loSQL.Append(") ");

            return loSQL.ToString();
        }

        public static string GetUpdateSQLStatement(Dictionary<int, string> dictionary,
            string tableName,
            string updateFieldName,
            object updateValue,
            System.Type updateValueType,
            string modifiedByFieldName,
            string modifiedAtFieldName)
        {

            // Declare locals
            StringBuilder loSQL = new StringBuilder();

            // Enumerate through dictionary to build the SQL statement
            foreach (KeyValuePair<int, string> loPair in dictionary)
            {
                loSQL.Append("Update ");
                loSQL.Append(tableName);
                loSQL.Append(" SET ");
                loSQL.Append(updateFieldName);
                loSQL.Append(" = ");

                // Determine the data type
                if (updateValueType == System.Type.GetType("System.DBNull"))
                {
                    loSQL.Append(" NULL ");
                }

                if (updateValueType == System.Type.GetType("System.Int32"))
                {
                    loSQL.Append(updateValue.ToString());
                }
                else if (updateValueType == System.Type.GetType("System.DateTime"))
                {
                    loSQL.Append(String.Format("CONVERT(DATETIME, '{0}', 102)", updateValue.ToString()));
                }
                else if (updateValueType == System.Type.GetType("System.String"))
                {
                    loSQL.Append(String.Format("'{0}'", updateValue.ToString()));
                }

                loSQL.Append(", ");
                loSQL.Append(modifiedAtFieldName);
                loSQL.Append(" = GetDate(), ");
                loSQL.Append(modifiedByFieldName);
                loSQL.Append(" = ");
                loSQL.Append(SecurityBasics.CurrentUser.UserPK.ToString());
                loSQL.Append(" ");
                loSQL.Append("WHERE (");
                loSQL.Append(loPair.Value);
                loSQL.Append(" = ");
                loSQL.Append(String.Format("{0}", loPair.Key));
                loSQL.Append(") ");
            }
            return loSQL.ToString();
        }

 

    }
}
