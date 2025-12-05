using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.Mvc;
using System.Web.Security;
using DuLich_TTTN.App_Start;
using DuLich_TTTN.Models;

namespace DuLich_TTTN.Areas.Admin.Controllers
{
    public class HomeAdminController : Controller
    {
       
        public ActionResult Index()
        {

            return View();
            
        }
        [Authentication_check]
        public ActionResult BookingStatistics()
        {
            using (DuLichTTTNEntities db = new DuLichTTTNEntities()) {
                // Grouping bookings by their status
                var bookingStats = db.TourBookings
                                     .GroupBy(b => b.status)
                                     .Select(g => new {
                                         Status = g.Key,
                                         Count = g.Count()
                                     }).ToList();

                // Prepare data for chart
                var labels = bookingStats.Select(s => s.Status).ToList();
                var data = bookingStats.Select(s => s.Count).ToList();

                // Pass the data to the view using ViewBag
                ViewBag.Labels = labels;
                ViewBag.Data = data;
            }

            return View();
        }




    }
}