using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace QuanLy_Sach
{
    internal static class Program
    {
        [STAThread]
        static void Main()
        {
            Application.EnableVisualStyles();
            Application.SetCompatibleTextRenderingDefault(false);

            while (true)
            {
                LoginForm login = new LoginForm();
                Application.Run(login);

                if (!login.IsLoginSuccess)
                    break;

                TrangChuForm main = new TrangChuForm();
                Application.Run(main);

                if (!main.Islogout)
                    break;
            }
        }
    }
}