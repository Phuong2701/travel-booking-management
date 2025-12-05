using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace DuLich_TTTN.Models
{
    public class mapChucNang
    {
        DuLichTTTNEntities db = new DuLichTTTNEntities();
        public List<ChucNang> DanhSach()
        {
           
            return db.ChucNangs.ToList();
        }
        public ChucNang ChiTiet(string maChucNang)
        {
            return db.ChucNangs.SingleOrDefault(m => m.MaChucNang == maChucNang);
        }
        public bool ThemMoi(ChucNang model)
        {
            try {
                if (string.IsNullOrEmpty(model.MaChucNang)) {
                    return false;
                }
                db.ChucNangs.Add(model);
                db.SaveChanges();
                return true;
            }
            catch {
                return false;
            }
        }
        public bool CapNhat(ChucNang model)
        {
            try {
                var update = db.ChucNangs.SingleOrDefault(m => m.MaChucNang == model.MaChucNang);
                if (update == null) {
                    return false;
                }
                update.NhomChuNang = model.NhomChuNang;
                update.TenChucNang = model.TenChucNang;
                db.SaveChanges();
                return true;

            }
            catch {
                return false;
            }
        }
        public bool Xoa(string maChucNang)
        {
               var delete=db.ChucNangs.SingleOrDefault(m => m.MaChucNang == maChucNang);
                if (delete != null) {
                    db.ChucNangs.Remove(delete);
                db.SaveChanges();
                    return true;
                }
                return false;
           
        }
    }
}