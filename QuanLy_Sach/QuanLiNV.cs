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
using DevExpress.XtraBars.Commands.Internal;

namespace QuanLy_Sach
{
    public partial class QuanLiNV : UserControl
    {
        public event Action OnBack;
        Database db = new Database();
        public QuanLiNV()
        {
            InitializeComponent();
            dgvNV.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dgvNV.MultiSelect = false;


            dgvNV.ReadOnly = true;

            dgvNV.DefaultCellStyle.SelectionBackColor = Color.FromArgb(30, 144, 255);
            dgvNV.DefaultCellStyle.SelectionForeColor = Color.White;

            dgvNV.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dgvNV.MultiSelect = false;


            dgvNV.ReadOnly = true;

            dgvNV.DefaultCellStyle.SelectionBackColor = Color.FromArgb(30, 144, 255);
            dgvNV.DefaultCellStyle.SelectionForeColor = Color.White;
        }
        void LoadNhanVien()
        {
            string query = @"SELECT nv.MaNV,nv.HoTen, nv.ChucVu,nv.MaTK,q.TenQuyen   AS Quyen 
                             FROM NhanVien nv
                             LEFT JOIN Quyen q ON nv.MaQuyen = q.MaQuyen";
            dgvNV.DataSource = db.GetData(query);
            dgvNV.Columns["MaNV"].HeaderText = "Mã NV";
            dgvNV.Columns["HoTen"].HeaderText = "Họ Tên";
            dgvNV.Columns["ChucVu"].HeaderText = "Chức Vụ";
            dgvNV.Columns["MaTK"].HeaderText = "Mã TK";
            dgvNV.Columns["Quyen"].HeaderText = "Quyền";
            dgvNV.ThemeStyle.HeaderStyle.Height = 50;
        }
        void LoadQuyen()
        {
            string query= "SELECT MaQuyen, TenQuyen FROM Quyen";
            DataTable dt = db.GetData(query);

            cboQuyen.DataSource = dt;
            cboQuyen.DisplayMember = "TenQuyen";  
            cboQuyen.ValueMember = "MaQuyen";
        }
        private void QuanLiNV_Load(object sender, EventArgs e)
        {
            LoadNhanVien();
            LoadQuyen();
            txtMaNV.ReadOnly = true;
            txtMaTK.ReadOnly = true;

        }

        string GenerateMaNV()
        {
            string query = "SELECT TOP 1 MaNV FROM NhanVien ORDER BY CAST(SUBSTRING(MaNV, 3, LEN(MaNV)) AS INT) DESC";
            DataTable dt = db.GetData(query);

            if (dt.Rows.Count == 0)
            {
                return "NV1";
            }

            string lastMa = dt.Rows[0][0].ToString();
            int number = int.Parse(lastMa.Substring(2));
            number++;

            return "NV" + number.ToString();
        }
        private void btnThem_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(txtName.Text) || string.IsNullOrWhiteSpace(txtChucVu.Text))
            {
                MessageBox.Show("Vui lòng điền đầy đủ thông tin!");
                return;
            }
            string maNV = GenerateMaNV();
            string maTK = "TK" + DateTime.Now.Ticks.ToString().Substring(10);
            string query = @"INSERT INTO NhanVien(MaNV, HoTen, ChucVu, MaTK, MaQuyen)
                 VALUES (@maNV, @hoTen, @chucVu, @maTK, @maQuyen)";


            SqlParameter[] pr =
            {
                new SqlParameter("@maNV", maNV),
                new SqlParameter("@hoTen", txtName.Text),
                new SqlParameter("@chucVu", txtChucVu.Text),
                new SqlParameter("@maTK", maTK),
                new SqlParameter("@maQuyen", cboQuyen.SelectedValue)  
            };

            db.Execute(query, pr);

            MessageBox.Show("Thêm nhân viên thành công!");
            LoadNhanVien();
        }


        private void btnSua_Click(object sender, EventArgs e)
        {
            string updateNV = @"UPDATE NhanVien
                 SET HoTen = @hoTen,
                     ChucVu = @chucVu,
                     MaTK = @maTK,
                     MaQuyen = @maQuyen
                 WHERE MaNV = @maNV";

            string updateTK = @"UPDATE TaiKhoan
                                SET MaQuyen = @maQuyen
                                WHERE MaTK = @maTK";

            SqlParameter[] pr =
                    {
                            new SqlParameter("@hoTen", txtName.Text),
                            new SqlParameter("@chucVu", txtChucVu.Text),
                            new SqlParameter("@maTK", txtMaTK.Text),
                            new SqlParameter("@maQuyen", cboQuyen.SelectedValue),
                            new SqlParameter("@maNV", txtMaNV.Text)
                     };
            SqlParameter[] prTK =
   {
        new SqlParameter("@maQuyen", cboQuyen.SelectedValue),
        new SqlParameter("@maTK", txtMaTK.Text)
    };

            db.Execute(updateNV, pr);
            db.Execute(updateTK, prTK);
            MessageBox.Show("Cập nhật nhân viên thành công!");
            LoadNhanVien();
        }

        private void btnXoa_Click(object sender, EventArgs e)
        {
            if (MessageBox.Show("Bạn chắc chắn muốn xóa?", "Xác nhận", MessageBoxButtons.YesNo) == DialogResult.Yes)
            {
                string query = "DELETE FROM NhanVien WHERE MaNV = @maNV";

                SqlParameter[] pr =
                {
            new SqlParameter("@maNV", txtMaNV.Text)
        };

                db.Execute(query, pr);

                MessageBox.Show("Xóa nhân viên thành công!");
                LoadNhanVien();
            }
        }

        private void btnSearch_Click(object sender, EventArgs e)
        {
            string keyword = txtSearch.Text.Trim();
            if (keyword==null)
            {
                MessageBox.Show("Vui lòng nhập thông tin tìm kiếm!", "Cảnh Báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }   
            string query = $@"
                                SELECT nv.MaNV, nv.HoTen, nv.ChucVu, nv.MaTK, q.TenQuyen AS Quyen
                                FROM NhanVien nv
                                LEFT JOIN Quyen q ON nv.MaQuyen = q.MaQuyen
                                WHERE nv.HoTen LIKE N'%{keyword}%' OR nv.ChucVu LIKE N'%{keyword}%'";

            dgvNV.DataSource = db.GetData(query);
        }

        private void dgvNV_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex >= 0)
            {
                txtMaNV.Text = dgvNV.Rows[e.RowIndex].Cells["MaNV"].Value.ToString();
                txtName.Text = dgvNV.Rows[e.RowIndex].Cells["HoTen"].Value.ToString();
                txtChucVu.Text = dgvNV.Rows[e.RowIndex].Cells["ChucVu"].Value.ToString();
                txtMaTK.Text = dgvNV.Rows[e.RowIndex].Cells["MaTK"].Value.ToString();
                string tenQuyen = dgvNV.Rows[e.RowIndex].Cells["Quyen"].Value.ToString();

                DataTable dt = db.GetData($@"SELECT MaQuyen FROM Quyen WHERE TenQuyen = N'{tenQuyen}'");


                if (dt.Rows.Count > 0)
                    cboQuyen.SelectedValue = dt.Rows[0]["MaQuyen"].ToString();
            }

        }
        private void btnBack_Click(object sender, EventArgs e)
        {
            OnBack?.Invoke();
        }

        private void btnLamMoi_Click(object sender, EventArgs e)
        {
            txtChucVu.Clear();
            txtMaNV.Clear();
            txtMaTK.Clear();
            txtName.Clear();
            cboQuyen.SelectedIndex = 0;
            txtSearch.Clear();
            LoadNhanVien();
        }

        private void btnTKMoi_Click(object sender, EventArgs e)
        {
            this.Hide();
            AddAcountForm addAcountForm = new AddAcountForm();
            addAcountForm.ShowDialog();
            this.Show();
        }

       
        private void txtMaNV_Click(object sender, EventArgs e)
        {
            MessageBox.Show("Không được sửa mã nhân viên!", "Cảnh báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            return;
          
        }

        private void txtMaTK_Click(object sender, EventArgs e)
        {

            MessageBox.Show("Không được sửa mã tài khoản!", "Cảnh báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            return;
        }

        
    }
}
