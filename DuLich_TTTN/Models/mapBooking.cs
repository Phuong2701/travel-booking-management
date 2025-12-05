using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace DuLich_TTTN.Models
{
    public class mapBooking
    {
        public TourBooking ChiTiet(int id)
        {
            DuLichTTTNEntities db = new DuLichTTTNEntities();
            return db.TourBookings.Find(id);
        }
        public List<TourBooking> DanhSach()
        {
            DuLichTTTNEntities db = new DuLichTTTNEntities();
            return db.TourBookings.ToList();
        }
        public bool ThemMoi(TourBooking model)
        {
            try {
                DuLichTTTNEntities db = new DuLichTTTNEntities();
                if (string.IsNullOrEmpty(model.phone)) {
                    return false;
                }
                db.TourBookings.Add(model);
                db.SaveChanges();

                return true;
            }
            catch {
                return false;
            }
            
        }
        public bool CapNhat(TourBooking model)
        {
            try {
                DuLichTTTNEntities db = new DuLichTTTNEntities();
                var update = db.TourBookings.Find(model.ID);
                if (update == null) {
                    return false;
                }

                update.fullname = model.fullname;
                update.email = model.email;
                update.adult = model.adult;
                update.children = model.children;
                update.message = model.message;
                update.phone = model.phone;
                update.startDate = model.startDate;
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
                var delete = db.TourBookings.Find(id);
                if (delete != null) {
                    db.TourBookings.Remove(delete);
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