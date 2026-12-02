using System;
using System.ComponentModel.DataAnnotations;

namespace FlyingTime.Models
{
    public class FlyingTimeConvert
    {
        [Required]
        [DataType(DataType.Date)]
        public DateTime SelectedDate { get; set; }

        [Required]
        public TimeSpan SelectedTime { get; set; }

        [Required]
        public string SourceTimeZone { get; set; } = string.Empty;

        [Required]
        public string DestinationTimeZone { get; set; } = string.Empty;

        public DateTime? ConvertedDateTime { get; set; }
    }
}
