using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace DuLich_TTTN.Models
{
    public class mapTinhThanh
    {
        public List<TinhThanh> DanhSachTinh()
        {
            DuLichTTTNEntities db = new DuLichTTTNEntities();
            return db.TinhThanhs.ToList();
        }

        public bool ThemMoi(TinhThanh model)
        {
            DuLichTTTNEntities db = new DuLichTTTNEntities();
            try {
                if (string.IsNullOrEmpty(model.Ten)) {
                    return false;
                }
                db.TinhThanhs.Add(model);
                db.SaveChanges();
                return true;
            }
            catch {
                return false;
            }
        }

        public bool CapNhat(TinhThanh model)
        {
            try {
                DuLichTTTNEntities db = new DuLichTTTNEntities();
                var update = db.TinhThanhs.Find(model.IdTinh);
                if (update == null) {
                    return false;
                }
                update.Ten = model.Ten;
                db.SaveChanges();
                return true;
            }
            catch {
                return false;
            }
            
        }

        public bool Xoa(int idTinhThanh)
        {
            DuLichTTTNEntities db = new DuLichTTTNEntities();
            var delete = db.TinhThanhs.Find(idTinhThanh);
            if (delete != null) {
                db.TinhThanhs.Remove(delete);
                db.SaveChanges();
                return true;
            }
            else {
                return false;
            }
        }

        public TinhThanh ChiTiet(int idTinh)
        {
            DuLichTTTNEntities db = new DuLichTTTNEntities();
            return db.TinhThanhs.Find(idTinh);
        }
        
    }
}