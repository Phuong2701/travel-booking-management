using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace DuLich_TTTN.Models
{
    public class mapHotTour
    {
        public List<HotTour> DanhSach()
        {
            DuLichTTTNEntities db = new DuLichTTTNEntities();
            return db.HotTours.ToList();
        }
        public List<HotTour> DanhSachTheoLoai(int? idLoaiHotTour)
        {
            DuLichTTTNEntities db = new DuLichTTTNEntities();
            var data = (from item in db.HotTours
                        where item.idLoaiHotTour == idLoaiHotTour | idLoaiHotTour == null
                        select item
                      ).ToList();
            return data;
        }
        public List<HotTour>DanhSachLienQuan(string tieuDe)
        {
            DuLichTTTNEntities db = new DuLichTTTNEntities();
            var data = (from item in db.HotTours
                        where item.TieuDe.Contains(tieuDe) | item.BaiViet.Contains(tieuDe)
                        select item
                      ).ToList();
            return data;
        }

        public HotTour ChiTiet(string tieuDe,int?idChiTiet)
        {
            DuLichTTTNEntities db = new DuLichTTTNEntities();
            return db.HotTours.SingleOrDefault(m => (m.TieuDe == tieuDe)&(m.idChiTietHotTour==idChiTiet));
        }
    }
}