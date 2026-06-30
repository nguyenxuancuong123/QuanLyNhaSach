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
using System.Windows.Forms.DataVisualization.Charting;


namespace QuanLy_Sach
{
    public partial class MuonTraForm : Form
    {
        string connectionString = ConnectionString.Connection;
        public MuonTraForm()
        {
            InitializeComponent();
            LoadThang();
            LoadNam();
            LoadData();
            LoadChart();
            dgvMuonTra.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dgvMuonTra.MultiSelect = false;


            dgvMuonTra.ReadOnly = true;

            dgvMuonTra.DefaultCellStyle.SelectionBackColor = Color.FromArgb(30, 144, 255);
            dgvMuonTra.DefaultCellStyle.SelectionForeColor = Color.White;

        }
        private void LoadThang()
        {
            cboThang.Items.Add("Chọn Tháng");
            for (int i = 1; i <= 12; i++)
            {
                cboThang.Items.Add(i.ToString());
                cboThang.SelectedIndex = 0;
            }
        }
        void LoadNam()
        {
            using (SqlConnection conn = new SqlConnection(connectionString))
            {
                string sql = "SELECT DISTINCT YEAR(NgayMuon) AS Nam FROM PhieuMuon ORDER BY Nam DESC";
                SqlDataAdapter da = new SqlDataAdapter(sql, conn);
                DataTable dt = new DataTable();
                da.Fill(dt);

                cboNam.Items.Clear();
                cboNam.Items.Add("Tất cả");

                foreach (DataRow r in dt.Rows)
                    cboNam.Items.Add(r["Nam"].ToString());

                cboNam.SelectedIndex = 0;
            }
        }


        void LoadData()
        {
            string query = @"
        SELECT pm.MaPM, km.HoTen AS KhachHang, nv.HoTen AS NhanVien,
               pm.NgayMuon, pm.TrangThai,
               SUM(ct.SoLuong) AS SoLuongMuon,
               SUM(CASE WHEN ct.NgayTra IS NOT NULL THEN ct.SoLuong ELSE 0 END) AS SoLuongTra
        FROM PhieuMuon pm
        JOIN NhanVien nv ON pm.MaNV = nv.MaNV
        JOIN KhachHang km ON pm.MaKH = km.MaKH
        JOIN ChiTietPhieuMuon ct ON pm.MaPM = ct.MaPM
        WHERE (@thang = 0 OR MONTH(pm.NgayMuon)=@thang)
          AND (@nam = 0 OR YEAR(pm.NgayMuon)=@nam)
        GROUP BY pm.MaPM, km.HoTen, nv.HoTen, pm.NgayMuon, pm.TrangThai
        ORDER BY pm.MaPM ASC
    ";

            using (SqlConnection conn = new SqlConnection(connectionString))
            {
                SqlCommand cmd = new SqlCommand(query, conn);

                int thang = cboThang.SelectedIndex == 0 ? 0 : int.Parse(cboThang.SelectedItem.ToString());
                int nam = cboNam.SelectedIndex == 0 ? 0 : int.Parse(cboNam.SelectedItem.ToString());

                cmd.Parameters.AddWithValue("@thang", thang);
                cmd.Parameters.AddWithValue("@nam", nam);

                SqlDataAdapter da = new SqlDataAdapter(cmd);
                DataTable dt = new DataTable();
                da.Fill(dt);

                dgvMuonTra.DataSource = dt;
                dgvMuonTra.ThemeStyle.HeaderStyle.Height = 40;
                dgvMuonTra.ThemeStyle.HeaderStyle.BackColor = Color.Black;
                dgvMuonTra.Columns["MaPM"].HeaderText = "Mã Phiếu Mượn";
                dgvMuonTra.Columns["KhachHang"].HeaderText = "Khách Hàng";
                dgvMuonTra.Columns["NhanVien"].HeaderText = "Nhân Viên";
                dgvMuonTra.Columns["NgayMuon"].HeaderText = "Ngày Mượn";
                dgvMuonTra.Columns["TrangThai"].HeaderText = "Trạng Thái";
                dgvMuonTra.Columns["SoLuongMuon"].HeaderText = "Số Lượng Mượn";
                dgvMuonTra.Columns["SoLuongTra"].HeaderText = "Số Lượng Trả";


            }
        }
        void LoadChart()
        {
            chartMuonTra.Series.Clear();

            Series seriesMuon = new Series("Mượn");
            seriesMuon.ChartType = SeriesChartType.Column;

            Series seriesTra = new Series("Trả");
            seriesTra.ChartType = SeriesChartType.Column;

      
            foreach (DataGridViewRow row in dgvMuonTra.Rows)
            {
                if (row.IsNewRow) continue;

                string maPM = row.Cells["MaPM"].Value.ToString();
                int slMuon = Convert.ToInt32(row.Cells["SoLuongMuon"].Value);
                int slTra = Convert.ToInt32(row.Cells["SoLuongTra"].Value);

            
                seriesMuon.Points.AddXY(maPM, slMuon);
                seriesTra.Points.AddXY(maPM, slTra);
            }

            
            chartMuonTra.Series.Add(seriesMuon);
            chartMuonTra.Series.Add(seriesTra);

     
            chartMuonTra.ChartAreas[0].AxisX.Interval = 1;
        }

        private void btnTim_Click(object sender, EventArgs e)
        {
            LoadData();
            LoadChart();
        }

        private void btnNew_Click(object sender, EventArgs e)
        {
            cboThang.SelectedIndex = 0;
            cboNam.SelectedIndex = 0;
            LoadData();
            LoadChart();
        }

        private void btnDong_Click(object sender, EventArgs e)
        {
            this.Close();
        }
    }

}
