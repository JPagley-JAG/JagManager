namespace JAGManager.Forms
{
    partial class SpiffsApprovalHistoryForm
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
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(SpiffsApprovalHistoryForm));
            this.PanelControl1 = new DevExpress.XtraEditors.PanelControl();
            this.uctlSpiffsViewGrid1 = new JAGManager.UserControls.uctlSpiffsViewGrid();
            ((System.ComponentModel.ISupportInitialize)(this.PanelControl1)).BeginInit();
            this.PanelControl1.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.uctlSpiffsViewGrid1)).BeginInit();
            this.SuspendLayout();
            // 
            // PanelControl1
            // 
            this.PanelControl1.Controls.Add(this.uctlSpiffsViewGrid1);
            this.PanelControl1.Dock = System.Windows.Forms.DockStyle.Fill;
            this.PanelControl1.Location = new System.Drawing.Point(0, 0);
            this.PanelControl1.Name = "PanelControl1";
            this.PanelControl1.Size = new System.Drawing.Size(1106, 601);
            this.PanelControl1.TabIndex = 0;
            // 
            // uctlSpiffsViewGrid1
            // 
            this.uctlSpiffsViewGrid1.Dock = System.Windows.Forms.DockStyle.Fill;
            this.uctlSpiffsViewGrid1.Location = new System.Drawing.Point(2, 2);
            this.uctlSpiffsViewGrid1.Name = "uctlSpiffsViewGrid1";
            this.uctlSpiffsViewGrid1.ParentContainer = this;
            this.uctlSpiffsViewGrid1.ShowCashReceivedReportButton = true;
            this.uctlSpiffsViewGrid1.ShowDeletedBonusChecks = true;
            this.uctlSpiffsViewGrid1.ShowGridAutoFilterRow = true;
            this.uctlSpiffsViewGrid1.ShowGridFooter = true;
            this.uctlSpiffsViewGrid1.ShowGridGroupPanel = true;
            this.uctlSpiffsViewGrid1.ShowGridLayoutsOption = true;
            this.uctlSpiffsViewGrid1.ShowPrintPreviewButton = true;
            this.uctlSpiffsViewGrid1.Size = new System.Drawing.Size(1102, 597);
            this.uctlSpiffsViewGrid1.TabIndex = 0;
            // 
            // SpiffsApprovalHistoryForm
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(1106, 601);
            this.Controls.Add(this.PanelControl1);
            this.ErrorProviderBlinkStyle = System.Windows.Forms.ErrorBlinkStyle.BlinkIfDifferentError;
            this.ErrorProviderIconAlignment = System.Windows.Forms.ErrorIconAlignment.MiddleRight;
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.Sizable;
            this.Icon = ((System.Drawing.Icon)(resources.GetObject("$this.Icon")));
            this.Name = "SpiffsApprovalHistoryForm";
            this.Text = "Bonus Checks Approval History";
            ((System.ComponentModel.ISupportInitialize)(this.PanelControl1)).EndInit();
            this.PanelControl1.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.uctlSpiffsViewGrid1)).EndInit();
            this.ResumeLayout(false);

        }

        private DevExpress.XtraEditors.PanelControl PanelControl1;

        #endregion
        private UserControls.uctlSpiffsViewGrid uctlSpiffsViewGrid1;

    }
}

