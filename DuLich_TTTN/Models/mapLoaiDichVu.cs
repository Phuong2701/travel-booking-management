using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace DuLich_TTTN.Models
{
    public class mapLoaiDichVu
    {
        public List<LoaiDichVu> DanhSach()
        {
            DuLichTTTNEntities db = new DuLichTTTNEntities();
            return db.LoaiDichVus.ToList();
        }
    }
}