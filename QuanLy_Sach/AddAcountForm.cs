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
    public partial class AddAcountForm : Form
    {
        string connectionString = ConnectionString.Connection;
        public AddAcountForm()
        {
            InitializeComponent();
            LoadChucVu();
            LoadRole();
        }
        public void LoadRole()
        {
            try
            {
                using (SqlConnection conn = new SqlConnection(connectionString))
                {
                    conn.Open();
                    string query = "SELECT MaQuyen, TenQuyen FROM Quyen";
                    SqlDataAdapter da = new SqlDataAdapter(query, conn);
                    DataTable dt = new DataTable();
                    da.Fill(dt);

                    cboQuyenTK.DataSource = dt;
                    cboQuyenTK.DisplayMember = "TenQuyen";
                    cboQuyenTK.ValueMember = "MaQuyen";

                    if (dt.Rows.Count > 0) cboQuyenTK.SelectedIndex = 0;
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Lỗi tải quyền: " + ex.Message, "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }
        private void LoadChucVu()
        {
            List<string> list = new List<string>()
            { 
                    "Nhân viên",
                    "Quản lý"
            };

            cboChucVu.DataSource = list;
            cboChucVu.SelectedIndex = 0;
        }
        private string SinhMaNhanVien(SqlConnection conn)
        {
            string query = "SELECT TOP 1 MaNV FROM NhanVien ORDER BY MaNV DESC";
            SqlCommand cmd = new SqlCommand(query, conn);
            object result = cmd.ExecuteScalar();

            if (result != null)
            {
                string last = result.ToString(); 
                int num = int.Parse(last.Substring(2));
                num++;
                return "NV" + num.ToString("");
            }
            return "NV1";
        }
        List<KeyValuePair<string, string>> quyenNhanVien = new List<KeyValuePair<string, string>>()
        {
            new KeyValuePair<string, string>("Q2", "Nhân viên")
        };

                List<KeyValuePair<string, string>> quyenQuanLy = new List<KeyValuePair<string, string>>()
        {
            new KeyValuePair<string, string>("Q1", "Quản trị viên")
        };



        private void btnThemMoi_Click(object sender, EventArgs e)
        {
            string hoten = txtName.Text.Trim();
            string chucvu = cboChucVu.Text.Trim();
            string user = txtUser.Text.Trim();
            string pass = txtPass.Text.Trim();
            string confirm = txtconfirm.Text.Trim();
            string quyen=cboQuyenNV.SelectedValue.ToString();

            if (hoten == "" || chucvu == "" || user == "" || pass == "" || confirm == "")
            {
                MessageBox.Show("Vui lòng nhập đầy đủ thông tin!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            if (pass != confirm)
            {
                MessageBox.Show("Mật khẩu xác nhận không khớp!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            using (SqlConnection conn = new SqlConnection(connectionString))
            {
                conn.Open();

             
                string checkQuery = "SELECT COUNT(*) FROM TaiKhoan WHERE TenDangNhap=@user";
                SqlCommand checkCmd = new SqlCommand(checkQuery, conn);
                checkCmd.Parameters.AddWithValue("@user", user);
                int count = (int)checkCmd.ExecuteScalar();
                if (count > 0)
                {
                    MessageBox.Show("Tên đăng nhập đã tồn tại!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }

          
                string maNV = SinhMaNhanVien(conn);  
                string maTK = "TK" + DateTime.Now.Ticks.ToString().Substring(10);
                string hashedPass = MaHoaMK.HashPassword(pass);


                string insertTKQuery = @"INSERT INTO TaiKhoan (MaTK, TenDangNhap, MatKhau, MaQuyen)
                                 VALUES (@matk, @user, @pass, @role)";
                SqlCommand cmdTK = new SqlCommand(insertTKQuery, conn);
                cmdTK.Parameters.AddWithValue("@matk", maTK);
                cmdTK.Parameters.AddWithValue("@user", user);
                cmdTK.Parameters.AddWithValue("@pass", hashedPass);
                cmdTK.Parameters.AddWithValue("@role", cboQuyenTK.SelectedValue.ToString());

                string insertNVQuery = @"INSERT INTO NhanVien (MaNV, HoTen, ChucVu, MaTK,MaQuyen)
                                 VALUES (@manv, @hoten, @chucvu, @matk,@maquyen)";
                SqlCommand cmdNV = new SqlCommand(insertNVQuery, conn);
                cmdNV.Parameters.AddWithValue("@manv", maNV);
                cmdNV.Parameters.AddWithValue("@hoten", hoten);
                cmdNV.Parameters.AddWithValue("@chucvu", chucvu);
                cmdNV.Parameters.AddWithValue("@matk", maTK);
                cmdNV.Parameters.AddWithValue("@maquyen", quyen);

                cmdTK.ExecuteNonQuery();
                cmdNV.ExecuteNonQuery(); 
               

                MessageBox.Show("Thêm tài khoản & nhân viên thành công!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Information);

                this.Close();
            }
        }

        private void btnHuy_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        private void cboChucVu_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (cboChucVu.Text == "Nhân viên")
            {
                cboQuyenNV.DataSource = quyenNhanVien;
                cboQuyenNV.DisplayMember = "Value";
                cboQuyenNV.ValueMember = "Key";

                cboQuyenTK.DataSource = quyenNhanVien;
                cboQuyenTK.DisplayMember = "Value";
                cboQuyenTK.ValueMember = "Key";
            }
            else if (cboChucVu.Text == "Quản lý")
            {
                cboQuyenNV.DataSource = quyenQuanLy;
                cboQuyenNV.DisplayMember = "Value";
                cboQuyenNV.ValueMember = "Key";

                cboQuyenTK.DataSource = quyenQuanLy;
                cboQuyenTK.DisplayMember = "Value";
                cboQuyenTK.ValueMember = "Key";
            }
        }
    } 
}


