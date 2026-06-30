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
    public partial class TacGiaForm1 : Form
    {
        string connectionString = ConnectionString.Connection;

        public TacGiaForm1()
        {
            InitializeComponent();
        }

        private void TacGiaForm1_Load(object sender, EventArgs e)
        {
            dgvTacGia.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dgvTacGia.MultiSelect = false;
            dgvTacGia.ReadOnly = true;

            dgvTacGia.DefaultCellStyle.SelectionBackColor = Color.FromArgb(30, 144, 255);
            dgvTacGia.DefaultCellStyle.SelectionForeColor = Color.White;
            dgvTacGia.ThemeStyle.HeaderStyle.Height = 50;   

            LoadTacGia();
        }

        private void LoadTacGia()
        {
            using (SqlConnection conn = new SqlConnection(connectionString))
            {
                string query = "SELECT MaTacGia, TenTacGia, MoTa FROM TacGia";
                SqlDataAdapter da = new SqlDataAdapter(query, conn);
                DataTable dt = new DataTable();
                da.Fill(dt);

                dgvTacGia.AutoGenerateColumns = true;
                dgvTacGia.DataSource = dt;
                dgvTacGia.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;

                if (dt.Columns.Contains("MaTacGia"))
                    dgvTacGia.Columns["MaTacGia"].HeaderText = "Mã Tác Giả";

                if (dt.Columns.Contains("TenTacGia"))
                    dgvTacGia.Columns["TenTacGia"].HeaderText = "Tên Tác Giả";

                if (dt.Columns.Contains("MoTa"))
                    dgvTacGia.Columns["MoTa"].HeaderText = "Mô Tả";
            }
        }

        private string GenerateMaTacGia()
        {
            using (SqlConnection conn = new SqlConnection(connectionString))
            {
                conn.Open();

                string query = "SELECT TOP 1 MaTacGia FROM TacGia ORDER BY MaTacGia DESC";
                SqlCommand cmd = new SqlCommand(query, conn);

                object result = cmd.ExecuteScalar();
                if (result == null)
                    return "TG001";

                int number = int.Parse(result.ToString().Substring(2)) + 1;
                return "TG" + number.ToString("D3");
            }
        }

        private void btnThem_Click(object sender, EventArgs e)
        {
            txtMaTG.Text = GenerateMaTacGia();

            if (txtTenTG.Text.Trim() == "" || txtMoTa.Text.Trim() == "")
            {
                MessageBox.Show("Vui lòng nhập đầy đủ thông tin!");
                return;
            }

            using (SqlConnection conn = new SqlConnection(connectionString))
            {
                conn.Open();
                string sql = @"INSERT INTO TacGia (MaTacGia, TenTacGia, MoTa)
                               VALUES (@Ma, @Ten, @MoTa)";

                SqlCommand cmd = new SqlCommand(sql, conn);
                cmd.Parameters.AddWithValue("@Ma", txtMaTG.Text);
                cmd.Parameters.AddWithValue("@Ten", txtTenTG.Text);
                cmd.Parameters.AddWithValue("@MoTa", txtMoTa.Text);

                cmd.ExecuteNonQuery();
            }

            LoadTacGia();
            MessageBox.Show("Thêm thành công!");
        }

        private void btnSua_Click(object sender, EventArgs e)
        {
            if (txtMaTG.Text == "" || txtTenTG.Text == "" || txtMoTa.Text == "")
            {
                MessageBox.Show("Hãy chọn tác giả để sửa!");
                return;
            }

            using (SqlConnection conn = new SqlConnection(connectionString))
            {
                conn.Open();
                string sql = @"UPDATE TacGia
                               SET TenTacGia=@Ten, MoTa=@MoTa
                               WHERE MaTacGia=@Ma";

                SqlCommand cmd = new SqlCommand(sql, conn);
                cmd.Parameters.AddWithValue("@Ten", txtTenTG.Text);
                cmd.Parameters.AddWithValue("@MoTa", txtMoTa.Text);
                cmd.Parameters.AddWithValue("@Ma", txtMaTG.Text);

                cmd.ExecuteNonQuery();
            }

            LoadTacGia();
            MessageBox.Show("Sửa thành công!");
        }

        private void btnXoa_Click(object sender, EventArgs e)
        {
            if (txtMaTG.Text == "")
            {
                MessageBox.Show("Hãy chọn tác giả để xóa!");
                return;
            }

            using (SqlConnection conn = new SqlConnection(connectionString))
            {
                conn.Open();
                string sql = "DELETE FROM TacGia WHERE MaTacGia=@Ma";

                SqlCommand cmd = new SqlCommand(sql, conn);
                cmd.Parameters.AddWithValue("@Ma", txtMaTG.Text);
                cmd.ExecuteNonQuery();
            }

            LoadTacGia();
            MessageBox.Show("Xóa thành công!");
        }

        private void dgvTacGia_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex < 0) return;

            DataGridViewRow row = dgvTacGia.Rows[e.RowIndex];

            txtMaTG.Text = row.Cells["MaTacGia"].Value.ToString();
            txtTenTG.Text = row.Cells["TenTacGia"].Value.ToString();
            txtMoTa.Text = row.Cells["MoTa"].Value.ToString();

            txtMaTG.ReadOnly = true;
            btnThem.Enabled = false;
            btnSua.Enabled = true;
            btnXoa.Enabled = true;
        }

        private void btnNew_Click(object sender, EventArgs e)
        {
            txtMaTG.Clear();
            txtTenTG.Clear();
            txtMoTa.Clear();
            txtSearch.Clear();

            txtMaTG.ReadOnly = true;
            btnThem.Enabled = true;
            btnSua.Enabled = false;
            btnXoa.Enabled = false;

            dgvTacGia.ClearSelection();
            LoadTacGia();
        }

        private void txtSearch_TextChanged(object sender, EventArgs e)
        {
            string keyword = txtSearch.Text.Trim();

            if (keyword == "")
            {
                LoadTacGia();
                return;
            }

            using (SqlConnection conn = new SqlConnection(connectionString))
            {
                conn.Open();
                string sql = @"SELECT MaTacGia, TenTacGia, MoTa
                               FROM TacGia
                               WHERE MaTacGia LIKE @kw OR TenTacGia LIKE @kw";

                SqlDataAdapter da = new SqlDataAdapter(sql, conn);
                da.SelectCommand.Parameters.AddWithValue("@kw", "%" + keyword + "%");

                DataTable dt = new DataTable();
                da.Fill(dt);

                dgvTacGia.DataSource = dt;
            }
        }

        private void btnDone_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        private void txtMaTG_Click(object sender, EventArgs e)
        {
            MessageBox.Show("Mã sinh tự động không được nhập thủ công!", "Cảnh Báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            return;
        }

        private void btnSearch_Click(object sender, EventArgs e)
        {
            string keyword = txtSearch.Text.Trim();

            if (string.IsNullOrEmpty(keyword))
            {
                MessageBox.Show("Vui lòng nhập từ khóa cần tìm!", "Thông báo",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            using (SqlConnection conn = new SqlConnection(connectionString))
            {
                conn.Open();

                string query = @"
                SELECT MaTacGia, TenTacGia, MoTa
                FROM TacGia
                WHERE MaTacGia LIKE @kw OR TenTacGia LIKE @kw";

                SqlDataAdapter da = new SqlDataAdapter(query, conn);
                da.SelectCommand.Parameters.AddWithValue("@kw", "%" + keyword + "%");

                DataTable dt = new DataTable();
                da.Fill(dt);

                dgvTacGia.DataSource = dt;

                if (dt.Rows.Count == 0)
                {
                    MessageBox.Show("Không tìm thấy kết quả!", "Thông báo",
                        MessageBoxButtons.OK, MessageBoxIcon.Information);
                }
            }
        }

        private void btnAll_Click(object sender, EventArgs e)
        {
            LoadTacGia();
        }
    }
}
