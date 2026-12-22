using System;
using System.Data;
using System.Drawing;
using System.Windows.Forms;
using QLQuanCaPhe.BLL;
using QLQuanCaPhe.DTO;

namespace QLQuanCaPhe.GUI
{
   
    public partial class FrmBanHang : Form
    {
        private BanBLL banBLL = new BanBLL();
        private MonBLL monBLL = new MonBLL();
        private LoaiMonBLL loaiMonBLL = new LoaiMonBLL();
        private HoaDonBLL hoaDonBLL = new HoaDonBLL();
        private decimal giamGia = 0;

        private string maBanChon;      
        private string tenBanChon;
        private string maHD;           
        private DataTable gioHang;     
        private bool daThayDoi;        
        private bool dangTai = true;

        public FrmBanHang()
        {
            InitializeComponent();
            GiaoDien.NutXanh(btnDonMoi, btnThemVaoDon, btnLuuGhiChu, btnXacNhan);
            GiaoDien.DinhDangLuoi(dgvThucDon);
            GiaoDien.DinhDangLuoi(dgvDon);
            lstDonCho.IntegralHeight = false;
            lstDonCho.HorizontalScrollbar = true;
            lblDonInfo.AutoEllipsis = lblBanDangChon.AutoEllipsis = true;
            colTMMaMon.MinimumWidth = Px(54);
            colTMDonGia.MinimumWidth = Px(75);
            colDonThanhTien.MinimumWidth = Px(97);
            colDonSoLuong.MinimumWidth = Px(40);
            Resize += (s, e) => XepBanHang();
        }

        private void FrmBanHang_Load(object sender, EventArgs e)
        {
            try
            {
                DataTable loai = loaiMonBLL.LayDanhSach("");
                DataRow tatCa = loai.NewRow();
                tatCa["MaLoai"] = "";
                tatCa["TenLoai"] = "Tất cả";
                loai.Rows.InsertAt(tatCa, 0);
                cboLoaiMon.DataSource = loai;
                cboLoaiMon.DisplayMember = "TenLoai";
                cboLoaiMon.ValueMember = "MaLoai";
            }
            catch (Exception ex)
            {
                ThongBao.Loi(ex);
            }
            cboKhuVuc.SelectedIndex = 0;
            btnThanhToan.Visible = PhanQuyen.CoQuyen(PhanQuyen.THANH_TOAN);
            flpBan.Resize += new EventHandler(flpBan_Resize);
            dangTai = false;
            TaiThucDon();
            HienTheoHinhThuc();
            DonMoi();
        }

      

        private Size KichThuocNutBan()
        {
            int rong = (flpBan.Width - 4 - SystemInformation.VerticalScrollBarWidth) / 3 - 7;
            int cao = flpBan.ClientSize.Height / 4 - 7;
            return new Size(Math.Max(Px(70), rong), Math.Max(Px(43), cao));
        }

        private void TaiSoDoBan()
        {
            if (rdoMangDi.Checked) return;   
            DataTable dt;
            try
            {
                string khuVuc = cboKhuVuc.SelectedIndex <= 0 ? "" : cboKhuVuc.Text;
                dt = banBLL.LayDanhSach("", khuVuc, "", true);    
            }
            catch (Exception ex)
            {
                ThongBao.Loi(ex);
                return;
            }
            flpBan.SuspendLayout();
            while (flpBan.Controls.Count > 0) flpBan.Controls[0].Dispose();
            foreach (DataRow r in dt.Rows)
            {
                Button nut = new Button();
                nut.Size = KichThuocNutBan();
                nut.Margin = new Padding(3);
                nut.FlatStyle = FlatStyle.Flat;
                nut.Font = new Font("Segoe UI", 8.5F);
                nut.Cursor = Cursors.Hand;
                nut.Tag = r["MaBan"].ToString();
                nut.Text = r["TenBan"] + "\r\n" + r["TrangThai"];
                GiaoDien.MauBan(nut, r["TrangThai"].ToString(), false);
                GiaoDien.DanhDauChon(nut, nut.Tag.ToString() == maBanChon);
                nut.Click += new EventHandler(NutBan_Click);
                flpBan.Controls.Add(nut);
            }
            flpBan.ResumeLayout();
        }

        
        private void flpBan_Resize(object sender, EventArgs e)
        {
            Size kichThuoc = KichThuocNutBan();
            foreach (Control nut in flpBan.Controls)
                nut.Size = kichThuoc;
        }

        
        private void NutBan_Click(object sender, EventArgs e)
        {
            if (!BoQuaMonChuaLuu()) return;
            try
            {
                Button nut = (Button)sender;
                BanDTO ban = banBLL.LayTheoMa(nut.Tag.ToString());
                if (ban == null || ban.NgungSuDung)
                {
                    ThongBao.CanhBao("Bàn không còn sử dụng.");
                    return;
                }
                string maMo = null;
                if (ban.TrangThai == "Có khách")
                {
                    maMo = hoaDonBLL.LayHoaDonMoCuaBan(ban.MaBan);
                    if (maMo == null)
                    {
                        ThongBao.CanhBao("Không tìm thấy hóa đơn của bàn này. Hãy mở lại màn hình Bán hàng.");
                        return;
                    }
                }
                else if (ban.TrangThai == "Đã đặt" &&
                         !ThongBao.XacNhan(ban.TenBan + " đã được đặt trước. Đúng khách đặt đã đến nhận bàn?"))
                {
                    return;
                }
                maHD = maMo;
                maBanChon = ban.MaBan;
                tenBanChon = ban.TenBan;
                NapDon();
            }
            catch (Exception ex) { ThongBao.Loi(ex); }
            finally { TaiSoDoBan(); }
        }

        
        private void TaiDonCho()
        {
            dangTai = true;
            try
            {
                lstDonCho.DisplayMember = "HienThi";
                lstDonCho.ValueMember = "MaHD";
                lstDonCho.DataSource = hoaDonBLL.LayDonCho(rdoMangDi.Checked);
                lstDonCho.ClearSelected();
            }
            catch (Exception ex) { ThongBao.Loi(ex); }
            finally { dangTai = false; }
        }

        private void lstDonCho_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (dangTai || lstDonCho.SelectedValue == null) return;
            string maChon = lstDonCho.SelectedValue.ToString();
            if (rdoMangDi.Checked)
            {
               
                if (!BoQuaMonChuaLuu())
                {
                    dangTai = true;
                    if (maHD == null) lstDonCho.ClearSelected();
                    else lstDonCho.SelectedValue = maHD;
                    dangTai = false;
                    return;
                }
                maHD = maChon;
                maBanChon = tenBanChon = null;
                NapDon();
                return;
            }
           
            using FrmChiTietHoaDon frm = new FrmChiTietHoaDon(maChon);
            frm.ShowDialog(this);
            LamMoiBan();
        }

        public void LamMoiBan()
        {
            TaiSoDoBan();
            TaiDonCho();
        }

        
        private void HienTheoHinhThuc()
        {
            bool taiCho = rdoTaiCho.Checked;
            cboKhuVuc.Visible = taiCho;
            flpBan.Visible = taiCho;
            pnlMau1.Visible = lblMau1.Visible = taiCho;
            pnlMau2.Visible = lblMau2.Visible = taiCho;
            pnlMau3.Visible = lblMau3.Visible = taiCho;
            lblDonCho.Text = taiCho ? "Đơn khách gọi · chờ xác nhận" : "Đơn mang đi · chưa thanh toán";
            XepBanHang();
        }

        private void rdoHinhThuc_CheckedChanged(object sender, EventArgs e)
        {
            if (dangTai || !((RadioButton)sender).Checked) return;
            if (!BoQuaMonChuaLuu())
            {
                dangTai = true;
                if (sender == rdoTaiCho) rdoMangDi.Checked = true;
                else rdoTaiCho.Checked = true;
                dangTai = false;
                return;
            }
            HienTheoHinhThuc();
            DonMoi();
        }

        private void cboKhuVuc_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (!dangTai) TaiSoDoBan();
        }

        private void DonMoi()
        {
            maHD = maBanChon = tenBanChon = null;
            NapDon();
            LamMoiBan();
        }

        private void btnDonMoi_Click(object sender, EventArgs e)
        {
            if (BoQuaMonChuaLuu()) DonMoi();
        }

        
        internal bool BoQuaMonChuaLuu()
        {
            if (!daThayDoi || gioHang == null || gioHang.Rows.Count == 0) return true;
            return ThongBao.XacNhan("Đơn hiện tại chưa bấm Xác nhận. Bỏ các món vừa chọn?");
        }

       

        private void TaiThucDon()
        {
            if (dangTai) return;
            try
            {
                string maLoai = cboLoaiMon.SelectedValue == null ? "" : cboLoaiMon.SelectedValue.ToString();
                dgvThucDon.DataSource = monBLL.LayMonDangBan(txtTimMon.Text.Trim(), maLoai);
            }
            catch (Exception ex)
            {
                ThongBao.Loi(ex);
            }
        }

        private void txtTimMon_TextChanged(object sender, EventArgs e)
        {
            TaiThucDon();
        }

        private void cboLoaiMon_SelectedIndexChanged(object sender, EventArgs e)
        {
            TaiThucDon();
        }

        private void dgvThucDon_CellDoubleClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex >= 0) ThemMonVaoDon();
        }

        private void btnThemVaoDon_Click(object sender, EventArgs e)
        {
            ThemMonVaoDon();
        }

        
        private void ThemMonVaoDon()
        {
            if (dgvThucDon.CurrentRow == null)
            {
                ThongBao.CanhBao("Vui lòng chọn món trong thực đơn.");
                return;
            }
            if (rdoTaiCho.Checked && maBanChon == null)
            {
                ThongBao.CanhBao("Chọn bàn trên sơ đồ trước khi gọi món tại chỗ.");
                return;
            }
            string maMon = dgvThucDon.CurrentRow.Cells["colTMMaMon"].Value.ToString();
            DataRow dong = TimMon(maMon);
            if (dong == null)
            {
                dong = gioHang.NewRow();
                dong["MaMon"] = maMon;
                dong["TenMon"] = dgvThucDon.CurrentRow.Cells["colTMTenMon"].Value.ToString();
                dong["DonGia"] = Convert.ToDecimal(dgvThucDon.CurrentRow.Cells["colTMDonGia"].Value);
                dong["SoLuong"] = 0;
                dong["GhiChu"] = "";
                gioHang.Rows.Add(dong);
            }
            if ((int)dong["SoLuong"] >= 999)
            {
                ThongBao.CanhBao("Mỗi món tối đa 999 phần.");
                return;
            }
            dong["SoLuong"] = (int)dong["SoLuong"] + 1;
            TinhThanhTien(dong);
            daThayDoi = true;
            HienDon();
            ChonDongDon(maMon);
        }


        private DataTable TaoGioHangRong()
        {
            DataTable dt = new DataTable();
            dt.Columns.Add("MaMon", typeof(string));
            dt.Columns.Add("TenMon", typeof(string));
            dt.Columns.Add("SoLuong", typeof(int));
            dt.Columns.Add("DonGia", typeof(decimal));
            dt.Columns.Add("ThanhTien", typeof(decimal));
            dt.Columns.Add("GhiChu", typeof(string));
            return dt;
        }

        private void NapDon()
        {
            gioHang = TaoGioHangRong();
            giamGia = 0;
            daThayDoi = false;
            if (maHD != null)
            {
                try
                {
                    HoaDonDTO hd = hoaDonBLL.LayTheoMa(maHD);
                    if (hd == null || hd.TrangThai != "Chưa thanh toán")
                    {
                        ThongBao.CanhBao("Đơn không còn mở.");
                        maHD = maBanChon = tenBanChon = null;
                    }
                    else
                    {
                        maBanChon = hd.MaBan;
                        tenBanChon = hd.TenBan;
                        giamGia = hd.GiamGia;
                        foreach (DataRow r in hoaDonBLL.LayChiTiet(maHD).Rows)
                        {
                            DataRow dong = gioHang.NewRow();
                            dong["MaMon"] = r["MaMon"];
                            dong["TenMon"] = r["TenMon"];
                            dong["SoLuong"] = r["SoLuong"];
                            dong["DonGia"] = r["DonGia"];
                            dong["GhiChu"] = r["GhiChu"] == DBNull.Value ? "" : r["GhiChu"].ToString();
                            TinhThanhTien(dong);
                            gioHang.Rows.Add(dong);
                        }
                    }
                }
                catch (Exception ex)
                {
                    ThongBao.Loi(ex);
                }
            }
            HienDon();
        }

       
        private void HienDon()
        {
            dgvDon.DataSource = gioHang;
            decimal tamTinh = 0;
            foreach (DataRow r in gioHang.Rows) tamTinh += (decimal)r["ThanhTien"];

            string noi = rdoMangDi.Checked ? "Mang đi" : (tenBanChon ?? "Tại chỗ · chưa chọn bàn");
            lblDonInfo.Text = noi + " · " + (maHD ?? "đơn mới") + (daThayDoi ? " (chưa lưu)" : "");
            if (rdoMangDi.Checked) lblBanDangChon.Text = "Mang đi · không gán bàn";
            else if (tenBanChon != null) lblBanDangChon.Text = "Đang chọn: " + tenBanChon;
            else lblBanDangChon.Text = "Chọn bàn trên sơ đồ để gọi món";

            lblTamTinh.Text = GiaoDien.Tien(tamTinh);
            lblGiamGia.Text = GiaoDien.Tien(giamGia);
            lblCanTra.Text = GiaoDien.Tien(tamTinh - giamGia);

            bool coMon = gioHang.Rows.Count > 0;
            btnTang.Enabled = btnGiam.Enabled = btnBoMon.Enabled = btnLuuGhiChu.Enabled = coMon;
            btnXacNhan.Enabled = coMon && daThayDoi;
            btnThanhToan.Enabled = coMon && maHD != null && !daThayDoi;
            if (!coMon) txtGhiChu.Clear();
            GiaoDien.DatTrangThai(this, rdoMangDi.Checked ? "Bán mang đi" : "Bán tại chỗ",
                maHD == null ? "" : "Đang mở: " + maHD + " · " + gioHang.Rows.Count + " loại món · " + GiaoDien.Tien(tamTinh - giamGia));
        }

        private void TinhThanhTien(DataRow dong)
        {
            dong["ThanhTien"] = (int)dong["SoLuong"] * (decimal)dong["DonGia"];
        }

        private DataRow TimMon(string maMon)
        {
            foreach (DataRow r in gioHang.Rows)
                if (r["MaMon"].ToString() == maMon) return r;
            return null;
        }

        private DataRow DongDangChon()
        {
            if (dgvDon.CurrentRow == null || dgvDon.CurrentRow.DataBoundItem == null) return null;
            return ((DataRowView)dgvDon.CurrentRow.DataBoundItem).Row;
        }

        private void ChonDongDon(string maMon)
        {
            foreach (DataGridViewRow r in dgvDon.Rows)
                if (((DataRowView)r.DataBoundItem)["MaMon"].ToString() == maMon)
                {
                    dgvDon.CurrentCell = r.Cells["colDonTenMon"];
                    r.Selected = true;
                    return;
                }
        }

        private void dgvDon_SelectionChanged(object sender, EventArgs e)
        {
            DataRow dong = DongDangChon();
            if (dong != null) txtGhiChu.Text = dong["GhiChu"].ToString();
        }

       
        private void DoiSoLuong(int thayDoi)
        {
            DataRow dong = DongDangChon();
            if (dong == null)
            {
                ThongBao.CanhBao("Vui lòng chọn món trên đơn.");
                return;
            }
            string maMon = dong["MaMon"].ToString();
            int soMoi = (int)dong["SoLuong"] + thayDoi;
            if (soMoi > 999)
            {
                ThongBao.CanhBao("Mỗi món tối đa 999 phần.");
                return;
            }
            if (soMoi <= 0)
            {
                if (!ChoBoMon()) return;
                gioHang.Rows.Remove(dong);
            }
            else
            {
                dong["SoLuong"] = soMoi;
                TinhThanhTien(dong);
            }
            daThayDoi = true;
            HienDon();
            if (soMoi > 0) ChonDongDon(maMon);
        }

        private void btnTang_Click(object sender, EventArgs e)
        {
            DoiSoLuong(1);
        }

        private void btnGiam_Click(object sender, EventArgs e)
        {
            DoiSoLuong(-1);
        }

        private bool ChoBoMon()
        {
            if (maHD == null || gioHang.Rows.Count > 1) return true;
            ThongBao.CanhBao("Đơn đã lưu phải còn ít nhất một món. Muốn bỏ cả đơn, hãy nhờ quản lý hủy hóa đơn.");
            return false;
        }

        private void btnBoMon_Click(object sender, EventArgs e)
        {
            DataRow dong = DongDangChon();
            if (dong == null)
            {
                ThongBao.CanhBao("Vui lòng chọn món trên đơn.");
                return;
            }
            if (!ChoBoMon()) return;
            gioHang.Rows.Remove(dong);
            daThayDoi = true;
            HienDon();
        }

        private void btnLuuGhiChu_Click(object sender, EventArgs e)
        {
            DataRow dong = DongDangChon();
            if (dong == null)
            {
                ThongBao.CanhBao("Vui lòng chọn món trên đơn.");
                return;
            }
            dong["GhiChu"] = txtGhiChu.Text.Trim();
            daThayDoi = true;
            HienDon();
            ChonDongDon(dong["MaMon"].ToString());
        }


        private void btnXacNhan_Click(object sender, EventArgs e)
        {
            try
            {
                maHD = hoaDonBLL.LuuDon(maHD, maBanChon, rdoMangDi.Checked, gioHang);
                ThongBao.ThanhCong("Đã lưu đơn " + maHD + ".");
                NapDon();
                LamMoiBan();
            }
            catch (Exception ex)
            {
                ThongBao.Loi(ex);
            }
        }

        private void btnThanhToan_Click(object sender, EventArgs e)
        {
            if (maHD == null || daThayDoi)
            {
                ThongBao.CanhBao("Bấm Xác nhận để lưu đơn trước khi thanh toán.");
                return;
            }
            using (FrmThanhToan frm = new FrmThanhToan(maHD))
            {
                if (frm.ShowDialog(this) == DialogResult.OK) DonMoi();
                else NapDon();
            }
        }

       
        private int Px(int n) => (int)Math.Round(n * DeviceDpi / 96.0);

        private void XepBanHang()
        {
            int le = Px(10), cach = Px(8), cao = ClientSize.Height - 2 * le;
            int rong = ClientSize.Width - 4 * le;
            if (rong < Px(900) || cao < Px(440)) return;
            int trai = rong * 31 / 100, phai = rong * 32 / 100;
            int giua = rong - trai - phai;
            SuspendLayout();
            grpBan.SetBounds(le, le, trai, cao);
            grpThucDon.SetBounds(trai + 2 * le, le, giua, cao);
            grpDon.SetBounds(ClientSize.Width - le - phai, le, phai, cao);

            
            int w = trai - 2 * le;
            bool taiCho = rdoTaiCho.Checked;
            int y = Px(26);
            rdoTaiCho.Location = new Point(le, y);
            rdoMangDi.Location = new Point(rdoTaiCho.Right + cach, y);
            int x = rdoMangDi.Right + cach;
            cboKhuVuc.SetBounds(x, y - Px(2), trai - le - x, Px(28));
            int dau = Math.Max(cboKhuVuc.Bottom, rdoMangDi.Bottom) + cach;
            int cuoi = cao - Px(42);
            int caoBan = (cuoi - dau - Px(30)) * 56 / 100;
            flpBan.SetBounds(le, dau, w, caoBan);
            Panel[] mau = { pnlMau1, pnlMau2, pnlMau3 };
            Label[] chu = { lblMau1, lblMau2, lblMau3 };
            for (int i = 0; i < 3; i++)
            {
                int cot = le + i * w / 3;
                mau[i].SetBounds(cot, flpBan.Bottom + Px(8), Px(14), Px(14));
                chu[i].Location = new Point(cot + Px(18), flpBan.Bottom + Px(5));
            }
            y = taiCho ? flpBan.Bottom + Px(30) : dau;
            pnlDonCho.SetBounds(le, y, w, cuoi - y);
            lblDonCho.Location = Point.Empty;
            btnDonMoi.SetBounds(0, pnlDonCho.Height - Px(35), w, Px(35));
            int tren = lblDonCho.Bottom + Px(4);
            lstDonCho.SetBounds(0, tren, w, btnDonMoi.Top - cach - tren);
            lblBanDangChon.SetBounds(le, cuoi + Px(5), w, Px(28));

         
            w = giua - 2 * le;
            txtTimMon.SetBounds(le, Px(25), w / 2, Px(28));
            x = txtTimMon.Right + cach;
            cboLoaiMon.SetBounds(x, Px(25), giua - le - x, Px(28));
            int day = cao - le - Px(39);
            btnThemVaoDon.SetBounds(le, day, w, Px(39));
            y = Math.Max(txtTimMon.Bottom, cboLoaiMon.Bottom) + cach;
            dgvThucDon.SetBounds(le, y, w, day - cach - y);

            
            w = phai - 2 * le;
            int nua = (w - cach) / 2;
            btnXacNhan.SetBounds(le, day, nua, Px(39));
            btnThanhToan.SetBounds(le + nua + cach, day, w - nua - cach, Px(39));
            y = day - Px(45);
            lblKCanTra.Location = new Point(le, y + Px(6));
            x = lblKCanTra.Right + Px(4);
            lblCanTra.SetBounds(x, y, phai - le - x, Px(36));
            lblKGiamGia.Location = new Point(le, y - Px(25));
            lblGiamGia.SetBounds(le + nua, y - Px(26), w - nua, Px(23));
            lblKTamTinh.Location = new Point(le, y - Px(51));
            lblTamTinh.SetBounds(le + nua, y - Px(52), w - nua, Px(23));
            pnlKe.SetBounds(le, y - Px(60), w, 1);
            y = pnlKe.Top - Px(40);
            btnLuuGhiChu.SetBounds(phai - le - Px(72), y, Px(72), Px(31));
            txtGhiChu.SetBounds(le, y + Px(2), btnLuuGhiChu.Left - cach - le, Px(28));
            y -= Px(40);
            btnTang.SetBounds(le, y, Px(46), Px(32));
            btnGiam.SetBounds(btnTang.Right + cach, y, Px(46), Px(32));
            x = btnGiam.Right + cach;
            btnBoMon.SetBounds(x, y, phai - le - x, Px(32));
            lblDonInfo.SetBounds(le, Px(23), w, Px(25));
            int top = lblDonInfo.Bottom + Px(4);
            dgvDon.SetBounds(le, top, w, y - cach - top);
            ResumeLayout(true);
        }
    }
}
