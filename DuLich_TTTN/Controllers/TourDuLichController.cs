using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.Mvc;
using DuLich_TTTN.Models;

namespace DuLich_TTTN.Controllers
{
    public class TourDuLichController : Controller
    {
        public ActionResult DanhSach(int? idLoaiTour)
        {
            ViewBag.idLoaiTour = idLoaiTour;
            return View(new mapTour().DanhSachTheoLoai(idLoaiTour));
        }
        public ActionResult DanhSachTrongNuoc(int? idTinh)
        {
            ViewBag.idTinh = idTinh;
            return View(new mapTour().DanhSachTheoTinh(idTinh));
        }
        public ActionResult DanhSachTrongNuocTheoTinh(int? idTinh)
        {
            ViewBag.idTinh = idTinh;
            return View(new mapTour().DanhSachTheoTinh(idTinh));
        }
        public ActionResult DanhSachNuocNgoai(int? idTinh)
        {
            ViewBag.idTinh = idTinh;
            return View(new mapTour().DanhSachTheoTinh(idTinh));
        }
        public ActionResult DanhSachNuocNgoaiTheoTinh(int? idTinh)
        {
            ViewBag.idTinh = idTinh;
            return View(new mapTour().DanhSachTheoTinh(idTinh));
        }
        public ActionResult DanhSachKieuTour(int? idLoaiHotTour)
        {
            ViewBag.idLoaiHotTour = idLoaiHotTour;
            mapHotTour hotTour = new mapHotTour();
            return View(hotTour.DanhSachTheoLoai(idLoaiHotTour));
        }
        public ActionResult DanhSachKieuTourTheoLoai(int? idLoaiHotTour)
        {
            ViewBag.idLoaiHotTour = idLoaiHotTour;
            mapHotTour hotTour = new mapHotTour();
            return View(hotTour.DanhSachTheoLoai(idLoaiHotTour));
        }

        public ActionResult ChiTietHotTour(string tieuDe, int? idChiTiet)
        {
            ViewBag.tieuDe = tieuDe;
            ViewBag.idChiTiet = idChiTiet;
            mapHotTour model = new mapHotTour();
            return View(model.ChiTiet(tieuDe, idChiTiet));
        }
        public PartialViewResult ChiTietHotTourDuLich(int? idChiTiet)
        {
            ViewBag.idChiTiet = idChiTiet;
            mapChiTietHotTour model = new mapChiTietHotTour();
            return PartialView(model.ChiTiet(idChiTiet));
        }

        public ActionResult DanhSachLichKhoiHanh(int? idLoaiTour)
        {
            ViewBag.idLoaiTour = idLoaiTour;
            mapTour tour = new mapTour();
            return View(tour.DanhSachTheoLoai(idLoaiTour));
        }

       

    }
}