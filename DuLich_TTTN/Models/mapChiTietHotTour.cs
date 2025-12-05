using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using DuLich_TTTN.Models;

namespace DuLich_TTTN.Models
{
    public class mapChiTietHotTour
    {
        public ChiTietHotTour ChiTiet(int? idChiTiet)
        {
            DuLichTTTNEntities db = new DuLichTTTNEntities();
            return db.ChiTietHotTours.Find(idChiTiet);
        }
    }
}