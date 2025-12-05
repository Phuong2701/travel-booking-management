using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.Mvc;
using Common.Encrypt;
using DuLich_TTTN.App_Start;
using DuLich_TTTN.Models;

namespace DuLich_TTTN.Areas.Admin.Controllers
{

    public class AccoutController : Controller
    {
        public ActionResult Login()
        {
            return View();
        }

        [HttpPost]
        public ActionResult Login(string username, string password)
        {
            /*string publicKey = rsaEncryption.GetPublicKey();
            string encryptedPassword = rsaEncryption.EncryptData(password, publicKey);*/
            //1.Kiểm tra tên đăng nhập hoặc mật khẩu (nếu trống)=>trở về trang đăng nhập và thông báo thiếu thông tin 
            if (string.IsNullOrEmpty(username) || string.IsNullOrEmpty(password)) {
                ViewBag.thongbao = "Thiếu thông tin đăng nhập!";
                return View();
            }
            //2.Tìm tài khoản theo tên đăng nhập tròng Database
            var taikhoan = new mapAccout().ChiTiet(username);
            //3.Kiểm tra tồn tại tài khoản(nếu không tồn tại)=>trở về trang đăng nhập và thông báo tài khoản hoặc mật khẩu không đúng
            if (taikhoan == null) {
                ViewBag.thongbao = "Tên đăng nhập hoặc mật khẩu không đúng !";
                ViewBag.username = username;
                return View();
            }
            //4.Kiểm tra mật khẩu(nếu sai)=>trở về trang đăng nhập và thông báo tài khoản hoặc mật khẩu không đúng
            var encrytPass = new Common.Encrypt.Data_Encrypt().CreateMD5(password);
            if (taikhoan.MatKhau != encrytPass) {
                ViewBag.thongbao = "Tên đăng nhập hoặc mật khẩu không đúng !";
                return View();
            }
            //5.Kiểm tra active(hoạt động)
            if (taikhoan.Active != true) {
                ViewBag.thongbao = "Tài khoản tạm thời bị khóa !";
                return View();
            }
            //6.Nếu tài khoản đăng nhập đúng =>lưu lại session
            Session["user"] = taikhoan;
            //7.Lưu cookie
            CookieHelper.Create("user-dulich", taikhoan.TenDangNhap, DateTime.Now.AddDays(1));
            CookieHelper.Create("pass-dulich", taikhoan.MatKhau, DateTime.Now.AddDays(1));
            //8.Chuyển hướng sang trang chủ Admin
            return Redirect("/Admin/HomeAdmin/BookingStatistics");

        }

        public ActionResult Register()
        {
            return View();
        }

        [HttpPost]
        public ActionResult Register(string username, string password, string confirmPassword,string displayname)
        {
            // 1. Kiểm tra các trường bắt buộc (tên đăng nhập và mật khẩu)
            if (string.IsNullOrEmpty(username) || string.IsNullOrEmpty(password) || string.IsNullOrEmpty(confirmPassword)||string.IsNullOrEmpty(displayname)) {
                ViewBag.thongbao = "Vui lòng điền đầy đủ thông tin!";
                return View();
            }

            // 2. Kiểm tra mật khẩu và xác nhận mật khẩu có khớp không
            if (password != confirmPassword) {
                ViewBag.thongbao = "Mật khẩu và xác nhận mật khẩu không khớp!";
                return View();
            }

            // 3. Kiểm tra xem tên đăng nhập đã tồn tại trong cơ sở dữ liệu chưa
            var existingUser = new mapAccout().ChiTiet(username);
            if (existingUser != null) {
                ViewBag.thongbao = "Tên đăng nhập đã tồn tại!";
                return View();
            }

            var tenHienThi = new mapAccout().ChiTietTenHienThi(displayname);
            if (tenHienThi != null) {
                ViewBag.thongbao = "Tên hiển thị đã tồn tại!";
                return View();
            }

            // 4. Mã hóa mật khẩu trước khi lưu vào cơ sở dữ liệu
            var encryptedPassword = new Common.Encrypt.Data_Encrypt().CreateMD5(password);

            // 5. Tạo tài khoản mới và lưu vào cơ sở dữ liệu
            var newAccount = new TaiKhoan() {
                TenDangNhap = username,
                MatKhau = encryptedPassword,
                TenHienThi=displayname,
                Active = true// mặc định tài khoản là hoạt động
            };

            new mapAccout().ThemTaiKhoan(newAccount);

            //6.Lưu
            // 6. Đăng ký thành công, chuyển hướng đến trang đăng nhập hoặc thông báo thành công
            ViewBag.thongbao = "Đăng ký thành công!";
            return View();
        }

        public ActionResult Logout()
        {
            // Xóa các cookie liên quan đến đăng nhập
            CookieHelper.Remove("user-dulich");
            CookieHelper.Remove("pass-dulich");

            // Xóa session hiện tại
            Session.Clear();
            Session.Abandon();

            // Chuyển hướng đến trang đăng nhập
            return RedirectToAction("Login");
        }


        [Authentication_check]
        public ActionResult DanhSachTaiKhoan()
        {
            mapAccout taikhoan = new mapAccout();
            return View(taikhoan.DanhSach());
        }
        public ActionResult CapNhatTaiKhoan(string tenDangNhap)
        {
            mapAccout map = new mapAccout();
            var update = map.ChiTiet(tenDangNhap);
            return View(update);
        }
        [HttpPost]
        public ActionResult CapNhatTaiKhoan(TaiKhoan model)
        {
            mapAccout map = new mapAccout();
            if (map.CapNhat(model) == true) {
                return RedirectToAction("DanhSachTaiKhoan");
            }
            return View(model);
        }
        [HttpGet]
        public ActionResult Xoa(string tenDangNhap)
        {
            mapAccout map = new mapAccout();
            map.Xoa(tenDangNhap);
            return RedirectToAction("DanhSachTaiKhoan");
        }
        public ActionResult CapNhatAnh(string tenDangNhap)
        {
            mapAccout taikhoan = new mapAccout();
            return View(taikhoan.ChiTiet(tenDangNhap));
        }
        [HttpPost]
        public ActionResult CapNhatAnh(string tenDangNhap, HttpPostedFileBase HinhAnh)
        {
            //1.kiểm tra file có tồn tại không?
            if (HinhAnh == null) {
                ViewBag.error = "Chưa chọn file !";
                return View(new mapAccout().ChiTiet(tenDangNhap));
            }
            //2.Lưu file
            //đường dẫn tương đối thư mục lưu file
            var relativePath = "/Data/Avatar/";
            //đường dẫn tuyệt đối
            var absolutePath = Server.MapPath(relativePath);
            //đường dẫn lưu ảnh= đường đẫn tuyệt đối+tên ảnh
            var saveRePath = relativePath + HinhAnh.FileName;
            var saveAbPath = absolutePath + HinhAnh.FileName;
            //lưu
            HinhAnh.SaveAs(saveAbPath);
            new mapAccout().CapNhatAnh(tenDangNhap, saveRePath);
            return RedirectToAction("DanhSachTaiKhoan");
        }

        [Authentication_check(chucNang = "TaiKhoan_ChiTiet")]
        public ActionResult ChiTietTaiKhoan(string tenDangNhap)
        {
            mapAccout map = new mapAccout();
            return View(map.ChiTiet(tenDangNhap));
        }

        public JsonResult PhanQuyen(string tenDangNhap, string maChucNang)
        {
            DuLichTTTNEntities db = new DuLichTTTNEntities();
            var phanQuyen = db.PhanQuyens.SingleOrDefault(m => m.TenDangNhap == tenDangNhap & m.MaChucNang == maChucNang);
            if (phanQuyen != null) {
                db.PhanQuyens.Remove(phanQuyen);
                db.SaveChanges();
            }
            else {
                phanQuyen = new PhanQuyen();
                phanQuyen.TenDangNhap = tenDangNhap;
                phanQuyen.MaChucNang = maChucNang;
                db.PhanQuyens.Add(phanQuyen);
                db.SaveChanges();
            }
            return Json(new {
                status = "Đã phân quyền"
            });
        }
        public ActionResult BaoChuaPhanQuyen()
        {
            return View();
        }
    }
}