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
    public partial class TheLoaiForm : Form
    {
        string connectionString = ConnectionString.Connection;

        public TheLoaiForm()
        {
            InitializeComponent();
        }

        private void TheLoaiForm_Load(object sender, EventArgs e)
        {
            dgvTheLoai.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dgvTheLoai.MultiSelect = false;
            dgvTheLoai.ReadOnly = true;

            dgvTheLoai.DefaultCellStyle.SelectionBackColor = Color.FromArgb(30, 144, 255);
            dgvTheLoai.DefaultCellStyle.SelectionForeColor = Color.White;
            dgvTheLoai.ThemeStyle.HeaderStyle.Height = 50;

            LoadTheLoai();
        }

        private void LoadTheLoai()
        {
            using (SqlConnection conn = new SqlConnection(connectionString))
            {
                string query = "SELECT MaTheLoai, TenTheLoai FROM TheLoai";
                SqlDataAdapter da = new SqlDataAdapter(query, conn);
                DataTable dt = new DataTable();
                da.Fill(dt);

                dgvTheLoai.DataSource = dt;
                dgvTheLoai.AutoGenerateColumns = true;
                dgvTheLoai.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;

                if (dt.Columns.Contains("MaTheLoai"))
                    dgvTheLoai.Columns["MaTheLoai"].HeaderText = "Mã Thể Loại";
                if (dt.Columns.Contains("TenTheLoai"))
                    dgvTheLoai.Columns["TenTheLoai"].HeaderText = "Tên Thể Loại";
            }
        }

        private string GenerateMaTheLoai()
        {
            using (SqlConnection conn = new SqlConnection(connectionString))
            {
                conn.Open();
                string query = "SELECT TOP 1 MaTheLoai FROM TheLoai ORDER BY MaTheLoai DESC";
                SqlCommand cmd = new SqlCommand(query, conn);

                object result = cmd.ExecuteScalar();
                if (result == null)
                    return "TL001";

                int number = int.Parse(result.ToString().Substring(2)) + 1;
                return "TL" + number.ToString("D3");
            }
        }

        private void btnAdd_Click(object sender, EventArgs e)
        {
            txtMaTL.Text = GenerateMaTheLoai();

            using (SqlConnection conn = new SqlConnection(connectionString))
            {
                conn.Open();
                string sql = @"INSERT INTO TheLoai (MaTheLoai, TenTheLoai)
                               VALUES (@MaTL, @TenTL)";

                SqlCommand cmd = new SqlCommand(sql, conn);
                cmd.Parameters.AddWithValue("@MaTL", txtMaTL.Text);
                cmd.Parameters.AddWithValue("@TenTL", txtTenTL.Text);

                cmd.ExecuteNonQuery();
            }

            LoadTheLoai();
            MessageBox.Show("Thêm thành công!");
        }

        private void btnSua_Click(object sender, EventArgs e)
        {
            string ma = txtMaTL.Text.Trim();
            string ten = txtTenTL.Text.Trim();

            if (string.IsNullOrEmpty(ma) || string.IsNullOrEmpty(ten))
            {
                MessageBox.Show("Vui lòng chọn thể loại để sửa!", "Thông báo");
                return;
            }

            using (SqlConnection conn = new SqlConnection(connectionString))
            {
                conn.Open();
                string sql = @"UPDATE TheLoai 
                               SET TenTheLoai=@Ten
                               WHERE MaTheLoai=@Ma";

                SqlCommand cmd = new SqlCommand(sql, conn);
                cmd.Parameters.AddWithValue("@Ten", ten);
                cmd.Parameters.AddWithValue("@Ma", ma);

                cmd.ExecuteNonQuery();
            }

            LoadTheLoai();
            MessageBox.Show("Sửa thành công!");
        }

        private void btnDelete_Click(object sender, EventArgs e)
        {
            if (dgvTheLoai.SelectedRows.Count == 0)
            {
                MessageBox.Show("Vui lòng chọn dòng để xóa!");
                return;
            }

            string ma = dgvTheLoai.SelectedRows[0].Cells["MaTheLoai"].Value.ToString();

            using (SqlConnection conn = new SqlConnection(connectionString))
            {
                conn.Open();
                string sql = "DELETE FROM TheLoai WHERE MaTheLoai=@Ma";

                SqlCommand cmd = new SqlCommand(sql, conn);
                cmd.Parameters.AddWithValue("@Ma", ma);
                cmd.ExecuteNonQuery();
            }

            LoadTheLoai();
            MessageBox.Show("Xóa thành công!");
        }

        private void dgvTheLoai_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex < 0) return;

            DataGridViewRow row = dgvTheLoai.Rows[e.RowIndex];

            txtMaTL.Text = row.Cells["MaTheLoai"].Value.ToString();
            txtTenTL.Text = row.Cells["TenTheLoai"].Value.ToString();

            txtMaTL.ReadOnly = true;
            btnAdd.Enabled = false;
            btnSua.Enabled = true;
            btnDelete.Enabled = true;
        }

        private void btnNew_Click(object sender, EventArgs e)
        {
            txtMaTL.Clear();
            txtTenTL.Clear();
            txtSearch.Clear();

            txtMaTL.ReadOnly = true;
            btnAdd.Enabled = true;
            btnSua.Enabled = false;
            btnDelete.Enabled = false;

            dgvTheLoai.ClearSelection();
            LoadTheLoai();
        }

        private void txtSearch_TextChanged(object sender, EventArgs e)
        {
            string keyword = txtSearch.Text.Trim();

            if (keyword == "")
            {
                LoadTheLoai();
                return;
            }

            using (SqlConnection conn = new SqlConnection(connectionString))
            {
                conn.Open();
                string sql = @"SELECT * FROM TheLoai 
                               WHERE MaTheLoai LIKE @kw OR TenTheLoai LIKE @kw";

                SqlDataAdapter da = new SqlDataAdapter(sql, conn);
                da.SelectCommand.Parameters.AddWithValue("@kw", "%" + keyword + "%");

                DataTable dt = new DataTable();
                da.Fill(dt);

                dgvTheLoai.DataSource = dt;
            }
        }

        private void btnDone_Click(object sender, EventArgs e)
        {
            this.Close();
        }


     
        private void TimKiemTheLoai(string keyword)
        {
            if (string.IsNullOrEmpty(keyword))
            {
                LoadTheLoai();
                return;
            }

            using (SqlConnection conn = new SqlConnection(connectionString))
            {
                conn.Open();

                string sql = @"
            SELECT * FROM TheLoai
            WHERE MaTheLoai LIKE @kw OR TenTheLoai LIKE @kw";

                SqlDataAdapter da = new SqlDataAdapter(sql, conn);
                da.SelectCommand.Parameters.AddWithValue("@kw", "%" + keyword + "%");

                DataTable dt = new DataTable();
                da.Fill(dt);

                dgvTheLoai.DataSource = dt;
            }
        }
        private void txtMaTL_Click(object sender, EventArgs e)
        {
            MessageBox.Show("Mã sinh tự động không sửa thủ công!", "Xác Nhận", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            return;
        }

        private void btnSearch_Click(object sender, EventArgs e)
        {
            string keyword = txtSearch.Text.Trim();

            if (string.IsNullOrWhiteSpace(keyword))
            {
                MessageBox.Show("Vui lòng nhập nội dung tìm kiếm!",
                                "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }

            TimKiemTheLoai(keyword);
        }

        private void dgvTheLoai_CellClick_1(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex >= 0)
            {
                DataGridViewRow row = dgvTheLoai.Rows[e.RowIndex];
                txtMaTL.Text = row.Cells["MaTheLoai"].Value.ToString();
                txtTenTL.Text = row.Cells["TenTheLoai"].Value.ToString();
                txtMaTL.ReadOnly = true;
                btnAdd.Enabled = false;
                btnDelete.Enabled = true;
                btnSua.Enabled = true;
            }
        }

      
    }
}     
   
