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
    public partial class SalesCompensationCalculatorForm : MicroFour.StrataFrame.UI.Windows.Forms.StandardForm
    {
        public SalesCompensationCalculatorForm()
        {
            InitializeComponent();
        }



        private void simpleButton1_Click(object sender, EventArgs e)
        {
            double commissionsTotal = Math.Round(Convert.ToDouble(this.commissionsTotal_calcEdit.EditValue), 2);
            double hourlyWageTotal = Math.Round(Convert.ToDouble(this.hourlyWageTotal_calcEdit.EditValue),2);
            double previousDrawBalance = Math.Round(Convert.ToDouble(this.previousDrawBalance_calcEdit.EditValue),2);
            double drawBalanceAdjustment = Math.Round(Convert.ToDouble(this.drawBalanceAdjustment_calcEdit.EditValue),2);
            double christmasClubCommissionsTotal = Math.Round(Convert.ToDouble(this.christmasClubCommissionsTotal_calcEdit.EditValue),2);
            this.Compute(hourlyWageTotal, commissionsTotal, christmasClubCommissionsTotal, previousDrawBalance, drawBalanceAdjustment);
 
        }

        private void Compute(double hourlyWageTotal, double commissionsTotal, double christmasClubCommissionsTotal, double previousDrawBalance, double drawBalanceAdjustment)
        {
            double loPayrollDraw = 0;
            christmasClubCommissionsTotal = christmasClubCommissionsTotal * -1;

            if (commissionsTotal > hourlyWageTotal)
            {
                // Payback draw balance
                if (previousDrawBalance > 0)
                {
                    loPayrollDraw = commissionsTotal - hourlyWageTotal;
                    if (previousDrawBalance > loPayrollDraw)
                    {
                        this.paycheckBasePay_calcEdit.EditValue = commissionsTotal;
                        this.lblPaycheckBasePayDescription.Text = "Commissions";
                        this.paycheckPayrollDrawLessAdjustment_calcEdit.EditValue = loPayrollDraw * -1;
                        this.paycheckGrossPay_calcEdit.EditValue = commissionsTotal + christmasClubCommissionsTotal + (loPayrollDraw * -1);

                        this.payrollDrawBalanceAdjustment_calcEdit.EditValue = loPayrollDraw * -1;
                        this.newDrawBalance_calcEdit.EditValue = Math.Round((previousDrawBalance + (loPayrollDraw * -1) + drawBalanceAdjustment),2);
                        this.paycheckChristmasClubAdjustment_calcEdit.EditValue = christmasClubCommissionsTotal;
                    }
                    else // drawBalance < payrollDraw
                    {
                        this.paycheckBasePay_calcEdit.EditValue = commissionsTotal;
                        this.lblPaycheckBasePayDescription.Text = "Commissions";
                        loPayrollDraw = previousDrawBalance;
                        this.paycheckPayrollDrawLessAdjustment_calcEdit.EditValue = loPayrollDraw * -1;
                        this.paycheckGrossPay_calcEdit.EditValue = commissionsTotal + christmasClubCommissionsTotal + (loPayrollDraw * -1);

                        this.payrollDrawBalanceAdjustment_calcEdit.EditValue = loPayrollDraw * -1;
                        this.newDrawBalance_calcEdit.EditValue = Math.Round((previousDrawBalance + (loPayrollDraw * -1) + drawBalanceAdjustment),2);
                        this.paycheckChristmasClubAdjustment_calcEdit.EditValue = christmasClubCommissionsTotal;


                    }
                }
                else // draw balance = 0
                {
                    loPayrollDraw = 0;
                    this.paycheckBasePay_calcEdit.EditValue = commissionsTotal;
                    this.lblPaycheckBasePayDescription.Text = "Commissions";
                    this.paycheckPayrollDrawLessAdjustment_calcEdit.EditValue = loPayrollDraw;
                    this.paycheckGrossPay_calcEdit.EditValue = commissionsTotal + christmasClubCommissionsTotal;

                    this.payrollDrawBalanceAdjustment_calcEdit.EditValue = loPayrollDraw;
                    this.newDrawBalance_calcEdit.EditValue = Math.Round((previousDrawBalance + loPayrollDraw + drawBalanceAdjustment),2);
                    this.paycheckChristmasClubAdjustment_calcEdit.EditValue = christmasClubCommissionsTotal;

                }

            }
            else // payroll > commissions
            {
                this.paycheckBasePay_calcEdit.EditValue = hourlyWageTotal;
                this.lblPaycheckBasePayDescription.Text = "Hourly Wage";
                loPayrollDraw = hourlyWageTotal - commissionsTotal;
                this.paycheckPayrollDrawLessAdjustment_calcEdit.EditValue = 0;
                this.paycheckGrossPay_calcEdit.EditValue = hourlyWageTotal + christmasClubCommissionsTotal;

                this.payrollDrawBalanceAdjustment_calcEdit.EditValue = loPayrollDraw;
                this.newDrawBalance_calcEdit.EditValue = Math.Round((previousDrawBalance + loPayrollDraw + drawBalanceAdjustment),2);
                this.paycheckChristmasClubAdjustment_calcEdit.EditValue = christmasClubCommissionsTotal;


            }

        }

        private void PanelControl1_Paint(object sender, PaintEventArgs e)
        {

        }

        private void btnCalculateClass_Click(object sender, EventArgs e)
        {
            decimal commissionsTotal = Convert.ToDecimal(this.commissionsTotal_calcEdit.EditValue);
            decimal hourlyWageTotal = Convert.ToDecimal(this.hourlyWageTotal_calcEdit.EditValue);
            decimal previousDrawBalance = Convert.ToDecimal(this.previousDrawBalance_calcEdit.EditValue);
            decimal christmasClubCommissionsTotal = Convert.ToDecimal(this.christmasClubCommissionsTotal_calcEdit.EditValue);
            decimal drawBalanceAdjustment = Math.Round(Convert.ToDecimal(this.drawBalanceAdjustment_calcEdit.EditValue), 2);
 
            SalesCompensationCalculator loCalc = new SalesCompensationCalculator();

            loCalc.Compute(hourlyWageTotal, commissionsTotal, christmasClubCommissionsTotal, previousDrawBalance);

            this.paycheckBasePay_class_calcEdit.EditValue = loCalc.PaycheckBasePay;
            this.lblPaycheckBasePayDescription_class.Text = loCalc.PaycheckBasePayDescription;
            this.paycheckPayrollDrawLessAdjustment_class_calcEdit.EditValue = loCalc.PaycheckPayrollDrawLessAdjustment;
            this.paycheckGrossPay_class_calcEdit.EditValue = loCalc.PaycheckGrossPay;

            this.payrollDrawBalanceAdjustment_class_calcEdit.EditValue = loCalc.PayrollDrawBalanceAdjustment;
            this.newDrawBalance_class_calcEdit.EditValue = loCalc.NewDrawBalance;
            this.paycheckChristmasClubAdjustment_class_calcEdit.EditValue = loCalc.PaycheckChristmasClubAdjustment;


        }
    }
}