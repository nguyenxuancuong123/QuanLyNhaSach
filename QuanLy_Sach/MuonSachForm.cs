using System;
using System.Data;
using System.Data.SqlClient;
using System.Drawing;
using System.Windows.Forms;

namespace QuanLy_Sach
{
    public partial class MuonSachForm : Form
    {
        private string connString = ConnectionString.Connection;
        SqlConnection conn;
        string currentMaPM = "";
        SachDTO sachDTO;
      
        public MuonSachForm(SachDTO sach)
        {
            InitializeComponent();
            sachDTO = sach;
            dgvPM.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dgvPM.MultiSelect = false;


            dgvPM.ReadOnly = true;

            dgvPM.DefaultCellStyle.SelectionBackColor = Color.FromArgb(30, 144, 255);
            dgvPM.DefaultCellStyle.SelectionForeColor = Color.White;
            dgvSach.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dgvSach.MultiSelect = false;


            dgvSach.ReadOnly = true;

            dgvSach.DefaultCellStyle.SelectionBackColor = Color.FromArgb(30, 144, 255);
            dgvSach.DefaultCellStyle.SelectionForeColor = Color.White;


        }

        private void OpenConn()
        {
            if (conn == null)
                conn = new SqlConnection(connString);
            if (conn.State == ConnectionState.Closed)
                conn.Open();
        }

        private void MuonSachForm_Load(object sender, EventArgs e)
        {
            LoadComboTinhTrang();
            LoadThongTinSach();
            LoadGridThongTinSach();
            LoadNhanVien();
            LoadKhachHang();
            LoadPhieuMuon();
            dgvSach.ThemeStyle.HeaderStyle.Height = 40;

        }

        private void LoadComboTinhTrang()
        {
            cboTinhTrang.Items.Clear();
            cboTinhTrang.Items.Add("Đang mượn");
            cboTinhTrang.Items.Add("Đã trả");
            cboTinhTrang.Items.Add("Quá Hạn");
            cboTinhTrang.SelectedIndex = 0;
        }

        private void LoadThongTinSach()
        {
            if (sachDTO == null) return;

            txtTenSach.Text = sachDTO.TenSach;
            lblSoLuongTon.Text = sachDTO.SoLuongTon.ToString();
        }

        private void LoadGridThongTinSach()
        {
            DataTable dt = new DataTable();
            dt.Columns.Add("MaSach");
            dt.Columns.Add("TenSach");
            dt.Columns.Add("SoLuongTon");

            DataRow r = dt.NewRow();
            r["MaSach"] = sachDTO.MaSach;
            r["TenSach"] = sachDTO.TenSach;
            r["SoLuongTon"] = sachDTO.SoLuongTon;
            dt.Rows.Add(r);

            dgvSach.DataSource = dt;
        }

        private void LoadNhanVien()
        {
            OpenConn();
            SqlDataAdapter da = new SqlDataAdapter("SELECT MaNV,HoTen FROM NhanVien", conn);
            DataTable dt = new DataTable();
            da.Fill(dt);
            cboNV.DataSource = dt;
            cboNV.DisplayMember = "HoTen";
            cboNV.ValueMember = "MaNV";
        }

        private void LoadKhachHang()
        {
            OpenConn();
            SqlDataAdapter da = new SqlDataAdapter("SELECT MaKH,HoTen FROM KhachHang", conn);
            DataTable dt = new DataTable();
            da.Fill(dt);
            cboMaKH.DataSource = dt;
            cboMaKH.DisplayMember = "HoTen";
            cboMaKH.ValueMember = "MaKH";
        }

        // Tạo mã tự động
        private string TaoMaPM()
        {
            using (var conn = new SqlConnection(connString))
            {
                conn.Open();
                string sql = "SELECT ISNULL(MAX(CAST(SUBSTRING(MaPM, 3, 10) AS INT)),0) FROM PhieuMuon";
                SqlCommand cmd = new SqlCommand(sql, conn);
                int next = Convert.ToInt32(cmd.ExecuteScalar()) + 1;
                return "PM" + next.ToString("0000");
            }
        }

        private void LoadPhieuMuon()
        {
            OpenConn();
            string sql = @"SELECT pm.MaPM, nv.HoTen AS TenNV, ctp.MaSach, s.TenSach,
                           kh.HoTen AS TenKhach, ctp.SoLuong, 
                           pm.NgayMuon, pm.NgayHenTra, pm.TrangThai
                           FROM PhieuMuon pm
                           JOIN ChiTietPhieuMuon ctp ON pm.MaPM = ctp.MaPM
                           JOIN Sach s ON ctp.MaSach = s.MaSach
                           JOIN NhanVien nv ON pm.MaNV = nv.MaNV
                           JOIN KhachHang kh ON pm.MaKH = kh.MaKH
                           ORDER BY pm.MaPM DESC";

            SqlDataAdapter da = new SqlDataAdapter(sql, conn);
            DataTable dt = new DataTable();
            da.Fill(dt);
            dgvPM.DataSource = dt;
            dgvPM.ThemeStyle.HeaderStyle.Height = 40;
        }
        private bool KiemtrakhachangCoQuaHan(string maKH)
        {
            using (SqlConnection conn = new SqlConnection(connString))
            {
                conn.Open();
                string query = @"
            SELECT COUNT(*) 
            FROM PhieuMuon
            WHERE MaKH = @MaKH AND TrangThai = N'Quá hạn'";

                using (SqlCommand cmd = new SqlCommand(query, conn))
                {
                    cmd.Parameters.AddWithValue("@MaKH", maKH);
                    int soPhieuQuaHan = (int)cmd.ExecuteScalar();

                    return soPhieuQuaHan > 0;   
                }
            }
        }
        private void btnThemMuon_Click(object sender, EventArgs e)
        {
            if (sachDTO == null)
            {
                MessageBox.Show("Không có thông tin sách!", "Lỗi");
                return;
            }
            if (!int.TryParse(txtSoLuongMuon.Text, out int soLuongMuon) || soLuongMuon <= 0)
            {
                MessageBox.Show("Số lượng mượn phải là số nguyên > 0!", "Lỗi");
                return;
            }

            int soLuongTon = sachDTO.SoLuongTon;

            if (soLuongMuon > soLuongTon)
            {
                MessageBox.Show($"Không đủ sách trong kho!\nTồn kho: {soLuongTon}", "Lỗi");
                return;
            }
           
            
            if(dptHanTra.Value<dptNgayMuon.Value)
            {
                MessageBox.Show("Ngày trả phải lớn hơn ngày mượn", "Cảnh Báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }
            string maKH = cboMaKH.SelectedValue.ToString();
            if (KiemtrakhachangCoQuaHan(maKH))
            {
                MessageBox.Show("Khách hàng này đang có phiếu mượn QUÁ HẠN! Không thể mượn thêm sách.",
                                "Cảnh báo",MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return; 
            }

            string maPM = TaoMaPM();

            using (SqlConnection conn = new SqlConnection(connString))
            {
                conn.Open();
                SqlTransaction tran = conn.BeginTransaction();

                try
                {
                    string sqlPM = @"
                INSERT INTO PhieuMuon (MaPM, MaNV, MaKh, NgayMuon, NgayHenTra, TrangThai)
                VALUES (@MaPM,@MaNV,@MaKH,GETDATE(),@HenTra,N'Đang mượn')";

                    SqlCommand cmdPM = new SqlCommand(sqlPM, conn, tran);
                    cmdPM.Parameters.AddWithValue("@MaPM", maPM);
                    cmdPM.Parameters.AddWithValue("@MaNV", cboNV.SelectedValue);
                    cmdPM.Parameters.AddWithValue("@MaKH", cboMaKH.SelectedValue);
                    cmdPM.Parameters.AddWithValue("@HenTra", dptHanTra.Value);
                    cmdPM.ExecuteNonQuery();
                    string sqlCT = @"
                INSERT INTO ChiTietPhieuMuon (MaPM, MaSach, SoLuong, NgayTra)
                VALUES (@MaPM, @MaSach, @SoLuong, NULL)";

                    SqlCommand cmdCT = new SqlCommand(sqlCT, conn, tran);
                    cmdCT.Parameters.AddWithValue("@MaPM", maPM);
                    cmdCT.Parameters.AddWithValue("@MaSach", sachDTO.MaSach);
                    cmdCT.Parameters.AddWithValue("@SoLuong", soLuongMuon);
                    cmdCT.ExecuteNonQuery();
                    string sqlUpdate = @"
                UPDATE Sach 
                SET SoLuongTon = SoLuongTon - @SL 
                WHERE MaSach = @MaSach";

                    SqlCommand cmdUpdate = new SqlCommand(sqlUpdate, conn, tran);
                    cmdUpdate.Parameters.AddWithValue("@SL", soLuongMuon);
                    cmdUpdate.Parameters.AddWithValue("@MaSach", sachDTO.MaSach);
                    cmdUpdate.ExecuteNonQuery();


                    tran.Commit();
                    MessageBox.Show("Mượn sách thành công!", "Thông báo");
                }
                catch (Exception ex)
                {
                    tran.Rollback();
                    MessageBox.Show("Lỗi khi mượn sách: " + ex.Message);
                }
            }

            LoadPhieuMuon();
        }
        private void btnXoa_Click(object sender, EventArgs e)
        {
            if (dgvPM.SelectedRows.Count == 0)
            {
                MessageBox.Show("Vui lòng chọn phiếu mượn để xóa!");
                return;
            }

            string maPM = dgvPM.SelectedRows[0].Cells["MaPM"].Value.ToString();
            string maSach = dgvPM.SelectedRows[0].Cells["MaSach"].Value.ToString();
            int soLuong = Convert.ToInt32(dgvPM.SelectedRows[0].Cells["SoLuong"].Value);
            string trangthai = dgvPM.SelectedRows[0].Cells["TrangThai"].Value.ToString();
           if(trangthai== "Đang mượn")
            {
                MessageBox.Show("Không thể xóa sách đang mượn!", "Cảnh Báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }    
            if (MessageBox.Show($"Bạn có chắc muốn xóa phiếu {maPM}?",
                                "Xác nhận", MessageBoxButtons.YesNo,
                                MessageBoxIcon.Warning) == DialogResult.No)
                return;

            using (SqlConnection conn = new SqlConnection(connString))
            {
                conn.Open();
                SqlTransaction tran = conn.BeginTransaction();

                try
                {
                    string sqlCT = @"DELETE FROM ChiTietPhieuMuon WHERE MaPM=@MaPM AND MaSach=@MaSach";
                    SqlCommand cmdCT = new SqlCommand(sqlCT, conn, tran);
                    cmdCT.Parameters.AddWithValue("@MaPM", maPM);
                    cmdCT.Parameters.AddWithValue("@MaSach", maSach);
                    cmdCT.ExecuteNonQuery();

                    string sqlPM = @"DELETE FROM PhieuMuon WHERE MaPM=@MaPM";
                    SqlCommand cmdPM = new SqlCommand(sqlPM, conn, tran);
                    cmdPM.Parameters.AddWithValue("@MaPM", maPM);
                    cmdPM.ExecuteNonQuery();



                    tran.Commit();
                    MessageBox.Show("Xóa phiếu mượn thành công!");
                }
                catch (Exception ex)
                {
                    tran.Rollback();
                    MessageBox.Show("Lỗi xóa: " + ex.Message);
                }
            }

            LoadPhieuMuon();
        }

        private void btnHuy_Click(object sender, EventArgs e)
        {
            this.Close();

        }
        private void dgvPM_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex < 0) return;

            DataGridViewRow r = dgvPM.Rows[e.RowIndex];

            currentMaPM = r.Cells["MaPM"].Value.ToString();


            txtTenSach.Text = r.Cells["TenSach"].Value.ToString();
            cboNV.Text = r.Cells["TenNV"].Value.ToString();
            cboMaKH.Text = r.Cells["TenKhach"].Value.ToString();
            txtSoLuongMuon.Text = r.Cells["SoLuong"].Value.ToString();

            dptNgayMuon.Value = Convert.ToDateTime(r.Cells["NgayMuon"].Value);
            dptHanTra.Value = Convert.ToDateTime(r.Cells["NgayHenTra"].Value);


            cboTinhTrang.Text = r.Cells["TrangThai"].Value.ToString();
        }


        private void btnSua_Click(object sender, EventArgs e)
        {
            if (dgvPM.SelectedRows.Count == 0)
            {
                MessageBox.Show("Vui lòng chọn phiếu mượn để sửa!");
                return;
            }

            string maPM = dgvPM.SelectedRows[0].Cells["MaPM"].Value.ToString();

            using (SqlConnection conn = new SqlConnection(connString))
            {
                conn.Open();

                int soLuongCu = Convert.ToInt32(dgvPM.SelectedRows[0].Cells["SoLuong"].Value);
                int soLuongMoi = int.Parse(txtSoLuongMuon.Text);
                int chenhlech = soLuongMoi - soLuongCu;

                string sqlUpdate = @"UPDATE Sach
                                    SET SoLuongTon = SoLuongTon - @CL
                                    WHERE MaSach = @MaSach";

                SqlCommand cmdUp = new SqlCommand(sqlUpdate, conn);
                cmdUp.Parameters.AddWithValue("@CL", chenhlech);
                cmdUp.Parameters.AddWithValue("@MaSach", dgvPM.SelectedRows[0].Cells["MaSach"].Value.ToString());
                cmdUp.ExecuteNonQuery();

                string sqlCT = @"
                                UPDATE ChiTietPhieuMuon
                                SET SoLuong = @SL
                                WHERE MaPM = @MaPM AND MaSach = @MaSach";

                SqlCommand cmdCT = new SqlCommand(sqlCT, conn);
                cmdCT.Parameters.AddWithValue("@SL", int.Parse(txtSoLuongMuon.Text));
                cmdCT.Parameters.AddWithValue("@MaPM", maPM);
                cmdCT.Parameters.AddWithValue("@MaSach", dgvPM.SelectedRows[0].Cells["MaSach"].Value.ToString());
                cmdCT.ExecuteNonQuery();


            }

            MessageBox.Show("Cập nhật phiếu mượn thành công!");
            LoadPhieuMuon();
        }

    }
}
