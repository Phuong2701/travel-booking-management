using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace DuLich_TTTN.Models
{
    public class mapLichKhoiHanh
    {
         public LichKhoiHanh ChiTiet(int? idLichKhoiHanh)
        {
            DuLichTTTNEntities db = new DuLichTTTNEntities();
            return db.LichKhoiHanhs.Find(idLichKhoiHanh);
        }
    }
}