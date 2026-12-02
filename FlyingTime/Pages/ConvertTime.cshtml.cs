using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using FlyingTime.Models;
using FlyingTime.Services;
using System;
using System.Collections.Generic;
using System.Linq;

namespace FlyingTime.Pages
{
    public class FlyingTimeModel : PageModel
    {
        public readonly FlyingTimeService _flyingTimeService;

        public FlyingTimeModel(FlyingTimeService flyingTimeService)
        {
            _flyingTimeService = flyingTimeService;
        }

        [BindProperty]
        public FlyingTimeConvert Conversion { get; set; } = new();

        public List<TimeZoneInfo> TimeZones { get; set; } = new();

        public string? ErrorMessage { get; set; }

        
        public void OnGet()
        {
            LoadTimeZones();
            Conversion.SelectedDate = DateTime.Today;
        }

        
        public void OnPost()
        {
            LoadTimeZones();

            if (!ModelState.IsValid)
            {
                return;
            }

            try
            {
                DateTime selectedDateTime =
                    Conversion.SelectedDate.Date.Add(
                        Conversion.SelectedTime
                    );

                Conversion.ConvertedDateTime =
                    _flyingTimeService.ConvertTime(
                        selectedDateTime,
                        Conversion.SourceTimeZone,
                        Conversion.DestinationTimeZone
                    );
            }
            catch (Exception ex)
            {
                ErrorMessage = ex.Message;
            }
        }

        
        public void LoadTimeZones()
        {
            TimeZones = _flyingTimeService
                .GetTimeZones()
                .ToList();
        }
    }
}
