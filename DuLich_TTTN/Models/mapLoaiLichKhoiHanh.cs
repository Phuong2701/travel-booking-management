using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace DuLich_TTTN.Models
{
    public class mapLoaiLichKhoiHanh
    {
        public List<LoaiLichKhoiHanh> DanhSach()
        {
            DuLichTTTNEntities db = new DuLichTTTNEntities();
            return db.LoaiLichKhoiHanhs.ToList();
        }
        
    }
}