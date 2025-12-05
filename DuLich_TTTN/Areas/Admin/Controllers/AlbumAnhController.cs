using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.Mvc;
using DuLich_TTTN.Models;

namespace DuLich_TTTN.Areas.Admin.Controllers
{
    public class AlbumAnhController : Controller
    {
        public ActionResult DanhSachAlbum()
        {
            mapAlbum map = new mapAlbum();
            return View(map.DanhSach());
        }
        public ActionResult ChiTietAlbum(int id)
        {
            mapAlbum model = new mapAlbum();
            return View(model.ChiTiet(id));
        }

        public ActionResult DanhSachHinhAnh()
        {
            mapHinhAnh map = new mapHinhAnh();
            return View(map.DanhSach());
        }
        public ActionResult ThemMoiHinhAnh(int idAlbum)
        {
            return View(new HinhAnh() { idAlbum = idAlbum });
        }
        [HttpPost]
        public ActionResult ThemMoiHinhAnh(HinhAnh model)
        {
            var map = new mapHinhAnh();
            if (map.ThemMoiHinhAnh(model) > 0) {
                return RedirectToAction("ChiTietAlbum", new { id = model.idAlbum });
            }
            else {
                return View(model);
            }
        }
        


    }
}