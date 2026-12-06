using System;
using System.Linq;

namespace FlyingTime.Services
{ // this will provide the service section of the code by using the source option by ID. 
    public class FlyingTimeService
    {
        public DateTime ConvertTime(
            DateTime selectedDateTime,
            string sourceZone
            )
        {
            TimeZoneInfo source =
                TimeZoneInfo.FindSystemTimeZoneById(sourceZone);

// this will select if it was invalid or ambiguous. making the user try again on entering the prompt. 
            if (source.IsInvalidTime(selectedDateTime))
            {
                throw new ArgumentException(
                    "The selected time does not exist in this timezone. Please try again!");
            }

            if (source.IsAmbiguousTime(selectedDateTime))
            {
                throw new ArgumentException(
                    "The selected time occurs twice because of daylight saving time. Please select another time.");
            }
// this will convert it to the UTC time instead of GMT OR EST time. 
            DateTime utcTime =
                TimeZoneInfo.ConvertTimeToUtc(
                    DateTime.SpecifyKind(
                        selectedDateTime,
                        DateTimeKind.Unspecified),
                    source
                );

            return utcTime;
            
        }
// this will return as an array instead of a list. 
        public TimeZoneInfo[] GetTimeZones()
        {
            return TimeZoneInfo.GetSystemTimeZones().ToArray();
        }
    }
}
