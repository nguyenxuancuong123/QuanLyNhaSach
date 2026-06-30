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
    public partial class QuanLySach : UserControl
    {
        public event Action OnBack;
        string connectionString = ConnectionString.Connection;
        public QuanLySach()
        {
            InitializeComponent();
            panelMain.Margin = new Padding(0);
            panelTop.Margin = new Padding(0);
            dgvSach.ColumnHeadersVisible = true;
            dgvSach.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dgvSach.AutoGenerateColumns = false;
            dgvSach.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dgvSach.MultiSelect = false;
            dgvSach.ThemeStyle.HeaderStyle.Height = 50;

            dgvSach.ReadOnly = true;

            dgvSach.DefaultCellStyle.SelectionBackColor = Color.FromArgb(30, 144, 255);
            dgvSach.DefaultCellStyle.SelectionForeColor = Color.White;

        }
        private void QuanLySach_Load(object sender, EventArgs e)
        {
            SetupCotData();
            LoadSach();

        }
        private void SetupCotData()
        {
           
            dgvSach.Columns.Clear();
            dgvSach.Columns.Add(new DataGridViewTextBoxColumn()
            {
                HeaderText = "Tên Sách",
                DataPropertyName = "TenSach",
                Width = 200
            });

            // 3. Cột TenTacGia (Đã JOIN)
            dgvSach.Columns.Add(new DataGridViewTextBoxColumn()
            {
                HeaderText = "Tác Giả",
                DataPropertyName = "TenTacGia"
            });
            dgvSach.Columns.Add(new DataGridViewTextBoxColumn()
            {
                HeaderText = "Thể Loại",
                DataPropertyName = "TenTheLoai"
            });
            dgvSach.Columns.Add(new DataGridViewTextBoxColumn()
            {
                HeaderText = "NXB",
                DataPropertyName = "TenNXB"
            });
            dgvSach.Columns.Add(new DataGridViewTextBoxColumn()
            {
                HeaderText = "Năm XB",
                DataPropertyName = "NamXB"
            });
            dgvSach.Columns.Add(new DataGridViewTextBoxColumn()
            {
                HeaderText = "Giá Bán",
                DataPropertyName = "GiaBan",
                DefaultCellStyle = { Format = "N0" } 
            });
            dgvSach.Columns.Add(new DataGridViewTextBoxColumn()
            {
                HeaderText = "SL Tồn",
                DataPropertyName = "SoLuongTon"
            });
            dgvSach.Columns.Add(new DataGridViewTextBoxColumn()
            {
                HeaderText = "Mô Tả",
                DataPropertyName = "MoTa",
                Width = 250
            });

            // Căn giữa tiêu đề cột
            dgvSach.ColumnHeadersDefaultCellStyle.Alignment=DataGridViewContentAlignment.MiddleCenter;
        }
        public void LoadSach()
        {
            try
            {
                using (SqlConnection conn = new SqlConnection(connectionString))
                {
                    conn.Open();
                    string query = @"
                        SELECT 
                            s.MaSach,
                            s.TenSach,
                            t.TenTacGia,    
                            l.TenTheLoai,   
                            n.TenNXB,      
                            s.NamXB,
                            s.GiaNhap,
                            s.GiaBan,
                            s.SoLuongTon,
                            s.MoTa,
                            s.AnhBia,
                            s.MaTacGia,     
                            s.MaTheLoai,
                            s.MaNXB
                        FROM Sach s
                        JOIN TacGia t ON s.MaTacGia = t.MaTacGia
                        JOIN TheLoai l ON s.MaTheLoai = l.MaTheLoai
                        JOIN NhaXuatBan n ON s.MaNXB = n.MaNXB";
                    SqlDataAdapter da = new SqlDataAdapter(query, conn); 
                    DataTable dt=new DataTable();
                    da.Fill(dt);
                    dgvSach.DataSource = dt;

                }
            }
            catch(Exception ex)
            {
                MessageBox.Show("Lỗi tải sách: " , "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

     

        private void btnBack_Click_1(object sender, EventArgs e)
        {
           OnBack?.Invoke();

        }

        ThongTinSachForm sachForm;

        private void btnQLSach_Click(object sender, EventArgs e)
        {
            if (sachForm == null || sachForm.IsDisposed)
                sachForm = new ThongTinSachForm();

            sachForm.Show();        
            sachForm.BringToFront();
        }


        private void btnTacGia_Click(object sender, EventArgs e)
        {
            TacGiaForm1 tacGiaForm = new TacGiaForm1();
            tacGiaForm.ShowDialog();

            // Reload đúng form đang mở
            if (sachForm != null && !sachForm.IsDisposed)
                sachForm.ReloadCombobox();
        }


        private void btnTheLoai_Click(object sender, EventArgs e)
        {
            TheLoaiForm theLoaiForm = new TheLoaiForm();
            theLoaiForm.ShowDialog();

            if (sachForm != null && !sachForm.IsDisposed)
                sachForm.ReloadCombobox();
        }


        private void btnNXB_Click(object sender, EventArgs e)
        {
            NXBForm nxbForm = new NXBForm();
            nxbForm.ShowDialog();

            if (sachForm != null && !sachForm.IsDisposed)
                sachForm.ReloadCombobox();
        }

    }
}
