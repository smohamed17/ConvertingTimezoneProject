using Microsoft.AspNetCore.Mvc.RazorPages;
using FlyingTime.Models;
using FlyingTime.Services;
using Microsoft.Data.Sqlite;

namespace FlyingTime.pages
{
    
    public class FlyingTimeModel : PageModel
    {
        public readonly FlyingTimeService _flyingTimeService;

        public FlyingTimeModel(FlyingTimeService flyingTimeService)
        {
            _flyingTimeService = flyingTimeService;
        }

        [BindProperty]

        public FlyingTimeConvert Conversion { get; set; }

        public list<TimeZoneInfo> TimeZones { get; set; }

        public string? ErrorMessage { get; set; }

        public void OnGet()
        {
            LoadingTimeZone();

            if (!ModelState.IsValid)
                return;
            
            else if {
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

        public void LoadTimeZone()
        {
            TimeZones = _flyingTimeService 
            .GetTimeZones()
            .ToList();
        }


    }

}