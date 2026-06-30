    using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Data.SqlClient;
using System.Drawing;
using System.IO;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using Guna.UI2.WinForms;

namespace QuanLy_Sach
{

    public partial class ThongTinSachForm : Form
    {
        string connectionString = ConnectionString.Connection;
        string imgPath = "";
        bool isLoading = true;
        public ThongTinSachForm()
        {
            InitializeComponent();
        }
        private void ThongTinSachForm_Load(object sender, EventArgs e)
        {
            isLoading = true;
            SetUpCot();
            LoadData();
            LoadComboBox();
            LoadSearchSach();
            isLoading = false;
            btnXoa.Visible = UserPermissions.CanDeleteSach;
            btnThem.Visible = UserPermissions.CanEditSach;
        }
        public void ReloadCombobox()
        {
            LoadComboBox();
        }
        private void SetUpCot()
        {
            dgvSach.AutoGenerateColumns = false;
            dgvSach.Columns.Clear();

            dgvSach.Columns.Add(new DataGridViewTextBoxColumn()
            {
                Name="MaSach",
                HeaderText = "Mã Sách",
                DataPropertyName = "MaSach",
                Width = 100
            });
            dgvSach.Columns.Add(new DataGridViewTextBoxColumn()
            {
                Name= "TenSach",
                HeaderText = "Tên Sách",
                DataPropertyName = "TenSach",
                Width = 180
            });
            dgvSach.Columns.Add(new DataGridViewTextBoxColumn()
            {
                Name = "MaTacGia",
                HeaderText = "Mã Tác Giả",
                DataPropertyName = "MaTacGia",
                Width = 120
            });
            dgvSach.Columns.Add(new DataGridViewTextBoxColumn()
            {
                Name = "NamXB",
                HeaderText = "Năm XB",
                DataPropertyName = "NamXB",
                Width = 80

            });

            dgvSach.Columns.Add(new DataGridViewTextBoxColumn()
            {
                Name= "GiaNhap",
                HeaderText = "Giá Nhập",
                DataPropertyName = "GiaNhap",
                DefaultCellStyle = { Format = "N0" },
                Width = 100
            });
            dgvSach.Columns.Add(new DataGridViewTextBoxColumn()
            {
                Name = "GiaBan",
                HeaderText = "Giá Bán",
                DataPropertyName = "GiaBan",
                DefaultCellStyle = { Format = "N0" },
                Width = 100
            });
            dgvSach.Columns.Add(new DataGridViewTextBoxColumn()
            {
                Name = "SoLuongTon",
                HeaderText = "SL Tồn",
                DataPropertyName = "SoLuongTon",
                Width = 100
            });
            dgvSach.Columns.Add(new DataGridViewTextBoxColumn()
            {
                Name = "MaTheLoai",
                HeaderText = "Mã Thể Loại",
                DataPropertyName = "MaTheLoai",
                Width = 120
            });
            dgvSach.Columns.Add(new DataGridViewTextBoxColumn()
            {
                Name = "MaNXB",
                HeaderText = "Mã NXB",
                DataPropertyName = "MaNXB",
                Width = 100
            });
            dgvSach.Columns.Add(new DataGridViewTextBoxColumn()
            {
                Name = "MoTa",
                HeaderText = "Mô Tả",
                DataPropertyName = "MoTa",
                Width = 200
            });
  
            dgvSach.Columns.Add(new DataGridViewTextBoxColumn() 
            {
                Name = "NgayCapNhat",
                HeaderText = "Ngày Cập Nhật",
                DataPropertyName = "NgayCapNhat",
                Width = 120
            });
           
            dgvSach.ColumnHeadersDefaultCellStyle.BackColor = Color.Black;
            dgvSach.ColumnHeadersDefaultCellStyle.ForeColor = Color.White;
            dgvSach.ColumnHeadersDefaultCellStyle.Font = new Font("Segoe UI", 10, FontStyle.Bold);
            dgvSach.ColumnHeadersDefaultCellStyle.Padding = new Padding(10);
            dgvSach.EnableHeadersVisualStyles = false;

           
            dgvSach.DefaultCellStyle.Font = new Font("Segoe UI", 10, FontStyle.Regular);
            dgvSach.DefaultCellStyle.Padding = new Padding(10);
            dgvSach.RowTemplate.Height = 80;
            dgvSach.GridColor = Color.Black;
            //Click thì tất cả các dòng sẽ được chọn
            dgvSach.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            //Chỉ cho phép chọn 1 dòng 1 lần click
            dgvSach.MultiSelect = false;
            //Tự động co dãn các cột để lắp hết chiều ngang của bảng
            dgvSach.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            dgvSach.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.EnableResizing;
            dgvSach.ColumnHeadersHeight = 60;

        }
        private string GenerateMaSach()
        {
            string newMaSach = "S001"; 

            using (SqlConnection conn = new SqlConnection(connectionString))
            {
                conn.Open();

                string query = "SELECT TOP 1 MaSach FROM Sach ORDER BY MaSach DESC";
                SqlCommand cmd = new SqlCommand(query, conn);
                object result = cmd.ExecuteScalar();

                if (result != null)
                {
                    string lastMa = result.ToString(); // Ví dụ: S009

                  
                    int numberPart = int.Parse(lastMa.Substring(1)); // 9 -> 10

                    numberPart++; 

                    newMaSach = "S" + numberPart.ToString("D3");
                }
            }

            return newMaSach;
        }

        private void LoadData()
        {
            dgvSach.Rows.Clear();
            using (SqlConnection conn = new SqlConnection(connectionString))
            {
                conn.Open();
                string quenry = "SELECT * FROM Sach";
                SqlCommand cmd = new SqlCommand(quenry, conn);
                SqlDataReader reader = cmd.ExecuteReader();
                while (reader.Read())
                {
                    string maSach = reader["MaSach"].ToString();
                    string tenSach = reader["TenSach"].ToString();
                    string maTG = reader["MaTacGia"].ToString();
                    int namXB = Convert.ToInt32(reader["NamXB"]);
                    decimal giaNhap = Convert.ToDecimal(reader["GiaNhap"]) ;
                    decimal giaBan = Convert.ToDecimal(reader["GiaBan"]);
                    int soLuongTon = Convert.ToInt32(reader["SoLuongTon"]);
                    string maTL = reader["MaTheLoai"].ToString(); 
                    string maNXB = reader["MaNXB"].ToString();
                    string MoTa = reader["MoTa"].ToString();
                    DateTime NgayNhap = reader.GetDateTime(reader.GetOrdinal("NgayCapNhat"));
              
                    dgvSach.Rows.Add(maSach, tenSach, maTG, namXB, giaNhap, giaBan, soLuongTon, maTL, maNXB, MoTa, NgayNhap);
                }
            }
        }

        public void LoadComboBox()
        {
            using (SqlConnection conn = new SqlConnection(connectionString))
            {
                conn.Open();

                // ==== TÁC GIẢ ====
                DataTable dtTG = new DataTable();
                new SqlDataAdapter("SELECT MaTacGia, TenTacGia FROM TacGia ORDER BY MaTacGia", conn).Fill(dtTG);

                cboMaTG.DataSource = null;
                cboMaTG.Items.Clear();
                cboMaTG.DisplayMember = "TenTacGia";
                cboMaTG.ValueMember = "MaTacGia";
                cboMaTG.DataSource = dtTG;

                // FIX CỰC QUAN TRỌNG
                CurrencyManager cmTG = (CurrencyManager)BindingContext[cboMaTG.DataSource];
                cmTG.Refresh();  // ép DataSource cập nhật lập tức
                cboMaTG.SelectedIndex = -1; // đặt sau cùng



                DataTable dtTL = new DataTable();
                new SqlDataAdapter("SELECT MaTheLoai, TenTheLoai FROM TheLoai ORDER BY MaTheLoai", conn).Fill(dtTL);

                cboMaTL.DataSource = null;
                cboMaTL.Items.Clear();
                cboMaTL.DisplayMember = "TenTheLoai";
                cboMaTL.ValueMember = "MaTheLoai";
                cboMaTL.DataSource = dtTL;

                CurrencyManager cmTL = (CurrencyManager)BindingContext[cboMaTL.DataSource];
                cmTL.Refresh();
                cboMaTL.SelectedIndex = -1;


    
                DataTable dtNXB = new DataTable();
                new SqlDataAdapter("SELECT MaNXB, TenNXB FROM NhaXuatBan ORDER BY MaNXB", conn).Fill(dtNXB);

                cboMaNXB.DataSource = null;
                cboMaNXB.Items.Clear();
                cboMaNXB.DisplayMember = "TenNXB";
                cboMaNXB.ValueMember = "MaNXB";
                cboMaNXB.DataSource = dtNXB;

                CurrencyManager cmNXB = (CurrencyManager)BindingContext[cboMaNXB.DataSource];
                cmNXB.Refresh();
                cboMaNXB.SelectedIndex = -1;
                cboMaTG.DropDownStyle = ComboBoxStyle.DropDownList;
                cboMaTL.DropDownStyle = ComboBoxStyle.DropDownList;
                cboMaNXB.DropDownStyle = ComboBoxStyle.DropDownList;
              
                cboMaNXB.DrawMode=DrawMode.Normal;
                cboMaTG.DrawMode = DrawMode.Normal; 
                cboMaTL.DrawMode = DrawMode.Normal;
               
            }
        }




        private void LoadSearchSach()
        {
            isLoading = true;
            using (SqlConnection conn = new SqlConnection(connectionString))
            {
                conn.Open();

                DataTable dt = new DataTable();
                string sql = "SELECT MaSach, TenSach FROM Sach ORDER BY MaSach";
                new SqlDataAdapter(sql, conn).Fill(dt);

                cboSearch.DataSource = dt;
                cboSearch.DisplayMember = "TenSach";
                cboSearch.ValueMember = "MaSach";

                CurrencyManager cmSearch = (CurrencyManager)BindingContext[cboSearch.DataSource];
                cmSearch.Refresh();

                cboSearch.SelectedIndex = -1;  cboSearch.DropDownStyle = ComboBoxStyle.DropDownList;
                cboSearch.DrawMode = DrawMode.Normal;
                cboSearch.DropDownWidth = cboSearch.Width + 30;
                cboSearch.DropDownHeight = 200;
                cboSearch.MaxDropDownItems = 7;
              


            }
            isLoading = false;
        }

        private void cboSearch_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (isLoading) return;
            if (cboSearch.SelectedIndex == -1) return;

            string maSach = cboSearch.SelectedValue.ToString();

            using (SqlConnection conn = new SqlConnection(connectionString))
            {
                string sql = "SELECT * FROM Sach WHERE MaSach = @MaSach";
                SqlCommand cmd = new SqlCommand(sql, conn);
                cmd.Parameters.AddWithValue("@MaSach", maSach);

                conn.Open();
                SqlDataReader reader = cmd.ExecuteReader();

                dgvSach.Rows.Clear();

                while (reader.Read())
                {
                    string ma = reader["MaSach"].ToString();
                    string ten = reader["TenSach"].ToString();
                    string maTG = reader["MaTacGia"].ToString();
                    int namXB = Convert.ToInt32(reader["NamXB"]);
                    decimal giaNhap = Convert.ToDecimal(reader["GiaNhap"]);
                    decimal giaBan = Convert.ToDecimal(reader["GiaBan"]);
                    int ton = Convert.ToInt32(reader["SoLuongTon"]);
                    string maTL = reader["MaTheLoai"].ToString();
                    string maNXB = reader["MaNXB"].ToString();
                    string moTa = reader["MoTa"].ToString();
                    DateTime ngayCN = Convert.ToDateTime(reader["NgayCapNhat"]);

                    dgvSach.Rows.Add(ma, ten, maTG, namXB, giaNhap, giaBan, ton, maTL, maNXB, moTa, ngayCN);
                }
            }
        }
        private void btnDone_Click_1(object sender, EventArgs e)
        {
            this.Close();
        }

        private int ExcuNonQuey(string query, params SqlParameter[] parameters)
        {
            using (SqlConnection conn = new SqlConnection(connectionString))
            {
                using (SqlCommand cmd = new SqlCommand(query, conn))
                {
                    conn.Open();
                    // Thêm các tham số nếu có
                    if (parameters != null)
                    {
                        cmd.Parameters.AddRange(parameters);
                    }
                    return cmd.ExecuteNonQuery(); 
                }
            }
        }

        private void btnThem_Click_1(object sender, EventArgs e)
        {
            txtMaSach.Text = GenerateMaSach();
            string maSach = txtMaSach.Text.Trim();
            string tenSach = txtTenSach.Text.Trim();
            string maTacGia = cboMaTG.SelectedValue.ToString();
            int namXB;
            decimal GiaNhap;
            decimal GiaBan;
            int SoluongTon;
            string maTheLoai = cboMaTL.SelectedValue.ToString();
            string maNXB = cboMaNXB.SelectedValue.ToString();
            string MoTa = txtMoTa.Text.Trim();
            string anhBia = imgPath;
            DateTime ngayCapNhat = dtNgayCapNhat.Value;
            if (string.IsNullOrEmpty(tenSach))
            {
                MessageBox.Show(" tên sách không được để trống", "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
            if (!int.TryParse(txtNamXB.Text.Trim(), out namXB))
            {
                MessageBox.Show("Năm xuất bản không hợp lệ", "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
            if (!decimal.TryParse(txtGiaNhap.Text, out GiaNhap))
            {
                MessageBox.Show("Giá nhập không hợp lệ", "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
            if (!decimal.TryParse(txtGiaBan.Text, out GiaBan))
            {
                MessageBox.Show("Giá bán không hợp lệ", "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
            if (!int.TryParse(txtSoLuong.Text, out SoluongTon))
            {
                MessageBox.Show("Số lượng tồn không hợp lệ", "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
            string query = @"
                INSERT INTO Sach (MaSach, TenSach, MaTacGia, NamXB, GiaNhap, GiaBan, SoLuongTon, MaTheLoai, MaNXB, MoTa, NgayCapNhat)
                VALUES (@MaSach, @TenSach, @MaTacGia, @NamXB, @GiaNhap, @GiaBan, @SoLuongTon, @MaTheLoai, @MaNXB, @MoTa, @NgayCapNhat)";
            SqlParameter[] parameters = new SqlParameter[]
            {
                new SqlParameter("@MaSach", maSach),
                new SqlParameter("@TenSach", tenSach),
                new SqlParameter("@MaTacGia", maTacGia),
                new SqlParameter("@NamXB", namXB),
                new SqlParameter("@GiaNhap", GiaNhap),
                new SqlParameter("@GiaBan", GiaBan),
                new SqlParameter("@SoLuongTon", SoluongTon),
                new SqlParameter("@MaTheLoai", maTheLoai),
                new SqlParameter("@MaNXB", maNXB),
                new SqlParameter("@MoTa", MoTa),
                new SqlParameter("@NgayCapNhat", ngayCapNhat)
            };
            try
            {
                int RowsAffected = ExcuNonQuey(query, parameters);
                if (RowsAffected > 0)
                {
                    MessageBox.Show("Thêm sách thành công", "Thành công", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    LoadData();
                }
                else
                {
                    MessageBox.Show("Thêm sách thất bại", "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }
            catch (SqlException sqlex)
            {
               
                MessageBox.Show("Lỗi Database: " + sqlex.Message, "Lỗi SQL", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
            catch (Exception ex)
            {
                MessageBox.Show("Lỗi khi thêm sách: " + ex.Message, "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void btnXoa_Click_1(object sender, EventArgs e)
        {
            string masachXoa = txtMaSach.Text.Trim();
            DialogResult confirm = MessageBox.Show("Bạn có chắc chắn muốn xóa sách có mã: " + masachXoa + " không?", "Xác nhận xóa", MessageBoxButtons.YesNo, MessageBoxIcon.Question);
            if (confirm == DialogResult.Yes)
            {
                string query = "DELETE FROM Sach WHERE MaSach = @MaSach";
                SqlParameter parameter = new SqlParameter("@MaSach", masachXoa);
                try
                {
                    int rowsAffected = ExcuNonQuey(query, parameter);
                    if (rowsAffected > 0)
                    { 
                        MessageBox.Show("Xóa sách thành công", "Thành công", MessageBoxButtons.OK, MessageBoxIcon.Information);
                        LoadData();
                    }
                    else
                    {
                        MessageBox.Show("Xóa sách thất bại. Mã sách không tồn tại.", "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    }
                }
                catch (SqlException sqlex)
                {
                    MessageBox.Show("Lỗi Database: " + sqlex.Message, "Lỗi SQL", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
                catch (Exception ex)
                {
                    MessageBox.Show("Lỗi khi xóa sách: " + ex.Message, "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }
        }

        private void btnSua_Click_1(object sender, EventArgs e)
        {
            string maSach = txtMaSach.Text.Trim();
            string tenSach = txtTenSach.Text.Trim();
            string maTacGia = cboMaTG.SelectedValue.ToString();
            int namXB;
            decimal GiaNhap;
            decimal GiaBan;
            int SoluongTon;
            string maTheLoai = cboMaTL.SelectedValue.ToString();
            string maNXB = cboMaNXB.SelectedValue.ToString();
            string MoTa = txtMoTa.Text.Trim();
            DateTime ngayCapNhat = dtNgayCapNhat.Value;
            if (string.IsNullOrEmpty(maSach))
            {
                MessageBox.Show("Vui lòng chọn mã sách để sửa", "Cảnh Bảo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }
            if (string.IsNullOrEmpty(tenSach))
            {
                MessageBox.Show("Tên sách không được để trống", "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }

            if (!int.TryParse(txtNamXB.Text, out namXB))
            {
                MessageBox.Show("Năm xuất bản không hợp lệ.", "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }
            if (!decimal.TryParse(txtGiaNhap.Text, out GiaNhap))
            {
                MessageBox.Show("Giá nhập không hợp lệ.", "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }
           
            if (!decimal.TryParse(txtGiaBan.Text, out GiaBan) || GiaBan < GiaNhap)
            {
                MessageBox.Show("Giá bán không hợp lệ hoặc thấp hơn Giá nhập.", "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }
            if (!int.TryParse(txtSoLuong.Text, out SoluongTon))
            {
                MessageBox.Show("Số lượng không hợp lệ.", "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }
            string query = @"
                UPDATE Sach
                SET TenSach = @TenSach,
                    MaTacGia = @MaTacGia,
                    NamXB = @NamXB,
                    GiaNhap = @GiaNhap,
                    GiaBan = @GiaBan,
                    SoLuongTon = @SoLuongTon,
                    MaTheLoai = @MaTheLoai,
                    MaNXB = @MaNXB,
                    MoTa = @MoTa,
                    NgayCapNhat = @NgayCapNhat
                WHERE MaSach = @MaSach";
            SqlParameter[] parameters = new SqlParameter[]
            {

                new SqlParameter("@TenSach",tenSach),
                new SqlParameter("@MaTacGia",maTacGia),
                new SqlParameter("@NamXB",namXB),
                new SqlParameter("@GiaNhap",GiaNhap),
                new SqlParameter("@GiaBan",GiaBan),
                new SqlParameter("@SoLuongTon",SoluongTon),
                new SqlParameter("@MaTheLoai",maTheLoai),
                new SqlParameter("@MaNXB",maNXB),
                new SqlParameter("@MoTa",MoTa),
                new SqlParameter("@NgayCapNhat",ngayCapNhat),
                 new SqlParameter("@MaSach",txtMaSach.Text.Trim())

            };
                try
                {
                    int RowsAffected = ExcuNonQuey(query, parameters);
                    if (RowsAffected > 0)
                    {
                        MessageBox.Show("Cập nhật sách thành công", "Thành công", MessageBoxButtons.OK, MessageBoxIcon.Information);
                        LoadData();
                    }
                    else
                    {
                        MessageBox.Show("Cập nhật sách thất bại. Vui lòng kiểm tra lại mã sách.", "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    }
                }
                catch (SqlException sqlex)
                {
                    
                    MessageBox.Show("Lỗi Database: " + sqlex.Message, "Lỗi SQL", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
                catch (Exception ex)
                {
                    MessageBox.Show("Lỗi khi cập nhật sách: " + ex.Message, "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
        }

      

        private void dgvSach_CellClick_1(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex >= 0)
            {

                DataGridViewRow row = dgvSach.Rows[e.RowIndex];
                txtMaSach.Text = row.Cells["MaSach"].Value.ToString();
                txtTenSach.Text = row.Cells["TenSach"].Value.ToString();
                txtNamXB.Text = row.Cells["NamXB"].Value.ToString();
                txtGiaNhap.Text = row.Cells["GiaNhap"].Value.ToString();
                txtGiaBan.Text = row.Cells["GiaBan"].Value.ToString();
                txtSoLuong.Text = row.Cells["SoLuongTon"].Value.ToString();
                txtMoTa.Text = row.Cells["MoTa"].Value.ToString();
                if (row.Cells["MaTacGia"].Value != DBNull.Value)
                    cboMaTG.SelectedValue = row.Cells["MaTacGia"].Value;

                if (row.Cells["MaTheLoai"].Value != DBNull.Value)
                    cboMaTL.SelectedValue = row.Cells["MaTheLoai"].Value;

                if (row.Cells["MaNXB"].Value != DBNull.Value)
                    cboMaNXB.SelectedValue = row.Cells["MaNXB"].Value;

                if (DateTime.TryParse(row.Cells["NgayCapNhat"].Value.ToString(), out DateTime ngayCN))
                {
                    dtNgayCapNhat.Value = ngayCN;
                }
                      
                txtMaSach.ReadOnly = true;
                btnThem.Enabled = false;
                btnXoa.Enabled = true;
                btnSua.Enabled = true;
            }
        }

        private void btnNew_Click(object sender, EventArgs e)
        {
            LoadData();
            LoadSearchSach();
            LoadComboBox();

            cboSearch.SelectedIndex = -1;
            txtMaSach.ReadOnly = true;
            txtTenSach.Clear();
            txtSoLuong.Clear();
            txtGiaBan.Clear();
            txtGiaNhap.Clear();
            txtMoTa.Clear();
            txtNamXB.Clear();
            cboMaTL.SelectedIndex = -1;
            cboMaTG.SelectedIndex = -1;
            cboMaNXB.SelectedIndex = -1;
            btnThem.Enabled = true;
            btnSua.Enabled = false;
            btnXoa.Enabled = false;
        }
        private void btnDone_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        private void txtMaSach_Click(object sender, EventArgs e)
        {
            MessageBox.Show("Mã sinh tự động không được nhập thủ công!", "Cảnh Báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            return;
        }

      

        private void ThongTinSachForm_FormClosed(object sender, FormClosedEventArgs e)
        {
            EventCenter.OnAuthorUpdated -= () => LoadComboBox();
            EventCenter.OnCategoryUpdated -= () => LoadComboBox();
        }

       
    }
}
