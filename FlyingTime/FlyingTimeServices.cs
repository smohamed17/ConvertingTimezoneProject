using System;
using System.Linq;

namespace FlyingTime.Services
{
    public class FlyingTimeService
    {
        public DateTime ConvertTime(
            DateTime selectedDateTime,
            string sourceZone,
            string destinationZone)
        {
            TimeZoneInfo source =
                TimeZoneInfo.FindSystemTimeZoneById(sourceZone);

            TimeZoneInfo destination =
                TimeZoneInfo.FindSystemTimeZoneById(destinationZone);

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

            DateTime utcTime =
                TimeZoneInfo.ConvertTimeToUtc(
                    DateTime.SpecifyKind(
                        selectedDateTime,
                        DateTimeKind.Unspecified),
                    source
                );

            return TimeZoneInfo.ConvertTime(
                utcTime,
                destination
            );
        }

        public TimeZoneInfo[] GetTimeZones()
        {
            return TimeZoneInfo.GetSystemTimeZones().ToArray();
        }
    }
}
