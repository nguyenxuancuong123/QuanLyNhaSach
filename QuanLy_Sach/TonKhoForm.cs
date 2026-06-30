using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Data.SqlClient;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Text.RegularExpressions;
using System.Threading.Tasks;
using System.Windows.Forms;
using System.Windows.Forms.DataVisualization.Charting;

namespace QuanLy_Sach
{
    public partial class TonKhoForm : Form
    {
        string connectionString = ConnectionString.Connection;
        public TonKhoForm()
        {
            InitializeComponent();

            LoadThang();
            LoadNam();
            this.Load += TonKhoForm_Load;
            dgvTonKho.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dgvTonKho.MultiSelect = false;


            dgvTonKho.ReadOnly = true;

            dgvTonKho.DefaultCellStyle.SelectionBackColor = Color.FromArgb(30, 144, 255);
            dgvTonKho.DefaultCellStyle.SelectionForeColor = Color.White;

        }
        private void TonKhoForm_Load(object sender, EventArgs e)
        {
            LoadThongKe();
           
        }
        private void LoadThang()
        {
            string mn = DateTime.Now.Month.ToString();
            txtThang.ReadOnly = true;
            txtThang.Text = mn;
        }
        private void LoadNam()
        {
            string mn = DateTime.Now.Year.ToString();
            txtNam.ReadOnly = true;
            txtNam.Text = mn;
        }
         int NhapTrongKy(SqlConnection conn,string Masach,int thang,int nam)
        {
            string query= @"
        SELECT ISNULL(SUM(ct.SoLuong),0)
        FROM ChiTietPhieuNhap ct
        JOIN PhieuNhap pn ON ct.MaPN = pn.MaPN
        WHERE ct.MaSach = @MaSach";
            if(thang>0)
            {
                query += " AND MONTH(pn.NgayNhap)=@thang";
            }
            if(nam>0)
            {
                query += " AND YEAR(pn.NgayNhap)=@nam";
            }
            SqlCommand cmd = new SqlCommand(query, conn);
            cmd.Parameters.AddWithValue("@MaSach", Masach);
            if (thang > 0) cmd.Parameters.AddWithValue("@thang", thang);
            if (nam > 0) cmd.Parameters.AddWithValue("@nam", nam);

            return Convert.ToInt32(cmd.ExecuteScalar());
        }
        int XuatTrongKy(SqlConnection conn, string maSach, int thang, int nam)
        {
            string sql = @"
        SELECT ISNULL(SUM(ct.SoLuong),0)
        FROM ChiTietHoaDon ct
        JOIN HoaDon hd ON ct.MaHD = hd.MaHD
        WHERE ct.MaSach = @MaSach";

            if (thang > 0) sql += " AND MONTH(hd.NgayLap) = @thang";
            if (nam > 0) sql += " AND YEAR(hd.NgayLap) = @nam";

            SqlCommand cmd = new SqlCommand(sql, conn);
            cmd.Parameters.AddWithValue("@MaSach", maSach);
            if (thang > 0) cmd.Parameters.AddWithValue("@thang", thang);
            if (nam > 0) cmd.Parameters.AddWithValue("@nam", nam);

            return Convert.ToInt32(cmd.ExecuteScalar());
        }
        void LoadChart(DataTable dt)
        {
            chartTonKho.Series.Clear();
            chartTonKho.ChartAreas.Clear();

            ChartArea area = new ChartArea("A");
            chartTonKho.ChartAreas.Add(area);

            Series s = new Series("Tồn Kho");
            s.ChartType = SeriesChartType.Column;
            s.IsValueShownAsLabel = true;

            chartTonKho.Series.Add(s);

            foreach (DataRow r in dt.Rows)
            {
                chartTonKho.Series[0].Points.AddXY(r["TenSach"], r["TonKho"]);
            }
        }

        void LoadThongKe()
        {

            DataTable dt = new DataTable();
            dt.Columns.Add("MaSach");
            dt.Columns.Add("TenSach");
            dt.Columns.Add("TonKho");

            using (SqlConnection conn = new SqlConnection(connectionString))
            {
                conn.Open();

                string sql = "SELECT MaSach, TenSach, SoLuongTon FROM Sach";
                SqlCommand cmd = new SqlCommand(sql, conn);
                SqlDataReader rd = cmd.ExecuteReader();

                DataTable dsSach = new DataTable();
                dsSach.Load(rd);

                foreach (DataRow r in dsSach.Rows)
                {
                    string ma = r["MaSach"].ToString();
                    string ten = r["TenSach"].ToString();
                    int tonDau = Convert.ToInt32(r["SoLuongTon"]);

                    dt.Rows.Add(ma, ten,tonDau);
                }
            }

            if (dt.Rows.Count == 0)
            {
                dgvTonKho.DataSource = null;
                dgvTonKho.Rows.Clear();

                chartTonKho.Series.Clear();
                chartTonKho.ChartAreas.Clear();

                MessageBox.Show("Danh sách tồn kho trống!","Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }

            // Nếu có dữ liệu → hiển thị
            dgvTonKho.DataSource = dt;
            dgvTonKho.ThemeStyle.HeaderStyle.Height = 40;

            dgvTonKho.Columns["MaSach"].HeaderText = "Mã Sách";
            dgvTonKho.Columns["TenSach"].HeaderText = "Tên Sách";
            dgvTonKho.Columns["TonKho"].HeaderText = "Tồn Kho";

            LoadChart(dt);
        }
        void LoadThongKeFull()
        {
            DataTable dt = new DataTable();
            dt.Columns.Add("MaSach");
            dt.Columns.Add("TenSach");
            dt.Columns.Add("TonKho");

            using (SqlConnection conn = new SqlConnection(connectionString))
            {
                conn.Open();

                string sql = "SELECT MaSach, TenSach, SoLuongTon FROM Sach";
                SqlCommand cmd = new SqlCommand(sql, conn);
                SqlDataReader rd = cmd.ExecuteReader();

                DataTable dsSach = new DataTable();
                dsSach.Load(rd);

                foreach (DataRow r in dsSach.Rows)
                {
                    string ma = r["MaSach"].ToString();
                    string ten = r["TenSach"].ToString();
                    int ton = Convert.ToInt32(r["SoLuongTon"]);
                    dt.Rows.Add(ma, ten, ton);
                }
            }
            dgvTonKho.DataSource = dt;
            dgvTonKho.Columns["MaSach"].HeaderText = "Mã Sách";
            dgvTonKho.Columns["TenSach"].HeaderText = "Tên Sách";
            dgvTonKho.Columns["TonKho"].HeaderText = "Tồn Kho";

            LoadChart(dt);
        }

        private void btnTim_Click(object sender, EventArgs e)
        {
            LoadThongKe();
        }
        private void btnNew_Click_1(object sender, EventArgs e)
        {
            LoadThongKeFull();
        }

        private void guna2Button1_Click(object sender, EventArgs e)
        {
            this.Close();
        }

      
    }
}
