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
            public string SourceTimeZone { get; set; }

            [Required]
            public string DestinationTimeRegion { get; set; }
            public DateTime? ConvertedDateTime { get; set; }
        }
    }