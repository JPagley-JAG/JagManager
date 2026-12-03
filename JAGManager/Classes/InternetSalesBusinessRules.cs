using JAGManager.BusinessObjects;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace JAGManager.Classes
{
    public sealed class InternetSalesBusinessRules
    {
        public static System.Int32 GetIsNotIncludedInSalesCount(int is_PK, DateTime startDateValue, DateTime endDateValue)
        {
            using (InternetSalesDetailsViewBO loBO = new InternetSalesDetailsViewBO())
            {
                loBO.FillByInternetSalesPKAndIs_Not_IncludedInSalesTotals(is_PK, startDateValue, endDateValue);
                return loBO.Count;
            }
        }

        public static System.Decimal GetIsNotIncludedInSalesAmountSum(int is_PK, DateTime startDateValue, DateTime endDateValue)
        {
            using (InternetSalesDetailsViewBO loBO = new InternetSalesDetailsViewBO())
            {
                loBO.FillByInternetSalesPKAndIs_Not_IncludedInSalesTotals(is_PK, startDateValue, endDateValue);
                if (loBO.Count > 0)
                {
                    string loComputeString = string.Format("Sum({0})", InternetSalesDetailsViewBO.InternetSalesDetailsViewBOFieldNames.isd_GrossTotalAmount.ToString());
                    return Convert.ToDecimal(loBO.CurrentDataTable.Compute(loComputeString, ""));
                }
            }
            return 0;
        }
        
        public static System.Int32 GetSoldCount(int is_PK, DateTime startDateValue, DateTime endDateValue)
        {
            using (InternetSalesDetailsViewBO loBO = new InternetSalesDetailsViewBO())
            {
                loBO.FillByInternetSalesPKAndIsIncludedInSalesTotals(is_PK, startDateValue, endDateValue);
                if (loBO.Count > 0)
                    return (loBO.Count);
                else
                    return 0;
            }
        }

        public static System.Int32 GetTrackingCount(int soldCount, DateTime currentDateValue,  DateTime monthDateValue)
        {
            if (soldCount == 0) return 0;

            // Determnine if the month and year are the same for current date and month date
            if ((currentDateValue.Year == monthDateValue.Year) && (currentDateValue.Month == monthDateValue.Month))
            {
                int loDayOfMonth = currentDateValue.Day;
                int loLastDayOfMonth = DateTime.DaysInMonth(monthDateValue.Year, monthDateValue.Month);
                decimal loDivValue = Convert.ToDecimal(soldCount) / Convert.ToDecimal(loDayOfMonth);
                decimal loValue =  loDivValue * Convert.ToDecimal(loLastDayOfMonth);
                return Convert.ToInt32(loValue);
            }           
            else
            {
                return soldCount;
 
            }
        }

        public static System.Int32 GetNewVehiclesSoldCount(int is_PK, DateTime startDateValue, DateTime endDateValue)
        {
            using (InternetSalesDetailsViewBO loBO = new InternetSalesDetailsViewBO())
            {
                loBO.FillByInternetSalesPKAndIsNewOrUsedVehicleAndIsIncludedInSalesTotals(is_PK, startDateValue, endDateValue,true);
                return loBO.Count;
            }
        }

        public static System.Int32 GetUsedVehiclesSoldCount(int is_PK, DateTime startDateValue, DateTime endDateValue)
        {
            using (InternetSalesDetailsViewBO loBO = new InternetSalesDetailsViewBO())
            {
                loBO.FillByInternetSalesPKAndIsNewOrUsedVehicleAndIsIncludedInSalesTotals(is_PK, startDateValue, endDateValue, false);
                return loBO.Count;
            }
        }

        public static System.Decimal GetFrontBackEndAmountSum(int is_PK, DateTime startDateValue, DateTime endDateValue)
        {
            using (InternetSalesDetailsViewBO loBO = new InternetSalesDetailsViewBO())
            {
                loBO.FillByInternetSalesPKAndIsIncludedInSalesTotals(is_PK, startDateValue, endDateValue);
                if (loBO.Count > 0)
                {
                    string loComputeString = string.Format("Sum({0})", InternetSalesDetailsViewBO.InternetSalesDetailsViewBOFieldNames.isd_FrontBackEndAmount.ToString());
                    return Convert.ToDecimal(loBO.CurrentDataTable.Compute(loComputeString, ""));
                }
            }
            return 0;
        }

        public static System.Decimal GetGrossAmountSum(int is_PK, DateTime startDateValue, DateTime endDateValue)
        {
            using (InternetSalesDetailsViewBO loBO = new InternetSalesDetailsViewBO())
            {
                loBO.FillByInternetSalesPKAndIsIncludedInSalesTotals(is_PK, startDateValue, endDateValue);
                if (loBO.Count > 0)
                {
                    string loComputeString = string.Format("Sum({0})", InternetSalesDetailsViewBO.InternetSalesDetailsViewBOFieldNames.isd_GrossTotalAmount.ToString());
                    return Convert.ToDecimal(loBO.CurrentDataTable.Compute(loComputeString, ""));
                }
            }
            return 0;
        }

        public static System.Decimal GetGrossAverageAmount(decimal grossAmountSum, int soldCount)
        {
           if (soldCount == 0) return 0;
           if (grossAmountSum == 0) return 0;
           return (grossAmountSum / soldCount);
        }

        public static System.Decimal GetGrossCommissionAmountSum(int is_PK, DateTime startDateValue, DateTime endDateValue)
        {
            using (InternetSalesDetailsViewBO loBO = new InternetSalesDetailsViewBO())
            {
                loBO.FillByInternetSalesPKAndIsIncludedInSalesTotals(is_PK, startDateValue, endDateValue);
                if (loBO.Count > 0)
                {
                    string loComputeString = string.Format("Sum({0})", InternetSalesDetailsViewBO.InternetSalesDetailsViewBOFieldNames.isd_GrossCommissionAmount.ToString());
                    return Convert.ToDecimal(loBO.CurrentDataTable.Compute(loComputeString, ""));
                }
            }
            return 0;
        }

        public static System.Decimal GetNetCommissionAmountSum(int is_PK, DateTime startDateValue, DateTime endDateValue)
        {
            using (InternetSalesDetailsViewBO loBO = new InternetSalesDetailsViewBO())
            {
                loBO.FillByInternetSalesPKAndIsIncludedInSalesTotals(is_PK, startDateValue, endDateValue);
                if (loBO.Count > 0)
                {
                    string loComputeString = string.Format("Sum({0})", InternetSalesDetailsViewBO.InternetSalesDetailsViewBOFieldNames.isd_NetCommissionAmount.ToString());
                    return Convert.ToDecimal(loBO.CurrentDataTable.Compute(loComputeString, ""));
                }
            }
            return 0;
        }

        public static System.Int32 GetClosingRatio(int soldCount, int leads, int subprimeLeads)
        {
            if (soldCount == 0) return 0;
            if ((leads + subprimeLeads) == 0) return 0;
            decimal loValue = Convert.ToDecimal(soldCount) / Convert.ToDecimal(leads + subprimeLeads);
            return Convert.ToInt32(loValue * 100);
        }

        public static System.Int32 GetClosingRatioVariance(int closingRatio, int closingRatioGoal)
        {
            if (closingRatio == 0) return 0;
            if (closingRatioGoal == 0) return 0;
            return closingRatio - closingRatioGoal;
        }


        public static System.Int32 GetAppointmentsSetRatio(int appointments, int leads, int subprimeLeads)
        {
            if (appointments == 0) return 0;
            if ((leads + subprimeLeads) == 0) return 0;
            decimal loValue = Convert.ToDecimal(appointments) / Convert.ToDecimal(leads + subprimeLeads);
            return Convert.ToInt32(loValue * 100);
        }

        public static System.Int32 GetAppointmentsSetRatioVariance(int appointmentsSetRatio, int appointmentsSetRatioGoal)
        {
            if (appointmentsSetRatio == 0) return 0;
            if (appointmentsSetRatioGoal == 0) return 0;
            return appointmentsSetRatio - appointmentsSetRatioGoal;
        }

        public static System.Int32 GetAppointmentsShowRatio(int appointments, int shows)
        {
            if (shows == 0) return 0;
            if (appointments == 0) return 0;
            decimal loValue = Convert.ToDecimal(shows) / Convert.ToDecimal(appointments);
            return Convert.ToInt32(loValue * 100);
        }

        public static System.Int32 GetAppointmentsShowRatioVariance(int appointmentsShowRatio, int appointmentsShowRatioGoal)
        {
            if (appointmentsShowRatio == 0) return 0;
            if (appointmentsShowRatioGoal == 0) return 0;
            return appointmentsShowRatio - appointmentsShowRatioGoal;
        }

        public static System.Int32 GetAppointmentsSoldRatio(int soldCount, int shows)
        {
            if (soldCount == 0) return 0;
            if (shows == 0) return 0;
            decimal loValue = Convert.ToDecimal(soldCount) / Convert.ToDecimal(shows);
            return Convert.ToInt32(loValue * 100);
        }

        public static System.Int32 GetAppointmentsSoldRatioVariance(int appointmentsSoldRatio, int appointmentsSoldRatioGoal)
        {
            if (appointmentsSoldRatio == 0) return 0;
            if (appointmentsSoldRatioGoal == 0) return 0;
            return appointmentsSoldRatio - appointmentsSoldRatioGoal;
        }

        public static System.Int32 GetLeadsTotalCount(int leads, int subprimeLeads)
        {
            return (leads + subprimeLeads);
        }

    }
}
