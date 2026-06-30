using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Data.SqlClient;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace QuanLy_Sach
{
    public partial class LoginForm : Form
    {
        string connectionString = ConnectionString.Connection;
        public bool IsLoginSuccess = false;

        public LoginForm()
        {
            InitializeComponent();
        }
        private bool CheckLogin(string username, string password)
        {
            string hashedPass = MaHoaMK.HashPassword(password);

            string query = @"SELECT NV.MaNV, NV.HoTen, Q.TenQuyen
                     FROM TaiKhoan TK
                     JOIN NhanVien NV ON TK.MaTK = NV.MaTK
                     JOIN Quyen Q ON TK.MaQuyen = Q.MaQuyen
                     WHERE TenDangNhap = @user AND MatKhau = @pass";

            using (SqlConnection conn = new SqlConnection(connectionString))
            using (SqlCommand cmd = new SqlCommand(query, conn))
            {
                cmd.Parameters.AddWithValue("@user", username);
                cmd.Parameters.AddWithValue("@pass", hashedPass);

                conn.Open();
                SqlDataReader reader = cmd.ExecuteReader();

                if (reader.Read())
                {
                    // Lưu thông tin user vào CurrentUser
                    CurrentUser.IsLoggedIn = true;
                    CurrentUser.MaNV = reader["MaNV"].ToString();
                    CurrentUser.HoTen = reader["HoTen"].ToString();
                    CurrentUser.TenQuyen = reader["TenQuyen"].ToString();

                    LoadUserPermissions(reader["TenQuyen"].ToString());
                    reader.Close();
                    return true;
                }
                else
                {
                    reader.Close();
                    return false;
                }
            }
        }
        private void LoadUserPermissions(string tenQuyen)
        {
            if (tenQuyen == "Nhân viên")
            {
                UserPermissions.CanDeleteHoaDon = false;
                UserPermissions.CanEditSach = false;
                UserPermissions.CanDeleteSach = false;
                UserPermissions.CanAccessPhieuNhap = false;
                UserPermissions.CanAccessThongKe = false;
                UserPermissions.CanAccessTaiKhoan = false;
                UserPermissions.CanAccessQuyen = false;
            }
            else if (tenQuyen == "Quản trị viên")
            {
                UserPermissions.CanDeleteHoaDon = true;
                UserPermissions.CanEditSach = true;
                UserPermissions.CanDeleteSach = true;
                UserPermissions.CanAccessPhieuNhap = true;
                UserPermissions.CanAccessThongKe = true;
                UserPermissions.CanAccessTaiKhoan = true;
                UserPermissions.CanAccessQuyen = true;
            }
        }

        private void btnSignIn_Click(object sender, EventArgs e)
        {
            string user = txtUser.Text.Trim();      
            string pass = txtPassword.Text.Trim();
         

            if (string.IsNullOrEmpty(user) || string.IsNullOrEmpty(pass)) 
            {
                MessageBox.Show("Vui lòng nhập đầy đủ thông tin đăng nhập!",
                                "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }
            string hashedPass = MaHoaMK.HashPassword(pass);


            if (CheckLogin(user, pass))
            {
                LoadUserPermissions(CurrentUser.TenQuyen);
                MessageBox.Show($"Đăng nhập thành công!\nXin chào {CurrentUser.HoTen} ({CurrentUser.TenQuyen})",
                                "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Information);
                IsLoginSuccess = true;
                this.Close();
               

                txtPassword.Clear();
            }
            else
            {
                MessageBox.Show("Sai tên đăng nhập hoặc mật khẩu!",
                                "Lỗi đăng nhập", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

     

   
       

      

        private void guna2Button1_Click(object sender, EventArgs e)
        {
            this.Close();
        }
        private void btnShowPass_Click(object sender, EventArgs e)
        {
            txtPassword.UseSystemPasswordChar = !txtPassword.UseSystemPasswordChar;
        }

        private void btnDeletePass_Click(object sender, EventArgs e)
        {
            txtPassword.Clear();
        }
    }
}
