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
    public partial class KhachHang : UserControl
    {
        string connectionString = ConnectionString.Connection;
        public event Action OnBack;
        public KhachHang()
        {
            InitializeComponent();
            EventCenter.OnCustomerUpdated += LoadKhach;
            txtMaKH.ReadOnly = true;
            txtMaKH.BackColor = Color.LightGray;
            LoadKhach();
            dgvKhach.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dgvKhach.MultiSelect = false;


            dgvKhach.ReadOnly = true;

            dgvKhach.DefaultCellStyle.SelectionBackColor = Color.FromArgb(30, 144, 255);
            dgvKhach.DefaultCellStyle.SelectionForeColor = Color.White;

        }
       

        private void KhachHang_Load(object sender, EventArgs e)
        {
            LoadKhach();
        }

        private void LoadKhach()
        {
            try
            {
                using (SqlConnection conn = new SqlConnection(connectionString))
                {
                    conn.Open();
                    string query = "SELECT MaKH, HoTen, SDT, DiaChi, Email FROM KhachHang";

                    SqlDataAdapter da = new SqlDataAdapter(query, conn);
                    DataTable dt = new DataTable();
                    da.Fill(dt);

                    dgvKhach.DataSource = dt;
                    dgvKhach.Columns["MaKH"].HeaderText = "Mã Khách";
                    dgvKhach.Columns["HoTen"].HeaderText = "Họ Tên";
                    dgvKhach.Columns["SDT"].HeaderText = "Số Điện Thoại";
                    dgvKhach.Columns["DiaChi"].HeaderText = "Địa Chỉ";
                    dgvKhach.Columns["Email"].HeaderText = "Email";
                    dgvKhach.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
                    dgvKhach.RowTemplate.Height = 45;
                    dgvKhach.ColumnHeadersHeight = 45;
                    dgvKhach.EnableHeadersVisualStyles = false;
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Lỗi load khách: " + ex.Message);
            }
        }
            private string SinhMaKhach()
        {
            using (SqlConnection conn = new SqlConnection(connectionString))
            {
                conn.Open();
                string sql = "SELECT TOP 1 MaKH FROM KhachHang ORDER BY MaKH DESC";

                SqlCommand cmd = new SqlCommand(sql, conn);
                object result = cmd.ExecuteScalar();

                if (result != null)
                {
                    string last = result.ToString();  
                    int num = int.Parse(last.Substring(2));
                    num++;
                    return "KH" + num.ToString("D2");
                }
                else
                {
                    return "KH01";
                }
            }
        }
        private bool IsValidEmail(string email)
        {
            try
            {
                var mail = new System.Net.Mail.MailAddress(email);
                return mail.Address == email;
            }
            catch
            {
                return false;
            }
        }
        private bool IsValidPhone(string phone)
        {
            return phone.Length == 10 && phone.All(Char.IsDigit);
        }


        private void ClearForm()
        {
            txtMaKH.Clear();
            txtName.Clear();
            txtSDT.Clear();
            txtDiaChi.Clear();
            txtEmail.Clear();
            txtSearch.Clear();
            txtName.Focus();
        }

        private void dgvKhach_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex < 0) return;

            DataGridViewRow row = dgvKhach.Rows[e.RowIndex];

            txtMaKH.Text = row.Cells["MaKH"].Value.ToString();
            txtName.Text = row.Cells["HoTen"].Value.ToString();
            txtSDT.Text = row.Cells["SDT"].Value.ToString();
            txtDiaChi.Text = row.Cells["DiaChi"].Value.ToString();
            txtEmail.Text = row.Cells["Email"].Value.ToString();
        }

        private void btnThem_Click(object sender, EventArgs e)
        {
            if (txtName.Text.Trim() == "" || txtSDT.Text.Trim() == "")
            {
                MessageBox.Show("Họ tên và số điện thoại không được để trống!");
                return;
            }
            if (!IsValidPhone(txtSDT.Text.Trim()))
            {
                MessageBox.Show("Số điện thoại phải gồm 10 chữ số!");
                return;
            }

            if (txtEmail.Text.Trim() != "" && !IsValidEmail(txtEmail.Text.Trim()))
            {
                MessageBox.Show("Email không hợp lệ!");
                return;
            }
            try
            {
                using (SqlConnection conn = new SqlConnection(connectionString))
                {
                    conn.Open();

                    string maKH = SinhMaKhach();

                    string sql = @"INSERT INTO KhachHang (MaKH, HoTen, SDT, DiaChi, Email)
                           VALUES (@MaKH, @HoTen, @SDT, @DiaChi, @Email)";

                    SqlCommand cmd = new SqlCommand(sql, conn);
                    cmd.Parameters.AddWithValue("@MaKH", maKH);
                    cmd.Parameters.AddWithValue("@HoTen", txtName.Text.Trim());
                    cmd.Parameters.AddWithValue("@SDT", txtSDT.Text.Trim());
                    cmd.Parameters.AddWithValue("@DiaChi", txtDiaChi.Text.Trim());
                    cmd.Parameters.AddWithValue("@Email", txtEmail.Text.Trim());

                    cmd.ExecuteNonQuery();

                    MessageBox.Show("Thêm khách thành công!");

                    LoadKhach();
                    ClearForm();
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Lỗi thêm khách: " + ex.Message);
            }
        }
        private bool KhachCoGiaoDich(string maKH)
        {
            using (SqlConnection conn = new SqlConnection(connectionString))
            {
                conn.Open();

                // Kiểm tra phiếu mượn
                string sql1 = "SELECT COUNT(*) FROM PhieuMuon WHERE MaKH = @MaKH";

                // Kiểm tra hóa đơn
                string sql2 = "SELECT COUNT(*) FROM HoaDon WHERE MaKH = @MaKH";

                SqlCommand cmd1 = new SqlCommand(sql1, conn);
                cmd1.Parameters.AddWithValue("@MaKH", maKH);

                SqlCommand cmd2 = new SqlCommand(sql2, conn);
                cmd2.Parameters.AddWithValue("@MaKH", maKH);

                int countMuon = (int)cmd1.ExecuteScalar();
                int countHD = (int)cmd2.ExecuteScalar();

                return countMuon > 0 || countHD > 0;
            }
        }

        private void btnXoa_Click(object sender, EventArgs e)
        {
            if (txtMaKH.Text == "")
            {
                MessageBox.Show("Chọn khách cần xóa!");
                return;
            }
            string maKH = txtMaKH.Text.Trim();
            if (KhachCoGiaoDich(maKH))
            {
                MessageBox.Show("Không thể xóa khách hàng này vì khách hàng này đang mượn sách hoặc có trong hóa đơn!",
                                "Không thể xóa", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }
            if (MessageBox.Show("Bạn có chắc muốn xóa khách này?",
                "Xác nhận", MessageBoxButtons.YesNo) == DialogResult.No) return;

            using (SqlConnection conn = new SqlConnection(connectionString))
            {
                conn.Open();

                string sql = "DELETE FROM KhachHang WHERE MaKH=@MaKH";

                SqlCommand cmd = new SqlCommand(sql, conn);
                cmd.Parameters.AddWithValue("@MaKH", txtMaKH.Text);

                cmd.ExecuteNonQuery();

                MessageBox.Show("Xóa thành công!");
                LoadKhach();
                ClearForm();
            }
        }

        private void btnSua_Click(object sender, EventArgs e)
        {
            if (txtMaKH.Text.Trim() == "")
            {
                MessageBox.Show("Chọn khách cần sửa!");
                return;
            }
            if (!IsValidPhone(txtSDT.Text.Trim()))
            {
                MessageBox.Show("Số điện thoại phải gồm 10 chữ số!");
                return;
            }

            if (txtEmail.Text.Trim() != "" && !IsValidEmail(txtEmail.Text.Trim()))
            {
                MessageBox.Show("Email không hợp lệ!");
                return;
            }

            using (SqlConnection conn = new SqlConnection(connectionString))
            {
                conn.Open();

                string sql = @"UPDATE KhachHang
                       SET HoTen=@HoTen, SDT=@SDT, DiaChi=@DiaChi, Email=@Email
                       WHERE MaKH=@MaKH";

                SqlCommand cmd = new SqlCommand(sql, conn);
                cmd.Parameters.AddWithValue("@MaKH", txtMaKH.Text.Trim());
                cmd.Parameters.AddWithValue("@HoTen", txtName.Text.Trim());
                cmd.Parameters.AddWithValue("@SDT", txtSDT.Text.Trim());
                cmd.Parameters.AddWithValue("@DiaChi", txtDiaChi.Text.Trim());
                cmd.Parameters.AddWithValue("@Email", txtEmail.Text.Trim());

                cmd.ExecuteNonQuery();

                MessageBox.Show("Cập nhật thành công!");
                LoadKhach();
                ClearForm();

            }
        }

        private void btnNew_Click(object sender, EventArgs e)
        {
            ClearForm();
            LoadKhach();
        }

        private void btnBack_Click(object sender, EventArgs e)
        {
           OnBack?.Invoke();

        }

        private void LoadSearchKhach(string keyword)
        {
            using (SqlConnection conn = new SqlConnection(connectionString))
            {
                conn.Open();
                string sql = @"SELECT * FROM KhachHang
                       WHERE MaKH LIKE @kw
                          OR HoTen LIKE @kw
                          OR SDT LIKE @kw
                          OR Email LIKE @kw";

                SqlCommand cmd = new SqlCommand(sql, conn);
                cmd.Parameters.AddWithValue("@kw", "%" + keyword + "%");

                SqlDataAdapter da = new SqlDataAdapter(cmd);
                DataTable dt = new DataTable();
                da.Fill(dt);

                dgvKhach.DataSource = dt;
            }
        }

        private void btnSearch_Click(object sender, EventArgs e)
        {
            LoadSearchKhach(txtSearch.Text.Trim());
        }

        private void txtMaKH_Click(object sender, EventArgs e)
        {
            MessageBox.Show("Mã khách hàng được sinh tự động và không thể chỉnh sửa!",
                 "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Information);
        }
    }
}

