using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace QuanLy_Sach
{
    public static class UserPermissions
    {
        public static bool CanDeleteHoaDon { get; set; }
        public static bool CanEditSach { get; set; }
        public static bool CanDeleteSach { get; set; }
        public static bool CanAccessPhieuNhap { get; set; }
        public static bool CanAccessThongKe { get; set; }
        public static bool CanAccessTaiKhoan { get; set; }
        public static bool CanAccessQuyen { get; set; }
    }

}
