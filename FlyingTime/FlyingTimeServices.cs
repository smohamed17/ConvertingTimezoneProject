using System;

namespace FlyingTime.Services;
{
    public class FlyingTimeService
    {
        public DateTime ConvertTime(
            DateTime selectedDateTime,
            string sourceZone,
            string destinationZone,
            {
                TimeZoneInfo source = 
                    TimeZoneInfo.FindSystemTimeZoneById(sourceZone);
                TimeZoneInfo destination = 
                    TimeZoneInfo.FindSystemTimeZoneById(destinationZone);

                if (source.IsInvalidTime(selectedDateTime))
                    {
                    throw new ArgumentException("The selected timezone doesn't exist, please try again!");

                    }
        else
        {
            DateTime utcTime = 
                TimeZoneInfo.ConvertTimeToUtc(
                    DateTime.SpecifyKind(
                        selectedDateTime,
                        DateTimeKind.Unspecified),
                        source
                    );
                    return TimeZoneInfo.ConvertTimeToUtc(
                        utcTime, destination
                );
        }

        public TimeZoneInfo[] GetTimeZone()
            {
                return TimeZoneInfo.GetSystemTimeZones().ToArray();
            }
    }
        )
    }
}