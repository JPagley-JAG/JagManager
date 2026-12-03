namespace JAGManager.Forms
{
    partial class SpiffsApprovalForm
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
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(SpiffsApprovalForm));
            this.PanelControl1 = new DevExpress.XtraEditors.PanelControl();
            this.uctlSpiffsEditGrid1 = new JAGManager.UserControls.uctlSpiffsEditGrid();
            ((System.ComponentModel.ISupportInitialize)(this.PanelControl1)).BeginInit();
            this.PanelControl1.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.uctlSpiffsEditGrid1)).BeginInit();
            this.SuspendLayout();
            // 
            // PanelControl1
            // 
            this.PanelControl1.Controls.Add(this.uctlSpiffsEditGrid1);
            this.PanelControl1.Dock = System.Windows.Forms.DockStyle.Fill;
            this.PanelControl1.Location = new System.Drawing.Point(0, 0);
            this.PanelControl1.Name = "PanelControl1";
            this.PanelControl1.Size = new System.Drawing.Size(1088, 542);
            this.PanelControl1.TabIndex = 0;
            // 
            // uctlSpiffsEditGrid1
            // 
            this.uctlSpiffsEditGrid1.Dock = System.Windows.Forms.DockStyle.Fill;
            this.uctlSpiffsEditGrid1.Location = new System.Drawing.Point(2, 2);
            this.uctlSpiffsEditGrid1.Margin = new System.Windows.Forms.Padding(2);
            this.uctlSpiffsEditGrid1.Name = "uctlSpiffsEditGrid1";
            this.uctlSpiffsEditGrid1.ParentContainer = this;
            this.uctlSpiffsEditGrid1.Size = new System.Drawing.Size(1084, 538);
            this.uctlSpiffsEditGrid1.TabIndex = 0;
            // 
            // SpiffsApprovalForm
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.AutoShowDeleteConfirmation = false;
            this.AutoShowSaveChangesMessage = false;
            this.ClientSize = new System.Drawing.Size(1088, 542);
            this.Controls.Add(this.PanelControl1);
            this.ErrorProviderBlinkStyle = System.Windows.Forms.ErrorBlinkStyle.BlinkIfDifferentError;
            this.ErrorProviderIconAlignment = System.Windows.Forms.ErrorIconAlignment.MiddleRight;
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.Sizable;
            this.Icon = ((System.Drawing.Icon)(resources.GetObject("$this.Icon")));
            this.Name = "SpiffsApprovalForm";
            this.Text = "Bonus Check Approval";
            this.FormClosing += new System.Windows.Forms.FormClosingEventHandler(this.SpiffsApprovalForm_FormClosing);
            this.Load += new System.EventHandler(this.SpiffsApprovalForm_Load);
            ((System.ComponentModel.ISupportInitialize)(this.PanelControl1)).EndInit();
            this.PanelControl1.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.uctlSpiffsEditGrid1)).EndInit();
            this.ResumeLayout(false);

        }

        private DevExpress.XtraEditors.PanelControl PanelControl1;

        #endregion

        private UserControls.uctlSpiffsEditGrid uctlSpiffsEditGrid1;

    }
}

