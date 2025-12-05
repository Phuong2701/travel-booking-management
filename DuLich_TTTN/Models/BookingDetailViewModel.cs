using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace DuLich_TTTN.Models
{
    public class BookingDetailViewModel
    {
        public TourBooking booking { get; set; }
        public DatTourModel tour { get; set; }
    }
}