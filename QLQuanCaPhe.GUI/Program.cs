using System;
using System.Globalization;
using System.Windows.Forms;

namespace QLQuanCaPhe.GUI
{
    internal static class Program
    {
       
        [STAThread]
        static void Main()
        {
            ApplicationConfiguration.Initialize();
            
            CultureInfo.DefaultThreadCurrentCulture = new CultureInfo("vi-VN");
            CultureInfo.DefaultThreadCurrentUICulture = new CultureInfo("vi-VN");
            System.Threading.Thread.CurrentThread.CurrentCulture = new CultureInfo("vi-VN");

            while (true)
            {
                using (FrmDangNhap frmDangNhap = new FrmDangNhap())
                {
                    if (frmDangNhap.ShowDialog() != DialogResult.OK)
                        break;
                }
                FrmMain frmMain = new FrmMain();
                Application.Run(frmMain);
                if (!frmMain.DaDangXuat)
                    break;
            }
        }
    }
}
