using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Text;
using System.Windows.Forms;

namespace JAGManager.Forms
{
    public partial class SalesPeopleSearchDialog : MicroFour.StrataFrame.UI.Windows.Forms.StandardForm
    {
        public SalesPeopleSearchDialog()
        {
            InitializeComponent();
            this.salesPeopleViewBO1.FillByActiveAndUserLocationsPermissionsAndOrderByLastName();
        }

        public SalesPeopleSearchDialog(string lastName)
        {
            InitializeComponent();
            this.salesPeopleViewBO1.FillByLastNameAndActiveAndUserLocationsPermissionsAndOrderByLastName(lastName);
        }

        private int _SalesPersonPK;
        public int SalesPersonPK
        {
            get { return _SalesPersonPK; }
            set { _SalesPersonPK = value; }
        }

        private int _LocationPK;
        public int LocationPK
        {
            get { return _LocationPK; }
            set { _LocationPK = value; }
        }

        private string _Location;
        public string Location
        {
            get { return _Location; }
            set { _Location = value; }
        }

        private decimal _LocationMinimumHourlyWage;
        public decimal LocationMinimumHourlyWage
        {
            get { return _LocationMinimumHourlyWage; }
            set { _LocationMinimumHourlyWage = value; }
        }

        private string _EmailAddress;
        public string EmailAddress
        {
            get { return _EmailAddress; }
            set { _EmailAddress = value; }
        }

        private string _EmployeeNumber;
        public string EmployeeNumber
        {
            get { return _EmployeeNumber; }
            set { _EmployeeNumber = value; }
        }

        private string _LastName;
        public string LastName
        {
            get { return _LastName; }
            set { _LastName = value; }
        }

        private string _FirstName;
        public string FirstName
        {
            get { return _FirstName; }
            set { _FirstName = value; }
        }

        private void gridControl_DoubleClick(object sender, EventArgs e)
        {
            if (this.salesPeopleViewBO1.Count > 0)
                this.DialogResult = DialogResult.OK;
        }

        private void salesPeopleViewBO1_Navigated(MicroFour.StrataFrame.Business.NavigatedEventArgs e)
        {
            // The business object must be bound to the grid for navigated event to fire
            // when the user clicks on the click
            if (this.salesPeopleViewBO1.Count > 0)
            {
                this._SalesPersonPK = salesPeopleViewBO1.sp_PK;
                this._LocationPK = salesPeopleViewBO1.sp_loc_PK;
                this._Location = salesPeopleViewBO1.sp_loc_Description;
                this._EmployeeNumber = salesPeopleViewBO1.sp_EmployeeNumber;
                this._LastName = salesPeopleViewBO1.sp_LastName;
                this._FirstName = salesPeopleViewBO1.sp_FirstName;
                this._EmailAddress = salesPeopleViewBO1.sp_EmailAddress;
                this._LocationMinimumHourlyWage = salesPeopleViewBO1.sp_loc_MinimumHourlyWage;
            }
        }

    }
}