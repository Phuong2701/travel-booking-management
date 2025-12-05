using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace DuLich_TTTN.App_Start
{
    public static class CookieHelper
    {
        public static void Create(string name,string value,DateTime expire)
        {
            //tạo 1 đối tượng cookie
            HttpCookie cookie = new HttpCookie(name);
            //Set giá trị cho cookie
            cookie.Value = value;
            //Set ngày hết hạn cho cookie
            cookie.Expires = expire;
            HttpContext.Current.Response.Cookies.Add(cookie);
        }
        public static string Get(string name)
        {
            HttpCookie cookie = HttpContext.Current.Request.Cookies[name];
            if (cookie != null) {
                return cookie.Value;
            }
            else {
                return "";
            }
        }
        public static void Remove(string name)
        {
            // Tạo một cookie với cùng tên và đặt ngày hết hạn về quá khứ
            HttpCookie cookie = new HttpCookie(name) {
                Expires = DateTime.Now.AddDays(-1)
            };

            // Thêm cookie vào phản hồi để trình duyệt nhận được và loại bỏ nó
            HttpContext.Current.Response.Cookies.Add(cookie);
        }


    }
}