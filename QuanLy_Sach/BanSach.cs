using System;
using System.Data;
using System.Data.SqlClient;
using System.Globalization;
using System.Linq;
using System.Windows.Forms;

namespace QuanLy_Sach
{
    public partial class BanSach : UserControl
    {
        string connectionString = ConnectionString.Connection;
        DataTable gioHang = new DataTable();
        public event Action OnBack;
        public BanSach()
        {
            InitializeComponent();
            LoadNhanvien();
            LoadSach();
            SetCotGioHang();
        }

        private void BanSach_Load(object sender, EventArgs e)
        {
            SetCotGioHang();
        }

        void SetCotGioHang()
        {
            gioHang = new DataTable();
            gioHang.Columns.Add("MaSach", typeof(string));
            gioHang.Columns.Add("TenSach", typeof(string));
            gioHang.Columns.Add("SoLuong", typeof(int));
            gioHang.Columns.Add("DonGia", typeof(decimal));
            gioHang.Columns.Add("ThanhTien", typeof(decimal));

            dgvGioHang.DataSource = gioHang;
            dgvGioHang.Columns["DonGia"].DefaultCellStyle.Format = "N0";
            dgvGioHang.Columns["ThanhTien"].DefaultCellStyle.Format = "N0";
            dgvGioHang.ThemeStyle.HeaderStyle.Height = 40;
            dgvGioHang.Columns["MaSach"].HeaderText = "Mã Sách";
            dgvGioHang.Columns["TenSach"].HeaderText = "Tên Sách";
            dgvGioHang.Columns["SoLuong"].HeaderText = "Số Lượng";
            dgvGioHang.Columns["DonGia"].HeaderText = "Đơn Giá";
            dgvGioHang.Columns["ThanhTien"].HeaderText = "Thành Tiền";

        }

        private string SinhMaTuDongMaKH()
        {
            using (SqlConnection conn = new SqlConnection(connectionString))
            {
                string query = @"SELECT TOP 1 MaKH FROM KhachHang ORDER BY MaKH DESC";
                SqlCommand cmd = new SqlCommand(query, conn);
                conn.Open();
                object rs = cmd.ExecuteScalar();
                if (rs == null)
                {
                    return "KH01";
                }
                string last = rs.ToString();
                int num = 0;
                if (last.Length >= 2 && int.TryParse(last.Substring(2), out num))
                {
                    num += 1;
                }
                else num = 1;
                return "KH" + num.ToString("D2");
            }
        }

        private string SinhMaTuDongMaHD()
        {
            using (SqlConnection conn = new SqlConnection(connectionString))
            {
                string query = @"SELECT TOP 1 MaHD FROM HoaDon ORDER BY MaHD DESC";
                SqlCommand cmd = new SqlCommand(query, conn);
                conn.Open();
                object result = cmd.ExecuteScalar();

                if (result == null)
                {
                    return "HD01";
                }
                string last = result.ToString(); 
                int number = 0;
                if (last.Length >= 2 && int.TryParse(last.Substring(2), out number))
                {
                    number += 1;
                }
                else number = 1;
                return "HD" + number.ToString("D2");
            }
        }

        private void LoadNhanvien()
        {
            try
            {
                using (SqlConnection conn = new SqlConnection(connectionString))
                {
                    string query = @"SELECT MaNV, HoTen FROM NhanVien";
                    SqlDataAdapter da = new SqlDataAdapter(query, conn);
                    DataTable dt = new DataTable();
                    da.Fill(dt);
                    cboNV.DataSource = dt;
                    cboNV.DisplayMember = "HoTen";
                    cboNV.ValueMember = "MaNV";
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Lỗi load nhân viên: " + ex.Message);
            }
        }

        private void LoadSach()
        {
            try
            {
                using (SqlConnection conn = new SqlConnection(connectionString))
                {
                    string query = @"SELECT MaSach, TenSach, GiaBan, SoLuongTon FROM Sach";
                    SqlDataAdapter da = new SqlDataAdapter(query, conn);
                    DataTable dt = new DataTable();
                    da.Fill(dt);
                    cboSach.DataSource = dt;
                    cboSach.DisplayMember = "TenSach";
                    cboSach.ValueMember = "MaSach";
                    cboSach.DropDownStyle = ComboBoxStyle.DropDownList;
                    cboSach.DrawMode = DrawMode.Normal;
                    cboSach.DropDownWidth = cboSach.Width + 30;
                    cboSach.DropDownHeight = 200;
                    cboSach.MaxDropDownItems = 7;
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Lỗi load sách: " + ex.Message);
            }
        }

        private void cboSach_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (cboSach.SelectedValue == null) return;
            try
            { 
                var row = (cboSach.SelectedItem as DataRowView);
                if (row != null)
                {
                    var giaObj = row["GiaBan"];
                    if (giaObj != DBNull.Value)
                    {
                        decimal gia = Convert.ToDecimal(giaObj);
                        txtDonGia.Text = gia.ToString("N0");
                    }
                    else
                    {
                        txtDonGia.Text = "0";
                    }
                }
                else
                {
                    // fallback: query DB
                    using (SqlConnection conn = new SqlConnection(connectionString))
                    {
                        string query = "SELECT GiaBan FROM Sach WHERE MaSach=@MaSach";
                        SqlCommand cmd = new SqlCommand(query, conn);
                        cmd.Parameters.AddWithValue("@MaSach", cboSach.SelectedValue.ToString());
                        conn.Open();
                        object result = cmd.ExecuteScalar();
                        if (result != null) txtDonGia.Text = Convert.ToDecimal(result).ToString("N0");
                    }
                }
            }
            catch
            {
                txtDonGia.Text = "0";
            }
        }

        private void TimKhachHang()
        {
            if (string.IsNullOrWhiteSpace(txtSDT.Text))
            {
                MessageBox.Show("Nhập SĐT để tìm khách");
                return;
            }
            using (SqlConnection conn = new SqlConnection(connectionString))
            {
                string query = @"SELECT MaKH, HoTen, DiaChi, Email FROM KhachHang WHERE SDT=@SDT";
                SqlCommand cmd = new SqlCommand(query, conn);
                cmd.Parameters.AddWithValue("@SDT", txtSDT.Text.Trim());
                conn.Open();
                SqlDataReader rd = cmd.ExecuteReader();

                if (rd.Read())
                {
                    txtName.Text = rd["HoTen"].ToString();
                    txtDiaChi.Text = rd["DiaChi"].ToString();
                    txtEmail.Text = rd["Email"].ToString();
                }
                else
                {
                    MessageBox.Show("Không tìm thấy khách — vui lòng nhập mới!");
                    txtName.Clear();
                    txtDiaChi.Clear();
               
                }
            }
        }

        private void btnTim_Click(object sender, EventArgs e)
        {
            TimKhachHang();
        }

        void TinhTongTien()
        {
            decimal tong = 0;
            foreach (DataRow row in gioHang.Rows)
            {
                tong += Convert.ToDecimal(row["ThanhTien"]);
            }
            txtTongTien.Text = tong.ToString("N0", CultureInfo.InvariantCulture);
        }

        private void ThemVaoGioHang()
        {
            if (string.IsNullOrWhiteSpace(txtSoLuong.Text) || !int.TryParse(txtSoLuong.Text, out int sl) || sl <= 0)
            {
                MessageBox.Show("Vui lòng nhập số lượng hợp lệ (>0).");
                return;
            }

            string donGiaRaw = txtDonGia.Text.Replace(",", "").Trim();
            if (!decimal.TryParse(donGiaRaw, out decimal gia) || gia < 0)
            {
                MessageBox.Show("Đơn giá không hợp lệ.");
                return;
            }

            string maSach = cboSach.SelectedValue?.ToString();
            string tenSach = cboSach.Text;
                    
            if (string.IsNullOrEmpty(maSach))
            {
                MessageBox.Show("Chọn sách trước khi thêm vào giỏ.");
                return;
            }

            try
            {
                using (SqlConnection conn = new SqlConnection(connectionString))
                {
                    string q = "SELECT SoLuongTon FROM Sach WHERE MaSach=@MaSach";
                    SqlCommand cmd = new SqlCommand(q, conn);
                    cmd.Parameters.AddWithValue("@MaSach", maSach);
                    conn.Open();
                    object rs = cmd.ExecuteScalar();
                    if (rs != null && int.TryParse(rs.ToString(), out int ton))
                    {
                        // tìm trong giỏ hiện tại số đã có
                        int daCo = 0;
                        foreach (DataRow r in gioHang.Rows)
                        {
                            if (r["MaSach"].ToString() == maSach)
                            {
                                daCo += Convert.ToInt32(r["SoLuong"]);
                            }
                        }
                        if (daCo + sl > ton)
                        {
                            MessageBox.Show("Không đủ tồn kho. Tồn: " + ton);
                            return;
                        }
                    }
                }
            }
            catch
            {
            }
            foreach (DataRow row in gioHang.Rows)
            {
                if (row["MaSach"].ToString() == maSach)
                {
                    int newSoLuong = Convert.ToInt32(row["SoLuong"]) + sl;
                    row["SoLuong"] = newSoLuong;
                    row["ThanhTien"] = newSoLuong * gia;
                    TinhTongTien();
                    return;
                }
            }

            decimal thanhTien = sl * gia;
            gioHang.Rows.Add(maSach, tenSach, sl, gia, thanhTien);
            TinhTongTien();
        }

       

        private void dgvGioHang_CellMouseClick(object sender, DataGridViewCellMouseEventArgs e)
        {
            if (e.Button == MouseButtons.Right && e.RowIndex >= 0)
            {
                if (MessageBox.Show("Xóa Sản Phẩm?", "Xác Nhận", MessageBoxButtons.YesNo) == DialogResult.Yes)
                {
                    gioHang.Rows.RemoveAt(e.RowIndex);
                    TinhTongTien();
                }
            }
        }

        private void ThanhToan()
        {
            if (gioHang.Rows.Count == 0)
            {
                MessageBox.Show("Giỏ hàng trống!");
                return;
            }

            string MaHD = SinhMaTuDongMaHD();
            string MaNV = (cboNV.SelectedValue != null) ? cboNV.SelectedValue.ToString() : "";
            string MaKH = "";
            using (SqlConnection conn = new SqlConnection(connectionString))
            {
                conn.Open();
                string query = "SELECT MaKH FROM KhachHang WHERE SDT=@SDT";
                SqlCommand cmd = new SqlCommand(query, conn);
                cmd.Parameters.AddWithValue("@SDT", txtSDT.Text.Trim());
                object result = cmd.ExecuteScalar();

                if (result == null)
                {
                    MaKH = SinhMaTuDongMaKH();
                    string insertKH = @"INSERT INTO KhachHang(MaKH,HoTen,SDT,DiaChi,Email)
                                        VALUES (@MaKH,@HoTen,@SDT,@DiaChi,@Email)";
                    SqlCommand cmdAdd = new SqlCommand(insertKH, conn);
                    cmdAdd.Parameters.AddWithValue("@MaKH", MaKH);
                    cmdAdd.Parameters.AddWithValue("@HoTen", txtName.Text.Trim());
                    cmdAdd.Parameters.AddWithValue("@SDT", txtSDT.Text.Trim());
                    cmdAdd.Parameters.AddWithValue("@DiaChi", txtDiaChi.Text.Trim());
                    cmdAdd.Parameters.AddWithValue("@Email",txtEmail.Text.Trim());

                    cmdAdd.ExecuteNonQuery();
                }
                else
                {
                    MaKH = result.ToString();
                }
            }
            using (SqlConnection conn = new SqlConnection(connectionString))
            {
                conn.Open();
                SqlTransaction trans = conn.BeginTransaction();
                try
                {
                    string insertHoaDon = @"INSERT INTO HoaDon(MaHD, MaNV, MaKH, NgayLap, TongTien, TrangThai)
                                            VALUES (@MaHD, @MaNV, @MaKH, GETDATE(), @Tong, N'Hoàn tất')";
                    SqlCommand cmd = new SqlCommand(insertHoaDon, conn, trans);
                    string tongRaw = txtTongTien.Text.Replace(",", "").Trim();
                    decimal tong = 0;
                    decimal.TryParse(tongRaw, out tong);

                    cmd.Parameters.AddWithValue("@MaHD", MaHD);
                    cmd.Parameters.AddWithValue("@MaNV", MaNV);
                    cmd.Parameters.AddWithValue("@MaKH", MaKH);
                    cmd.Parameters.AddWithValue("@Tong", tong);
                    cmd.ExecuteNonQuery();

                    foreach (DataRow row in gioHang.Rows)
                    {
                        string maSach = row["MaSach"].ToString();
                        int soLuong = Convert.ToInt32(row["SoLuong"]);
                        decimal dg = Convert.ToDecimal(row["DonGia"]);

                        string sqlCT = @"INSERT INTO ChiTietHoaDon(MaHD, MaSach, SoLuong, DonGia)
                                         VALUES (@MaHD, @MaSach, @SL, @DG)";
                        SqlCommand cmdCT = new SqlCommand(sqlCT, conn, trans);
                        cmdCT.Parameters.AddWithValue("@MaHD", MaHD);
                        cmdCT.Parameters.AddWithValue("@MaSach", maSach);
                        cmdCT.Parameters.AddWithValue("@SL", soLuong);
                        cmdCT.Parameters.AddWithValue("@DG", dg);
                        cmdCT.ExecuteNonQuery();
                        SqlCommand cmdUpdate = new SqlCommand(
                            "UPDATE Sach SET SoLuongTon = SoLuongTon - @SL WHERE MaSach=@MaSach",
                            conn, trans
                        );
                        cmdUpdate.Parameters.AddWithValue("@SL", soLuong);
                        cmdUpdate.Parameters.AddWithValue("@MaSach", maSach);
                        cmdUpdate.ExecuteNonQuery();
                    }

                    trans.Commit();

                    MessageBox.Show("Thanh toán thành công!");
                    XuatHoaDonForm f = new XuatHoaDonForm(MaHD);
                    f.ShowDialog();
                    gioHang.Clear();
                    TinhTongTien();
                }
                catch (Exception ex)
                {
                    trans.Rollback();
                    MessageBox.Show("Lỗi thanh toán: " + ex.Message);
                }
            }
        }

        private void btnThanhToan_Click(object sender, EventArgs e)
        {
            ThanhToan();
        }

        private void btnDong_Click(object sender, EventArgs e)
        {
            OnBack?.Invoke();
        }

        private void btnAddCart_Click(object sender, EventArgs e)
        {
            ThemVaoGioHang();
        }
        private void ClearForm()
        {
        
            txtSDT.Clear();
            txtName.Clear();
            txtDiaChi.Clear();
            txtSoLuong.Clear();
            txtEmail.Clear();
            txtDonGia.Text = "0";
            txtTongTien.Text = "0";
         
            if (cboSach.Items.Count > 0) cboSach.SelectedIndex = 0;
            if (cboNV.Items.Count > 0) cboNV.SelectedIndex = 0;

            gioHang.Clear();    
            TinhTongTien();
        }

        private void btnNew_Click(object sender, EventArgs e)
        {
            ClearForm();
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


        private void btnLuu_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(txtName.Text) && string.IsNullOrWhiteSpace(txtSDT.Text))
            {
                MessageBox.Show("Nhập ít nhất Tên hoặc SĐT để lưu khách.", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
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

                    string check = "SELECT MaKH FROM KhachHang WHERE SDT=@SDT";
                    using (SqlCommand cmdChk = new SqlCommand(check, conn))
                    {
                        cmdChk.Parameters.AddWithValue("@SDT", txtSDT.Text.Trim());
                        object r = cmdChk.ExecuteScalar();
                        if (r == null)
                        {
                            string newMa = SinhMaTuDongMaKH();

                            string insert = @"INSERT INTO KhachHang(MaKH, HoTen, SDT, DiaChi,Email)
                                      VALUES(@MaKH, @HoTen, @SDT, @DiaChi,@Email)";

                            using (SqlCommand cmdIns = new SqlCommand(insert, conn))
                            {
                                cmdIns.Parameters.AddWithValue("@MaKH", newMa);
                                cmdIns.Parameters.AddWithValue("@HoTen", txtName.Text.Trim());
                                cmdIns.Parameters.AddWithValue("@SDT", txtSDT.Text.Trim());
                                cmdIns.Parameters.AddWithValue("@DiaChi", txtDiaChi.Text.Trim());
                                cmdIns.Parameters.AddWithValue("@Email", txtEmail.Text.Trim());
                                cmdIns.ExecuteNonQuery();
                                EventCenter.CustomerUpdated();
                            }

                            MessageBox.Show("Đã lưu khách mới: " + newMa,
                                "Thành công", MessageBoxButtons.OK, MessageBoxIcon.Information);
                        }
                        else
                        {
                            string maKh = r.ToString();

                            string upd = @"UPDATE KhachHang 
                                   SET HoTen=@HoTen, DiaChi=@DiaChi ,Email=@Email
                                   WHERE MaKH=@MaKH";

                            using (SqlCommand cmdUpd = new SqlCommand(upd, conn))
                            {
                                cmdUpd.Parameters.AddWithValue("@HoTen", txtName.Text.Trim());
                                cmdUpd.Parameters.AddWithValue("@DiaChi", txtDiaChi.Text.Trim());
                                cmdUpd.Parameters.AddWithValue("@Email", txtEmail.Text.Trim());
                                cmdUpd.Parameters.AddWithValue("@MaKH", maKh);
                                cmdUpd.ExecuteNonQuery();
                                EventCenter.CustomerUpdated();

                            }

                            MessageBox.Show("Cập nhật thông tin khách: " + maKh,
                                "Thành công", MessageBoxButtons.OK, MessageBoxIcon.Information);
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Lỗi lưu khách: " + ex.Message, "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

    }
}
