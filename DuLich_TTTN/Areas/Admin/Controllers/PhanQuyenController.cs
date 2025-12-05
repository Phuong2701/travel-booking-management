using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.Mvc;
using DuLich_TTTN.Models;

namespace DuLich_TTTN.Areas.Admin.Controllers
{
    public class PhanQuyenController : Controller
    {
        public ActionResult DanhSachPhanQuyen()
        {
            mapPhanQuyen model = new mapPhanQuyen();
            return View(model.DanhSach());
        }
        public ActionResult ThemMoi()
        {
            return View();
        }
        [HttpPost]
        public ActionResult ThemMoi(PhanQuyen model)
        {
            mapPhanQuyen map = new mapPhanQuyen();
            if (map.Them(model) == true) {
                return RedirectToAction("DanhSachPhanQuyen");
            }
            return View(model);
        }
        public ActionResult CapNhat(string tenDangNhap)
        {
            mapPhanQuyen map = new mapPhanQuyen();
            var update = map.ChiTiet(tenDangNhap);
            return View(update);
        }
        [HttpPost]
        public ActionResult CapNhat(PhanQuyen model)
        {
            mapPhanQuyen map = new mapPhanQuyen();
            if (map.CapNhat(model) == true) {
                return RedirectToAction("DanhSachPhanQuyen");
            }
            return View(model);
        }
        [HttpGet]
        public ActionResult Xoa(string tenDangNhap)
        {
            mapPhanQuyen map = new mapPhanQuyen();
            map.Xoa(tenDangNhap);
            return RedirectToAction("DanhSachPhanQuyen");
        }
        public ActionResult DanhSachChucNang()
        {
            mapChucNang map = new mapChucNang();
            return View(map.DanhSach());
        }
        public ActionResult ThemMoiChucNang()
        {
            return View();
        }
        [HttpPost]
        public ActionResult ThemMoiChucNang(ChucNang model)
        {
            mapChucNang map = new mapChucNang();
            if (map.ThemMoi(model) == true) {
                return RedirectToAction("DanhSachChucNang");
            }
            else {
                return View(model);
            }
          
        }
        public ActionResult CapNhatChucNang(string maChucNang)
        {
            mapChucNang map = new mapChucNang();
           var update = map.ChiTiet(maChucNang);
            return View(update);

        }
        [HttpPost]
        public ActionResult CapNhatChucNang(ChucNang model)
        {
            mapChucNang map = new mapChucNang();
            if (map.CapNhat(model) == true) {
                return RedirectToAction("DanhSachChucNang");
            }
            return View();
        }
        [HttpGet]
        public ActionResult XoaChucNang(string maChucNang)
        {
            mapChucNang map = new mapChucNang();
            map.Xoa(maChucNang);
            return RedirectToAction("DanhSachChucNang");
        }
    }
}