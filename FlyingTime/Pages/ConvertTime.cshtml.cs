using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using FlyingTime.Models;
using FlyingTime.Services;
using System;
using System.Collections.Generic;
using System.Linq;

namespace FlyingTime.Pages
{ // this namespace provides and displays the page itself. 
    public class FlyingTimeModel : PageModel
    { // this will provide the readonly option from the FlyingTimeService section of this folder. 
        public readonly FlyingTimeService _flyingTimeService;
// this will reference the file once again. 
        public FlyingTimeModel(FlyingTimeService flyingTimeService)
        {
            _flyingTimeService = flyingTimeService;
        }
// this section focuses on the conversion, TimeZone, and ErrorMessage IDs to be stored in the webpage. 
        [BindProperty]
        public FlyingTimeConvert Conversion { get; set; } = new();

        public List<TimeZoneInfo> TimeZones { get; set; } = new();

        public string? ErrorMessage { get; set; }

        // this will run during the first part of the page and it will fill up the form 
        // and using today's date as the start point.
        public void OnGet()
        {
            LoadTimeZones();
            Conversion.SelectedDate = DateTime.Today;
        }

        // using the submitted timezone peference, it will fill out the info 
        // and then will get the details by using the if, try and catch methods
        // to select the info and finish the prompt. 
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
            catch (Exception ex) // catches any errors that may come up. 
            {
                ErrorMessage = ex.Message;
            }
        }

        
        public void LoadTimeZones() // this will load up the section to be listed. 
        {
            TimeZones = _flyingTimeService
                .GetTimeZones()
                .ToList();
        }
    }
}
