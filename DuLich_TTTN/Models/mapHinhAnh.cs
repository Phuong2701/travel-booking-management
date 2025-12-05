using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace DuLich_TTTN.Models
{
    public class mapHinhAnh
    {
        public List<HinhAnh> DanhSach(int idAlbum)
        {
            DuLichTTTNEntities db = new DuLichTTTNEntities();
            return db.HinhAnhs.Where(m=>m.idAlbum==idAlbum).ToList();
        }
        public List<HinhAnh> DanhSach()
        {
            DuLichTTTNEntities db = new DuLichTTTNEntities();
            return db.HinhAnhs.ToList();

        }
        public HinhAnh ChiTiet(int id)
        {
            DuLichTTTNEntities db = new DuLichTTTNEntities();
            return db.HinhAnhs.Find(id);
        }
        public int ThemMoiHinhAnh(HinhAnh model)
        {
            try {
                DuLichTTTNEntities db = new DuLichTTTNEntities();
                db.HinhAnhs.Add(model);
                db.SaveChanges();
                return model.ID;
            }
            catch {
                return 0;
            }
        }
        public bool CapNhat(HinhAnh model)
        {
            try {
                DuLichTTTNEntities db = new DuLichTTTNEntities();
                var update = db.HinhAnhs.Find(model.ID);
                if (update == null) {
                    return false;
                }
                update.TieuDe = model.TieuDe;
                update.URL = model.URL;
                db.SaveChanges();
                return true;
            }
            catch {
                return false;
            }
        }
        public bool Xoa(int idHinhAnh)
        {
            DuLichTTTNEntities db = new DuLichTTTNEntities();
            var delete = db.HinhAnhs.Find(idHinhAnh);
            if (delete != null) {
                db.HinhAnhs.Remove(delete);
                db.SaveChanges();
                return true;
            }
            return false;
        }
    }
}