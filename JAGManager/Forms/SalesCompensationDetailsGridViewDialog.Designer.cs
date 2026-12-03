namespace JAGManager.Forms
{
    partial class SalesCompensationDetailsGridViewDialog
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
            this.uctlSalesCompensationDetailsViewGrid1 = new JAGManager.UserControls.uctlSalesCompensationDetailsViewGrid();
            ((System.ComponentModel.ISupportInitialize)(this.PanelControl1)).BeginInit();
            this.PanelControl1.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.uctlSalesCompensationDetailsViewGrid1)).BeginInit();
            this.SuspendLayout();
            // 
            // PanelControl1
            // 
            this.PanelControl1.Controls.Add(this.uctlSalesCompensationDetailsViewGrid1);
            this.PanelControl1.Dock = System.Windows.Forms.DockStyle.Fill;
            this.PanelControl1.Location = new System.Drawing.Point(0, 0);
            this.PanelControl1.Name = "PanelControl1";
            this.PanelControl1.Size = new System.Drawing.Size(816, 268);
            this.PanelControl1.TabIndex = 0;
            // 
            // uctlSalesCompensationDetailsViewGrid1
            // 
            this.uctlSalesCompensationDetailsViewGrid1.Dock = System.Windows.Forms.DockStyle.Fill;
            this.uctlSalesCompensationDetailsViewGrid1.Location = new System.Drawing.Point(2, 2);
            this.uctlSalesCompensationDetailsViewGrid1.Name = "uctlSalesCompensationDetailsViewGrid1";
            this.uctlSalesCompensationDetailsViewGrid1.ParentContainer = this;
            this.uctlSalesCompensationDetailsViewGrid1.Size = new System.Drawing.Size(812, 264);
            this.uctlSalesCompensationDetailsViewGrid1.TabIndex = 0;
            // 
            // SalesCompensationDetailsViewDialog
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(816, 268);
            this.Controls.Add(this.PanelControl1);
            this.ErrorProviderBlinkStyle = System.Windows.Forms.ErrorBlinkStyle.BlinkIfDifferentError;
            this.ErrorProviderIconAlignment = System.Windows.Forms.ErrorIconAlignment.MiddleRight;
            this.Name = "SalesCompensationDetailsViewDialog";
            this.Text = "Sales Compensation Details";
            ((System.ComponentModel.ISupportInitialize)(this.PanelControl1)).EndInit();
            this.PanelControl1.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.uctlSalesCompensationDetailsViewGrid1)).EndInit();
            this.ResumeLayout(false);

        }

        private DevExpress.XtraEditors.PanelControl PanelControl1;

        #endregion
        private UserControls.uctlSalesCompensationDetailsViewGrid uctlSalesCompensationDetailsViewGrid1;

    }
}

