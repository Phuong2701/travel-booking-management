using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.Mvc;
using DuLich_TTTN.Models;

namespace DuLich_TTTN.Areas.Admin.Controllers
{
    public class HotTourController : Controller
    {
       
        public ActionResult DanhSachHotTour()
        {
            mapHotTour map = new mapHotTour();
            return View(map.DanhSach());
        }
    }
}