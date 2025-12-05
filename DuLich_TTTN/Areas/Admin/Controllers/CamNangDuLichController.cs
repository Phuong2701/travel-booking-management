using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.Mvc;
using DuLich_TTTN.Models;

namespace DuLich_TTTN.Areas.Admin.Controllers
{
    public class CamNangDuLichController : Controller
    {
        public ActionResult DanhSachCamNang()
        {
            mapCamNang map = new mapCamNang();
            return View(map.DanhSach());
        }
        public ActionResult ThemMoi()
        {
            return View();
        }
        [HttpPost]
        public ActionResult ThemMoi(CamNangDuLich model)
        {
            mapCamNang map = new mapCamNang();
            if (map.ThemMoi(model) == true) {
                return RedirectToAction("DanhSachCamNang");
            }
            return View(model);
        }
        public ActionResult CapNhat(int id)
        {
            mapCamNang map = new mapCamNang();
            var update = map.ChiTiet(id);
            return View(update);
        }
        [HttpPost]
        public ActionResult CapNhat(CamNangDuLich model)
        {
            mapCamNang map = new mapCamNang();
            if (map.CapNhat(model) == true) {
                return RedirectToAction("DanhSachCamNang");
            }
            return View(model);
        }
        [HttpGet]
        public ActionResult Xoa(int id)
        {
            mapCamNang map = new mapCamNang();
            map.Xoa(id);
            return RedirectToAction("DanhSachCamNang");
        }
    }
}