using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.Mvc;
using DuLich_TTTN.Models;

namespace DuLich_TTTN.Controllers
{
    public class DichVuController : Controller
    {
        public ActionResult ThongTinDichVu()
        {
            mapDichVu model = new mapDichVu();
            return View(model.DanhSach());
        }
    }
}