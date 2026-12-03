namespace JAGManager.Forms
{
    partial class LocationSelectionDialog
    {
        /// <summary>
        /// Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        /// Clean up any resources being used.
        /// </summary>
        /// <param name="disposing">true if managed resources should be disposed; otherwise, false.</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        /// <summary>
        /// Required method for Designer support - do not modify
        /// the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            this.PanelControl1 = new DevExpress.XtraEditors.PanelControl();
            this.btnCancel = new DevExpress.XtraEditors.SimpleButton();
            this.btnOK = new DevExpress.XtraEditors.SimpleButton();
            this.labelControl16 = new DevExpress.XtraEditors.LabelControl();
            this.cboLocations = new MicroFour.StrataFrame.UI.Windows.Forms.DevEx.ComboBoxEdit();
            ((System.ComponentModel.ISupportInitialize)(this.PanelControl1)).BeginInit();
            this.PanelControl1.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.cboLocations.Properties)).BeginInit();
            this.SuspendLayout();
            // 
            // PanelControl1
            // 
            this.PanelControl1.Controls.Add(this.labelControl16);
            this.PanelControl1.Controls.Add(this.cboLocations);
            this.PanelControl1.Controls.Add(this.btnCancel);
            this.PanelControl1.Controls.Add(this.btnOK);
            this.PanelControl1.Dock = System.Windows.Forms.DockStyle.Fill;
            this.PanelControl1.Location = new System.Drawing.Point(0, 0);
            this.PanelControl1.Margin = new System.Windows.Forms.Padding(4, 5, 4, 5);
            this.PanelControl1.Name = "PanelControl1";
            this.PanelControl1.Size = new System.Drawing.Size(373, 138);
            this.PanelControl1.TabIndex = 0;
            // 
            // btnCancel
            // 
            this.btnCancel.DialogResult = System.Windows.Forms.DialogResult.Cancel;
            this.btnCancel.Location = new System.Drawing.Point(197, 75);
            this.btnCancel.Margin = new System.Windows.Forms.Padding(4);
            this.btnCancel.Name = "btnCancel";
            this.btnCancel.Size = new System.Drawing.Size(112, 34);
            this.btnCancel.TabIndex = 4;
            this.btnCancel.Text = "Cancel";
            // 
            // btnOK
            // 
            this.btnOK.Location = new System.Drawing.Point(77, 75);
            this.btnOK.Margin = new System.Windows.Forms.Padding(4);
            this.btnOK.Name = "btnOK";
            this.btnOK.Size = new System.Drawing.Size(112, 34);
            this.btnOK.TabIndex = 3;
            this.btnOK.Text = "OK";
            this.btnOK.Click += new System.EventHandler(this.btnOK_Click);
            // 
            // labelControl16
            // 
            this.labelControl16.Location = new System.Drawing.Point(24, 32);
            this.labelControl16.Margin = new System.Windows.Forms.Padding(4, 5, 4, 5);
            this.labelControl16.Name = "labelControl16";
            this.labelControl16.Size = new System.Drawing.Size(59, 19);
            this.labelControl16.TabIndex = 141;
            this.labelControl16.Text = "Location";
            // 
            // cboLocations
            // 
            this.cboLocations.BusinessObjectEvaluated = true;
            this.cboLocations.Location = new System.Drawing.Point(96, 29);
            this.cboLocations.Margin = new System.Windows.Forms.Padding(4, 5, 4, 5);
            this.cboLocations.Name = "cboLocations";
            this.cboLocations.ParentContainer = this;
            this.cboLocations.Properties.Appearance.BackColor = System.Drawing.Color.White;
            this.cboLocations.Properties.Appearance.ForeColor = System.Drawing.Color.Black;
            this.cboLocations.Properties.Appearance.Options.UseBackColor = true;
            this.cboLocations.Properties.Appearance.Options.UseForeColor = true;
            this.cboLocations.Properties.Buttons.AddRange(new DevExpress.XtraEditors.Controls.EditorButton[] {
            new DevExpress.XtraEditors.Controls.EditorButton(DevExpress.XtraEditors.Controls.ButtonPredefines.Combo)});
            this.cboLocations.Properties.ShowDropDown = DevExpress.XtraEditors.Controls.ShowDropDown.Never;
            this.cboLocations.Properties.TextEditStyle = DevExpress.XtraEditors.Controls.TextEditStyles.DisableTextEditor;
            this.cboLocations.Size = new System.Drawing.Size(245, 27);
            this.cboLocations.TabIndex = 140;
            // 
            // LocationSelectionDialog
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(9F, 20F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(373, 138);
            this.Controls.Add(this.PanelControl1);
            this.ErrorProviderBlinkStyle = System.Windows.Forms.ErrorBlinkStyle.BlinkIfDifferentError;
            this.ErrorProviderIconAlignment = System.Windows.Forms.ErrorIconAlignment.MiddleRight;
            this.Margin = new System.Windows.Forms.Padding(4, 5, 4, 5);
            this.Name = "LocationSelectionDialog";
            this.Text = "Location Selection";
            this.Load += new System.EventHandler(this.LocationSelectionDialog_Load);
            ((System.ComponentModel.ISupportInitialize)(this.PanelControl1)).EndInit();
            this.PanelControl1.ResumeLayout(false);
            this.PanelControl1.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.cboLocations.Properties)).EndInit();
            this.ResumeLayout(false);

        }

        private DevExpress.XtraEditors.PanelControl PanelControl1;

        #endregion
        private DevExpress.XtraEditors.SimpleButton btnCancel;
        private DevExpress.XtraEditors.SimpleButton btnOK;
        private DevExpress.XtraEditors.LabelControl labelControl16;
        private MicroFour.StrataFrame.UI.Windows.Forms.DevEx.ComboBoxEdit cboLocations;

    }
}

