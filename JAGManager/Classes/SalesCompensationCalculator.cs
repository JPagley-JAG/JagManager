using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace JAGManager.Classes
{
    class SalesCompensationCalculator
    {
        #region Constructors

        public SalesCompensationCalculator()
        {
        }
 
        #endregion

        #region Properties

        private decimal _paycheckBasePay;
        public decimal PaycheckBasePay
        {
            get { return _paycheckBasePay; }
            //set { _basePay = value; }
        }

        private string _paycheckBasePayDescription;
        public string PaycheckBasePayDescription
        {
            get { return _paycheckBasePayDescription; }
        }

        private decimal _paycheckPayrollDrawLessAdjustment;
        public decimal PaycheckPayrollDrawLessAdjustment
        {
            get { return _paycheckPayrollDrawLessAdjustment; }
        }

        private decimal _paycheckGrossPay;
        public decimal PaycheckGrossPay
        {
            get { return _paycheckGrossPay; }
        }

        private decimal _payrollDrawBalanceAdjustment;
        public decimal PayrollDrawBalanceAdjustment
        {
            get { return _payrollDrawBalanceAdjustment; }
        }

        private decimal _newDrawBalance;
        public decimal NewDrawBalance
        {
            get { return _newDrawBalance; }
        }

        private decimal _paycheckChristmasClubAdjustment;
        public decimal PaycheckChristmasClubAdjustment
        {
            get { return _paycheckChristmasClubAdjustment; }
        }

        #endregion

        #region Public Methods

        public void Compute(decimal hourlyWageTotal, decimal commissionsTotal, decimal christmasClubCommissionsTotal, decimal previousDrawBalance)
        {
            christmasClubCommissionsTotal = christmasClubCommissionsTotal * -1;
            
            decimal loPayrollDraw = 0;

            if (commissionsTotal > hourlyWageTotal)
            {
                // Payback draw balance
                if (previousDrawBalance > 0)
                {
                    loPayrollDraw = commissionsTotal - hourlyWageTotal;
                    if (previousDrawBalance > loPayrollDraw)
                    {
                        this._paycheckBasePay = commissionsTotal;
                        this._paycheckBasePayDescription = "Commissions";
                        this._paycheckPayrollDrawLessAdjustment = loPayrollDraw * -1;
                        this._paycheckGrossPay = commissionsTotal + christmasClubCommissionsTotal + (loPayrollDraw * -1);

                        this._payrollDrawBalanceAdjustment = loPayrollDraw * -1;

                        // Class Only and not used by the form
                        this._newDrawBalance = previousDrawBalance + (loPayrollDraw * -1) ;

                        this._paycheckChristmasClubAdjustment = christmasClubCommissionsTotal;
                    }
                    else // drawBalance < payrollDraw
                    {
                        this._paycheckBasePay = commissionsTotal;
                        this._paycheckBasePayDescription = "Commissions";
                        loPayrollDraw = previousDrawBalance;
                        this._paycheckPayrollDrawLessAdjustment = loPayrollDraw * -1;
                        this._paycheckGrossPay = commissionsTotal + christmasClubCommissionsTotal + (loPayrollDraw * -1);

                        this._payrollDrawBalanceAdjustment = loPayrollDraw * -1;
                        // Class Only and not used by the form
                        this._newDrawBalance = previousDrawBalance + (loPayrollDraw * -1);

                        this._paycheckChristmasClubAdjustment = christmasClubCommissionsTotal;
                    }
                }
                else // draw balance = 0
                {
                    loPayrollDraw = 0;
                    this._paycheckBasePay = commissionsTotal;
                    this._paycheckBasePayDescription = "Commissions";
                    this._paycheckPayrollDrawLessAdjustment = loPayrollDraw;
                    this._paycheckGrossPay = commissionsTotal + christmasClubCommissionsTotal;

                    this._payrollDrawBalanceAdjustment = loPayrollDraw;
                    // Class Only and not used by the form
                    this._newDrawBalance = previousDrawBalance + loPayrollDraw;

                    this._paycheckChristmasClubAdjustment = christmasClubCommissionsTotal;
                }
            }
            else // payroll > commissions
            {
                this._paycheckBasePay = hourlyWageTotal;
                this._paycheckBasePayDescription = "Hourly Wage";
                loPayrollDraw = hourlyWageTotal - commissionsTotal;
                this._paycheckPayrollDrawLessAdjustment = 0;
                this._paycheckGrossPay = hourlyWageTotal + christmasClubCommissionsTotal;

                this._payrollDrawBalanceAdjustment = loPayrollDraw;
                // Class Only and not used by the form
                this._newDrawBalance = previousDrawBalance + loPayrollDraw;

                this._paycheckChristmasClubAdjustment = christmasClubCommissionsTotal;
            }
        }


        #endregion
    }
}
