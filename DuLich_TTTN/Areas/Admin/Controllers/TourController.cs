using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.Mvc;
using DuLich_TTTN.Models;

namespace DuLich_TTTN.Areas.Admin.Controllers
{
    public class TourController : Controller
    {
        public ActionResult DanhSach()
        {
            mapTour map = new mapTour();
            return View(map.DanhSach(null, null, null));
        }
        [HttpGet]
        public ActionResult TimKiemTourDuLich(string query)
        {
            mapTour map = new mapTour();
            var danhSachTour = map.TimKiemTour(query);  
            return View(danhSachTour);
        }

        public ActionResult ThemMoi()
        {
            return View(new TourDuLich());
        }

        [HttpPost]
        [ValidateInput(false)]
        public ActionResult ThemMoi(TourDuLich model)
        {
            mapTour tour = new mapTour();
            if (tour.ThemMoi(model)==true) {
                return RedirectToAction("DanhSach");
            }
            else {
                ModelState.AddModelError("", tour.message);
                return View(model);
            }
        }
        public ActionResult CapNhat(int idTour)
        {
            mapTour tour = new mapTour();
            var edit = tour.ChiTiet(idTour);
            return View(edit);
        }
        [HttpPost]
        public ActionResult CapNhat(TourDuLich model)
        {
            mapTour tour = new mapTour();
            if (tour.CapNhat(model) == true) {
                return RedirectToAction("DanhSach");
            }
            else {
                ModelState.AddModelError("", tour.message);
                return View();
            }
        }
        [HttpGet]
        public ActionResult Xoa(int idTour)
        {
            mapTour tour = new mapTour();
            tour.Xoa(idTour);
            return RedirectToAction("DanhSach");
        }
    }
}