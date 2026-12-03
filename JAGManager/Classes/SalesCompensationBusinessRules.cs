using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using JAGManager.BusinessObjects;

namespace JAGManager.Classes
{
    public sealed class SalesCompensationBusinessRules
    {
        public static System.Decimal GetDetailsARTotal(int sc_PK)
        {
            using (SalesCompensationDetailsBO loBO = new SalesCompensationDetailsBO())
            {
                loBO.FillByParentPrimaryKey(sc_PK);
                if (loBO.Count > 0)
                {
                    string loComputeString = string.Format("Sum({0})", SalesCompensationDetailsViewBO.SalesCompensationDetailsViewBOFieldNames.scd_ARAmount.ToString());
                    return Convert.ToDecimal(loBO.CurrentDataTable.Compute(loComputeString, ""));
                }
            }
            return 0;
        }

        public static System.Decimal GetSalesPersonChristmasClubBalance(int sc_sp_PK, DateTime sc_PayrollDate)
        {

            decimal loDetailsSalesPersonChristmasClubSum = GetDetailsSalesPersonCommissionsChristmasClubSum(sc_sp_PK, sc_PayrollDate);            
            decimal loSalesPersonChristmasClubAdjustmentSum = GetSalesPersonChristmasClubAdjustmentSum(sc_sp_PK, sc_PayrollDate);
            return loDetailsSalesPersonChristmasClubSum + loSalesPersonChristmasClubAdjustmentSum;
        }


        public static System.Decimal GetSalesPersonChristmasClubAdjustmentSum(int sc_sp_PK, DateTime sc_PayrollDate)
        {
            using (SalesCompensationViewBO loBO = new SalesCompensationViewBO())
            {
                loBO.FillBySalesPersonPKAndOnOrBeforePayrollDate(sc_sp_PK, sc_PayrollDate);
                if (loBO.Count > 0)
                {
                    string loComputeString = string.Format("Sum({0})", SalesCompensationViewBO.SalesCompensationViewBOFieldNames.sc_ChristmasClubAdjustmentAmount.ToString());
                    decimal loAmount = Convert.ToDecimal(loBO.CurrentDataTable.Compute(loComputeString, ""));

                    return loAmount;
                }
            }
            return 0;
        }

        public static System.Decimal GetDetailsMonthEndSpiffTotal(int sc_PK)
        {
            using (SalesCompensationDetailsBO loBO = new SalesCompensationDetailsBO())
            {
                loBO.FillByParentPrimaryKey(sc_PK);
                if (loBO.Count > 0)
                {
                    string loComputeString = string.Format("Sum({0})", SalesCompensationDetailsViewBO.SalesCompensationDetailsViewBOFieldNames.scd_MonthEndSpiffAmount.ToString());
                    return Convert.ToDecimal(loBO.CurrentDataTable.Compute(loComputeString, ""));
                }
            }
            return 0;
        }


        public static System.Decimal GetDetailsSpiffTotal(int sc_PK)
        {
            using (SalesCompensationDetailsBO loBO = new SalesCompensationDetailsBO())
            {
                loBO.FillByParentPrimaryKey(sc_PK);
                if (loBO.Count > 0)
                {
                    string loComputeString = string.Format("Sum({0})", SalesCompensationDetailsViewBO.SalesCompensationDetailsViewBOFieldNames.scd_SpiffAmount.ToString());
                    return Convert.ToDecimal(loBO.CurrentDataTable.Compute(loComputeString, ""));
                }
            }
            return 0;
        }

        public static System.Decimal GetPayrollBaseBay(decimal payrollTrainingSalaryAmount, decimal payrollSalaryAmount, decimal payrollHourlyWageTotal, decimal detailsCommissionsTotal, decimal payrollSalaryToIncludeCommissionsAmount)
        {
            if (payrollTrainingSalaryAmount > 0)
            {
                return payrollTrainingSalaryAmount + detailsCommissionsTotal; //sc_CustomField_DetailsCommissionsTotal);
            }

            if (payrollSalaryAmount > 0)
            {
                return payrollSalaryAmount;
            }

            if (payrollSalaryToIncludeCommissionsAmount > 0)
            {
                return payrollSalaryToIncludeCommissionsAmount + detailsCommissionsTotal; //sc_CustomField_DetailsCommissionsTotal);
            }


            //double loValue = Convert.ToDouble(proj_ProbabilityPercentage);
            if (payrollHourlyWageTotal > detailsCommissionsTotal)
                return Convert.ToDecimal(payrollHourlyWageTotal);
            else
                return detailsCommissionsTotal;
        }

        public static System.String GetPayrollBasePayDescription(decimal payrollTrainingSalaryAmount, decimal payrollSalaryAmount, decimal payrollHourlyWageTotal, decimal detailsCommissionsTotal, decimal payrollSalaryToIncludeCommissionsAmount)
        {

            if (payrollTrainingSalaryAmount > 0)
            {
                return "Training";
            }

            if (payrollSalaryAmount > 0)
            {
                return "Salary";
            }

            if (payrollSalaryToIncludeCommissionsAmount > 0)
            {
                return "Salary + Commissions";
            }

            if (payrollHourlyWageTotal > detailsCommissionsTotal)
                return "Payroll";
            else
                return "Commissions";

        }

        public static System.Decimal GetPayrollDrawMinusAdjustmentAmount(Decimal payrollDrawBalanceAdjustmentAmount)
        {
            if (payrollDrawBalanceAdjustmentAmount < 0)
                return payrollDrawBalanceAdjustmentAmount;
            else
                return 0;
        }


        public static System.Decimal GetPayrollGrossPay(Decimal payrollBasePay, Decimal payrollDrawBalanceAdjustmentAmount, Decimal details_CommissionsChristmasClubTotal)
        {
            if (payrollDrawBalanceAdjustmentAmount < 0)
                return payrollBasePay + payrollDrawBalanceAdjustmentAmount - details_CommissionsChristmasClubTotal;
            else
                return payrollBasePay - details_CommissionsChristmasClubTotal;
        }

        public static System.Decimal GetDetailsCommissionsChristmasClubSum(int sc_PK)
        {
            using (SalesCompensationDetailsBO loBO = new SalesCompensationDetailsBO())
            {
                loBO.FillBySC_PK(sc_PK);
                if (loBO.Count > 0)
                {
                    string loComputeString = string.Format("Sum({0})", SalesCompensationDetailsBO.SalesCompensationDetailsBOFieldNames.scd_Commission_ChristmasClubAmount.ToString());
                    return Convert.ToDecimal(loBO.CurrentDataTable.Compute(loComputeString, ""));
                }
            }
            return 0;
        }

        public static System.Decimal GetDetailsSalesPersonCommissionsChristmasClubSum(int sc_sp_PK, DateTime sc_PayrollDate)
        {
            using (SalesCompensationDetailsViewBO loBO = new SalesCompensationDetailsViewBO())
            {
                loBO.FillBySalesPersonPKAndOnOrBeforePayrollDate(sc_sp_PK, sc_PayrollDate);
                if (loBO.Count > 0)
                {
                    string loComputeString = string.Format("Sum({0})", SalesCompensationDetailsViewBO.SalesCompensationDetailsViewBOFieldNames.scd_Commission_ChristmasClubAmount.ToString());
                    object loSum = loBO.CurrentDataTable.Compute(loComputeString, "");
                    if (loSum != DBNull.Value)
                        return Convert.ToDecimal(loSum);
                    else
                        return 0;
                }
            }
            return 0;
        }


        public static System.Decimal GetDetailsCommissionsTotal(int sc_PK_Value)
        {
            using (SalesCompensationDetailsBO loBO = new SalesCompensationDetailsBO())
            {
                loBO.FillByParentPrimaryKey(sc_PK_Value);
                if (loBO.Count > 0)
                {
                    string loComputeString = string.Format("Sum({0})", SalesCompensationDetailsBO.SalesCompensationDetailsBOFieldNames.scd_Commission_NewVehicleAmount.ToString());
                    decimal loNewVehicleAmmountSum = Convert.ToDecimal(loBO.CurrentDataTable.Compute(loComputeString, ""));
                    loComputeString = string.Format("Sum({0})", SalesCompensationDetailsBO.SalesCompensationDetailsBOFieldNames.scd_Commission_UsedVehicleAmount.ToString());
                    decimal loUsedVehicleAmmountSum = Convert.ToDecimal(loBO.CurrentDataTable.Compute(loComputeString, ""));
                    return (loNewVehicleAmmountSum + loUsedVehicleAmmountSum);
                }
            }
            return 0;
        }

        //public static System.Decimal GetDetailsCommissionsSalesAmountSum(int sc_PK_Value)
        //{
        //    using (SalesCompensationDetailsBO loBO = new SalesCompensationDetailsBO())
        //    {
        //        loBO.FillByParentPrimaryKey(sc_PK_Value);
        //        if (loBO.Count > 0)
        //        {
        //            string loComputeString = string.Format("Sum({0})", SalesCompensationDetailsBO.SalesCompensationDetailsBOFieldNames.scd_Commission_SalesAmount.ToString());
        //            decimal loSalesAmmountSum = Convert.ToDecimal(loBO.CurrentDataTable.Compute(loComputeString, ""));
        //            return loSalesAmmountSum;
        //        }
        //    }
        //    return 0;
        //}

        public static System.Decimal GetSalesPersonDrawBalanceAdjustmentAmountSum(int sc_sp_PK, DateTime sc_PayrollDate, int sc_PK_Value) //, decimal sc_DrawBalanceAdjustmentAmount)
        {
            using (SalesCompensationViewBO loBO = new SalesCompensationViewBO())
            {
                loBO.FillBySalesPersonPKAndOnOrBeforePayrollDate(sc_sp_PK, sc_PayrollDate);
                if (loBO.Count > 0)
                {
                    string loComputeString = string.Format("Sum({0})", SalesCompensationViewBO.SalesCompensationViewBOFieldNames.sc_PayrollDrawBalanceAdjustmentAmount.ToString());
                    decimal loPayrollDrawAdj = Convert.ToDecimal(loBO.CurrentDataTable.Compute(loComputeString, ""));
                    string loComputeString2 = string.Format("Sum({0})", SalesCompensationViewBO.SalesCompensationViewBOFieldNames.sc_DrawBalanceAdjustmentAmount.ToString());
                    decimal loDrawAdj = Convert.ToDecimal(loBO.CurrentDataTable.Compute(loComputeString2, ""));

                    // The field condition scd_IsSpiffAmountApplyToPayrollDraw is no longer used.
                    decimal loSpiffPreviousAdj =  GetDetailsSpiffsApplyToSalesPersonPreviousDrawBalanceAdjustmentAmountSum(sc_sp_PK, sc_PayrollDate);                    
                    //public static System.Decimal GetDetailsSpiffsApplyToSalesPersonPreviousDrawBalanceAdjustmentAmountSum(int sc_sp_PK, DateTime sc_PayrollDate)
                    //{
                    //    using (SalesCompensationDetailsViewBO loBO = new SalesCompensationDetailsViewBO())
                    //    {
                    //        loBO.FillBySalesPersonPKAndIsSpiffAmountApplyToPayrollDrawAndBeforePayrollDate(sc_sp_PK, sc_PayrollDate);
                    
                                    //public void FillBySalesPersonPKAndIsSpiffAmountApplyToPayrollDrawAndBeforePayrollDate(int salesPersonPK, DateTime payrollDate)
                                    //{
                                    //    string loSQL = String.Format("SELECT * FROM {0} WHERE {1} = @salesPersonPK AND {2} < @payrollDate AND {3} = 1 ", TableName, SalesCompensationDetailsViewBOFieldNames.sc_sp_PK.ToString(), SalesCompensationDetailsViewBOFieldNames.sc_PayrollDate.ToString(), SalesCompensationDetailsViewBOFieldNames.scd_IsSpiffAmountApplyToPayrollDraw.ToString());
                                    //    using (SqlCommand cmd = new SqlCommand(loSQL))
                                    //    {
                                    //        cmd.Parameters.AddWithValue("@salesPersonPK", salesPersonPK).SqlDbType = SqlDbType.Int;
                                    //        cmd.Parameters.AddWithValue("@payrollDate", payrollDate).SqlDbType = SqlDbType.DateTime;
                                    //        this.FillDataTable(cmd);
                                    //    }
                                    //}
                    
                    
                    //        if (loBO.Count > 0)
                    //        {
                    //            string loComputeString = string.Format("Sum({0})", SalesCompensationDetailsViewBO.SalesCompensationDetailsViewBOFieldNames.scd_SpiffAmount.ToString());
                    //            decimal loSpiffAdj = Convert.ToDecimal(loBO.CurrentDataTable.Compute(loComputeString, ""));
                    //            return loSpiffAdj;
                    //        }
                    //    }
                    //    return 0;
                    //}


                    // The field condition scd_IsSpiffAmountApplyToPayrollDraw is no longer used.
                    decimal loSpiffPayollAdj = GetDetailsSpiffsApplyToSalesPersonDrawBalanceAdjustmentAmountSum(sc_PK_Value);

                    //public static System.Decimal GetDetailsSpiffsApplyToSalesPersonDrawBalanceAdjustmentAmountSum(int sc_PK_Value) //, decimal sc_DrawBalanceAdjustmentAmount)
                    //{
                    //    using (SalesCompensationDetailsViewBO loBO = new SalesCompensationDetailsViewBO())
                    //    {
                    //        loBO.FillBySalesCompensationPrimaryKeyValueAndIsApplyToPayrollDraw(sc_PK_Value);
                    
                    
                                    //public void FillBySalesCompensationPrimaryKeyValueAndIsApplyToPayrollDraw(int salesCompensationPrimaryKeyValue)
                                    //{
                                    //    using (SqlCommand cmd = new SqlCommand(String.Format("SELECT * FROM {0} WHERE {1} = {2} AND {3} = 1", TableName, SalesCompensationDetailsViewBOFieldNames.sc_PK.ToString(), salesCompensationPrimaryKeyValue, SalesCompensationDetailsViewBOFieldNames.scd_IsSpiffAmountApplyToPayrollDraw.ToString())))
                                    //    {
                                    //        this.FillDataTable(cmd);
                                    //    }
                                    //}
                    
                    
                    
                    //        if (loBO.Count > 0)
                    //        {
                    //            string loComputeString = string.Format("Sum({0})", SalesCompensationDetailsViewBO.SalesCompensationDetailsViewBOFieldNames.scd_SpiffAmount.ToString());
                    //            decimal loSpiffAdj = Convert.ToDecimal(loBO.CurrentDataTable.Compute(loComputeString, ""));
                    //            return loSpiffAdj;
                    //       }
                    //    }
                    //    return 0;
                    //}
                    
                    
                    
                    
                    decimal loSiffAdjTotal = loSpiffPayollAdj + loSpiffPreviousAdj;

                    
                    
                    decimal loValue = Math.Round(loPayrollDrawAdj, 2);

                    if (loSiffAdjTotal > (loValue + loDrawAdj))
                        return 0;
                    else
                        return loValue + loDrawAdj + (loSiffAdjTotal * -1); // +sc_DrawBalanceAdjustmentAmount; ; // +(decimal)loDrawAdj2;
                }
            }
            return 0;
        }

        public static System.Decimal GetSalesPersonPreviousDrawBalanceAdjustmentAmountSum(int sc_sp_PK, DateTime sc_PayrollDate)
        {
            using (SalesCompensationViewBO loBO = new SalesCompensationViewBO())
            {
                loBO.FillBySalesPersonPKAndLessThanPayrollDate(sc_sp_PK, sc_PayrollDate);
                if (loBO.Count > 0)
                {
                    string loComputeString = string.Format("Sum({0})", SalesCompensationViewBO.SalesCompensationViewBOFieldNames.sc_PayrollDrawBalanceAdjustmentAmount.ToString());
                    decimal loPayrollDrawAdj = Convert.ToDecimal(loBO.CurrentDataTable.Compute(loComputeString, ""));
                    string loComputeString2 = string.Format("Sum({0})", SalesCompensationViewBO.SalesCompensationViewBOFieldNames.sc_DrawBalanceAdjustmentAmount.ToString());
                    decimal loDrawAdj = Convert.ToDecimal(loBO.CurrentDataTable.Compute(loComputeString2, ""));

                    decimal loSpiffAdj = GetDetailsSpiffsApplyToSalesPersonPreviousDrawBalanceAdjustmentAmountSum(sc_sp_PK, sc_PayrollDate);

                    decimal loReturnValue = (loPayrollDrawAdj + loDrawAdj);


                    if (loSpiffAdj > loReturnValue)
                        return 0;
                    else
                        return loReturnValue + (loSpiffAdj * -1); // +sc_DrawBalanceAdjustmentAmount; ; // +(decimal)loDrawAdj2;

                }
            }
            return 0;
        }

        public static System.Decimal GetDetailsSpiffsApplyToSalesPersonDrawBalanceAdjustmentAmountSum(int sc_PK_Value) //, decimal sc_DrawBalanceAdjustmentAmount)
        {
            // Note:  The field condition scd_IsSpiffAmountApplyToPayrollDraw is no longer used in the SalesCompenations Details records.

            //using (SalesCompensationDetailsViewBO loBO = new SalesCompensationDetailsViewBO())
            //{
            //    loBO.FillBySalesCompensationPrimaryKeyValueAndIsApplyToPayrollDraw(sc_PK_Value);
            //    if (loBO.Count > 0)
            //    {
            //        string loComputeString = string.Format("Sum({0})", SalesCompensationDetailsViewBO.SalesCompensationDetailsViewBOFieldNames.scd_SpiffAmount.ToString());
            //        decimal loSpiffAdj = Convert.ToDecimal(loBO.CurrentDataTable.Compute(loComputeString, ""));
            //        return loSpiffAdj;
            //   }
            //}
            return 0;
        }

        public static System.Decimal GetDetailsSpiffsApplyToSalesPersonPreviousDrawBalanceAdjustmentAmountSum(int sc_sp_PK, DateTime sc_PayrollDate)
        {
            // Note:  The field condition scd_IsSpiffAmountApplyToPayrollDraw is no longer used in the SalesCompenations Details records.

            //using (SalesCompensationDetailsViewBO loBO = new SalesCompensationDetailsViewBO())
            //{
            //    loBO.FillBySalesPersonPKAndIsSpiffAmountApplyToPayrollDrawAndBeforePayrollDate(sc_sp_PK, sc_PayrollDate);
            //    if (loBO.Count > 0)
            //    {
            //        string loComputeString = string.Format("Sum({0})", SalesCompensationDetailsViewBO.SalesCompensationDetailsViewBOFieldNames.scd_SpiffAmount.ToString());
            //        decimal loSpiffAdj = Convert.ToDecimal(loBO.CurrentDataTable.Compute(loComputeString, ""));
            //        return loSpiffAdj;
            //    }
            //}
            return 0;
        }

        public static System.Decimal GetNotesFromPreviousSalesCompensationRecord(int sc_sp_PK, DateTime sc_PayrollDate)
        {
            // Note:  The field condition scd_IsSpiffAmountApplyToPayrollDraw is no longer used in the SalesCompenations Details records.

            //using (SalesCompensationViewBO loBO = new SalesCompensationViewBO())
            //{
            //    loBO.FillBySalesPersonPKAndIsSpiffAmountApplyToPayrollDrawAndBeforePayrollDate(sc_sp_PK, sc_PayrollDate);
            //    if (loBO.Count > 0)
            //    {
            //        string loComputeString = string.Format("Sum({0})", SalesCompensationDetailsViewBO.SalesCompensationDetailsViewBOFieldNames.scd_SpiffAmount.ToString());
            //        decimal loSpiffAdj = Convert.ToDecimal(loBO.CurrentDataTable.Compute(loComputeString, ""));
            //        return loSpiffAdj;
            //    }
            //}
            return 0;
        }
    }
}
