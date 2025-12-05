using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Text.RegularExpressions;
using System.Threading.Tasks;

namespace Common
{
   public static class Helper
    {
        public static string GenerateSlug(string input)
        {
            string slug = input.ToLower().Trim();

            // Thay thế khoảng trắng bằng dấu gạch ngang
            slug = Regex.Replace(slug, @"\s+", "-");

            // Loại bỏ các ký tự đặc biệt không hợp lệ cho URL
            slug = Regex.Replace(slug, @"[^a-z0-9\-]", "");

            return slug;
        }

    }
}
