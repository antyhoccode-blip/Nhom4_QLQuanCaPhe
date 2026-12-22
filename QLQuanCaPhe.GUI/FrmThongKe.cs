using System;
using System.Collections.Generic;
using System.Data;
using System.Drawing;
using System.Windows.Forms;
using QLQuanCaPhe.BLL;
using QLQuanCaPhe.DTO;

namespace QLQuanCaPhe.GUI
{
    
    public partial class FrmThongKe : Form
    {
        private ThongKeBLL thongKeBLL = new ThongKeBLL();
        private DataTable dtMon, dtNhanVien;
        private List<string> nhanBieuDo = new List<string>();
        private List<decimal> giaTriBieuDo = new List<decimal>();
        private bool laXuatExcel;   

        private static readonly string[] THU = { "CN", "T2", "T3", "T4", "T5", "T6", "T7" };

        public FrmThongKe()
        {
            InitializeComponent();
            pnlBieuDo.Resize += (s, e) => pnlBieuDo.Invalidate();
            pnlTop.Resize += (s, e) => pnlTop.Invalidate();
        }

        private void FrmThongKe_Load(object sender, EventArgs e)
        {
            dtpDenNgay.Value = DateTime.Today;
            dtpTuNgay.Value = DateTime.Today.AddDays(-6);   
            cboXemTheo.SelectedIndex = 0;
            Xem();
        }

        private void btnXem_Click(object sender, EventArgs e)
        {
            Xem();
        }

        private void Xem()
        {
            DateTime tu = dtpTuNgay.Value.Date, den = dtpDenNgay.Value.Date;
            bool theoThang = cboXemTheo.SelectedIndex == 1;
            try
            {
                DataTable dtDoanhThu = thongKeBLL.DoanhThu(tu, den, theoThang);
                dtMon = thongKeBLL.MonBanChay(tu, den);
                dtNhanVien = thongKeBLL.DoanhThuNhanVien(tu, den);
                TongQuanDTO tq = thongKeBLL.TongQuan(tu, den);

               
                lblDoanhThu.Text = GiaoDien.Tien(tq.DoanhThu);
                DatSoSanh(lblSoSanhDoanhThu, tq.DoanhThu, tq.DoanhThuKyTruoc, true);
                lblSoHoaDon.Text = tq.SoHoaDon.ToString();
                lblSoSanhHoaDon.Text = (tq.SoHoaDon >= tq.SoHoaDonKyTruoc ? "▲ " : "▼ ") +
                                       Math.Abs(tq.SoHoaDon - tq.SoHoaDonKyTruoc) + " hóa đơn so với kỳ trước";
                lblSoSanhHoaDon.ForeColor = tq.SoHoaDon >= tq.SoHoaDonKyTruoc ? GiaoDien.XanhDangBan : GiaoDien.DoGach;
                lblTrungBinh.Text = GiaoDien.Tien(tq.TrungBinh);
                DatSoSanh(lblSoSanhTrungBinh, tq.TrungBinh, tq.TrungBinhKyTruoc, false);
                lblMonBanChay.Text = tq.MonBanChay ?? "—";
                lblSoLuongMonBanChay.Text = tq.MonBanChay == null ? "" : tq.SoLuongMonBanChay + " " + tq.DVTMonBanChay;

                
                nhanBieuDo.Clear();
                giaTriBieuDo.Clear();
                if (theoThang)
                {
                    foreach (DataRow r in dtDoanhThu.Rows)
                    {
                        nhanBieuDo.Add(((DateTime)r["Ngay"]).ToString("MM/yyyy"));
                        giaTriBieuDo.Add((decimal)r["DoanhThu"]);
                    }
                }
                else
                {
                    for (DateTime d = tu; d <= den; d = d.AddDays(1))
                    {
                        decimal v = 0;
                        foreach (DataRow r in dtDoanhThu.Rows)
                            if ((DateTime)r["Ngay"] == d) v = (decimal)r["DoanhThu"];
                        nhanBieuDo.Add(THU[(int)d.DayOfWeek] + " " + d.ToString("dd/MM"));
                        giaTriBieuDo.Add(v);
                    }
                }
                grpBieuDo.Text = theoThang ? "Doanh thu theo tháng (triệu đồng)" : "Doanh thu theo ngày (triệu đồng)";
                pnlBieuDo.Invalidate();
                pnlTop.Invalidate();
                GiaoDien.DatTrangThai(this, "Số liệu " + tu.ToString("dd/MM") + " – " + den.ToString("dd/MM/yyyy") +
                    " · " + tq.SoHoaDon + " hóa đơn đã thanh toán", "Chỉ Quản lý xem được màn hình này");
            }
            catch (Exception ex)
            {
                ThongBao.Loi(ex);
            }
        }

        private void DatSoSanh(Label lbl, decimal hienTai, decimal kyTruoc, bool ghiChu)
        {
            if (kyTruoc == 0)
            {
                lbl.Text = "Kỳ trước chưa có số liệu";
                lbl.ForeColor = GiaoDien.ChuPhu;
                return;
            }
            decimal phanTram = Math.Round((hienTai - kyTruoc) * 100 / kyTruoc);
            lbl.Text = (phanTram >= 0 ? "▲ " : "▼ ") + Math.Abs(phanTram) + "%" + (ghiChu ? " so với kỳ trước" : "");
            lbl.ForeColor = phanTram >= 0 ? GiaoDien.XanhDangBan : GiaoDien.DoGach;
        }

       

        private void pnlBieuDo_Paint(object sender, PaintEventArgs e)
        {
            Graphics g = e.Graphics;
            g.SmoothingMode = System.Drawing.Drawing2D.SmoothingMode.AntiAlias;
            using Font fNho = new Font("Segoe UI", 8F);
            int trai = 52 * DeviceDpi / 96, tren = 30 * DeviceDpi / 96;
            int duoi = 34 * DeviceDpi / 96, phai = 28 * DeviceDpi / 96;
            using Pen luoi = new Pen(GiaoDien.SuongMu);
            using Font dam = new Font("Segoe UI", 8.5F, FontStyle.Bold);
            using Brush noiBat = new SolidBrush(GiaoDien.XanhReu);
            using Brush thuong = new SolidBrush(GiaoDien.Matcha);
            int rong = pnlBieuDo.Width - trai - phai, cao = pnlBieuDo.Height - tren - duoi;
            if (giaTriBieuDo.Count == 0)
            {
                g.DrawString("Không có số liệu trong khoảng đã chọn.", Font, Brushes.Gray, trai, tren + cao / 2);
                return;
            }

           
            decimal lonNhat = 0;
            foreach (decimal v in giaTriBieuDo) if (v > lonNhat) lonNhat = v;
            double dinh = Math.Max(0.5, Math.Ceiling((double)lonNhat / 1000000 / 0.5) * 0.5);
            int soVach = 5;
            for (int i = 0; i <= soVach; i++)
            {
                float y = tren + cao - (float)cao * i / soVach;
                g.DrawLine(luoi, trai, y, trai + rong, y);
                string nhan = (dinh * i / soVach).ToString("0.##");
                SizeF kt = g.MeasureString(nhan, fNho);
                g.DrawString(nhan, fNho, Brushes.DimGray, trai - kt.Width - 4, y - kt.Height / 2);
            }

            int n = giaTriBieuDo.Count;
            float o = (float)rong / n;
            float rongCot = Math.Min(42f, o * 0.6f);
            int cotCaoNhat = giaTriBieuDo.IndexOf(lonNhat);
            float doRong = 1;
            foreach (string ten in nhanBieuDo)
                doRong = Math.Max(doRong, g.MeasureString(ten, fNho).Width + 6);
            int buocNhan = Math.Max(1, (int)Math.Ceiling(doRong / Math.Max(1f, o)));  
            for (int i = 0; i < n; i++)
            {
                float h = (float)((double)giaTriBieuDo[i] / 1000000 / dinh * cao);
                float x = trai + o * i + (o - rongCot) / 2;
                Brush mau = i == cotCaoNhat ? noiBat : thuong;
                g.FillRectangle(mau, x, tren + cao - h, rongCot, h);
                if (i == cotCaoNhat && lonNhat > 0)
                {
                    string gt = ((double)lonNhat / 1000000).ToString("0.##");
                    SizeF kt = g.MeasureString(gt, dam);
                    g.DrawString(gt, dam, noiBat,
                        x + rongCot / 2 - kt.Width / 2, tren + cao - h - kt.Height - 2);
                }
                if (i % buocNhan == 0)
                {
                    SizeF kt = g.MeasureString(nhanBieuDo[i], fNho);
                    g.DrawString(nhanBieuDo[i], fNho, Brushes.DimGray, x + rongCot / 2 - kt.Width / 2, tren + cao + 6);
                }
            }
        }

        private void pnlTop_Paint(object sender, PaintEventArgs e)
        {
            Graphics g = e.Graphics;
            using Font thuong = new Font("Segoe UI", 9.5F);
            using Font dam = new Font("Segoe UI", 9.5F, FontStyle.Bold);
            using Brush chu = new SolidBrush(GiaoDien.XanhReu);
            using Brush nen = new SolidBrush(GiaoDien.SuongMu);
            using Brush nhan = new SolidBrush(GiaoDien.CamDat);
            using Brush mau = new SolidBrush(GiaoDien.Matcha);
            using StringFormat cat = new StringFormat
            {
                FormatFlags = StringFormatFlags.NoWrap,
                Trimming = StringTrimming.EllipsisCharacter
            };
            float rong = pnlTop.ClientSize.Width - 12;
            float dong = pnlTop.ClientSize.Height / 15f;
            float y = 2;
            if (dtMon == null || dtMon.Rows.Count == 0)
            {
                g.DrawString("Chưa có món nào được bán.", thuong, Brushes.Gray, 4, y);
                return;
            }
            int lonNhat = Math.Max(1, (int)dtMon.Rows[0]["SoLuongBan"]);
            for (int i = 0; i < Math.Min(5, dtMon.Rows.Count); i++)
            {
                DataRow r = dtMon.Rows[i];
                int sl = (int)r["SoLuongBan"];
                float benPhai = rong - g.MeasureString(sl.ToString(), dam).Width;
                g.DrawString((i + 1) + ". " + r["TenMon"], thuong, chu,
                    new RectangleF(4, y, Math.Max(1, benPhai - 8), dong), cat);
                g.DrawString(sl.ToString(), dam, chu, benPhai, y);
                y += dong;
                g.FillRectangle(nen, 4, y, rong, dong / 3);
                g.FillRectangle(i == 0 ? nhan : mau, 4, y, rong * sl / lonNhat, dong / 3);
                y += dong;
            }
            g.DrawString("Doanh thu theo nhân viên", dam, chu, 4, y);
            y += dong;
            if (dtNhanVien == null) return;
            for (int i = 0; i < Math.Min(3, dtNhanVien.Rows.Count); i++)
            {
                DataRow r = dtNhanVien.Rows[i];
                string tien = GiaoDien.Tien((decimal)r["DoanhThu"]);
                float x = rong - g.MeasureString(tien, dam).Width;
                g.DrawString(r["TenNV"] + " (" + r["SoHoaDon"] + " HĐ)", thuong, chu,
                    new RectangleF(4, y, Math.Max(1, x - 8), dong), cat);
                g.DrawString(tien, dam, chu, x, y);
                y += dong;
            }
        }

        

        private void btnInBaoCao_Click(object sender, EventArgs e)
        {
            laXuatExcel = false;
            cmsBaoCao.Show(btnInBaoCao, 0, btnInBaoCao.Height);
        }

        private void btnXuatExcel_Click(object sender, EventArgs e)
        {
            laXuatExcel = true;
            cmsBaoCao.Show(btnXuatExcel, 0, btnXuatExcel.Height);
        }

        private string KhoangNgay()
        {
            return "Từ " + dtpTuNgay.Value.ToString("dd/MM/yyyy") + " đến " + dtpDenNgay.Value.ToString("dd/MM/yyyy") +
                   " · chỉ tính hóa đơn đã thanh toán";
        }

        
        private decimal Tong(DataTable dt, string cot)
        {
            decimal tong = 0;
            foreach (DataRow r in dt.Rows) tong += Convert.ToDecimal(r[cot]);
            return tong;
        }

        private void XuatBaoCao(string tieuDe, DataTable dt, string[] cot, string[] tieuDeCot, int[] doRong, bool[] canPhai,
                                string[] dongTong, string tenFile)
        {
            if (dt.Rows.Count == 0)
            {
                ThongBao.CanhBao("Không có số liệu trong khoảng đã chọn.");
                return;
            }
            if (laXuatExcel)
            {
                XuatFile.LuuCSV(dt, cot, tieuDeCot, tenFile + "_" + dtpTuNgay.Value.ToString("yyyyMMdd") + "_" + dtpDenNgay.Value.ToString("yyyyMMdd"));
            }
            else
            {
                try
                {
                    InAn.InBang(tieuDe, KhoangNgay(), dt, cot, tieuDeCot, doRong, canPhai, dongTong);
                }
                catch (Exception)
                {
                    ThongBao.CanhBao("Không thể in báo cáo. Vui lòng kiểm tra máy in.");
                }
            }
        }

        private void mnuDoanhThuNgay_Click(object sender, EventArgs e)
        {
            try
            {
                DataTable dt = thongKeBLL.DoanhThu(dtpTuNgay.Value, dtpDenNgay.Value, false);
                XuatBaoCao("Báo cáo doanh thu theo ngày", dt,
                    new string[] { "Ngay", "SoHoaDon", "DoanhThu" },
                    new string[] { "Ngày", "Số hóa đơn", "Doanh thu (đ)" },
                    new int[] { 260, 200, 247 }, new bool[] { false, true, true },
                    new string[] { "Tổng cộng", GiaoDien.So(Tong(dt, "SoHoaDon")), GiaoDien.So(Tong(dt, "DoanhThu")) },
                    "DoanhThuTheoNgay");
            }
            catch (Exception ex)
            {
                ThongBao.Loi(ex);
            }
        }

        private void mnuMonBanChay_Click(object sender, EventArgs e)
        {
            try
            {
                DataTable dt = thongKeBLL.MonBanChay(dtpTuNgay.Value, dtpDenNgay.Value);
                XuatBaoCao("Báo cáo món bán chạy", dt,
                    new string[] { "MaMon", "TenMon", "TenLoai", "SoLuongBan", "DoanhThu" },
                    new string[] { "Mã món", "Tên món", "Loại", "Số lượng", "Doanh thu (đ)" },
                    new int[] { 70, 220, 150, 100, 167 }, new bool[] { false, false, false, true, true },
                    new string[] { "", "Tổng cộng", "", GiaoDien.So(Tong(dt, "SoLuongBan")), GiaoDien.So(Tong(dt, "DoanhThu")) },
                    "MonBanChay");
            }
            catch (Exception ex)
            {
                ThongBao.Loi(ex);
            }
        }

        private void mnuDoanhThuNhanVien_Click(object sender, EventArgs e)
        {
            try
            {
                DataTable dt = thongKeBLL.DoanhThuNhanVien(dtpTuNgay.Value, dtpDenNgay.Value);
                XuatBaoCao("Báo cáo doanh thu theo nhân viên", dt,
                    new string[] { "MaNV", "TenNV", "ChucVu", "SoHoaDon", "DoanhThu" },
                    new string[] { "Mã NV", "Nhân viên", "Chức vụ", "Số hóa đơn", "Doanh thu (đ)" },
                    new int[] { 70, 210, 130, 110, 187 }, new bool[] { false, false, false, true, true },
                    new string[] { "", "Tổng cộng", "", GiaoDien.So(Tong(dt, "SoHoaDon")), GiaoDien.So(Tong(dt, "DoanhThu")) },
                    "DoanhThuTheoNhanVien");
            }
            catch (Exception ex)
            {
                ThongBao.Loi(ex);
            }
        }
    }
}
