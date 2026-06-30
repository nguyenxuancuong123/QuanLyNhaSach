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
    public partial class QuanLyMuonTraSach : UserControl
    {
        string connectionString = ConnectionString.Connection;
        SachDTO sachDTO;
        public event Action OnBack;
        public QuanLyMuonTraSach()
        {
            InitializeComponent();
            LoadSach();
            dgvSach.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dgvSach.MultiSelect = false;


            dgvSach.ReadOnly = true;

            dgvSach.DefaultCellStyle.SelectionBackColor = Color.FromArgb(30, 144, 255);
            dgvSach.DefaultCellStyle.SelectionForeColor = Color.White;

        }

        private void QuanLyMuonTraSach_Load(object sender, EventArgs e)
        {

        }
        private void LoadSach(string search = "")
        { 
            using (SqlConnection conn = new SqlConnection(connectionString))
            {
                conn.Open();
                // Lấy tất cả cột từ bảng Sach
                string query = "SELECT MaSach, TenSach, MaTacGia, NamXB, GiaNhap, GiaBan, SoLuongTon, MaTheLoai, MaNXB, MoTa, AnhBia, NgayCapNhat FROM Sach";

                // Thêm điều kiện tìm kiếm nếu cần
                if (!string.IsNullOrEmpty(search))
                {
                    query += " WHERE TenSach LIKE @search OR MaSach LIKE @search";
                }

                using (SqlCommand cmd = new SqlCommand(query, conn))
                {
                    if (!string.IsNullOrEmpty(search))
                        cmd.Parameters.AddWithValue("@search", "%" + search + "%");

                    SqlDataAdapter da = new SqlDataAdapter(cmd);
                    DataTable dt = new DataTable();
                    da.Fill(dt);

                    dgvSach.DataSource = dt;

                    // Tùy chỉnh hiển thị cột
                    dgvSach.Columns["MoTa"].Visible = false; // ẩn nếu quá dài
                    dgvSach.Columns["AnhBia"].Visible = false; // ẩn đường dẫn ảnh
                    dgvSach.ThemeStyle.HeaderStyle.Height = 50;

                    dgvSach.Columns["MaSach"].HeaderText = "Mã Sách";
                    dgvSach.Columns["TenSach"].HeaderText = "Tên Sách";
                    dgvSach.Columns["MaTacGia"].HeaderText = "Tác Giả";
                    dgvSach.Columns["NamXB"].HeaderText = "Năm Xuất Bản";
                    dgvSach.Columns["GiaNhap"].HeaderText = "Giá Nhập";
                    dgvSach.Columns["GiaBan"].HeaderText = "Giá Bán";
                    dgvSach.Columns["SoLuongTon"].HeaderText = "Số Lượng Tồn";
                    dgvSach.Columns["MaTheLoai"].HeaderText = "Thể Loại";
                    dgvSach.Columns["MaNXB"].HeaderText = "Nhà Xuất Bản";
                    dgvSach.Columns["NgayCapNhat"].HeaderText = "Ngày Cập Nhật";
                }
            }
        }

        private void guna2Button2_Click(object sender, EventArgs e)
        {
            this.Hide();
            TrangChuForm trangChuForm = new TrangChuForm();
            trangChuForm.ShowDialog();
        }

        private void btnSearch_Click(object sender, EventArgs e)
        {
            LoadSach(txtSearchSach.Text.Trim());
        }

        private void btnMuon_Click(object sender, EventArgs e)
        {
            if (sachDTO == null)
            {
                MessageBox.Show("Vui lòng chọn sách trước!");
                return;
            }
            if(sachDTO.SoLuongTon==0)
            {
                MessageBox.Show("Không còn sách để chọn!", "Cảnh Báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }    
            DataGridViewRow r = dgvSach.SelectedRows[0];

            SachDTO sach = new SachDTO()
            {
                MaSach = r.Cells["MaSach"].Value.ToString(),
                TenSach = r.Cells["TenSach"].Value.ToString(),
              
                NamXB = Convert.ToInt32(r.Cells["NamXB"].Value),
                GiaNhap = Convert.ToDecimal(r.Cells["GiaNhap"].Value),
                GiaBan = Convert.ToDecimal(r.Cells["GiaBan"].Value),
                SoLuongTon = Convert.ToInt32(r.Cells["SoLuongTon"].Value),
                MaTheLoai = r.Cells["MaTheLoai"].Value.ToString(),
                MaNXB = r.Cells["MaNXB"].Value.ToString(),
                MoTa = r.Cells["MoTa"].Value.ToString(),
                AnhBia = r.Cells["AnhBia"].Value.ToString(),
                NgayCapNhat = Convert.ToDateTime(r.Cells["NgayCapNhat"].Value)
            };

            MuonSachForm muonSach = new MuonSachForm(sach);
            muonSach.ShowDialog();
        }

        private void dgvSach_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex < 0) return;

            DataGridViewRow row = dgvSach.Rows[e.RowIndex];

            sachDTO = new SachDTO()
            {
                MaSach = row.Cells["MaSach"].Value.ToString(),
                TenSach = row.Cells["TenSach"].Value.ToString(),
                SoLuongTon = int.Parse(row.Cells["SoLuongTon"].Value.ToString()),
                MaTacGia = row.Cells["MaTacGia"].Value.ToString(),
                MaTheLoai = row.Cells["MaTheLoai"].Value.ToString(),
                MaNXB = row.Cells["MaNXB"].Value.ToString()
            };
        }

        private void guna2Button1_Click(object sender, EventArgs e)
        {
            TraSachForm traSach=new TraSachForm();
            traSach.ShowDialog();
        }

        private void btnNew_Click(object sender, EventArgs e)
        {
            LoadSach();
            txtSearchSach.Clear();
            txtSearchSach.Text.Trim();
        }

        private void btnClose_Click(object sender, EventArgs e)
        {
            OnBack?.Invoke();
        }
    }
}
