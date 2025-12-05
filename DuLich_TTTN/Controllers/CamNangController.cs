using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.Mvc;
using DuLich_TTTN.Models;

namespace DuLich_TTTN.Controllers
{
    public class CamNangController : Controller
    {
        public ActionResult DanhSach()
        {
            mapCamNang model = new mapCamNang();
            return View(model.DanhSach());
        }
       public ActionResult ChiTietCamNang(int?idChiTiet,string tieuDe)
        {
            ViewBag.idChiTiet = idChiTiet;
            ViewBag.tieuDe = tieuDe;
            mapCamNang model = new mapCamNang();
            return View(model.ChiTietCamNang(idChiTiet, tieuDe));
        }
    }
}