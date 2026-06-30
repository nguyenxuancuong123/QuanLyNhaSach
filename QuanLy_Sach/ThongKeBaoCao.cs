using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace QuanLy_Sach
{
    public partial class ThongKeBaoCao : UserControl
    {
        public event Action OnBack;
        public ThongKeBaoCao()
        { 
            InitializeComponent();
        }

        private void btnTonKho_Click(object sender, EventArgs e)
        {
            TonKhoForm tonKho = new TonKhoForm();   
            tonKho.ShowDialog();
        }

        private void btnMuonSach_Click(object sender, EventArgs e)
        {
            MuonTraForm muonTra = new MuonTraForm();
            muonTra .ShowDialog();
        }

        private void btnDoanhThu_Click(object sender, EventArgs e)
        {
            DoanhThuForm doanhThu= new DoanhThuForm();
            doanhThu.ShowDialog();
        }

        private void guna2Button1_Click(object sender, EventArgs e)
        {
            OnBack?.Invoke();
        }
    }
}
