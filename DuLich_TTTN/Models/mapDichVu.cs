using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace DuLich_TTTN.Models
{
    public class mapDichVu
    {
        public List<DichVu> DanhSach()
        {
            DuLichTTTNEntities db = new DuLichTTTNEntities();
            return db.DichVus.ToList();
        }
    }
}