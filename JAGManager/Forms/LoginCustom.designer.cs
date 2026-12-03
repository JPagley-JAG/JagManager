using System;
using System.Windows.Forms;
using MicroFour.StrataFrame.Messaging;
using MicroFour.StrataFrame.Security;

namespace JAGManager.Forms
{
	[Microsoft.VisualBasic.CompilerServices.DesignerGenerated()]
	public partial class LoginCustom : MicroFour.StrataFrame.UI.Windows.Forms.StandardForm
	{

		//Form overrides dispose to clean up the component list.
		public LoginCustom()
		{
			InitializeComponent();
		}
		[System.Diagnostics.DebuggerNonUserCode()]
		protected override void Dispose(bool disposing)
		{
			if (disposing && components != null)
			{
				components.Dispose();
			}
			base.Dispose(disposing);
		}

		//Required by the Windows Form Designer
		private System.ComponentModel.IContainer components;

		//NOTE: The following procedure is required by the Windows Form Designer
		//It can be modified using the Windows Form Designer.  
		//Do not modify it using the code editor.
		[System.Diagnostics.DebuggerStepThrough()]
		private void InitializeComponent()
		{
            this.components = new System.ComponentModel.Container();
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(LoginCustom));
            this.lblUsername = new System.Windows.Forms.Label();
            this.lblPassword = new System.Windows.Forms.Label();
            this.txtUsername = new System.Windows.Forms.TextBox();
            this.txtPassword = new System.Windows.Forms.TextBox();
            this.cmdOk = new System.Windows.Forms.Button();
            this.GradientFormHeader1 = new MicroFour.StrataFrame.UI.Windows.Forms.GradientFormHeader(this.components);
            this.Registry = new MicroFour.StrataFrame.Win32.RegistryRepository(this.components);
            this.cmdExit = new System.Windows.Forms.Button();
            this.cboDomain = new System.Windows.Forms.ComboBox();
            this.grpLogin = new MicroFour.StrataFrame.UI.Windows.Forms.ThemedGroupBox();
            this.chkRememberMe = new MicroFour.StrataFrame.UI.Windows.Forms.CheckBox();
            this.DefaultApplicationTheme1 = new MicroFour.StrataFrame.UI.Windows.Forms.DefaultApplicationTheme(this.components);
            this.lblDomain = new System.Windows.Forms.Label();
            ((System.ComponentModel.ISupportInitialize)(this.grpLogin)).BeginInit();
            this.grpLogin.SuspendLayout();
            this.SuspendLayout();
            // 
            // lblUsername
            // 
            this.lblUsername.AutoSize = true;
            this.lblUsername.Location = new System.Drawing.Point(13, 35);
            this.lblUsername.Name = "lblUsername";
            this.lblUsername.Size = new System.Drawing.Size(61, 13);
            this.lblUsername.TabIndex = 1;
            this.lblUsername.Text = "User name:";
            // 
            // lblPassword
            // 
            this.lblPassword.AutoSize = true;
            this.lblPassword.Location = new System.Drawing.Point(18, 61);
            this.lblPassword.Name = "lblPassword";
            this.lblPassword.Size = new System.Drawing.Size(56, 13);
            this.lblPassword.TabIndex = 3;
            this.lblPassword.Text = "Password:";
            // 
            // txtUsername
            // 
            this.txtUsername.Location = new System.Drawing.Point(111, 32);
            this.txtUsername.Name = "txtUsername";
            this.txtUsername.Size = new System.Drawing.Size(205, 20);
            this.txtUsername.TabIndex = 2;
            // 
            // txtPassword
            // 
            this.txtPassword.Location = new System.Drawing.Point(111, 58);
            this.txtPassword.Name = "txtPassword";
            this.txtPassword.Size = new System.Drawing.Size(205, 20);
            this.txtPassword.TabIndex = 4;
            this.txtPassword.UseSystemPasswordChar = true;
            // 
            // cmdOk
            // 
            this.cmdOk.Location = new System.Drawing.Point(340, 30);
            this.cmdOk.Name = "cmdOk";
            this.cmdOk.Size = new System.Drawing.Size(75, 23);
            this.cmdOk.TabIndex = 7;
            this.cmdOk.Text = "&OK";
            this.cmdOk.UseVisualStyleBackColor = true;
            this.cmdOk.Click += new System.EventHandler(this.cmdOk_Click);
            // 
            // GradientFormHeader1
            // 
            this.GradientFormHeader1.DetailText = "Please enter your username and password below.";
            this.GradientFormHeader1.Dock = System.Windows.Forms.DockStyle.Top;
            this.GradientFormHeader1.HeaderImage = ((System.Drawing.Image)(resources.GetObject("GradientFormHeader1.HeaderImage")));
            this.GradientFormHeader1.Location = new System.Drawing.Point(0, 0);
            this.GradientFormHeader1.Name = "GradientFormHeader1";
            this.GradientFormHeader1.ParentContainer = this;
            this.GradientFormHeader1.PropertyToLocalize = "Title";
            this.GradientFormHeader1.Size = new System.Drawing.Size(502, 60);
            this.GradientFormHeader1.TabIndex = 0;
            this.GradientFormHeader1.TabStop = false;
            this.GradientFormHeader1.Title = "User Authentication";
            // 
            // Registry
            // 
            this.Registry.RegistryKey = "HKEY_LOCAL_MACHINE\\Software\\MicroFour\\StrataFrame\\Security\\LoginForm";
            // 
            // cmdExit
            // 
            this.cmdExit.DialogResult = System.Windows.Forms.DialogResult.Cancel;
            this.cmdExit.Location = new System.Drawing.Point(340, 59);
            this.cmdExit.Name = "cmdExit";
            this.cmdExit.Size = new System.Drawing.Size(75, 23);
            this.cmdExit.TabIndex = 10;
            this.cmdExit.Text = "&Exit";
            this.cmdExit.UseVisualStyleBackColor = true;
            this.cmdExit.Click += new System.EventHandler(this.cmdExit_Click);
            // 
            // cboDomain
            // 
            this.cboDomain.FormattingEnabled = true;
            this.cboDomain.Location = new System.Drawing.Point(252, 12);
            this.cboDomain.Name = "cboDomain";
            this.cboDomain.Size = new System.Drawing.Size(162, 21);
            this.cboDomain.TabIndex = 6;
            // 
            // grpLogin
            // 
            this.grpLogin.Controls.Add(this.chkRememberMe);
            this.grpLogin.Controls.Add(this.lblUsername);
            this.grpLogin.Controls.Add(this.lblPassword);
            this.grpLogin.Controls.Add(this.txtUsername);
            this.grpLogin.Controls.Add(this.txtPassword);
            this.grpLogin.Controls.Add(this.cmdExit);
            this.grpLogin.Controls.Add(this.cmdOk);
            this.grpLogin.Location = new System.Drawing.Point(12, 66);
            this.grpLogin.Name = "grpLogin";
            this.grpLogin.ParentContainer = this;
            this.grpLogin.Size = new System.Drawing.Size(478, 119);
            this.grpLogin.TabIndex = 11;
            this.grpLogin.Title = "Login Details";
            // 
            // chkRememberMe
            // 
            this.chkRememberMe.AutoSize = true;
            this.chkRememberMe.BusinessObjectEvaluated = true;
            this.chkRememberMe.Location = new System.Drawing.Point(112, 93);
            this.chkRememberMe.Name = "chkRememberMe";
            this.chkRememberMe.ParentContainer = this;
            this.chkRememberMe.Size = new System.Drawing.Size(95, 17);
            this.chkRememberMe.TabIndex = 11;
            this.chkRememberMe.Text = "Remember Me";
            // 
            // DefaultApplicationTheme1
            // 
            this.DefaultApplicationTheme1.SynchronizingObject = this;
            this.DefaultApplicationTheme1.Theme = MicroFour.StrataFrame.UI.Windows.Forms.ApplicationThemeName.CoolBreeze;
            // 
            // lblDomain
            // 
            this.lblDomain.AutoSize = true;
            this.lblDomain.Location = new System.Drawing.Point(200, 15);
            this.lblDomain.Name = "lblDomain";
            this.lblDomain.Size = new System.Drawing.Size(46, 13);
            this.lblDomain.TabIndex = 5;
            this.lblDomain.Text = "Domain:";
            // 
            // LoginCustom
            // 
            this.AcceptButton = this.cmdOk;
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.CancelButton = this.cmdExit;
            this.ClientSize = new System.Drawing.Size(502, 194);
            this.ControlBox = false;
            this.Controls.Add(this.grpLogin);
            this.Controls.Add(this.cboDomain);
            this.Controls.Add(this.lblDomain);
            this.Controls.Add(this.GradientFormHeader1);
            this.ErrorProviderBlinkStyle = System.Windows.Forms.ErrorBlinkStyle.BlinkIfDifferentError;
            this.ErrorProviderIconAlignment = System.Windows.Forms.ErrorIconAlignment.MiddleRight;
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedToolWindow;
            this.Icon = ((System.Drawing.Icon)(resources.GetObject("$this.Icon")));
            this.Name = "LoginCustom";
            this.ShowInTaskbar = true;
            this.Text = " ";
            ((System.ComponentModel.ISupportInitialize)(this.grpLogin)).EndInit();
            this.grpLogin.ResumeLayout(false);
            this.grpLogin.PerformLayout();
            this.ResumeLayout(false);
            this.PerformLayout();

		}
		internal System.Windows.Forms.Label lblUsername;
		internal System.Windows.Forms.Label lblPassword;
		internal System.Windows.Forms.TextBox txtUsername;
		internal System.Windows.Forms.TextBox txtPassword;
		internal System.Windows.Forms.Button cmdOk;
		internal MicroFour.StrataFrame.UI.Windows.Forms.GradientFormHeader GradientFormHeader1;
		internal MicroFour.StrataFrame.Win32.RegistryRepository Registry;
		internal System.Windows.Forms.Button cmdExit;
        internal System.Windows.Forms.ComboBox cboDomain;
        internal MicroFour.StrataFrame.UI.Windows.Forms.ThemedGroupBox grpLogin;
		internal MicroFour.StrataFrame.UI.Windows.Forms.DefaultApplicationTheme DefaultApplicationTheme1;
        private MicroFour.StrataFrame.UI.Windows.Forms.CheckBox chkRememberMe;
        internal Label lblDomain;
	}

} //end of root namespace