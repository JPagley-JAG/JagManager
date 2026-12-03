using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Text;
using System.Windows.Forms;
using DevExpress.XtraEditors;

namespace JAGManager.Forms
{
    public partial class NotesDialog : DevExpress.XtraEditors.XtraForm
    {
        #region Contructors
        public NotesDialog(string notes, string formCaption)
        {
            InitializeComponent();
            _Notes = notes;
            this.Text = formCaption;
            FillMemo();
        }

        #endregion

        #region Public Properties

        private string _Notes;
        public string Notes
        {
            get { return _Notes; }
            set { _Notes = value; }
        }

        #endregion

        #region Methods

        private void FillMemo()
        {
            memoEditNotes.Text = _Notes;
        }

        #endregion

        private void btnOK_Click(object sender, EventArgs e)
        {
            _Notes = memoEditNotes.Text;
            DialogResult = DialogResult.OK;
        }

    }
}