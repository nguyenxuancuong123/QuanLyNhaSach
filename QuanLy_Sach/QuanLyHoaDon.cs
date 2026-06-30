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
using CrystalDecisions.CrystalReports.Engine;

namespace QuanLy_Sach
{
    public partial class QuanLyHoaDon : UserControl
    {
        string connectionString = ConnectionString.Connection;
        public event Action OnBack;


        public QuanLyHoaDon()
        {
            InitializeComponent();
            dgvHoaDon.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dgvHoaDon.MultiSelect = false;


            dgvHoaDon.ReadOnly = true;

            dgvHoaDon.DefaultCellStyle.SelectionBackColor = Color.FromArgb(30, 144, 255);
            dgvHoaDon.DefaultCellStyle.SelectionForeColor = Color.White;

            dgvChiTiet.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dgvChiTiet.MultiSelect = false;


            dgvChiTiet.ReadOnly = true;

            dgvChiTiet.DefaultCellStyle.SelectionBackColor = Color.FromArgb(30, 144, 255);
            dgvChiTiet.DefaultCellStyle.SelectionForeColor = Color.White;


        }
        private void QuanLyHoaDon_Load(object sender, EventArgs e)
        {
            dgvHoaDon.DataSource = GetHoaDon();
            dgvHoaDon.ThemeStyle.HeaderStyle.Height = 40;
            dgvChiTiet.ThemeStyle.HeaderStyle.Height = 40;
            dgvHoaDon.Columns["MaHD"].HeaderText = "Mã Hóa Đơn";
            dgvHoaDon.Columns["NgayLap"].HeaderText = "Ngày Lập";
            dgvHoaDon.Columns["TenKH"].HeaderText = "Khách Hàng";
            dgvHoaDon.Columns["TenNV"].HeaderText = "Nhân Viên";
            dgvHoaDon.Columns["TongTien"].HeaderText = "Tổng Tiền";
            dgvHoaDon.Columns["TrangThai"].HeaderText = "Trạng Thái";
            

            LoadLoaiTimKiem();
        }
        void LoadLoaiTimKiem()
        {
            List<SearchItems> list = new List<SearchItems>()
            {
                new SearchItems { Text = "Mã hóa đơn", Value = "hd.MaHD" },
                new SearchItems { Text = "Tên khách",  Value = "kh.HoTen" },
                new SearchItems{ Text = "Nhân viên",  Value = "nv.HoTen" }
            };

            cboLoai.DataSource = list;
            cboLoai.DisplayMember = "Text";
            cboLoai.ValueMember = "Value";
            cboLoai.SelectedIndex = 0;
        }
        public DataTable GetHoaDon()
        {
            using (SqlConnection conn = new SqlConnection(connectionString))
            {
                string query = @" SELECT hd.MaHD, hd.NgayLap, kh.HoTen AS TenKH,
                                nv.HoTen AS TenNV, hd.TongTien, hd.TrangThai
                                FROM HoaDon hd
                                JOIN KhachHang kh ON hd.MaKH = kh.MaKH
                                JOIN NhanVien nv ON hd.MaNV = nv.MaNV
                            ORDER BY hd.NgayLap DESC, hd.MaHD DESC";
                SqlDataAdapter da = new SqlDataAdapter(query, conn);
                DataTable dt = new DataTable();
                da.Fill(dt);
                return dt;
            }
        }
        public DataTable GetChiTiet(string MaHD)
        {
            using (SqlConnection conn = new SqlConnection(connectionString))
            {

                string query = @"SELECT ct.MaSach, s.TenSach, ct.SoLuong, ct.DonGia,(ct.SoLuong * ct.DonGia) AS ThanhTien
                                FROM ChiTietHoaDon ct
                                JOIN Sach s ON ct.MaSach = s.MaSach
                                WHERE ct.MaHD = @MaHD";

                SqlCommand cmd = new SqlCommand(query, conn);
                cmd.Parameters.AddWithValue("@MaHD", MaHD);

                SqlDataAdapter da = new SqlDataAdapter(cmd);
                DataTable dt = new DataTable();
                da.Fill(dt);
                return dt;
            }
        }

        private void btnXemCT_Click(object sender, EventArgs e)
        {
            if (dgvHoaDon.CurrentRow == null)
            {
                MessageBox.Show("Chọn hóa đơn trước!");
                return;
            }
            string MaHD = dgvHoaDon.CurrentRow.Cells["MaHD"].Value.ToString();
            dgvChiTiet.DataSource = GetChiTiet(MaHD);
            dgvChiTiet.Columns["MaSach"].HeaderText = "Mã Sách";
            dgvChiTiet.Columns["TenSach"].HeaderText = "Tên Sách";
            dgvChiTiet.Columns["SoLuong"].HeaderText = "Số Lượng";
            dgvChiTiet.Columns["DonGia"].HeaderText = "Đơn Giá";
            dgvChiTiet.Columns["ThanhTien"].HeaderText = "Thành Tiền";

            dgvChiTiet.RowTemplate.Height = 40;
            dgvChiTiet.ColumnHeadersHeight = 45;
            dgvChiTiet.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
        }
        public DataTable LocTheoNgay(DateTime from, DateTime to)
        {
            using (SqlConnection conn = new SqlConnection(connectionString))
            {
                string query = @"SELECT hd.MaHD, hd.NgayLap, kh.HoTen AS TenKH,nv.HoTen AS TenNV, hd.TongTien, hd.TrangThai
                                FROM HoaDon hd
                                JOIN KhachHang kh ON hd.MaKH = kh.MaKH
                                JOIN NhanVien nv ON hd.MaNV = nv.MaNV
                                WHERE hd.NgayLap BETWEEN @from AND @to
                               ORDER BY hd.NgayLap DESC, hd.MaHD DESC";
                SqlCommand cmd = new SqlCommand(query, conn);
                cmd.Parameters.AddWithValue("@from", from );
                cmd.Parameters.AddWithValue("@to", to);
                SqlDataAdapter da = new SqlDataAdapter(cmd);
                DataTable dt = new DataTable();
                da.Fill(dt);
                return dt;
            }
        }
        private void btnLoc_Click(object sender, EventArgs e)
        {
            dgvHoaDon.DataSource = LocTheoNgay(dtFrom.Value, dtTo.Value);
        }
        public DataTable TimHD(string key)
        {
            string column = ((SearchItems)cboLoai.SelectedItem).Value;

            using (SqlConnection conn = new SqlConnection(connectionString))
            {
                string sql = $@"
            SELECT hd.MaHD, hd.NgayLap, kh.HoTen AS TenKH,
                   nv.HoTen AS TenNV, hd.TongTien, hd.TrangThai
            FROM HoaDon hd
            JOIN KhachHang kh ON hd.MaKH = kh.MaKH
            JOIN NhanVien nv ON hd.MaNV = nv.MaNV
            WHERE {column} LIKE @kw
            ORDER BY hd.NgayLap DESC, hd.MaHD DESC
        ";

                SqlCommand cmd = new SqlCommand(sql, conn);
                cmd.Parameters.AddWithValue("@kw", "%" + key + "%");

                SqlDataAdapter da = new SqlDataAdapter(cmd);
                DataTable dt = new DataTable();
                da.Fill(dt);
                return dt;
            }
        }

        private void btnXoa_Click(object sender, EventArgs e)
        {
            if (!UserPermissions.CanDeleteHoaDon)
            {
                MessageBox.Show("Bạn không có quyền xóa hóa đơn!");
                return;
            }
            if (dgvHoaDon.CurrentRow==null)
            {
                return;
            }
            string MaHD = dgvHoaDon.CurrentRow.Cells["MaHD"].Value.ToString();
            if (MessageBox.Show("Xóa hóa đơn " + MaHD + "?",
        "Xác nhận", MessageBoxButtons.YesNo) == DialogResult.Yes)
            {
                using (SqlConnection conn = new SqlConnection(connectionString))
                {
                    conn.Open();
                    new SqlCommand("DELETE FROM ChiTietHoaDon WHERE MaHD='" + MaHD + "'", conn).ExecuteNonQuery();
                    new SqlCommand("DELETE FROM HoaDon WHERE MaHD='" + MaHD + "'", conn).ExecuteNonQuery();
                }

                dgvHoaDon.DataSource = GetHoaDon();
            }
        }

        private void btnDong_Click(object sender, EventArgs e)
        {
            OnBack?.Invoke();
        }

        private void btnTim_Click(object sender, EventArgs e)
        {
            string key = txtTimKiem.Text.Trim();

            if (string.IsNullOrWhiteSpace(key))
            {
                MessageBox.Show("Vui lòng nhập từ khóa tìm kiếm!");
                return;
            }
            DataTable dt = TimHD(key);
            if (dt.Rows.Count == 0)
            {
                string loai = ((SearchItems)cboLoai.SelectedItem).Text;
                MessageBox.Show($"Không tìm thấy kết quả phù hợp với loại tìm kiếm: {loai}!",
                                "Không tìm thấy", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

        
            dgvHoaDon.DataSource = dt;
        }


        private void btnNew_Click(object sender, EventArgs e)
        {
            dgvHoaDon.DataSource=GetHoaDon();
            dgvChiTiet.DataSource = null;
            cboLoai.SelectedIndex = -1;
            txtTimKiem.Clear();
        }
    }
       
    }
