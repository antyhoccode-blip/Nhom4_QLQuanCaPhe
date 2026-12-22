using System;
using System.Windows.Forms;
using QLQuanCaPhe.BLL;

namespace QLQuanCaPhe.GUI
{
    
    public class ThongBao
    {
        public static void Loi(Exception ex)
        {
            if (ex is BLLException && ex.InnerException != null)
                
                MessageBox.Show(ex.Message + "\n\nChi tiết: " + ex.InnerException.Message, "Thông báo",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
            else if (ex is BLLException)
                MessageBox.Show(ex.Message, "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            else
                MessageBox.Show("Đã xảy ra lỗi: " + ex.Message, "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
        }

        public static void CanhBao(string noiDung)
        {
            MessageBox.Show(noiDung, "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
        }

        public static void ThanhCong(string noiDung)
        {
            MessageBox.Show(noiDung, "Thành công", MessageBoxButtons.OK, MessageBoxIcon.Information);
        }

        public static bool XacNhan(string noiDung)
        {
            return MessageBox.Show(noiDung, "Xác nhận", MessageBoxButtons.YesNo, MessageBoxIcon.Question) == DialogResult.Yes;
        }
    }
}
