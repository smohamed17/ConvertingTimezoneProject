using Microsoft.AspNetCore.Mvc.RazorPages;
using FlyingTime.Models;
using FlyingTime.Services;
using Microsoft.Data.Sqlite;

namespace FlyingTime.pages
{
    
    public class IndexModel : PageModel
    {
        public readonly FlyingTimeService _flyingTimeService;

        public IndexModel(FlyingTimeService flyingTimeService)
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
                DateTime
            }

        }


    }

}