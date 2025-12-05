using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.Mvc;
using DuLich_TTTN.Models;
using DuLich_TTTN.App_Start;
using System.Net;
using System.Configuration;
using Common;

namespace DuLich_TTTN.Controllers
{
    public class HomeController : Controller
    {

        public ActionResult Index()
        {
            DuLichTTTNEntities db = new DuLichTTTNEntities();
            var listTour = db.TourDuLiches.ToList();
            return View(listTour);
        }

        [HttpGet]
        public ActionResult Search(int? idTinh, int? idLoaiTour, int? idMucGia)
        {
            ViewBag.idTinh = idTinh;
            ViewBag.idLoaiTour = idLoaiTour;
            ViewBag.idMucGia = idMucGia;
            mapTour timKiem = new mapTour();
            return View(timKiem.DanhSach(idTinh, idLoaiTour, idMucGia));
        }

        public PartialViewResult TourGiaSoc()
        {
            return PartialView();
        }

        public PartialViewResult TourQuocTe()
        {
            return PartialView();
        }

        public PartialViewResult TourNoiDia()
        {
            return PartialView();
        }
        public ActionResult ChiTietTour(string tieuDe, int? idChiTiet)
        {
            ViewBag.tieuDe = tieuDe;
            ViewBag.idChiTiet = idChiTiet;
            mapTour model = new mapTour();
            return View(model.ChiTietTour(tieuDe, idChiTiet));
        }
        public PartialViewResult ChiTietTourDuLich(int? idChiTiet)
        {
            ViewBag.idChiTiet = idChiTiet;
            mapChiTietTour model = new mapChiTietTour();
            return PartialView(model.ChiTiet(idChiTiet));
        }

        [HttpPost]
        public ActionResult TourBooking(TourDuLich model)
        {
            DuLichTTTNEntities db = new DuLichTTTNEntities();
            if (ModelState.IsValid) {
                var newBooking = new TourBooking {
                    fullname = model.fullname,
                    phone = model.phone,
                    email = model.email,
                    adult = model.adult,
                    children = model.children ?? 0,
                    startDate = model.startDate,
                    message = model.message,
                   

                };
                db.TourBookings.Add(newBooking);
                db.SaveChanges();
                
                //mail admin
                string contentAdmin = System.IO.File.ReadAllText(Server.MapPath("~/Assets/Template/send1.html"));
                contentAdmin = contentAdmin.Replace("{{ID}}", newBooking.ID.ToString());
                contentAdmin = contentAdmin.Replace("{{startDate}}", newBooking.startDate?.ToString("dd/MM/yyyy") ?? "Không xác định");
                contentAdmin = contentAdmin.Replace("{{fullname}}", newBooking.fullname);
                contentAdmin = contentAdmin.Replace("{{phone}}", newBooking.phone);
                contentAdmin = contentAdmin.Replace("{{email}}", newBooking.email);
                contentAdmin = contentAdmin.Replace("{{message}}", newBooking.message);;
                MailHelper.SendMail("DULICH", "Tour mới #" + newBooking.ID, contentAdmin.ToString(), ConfigurationManager.AppSettings["EmailAdmin"]);
                return RedirectToAction("BookingSuccess");
            }
            return RedirectToAction("ChiTietTour");
        }

        public ActionResult DetailBooking(int id)
        {
            ViewBag.id = id;
            DuLichTTTNEntities db = new DuLichTTTNEntities();
            var booking = new mapBooking().ChiTiet(id);
            if (booking == null) {
                return HttpNotFound("Đặt tour không tồn tại.");
            }
            var tour = db.DatTourModels.Find(booking.IdDatTour);
            var viewModel = new BookingDetailViewModel {
                booking = booking,
                tour = tour
            };
            return View(viewModel);
        }
        public ActionResult BookingSuccess()
        {
            return View();
        }

    }
}
