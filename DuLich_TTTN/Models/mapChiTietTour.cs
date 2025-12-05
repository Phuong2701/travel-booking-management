using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace DuLich_TTTN.Models
{
    public class mapChiTietTour
    {
      
        public List<ChiTietTour> DanhSach()
        {
            DuLichTTTNEntities db = new DuLichTTTNEntities();
            return db.ChiTietTours.ToList();
        }
        public ChiTietTour ChiTiet(int? idChiTiet)
        {
            DuLichTTTNEntities db = new DuLichTTTNEntities();
            return db.ChiTietTours.Find(idChiTiet);
        }

       
    }
}