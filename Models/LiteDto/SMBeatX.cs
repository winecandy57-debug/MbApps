using System;
using System.ComponentModel.DataAnnotations;

namespace SalesSmartApp.Models.LiteDto
{
    public class SMBeatX
    {
        public string CommonCd { get; set; }

        public string SmCode { get; set; }

        public string SuperCode { get; set; }

        public string LicenceNo { get; set; }

        public string PartyName { get; set; }

        public string BeatDay { get; set; }

        public DateOnly? BeatDate { get; set; }

        public DateOnly? LastPur { get; set; }

        public string Principal { get; set; }
        public string? PtyLati { get; set; }
        public string? PtyLongi { get; set; }
        public string? Location { get; set; }
    }

}