using System;
using System.Data;
using System.Drawing;
using System.Windows.Forms;
using QLQuanCaPhe.BLL;
using QLQuanCaPhe.DTO;

namespace QLQuanCaPhe.GUI
{
    public partial class FrmDatBan : Form
    {
        private BanBLL banBLL = new BanBLL();
        private BanDTO ban;
        private string maChon;

        public FrmDatBan()
        {
            InitializeComponent();
            GiaoDien.NutXanh(btnLuu);
            GiaoDien.VuaManHinh(this);
        }

        public FrmDatBan(string maBan) : this()
        {
            maChon = maBan;
        }

        private void FrmDatBan_Load(object sender, EventArgs e)
        {
            try
            {
                DataTable ds = banBLL.LayDanhSach("", "", "", true);
                ds.Columns.Add("MoTa", typeof(string));
                foreach (DataRow r in ds.Rows)
                    r["MoTa"] = r["TenBan"] + "  ·  " + r["KhuVuc"] + "  ·  " + r["SoGhe"] + " ghế  ·  " + r["TrangThai"];
                cboBan.DisplayMember = "MoTa";
                cboBan.ValueMember = "MaBan";
                cboBan.DataSource = ds;
                cboBan.SelectedIndex = -1;
                if (maChon != null) cboBan.SelectedValue = maChon;
                HienBan();
            }
            catch (Exception ex) { ThongBao.Loi(ex); }
        }

        private void cboBan_SelectionChangeCommitted(object sender, EventArgs e)
        {
            HienBan();
        }

        
        private void HienBan()
        {
            ban = null;
            btnLuu.Enabled = false;
            btnHuyDat.Enabled = false;
            txtTen.Clear();
            txtSDT.Clear();
            nudKhach.Value = 1;
            dtpHen.Value = DateTime.Now.AddMinutes(30);
            lblTrangThai.Text = "Chọn bàn để đặt trước hoặc hủy đặt.";
            if (cboBan.SelectedValue == null) return;
            try
            {
                ban = banBLL.LayTheoMa(cboBan.SelectedValue.ToString());
                if (ban == null || ban.NgungSuDung)
                {
                    lblTrangThai.Text = "Bàn không còn sử dụng.";
                    return;
                }
                bool trong = ban.TrangThai == "Trống";
                txtTen.Enabled = trong;
                txtSDT.Enabled = trong;
                nudKhach.Enabled = trong;
                dtpHen.Enabled = trong;
                btnLuu.Enabled = trong;
                btnHuyDat.Enabled = ban.TrangThai == "Đã đặt";
                nudKhach.Maximum = ban.SoGhe;
                if (trong)
                    lblTrangThai.Text = "Bàn trống. Nhập thông tin khách rồi bấm Lưu đặt bàn.";
                else if (ban.TrangThai == "Đã đặt")
                    lblTrangThai.Text = "Bàn đã được đặt trước (thông tin khách xem ở Nhật ký). Khi khách đến, chọn bàn ở màn hình Bán hàng.";
                else
                    lblTrangThai.Text = "Bàn đang có khách, không thể đặt trước.";
            }
            catch (Exception ex) { ThongBao.Loi(ex); }
        }

        private void btnLuu_Click(object sender, EventArgs e)
        {
            if (ban == null) return;
            try
            {
                string ten = txtTen.Text.Trim();
                banBLL.DatTruoc(ban.MaBan, ten, txtSDT.Text.Trim(), (int)nudKhach.Value, dtpHen.Value);
                ThongBao.ThanhCong("Đã giữ " + ban.TenBan + " cho khách " + ten + ".");
                DialogResult = DialogResult.OK;
            }
            catch (Exception ex) { ThongBao.Loi(ex); }
        }

        private void btnHuyDat_Click(object sender, EventArgs e)
        {
            if (ban == null) return;
            if (!ThongBao.XacNhan("Hủy đặt trước " + ban.TenBan + "?")) return;
            try
            {
                banBLL.HuyDat(ban.MaBan);
                DialogResult = DialogResult.OK;
            }
            catch (Exception ex) { ThongBao.Loi(ex); }
        }
    }
}
