using System;
using System.Data;
using System.Data.SqlClient;
using System.Windows.Forms;

namespace QuanLy_Sach
{
    public partial class TraSachForm : Form
    {
        string connString = ConnectionString.Connection;
        bool isLoading = true;

        public TraSachForm()
        {
            InitializeComponent();
        }

        private void TraSachForm_Load(object sender, EventArgs e)
        {
            isLoading = true;

            LoadNhanVien();
            LoadKhach();
            LoadMaPM();

            isLoading = false;
            if (cboMaPM.Items.Count > 0)
            {
                string maPM = cboMaPM.SelectedValue.ToString();
                LoadThongTinPhieu(maPM);
                LoadChiTiet(maPM);
            }
        }


        private void LoadNhanVien()
        {
            SqlDataAdapter da = new SqlDataAdapter("SELECT MaNV,HoTen FROM NhanVien", connString);
            DataTable dt = new DataTable();
            da.Fill(dt);
            cboNV.DataSource = dt;
            cboNV.DisplayMember = "HoTen";
            cboNV.ValueMember = "MaNV";
        }

        private void LoadKhach()
        {
            SqlDataAdapter da = new SqlDataAdapter("SELECT MaKH,HoTen FROM KhachHang", connString);
            DataTable dt = new DataTable();
            da.Fill(dt);
            cboKM.DataSource = dt;
            cboKM.DisplayMember = "HoTen";
            cboKM.ValueMember = "MaKH";
        }

        private void LoadMaPM()
        {
            string sql = @"
        SELECT pm.MaPM
        FROM PhieuMuon pm
        JOIN ChiTietPhieuMuon ctp ON pm.MaPM = ctp.MaPM
        GROUP BY pm.MaPM
        HAVING COUNT(CASE WHEN ctp.NgayTra IS NULL THEN 1 END) > 0 ";

            SqlDataAdapter da = new SqlDataAdapter(sql, connString);
            DataTable dt = new DataTable();
            da.Fill(dt);

            cboMaPM.DataSource = dt;
            cboMaPM.DisplayMember = "MaPM";
            cboMaPM.ValueMember = "MaPM";
        }


        private void LoadThongTinPhieu(string maPM)
        {
            string sql = @"
                SELECT pm.MaKH, k.HoTen AS TenKhach,
                       pm.MaNV, nv.HoTen AS TenNV,
                       pm.NgayMuon, pm.NgayHenTra, pm.TrangThai
                FROM PhieuMuon pm
                JOIN KhachHang k ON pm.MaKH = k.MaKH
                JOIN NhanVien nv ON pm.MaNV = nv.MaNV
                WHERE pm.MaPM = @MaPM";

            using (SqlConnection conn = new SqlConnection(connString))
            {
                SqlCommand cmd = new SqlCommand(sql, conn);
                cmd.Parameters.AddWithValue("@MaPM", maPM);
                conn.Open();
                SqlDataReader rd = cmd.ExecuteReader();
                if (rd.Read())
                {
                    cboKM.SelectedValue = rd["MaKH"].ToString();
                    cboNV.SelectedValue = rd["MaNV"].ToString();
                    dptNgayMuon.Value = Convert.ToDateTime(rd["NgayMuon"]);
                    dptHenTra.Value = Convert.ToDateTime(rd["NgayHenTra"]);
                    cboTrangThai.Text = rd["TrangThai"].ToString();
                    string trangThai = rd["TrangThai"].ToString();
                    if (!cboTrangThai.Items.Contains("Đang mượn"))
                        cboTrangThai.Items.Add("Đang mượn");
                    if (!cboTrangThai.Items.Contains("Đã trả"))
                        cboTrangThai.Items.Add("Đã trả");

                    cboTrangThai.Text = trangThai;        // Gán trạng thái
                }
            }
        }

        private void LoadChiTiet(string maPM)
        {
            string sql = @"
                SELECT ctp.MaSach, s.TenSach, ctp.SoLuong
                FROM ChiTietPhieuMuon ctp
                JOIN Sach s ON ctp.MaSach = s.MaSach
                WHERE ctp.MaPM=@MaPM AND ctp.NgayTra IS NULL";

            SqlDataAdapter da = new SqlDataAdapter(sql, connString);
            da.SelectCommand.Parameters.AddWithValue("@MaPM", maPM);

            DataTable dt = new DataTable();
            da.Fill(dt);
            dgvCT.DataSource = dt;

            dgvCT.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            dgvCT.RowTemplate.Height = 40;
            dgvCT.ThemeStyle.HeaderStyle.Height = 40;
        }

        private void cboMaPM_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (isLoading || cboMaPM.SelectedValue == null)
                return;

            string maPM = cboMaPM.SelectedValue.ToString();
            LoadThongTinPhieu(maPM);
            LoadChiTiet(maPM);
        }


        private void btnTraSach_Click(object sender, EventArgs e)
        {
            string maPM = cboMaPM.SelectedValue.ToString();
            DateTime ngayTra = DateTime.Now;

            using (SqlConnection conn = new SqlConnection(connString))
            {
                conn.Open();
                SqlTransaction tran = conn.BeginTransaction();

                try
                {
                    // 1. Lấy ngày hẹn trả
                    string getHenTra = "SELECT NgayHenTra FROM PhieuMuon WHERE MaPM=@MaPM";
                    SqlCommand cmdHenTra = new SqlCommand(getHenTra, conn, tran);
                    cmdHenTra.Parameters.AddWithValue("@MaPM", maPM);
                    DateTime ngayHenTra = Convert.ToDateTime(cmdHenTra.ExecuteScalar());

                    // 2. Cập nhật ngày trả cho tất cả sách chưa trả
                    string sqlTra = @"
                UPDATE ChiTietPhieuMuon 
                SET NgayTra = @NgayTra 
                WHERE MaPM=@MaPM AND NgayTra IS NULL";

                    SqlCommand cmdTra = new SqlCommand(sqlTra, conn, tran);
                    cmdTra.Parameters.AddWithValue("@NgayTra", ngayTra);
                    cmdTra.Parameters.AddWithValue("@MaPM", maPM);
                    cmdTra.ExecuteNonQuery();

                    // 3. Cập nhật lại số lượng tồn
                    string sqlTon = @"
                UPDATE Sach 
                SET SoLuongTon = SoLuongTon + ctp.SoLuong
                FROM ChiTietPhieuMuon ctp 
                WHERE Sach.MaSach = ctp.MaSach AND ctp.MaPM=@MaPM";

                    SqlCommand cmdTon = new SqlCommand(sqlTon, conn, tran);
                    cmdTon.Parameters.AddWithValue("@MaPM", maPM);
                    cmdTon.ExecuteNonQuery();

                    // 4. Kiểm tra còn sách chưa trả không
                    string checkChuaTra = @"
                SELECT COUNT(*) 
                FROM ChiTietPhieuMuon 
                WHERE MaPM=@MaPM AND NgayTra IS NULL";

                    SqlCommand cmdCheck = new SqlCommand(checkChuaTra, conn, tran);
                    cmdCheck.Parameters.AddWithValue("@MaPM", maPM);
                    int conSach = (int)cmdCheck.ExecuteScalar();

                    string trangThai;

                    // 5. Quyết định trạng thái phiếu
                    if (ngayTra > ngayHenTra)
                        trangThai = "Quá hạn";
                    else if (conSach == 0)
                        trangThai = "Đã trả";
                    else
                        trangThai = "Đang mượn";

                    // 6. Cập nhật trạng thái
                    string updatePM = "UPDATE PhieuMuon SET TrangThai=@TrangThai WHERE MaPM=@MaPM";
                    SqlCommand cmdPM = new SqlCommand(updatePM, conn, tran);
                    cmdPM.Parameters.AddWithValue("@TrangThai", trangThai);
                    cmdPM.Parameters.AddWithValue("@MaPM", maPM);
                    cmdPM.ExecuteNonQuery();

                    tran.Commit();
                    MessageBox.Show($"Đã trả sách! Trạng thái phiếu: {trangThai}", "Thông báo");
                }
                catch (Exception ex)
                {
                    tran.Rollback();
                    MessageBox.Show("Lỗi khi trả sách: " + ex.Message);
                }
            }

            LoadMaPM();
            if (cboMaPM.Items.Count > 0)
                cboMaPM.SelectedIndex = 0;
        }


        private void btnNew_Click(object sender, EventArgs e)
        {
            isLoading = true;

            LoadMaPM();
            LoadKhach();
            LoadNhanVien();

            cboTrangThai.SelectedIndex = -1;
            dptNgayMuon.Value = DateTime.Now;
            dptHenTra.Value = DateTime.Now;

            dgvCT.DataSource = null;

            isLoading = false;

            MessageBox.Show("Đã làm mới!", "Thông báo");
        }

        private void guna2Button1_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        
    }
}
