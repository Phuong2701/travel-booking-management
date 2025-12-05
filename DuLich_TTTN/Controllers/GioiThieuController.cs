using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.Mvc;
using DuLich_TTTN.Models;

namespace DuLich_TTTN.Controllers
{
    public class GioiThieuController : Controller
    {
        public ActionResult ThongTinGioiThieu()
        {
            mapTour model = new mapTour();
            return View(model.DanhSachTourGiaSoc());
        }
    }
}