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
    public partial class ThemPhieuNhapForm : Form
    {
        string connectionString = ConnectionString.Connection;
        public string MaPN { get; private set; }
        public ThemPhieuNhapForm()
        {
            InitializeComponent();
        }
        private void ThemPhieuNhapForm_Load(object sender, EventArgs e)
        {
            LoadNhanVien();
            txtPN.Text = SinhMaPhieuNhap();
            txtPN.ReadOnly = true;  
        }
        string SinhMaPhieuNhap()
        {
            using (SqlConnection conn = new SqlConnection(connectionString))
            {
                string sql = "SELECT TOP 1 MaPN FROM PhieuNhap ORDER BY MaPN DESC";
                SqlCommand cmd = new SqlCommand(sql, conn);

                conn.Open();
                object result = cmd.ExecuteScalar();

                if (result == null)
                    return "PN01";

                string last = result.ToString().Substring(2);
                int number = int.Parse(last) + 1;

                return "PN" + number.ToString("D2");
            }
        }
        void LoadNhanVien()
        {
            using (SqlConnection conn = new SqlConnection(connectionString))
            {
                string sql = "SELECT MaNV, HoTen FROM NhanVien";
                SqlDataAdapter da = new SqlDataAdapter(sql, conn);
                DataTable dt = new DataTable();
                da.Fill(dt);

                cboNV.DataSource = dt;
                cboNV.DisplayMember = "HoTen";
                cboNV.ValueMember = "MaNV";
            }
        }

        private void btnTao_Click(object sender, EventArgs e)
        {
            txtPN.Text = SinhMaPhieuNhap();
           MaPN = txtPN.Text;
            string maNV = cboNV.SelectedValue.ToString();

            using (SqlConnection conn = new SqlConnection(connectionString))
            {
                string sql = @"INSERT INTO PhieuNhap (MaPN, MaNV, NgayNhap, TongTien)
                           VALUES (@MaPN, @MaNV, GETDATE(), 0)";

                SqlCommand cmd = new SqlCommand(sql, conn);
                cmd.Parameters.AddWithValue("@MaPN", MaPN);
                cmd.Parameters.AddWithValue("@MaNV", maNV);

                conn.Open();
                cmd.ExecuteNonQuery();
            }

            MessageBox.Show("Tạo phiếu nhập thành công!");
            this.DialogResult = DialogResult.OK;
            this.Close();
        }

        private void btnHuy_Click(object sender, EventArgs e)
        {
            this.Close();
        }
    }
}
