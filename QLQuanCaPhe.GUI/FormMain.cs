using System;
using System.Windows.Forms;
using QLQuanCaPhe.BLL;
using QLQuanCaPhe.DTO;

namespace QLQuanCaPhe.GUI
{
    public partial class FormMain : Form
    {
        private ThongKeBLL thongKeBLL = new ThongKeBLL();

        public FormMain()
        {
            InitializeComponent();
        }

        private void FormMain_Load(object sender, EventArgs e)
        {
            bool quanLy = PhanQuyen.CoQuyen(PhanQuyen.QUAN_TRI);
            pnlHoaDon.Visible = quanLy;
            pnlDoanhThu.Visible = quanLy;
            pnlNhanVien.Visible = quanLy;
            if (!quanLy)
                pnlBan.Width = btnLamMoi.Right - pnlBan.Left;

            TaiDuLieu();
        }

        private void TaiDuLieu()
        {
            DateTime homNay = DateTime.Today;
            string ngay = homNay.ToString("dd/MM/yyyy");
            try
            {
                TongQuanDTO kq = thongKeBLL.LayTongQuanHomNay(homNay);
                lblBan.Text = kq.BanCoKhach + "/" + kq.TongBan;
                lblHoaDon.Text = kq.SoHoaDon.ToString();
                lblDoanhThu.Text = GiaoDien.Tien(kq.DoanhThu);
                lblNhanVien.Text = kq.SoNhanVien.ToString();
                GiaoDien.DatTrangThai(this, "●  Đã kết nối CSDL · Vai trò: " + PhienDangNhap.ChucVu, ngay);
            }
            catch (Exception ex)
            {
                lblBan.Text = lblHoaDon.Text = lblDoanhThu.Text = lblNhanVien.Text = "—";
                GiaoDien.DatTrangThai(this, "Không tải được số liệu · Bấm Làm mới để thử lại", ngay);
                ThongBao.Loi(ex);
            }
        }

        private void btnLamMoi_Click(object sender, EventArgs e)
        {
            TaiDuLieu();
        }

        // Dùng lại nút menu để mở đúng form và giữ nguyên phân quyền.
        public void GanLoiTat(Button loiTat, Button menu)
        {
            loiTat.Visible = menu.Visible;
            loiTat.Tag = menu;
            loiTat.Click += LoiTat_Click;
            foreach (Control chu in loiTat.Controls)
                chu.Click += LoiTat_Click;
        }

        private void LoiTat_Click(object sender, EventArgs e)
        {
            Control nut = (Control)sender;
            if (nut is Label)
                nut = nut.Parent;
            Button menu = (Button)nut.Tag;
            menu.PerformClick();
        }
    }
}
