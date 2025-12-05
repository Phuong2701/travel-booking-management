using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.Mvc;
using DuLich_TTTN.Models;

namespace DuLich_TTTN.Areas.Admin.Controllers
{
    public class TinhThanhController : Controller
    {
        public ActionResult DanhSachTinhThanh()
        {
            mapTinhThanh tinh = new mapTinhThanh();
            return View(tinh.DanhSachTinh());
        }
        public ActionResult ThemMoi()
        {
            return View();
        }
        [HttpPost]
        public ActionResult ThemMoi(TinhThanh model)
        {
            mapTinhThanh tinh = new mapTinhThanh();
            tinh.ThemMoi(model);
            return RedirectToAction("DanhSachTinhThanh");
        }
        public ActionResult CapNhat(int idTinhThanh)
        {
            mapTinhThanh tinh = new mapTinhThanh();
            var update = tinh.ChiTiet(idTinhThanh);
            return View(update);
        }
        [HttpPost]
        public ActionResult CapNhat(TinhThanh model)
        {
            mapTinhThanh tinh = new mapTinhThanh();
            tinh.CapNhat(model);
            return RedirectToAction("DanhSachTinhThanh");
        }
        [HttpGet]
        public ActionResult Xoa(int idTinhThanh)
        {
            mapTinhThanh tinh = new mapTinhThanh();
            tinh.Xoa(idTinhThanh);
            return RedirectToAction("DanhSachTinhThanh");
        }
    }
}