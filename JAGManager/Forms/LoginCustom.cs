using System;
using System.Windows.Forms;
using JAGManager.BusinessObjects;
using MicroFour.StrataFrame.Messaging;
using MicroFour.StrataFrame.Security;
using JAGManager.Classes;


namespace JAGManager.Forms
{
	public partial class LoginCustom : ILoginForm
	{

	#region  Private Fields 

		private const string DomainValueName = "DomainValue";
		private static string _HeaderTitle = "JAG Manager User Authentication";
		private static string _HeaderDesc = "Please enter user credentials below.";

	#endregion

	#region  Events 

		/// <summary>
		/// Occurs when the end-user attempts to authenticate.
		/// </summary>
		/// <param name="sender"></param>
		/// <param name="e"></param>
		/// <remarks></remarks>
		public event EventHandler AttemptLogin;

		/// <summary>
		/// Raises the AttemptLogin event.
		/// </summary>
		/// <remarks></remarks>
		protected virtual void OnAttemptLogin()
		{
			if (AttemptLogin != null)
				AttemptLogin(this, EventArgs.Empty);
		}

	#endregion

	#region  Public Properties 

		/// <summary>
		/// Gets or sets a value that determines whether this form allows the application to be closed
		/// from within it.
		/// </summary>
		/// <value></value>
		/// <returns></returns>
		/// <remarks></remarks>
		public bool AllowAppExit
		{
			get
			{
				return this.cmdExit.Enabled;
			}
			set
			{
				this.cmdExit.Enabled = value;
			}
		}

		/// <summary>
		/// Gets or sets the domain name the end-user has entered.
		/// </summary>
		/// <value></value>
		/// <returns></returns>
		/// <remarks></remarks>
		public string DomainName
		{
			get
			{
				return this.cboDomain.Text;
			}
			set
			{
				this.cboDomain.Text = value;
			}
		}

		/// <summary>
		/// Gets or sets the gradient form header title.
		/// </summary>
		/// <value></value>
		/// <returns></returns>
		/// <remarks></remarks>
		public static string HeaderTitle
		{
			get
			{
				return _HeaderTitle;
			}
			set
			{
				_HeaderTitle = value;
			}
		}

		/// <summary>
		/// Gets or set the gradient form header description
		/// </summary>
		/// <value></value>
		/// <returns></returns>
		/// <remarks></remarks>
		public static string HeaderDesc
		{
			get
			{
				return _HeaderDesc;
			}
			set
			{
				_HeaderDesc = value;
			}
		}

		/// <summary>
		/// Gets or sets the password entered by the end-user.
		/// </summary>
		/// <value></value>
		/// <returns></returns>
		/// <remarks></remarks>
		public string Password
		{
			get
			{
				return this.txtPassword.Text;
			}
			set
			{
				this.txtPassword.Text = value;
			}
		}

		/// <summary>
		/// Gets or sets a value that indicates whether the domain combo box is shown.
		/// </summary>
		/// <value></value>
		/// <returns></returns>
		/// <remarks></remarks>
		public bool ShowDomainBox
		{
			get
			{
				return this.cboDomain.Visible;
			}
			set
			{
				this.lblDomain.Visible = value;
				this.cboDomain.Visible = value;
				//'-- Set the height of the form
				//If value Then
				//    Me.Height = 231
				//Else
				//    Me.Height = 205
				//End If
			}
		}

		/// <summary>
		/// Gets or sets the username entered by the end-user.
		/// </summary>
		/// <value></value>
		/// <returns></returns>
		/// <remarks></remarks>
		public string Username
		{
			get
			{
				return this.txtUsername.Text;
			}
			set
			{
				this.txtUsername.Text = value;
			}
		}

	#endregion

	#region  Protected Methods 

		/// <summary>
		/// Overrides the OnLoad method of the base class.
		/// </summary>
		/// <param name="e"></param>
		/// <remarks></remarks>
		protected override void OnLoad(System.EventArgs e)
		{
			//-- Activate and show the form
			this.Activate();
			this.WindowState = FormWindowState.Normal;

			//-- Set the gradient form header
			this.GradientFormHeader1.Title = _HeaderTitle;
			this.GradientFormHeader1.DetailText = _HeaderDesc;

            //this.Text = "JAG Manager"; // 
            this.Text = GlobalVariablesConstants.ApplicationTitleLoginForm;

			//-- Base call
			base.OnLoad(e);
		}

	#endregion

	#region  Public Methods 

		/// <summary>
		/// Sets the DialogResult of the form to DialogResult.OK.
		/// </summary>
		/// <remarks></remarks>
		public void SetDialogResultToOK()
		{
			this.DialogResult = System.Windows.Forms.DialogResult.OK;
		}

		/// <summary>
		/// Sets the delay seconds on the form.
		/// </summary>
		/// <param name="Value"></param>
		/// <remarks></remarks>
		public void SetDelaySeconds(int Value)
		{
			if (Value == 0)
			{
				grpLogin.Title = "Login Details";
			}
			else
			{
				grpLogin.Title = "Retry Delay: " + Value.ToString() + " seconds";
			}
		}

		/// <summary>
		/// Sets the domain names within the domain combo box to the given values.
		/// </summary>
		/// <param name="DomainNames"></param>
		/// <remarks></remarks>
		public void SetDomainNames(string[] DomainNames)
		{
			this.cboDomain.Items.Clear();
			this.cboDomain.Items.AddRange(DomainNames);

			//-- Set the text on the domain names to the old value
			this.cboDomain.Text = this.Registry.ReadString(DomainValueName, string.Empty);
		}

		/// <summary>
		/// Disable form and its controls
		/// </summary>
		/// <remarks></remarks>
		public void SetFormDisabled()
		{
			this.txtPassword.Enabled = false;
			this.txtUsername.Enabled = false;
			this.cboDomain.Enabled = false;
			this.cmdOk.Enabled = false;
		}

		/// <summary>
		/// Enable form and its controls
		/// </summary>
		/// <remarks></remarks>
		public void SetFormEnabled()
		{
			this.txtPassword.Enabled = true;
			this.txtUsername.Enabled = true;
			this.cboDomain.Enabled = true;
			this.cmdOk.Enabled = true;
		}

		/// <summary>
		/// Show the user account is deactivated.
		/// </summary>
		/// <remarks></remarks>
		public void ShowAccountDeactivated()
		{
			MessageForm.ShowMessageByKey("SFSM_UserDeactivated");
		}

		/// <summary>
		/// Shows an authentication failed message to the end-user.
		/// </summary>
		/// <remarks></remarks>
		public void ShowAuthFailedMessage()
		{
			MessageForm.ShowMessageByKey("SFSM_PasswordAuthenticationFailed");
		}

		/// <summary>
		/// Shows login attempts exceeded message.
		/// </summary>
		/// <remarks></remarks>
		public void ShowLoginAttemptsExceeded()
		{
			MessageForm.ShowMessageByKey("SFSM_LoginAttemptsExceeded");
		}

		/// <summary>
		/// Shows a message to the end-user informing them that they do not have the required permission
		/// necessary to login to the system.
		/// </summary>
		/// <remarks></remarks>
		public void ShowLoginPermissionDenied()
		{
			MessageForm.ShowMessageByKey("SFSM_LoginPermissionDenied");
		}

	#endregion

    #region Private Methods

    private static bool UpdateLoginCache(string username, string password)
    {
        using (LoginCacheBO loBO = new LoginCacheBO())
        {
            loBO.FillByUsername(username);
            if (loBO.Count == 1)
            {
                loBO.Edit();
                loBO.lc_Password = password;
            }
            else
            {
                loBO.Add();
                loBO.lc_Password = password;
                loBO.lc_Username = username;

            }
            
            if (loBO.Save() == MicroFour.StrataFrame.Data.SaveUndoResult.Success)
            {
                return true;
            }
            else
            {
                MessageBox.Show(String.Format("Unexpected Error: Unable to save login credentials for {0}", username));
                return false;
            }

        }
    }

    #endregion

        #region  Event handlers

        /// <summary>
		/// Handles the cmdOk.Click event.
		/// </summary>
		/// <param name="sender"></param>
		/// <param name="e"></param>
		/// <remarks></remarks>
		private void cmdOk_Click(object sender, System.EventArgs e)
		{
			//-- Save off the selected domain text
			if (this.cboDomain.Text.Length > 0)
			{
				this.Registry.WriteValue(DomainValueName, this.cboDomain.Text);
			}

            string loUsername = this.txtUsername.Text;
            string loPassword = this.txtPassword.Text;

			//-- Raise the attempt login event
			this.OnAttemptLogin();

            // Do not remember the Administrator credentials
            if (loUsername.ToUpper() != "ADMINISTRATOR")
            {
                //MessageBox.Show("Current User is the administrator");
                if (chkRememberMe.Checked)
                {
                    UpdateLoginCache(loUsername, loPassword);
                    //MessageBox.Show(String.Format("Remember Me is checked for {0} PW: {1}", loUsername, loPassword));
                }
            }
		}

		/// <summary>
		/// Handles the cmdExit.Click event.
		/// </summary>
		/// <param name="sender"></param>
		/// <param name="e"></param>
		/// <remarks></remarks>
		private void cmdExit_Click(object sender, System.EventArgs e)
		{
			this.DialogResult = System.Windows.Forms.DialogResult.Cancel;
		}

	#endregion

	}
} //end of root name space