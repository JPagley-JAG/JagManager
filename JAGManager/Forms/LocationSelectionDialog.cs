using JAGManager.BusinessObjects;
using JAGManager.Classes;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Text;
using System.Windows.Forms;

namespace JAGManager.Forms
{
    public partial class LocationSelectionDialog : MicroFour.StrataFrame.UI.Windows.Forms.StandardForm
    {
        public LocationSelectionDialog()
        {
            InitializeComponent();
        }

        #region Public Properties

        private int _LocationPK;
        public int LocationPK
        {
            get { return _LocationPK; }
            set { _LocationPK = value; }
        }

        private string _LocationDescription;
        public string LocationDescription
        {
            get { return _LocationDescription; }
            set { _LocationDescription = value; }
        }

        #endregion

        private void btnOK_Click(object sender, EventArgs e)
        {
            if (this.cboLocations.EditValue == null)
            {
                DevExpress.XtraEditors.XtraMessageBox.Show("You must select a location.", GlobalVariablesConstants.MSG_MESSAGE_BOX_TITLE, MessageBoxButtons.OK, MessageBoxIcon.Stop);
                return;
            }
            this._LocationPK = (int)this.cboLocations.SelectedValue;
            this._LocationDescription = this.cboLocations.Text;
            this.DialogResult = System.Windows.Forms.DialogResult.OK;
            //MessageBox.Show(string.Format("Location ID = {0} {1}", this._LocationPK, this._LocationDescription));
        }

        private void LocationSelectionDialog_Load(object sender, EventArgs e)
        {
            // Instantiate the Locations BO class
            using (LocationsBO loLocationBO = new LocationsBO())
            {
                // Attempt to fill the BO with records
                loLocationBO.FillByUserPermissions();

                // Setup the Carrier combo box to display the venues
                this.cboLocations.DisplayMember = LocationsBO.LocationsBOFieldNames.loc_Description.ToString();
                this.cboLocations.ValueMember = LocationsBO.LocationsBOFieldNames.loc_PK.ToString();
                this.cboLocations.DataSource = loLocationBO.CurrentDataTable;
            }
        }
    }
}