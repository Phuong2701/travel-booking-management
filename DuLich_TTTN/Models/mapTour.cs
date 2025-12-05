using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace DuLich_TTTN.Models
{
    public class mapTour
    {
        public string message = "";
        public List<TourDuLich> DanhSach(int? idTinh, int? idLoaiTour, int? idMucGia)
        {
            DuLichTTTNEntities db = new DuLichTTTNEntities();
            var data = (from item in db.TourDuLiches
                        where (item.IdTinhThanh == idTinh | idTinh == null)
                        & (item.IdLoaiTour == idLoaiTour | idLoaiTour == null)
                        & (item.IdMucGia == idMucGia | idMucGia == null)
                        select item
                      ).ToList();

            return data;
        }
        public List<TourDuLich> TimKiemTour(string query)
        {
            using (var db = new DuLichTTTNEntities()) {
                var queryResult = db.TourDuLiches.AsQueryable();

                // Nếu từ khóa tìm kiếm không rỗng, tìm kiếm theo tên tour
                if (!string.IsNullOrEmpty(query)) {
                    queryResult = queryResult.Where(t => t.TieuDe.ToLower().Contains(query));
                }

                return queryResult.ToList();
            }
        }


        public List<TourDuLich> DanhSachTheoLoai(int? idLoaiTour)
        {
            DuLichTTTNEntities db = new DuLichTTTNEntities();
            var data = (from item in db.TourDuLiches
                        where item.IdLoaiTour == idLoaiTour | idLoaiTour == null
                        select item
                      ).ToList();

            return data;
        }
        public List<TourDuLich> DanhSachTheoTinh(int? idTinh )
        {
            DuLichTTTNEntities db = new DuLichTTTNEntities();
            var data = (from item in db.TourDuLiches
                        where item.IdTinhThanh == idTinh | idTinh == null
                        select item
                      ).ToList();
            return data;
        }
        public List<TourDuLich>DanhSachChiTiet(int idChiTiet)
        {
            DuLichTTTNEntities db = new DuLichTTTNEntities();
            var data = (from item in db.TourDuLiches
                        where item.IdChiTietTour == idChiTiet
                        select item
                      ).ToList();
                      return data;
        }
        public List<TourDuLich> DanhSachTourGiaSoc()
        {
            DuLichTTTNEntities db = new DuLichTTTNEntities();
            var data = (from item in db.TourDuLiches
                        orderby item.GiaTour ascending
                        select item
                      ).ToList().Take(9).ToList();

            return data;
        }
        public List<TourDuLich> DanhSachLienQuan(string tieuDe)
        {
            DuLichTTTNEntities db = new DuLichTTTNEntities();
            var data = (from item in db.TourDuLiches
                        where item.TieuDe.Contains(tieuDe) | item.BaiViet.Contains(tieuDe)
                        select item).ToList();
            return data;
        }

        public bool ThemMoi(TourDuLich model)
        {
            DuLichTTTNEntities db = new DuLichTTTNEntities();

            try {
                if (string.IsNullOrEmpty(model.TieuDe) == true) {
                    return false;
                }
                db.TourDuLiches.Add(model);
                db.SaveChanges();
                return true;
            }
            catch {
                message = "Thiếu thông tin tiêu đề";
                return false;
            }
        }
        public bool CapNhat(TourDuLich model)
        {
            DuLichTTTNEntities db = new DuLichTTTNEntities();
            try {
                var update = db.TourDuLiches.Find(model.ID);
                if (update == null) {
                    return false;
                }
                update.DiaDiem = model.DiaDiem;
                update.GiaTour = model.GiaTour;
                update.LichDinhKy = model.LichDinhKy;
                update.LoaiTour = model.LoaiTour;
                update.SoNgayDiTour = model.SoNgayDiTour;
                update.SoNguoiToiDa = model.SoNguoiToiDa;
                update.TieuDe = model.TieuDe;
                update.IdLoaiTour = model.IdLoaiTour;
                update.IdMucGia = model.IdMucGia;
                update.IdTinhThanh = model.IdTinhThanh;
                db.SaveChanges();
                return true;
            }
            catch {
                return false;
            }

        }

        public bool Xoa(int idTour)
        {
            DuLichTTTNEntities db = new DuLichTTTNEntities();
            var model = db.TourDuLiches.Find(idTour);
            if (model != null) {
                db.TourDuLiches.Remove(model);
                db.SaveChanges();
                return true;
            }
            else {
                return false;
            }

        }
        public TourDuLich ChiTiet(int idTour)
        {
            DuLichTTTNEntities db = new DuLichTTTNEntities();
            return db.TourDuLiches.Find(idTour);
        }

        public TourDuLich ChiTietTour(string tieuDe,int? idChiTiet)
        {
            DuLichTTTNEntities db = new DuLichTTTNEntities();
            return db.TourDuLiches.SingleOrDefault(m => (m.TieuDe == tieuDe) & (m.IdChiTietTour==idChiTiet));
        }
        



    }


}

