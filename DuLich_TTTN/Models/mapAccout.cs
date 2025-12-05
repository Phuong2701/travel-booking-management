using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace DuLich_TTTN.Models
{
    public class mapAccout
    {
        public List<TaiKhoan> DanhSach()
        {
            DuLichTTTNEntities db = new DuLichTTTNEntities();
            return db.TaiKhoans.ToList();
        }
        public bool CapNhatAnh(string tenDangNhap,string linkAnh)
        {
            DuLichTTTNEntities db = new DuLichTTTNEntities();
            var update = db.TaiKhoans.SingleOrDefault(m => m.TenDangNhap.ToLower() == tenDangNhap.ToLower());
            if (update == null) {
                return false;
            }
            update.HinhAnh = linkAnh;
            db.SaveChanges();
            return true;
        }
        
        public TaiKhoan ChiTiet(string tenDangNhap)
        {
            try {
                DuLichTTTNEntities db = new DuLichTTTNEntities();
                var model = db.TaiKhoans.SingleOrDefault(m => m.TenDangNhap == tenDangNhap.ToLower());
                return model;
            }
            catch {
                return null;
            }
        }
        public TaiKhoan ChiTietTenHienThi(string tenHienThi)
        {
            try {
                DuLichTTTNEntities db = new DuLichTTTNEntities();
                var model = db.TaiKhoans.SingleOrDefault(m => m.TenHienThi == tenHienThi.ToLower());
                return model;
            }
            catch {
                return null;
            }
        }
        public void ThemTaiKhoan(TaiKhoan model)
        {
            DuLichTTTNEntities db = new DuLichTTTNEntities();
            if (model == null) {
                throw new ArgumentException("model", "Tài khoản không được null!");
            }
            var existingAccount = db.TaiKhoans.SingleOrDefault(m => m.TenDangNhap == model.TenDangNhap);
            if (existingAccount != null) {
                throw new Exception("Tên đăng nhập đã tồn tại!");
            }
            db.TaiKhoans.Add(model);
            db.SaveChanges();
        }
        public bool CapNhat(TaiKhoan model)
        {
            try {
                DuLichTTTNEntities db = new DuLichTTTNEntities();
                var update = db.TaiKhoans.SingleOrDefault(m => m.TenDangNhap == model.TenDangNhap);
                if (update == null) {
                    return false;
                }
                update.MatKhau = model.MatKhau;
                update.Active = model.Active;
                update.Email = model.Email;
                update.HinhAnh = model.HinhAnh;
                update.TenHienThi = model.TenHienThi;
                db.SaveChanges();
                return true;
            }
            catch {
                return false;
            }
            
        }
        public bool Xoa(string tenDangNhap)
        {
            DuLichTTTNEntities db = new DuLichTTTNEntities();
            var delete = db.TaiKhoans.SingleOrDefault(m => m.TenDangNhap == tenDangNhap);
            if (delete != null) {
                db.TaiKhoans.Remove(delete);
                db.SaveChanges();
                return true;
            }
            return false;
        }

    }
}