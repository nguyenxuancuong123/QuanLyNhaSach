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
    public partial class QuanLiPhieuNhap : UserControl
    {
        string connectionString = ConnectionString.Connection;
        public string MaPN { get; private set; }
        public event Action OnBack;
        public QuanLiPhieuNhap()
        {
            InitializeComponent();
            LoadPhieuNhap();
            LoadThang();
            LoadNam();
            dgvPhieuNhap.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dgvPhieuNhap.MultiSelect = false;


            dgvPhieuNhap.ReadOnly = true;

            dgvPhieuNhap.DefaultCellStyle.SelectionBackColor = Color.FromArgb(30, 144, 255);
            dgvPhieuNhap.DefaultCellStyle.SelectionForeColor = Color.White;

        }
        void LoadPhieuNhap()
        {
            using (SqlConnection conn = new SqlConnection(connectionString))
            {
                string query = @"SELECT pn.MaPN, nv.HoTen AS NhanVien, pn.NgayNhap, pn.TongTien
                             FROM PhieuNhap pn
                             JOIN NhanVien nv ON pn.MaNV = nv.MaNV
                             ORDER BY pn.MaPN ASC";

                SqlDataAdapter da = new SqlDataAdapter(query, conn);
                DataTable dt = new DataTable();
                da.Fill(dt);

                dgvPhieuNhap.DataSource = dt;
                dgvPhieuNhap.ThemeStyle.HeaderStyle.Height = 50;
                dgvPhieuNhap.Columns["MaPN"].HeaderText = "Mã Phiếu Nhập";
                dgvPhieuNhap.Columns["NhanVien"].HeaderText = "Nhân Viên";
                dgvPhieuNhap.Columns["NgayNhap"].HeaderText = "Ngày Nhập";
                dgvPhieuNhap.Columns["TongTien"].HeaderText = "Tổng Tiền";

            }
        }

        private void btnThemPhieu_Click(object sender, EventArgs e)
        {
            ThemPhieuNhapForm f = new ThemPhieuNhapForm();

            if (f.ShowDialog() == DialogResult.OK)
            {
                string maPN = f.MaPN;
                ChiTietPhieuNhapForm ct = new ChiTietPhieuNhapForm(maPN);
                ct.ShowDialog();

                LoadPhieuNhap();
            }
        }
          
        private void btnXoa_Click(object sender, EventArgs e)
        {
            if (dgvPhieuNhap.SelectedRows.Count == 0)
            {
                MessageBox.Show("Vui lòng chọn phiếu nhập để xóa!");
                return;
            }

            string maPN = dgvPhieuNhap.SelectedRows[0].Cells["MaPN"].Value.ToString();

            using (SqlConnection conn = new SqlConnection(connectionString))
            {
                conn.Open();
                SqlTransaction trans = conn.BeginTransaction();

                try
                {
                   
                    string query = "SELECT MaSach, SoLuong FROM ChiTietPhieuNhap WHERE MaPN = @MaPN";
                    SqlCommand cmd = new SqlCommand(query, conn, trans);
                    cmd.Parameters.AddWithValue("@MaPN", maPN);
                    SqlDataReader rd = cmd.ExecuteReader();

                    List<(string MaSach, int SL)> list = new List<(string, int)>();

                    while (rd.Read())
                    {
                        list.Add((rd.GetString(0), rd.GetInt32(1)));
                    }
                    rd.Close();

                    // 2. Rollback tồn kho
                    foreach (var item in list)
                    {
                        SqlCommand cmdUpdate = new SqlCommand(
                            "UPDATE Sach " +
                            "SET SoLuongTon = SoLuongTon - @SoLuong WHERE MaSach = @MaSach",
                            conn, trans
                        );
                        cmdUpdate.Parameters.AddWithValue("@SoLuong", item.SL);
                        cmdUpdate.Parameters.AddWithValue("@MaSach", item.MaSach);
                        cmdUpdate.ExecuteNonQuery();
                    }
                    SqlCommand cmdDelete = new SqlCommand("DELETE FROM PhieuNhap WHERE MaPN = @MaPN", conn, trans);
                    cmdDelete.Parameters.AddWithValue("@MaPN", maPN);
                    cmdDelete.ExecuteNonQuery();

                    trans.Commit();
                    MessageBox.Show("Xóa phiếu nhập thành công!");
                }
                catch
                {
                    trans.Rollback();
                    MessageBox.Show("Xóa thất bại!");
                }
            }
            LoadPhieuNhap();
        }

        private void btnDetails_Click(object sender, EventArgs e)
        {
            if (dgvPhieuNhap.SelectedRows.Count == 0)
            {
                MessageBox.Show("Vui lòng chọn phiếu nhập!");
                return;
            }

            string maPN = dgvPhieuNhap.SelectedRows[0].Cells["MaPN"].Value.ToString();

            ChiTietPhieuNhapForm f = new ChiTietPhieuNhapForm(maPN);
            f.ShowDialog();
        }
        void LoadThang()
        {
            cboThang.Items.Clear();
            cboThang.Items.Add("Chọn Tháng");
            for (int i = 1; i <= 12; i++)
                cboThang.Items.Add(i.ToString());
            cboThang.SelectedIndex = 0; 
        }
        void LoadNam()
        {
            using (SqlConnection conn = new SqlConnection(connectionString))
            {
                string sql = "SELECT DISTINCT YEAR(NgayNhap) AS Nam FROM PhieuNhap ORDER BY Nam DESC";
                SqlDataAdapter da = new SqlDataAdapter(sql, conn);
                DataTable dt = new DataTable();
                da.Fill(dt);

                cboNam.Items.Clear();
                cboNam.Items.Add("Chọn Năm");

                foreach (DataRow r in dt.Rows)
                    cboNam.Items.Add(r["Nam"].ToString());

                cboNam.SelectedIndex = 0;
            }
        }

        private void btnNew_Click(object sender, EventArgs e)
        {
            cboThang.SelectedIndex = 0;
            cboNam.SelectedIndex = 0;
            LoadPhieuNhap();
        }
        void TimPhieuNhap()
        {
            string sql = @"SELECT pn.MaPN, nv.HoTen AS NhanVien, pn.NgayNhap, pn.TongTien
                   FROM PhieuNhap pn
                   JOIN NhanVien nv ON pn.MaNV = nv.MaNV
                   WHERE 1 = 1";

            List<SqlParameter> prms = new List<SqlParameter>();
            if (cboThang.SelectedIndex > 0)
            {
                sql += " AND MONTH(pn.NgayNhap) = @Thang";
                prms.Add(new SqlParameter("@Thang", int.Parse(cboThang.SelectedItem.ToString())));
            }

            // Nếu có chọn năm
            if (cboNam.SelectedIndex > 0)
            {
                sql += " AND YEAR(pn.NgayNhap) = @Nam";
                prms.Add(new SqlParameter("@Nam", int.Parse(cboNam.SelectedItem.ToString())));
            }

            using (SqlConnection conn = new SqlConnection(connectionString))
            {
                SqlCommand cmd = new SqlCommand(sql, conn);

                foreach (var p in prms)
                    cmd.Parameters.Add(p);

                SqlDataAdapter da = new SqlDataAdapter(cmd);
                DataTable dt = new DataTable();
                da.Fill(dt);

                dgvPhieuNhap.DataSource = dt;
            }
        }
        private void btnTim_Click(object sender, EventArgs e)
        {
            TimPhieuNhap();
        }

        private void btnBack_Click(object sender, EventArgs e)
        {
            OnBack?.Invoke();
        }
    }
}
