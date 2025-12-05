using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.Mvc;
using DuLich_TTTN.Models;

namespace DuLich_TTTN.Areas.Admin.Controllers
{
    public class LoaiTourController : Controller
    {
        public ActionResult DanhSachLoaiTour()
        {
            mapLoaiTour loaiTour = new mapLoaiTour();  
            return View(loaiTour.DanhSach());
        }
        public ActionResult ThemMoi()
        {
            return View();
        }
        [HttpPost]
        public ActionResult ThemMoi(LoaiTour model)
        {
            mapLoaiTour loaiTour = new mapLoaiTour();
            loaiTour.ThemMoi(model);
            return RedirectToAction("DanhSachLoaiTour");
        }

        public ActionResult CapNhat(int idLoaiTour)
        {
            mapLoaiTour loaiTour = new mapLoaiTour();
            var update = loaiTour.ChiTiet(idLoaiTour);
            return View(update);
        }
        [HttpPost]
        public ActionResult CapNhat(LoaiTour model)
        {
            mapLoaiTour loaiTour = new mapLoaiTour();
            loaiTour.CapNhat(model);
            return RedirectToAction("DanhSachLoaiTour");
        }

        [HttpGet]
        public ActionResult Xoa(int idLoaiTour)
        {
            mapLoaiTour loaiTour = new mapLoaiTour();
            loaiTour.Xoa(idLoaiTour);
            return RedirectToAction("DanhSachLoaiTour");
        }
    }
}