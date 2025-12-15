using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace lab3.Models
{
    public class BookingModel
    {
        public string firstname { get; set; }
        public string lastname { get; set; }
        public int totalprice { get; set; }
        public bool depositpaid { get; set; }
        public BookingDates bookingdates { get; set; }
        public string additionalneeds { get; set; }
    }
    public class BookingDates
    {
        public string checkin { get; set; }
        public string checkout { get; set; }
    }
    public class BookingResponse
    {
        public int bookingid { get; set; }
        public BookingModel booking { get; set; }
    }
    public class AuthResponse
    {
        public string token { get; set; }
    }
}
