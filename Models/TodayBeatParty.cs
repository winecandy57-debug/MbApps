using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SalesSmartApp.Models
{
    public class TodayBeatParty
    {
        public string? PartyCd { get; set; }
        public string? PartyName { get; set; }
        public string? Location { get; set; }
        public string? Latitude { get; set; }
        public string? Longitude { get; set; }
        public decimal? Outstanding { get; set; }
    }
}
