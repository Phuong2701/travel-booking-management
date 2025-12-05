using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.Mvc;
using DuLich_TTTN.Models;

namespace DuLich_TTTN.Areas.Admin.Controllers
{
    public class MucGiaController : Controller
    {
        public ActionResult DanhSachMucGia()
        {
            mapMucGia gia = new mapMucGia();
            return View(gia.DanhSachMucGia());
        }
        public ActionResult ThemMoi()
        {
            return View();
        }
        [HttpPost]
        public ActionResult ThemMoi(MucGia model)
        {
            mapMucGia gia = new mapMucGia();
            gia.ThemMoi(model);
            return RedirectToAction("DanhSachMucGia");
        }
        public ActionResult CapNhat(int idMucGia)
        {
            mapMucGia gia = new mapMucGia();
            var edit = gia.ChiTiet(idMucGia);
            return View(edit);
        }
        [HttpPost]
        public ActionResult CapNhat(MucGia model)
        {
            mapMucGia gia = new mapMucGia();
            gia.CapNhat(model);
            return RedirectToAction("DanhSachMucGia");
        }
        [HttpGet]
        public ActionResult Xoa(int idMucGia)
        {
            mapMucGia gia = new mapMucGia();
            gia.Xoa(idMucGia);
            return RedirectToAction("DanhSachMucGia");
        }
    }
}