using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace QuanLy_Sach
{ // Lớp tĩnh để lưu trữ session người dùng
    public static class CurrentUser
    {
        public static string MaNV { get; set; }
        public static string HoTen { get; set; }
        public static string ChucVu { get; set; }
        public static string TenQuyen { get; set; }
        public static bool IsLoggedIn = false;
        public static void Logout()
        {
            MaNV = null;
            HoTen = null;
            ChucVu = null;
            TenQuyen = null;
            
        }
    }
}

