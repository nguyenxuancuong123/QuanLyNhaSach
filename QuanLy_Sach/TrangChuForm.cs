using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using DevExpress.Utils.Controls;

namespace QuanLy_Sach   
{
    public partial class TrangChuForm : Form
    {  
        public TrangChuForm()
        {
            InitializeComponent();
            this.FormClosing += TrangChuForm_FormClosing;
        }
        private void TrangChuForm_Load(object sender, EventArgs e)
        {
            if (CurrentUser.IsLoggedIn)
            {
                lblUserInfo.Text = $"Xin chào, {CurrentUser.HoTen} ({CurrentUser.TenQuyen})";
            }
            else
            {
                lblUserInfo.Text = "Chưa đăng nhập";
            }
           
            ApplyPermission();

        }
        public bool Islogout = false;
        

        private void btnDangXuat_Click(object sender, EventArgs e)
        {
            
            if (MessageBox.Show("Bạn muốn đăng xuất?", "Xác nhận", MessageBoxButtons.YesNo) == DialogResult.Yes)
            {
                Islogout = true;
                CurrentUser.Logout();
                this.Close();
            }
        }
        public void LoadUserControlQLSach(UserControl uc)
        {
            panelMain.Controls.Clear();
            uc.Dock = DockStyle.Fill;
            panelMain.Controls.Add(uc);
           

        }
        

        private void btnQLSACH_Click(object sender, EventArgs e)
        {
            QuanLySach qlSach = new QuanLySach();


            qlSach.OnBack += () =>
            {
                panelMain.Controls.Clear();
                panelMain.Controls.Add(guna2Panel6);
                panelMain.Controls.Add(guna2Panel7);
                guna2Panel6.Dock = DockStyle.Bottom;
                guna2Panel7.Dock = DockStyle.Fill;

            };
           

            LoadUserControlQLSach(qlSach);
        }

        private void btnMuonSach_Click(object sender, EventArgs e)
        {
            QuanLyMuonTraSach muonsach = new QuanLyMuonTraSach();
            muonsach.OnBack += () =>
            {
                panelMain.Controls.Clear();
                panelMain.Controls.Add(guna2Panel6);
                panelMain.Controls.Add(guna2Panel7);
                guna2Panel6.Dock = DockStyle.Bottom;
                guna2Panel7.Dock = DockStyle.Fill;

            };
            LoadUserControlQLSach(muonsach);
        }

        private void QLKhachHang_Click(object sender, EventArgs e)
        {
            KhachHang khachHang= new KhachHang();
            khachHang.OnBack += () =>
            {
                panelMain.Controls.Clear();
                panelMain.Controls.Add(guna2Panel6);
                panelMain.Controls.Add(guna2Panel7);
                guna2Panel6.Dock = DockStyle.Bottom;
                guna2Panel7.Dock = DockStyle.Fill;

            };
            LoadUserControlQLSach(khachHang);
        }

        private void btnQLHD_Click(object sender, EventArgs e)
        {
            QuanLyHoaDon quanLyHoaDon= new QuanLyHoaDon();
            quanLyHoaDon.OnBack += () =>
            {
                panelMain.Controls.Clear();
                panelMain.Controls.Add(guna2Panel6);
                panelMain.Controls.Add(guna2Panel7);
                guna2Panel6.Dock = DockStyle.Bottom;
                guna2Panel7.Dock = DockStyle.Fill;
            };
            LoadUserControlQLSach(quanLyHoaDon);
        }

        private void btnTKBC_Click(object sender, EventArgs e)
        {
            if (!UserPermissions.CanAccessThongKe)
            {
                MessageBox.Show("Bạn không thể truy cập mục này!");
                return;
            }
            ThongKeBaoCao thongKeBaoCao= new ThongKeBaoCao();
            thongKeBaoCao.OnBack += () =>
            {
                panelMain.Controls.Clear();
                panelMain.Controls.Add(guna2Panel6);
                panelMain.Controls.Add(guna2Panel7);
                guna2Panel6.Dock = DockStyle.Bottom;
                guna2Panel7.Dock = DockStyle.Fill;
            };
            LoadUserControlQLSach(thongKeBaoCao);
        }

        private void btnQLPN_Click(object sender, EventArgs e)
        {
            if (!UserPermissions.CanAccessPhieuNhap)
            {
                MessageBox.Show("Bạn không có quyền sử dụng Phiếu nhập");
                return;
            }
            QuanLiPhieuNhap quanLi= new QuanLiPhieuNhap();
            quanLi.OnBack += () =>
            {
                panelMain.Controls.Clear();
                panelMain.Controls.Add(guna2Panel6);
                panelMain.Controls.Add(guna2Panel7);
                guna2Panel6.Dock = DockStyle.Bottom;
                guna2Panel7.Dock = DockStyle.Fill;

            };
            LoadUserControlQLSach(quanLi);
        }

        private void QLBanSach_Click(object sender, EventArgs e)
        {
            BanSach banSach= new BanSach();
            banSach.OnBack += () =>
            {
                panelMain.Controls.Clear();
                panelMain.Controls.Add(guna2Panel6);
                panelMain.Controls.Add(guna2Panel7);
                guna2Panel6.Dock = DockStyle.Bottom;
                guna2Panel7.Dock = DockStyle.Fill;

            };
            LoadUserControlQLSach(banSach);
        }
        private void ApplyPermission()
        {
            if (CurrentUser.TenQuyen == "Nhân viên")
            {
                btnTKBC.Enabled = false;
                btnQLPN.Enabled = false;
                btnQLHD.Enabled = true;
                btnQLNV.Enabled = false;
                UserPermissions.CanDeleteHoaDon = false;
                UserPermissions.CanEditSach = false;
                UserPermissions.CanDeleteSach = false;
                UserPermissions.CanAccessPhieuNhap = false;
                UserPermissions.CanAccessThongKe = false;
            }
            else if (CurrentUser.TenQuyen == "Quản trị viên")
            {
                
                UserPermissions.CanDeleteHoaDon = true;
                UserPermissions.CanEditSach = true;
                UserPermissions.CanDeleteSach = true;
                UserPermissions.CanAccessPhieuNhap = true;
                UserPermissions.CanAccessThongKe = true;

            }
        }

        private void TrangChuForm_FormClosing(object sender, FormClosingEventArgs e)
        {
            if (Islogout)
            {
                panelMain.Controls.Clear();
                panelMain.Visible = false;  
            }
        }

        private void guna2Button1_Click(object sender, EventArgs e)
        {
            QuanLiNV NV = new QuanLiNV();
            NV.OnBack += () =>
            {
                panelMain.Controls.Clear();
                panelMain.Controls.Add(guna2Panel6);
                panelMain.Controls.Add(guna2Panel7);
                guna2Panel6.Dock = DockStyle.Bottom;
                guna2Panel7.Dock = DockStyle.Fill;

            };
            LoadUserControlQLSach(NV);
        }
    }
}
