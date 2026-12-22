using System;
using System.IO;
using System.Windows.Forms;
using QLQuanCaPhe.BLL;

namespace QLQuanCaPhe.GUI
{
   
    public partial class FrmDangNhap : Form
    {
        private TaiKhoanBLL taiKhoanBLL = new TaiKhoanBLL();
       
        private string fileGhiNho = Path.Combine(Application.UserAppDataPath, "ghinho.txt");

        public FrmDangNhap()
        {
            InitializeComponent();
            GiaoDien.NutXanh(btnDangNhap);
            GiaoDien.VuaManHinh(this);
        }

        private void FrmDangNhap_Load(object sender, EventArgs e)
        {
            if (File.Exists(fileGhiNho))
            {
               
                string ten = File.ReadAllText(fileGhiNho).Trim();
                switch (ten.ToLowerInvariant())
                {
                    case "thungan1": ten = "nhanvien1"; break;
                    case "thungan2": ten = "nhanvien2"; break;
                    case "phucvu1": ten = "nhanvien3"; break;
                    case "phucvu2": ten = "nhanvien4"; break;
                    case "thungan3": ten = "nhanvien5"; break;
                }
                txtTenDangNhap.Text = ten;
                chkGhiNho.Checked = true;
                this.ActiveControl = txtMatKhau;
            }
            else
            {
                this.ActiveControl = txtTenDangNhap;
            }
        }

        private void btnDangNhap_Click(object sender, EventArgs e)
        {
            try
            {
                taiKhoanBLL.DangNhap(txtTenDangNhap.Text, txtMatKhau.Text);
                if (chkGhiNho.Checked)
                    File.WriteAllText(fileGhiNho, txtTenDangNhap.Text.Trim());
                else if (File.Exists(fileGhiNho))
                    File.Delete(fileGhiNho);
                this.DialogResult = DialogResult.OK;
                this.Close();
            }
            catch (Exception ex)
            {
                ThongBao.Loi(ex);
                txtMatKhau.Clear();
                txtMatKhau.Focus();
            }
        }

        private void btnHienMatKhau_Click(object sender, EventArgs e)
        {
            txtMatKhau.UseSystemPasswordChar = !txtMatKhau.UseSystemPasswordChar;
            btnHienMatKhau.Text = txtMatKhau.UseSystemPasswordChar ? "Hiện" : "Ẩn";
        }
    }
}
