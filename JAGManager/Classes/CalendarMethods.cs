using System;
using System.Collections.Generic;
using System.Text;

namespace JAGManager.Classes
{
    public sealed class CalendarMethods
    {

    // a date value.  You can just use the native .NET formatting to specify what to show.  For example, if you have a date field and want to show only the short date format....and not rely on the Short Date settings on the OS (a good idea for consistency at times) you can just use the MM/dd/yyyy.
    //MsgBox(String.Format({0:MM/dd/yyyy},DateTime.Now))
    //Anywhere that you use the formatting in SF this way (i.e. Lists, ListView,  and Combos) you can supply the formatting like above.
    //For example, a column in a ListView:
    //{0:MM/dd/yyyy}

        public enum WeekDays { Sunday, Monday, Tuesday, Wednesday, Thursday, Friday, Saturday };
        public enum Months : byte { Jan, Feb, Mar, Apr, May, Jun, Jul, Aug, Sep, Oct, Nov, Dec }; 

        public enum MonthsOfTheYear
        {
            January = 1,
            February = 2,
            March = 3,
            April = 4,
            May = 5,
            June = 6,
            July = 7,
            August = 8,
            September = 9,
            October = 10,
            November = 11,
            December = 12
        }


   //devexpress' contribution to my condundrum ;-)
   //Dim dt As DateTime = DateTime.Today
   //Dim nextMonthLast As DateTime = New DateTime(dt.Year, dt.Month, 1).AddMonths(2).AddDays(-1)
   //Dim prevMonth1st As DateTime = New DateTime(dt.Year, dt.Month, 1).AddMonths(-1)
    public static string Current8DigitDateString
    {
	    get
	    {
            string loDay = DateTime.Today.Day.ToString();
	        loDay = loDay.Length == 1 ? ("0" + loDay) : loDay;
	        string loMonth = DateTime.Today.Month.ToString();
	        loMonth = loMonth.Length == 1 ? ("0" + loMonth) : loMonth;
	        string loYear = DateTime.Today.Year.ToString();
	        return loMonth + loDay + loYear;
        }
    }

   public static DateTime PreviousWeekFirstDay
   {
       get
       {
         //DateTime dt = DateTime.Now.AddDays(-1 * (DateTime.Today.DayOfWeek + 7));
         return (DateTime.Today.AddDays(-1 * ((int)DateTime.Today.DayOfWeek + 7)));
       }
   }

   public static DateTime PreviousWeekLastDay
   {
       get
       {
           return DateTime.Today.AddDays(-1 * ((int)DateTime.Today.DayOfWeek + 1));
       }
   }

   //public static DateTime CurrentWeekFirstDay
   //{
   //    get
   //    {
   //        return Microsoft.VisualBasic.DateAdd(Microsoft.VisualBasic.DateInterval.Day, 1 - Microsoft.VisualBasic.DatePart(Microsoft.VisualBasic.DateInterval.Weekday, Microsoft.VisualBasic.Now(), Microsoft.VisualBasic.vbMonday), Microsoft.VisualBasic.Now());
   //    }
   //}
   

   //Public Shared ReadOnly Property CurrentWeekLastDay() As DateTime
   //   Get
   //      return Microsoft.VisualBasic.DateAdd(Microsoft.VisualBasic.DateInterval.Day, 7 - Microsoft.VisualBasic.DatePart(Microsoft.VisualBasic.DateInterval.Weekday, Microsoft.VisualBasic.Now()), Microsoft.VisualBasic.Now())
   //   End Get
   //End Property

   public static DateTime PreviousMonthFirstDay
   {
       get
       {
           if (DateTime.Today.Month == 1)
           {
               return new DateTime(DateTime.Today.Year - 1, 12, 1);
           }
           else
           {
               return new DateTime(DateTime.Now.Year, DateTime.Now.Month - 1, 1);
           }
       }
   }
  

   public static DateTime PreviousMonthLastDay
   {
       get
       {
           if (DateTime.Today.Month == 1)
           {
               return new DateTime(DateTime.Today.Year - 1, 12, 31);
           }
           else
           {
               return new DateTime(DateTime.Now.Year, DateTime.Now.Month - 1, DateTime.DaysInMonth(DateTime.Now.Year, DateTime.Now.Month - 1));
           }
        }
   }

   public static DateTime CurrentMonthFirstDay
   {
       get
       {
           return new DateTime(DateTime.Now.Year, DateTime.Now.Month, 1);
       }
   }

   public static DateTime CurrentMonthLastDay
   {
       get
       {
           return new DateTime(DateTime.Now.Year, DateTime.Now.Month, DateTime.DaysInMonth(DateTime.Now.Year, DateTime.Now.Month));
       }
   }

   public static DateTime NextMonthFirstDay
   {
       get
       {
           if (DateTime.Today.Month == 12)
           {
               return new DateTime(DateTime.Now.Year + 1, 1, 1);
           }
           else
           {
                return new DateTime(DateTime.Now.Year, DateTime.Now.Month + 1,1);
           }
        }
   }

   public static DateTime NextMonthLastDay
   {
       get
       {

           if (DateTime.Today.Month == 12)
           {
               return new DateTime(DateTime.Now.Year + 1, 1, 31);
           }
           else
           {
               return new DateTime(DateTime.Now.Year, DateTime.Now.Month + 1, DateTime.DaysInMonth(DateTime.Now.Year, DateTime.Now.Month + 1));
           }
       }
   }

   public static DateTime GetFirstDayOfMonth(DateTime dateValue)
    {
        try
        {
            return new DateTime(dateValue.Year , dateValue.Month, 1);
        }
        catch (Exception ex)
        {
            System.Windows.Forms.MessageBox.Show("Calendar.GetFirstDayOfMonth() Error: " + ex.Message);
            throw;
        }
        
    }
   public static DateTime GetLastDayOfMonth(DateTime dateValue)
   {
       try
       {
           return new DateTime(dateValue.Year, dateValue.Month, DateTime.DaysInMonth(dateValue.Year, dateValue.Month));
       }
       catch (Exception ex)
       {
           System.Windows.Forms.MessageBox.Show("Calendar.GetLastDayOfMonth() Error: " + ex.Message);
           throw;
       }

   }

   public static DateTime GetSQLEndOfDay(DateTime dateValue)
   {
       DateTime loValue = dateValue.AddDays(1);
       return new DateTime(loValue.Year, loValue.Month, loValue.Day, 0, 0, 0);
   }
   public static DateTime GetSQLStartOfDay(DateTime dateValue)
   {
       return new DateTime(dateValue.Year, dateValue.Month, dateValue.Day, 0, 0, 0);
   }



   public static DateTime GetPreviousMondayByTuesToMonSpan(DateTime dateValue)
   {
       DayOfWeek loDayOfWeek = dateValue.DayOfWeek;
       DateTime loMonday;
       switch (loDayOfWeek)
       {
           case DayOfWeek.Tuesday:
               loMonday = dateValue.AddDays(-1);
               break;
           case DayOfWeek.Wednesday:
               loMonday = dateValue.AddDays(-2);
               break;
           case DayOfWeek.Thursday:
               loMonday = dateValue.AddDays(-3);
               break;
           case DayOfWeek.Friday:
               loMonday = dateValue.AddDays(-4);
               break;
           case DayOfWeek.Saturday:
               loMonday = dateValue.AddDays(-5);
               break;
           case DayOfWeek.Sunday:
               loMonday = dateValue.AddDays(-6);
               break;
           case DayOfWeek.Monday:
               loMonday = dateValue.AddDays(-7);
               break;

           default:
               throw new ApplicationException("Unexpected Error: Invalid date from Calendar.GetMondayByMonToSunSpan method.");
       }
       return new DateTime(loMonday.Year, loMonday.Month, loMonday.Day, 0, 0, 0);
   }

   public static DateTime GetSundayByMonToSunSpan(DateTime dateValue)
   {
       DayOfWeek loDayOfWeek = dateValue.DayOfWeek;
       DateTime loSunday;
       switch (loDayOfWeek)
       {
           case DayOfWeek.Sunday:
               loSunday = dateValue;
               break;
           case DayOfWeek.Monday:
               loSunday = dateValue.AddDays(+6);
               break;
            case DayOfWeek.Tuesday:
               loSunday = dateValue.AddDays(+5);
               break;
           case DayOfWeek.Wednesday:
               loSunday = dateValue.AddDays(+4);
               break;
           case DayOfWeek.Thursday:
               loSunday = dateValue.AddDays(+3);
               break;
           case DayOfWeek.Friday:
               loSunday = dateValue.AddDays(+2);
               break;
           case DayOfWeek.Saturday:
               loSunday = dateValue.AddDays(+1);
               break;
           default:
               throw new ApplicationException("Unexpected Error: Invalid date from Calendar.GetSundayByMonToSunSpan method.");
         }
       return new DateTime(loSunday.Year, loSunday.Month, loSunday.Day, 0, 0, 0);
   }

   public static DateTime GetSundayBySunToSatSpan(DateTime dateValue)
   {
       DayOfWeek loDayOfWeek = dateValue.DayOfWeek;
       DateTime loSunday;
       switch (loDayOfWeek)
       {
           case DayOfWeek.Sunday:
               loSunday = dateValue;
               break;
           case DayOfWeek.Monday:
               loSunday = dateValue.AddDays(-1);
               break;
           case DayOfWeek.Tuesday:
               loSunday = dateValue.AddDays(-2);
               break;
           case DayOfWeek.Wednesday:
               loSunday = dateValue.AddDays(-3);
               break;
           case DayOfWeek.Thursday:
               loSunday = dateValue.AddDays(-4);
               break;
           case DayOfWeek.Friday:
               loSunday = dateValue.AddDays(-5);
               break;
           case DayOfWeek.Saturday:
               loSunday = dateValue.AddDays(-6);
               break;
           default:
               throw new ApplicationException("Unexpected Error: Invalid date from Calendar.GetSunday method.");
       }
       return new DateTime(loSunday.Year, loSunday.Month, loSunday.Day, 0, 0, 0);
   }

   public static DateTime GetTimeEventEditingCutoffDateTimeByMonToSunSpan(DateTime timeEvent, int timeEditCutOffDayOfWeek, DateTime timeEditCutOffTimeOfDay)
   {
       DateTime loNextMonday = GetNextMondayByMonToSunSpan(timeEvent);

       DateTime loEditingCutOffDateTime;

       switch (timeEditCutOffDayOfWeek)
       {
            case 0: // Sunday
               loEditingCutOffDateTime = loNextMonday.AddDays(+6);
               break;
            
            case 1: // Monday
               loEditingCutOffDateTime = loNextMonday;
               break;

            case 2: // Tuesday
               loEditingCutOffDateTime = loNextMonday.AddDays(+1);
               break;

            case 3: // Wednesday
               loEditingCutOffDateTime = loNextMonday.AddDays(+2);
               break;

            case 4: // Thursday
               loEditingCutOffDateTime = loNextMonday.AddDays(+3);
               break;

            case 5: // Friday
               loEditingCutOffDateTime = loNextMonday.AddDays(+4);
               break;

            case 6: // Saturday
               loEditingCutOffDateTime = loNextMonday.AddDays(+5);
               break;

           default:
               throw new ApplicationException("Unexpected Error: Invalid date from Calendar.GetTimeEventEditingCutoffDateTimeByMonToSunSpan method.");

       }
            
       return new DateTime(loEditingCutOffDateTime.Year, loEditingCutOffDateTime.Month, loEditingCutOffDateTime.Day, timeEditCutOffTimeOfDay.Hour, timeEditCutOffTimeOfDay.Minute, timeEditCutOffTimeOfDay.Second);
   }

   public static DateTime GetNextMondayByMonToSunSpan(DateTime dateValue)
   {
       DayOfWeek loDayOfWeek = dateValue.DayOfWeek;
       DateTime loMonday;
       switch (loDayOfWeek)
       {
           case DayOfWeek.Monday:
               loMonday = dateValue.AddDays(+7);
               break;
           case DayOfWeek.Tuesday:
               loMonday = dateValue.AddDays(+6);
               break;
           case DayOfWeek.Wednesday:
               loMonday = dateValue.AddDays(+5);
               break;
           case DayOfWeek.Thursday:
               loMonday = dateValue.AddDays(+4);
               break;
           case DayOfWeek.Friday:
               loMonday = dateValue.AddDays(+3);
               break;
           case DayOfWeek.Saturday:
               loMonday = dateValue.AddDays(+2);
               break;
           case DayOfWeek.Sunday:
               loMonday = dateValue.AddDays(+1);
               break;

           default:
               throw new ApplicationException("Unexpected Error: Invalid date from Calendar.GetMondayByMonToSunSpan method.");
       }
       return new DateTime(loMonday.Year, loMonday.Month, loMonday.Day, 0, 0, 0);
   }


   //public static DateTime GetMondayOfPreviousWeekByMonToSunSpan(DateTime dateValue)
   //{
   //    return CalendarMethods.GetMondayByMonToSunSpan(dateValue.AddDays(-7));
   //}


   public static DateTime GetSundayOfPreviousWeekByMonToSunSpan(DateTime dateValue)
   {
       return CalendarMethods.GetSundayByMonToSunSpan(dateValue.AddDays(-7));
   }

  
   public static int GetMinutesFromMidnight(DateTime dateValue, int offsetMinutes)
   {
       int loMinutes = dateValue.Hour * 60;
       loMinutes += dateValue.Minute;
       loMinutes += offsetMinutes;
       return loMinutes;
   }

   public static int GetDifferenceInHours(DateTime startDate, DateTime endDate)
   {
        TimeSpan span = endDate.Subtract(startDate);
       //Console.WriteLine("Time Difference (seconds): " + span.Seconds); 
       //Console.WriteLine("Time Difference (minutes): " + span.Minutes); 
       //Console.WriteLine("Time Difference (hours): " + span.Hours); 
       //Console.WriteLine("Time Difference (days): " + span.Days);
        return Convert.ToInt32(span.TotalHours);
   }

   public static DateTime GetTimeByMinutesFromMidnight(int minutesFromMidnight)
   {
       int loHours = Math.Abs(minutesFromMidnight / 60);
       int loMinutes = minutesFromMidnight - (loHours * 60);
       return new DateTime(1800, 1, 1, loHours, loMinutes, 0);
   }

   public static DateTime GetTimeRoundedUpToNextQuarterHour(DateTime dateValue)
   {
       int loTimeInHour = dateValue.Hour;
       int loTimeInMinute = dateValue.Minute;
       //int loTimeInSecound = dateValue.Second;
       int loTimeInYear = dateValue.Year;
       int loTimeInMonth = dateValue.Month;
       int loTimeInDay = dateValue.Day;
       if (loTimeInMinute == 0 )
       {
           return new DateTime(loTimeInYear, loTimeInMonth, loTimeInDay, loTimeInHour, 0, 0);
       }
       else if (loTimeInMinute < 16)
       {
            return new DateTime(loTimeInYear, loTimeInMonth, loTimeInDay, loTimeInHour, 15, 0);
       }
       else if (loTimeInMinute < 31)
       {
           return new DateTime(loTimeInYear, loTimeInMonth, loTimeInDay, loTimeInHour, 30, 0);
       }
       else if (loTimeInMinute < 46)
       {
           return new DateTime(loTimeInYear, loTimeInMonth, loTimeInDay, loTimeInHour, 45, 0);
       }
       else if (loTimeInMinute > 45)
       {
           // Determine if the current hour is 23 then actual next hour is the next day
           if (loTimeInHour == 23)
           {
               // Add a day to value get the next day info
               dateValue = dateValue.AddDays(1);
               return new DateTime(dateValue.Year, dateValue.Month, dateValue.Day, 0, 0, 0);
           }
           else
           {
               return new DateTime(loTimeInYear, loTimeInMonth, loTimeInDay, loTimeInHour + 1, 0, 0);
           }
       }

       throw new ApplicationException("Unexpected Error in Calender.GetTimeRoundedUpToNextQuarterHour() function.");
   }

   private static int GetNearestMinute(int timeMinutes, int timeSecounds)
   {
       if (timeSecounds > 29)
       {
           return timeMinutes + 1;
       }
       return timeMinutes;
   }
  

   public static DateTime GetTimeRoundedBackToNearestQuarterHour(DateTime dateValue)
   {
       int loTimeInHour = dateValue.Hour;
       int loTimeInMinute = dateValue.Minute;
       int loTimeInYear = dateValue.Year;
       int loTimeInMonth = dateValue.Month;
       int loTimeInDay = dateValue.Day;
       
       if (loTimeInMinute < 15)
       {
           return new DateTime(loTimeInYear, loTimeInMonth, loTimeInDay, loTimeInHour, 0, 0);
       }
       else if (loTimeInMinute < 30 )
       {
           return new DateTime(loTimeInYear, loTimeInMonth, loTimeInDay, loTimeInHour, 15, 0);
       }
       else if (loTimeInMinute < 45)
       {
           return new DateTime(loTimeInYear, loTimeInMonth, loTimeInDay, loTimeInHour, 30, 0);
       }
       else if (loTimeInMinute > 44)
       {
           return new DateTime(loTimeInYear, loTimeInMonth, loTimeInDay, loTimeInHour, 45, 0);
       }

       throw new ApplicationException("Unexpected Error in Calender.GetTimeRoundedBackToNearestQuarterHour() function.");
   }

   //Public Shared ReadOnly Property PreviousYearFirstDay() As DateTime
   //   Get
   //      return New DateTime(DateTime.Now.Year - 1, 1, 1)
   //   End Get
   //End Property

   //Public Shared ReadOnly Property PreviousYearLastDay() As DateTime
   //   Get
   //      return New DateTime(DateTime.Now.Year - 1, 12, DateTime.DaysInMonth(DateTime.Now.Year - 1, 12))
   //   End Get
   //End Property

   //Public Shared ReadOnly Property CurrentYearFirstDay() As DateTime
   //   Get
   //      return New DateTime(DateTime.Now.Year, 1, 1)
   //   End Get
   //End Property

   //Public Shared ReadOnly Property CurrentYearLastDay() As DateTime
   //   Get
   //      return New DateTime(DateTime.Now.Year, 12, DateTime.DaysInMonth(DateTime.Now.Year, 12))
   //   End Get
   //End Property

   //Public Shared ReadOnly Property NextYearFirstDay() As DateTime
   //   Get
   //      return New DateTime(DateTime.Now.Year + 1, 1, 1)
   //   End Get
   //End Property

   //Public Shared ReadOnly Property NextYearLastDay() As DateTime
   //   Get
   //      return New DateTime(DateTime.Now.Year + 1, 12, DateTime.DaysInMonth(DateTime.Now.Year + 1, 12))
   //   End Get
   //End Property



       //public static bool IsDateThisWeekOrLaterByMonToSunSpan(DateTime dateValue, DateTime todayDate)
       //{
       //    DateTime loThisWeekMondayDate = CalendarMethods.GetMondayByMonToSunSpan(todayDate); //DateTime.Now);
       //    //DateTime loThisPastSunday = loThisWeekMondayDate.AddDays(-1);

       //    // Determine if date is before monday date
       //    if (dateValue < loThisWeekMondayDate)
       //    {
       //        return false;
       //    }
       //    return true;
       //}

       //public static bool IsDateSundayOrMondayDayOfWeek(DateTime dateValue)
       //{
       //    // Return true if day of week is Sunday or Monday
       //    if (dateValue.DayOfWeek == DayOfWeek.Sunday || dateValue.DayOfWeek == DayOfWeek.Monday)
       //    {
       //         return true;
       //    }
       //    return false;
       //}

       //public static bool IsDateSundayThruWednesdayDayOfWeek(DateTime dateValue)
       //{
       //    // Return true if day of week is Sunday or Monday
       //    if (dateValue.DayOfWeek == DayOfWeek.Sunday || 
       //         dateValue.DayOfWeek == DayOfWeek.Monday ||
       //         dateValue.DayOfWeek == DayOfWeek.Tuesday ||
       //         dateValue.DayOfWeek == DayOfWeek.Wednesday )
       //    {
       //        return true;
       //    }
       //    return false;
       //}

       //public static bool IsDateLastWeekByMonToSunSpan(DateTime dateValue, DateTime todayDate)
       //{
       //    DateTime loPreviousMonday = CalendarMethods.GetMondayOfPreviousWeekByMonToSunSpan(todayDate);
       //    DateTime loPreviousSunday = loPreviousMonday.AddDays(-1);
           
       //    // return true if date is after previous Sunday
       //    if (dateValue > loPreviousSunday)
       //    {
       //        return true;
       //    }
       //    return false;
       //}

       //public static bool IsDateThePreviousMondayByTuesToMonSpan(DateTime dateValue)
       //{ 
       //     DayOfWeek loDayOfWeek = dateValue.DayOfWeek;
       //     if (dateValue.DayOfWeek == DayOfWeek.Monday)
       //     {
       //         DateTime loMonday = GetPreviousMondayByTuesToMonSpan(DateTime.Now);
       //         return (dateValue == loMonday);
       //     }
       //     else
       //     {
       //         return false;
       //     }
       //}

       //public static DateTime GetMondayWithinThurToWedSpan(DateTime dateValue)
       //{
       //    DayOfWeek loDayOfWeek = dateValue.DayOfWeek;
       //    DateTime loMonday;
       //    switch (loDayOfWeek)
       //    {
       //        case DayOfWeek.Tuesday:
       //            loMonday = dateValue.AddDays(-1);
       //            break;
       //        case DayOfWeek.Wednesday:
       //            loMonday = dateValue.AddDays(-2);
       //            break;
       //        case DayOfWeek.Thursday:
       //            loMonday = dateValue.AddDays(4);
       //            break;
       //        case DayOfWeek.Friday:
       //            loMonday = dateValue.AddDays(3);
       //            break;
       //        case DayOfWeek.Saturday:
       //            loMonday = dateValue.AddDays(2);
       //            break;
       //        case DayOfWeek.Sunday:
       //            loMonday = dateValue.AddDays(1);
       //            break;
       //        case DayOfWeek.Monday:
       //            loMonday = dateValue;
       //            break;

       //        default:
       //            throw new ApplicationException("Unexpected Error: Invalid date from Calendar.GetMondayByMonToSunSpan method.");
       //    }
       //    return new DateTime(loMonday.Year, loMonday.Month, loMonday.Day, 0, 0, 0);
       //}


       //public static DateTime GetMonday(DateTime dateValue)
       //{
       //    DayOfWeek loDayOfWeek = dateValue.DayOfWeek;
       //    DateTime loMonday;

       //    switch (loDayOfWeek)
       //    {
       //        case DayOfWeek.Monday:
       //            loMonday = dateValue;
       //            break;
       //        case DayOfWeek.Tuesday:
       //            loMonday = dateValue.AddDays(6);
       //            break;
       //        case DayOfWeek.Wednesday:
       //            loMonday = dateValue.AddDays(5);
       //            break;
       //        case DayOfWeek.Thursday:
       //            loMonday = dateValue.AddDays(4);
       //            break;
       //        case DayOfWeek.Friday:
       //            loMonday = dateValue.AddDays(3);
       //            break;
       //        case DayOfWeek.Saturday:
       //            loMonday = dateValue.AddDays(2);
       //            break;
       //        case DayOfWeek.Sunday:
       //            loMonday = dateValue.AddDays(1);
       //            break;


       //        default:
       //            throw new ApplicationException("Unexpected Error: Invalid date from Calendar.GetMonday method.");
       //    }
       //    return new DateTime(loMonday.Year, loMonday.Month, loMonday.Day, 0, 0, 0);
       //}

       //public static DateTime GetMondayBeforeOrAfterTuesNoon(DateTime dateValue)
       //{
       //    DayOfWeek loDayOfWeek = dateValue.DayOfWeek;
       //    DateTime loMonday;
       //    DateTime loDateValueAtNoon = new DateTime(dateValue.Year, dateValue.Month, dateValue.Day, 12 , 0, 0); ;
          
       //    switch (loDayOfWeek)
       //    {
       //        case DayOfWeek.Tuesday:

       //             if (dateValue > loDateValueAtNoon)
       //                 loMonday = dateValue.AddDays(6);
       //             else
       //                 loMonday = dateValue.AddDays(-1);

       //            break;
       //        case DayOfWeek.Wednesday:
       //            loMonday = dateValue.AddDays(5);
       //            break;
       //        case DayOfWeek.Thursday:
       //            loMonday = dateValue.AddDays(4);
       //            break;
       //        case DayOfWeek.Friday:
       //            loMonday = dateValue.AddDays(3);
       //            break;
       //        case DayOfWeek.Saturday:
       //            loMonday = dateValue.AddDays(2);
       //            break;
       //        case DayOfWeek.Sunday:
       //            loMonday = dateValue.AddDays(1);
       //            break;
       //        case DayOfWeek.Monday:
       //            loMonday = dateValue;
       //            break;

       //        default:
       //            throw new ApplicationException("Unexpected Error: Invalid date from Calendar.GetMondayByMonToSunSpan method.");
       //    }
       //    return new DateTime(loMonday.Year, loMonday.Month, loMonday.Day, 0, 0, 0);
       //}

       //public static bool IsDateMondayWithinThurToWedSpan(DateTime dateValue)
       //{
       //    DayOfWeek loDayOfWeek = dateValue.DayOfWeek;
       //    if (dateValue.DayOfWeek == DayOfWeek.Monday)
       //    {
       //        DateTime loMonday = GetMondayWithinThurToWedSpan(DateTime.Now);
       //        return (dateValue == loMonday);
       //    }
       //    else
       //    {
       //        return false;
       //    }
       //}

       public static bool IsDateTheCurrentSundayWithinMonToTuesSpan(DateTime dateValue)
       {
           DayOfWeek loDayOfWeek = dateValue.DayOfWeek;
           if (dateValue.DayOfWeek == DayOfWeek.Sunday)
           {
               DateTime loSunday = GetSundayDateWithinMonToTuesSpan(DateTime.Now);
               return (dateValue == loSunday);
           }
           else
           {
               return false;
           }
       }

       public static bool IsDateTheCurrentSundayWithinMonToWedSpan(DateTime dateValue)
       {
           DayOfWeek loDayOfWeek = dateValue.DayOfWeek;
           if (dateValue.DayOfWeek == DayOfWeek.Sunday)
           {
               DateTime loSunday = GetSundayDateWithinMonToWedSpan(DateTime.Now);
               return (dateValue == loSunday);
           }
           else
           {
               return false;
           }
       }

       public static DateTime GetSundayDateWithinMonToTuesSpan(DateTime dateValue)
       {
           DayOfWeek loDayOfWeek = dateValue.DayOfWeek;
           DateTime loSunday;
           switch (loDayOfWeek)
           {
               case DayOfWeek.Monday:
                   loSunday = dateValue.AddDays(-1);;
                   break;
               case DayOfWeek.Tuesday:
                   loSunday = dateValue.AddDays(-2);
                   break;
               case DayOfWeek.Wednesday:
                   loSunday = dateValue.AddDays(4);
                   break;
               case DayOfWeek.Thursday:
                   loSunday = dateValue.AddDays(3);
                   break;
               case DayOfWeek.Friday:
                   loSunday = dateValue.AddDays(2);
                   break;
               case DayOfWeek.Saturday:
                   loSunday = dateValue.AddDays(1);
                   break;
               case DayOfWeek.Sunday:
                   loSunday = dateValue;
                   break;


               default:
                   throw new ApplicationException("Unexpected Error: Invalid date from Calendar.GetSundayByMonToSunSpan method.");
           }
           return new DateTime(loSunday.Year, loSunday.Month, loSunday.Day, 0, 0, 0);
       }
       
        public static DateTime GetSundayDateWithinMonToWedSpan(DateTime dateValue)
       {
           DayOfWeek loDayOfWeek = dateValue.DayOfWeek;
           DateTime loSunday;
           switch (loDayOfWeek)
           {
               case DayOfWeek.Monday:
                   loSunday = dateValue.AddDays(-1); ;
                   break;
               case DayOfWeek.Tuesday:
                   loSunday = dateValue.AddDays(-2);
                   break;
               case DayOfWeek.Wednesday:
                   loSunday = dateValue.AddDays(-3);
                   break;
               case DayOfWeek.Thursday:
                   loSunday = dateValue.AddDays(3);
                   break;
               case DayOfWeek.Friday:
                   loSunday = dateValue.AddDays(2);
                   break;
               case DayOfWeek.Saturday:
                   loSunday = dateValue.AddDays(1);
                   break;
               case DayOfWeek.Sunday:
                   loSunday = dateValue;
                   break;


               default:
                   throw new ApplicationException("Unexpected Error: Invalid date from Calendar.GetSundayByMonToSunSpan method.");
           }
           return new DateTime(loSunday.Year, loSunday.Month, loSunday.Day, 0, 0, 0);
       }

       public static DateTime GetSunday(DateTime dateValue)
       {
           DayOfWeek loDayOfWeek = dateValue.DayOfWeek;
           DateTime loSunday;

           switch (loDayOfWeek)
           {
               case DayOfWeek.Sunday:
                  loSunday = dateValue;
                  //loSunday = dateValue.AddDays(1);
                   break;
               case DayOfWeek.Monday:
                   loSunday = dateValue.AddDays(6);
                   //loSunday = dateValue;
                   break;
               case DayOfWeek.Tuesday:
                   loSunday = dateValue.AddDays(5);
                   break;
               case DayOfWeek.Wednesday:
                   loSunday = dateValue.AddDays(4);
                   break;
               case DayOfWeek.Thursday:
                   loSunday = dateValue.AddDays(3);
                   break;
               case DayOfWeek.Friday:
                   loSunday = dateValue.AddDays(2);
                   break;
               case DayOfWeek.Saturday:
                   loSunday = dateValue.AddDays(1);
                   break;
 


               default:
                   throw new ApplicationException("Unexpected Error: Invalid date from Calendar.GetMonday method.");
           }
           return new DateTime(loSunday.Year, loSunday.Month, loSunday.Day, 0, 0, 0);
       }


       //public static DateTime GetFirstDayOfWorkWeek(DateTime dateValue)
       //{
       //    return GetMondayByMonToSunSpan(dateValue);
       //}

       //public static DateTime GetMondayByMonToSunSpan(DateTime dateValue)
       //{
       //    DayOfWeek loDayOfWeek = dateValue.DayOfWeek;
       //    DateTime loMonday;
       //    switch (loDayOfWeek)
       //    {
       //        case DayOfWeek.Monday:
       //            loMonday = dateValue;
       //            break;
       //        case DayOfWeek.Tuesday:
       //            loMonday = dateValue.AddDays(-1);
       //            break;
       //        case DayOfWeek.Wednesday:
       //            loMonday = dateValue.AddDays(-2);
       //            break;
       //        case DayOfWeek.Thursday:
       //            loMonday = dateValue.AddDays(-3);
       //            break;
       //        case DayOfWeek.Friday:
       //            loMonday = dateValue.AddDays(-4);
       //            break;
       //        case DayOfWeek.Saturday:
       //            loMonday = dateValue.AddDays(-5);
       //            break;
       //        case DayOfWeek.Sunday:
       //            loMonday = dateValue.AddDays(-6);
       //            break;

       //        default:
       //            throw new ApplicationException("Unexpected Error: Invalid date from Calendar.GetMondayByMonToSunSpan method.");
       //    }
       //    return new DateTime(loMonday.Year, loMonday.Month, loMonday.Day, 0, 0, 0);
       //}

    }
}
