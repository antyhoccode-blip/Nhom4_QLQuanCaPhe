using System;
using System.Windows.Forms;
using QLQuanCaPhe.BLL;
using QLQuanCaPhe.DTO;

namespace QLQuanCaPhe.GUI
{
    
    public partial class FrmHuyHoaDon : Form
    {
        private HoaDonBLL hoaDonBLL = new HoaDonBLL();
        private HoaDonDTO hoaDon;

        public FrmHuyHoaDon(HoaDonDTO hoaDon)
        {
            InitializeComponent();
            GiaoDien.NutXanh(btnQuayLai);
            GiaoDien.VuaManHinh(this);
            this.hoaDon = hoaDon;
        }

        private void FrmHuyHoaDon_Load(object sender, EventArgs e)
        {
            lblThongTin.Text = hoaDon.MaHD + " · " + (hoaDon.TenBan ?? hoaDon.HinhThuc) + " · " + GiaoDien.Tien(hoaDon.TongTien);
            this.ActiveControl = txtLyDo;
        }

        private void txtLyDo_TextChanged(object sender, EventArgs e)
        {
            lblDemKyTu.Text = txtLyDo.Text.Length + "/200";
        }

        private void btnXacNhan_Click(object sender, EventArgs e)
        {
            try
            {
                hoaDonBLL.Huy(hoaDon.MaHD, txtLyDo.Text, hoaDon.TrangThai);
                ThongBao.ThanhCong("Hủy hóa đơn thành công.");
                this.DialogResult = DialogResult.OK;
                this.Close();
            }
            catch (Exception ex)
            {
                ThongBao.Loi(ex);
            }
        }

        private void btnQuayLai_Click(object sender, EventArgs e)
        {
            this.DialogResult = DialogResult.Cancel;
            this.Close();
        }
    }
}
