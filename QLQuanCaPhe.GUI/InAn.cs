using System;
using System.Data;
using System.Drawing;
using System.Drawing.Printing;
using System.Windows.Forms;
using QLQuanCaPhe.DTO;

namespace QLQuanCaPhe.GUI
{
    
    public class InAn
    {
        private static readonly Font fTen = new Font("Segoe UI", 13F, FontStyle.Bold);
        private static readonly Font fTieuDe = new Font("Segoe UI", 11F, FontStyle.Bold);
        private static readonly Font fThuong = new Font("Segoe UI", 8.5F);
        private static readonly Font fDam = new Font("Segoe UI", 8.5F, FontStyle.Bold);
        private static readonly Font fNho = new Font("Segoe UI", 7.5F, FontStyle.Italic);
        private static readonly Font fTong = new Font("Segoe UI", 10.5F, FontStyle.Bold);

        
        private static HoaDonDTO hoaDonIn;
        private static DataTable chiTietIn;
        private static decimal tienKhachDuaIn;
        private static bool inLai;

        private static string tieuDeBang, phuDeBang;
        private static DataTable bangIn;
        private static string[] cotIn, tieuDeCotIn, dongTongIn;
        private static int[] doRongIn;
        private static bool[] canPhaiIn;
        private static int dongHienTai, trangHienTai;

        
        public static void InHoaDon(HoaDonDTO hd, DataTable chiTiet, decimal tienKhachDua, bool laInLai)
        {
            hoaDonIn = hd;
            chiTietIn = chiTiet;
            tienKhachDuaIn = tienKhachDua;
            inLai = laInLai;

            PrintDocument pd = new PrintDocument();
            pd.DocumentName = "Hoa don " + hd.MaHD;
            int chieuCao = 470 + chiTiet.Rows.Count * 34;   
            pd.DefaultPageSettings.PaperSize = new PaperSize("K80", 315, chieuCao);
            pd.DefaultPageSettings.Margins = new Margins(8, 8, 8, 8);
            pd.PrintPage += new PrintPageEventHandler(pd_InHoaDon);
            XemTruoc(pd, 420, 760);
        }

        private static void pd_InHoaDon(object sender, PrintPageEventArgs e)
        {
            Graphics g = e.Graphics;
            float x = e.MarginBounds.Left, rong = e.MarginBounds.Width, y = e.MarginBounds.Top;
            StringFormat giua = new StringFormat { Alignment = StringAlignment.Center };
            StringFormat phai = new StringFormat { Alignment = StringAlignment.Far };
            HoaDonDTO hd = hoaDonIn;

            g.DrawString("SƯƠNG CAFÉ", fTen, Brushes.Black, new RectangleF(x, y, rong, 24), giua); y += 24;
            g.DrawString("Đồ uống & bánh ngọt", fNho, Brushes.Black, new RectangleF(x, y, rong, 16), giua); y += 22;
            g.DrawString(inLai ? "HÓA ĐƠN (IN LẠI)" : "HÓA ĐƠN THANH TOÁN", fTieuDe, Brushes.Black, new RectangleF(x, y, rong, 20), giua); y += 26;

            DateTime ngay = hd.NgayThanhToan ?? hd.NgayLap;
            DongHaiCot(g, "Số: " + hd.MaHD, ngay.ToString("dd/MM/yyyy HH:mm"), fThuong, x, ref y, rong);
            DongHaiCot(g, hd.TenBan == null ? hd.HinhThuc : (hd.TenBan + " – Tại chỗ"), "", fThuong, x, ref y, rong);
            DongHaiCot(g, "Nhân viên: " + hd.TenNV, "", fThuong, x, ref y, rong);
            if (hd.TenKH != null)
                DongHaiCot(g, "Khách: " + hd.TenKH, "", fThuong, x, ref y, rong);
            Ke(g, x, ref y, rong);

            g.DrawString("Món", fDam, Brushes.Black, x, y);
            g.DrawString("SL", fDam, Brushes.Black, new RectangleF(x + rong - 120, y, 30, 16), phai);
            g.DrawString("T.Tiền", fDam, Brushes.Black, new RectangleF(x + rong - 80, y, 80, 16), phai);
            y += 18;
            decimal tamTinh = 0;
            foreach (DataRow r in chiTietIn.Rows)
            {
                decimal thanhTien = (decimal)r["ThanhTien"];
                tamTinh += thanhTien;
                g.DrawString(r["TenMon"].ToString(), fThuong, Brushes.Black, new RectangleF(x, y, rong - 120, 16));
                g.DrawString(r["SoLuong"].ToString(), fThuong, Brushes.Black, new RectangleF(x + rong - 120, y, 30, 16), phai);
                g.DrawString(GiaoDien.So(thanhTien), fThuong, Brushes.Black, new RectangleF(x + rong - 80, y, 80, 16), phai);
                y += 15;
                string dong2 = GiaoDien.So((decimal)r["DonGia"]) + " x " + r["SoLuong"];
                if (r["GhiChu"] != DBNull.Value)
                    dong2 += "  (" + r["GhiChu"] + ")";
                g.DrawString(dong2, fNho, Brushes.Gray, x + 6, y);
                y += 19;
            }
            Ke(g, x, ref y, rong);
            DongHaiCot(g, "Tổng tiền hàng", GiaoDien.So(tamTinh), fThuong, x, ref y, rong);
            DongHaiCot(g, "Giảm giá", hd.GiamGia > 0 ? "-" + GiaoDien.So(hd.GiamGia) : "0", fThuong, x, ref y, rong);
            DongHaiCot(g, "KHÁCH CẦN TRẢ", GiaoDien.Tien(tamTinh - hd.GiamGia), fTong, x, ref y, rong);
            y += 4;
            if (hd.PhuongThucTT != null)
                DongHaiCot(g, "Thanh toán", hd.PhuongThucTT, fThuong, x, ref y, rong);
            if (tienKhachDuaIn > 0)
            {
                DongHaiCot(g, "Tiền khách đưa", GiaoDien.So(tienKhachDuaIn), fThuong, x, ref y, rong);
                DongHaiCot(g, "Tiền thừa", GiaoDien.So(tienKhachDuaIn - (tamTinh - hd.GiamGia)), fThuong, x, ref y, rong);
            }
            if (hd.TenKH != null && hd.TrangThai == "Đã thanh toán")
                DongHaiCot(g, "Điểm tích lũy cộng", "+" + QLQuanCaPhe.BLL.HoaDonBLL.TinhDiem(tamTinh - hd.GiamGia), fThuong, x, ref y, rong);
            Ke(g, x, ref y, rong);
            g.DrawString("Cảm ơn quý khách – hẹn gặp lại!", fNho, Brushes.Black, new RectangleF(x, y, rong, 16), giua);
        }

        private static void DongHaiCot(Graphics g, string trai, string phai, Font f, float x, ref float y, float rong)
        {
            StringFormat canPhai = new StringFormat { Alignment = StringAlignment.Far };
            g.DrawString(trai, f, Brushes.Black, new RectangleF(x, y, rong * 0.62f, f.Height));
            g.DrawString(phai, f, Brushes.Black, new RectangleF(x + rong * 0.38f, y, rong * 0.62f, f.Height), canPhai);
            y += f.Height + 2;
        }

        private static void Ke(Graphics g, float x, ref float y, float rong)
        {
            y += 3;
            using (Pen p = new Pen(Color.Black) { DashStyle = System.Drawing.Drawing2D.DashStyle.Dash })
                g.DrawLine(p, x, y, x + rong, y);
            y += 6;
        }

       
        public static void InBang(string tieuDe, string phuDe, DataTable dt, string[] cot, string[] tieuDeCot,
                                  int[] doRong, bool[] canPhai, string[] dongTong)
        {
            tieuDeBang = tieuDe; phuDeBang = phuDe; bangIn = dt;
            cotIn = cot; tieuDeCotIn = tieuDeCot; doRongIn = doRong; canPhaiIn = canPhai; dongTongIn = dongTong;
            dongHienTai = 0; trangHienTai = 1;

            PrintDocument pd = new PrintDocument();
            pd.DocumentName = tieuDe;
            pd.DefaultPageSettings.Margins = new Margins(60, 60, 60, 60);
            pd.BeginPrint += new PrintEventHandler(pd_BatDauInBang);
            pd.PrintPage += new PrintPageEventHandler(pd_InBang);
            XemTruoc(pd, 900, 760);
        }

        private static void pd_BatDauInBang(object sender, PrintEventArgs e)
        {
            dongHienTai = 0;    
            trangHienTai = 1;
        }

        private static void pd_InBang(object sender, PrintPageEventArgs e)
        {
            Graphics g = e.Graphics;
            float x = e.MarginBounds.Left, y = e.MarginBounds.Top, cao = 24;
            Font fBang = new Font("Segoe UI", 9F);
            Font fBangDam = new Font("Segoe UI", 9F, FontStyle.Bold);
            StringFormat sfTrai = new StringFormat { LineAlignment = StringAlignment.Center, Trimming = StringTrimming.EllipsisCharacter, FormatFlags = StringFormatFlags.NoWrap };
            StringFormat sfPhai = new StringFormat(sfTrai) { Alignment = StringAlignment.Far };

            if (trangHienTai == 1)
            {
                g.DrawString("SƯƠNG CAFÉ", fTieuDe, new SolidBrush(GiaoDien.XanhReu), x, y); y += 24;
                g.DrawString(tieuDeBang.ToUpper(), new Font("Segoe UI", 15F, FontStyle.Bold), Brushes.Black, x, y); y += 32;
                g.DrawString(phuDeBang, fBang, Brushes.DimGray, x, y); y += 26;
            }

           
            float cx = x;
            for (int i = 0; i < cotIn.Length; i++)
            {
                RectangleF o = new RectangleF(cx, y, doRongIn[i], cao);
                g.FillRectangle(new SolidBrush(GiaoDien.SuongMu), o);
                g.DrawString(tieuDeCotIn[i], fBangDam, Brushes.Black, new RectangleF(cx + 4, y, doRongIn[i] - 8, cao), canPhaiIn[i] ? sfPhai : sfTrai);
                cx += doRongIn[i];
            }
            y += cao;

            while (dongHienTai < bangIn.Rows.Count)
            {
                if (y + cao > e.MarginBounds.Bottom - 20)
                {
                    VeChanTrang(g, e);
                    trangHienTai++;
                    e.HasMorePages = true;
                    return;
                }
                DataRow r = bangIn.Rows[dongHienTai];
                cx = x;
                for (int i = 0; i < cotIn.Length; i++)
                {
                    g.DrawString(DinhDangO(r[cotIn[i]]), fBang, Brushes.Black,
                        new RectangleF(cx + 4, y, doRongIn[i] - 8, cao), canPhaiIn[i] ? sfPhai : sfTrai);
                    cx += doRongIn[i];
                }
                y += cao;
                g.DrawLine(new Pen(GiaoDien.SuongMu), x, y, cx, y);
                dongHienTai++;
            }
            if (dongTongIn != null)
            {
                cx = x;
                for (int i = 0; i < cotIn.Length; i++)
                {
                    g.DrawString(dongTongIn[i] ?? "", fBangDam, Brushes.Black,
                        new RectangleF(cx + 4, y, doRongIn[i] - 8, cao), canPhaiIn[i] ? sfPhai : sfTrai);
                    cx += doRongIn[i];
                }
                y += cao;
            }
            y += 16;
            g.DrawString("Ngày in: " + DateTime.Now.ToString("dd/MM/yyyy HH:mm"), fBang, Brushes.DimGray, x, y);
            VeChanTrang(g, e);
            e.HasMorePages = false;
        }

        private static string DinhDangO(object v)
        {
            if (v == DBNull.Value) return "";
            if (v is decimal) return GiaoDien.So((decimal)v);
            if (v is DateTime) return ((DateTime)v).ToString("dd/MM/yyyy");
            return v.ToString();
        }

        private static void VeChanTrang(Graphics g, PrintPageEventArgs e)
        {
            g.DrawString("Trang " + trangHienTai, new Font("Segoe UI", 8F), Brushes.DimGray,
                e.MarginBounds.Right - 60, e.MarginBounds.Bottom + 10);
        }

        private static void XemTruoc(PrintDocument pd, int rong, int cao)
        {
            PrintPreviewDialog dlg = new PrintPreviewDialog();
            dlg.Document = pd;
            dlg.Width = rong;
            dlg.Height = cao;
            dlg.StartPosition = FormStartPosition.CenterScreen;
            dlg.ShowDialog();
        }
    }
}
