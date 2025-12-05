using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace DuLich_TTTN.Models
{
    public class mapChiTietCamNang
    {
        public ChiTietCamNang ChiTiet(int? idChiTiet)
        {
            DuLichTTTNEntities db = new DuLichTTTNEntities();
            return db.ChiTietCamNangs.Find(idChiTiet);
        }
        public List<ChiTietCamNang> DanhSach()
        {
            DuLichTTTNEntities db = new DuLichTTTNEntities();
            return db.ChiTietCamNangs.ToList();
        }
    }
}