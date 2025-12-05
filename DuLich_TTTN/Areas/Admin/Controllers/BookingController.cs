using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.Mvc;
using DuLich_TTTN.Models;
using System.Net.Mail;
using Common;

namespace DuLich_TTTN.Areas.Admin.Controllers

{
    public class BookingController : Controller
    {
        public ActionResult DanhSachDatTour()
        {
            mapBooking map = new mapBooking();
            return View(map.DanhSach());
        }
        public ActionResult ThemMoi()
        {
            return View();
        }
        [HttpPost]
        public ActionResult ThemMoi(TourBooking model)
        {
            mapBooking map = new mapBooking();
            if (map.ThemMoi(model) == true) {
                return RedirectToAction("DanhSachDatTour");
            }
            return View(model);
        }
        public ActionResult CapNhat(int id)
        {
            mapBooking map = new mapBooking();
            var update = map.ChiTiet(id);
            return View(update);
        }
        [HttpPost]
        public ActionResult CapNhat(TourBooking model)
        {
            mapBooking map = new mapBooking();
            if (map.CapNhat(model) == true) {
                return RedirectToAction("DanhSachDatTour");
            }
            return View(model);
        }
        [HttpGet]
        public ActionResult Xoa(int id)
        {
            mapBooking map = new mapBooking();
            map.Xoa(id);
            return RedirectToAction("DanhSachDatTour");
        }
        public ActionResult UpdateBookingStatus(int id)
        {
            DuLichTTTNEntities db = new DuLichTTTNEntities();
            var update = db.TourBookings.Find(id);
            return View(update);
        }
        [HttpPost]
        public ActionResult UpdateBookingStatus(TourBooking model)
        {
            DuLichTTTNEntities db = new DuLichTTTNEntities();
            var booking = db.TourBookings.Find(model.ID);

            if (booking != null) {
                booking.status = model.status;
                db.SaveChanges();
              
                //mail user
                string content = System.IO.File.ReadAllText(Server.MapPath("~/Assets/Template/send2.html"));
                content = content.Replace("{{fullName}}", booking.fullname);
                content = content.Replace("{{ID}}", booking.ID.ToString());
                content = content.Replace("{{startDate}}", booking.startDate?.ToString("dd/MM/yyyy") ?? "Không xác định");
                content = content.Replace("{{phone}}", booking.phone);
                content = content.Replace("{{adult}}", booking.adult.ToString());
                content = content.Replace("{{children}}", booking.children.ToString());
                content = content.Replace("{{message}}", booking.message);
                content = content.Replace("{{email}}", booking.email);
                content = content.Replace("{{status}}", booking.status);
                MailHelper.SendMail("DULICH", "Tour #" + booking.ID, content.ToString(), booking.email);
                return RedirectToAction("DanhSachDatTour");
            }

            return View(model);
        }
        

    }
}