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
using CrystalDecisions.CrystalReports.Engine;

namespace QuanLy_Sach
{
    public partial class XuatHoaDonForm : Form
    {
        string connectionString = ConnectionString.Connection;
        string MaHD;
        public XuatHoaDonForm(string _MaHD)
        {
            InitializeComponent();
            MaHD = _MaHD;
        }

        private void XuatHoaDon_Load(object sender, EventArgs e)
        {
            LoadReport();
        }
        void LoadReport()
        {
            DataSet ds = new DataSet();
            using (SqlConnection conn = new SqlConnection(connectionString))
            {
                conn.Open();
                string query1 = @"
                SELECT TOP 1 hd.MaHD, hd.NgayLap, kh.HoTen AS TenKH, kh.SDT,
                                kh.DiaChi, nv.HoTen AS TenNV,
                                (SELECT SUM(SoLuong)
                                 FROM ChiTietHoaDon WHERE MaHD = hd.MaHD) AS TongSoLuong,
                                hd.TongTien
                                FROM HoaDon hd
                                JOIN KhachHang kh ON hd.MaKH = kh.MaKH
                                JOIN NhanVien nv ON hd.MaNV = nv.MaNV
                                WHERE hd.MaHD = @MaHD";

                SqlDataAdapter da1 = new SqlDataAdapter(query1, conn);
                da1.SelectCommand.Parameters.AddWithValue("@MaHD", MaHD);
                da1.Fill(ds, "dsHD");

                string query2 = @"
                SELECT ct.MaHD, s.TenSach, ct.SoLuong, ct.DonGia, 
                       (ct.SoLuong * ct.DonGia) AS ThanhTien
                FROM ChiTietHoaDon ct
                JOIN Sach s ON ct.MaSach = s.MaSach
                WHERE ct.MaHD = @MaHD";

                SqlDataAdapter da2 = new SqlDataAdapter(query2, conn);
                da2.SelectCommand.Parameters.AddWithValue("@MaHD", MaHD);
                da2.Fill(ds, "dsCT");
            }
            ReportDocument rpt = new ReportDocument();
            rpt.Load(@"HoaDonReport1.rpt");
            rpt.SetDataSource(ds);

            crystalReportViewer1.ReportSource = rpt;
           
        }

        private void guna2Button1_Click(object sender, EventArgs e)
        {
            this.Close();
        }
    }
}
