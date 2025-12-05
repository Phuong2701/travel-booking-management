using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace DuLich_TTTN.Models
{
    public class mapMucGia
    {
        public List<MucGia> DanhSachMucGia()
        {
            return new DuLichTTTNEntities().MucGias.ToList();
        }
        public bool ThemMoi(MucGia model)
        {
            DuLichTTTNEntities db = new DuLichTTTNEntities();
            try {
                if (model.Gia==null) {
                    return false;
                }
                db.MucGias.Add(model);
                db.SaveChanges();
                return true;
            }
            catch {
                return false;
            }
        }
        public bool CapNhat(MucGia model)
        {
            DuLichTTTNEntities db = new DuLichTTTNEntities();
            var edit = db.MucGias.Find(model.ID);
            try {
                if (edit == null) {
                    return false;
                }
                edit.Gia = model.Gia;
                db.SaveChanges();
                return true;
            }
            catch {
                return false;
            }
           
        }

        public bool Xoa(int idMucGia)
        {
            DuLichTTTNEntities db = new DuLichTTTNEntities();
            var delete = db.MucGias.Find(idMucGia);
            db.MucGias.Remove(delete);
            db.SaveChanges();
            return true;
        }

        public MucGia ChiTiet(int idMucGia)
        {
            DuLichTTTNEntities db = new DuLichTTTNEntities();
            return db.MucGias.Find(idMucGia);
        }
    }
}