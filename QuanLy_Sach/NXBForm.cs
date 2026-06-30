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
    public partial class NXBForm : Form
    {
        string connString = ConnectionString.Connection;
        public NXBForm()
        {
            InitializeComponent();
        }

        private void NXBForm_Load(object sender, EventArgs e)
        {
            dgvNXB.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dgvNXB.MultiSelect = false;


            dgvNXB.ReadOnly = true;

            dgvNXB.DefaultCellStyle.SelectionBackColor = Color.FromArgb(30, 144, 255);
            dgvNXB.DefaultCellStyle.SelectionForeColor = Color.White;
            LoadNXB();
        }
        private void LoadNXB()
        {
            using (SqlConnection conn = new SqlConnection(connString))
            {
                string sql = "SELECT * FROM NhaXuatBan";
                SqlDataAdapter da = new SqlDataAdapter(sql, conn);
                DataTable dt = new DataTable();
                da.Fill(dt);

                dgvNXB.DataSource = dt;

                dgvNXB.Columns["MaNXB"].HeaderText = "Mã Nhà Xuất Bản";
                dgvNXB.Columns["TenNXB"].HeaderText = "Tên NXB";
                dgvNXB.Columns["DiaChi"].HeaderText = "Địa Chỉ";
                dgvNXB.Columns["SDT"].HeaderText = "Số Điện Thoại";
                dgvNXB.Columns["Email"].HeaderText = "Email";

                dgvNXB.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
                dgvNXB.ThemeStyle.HeaderStyle.Height = 50;
            }
        }
        private void TimKiemNXB(string keyword)
        {
            using (SqlConnection conn = new SqlConnection(connString))
            {
                string sql = @"
                    SELECT * FROM NhaXuatBan
                    WHERE MaNXB LIKE @kw
                       OR TenNXB LIKE @kw
                       OR DiaChi LIKE @kw
                       OR SDT LIKE @kw
                       OR Email LIKE @kw";

                SqlDataAdapter da = new SqlDataAdapter(sql, conn);
                da.SelectCommand.Parameters.AddWithValue("@kw", "%" + keyword + "%");

                DataTable dt = new DataTable();
                da.Fill(dt);

                dgvNXB.DataSource = dt;
            }
        }

        private void txtSearch_TextChanged(object sender, EventArgs e)
        {
            string keyword = txtSearch.Text.Trim();

            if (string.IsNullOrEmpty(keyword))
                LoadNXB();
            else
                TimKiemNXB(keyword);
        }


        private void dgvNXB_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex < 0) return;

            DataGridViewRow row = dgvNXB.Rows[e.RowIndex];

            txtTenNXB.Text = row.Cells["TenNXB"].Value.ToString();
            txtDiaChi.Text = row.Cells["DiaChi"].Value.ToString();
            txtSDT.Text = row.Cells["SDT"].Value.ToString();
            txtEmail.Text = row.Cells["Email"].Value.ToString();

            btnSua.Enabled = true;
            btnXoa.Enabled = true;
        }

        private string SinhMaNXB()
        {
            using (SqlConnection conn = new SqlConnection(connString))
            {
                conn.Open();

                string sql = @"
            SELECT MAX(CAST(SUBSTRING(MaNXB, 4, LEN(MaNXB)) AS INT))
            FROM NhaXuatBan";

                SqlCommand cmd = new SqlCommand(sql, conn);
                object result = cmd.ExecuteScalar();

                int nextNumber = (result == DBNull.Value) ? 1 : Convert.ToInt32(result) + 1;

                return "NXB" + nextNumber.ToString("00");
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
        private void btnThem_Click(object sender, EventArgs e)
        {
            if (txtTenNXB.Text == "" || txtDiaChi.Text == "" || txtSDT.Text == "" || txtEmail.Text == "")
            {   
                MessageBox.Show("Vui lòng nhập đầy đủ thông tin!");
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
            string ma = SinhMaNXB();

            using (SqlConnection conn = new SqlConnection(connString))
            {
                conn.Open();

                string sql = @"INSERT INTO NhaXuatBan (MaNXB, TenNXB, DiaChi, SDT, Email)
                               VALUES (@MaNXB, @TenNXB, @DiaChi, @SDT, @Email)";

                SqlCommand cmd = new SqlCommand(sql, conn);
                cmd.Parameters.AddWithValue("@MaNXB", ma);
                cmd.Parameters.AddWithValue("@TenNXB", txtTenNXB.Text);
                cmd.Parameters.AddWithValue("@DiaChi", txtDiaChi.Text);
                cmd.Parameters.AddWithValue("@SDT", txtSDT.Text);
                cmd.Parameters.AddWithValue("@Email", txtEmail.Text);

                cmd.ExecuteNonQuery();
            }

            LoadNXB();
            MessageBox.Show("Thêm thành công!");
        }

        private void btnSua_Click(object sender, EventArgs e)
        {
            if (dgvNXB.SelectedRows.Count == 0)
            {
                MessageBox.Show("Vui lòng chọn dòng cần sửa!");
                return;
            }

            string ma = dgvNXB.SelectedRows[0].Cells["MaNXB"].Value.ToString();

            using (SqlConnection conn = new SqlConnection(connString))
            {
                conn.Open();

                string sql = @"UPDATE NhaXuatBan
                               SET TenNXB=@TenNXB, DiaChi=@DiaChi, SDT=@SDT, Email=@Email
                               WHERE MaNXB=@MaNXB";

                SqlCommand cmd = new SqlCommand(sql, conn);
                cmd.Parameters.AddWithValue("@TenNXB", txtTenNXB.Text);
                cmd.Parameters.AddWithValue("@DiaChi", txtDiaChi.Text);
                cmd.Parameters.AddWithValue("@SDT", txtSDT.Text);
                cmd.Parameters.AddWithValue("@Email", txtEmail.Text);
                cmd.Parameters.AddWithValue("@MaNXB", ma);

                cmd.ExecuteNonQuery();
            }

            LoadNXB();
            MessageBox.Show("Sửa thành công!");
        }

        private void btnXoa_Click(object sender, EventArgs e)
        {
            if (dgvNXB.SelectedRows.Count == 0)
            {
                MessageBox.Show("Chọn dòng để xóa!");
                return;
            }

            string ma = dgvNXB.SelectedRows[0].Cells["MaNXB"].Value.ToString();

            using (SqlConnection conn = new SqlConnection(connString))
            {
                conn.Open();
                string sql = "DELETE FROM NhaXuatBan WHERE MaNXB=@MaNXB";
                SqlCommand cmd = new SqlCommand(sql, conn);
                cmd.Parameters.AddWithValue("@MaNXB", ma);
                cmd.ExecuteNonQuery();
            }

            LoadNXB();
            MessageBox.Show("Xóa thành công!");
        }
        private void btnNew_Click(object sender, EventArgs e)
        {
            txtTenNXB.Clear();
            txtDiaChi.Clear();
            txtSDT.Clear();
            txtEmail.Clear();
            txtSearch.Clear();

            LoadNXB();
            dgvNXB.ClearSelection();
        }

        private void btnDone_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        private void btnSearch_Click(object sender, EventArgs e)
        {
            string keyword = txtSearch.Text.Trim();

            if (string.IsNullOrEmpty(keyword))
            {
                LoadNXB(); 
            }
            else
            {
                TimKiemNXB(keyword); 
            }
        }
    }
}
