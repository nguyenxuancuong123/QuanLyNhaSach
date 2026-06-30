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
    public partial class ChiTietPhieuNhapForm : Form
    {
        string connectionString = ConnectionString.Connection;
        string MaPN;
        private void ChiTietPhieuNhapForm_Load(object sender, EventArgs e)
        {
            dgvSanPham.ThemeStyle.HeaderStyle.Height = 40;
        }
        public ChiTietPhieuNhapForm(string MaPN)
        {
            InitializeComponent();
            this.MaPN= MaPN;
            LoadThongTinPhieuNhap();
            LoadSach();
            LoadChiTiet();
            dgvSanPham.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dgvSanPham.MultiSelect = false;


            dgvSanPham.ReadOnly = true;

            dgvSanPham.DefaultCellStyle.SelectionBackColor = Color.FromArgb(30, 144, 255);
            dgvSanPham.DefaultCellStyle.SelectionForeColor = Color.White;

        }
        void LoadThongTinPhieuNhap()
        {
            using (SqlConnection conn = new SqlConnection(connectionString))
            {
                string sql = @"SELECT pn.MaPN, nv.HoTen, pn.NgayNhap, pn.TongTien
                       FROM PhieuNhap pn
                       JOIN NhanVien nv ON pn.MaNV = nv.MaNV
                       WHERE pn.MaPN = @MaPN";

                SqlCommand cmd = new SqlCommand(sql, conn);
                cmd.Parameters.AddWithValue("@MaPN", MaPN);

                conn.Open();
                SqlDataReader r = cmd.ExecuteReader();
                if (r.Read())
                {
                    txtMaPN.Text = r["MaPN"].ToString();
                    txtNV.Text = r["HoTen"].ToString();
                    txtNgayNhap.Text = Convert.ToDateTime(r["NgayNhap"]).ToString("yyyy-MM-dd");
                    txtTongTien.Text = r["TongTien"].ToString();
                }
            }
        }
        void LoadSach()
        {
            using (SqlConnection conn = new SqlConnection(connectionString))
            {
                string sql = "SELECT MaSach, TenSach FROM Sach";
                SqlDataAdapter da = new SqlDataAdapter(sql, conn);
                DataTable dt = new DataTable();
                da.Fill(dt);

                cboSach.DataSource = dt;
                cboSach.DisplayMember = "TenSach";
                cboSach.ValueMember = "MaSach";
            }
        }
        void LoadChiTiet()
        {
            using (SqlConnection conn = new SqlConnection(connectionString))
            {
                string sql = @"SELECT ctpn.MaSach, s.TenSach, ctpn.SoLuong, ctpn.DonGia,
                          (ctpn.SoLuong * ctpn.DonGia) AS ThanhTien
                       FROM ChiTietPhieuNhap ctpn
                       JOIN Sach s ON ctpn.MaSach = s.MaSach
                       WHERE ctpn.MaPN = @MaPN";

                SqlCommand cmd = new SqlCommand(sql, conn);
                cmd.Parameters.AddWithValue("@MaPN", MaPN);

                SqlDataAdapter da = new SqlDataAdapter(cmd);
                DataTable dt = new DataTable();
                da.Fill(dt);

               dgvSanPham.DataSource = dt;
            }

        }
        decimal LayDonGia(string maSach)
        {
            using (SqlConnection conn = new SqlConnection(connectionString))
            {
                string sql = "SELECT GiaNhap FROM Sach WHERE MaSach=@MaSach";
                SqlCommand cmd = new SqlCommand(sql, conn);
                cmd.Parameters.AddWithValue("@MaSach", maSach);

                conn.Open();
                object result = cmd.ExecuteScalar();
                if (result != null)
                    return Convert.ToDecimal(result);
            }
            return 0;
        }

        void CapNhatTongTien(SqlConnection conn, SqlTransaction trans)
        { 
            string sql = @"UPDATE PhieuNhap 
                       SET TongTien = ISNULL((SELECT SUM(SoLuong * DonGia) 
                                             FROM ChiTietPhieuNhap WHERE MaPN=@MaPN),0)
                       WHERE MaPN=@MaPN";

            SqlCommand cmd = new SqlCommand(sql, conn, trans);
            cmd.Parameters.AddWithValue("@MaPN", MaPN);
            cmd.ExecuteNonQuery();
        }


        private void btnThem_Click(object sender, EventArgs e)
        {
            // Validate
            if (cboSach.SelectedValue == null)
            {
                MessageBox.Show("Chọn sách!");
                return;
            }
            if (!int.TryParse(txtSoLuong.Text, out int sl) || sl <= 0)
            {
                MessageBox.Show("Số lượng phải là số nguyên dương!");
                return;
            }
            string maSach = cboSach.SelectedValue.ToString();
            decimal dg = LayDonGia(maSach);

            if (dg == 0)
            {
                MessageBox.Show("Không tìm thấy đơn giá cho sách này!");
                return;
            }

            using (SqlConnection conn = new SqlConnection(connectionString))
            {
                conn.Open();
                SqlTransaction trans = conn.BeginTransaction();
                try
                {
                    // Nếu đã tồn tại dòng (MaPN, MaSach) thì cập nhật số lượng + đơn giá (hoặc cộng SL)
                    string checkSql = "SELECT SoLuong FROM ChiTietPhieuNhap WHERE MaPN=@MaPN AND MaSach=@MaSach";
                    SqlCommand cmdCheck = new SqlCommand(checkSql, conn, trans);
                    cmdCheck.Parameters.AddWithValue("@MaPN", MaPN);
                    cmdCheck.Parameters.AddWithValue("@MaSach", maSach);
                    object exist = cmdCheck.ExecuteScalar();

                    if (exist != null) 
                    {
                        int existingSL = Convert.ToInt32(exist);
                        string updateSql = @"UPDATE ChiTietPhieuNhap 
                                         SET SoLuong = SoLuong + @SL, DonGia = @DG
                                         WHERE MaPN=@MaPN AND MaSach=@MaSach";
                        SqlCommand cmdUpd = new SqlCommand(updateSql, conn, trans);
                        cmdUpd.Parameters.AddWithValue("@SL", sl);
                        cmdUpd.Parameters.AddWithValue("@DG", dg);
                        cmdUpd.Parameters.AddWithValue("@MaPN", MaPN);
                        cmdUpd.Parameters.AddWithValue("@MaSach", maSach);
                        cmdUpd.ExecuteNonQuery();
                    }
                    else
                    {
                        string insertSql = @"INSERT INTO ChiTietPhieuNhap (MaPN, MaSach, SoLuong, DonGia)
                                         VALUES (@MaPN, @MaSach, @SoLuong, @DonGia)";
                        SqlCommand cmdIns = new SqlCommand(insertSql, conn, trans);
                        cmdIns.Parameters.AddWithValue("@MaPN", MaPN);
                        cmdIns.Parameters.AddWithValue("@MaSach", maSach);
                        cmdIns.Parameters.AddWithValue("@SoLuong", sl);
                        cmdIns.Parameters.AddWithValue("@DonGia", dg);
                        cmdIns.ExecuteNonQuery();
                    }

                    // Cập nhật tồn kho: tăng SoLuongTon
                    string updateTon = "UPDATE Sach SET SoLuongTon = ISNULL(SoLuongTon,0) + @SL WHERE MaSach = @MaSach";
                    SqlCommand cmdUpdateTon = new SqlCommand(updateTon, conn, trans);
                    cmdUpdateTon.Parameters.AddWithValue("@SL", sl);
                    cmdUpdateTon.Parameters.AddWithValue("@MaSach", maSach);
                    cmdUpdateTon.ExecuteNonQuery();

                    // Cập nhật tổng tiền PhieuNhap (trong transaction)
                    CapNhatTongTien(conn, trans);

                    trans.Commit();
                }
                catch (Exception ex)
                {
                    trans.Rollback();
                    MessageBox.Show("Lỗi khi thêm chi tiết: " + ex.Message);
                    return;
                }
            }

            LoadChiTiet();
            LoadThongTinPhieuNhap();
        }

        private void btnXoa_Click(object sender, EventArgs e)
        {
            if (dgvSanPham.SelectedRows.Count == 0) return;

            string maSach = dgvSanPham.SelectedRows[0].Cells["MaSach"].Value.ToString();

            using (SqlConnection conn = new SqlConnection(connectionString))
            {
                conn.Open();
                SqlTransaction trans = conn.BeginTransaction();
                try
                {
                    // lấy số lượng đang tồn trong chi tiết để trừ tồn kho
                    string sel = "SELECT SoLuong FROM ChiTietPhieuNhap WHERE MaPN=@MaPN AND MaSach=@MaSach";
                    SqlCommand cmdSel = new SqlCommand(sel, conn, trans);
                    cmdSel.Parameters.AddWithValue("@MaPN", MaPN);
                    cmdSel.Parameters.AddWithValue("@MaSach", maSach);
                    object o = cmdSel.ExecuteScalar();
                    int soLuongTrongCT = o != null ? Convert.ToInt32(o) : 0;

                    // xóa chi tiết
                    string sql = "DELETE FROM ChiTietPhieuNhap WHERE MaPN=@MaPN AND MaSach=@MaSach";
                    SqlCommand cmd = new SqlCommand(sql, conn, trans);
                    cmd.Parameters.AddWithValue("@MaPN", MaPN);
                    cmd.Parameters.AddWithValue("@MaSach", maSach);
                    cmd.ExecuteNonQuery();

                    // trừ tồn kho
                    string updateTon = "UPDATE Sach SET SoLuongTon = ISNULL(SoLuongTon,0) - @SL WHERE MaSach = @MaSach";
                    SqlCommand cmdUpdateTon = new SqlCommand(updateTon, conn, trans);
                    cmdUpdateTon.Parameters.AddWithValue("@SL", soLuongTrongCT);
                    cmdUpdateTon.Parameters.AddWithValue("@MaSach", maSach);
                    cmdUpdateTon.ExecuteNonQuery();

                    // cập nhật tổng
                    CapNhatTongTien(conn, trans);

                    trans.Commit();
                }
                catch (Exception ex)
                {
                    trans.Rollback();
                    MessageBox.Show("Lỗi khi xóa chi tiết: " + ex.Message);
                    return;
                }
            }

            LoadChiTiet();
            LoadThongTinPhieuNhap();
        }

        private void guna2Button2_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        private void cboSach_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (cboSach.SelectedValue == null) return;

            string maSach = cboSach.SelectedValue.ToString();
            decimal donGia = LayDonGia(maSach);

            txtDonGia.Text = donGia.ToString("N0");   
            txtDonGia.ReadOnly = true;               
        }

        private void txtMaPN_Click(object sender, EventArgs e)
        {
            MessageBox.Show("Mã phiếu nhập không thể thay đổi!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Information);
            return;
        }
    }
}
