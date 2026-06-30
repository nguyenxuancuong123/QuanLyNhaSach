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
    public partial class DoanhThuForm : Form
    {
        string connectionString = ConnectionString.Connection;

        public DoanhThuForm()
        {
           
            InitializeComponent();
            cboThongKe.Items.AddRange(new string[] { "Theo Ngày", "Theo Tháng", "Theo Năm" });
            cboThongKe.SelectedIndex = 0;
            dtFrom.Value = DateTime.Now.AddMonths(-1);
            dtTo.Value = DateTime.Now;
            LoadData();
            LoadChart();
            dgvThongKe.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dgvThongKe.MultiSelect = false;


            dgvThongKe.ReadOnly = true;

            dgvThongKe.DefaultCellStyle.SelectionBackColor = Color.FromArgb(30, 144, 255);
            dgvThongKe.DefaultCellStyle.SelectionForeColor = Color.White;



        }

        private void btnDong_Click(object sender, EventArgs e)
        {
            this.Close();
        }
        DataTable GetThongKeDoanhThu()
        {
            string sql = "";

            if (cboThongKe.SelectedIndex == 0) // ngày
            {
                sql = @"
            SELECT 
                CONVERT(date, hd.NgayLap) AS Ngay,
                COUNT(hd.MaHD) AS SoHoaDon,
                SUM(ct.SoLuong) AS TongSL,
                SUM(ct.SoLuong * ct.DonGia) AS DoanhThu
            FROM HoaDon hd
            JOIN ChiTietHoaDon ct ON hd.MaHD = ct.MaHD
            WHERE hd.NgayLap BETWEEN @from AND @to
            GROUP BY CONVERT(date, hd.NgayLap)
            ORDER BY Ngay ASC";
            }
            else if (cboThongKe.SelectedIndex == 1) // tháng
            {
                sql = @"
            SELECT 
                MONTH(hd.NgayLap) AS Thang,
                YEAR(hd.NgayLap) AS Nam,
                COUNT(hd.MaHD) AS SoHoaDon,
                SUM(ct.SoLuong) AS TongSL,
                SUM(ct.SoLuong * ct.DonGia) AS DoanhThu
            FROM HoaDon hd
            JOIN ChiTietHoaDon ct ON hd.MaHD = ct.MaHD
            WHERE hd.NgayLap BETWEEN @from AND @to
            GROUP BY MONTH(hd.NgayLap), YEAR(hd.NgayLap)
            ORDER BY Nam, Thang";
            }
            else // năm
            {
                sql = @"
            SELECT 
                YEAR(hd.NgayLap) AS Nam,
                COUNT(hd.MaHD) AS SoHoaDon,
                SUM(ct.SoLuong) AS TongSL,
                SUM(ct.SoLuong * ct.DonGia) AS DoanhThu
            FROM HoaDon hd
            JOIN ChiTietHoaDon ct ON hd.MaHD = ct.MaHD
            WHERE hd.NgayLap BETWEEN @from AND @to
            GROUP BY YEAR(hd.NgayLap)
            ORDER BY Nam";
            }

            using (SqlConnection conn = new SqlConnection(connectionString))
            {
                SqlCommand cmd = new SqlCommand(sql, conn);
                cmd.Parameters.AddWithValue("@from", dtFrom.Value);
                cmd.Parameters.AddWithValue("@to", dtTo.Value);

                SqlDataAdapter da = new SqlDataAdapter(cmd);
                DataTable dt = new DataTable();
                da.Fill(dt);
                return dt;
            }
           
        }


        private void btnThongKe_Click(object sender, EventArgs e)
        {
            LoadData();
            LoadChart();
        }
        private void LoadData()
        {
            DataTable dt = GetThongKeDoanhThu();
            dgvThongKe.DataSource= dt;
            if (cboThongKe.SelectedIndex == 0)   // Theo ngày
            {
                dgvThongKe.Columns["Ngay"].HeaderText = "Ngày";
                dgvThongKe.Columns["SoHoaDon"].HeaderText = "Số Hóa Đơn";
                dgvThongKe.Columns["TongSL"].HeaderText = "Tổng SL";
                dgvThongKe.Columns["DoanhThu"].HeaderText = "Doanh Thu";
            }
            else if (cboThongKe.SelectedIndex == 1)  
            {
                dgvThongKe.Columns["Thang"].HeaderText = "Tháng";
                dgvThongKe.Columns["Nam"].HeaderText = "Năm";
                dgvThongKe.Columns["SoHoaDon"].HeaderText = "Số Hóa Đơn";
                dgvThongKe.Columns["TongSL"].HeaderText = "Tổng SL";
                dgvThongKe.Columns["DoanhThu"].HeaderText = "Doanh Thu";
            }
            else  
            {
                dgvThongKe.Columns["Nam"].HeaderText = "Năm";
                dgvThongKe.Columns["SoHoaDon"].HeaderText = "Số Hóa Đơn";
                dgvThongKe.Columns["TongSL"].HeaderText = "Tổng SL";
                dgvThongKe.Columns["DoanhThu"].HeaderText = "Doanh Thu";
            }

            // Tự động co giãn
            dgvThongKe.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;

            // Chiều cao dòng
            dgvThongKe.RowTemplate.Height = 40;

            // Chiều cao header
            dgvThongKe.ColumnHeadersHeight = 45;
            dgvThongKe.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.EnableResizing;

            decimal Tongtien = 0;
            int TongSl = 0;
            int TongHD = 0;
            foreach (DataRow r in dt.Rows)
            {
                Tongtien += Convert.ToDecimal(r["DoanhThu"]);
                TongSl += Convert.ToInt32(r["TongSL"]);
                TongHD += Convert.ToInt32(r["SoHoaDon"]);
            }

            lblTongDT.Text = Tongtien.ToString("N0") + " VNĐ";
            lblTongSLB.Text = TongSl.ToString();
            lblTongHD.Text = TongHD.ToString();
        }
        void LoadChart()
        {
            DataTable dt = GetThongKeDoanhThu();

            chartDoanhThu.Series.Clear();
            chartDoanhThu.ChartAreas[0].AxisX.Interval = 1;

            var series = chartDoanhThu.Series.Add("Doanh thu");
            series.ChartType = System.Windows.Forms.DataVisualization.Charting.SeriesChartType.Column;

            foreach (DataRow row in dt.Rows)
            {
                string label = "";

                if (cboThongKe.SelectedIndex == 0)
                    label = Convert.ToDateTime(row["Ngay"]).ToString("dd/MM");
                else if (cboThongKe.SelectedIndex == 1)
                    label = row["Thang"] + "/" + row["Nam"];
                else
                    label = row["Nam"].ToString();

                series.Points.AddXY(label, Convert.ToDecimal(row["DoanhThu"]));
            }
        }

        private void btnLamMoi_Click(object sender, EventArgs e)
        {
            dtFrom.Value = DateTime.Now.AddMonths(-1);
            dtTo.Value = DateTime.Now;
            cboThongKe.SelectedIndex = 0;

            LoadData();
            LoadChart();
        }

        
    }


}
