using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace DuLich_TTTN.Models
{
    public class mapLoaiTour
    {
        public List<LoaiTour> DanhSach()
        {
            DuLichTTTNEntities db = new DuLichTTTNEntities();
            return db.LoaiTours.ToList();
        }
        

        public bool ThemMoi(LoaiTour model)
        {
            DuLichTTTNEntities db = new DuLichTTTNEntities();
            try {
                if (string.IsNullOrEmpty(model.Ten)) {
                    return false;
                }
                db.LoaiTours.Add(model);
                db.SaveChanges();
                return true;
            }
            catch {
                return false;
            }
        }
        public bool CapNhat(LoaiTour model)
        {
            DuLichTTTNEntities db = new DuLichTTTNEntities();
            var edit = db.LoaiTours.Find(model.ID);
            try {
                if (edit==null) {
                    return false;
                }
                edit.Ten = model.Ten;
                db.SaveChanges();
                return true;
            }
            catch {
                return false;
            }
        }

        public bool Xoa(int idLoaiTour)
        {
            DuLichTTTNEntities db = new DuLichTTTNEntities();
            var delete = db.LoaiTours.Find(idLoaiTour);
            if (delete != null) {
                db.LoaiTours.Remove(delete);
                db.SaveChanges();
                return true;
            }
            else {
                return false;
            }
           
        }

        public LoaiTour ChiTiet(int idLoaiTour)
        {
            DuLichTTTNEntities db = new DuLichTTTNEntities();
            return db.LoaiTours.Find(idLoaiTour);
        }

    }
}