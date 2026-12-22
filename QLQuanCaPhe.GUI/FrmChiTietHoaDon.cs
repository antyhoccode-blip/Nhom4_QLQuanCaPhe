using System;
using System.Data;
using System.Windows.Forms;
using QLQuanCaPhe.BLL;
using QLQuanCaPhe.DTO;

namespace QLQuanCaPhe.GUI
{
    
    public partial class FrmChiTietHoaDon : Form
    {
        private HoaDonBLL hoaDonBLL = new HoaDonBLL();
        private string maHD;
        private HoaDonDTO hoaDon;
        private DataTable chiTiet;

        
        public bool DaThayDoi { get; private set; }

        public FrmChiTietHoaDon(string maHD)
        {
            InitializeComponent();
            GiaoDien.NutXanh(btnDong);
            GiaoDien.VuaManHinh(this);
            GiaoDien.DinhDangLuoi(dgvChiTiet);
            this.maHD = maHD;
            btnHuy.Visible = btnInLai.Visible = false;
        }

        private void FrmChiTietHoaDon_Load(object sender, EventArgs e)
        {
            HienThi();
        }

        private void HienThi()
        {
            try
            {
                hoaDon = hoaDonBLL.LayTheoMa(maHD);
                if (hoaDon == null)
                {
                    ThongBao.CanhBao("Hóa đơn không còn tồn tại.");
                    Close();
                    return;
                }
                chiTiet = hoaDonBLL.LayChiTiet(maHD);
            }
            catch (Exception ex)
            {
                ThongBao.Loi(ex);
                return;
            }
            this.Text = "Hóa đơn " + hoaDon.MaHD;
            lblTieuDe.Text = "Hóa đơn " + hoaDon.MaHD;
            lblTrangThai.Text = hoaDon.TrangThai;
            lblTrangThai.ForeColor = hoaDon.TrangThai == "Đã thanh toán" ? GiaoDien.XanhDangBan : GiaoDien.DoGach;
            lblThoiGian.Text = hoaDon.NgayLap.ToString("dd/MM/yyyy · HH:mm");
            lblNhanVien.Text = hoaDon.TenNV;
            lblKhach.Text = hoaDon.TenKH ?? "Khách lẻ";
            lblHinhThuc.Text = hoaDon.HinhThuc == "Tại chỗ" ? "Tại chỗ · " + (hoaDon.TenBan ?? "Không gán bàn") : "Mang đi";
            dgvChiTiet.DataSource = chiTiet;

            decimal tongHang = 0;
            foreach (DataRow r in chiTiet.Rows) tongHang += (decimal)r["ThanhTien"];
            lblTongHang.Text = GiaoDien.Tien(tongHang);
            lblGiamGia.Text = hoaDon.GiamGia > 0 ? "-" + GiaoDien.Tien(hoaDon.GiamGia) : "0 đ";
            lblCanTra.Text = GiaoDien.Tien(tongHang - hoaDon.GiamGia);

            if (hoaDon.TrangThai == "Đã thanh toán")
                lblThanhToan.Text = "Thanh toán lúc " + hoaDon.NgayThanhToan.Value.ToString("dd/MM/yyyy HH:mm") + " · " + hoaDon.PhuongThucTT;
            else if (hoaDon.TrangThai == "Chờ xác nhận")
                lblThanhToan.Text = "Kiểm tra món và bàn trước khi nhận đơn.";
            else if (hoaDon.TrangThai == "Đã hủy")
                lblThanhToan.Text = "Lý do hủy: " + hoaDon.LyDoHuy;
            else
                lblThanhToan.Text = "Hóa đơn đang mở, chưa thanh toán.";

            btnHuy.Visible = PhanQuyen.CoQuyen(PhanQuyen.HUY_HOA_DON) && hoaDon.TrangThai != "Đã hủy";
            bool dangCho = hoaDon.TrangThai == "Chờ xác nhận";
            btnInLai.Text = dangCho ? "Nhận đơn" : "In lại";
            btnInLai.Visible = dangCho || hoaDon.TrangThai == "Đã thanh toán";
        }

        private void btnHuy_Click(object sender, EventArgs e)
        {
            FrmHuyHoaDon frm = new FrmHuyHoaDon(hoaDon);
            if (frm.ShowDialog() == DialogResult.OK)
            {
                DaThayDoi = true;
                HienThi();
            }
        }

        private void btnInLai_Click(object sender, EventArgs e)
        {
            if (hoaDon.TrangThai == "Chờ xác nhận")
            {
                try
                {
                    hoaDonBLL.NhanDon(hoaDon, chiTiet);
                    DaThayDoi = true;
                    MessageBox.Show("Đã nhận đơn " + maHD + ". Mở Bán hàng để xử lý tiếp.", "Thông báo");
                    Close();
                }
                catch (Exception ex)
                {
                    ThongBao.Loi(ex);
                    DaThayDoi = true;
                    Close();
                }
                return;
            }
            try
            {
                InAn.InHoaDon(hoaDon, chiTiet, 0, true);
            }
            catch (Exception)
            {
                ThongBao.CanhBao("Không thể in hóa đơn. Vui lòng kiểm tra máy in.");
            }
        }

        private void btnDong_Click(object sender, EventArgs e)
        {
            this.Close();
        }
    }
}
