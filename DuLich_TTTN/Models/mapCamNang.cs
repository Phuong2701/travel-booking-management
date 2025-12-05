using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace DuLich_TTTN.Models
{
    public class mapCamNang
    {
        public List<CamNangDuLich> DanhSach()
        {
            DuLichTTTNEntities db = new DuLichTTTNEntities();
            return db.CamNangDuLiches.ToList();
        }
        public CamNangDuLich ChiTietCamNang(int?idChiTiet,string tieuDe)
        {
            DuLichTTTNEntities db = new DuLichTTTNEntities();
            return db.CamNangDuLiches.SingleOrDefault(m => (m.idChiTietCamNang == idChiTiet) & (m.TieuDe == tieuDe));
        }
        public CamNangDuLich ChiTiet(int id)
        {
            DuLichTTTNEntities db = new DuLichTTTNEntities();
            return db.CamNangDuLiches.Find(id);
        }
        public bool ThemMoi(CamNangDuLich model)
        {
            try {
                DuLichTTTNEntities db = new DuLichTTTNEntities();
                if (string.IsNullOrEmpty(model.TieuDe)) {
                    return false;
                }
                db.CamNangDuLiches.Add(model);
                db.SaveChanges();

                return true;

            }
            catch {
                return false;

            }
        }
        public bool CapNhat(CamNangDuLich model)
        {
            try {
                DuLichTTTNEntities db = new DuLichTTTNEntities();
                var update = db.CamNangDuLiches.Find(model.ID);
                if (update == null) {
                    return false;
                }
                update.HienTrangChu = model.HienTrangChu;
                update.HinhAnh = model.HinhAnh;
                update.NgayViet = model.NgayViet;
                update.NoiDung = model.NoiDung;
                update.TieuDe = model.TieuDe;
                update.TomTat = model.TomTat;
                db.SaveChanges();
                return true;
            }
            catch {
                return false;
            }
        }
        public bool Xoa(int id)
        {
            try {
                DuLichTTTNEntities db = new DuLichTTTNEntities();
                var delete = db.CamNangDuLiches.Find(id);
                if (delete != null) {
                    db.CamNangDuLiches.Remove(delete);
                    db.SaveChanges();
                    return true;
                }
                return false;

            }
            catch {
                return false;
            }


        }
    }
}