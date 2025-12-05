using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace DuLich_TTTN.Models
{
    public class mapPhanQuyen
    {
        DuLichTTTNEntities db = new DuLichTTTNEntities();
        public List<PhanQuyen> DanhSach()
        {
            return db.PhanQuyens.ToList();
        }
        public PhanQuyen ChiTiet(string tenDangNhap)
        {
            return db.PhanQuyens.SingleOrDefault(m => m.TenDangNhap == tenDangNhap);
        }
        public bool Them(PhanQuyen model)
        {
           
            try {
                if (string.IsNullOrEmpty(model.TenDangNhap)) {
                    return false;
                }
                db.PhanQuyens.Add(model);
                db.SaveChanges();
                return true;
            }
            catch {
                return false;
            }

        }
        public bool CapNhat(PhanQuyen model)
        {
            try {
                var update = db.PhanQuyens.SingleOrDefault(m => m.MaChucNang == model.MaChucNang);
                if (update == null) {
                    return false;
                }
                update.TenDangNhap = model.TenDangNhap;
                update.GhiChu = model.GhiChu;
                db.SaveChanges();
                return true;
            }
            catch {
                return false;
            }
        }
        public bool Xoa(string tenDangNhap)
        {
            var delete = db.PhanQuyens.SingleOrDefault(m => m.TenDangNhap == tenDangNhap);
            if (delete != null) {
                db.PhanQuyens.Remove(delete);
                db.SaveChanges();
                return true;
            }
            return false;
        }
       
    }
}