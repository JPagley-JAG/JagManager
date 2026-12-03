using JAGManager.BusinessObjects;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Text;
using System.Windows.Forms;

namespace JAGManager.Forms
{
    public partial class SalesCompensationDetailViewForm : MicroFour.StrataFrame.UI.Windows.Forms.StandardForm
    {
        public SalesCompensationDetailViewForm(int primaryKeyValue)
        {
            InitializeComponent();
            this.Init();
            this.FillByPrimaryKeyValue(primaryKeyValue);
            this.DisplayUnboundData();
        }

        private void DisplayUnboundData()
        {
            this.DisplayDates();
            this.DisplayUnboundSalesCompensationFields();
            //this.DisplayUnboundSalesPersonData();
        }

        private void DisplayUnboundSalesCompensationFields()
        {
            if (this.salesCompensationBO1.IsEmpty)
            {
                this.txt_PaycheckChristmasClubAdjustment.EditValue = null;
            }
            else
            {
                this.txt_PaycheckChristmasClubAdjustment.EditValue = this.salesCompensationBO1.sc_CustomField_Details_CommissionsChristmasClubSum * -1;
            }
        }

        public void FillByPrimaryKeyValue(int primaryKeyValue)
        {
            // Attempt to fill the BO
            this.salesCompensationBO1.FillByPrimaryKey(primaryKeyValue);

            // Determine if the BO has records
            if (this.salesCompensationBO1.Count > 0)
            {
                // Set label text
                //this.txtShipListPK.Text = this.projectsShipListsBO1.prsl_PK.ToString();
                //this.DisplayFormProjectControlsData();
            }
        }

        public void Init()
        {
            
            // Instantiate the user details view BO class
            using (SFSUsersViewBO loBO = new SFSUsersViewBO())
            {
                // Attempt to fill the BO
                loBO.FillAll();

                // Setup the Created By combo box to display all user names
                this.sc_CreatedBy_us_PK_ComboBox.DisplayMember = SFSUsersViewBO.SFSUsersViewBOFieldNames.us_DisplayName.ToString();
                this.sc_CreatedBy_us_PK_ComboBox.ValueMember = SFSUsersViewBO.SFSUsersViewBOFieldNames.us_pk.ToString();
                this.sc_CreatedBy_us_PK_ComboBox.DataSource = loBO.CurrentDataTable;

                // Setup the Modified By combo box to display all user names
                this.sc_ModifiedBy_us_PK_ComboBox.DisplayMember = SFSUsersViewBO.SFSUsersViewBOFieldNames.us_DisplayName.ToString();
                this.sc_ModifiedBy_us_PK_ComboBox.ValueMember = SFSUsersViewBO.SFSUsersViewBOFieldNames.us_pk.ToString();
                this.sc_ModifiedBy_us_PK_ComboBox.DataSource = loBO.CurrentDataTable;
            }
        }

        private void DisplayDates()
        {
            // Determine if the BO is empty
            if (!this.salesCompensationBO1.IsEmpty)
            {
                DateTime loNullDate = new DateTime(1800, 1, 1, 0, 0, 0);

                // Set the Created At Date control value based on its BO field value
                if (salesCompensationBO1.sc_CreatedAt == loNullDate)
                    this.dte_sc_CreatedAt.EditValue = null;
                else
                    this.dte_sc_CreatedAt.EditValue = salesCompensationBO1.sc_CreatedAt;

                // Set the Modified At Date control value based on its BO field value
                if (salesCompensationBO1.sc_ModifiedAt == loNullDate)
                    this.dte_sc_ModifiedAt.EditValue = null;
                else
                    this.dte_sc_ModifiedAt.EditValue = salesCompensationBO1.sc_ModifiedAt;

                // Set the Approved At Date control value base on its BO field value
                //if (salesCompensationBO1.sc_PayrollDate == loNullDate)
                //    this.dte_sc_PayrollDate.EditValue = null;
                //else
                //    this.dte_sc_PayrollDate.EditValue = salesCompensationBO1.sc_PayrollDate;

            }
        }
    }
}