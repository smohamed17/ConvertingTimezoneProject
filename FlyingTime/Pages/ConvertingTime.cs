using System;
using System.ComponentModel.DataAnnotations;

namespace FlyingTime.Models
{ // this focuses on the models that will be presented on the webpage itself. 
    public class FlyingTimeConvert
    {
        [Required]
        [DataType(DataType.Date)]
        public DateTime SelectedDate { get; set; }

        [Required]
        public TimeSpan SelectedTime { get; set; }

        [Required]
        public string SourceTimeZone { get; set; } = string.Empty;

        public DateTime? ConvertedDateTime { get; set; }
    }
}
