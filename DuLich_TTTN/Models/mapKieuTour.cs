using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace DuLich_TTTN.Models
{
    public class mapKieuTour
    {
        public List<KieuTour> DanhSach()
        {
            DuLichTTTNEntities db = new DuLichTTTNEntities();
            return db.KieuTours.ToList();
        }
    }
}