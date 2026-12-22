using System;
using System.Data;
using System.Drawing;
using System.Windows.Forms;
using QLQuanCaPhe.BLL;
using QLQuanCaPhe.DTO;

namespace QLQuanCaPhe.GUI
{
   
    public partial class FrmBan : Form
    {
        private BanBLL banBLL = new BanBLL();
        private HoaDonBLL hoaDonBLL = new HoaDonBLL();
        private string maBanDangChon;      
        private string maHDDangMo;

        public FrmBan()
        {
            InitializeComponent();
            GiaoDien.NutXanh(btnThem, btnDatTruoc, btnHuyDat, btnLamMoi);
            flpSoDo.Resize += (s, e) =>
            {
                foreach (Control c in flpSoDo.Controls)
                    if (c is Label)
                        c.Width = Math.Max(1, flpSoDo.ClientSize.Width - SystemInformation.VerticalScrollBarWidth - 10);
            };
        }

        private void FrmBan_Load(object sender, EventArgs e)
        {
            cboLocKhuVuc.SelectedIndex = 0;
            cboLocTrangThai.SelectedIndex = 0;
            LamMoiForm();
            TaiSoDo();
        }

        
        private void TaiSoDo()
        {
            DataTable dt;
            try
            {
                string khuVuc = cboLocKhuVuc.SelectedIndex <= 0 ? "" : cboLocKhuVuc.Text;
                dt = banBLL.LayDanhSach(txtTim.Text.Trim(), khuVuc, "", false);
            }
            catch (Exception ex)
            {
                ThongBao.Loi(ex);
                return;
            }

            flpSoDo.SuspendLayout();
            flpSoDo.Controls.Clear();
            int trong = 0, coKhach = 0, daDat = 0, tongBan = 0, tongGhe = 0;
            string khuVucTruoc = null;
            string loc = cboLocTrangThai.Text;
            foreach (DataRow r in dt.Rows)
            {
                bool ngung = (bool)r["NgungSuDung"];
                string trangThai = r["TrangThai"].ToString();
                if (!ngung)
                {
                    tongBan++;
                    tongGhe += (int)r["SoGhe"];
                    if (trangThai == "Trống") trong++;
                    else if (trangThai == "Có khách") coKhach++;
                    else daDat++;
                }
                // Lọc theo trạng thái
                if (loc == "Ngừng sử dụng" && !ngung) continue;
                if (loc != "Tất cả" && loc != "Ngừng sử dụng" && (ngung || trangThai != loc)) continue;

                string khuVuc = r["KhuVuc"].ToString();
                if (khuVuc != khuVucTruoc)
                {
                    Label nhom = new Label();
                    nhom.Text = khuVuc;
                    nhom.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
                    nhom.ForeColor = GiaoDien.XanhReu;
                    nhom.AutoSize = false;
                    nhom.Size = new Size(Math.Max(1, flpSoDo.ClientSize.Width - SystemInformation.VerticalScrollBarWidth - 10), Font.Height + 8);
                    nhom.TextAlign = ContentAlignment.BottomLeft;
                    if (flpSoDo.Controls.Count > 0)
                        flpSoDo.SetFlowBreak(flpSoDo.Controls[flpSoDo.Controls.Count - 1], true);
                    flpSoDo.Controls.Add(nhom);
                    flpSoDo.SetFlowBreak(nhom, true);
                    khuVucTruoc = khuVuc;
                }
                Button nut = new Button();
                nut.Size = new Size(148 * DeviceDpi / 96, 68 * DeviceDpi / 96);
                nut.FlatStyle = FlatStyle.Flat;
                nut.TextAlign = ContentAlignment.MiddleLeft;
                nut.Padding = new Padding(6, 0, 0, 0);
                nut.Font = new Font("Segoe UI", 9.5F);
                nut.Cursor = Cursors.Hand;
                nut.Tag = r["MaBan"].ToString();
                nut.Text = r["TenBan"] + "\r\n" + (ngung ? "Ngừng sử dụng" : trangThai) + " · " + r["SoGhe"] + " ghế";
                GiaoDien.MauBan(nut, trangThai, ngung);
                GiaoDien.DanhDauChon(nut, nut.Tag.ToString() == maBanDangChon);
                nut.Click += new EventHandler(NutBan_Click);
                flpSoDo.Controls.Add(nut);
            }
            flpSoDo.ResumeLayout();

            lblDemTrong.Text = "Trống: " + trong;
            lblDemCoKhach.Text = "Có khách: " + coKhach;
            lblDemDaDat.Text = "Đã đặt: " + daDat;
            lblTongBan.Text = "Tổng: " + tongBan + " bàn · " + tongGhe + " ghế";
            GiaoDien.DatTrangThai(this, "Trống " + trong + " · Có khách " + coKhach + " · Đã đặt " + daDat,
                maBanDangChon == null ? "" : "Đang chọn: " + maBanDangChon + " – " + txtTenBan.Text + " (" + cboKhuVuc.Text + ")");
        }

        private void NutBan_Click(object sender, EventArgs e)
        {
            Button nut = (Button)sender;
            foreach (Control c in flpSoDo.Controls)
                if (c is Button) GiaoDien.DanhDauChon((Button)c, c == nut);
            ChonBan(nut.Tag.ToString());
            GiaoDien.DatTrangThai(this, lblDemTrong.Text + " · " + lblDemCoKhach.Text + " · " + lblDemDaDat.Text,
                "Đang chọn: " + maBanDangChon + " – " + txtTenBan.Text + " (" + cboKhuVuc.Text + ")");
        }

        
        private void ChonBan(string maBan)
        {
            try
            {
                BanDTO ban = banBLL.LayTheoMa(maBan);
                if (ban == null) return;
                maBanDangChon = ban.MaBan;
                txtMaBan.Text = ban.MaBan;
                txtTenBan.Text = ban.TenBan;
                cboKhuVuc.Text = ban.KhuVuc;
                nudSoGhe.Value = ban.SoGhe;
                txtTrangThai.Text = ban.NgungSuDung ? "Ngừng sử dụng" : ban.TrangThai;
                btnNgungSuDung.Text = ban.NgungSuDung ? "Dùng lại" : "Ngừng sử dụng";

                maHDDangMo = ban.TrangThai == "Có khách" ? hoaDonBLL.LayHoaDonMoCuaBan(maBan) : null;
                if (maHDDangMo != null)
                {
                    HoaDonDTO hd = hoaDonBLL.LayTheoMa(maHDDangMo);
                    DataTable ct = hoaDonBLL.LayChiTiet(maHDDangMo);
                    int soMon = 0;
                    foreach (DataRow r in ct.Rows) soMon += (int)r["SoLuong"];
                    lblHDMoMa.Text = hd.MaHD + " · mở lúc " + hd.NgayLap.ToString("HH:mm");
                    lblHDMoTong.Text = soMon + " món · " + GiaoDien.Tien(hd.TongTien);
                    lnkXemHoaDon.Visible = true;
                }
                else
                {
                    lblHDMoMa.Text = "—";
                    lblHDMoTong.Text = "Bàn chưa có hóa đơn đang mở";
                    lnkXemHoaDon.Visible = false;
                }
            }
            catch (Exception ex)
            {
                ThongBao.Loi(ex);
            }
        }

        private void LamMoiForm()
        {
            maBanDangChon = null;
            maHDDangMo = null;
            try
            {
                txtMaBan.Text = banBLL.TaoMaMoi();
            }
            catch (Exception ex)
            {
                ThongBao.Loi(ex);
            }
            txtTenBan.Clear();
            cboKhuVuc.SelectedIndex = 0;
            nudSoGhe.Value = 4;
            txtTrangThai.Text = "Trống";
            btnNgungSuDung.Text = "Ngừng sử dụng";
            lblHDMoMa.Text = "—";
            lblHDMoTong.Text = "Chọn một bàn trên sơ đồ";
            lnkXemHoaDon.Visible = false;
            txtTenBan.Focus();
        }

        private BanDTO LayDuLieuNhap()
        {
            BanDTO ban = new BanDTO();
            ban.MaBan = maBanDangChon;
            ban.TenBan = txtTenBan.Text;
            ban.KhuVuc = cboKhuVuc.Text;
            ban.SoGhe = (int)nudSoGhe.Value;
            return ban;
        }

        private void btnThem_Click(object sender, EventArgs e)
        {
            try
            {
                BanDTO ban = LayDuLieuNhap();
                banBLL.Them(ban);
                ThongBao.ThanhCong("Thêm bàn thành công.");
                maBanDangChon = ban.MaBan;
                TaiSoDo();
                ChonBan(ban.MaBan);
            }
            catch (Exception ex)
            {
                ThongBao.Loi(ex);
            }
        }

        private void btnSua_Click(object sender, EventArgs e)
        {
            try
            {
                banBLL.Sua(LayDuLieuNhap());
                ThongBao.ThanhCong("Cập nhật bàn thành công.");
                TaiSoDo();
            }
            catch (Exception ex)
            {
                ThongBao.Loi(ex);
            }
        }

        public void LamMoiBan()
        {
            TaiSoDo();
            if (maBanDangChon != null) ChonBan(maBanDangChon);
        }

        private void btnDatTruoc_Click(object sender, EventArgs e)
        {
            using (FrmDatBan frm = new FrmDatBan(maBanDangChon))
                frm.ShowDialog(this);
            LamMoiBan();
        }

        private void btnHuyDat_Click(object sender, EventArgs e)
        {
            btnDatTruoc_Click(sender, e);
        }

        private void btnNgungSuDung_Click(object sender, EventArgs e)
        {
            if (maBanDangChon == null)
            {
                ThongBao.CanhBao("Vui lòng chọn một bàn trong danh sách.");
                return;
            }
            if (btnNgungSuDung.Text == "Ngừng sử dụng" && !ThongBao.XacNhan("Bạn có chắc chắn muốn ngừng sử dụng bàn này?"))
                return;
            try
            {
                banBLL.DoiNgungSuDung(maBanDangChon);
                TaiSoDo();
                ChonBan(maBanDangChon);
            }
            catch (Exception ex)
            {
                ThongBao.Loi(ex);
            }
        }

        private void btnLamMoi_Click(object sender, EventArgs e)
        {
            LamMoiForm();
            TaiSoDo();
        }

        private void btnTim_Click(object sender, EventArgs e)
        {
            TaiSoDo();
        }

        private void lnkXemHoaDon_LinkClicked(object sender, LinkLabelLinkClickedEventArgs e)
        {
            if (maHDDangMo == null) return;
            FrmChiTietHoaDon frm = new FrmChiTietHoaDon(maHDDangMo);
            frm.ShowDialog();
            TaiSoDo();
            ChonBan(maBanDangChon);
        }
    }
}
