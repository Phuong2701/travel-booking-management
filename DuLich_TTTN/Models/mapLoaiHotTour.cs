using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace DuLich_TTTN.Models
{
    public class mapLoaiHotTour
    {
        public List<LoaiHotTour> DanhSach()
        {
            DuLichTTTNEntities db = new DuLichTTTNEntities();
            return db.LoaiHotTours.ToList();
        }
        public LoaiHotTour ChiTiet(int idLoaiHotTour)
        {
            DuLichTTTNEntities db = new DuLichTTTNEntities();
            return db.LoaiHotTours.Find(idLoaiHotTour);
        }
    }
}