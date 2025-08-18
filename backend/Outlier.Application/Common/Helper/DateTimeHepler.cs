namespace Outlier.Application.Common.Helper;

public static class DateTimeHelper
{
    public static DateTime ConvertWithTimeZone(DateTime dateTime)
    {
         TimeZoneInfo timeZone = TimeZoneInfo.FindSystemTimeZoneById("SE Asia Standard Time");

         return TimeZoneInfo.ConvertTimeFromUtc(dateTime, timeZone);
    }
}