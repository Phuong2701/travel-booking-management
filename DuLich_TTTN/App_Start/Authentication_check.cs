using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.Mvc;
using DuLich_TTTN.Models;
using System.Web.Routing;

namespace DuLich_TTTN.App_Start
{
    public class Authentication_check : AuthorizeAttribute
    {

        public string chucNang { set; get; }
        public override void OnAuthorization(AuthorizationContext filterContext)
        {
            var user = (TaiKhoan)HttpContext.Current.Session["user"];
            //nếu user chưa có trong session thì kiểm tra cookie
            string usercookie = CookieHelper.Get("user-dulich");
            string passcookie = CookieHelper.Get("pass-dulich");
            var taikhoan = new mapAccout().ChiTiet(usercookie);
            if (taikhoan != null) {
                if(taikhoan.MatKhau== passcookie) {
                    user = taikhoan;
                    HttpContext.Current.Session["user"] = taikhoan;
                }
            }
            //nếu chưa có session thì bắt đăng nhập
            if (user == null) {
                filterContext.Result = new RedirectToRouteResult(new RouteValueDictionary(new {
                    controller = "Accout",
                    action = "Login",
                    area = "Admin"
                }));
                return;
            }
            //nếu không check thì chạy bình thường
            if (string.IsNullOrEmpty(chucNang)) {
                return;
            }
            //Kiểm tra quyền
            DuLichTTTNEntities db = new DuLichTTTNEntities();
            var phanQuyen = db.PhanQuyens.Count(m => m.TenDangNhap == user.TenDangNhap & m.MaChucNang == chucNang);
            if (phanQuyen <= 0) {
                filterContext.Result = new RedirectToRouteResult(new RouteValueDictionary(new {
                    controller = "Accout",
                    action = "BaoChuaPhanQuyen",
                    area = "Admin"
                }));
                return;
            }
        }
    }
}