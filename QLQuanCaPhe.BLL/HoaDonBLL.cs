using System;
using System.Configuration;
using System.Data;
using System.Data.SqlClient;
using System.Diagnostics;
using System.IO;
using System.Net.Http;
using QLQuanCaPhe.DAL;
using QLQuanCaPhe.DTO;

namespace QLQuanCaPhe.BLL
{
    public class HoaDonBLL
    {
        private HoaDonDAL dal = new HoaDonDAL();
        private ChiTietHoaDonDAL chiTietDAL = new ChiTietHoaDonDAL();
        private MonDAL monDAL = new MonDAL();
        private BanDAL banDAL = new BanDAL();


       

        public DataTable LayDanhSach(string tuKhoa, DateTime tuNgay, DateTime denNgay, string hinhThuc, string trangThai)
        {
            PhanQuyen.KiemTra(PhanQuyen.HOA_DON);
            if (tuNgay.Date > denNgay.Date)
                throw new BLLException("Ngày bắt đầu không được sau ngày kết thúc.");
            try
            {
                return dal.LayDanhSach((tuKhoa ?? "").Trim(), tuNgay, denNgay, hinhThuc, trangThai);
            }
            catch (SqlException ex)
            {
                throw XuLyLoi.TuSql(ex, "Không thể tải danh sách hóa đơn.");
            }
        }

        public HoaDonDTO LayTheoMa(string maHD)
        {
            try
            {
                return dal.LayTheoMa(maHD);
            }
            catch (SqlException ex)
            {
                throw XuLyLoi.TuSql(ex, "Không thể tải hóa đơn.");
            }
        }

        
        public void NhanDon(HoaDonDTO hd, DataTable mon)
        {
            PhanQuyen.KiemTra(PhanQuyen.HOA_DON);
            if (hd.TrangThai != "Chờ xác nhận")
                throw new BLLException("Chỉ nhận được đơn đang chờ xác nhận.");
            if (mon.Rows.Count == 0)
                throw new BLLException("Đơn chưa có món nào.");
            try
            {
                if (hd.MaBan != null)
                {
                    BanDTO ban = banDAL.LayTheoMa(hd.MaBan);
                    if (ban == null || ban.NgungSuDung)
                        throw new BLLException("Bàn của đơn này không còn sử dụng.");
                    if (ban.TrangThai == "Có khách")
                        throw new BLLException(ban.TenBan + " đang có khách. Thanh toán hóa đơn cũ trước khi nhận đơn mới.");
                }
                NhatKyDTO nk = NhatKyBLL.Tao("Nhận đơn", "HoaDon", "Nhận đơn " + hd.MaHD);
                dal.NhanDon(hd, nk);
            }
            catch (InvalidOperationException ex)
            {
                throw new BLLException(ex.Message, ex);
            }
            catch (SqlException ex)
            {
                throw XuLyLoi.TuSql(ex, "Không thể nhận đơn. Hãy kiểm tra lại bàn và hóa đơn.");
            }
        }

        public DataTable LayChiTiet(string maHD)
        {
            try
            {
                return chiTietDAL.LayTheoHoaDon(maHD);
            }
            catch (SqlException ex)
            {
                throw XuLyLoi.TuSql(ex, "Không thể tải chi tiết hóa đơn.");
            }
        }

        public string LayHoaDonMoCuaBan(string maBan)
        {
            try
            {
                return dal.LayHoaDonMoCuaBan(maBan);
            }
            catch (SqlException ex)
            {
                throw XuLyLoi.TuSql(ex, "Không thể tải hóa đơn của bàn.");
            }
        }

    
        public DataTable LayDonCho(bool mangDi)
        {
            DataTable dt;
            try
            {
                if (mangDi) dt = dal.LayDonMangDi();
                else dt = dal.LayDonChoXacNhan();
            }
            catch (SqlException ex)
            {
                throw XuLyLoi.TuSql(ex, "Không thể tải đơn đang chờ.");
            }
            dt.Columns.Add("HienThi", typeof(string));
            foreach (DataRow r in dt.Rows)
            {
                string ban = mangDi ? "" : " · " + r["TenBan"];
                r["HienThi"] = r["MaHD"] + ban + " · " + ((DateTime)r["NgayLap"]).ToString("HH:mm") + " · " +
                               ((decimal)r["TongTien"]).ToString("N0") + " đ";
            }
            return dt;
        }

        

        private void KiemTraConMo(string maHD)
        {
            HoaDonDTO hd = dal.LayTheoMa(maHD);
            if (hd == null || hd.TrangThai != "Chưa thanh toán")
                throw new BLLException("Hóa đơn này không còn ở trạng thái chưa thanh toán.");
        }

        
        public string LuuDon(string maHD, string maBan, bool mangDi, DataTable gioHang)
        {
            PhanQuyen.KiemTra(PhanQuyen.BAN_HANG);
            if (gioHang == null || gioHang.Rows.Count == 0)
                throw new BLLException("Đơn chưa có món nào.");

            if (!mangDi && KiemTra.Trong(maBan))
                throw new BLLException("Chọn bàn trên sơ đồ trước khi gọi món tại chỗ.");
            decimal tongTien = 0;
            foreach (DataRow r in gioHang.Rows)
            {
                int soLuong = (int)r["SoLuong"];
                if (soLuong < 1 || soLuong > 999)
                    throw new BLLException("Số lượng mỗi món từ 1 đến 999.");
                string ghiChu = r["GhiChu"].ToString().Trim();
                if (ghiChu.Length > 100)
                    throw new BLLException("Ghi chú tối đa 100 ký tự.");
                tongTien += soLuong * (decimal)r["DonGia"];
            }
            try
            {
                if (maHD == null)
                {
                    HoaDonDTO hd = new HoaDonDTO();
                    hd.MaHD = MaTuDong.Tao("HD", dal.LayMaLonNhat(), 6);
                    hd.MaNV = PhienDangNhap.MaNV;
                    hd.MaBan = mangDi ? null : maBan;
                    hd.HinhThuc = mangDi ? "Mang đi" : "Tại chỗ";
                    hd.TongTien = tongTien;
                    dal.ThemDonMoi(hd, gioHang);
                    return hd.MaHD;
                }
                KiemTraConMo(maHD);
                dal.CapNhatMonCuaDon(maHD, gioHang);
                return maHD;
            }
            catch (InvalidOperationException ex)
            {
                throw new BLLException(ex.Message, ex);
            }
            catch (SqlException ex)
            {
                if (ex.Number == 547 && ex.Message.Contains("CK_HoaDon_Ban_HinhThuc"))
                    throw new BLLException("Đơn tại chỗ phải có bàn, đơn mang đi không gắn bàn.");
                throw XuLyLoi.TuSql(ex, "Không thể lưu đơn. Vui lòng thử lại.");
            }
        }

        
        public static int TinhDiem(decimal soTien)
        {
            return soTien <= 0 ? 0 : (int)Math.Floor(soTien / 10000);
        }

        public static decimal DocSoTien(string chuoi)
        {
            string s = (chuoi ?? "").Replace(".", "").Replace(",", "").Replace("đ", "").Trim();
            if (s == "") return 0;
            decimal soTien;
            if (!decimal.TryParse(s, out soTien) || soTien < 0)
                throw new BLLException("Số tiền không hợp lệ.");
            return soTien;
        }

        public static void KiemTraGiamGia(decimal giamGia, decimal tamTinh)
        {
            if (giamGia < 0 || giamGia > tamTinh)
                throw new BLLException("Số tiền giảm phải từ 0 đến tổng tiền hàng.");
        }

        public static decimal TinhTienThua(decimal tienKhachDua, decimal canTra)
        {
            if (tienKhachDua < canTra)
                throw new BLLException("Số tiền khách đưa chưa đủ.");
            return tienKhachDua - canTra;
        }

        
        public int ThanhToan(string maHD, decimal giamGia, string maKH, string phuongThuc, DataTable trenManHinh, string banHienThi)
        {
            PhanQuyen.KiemTra(PhanQuyen.THANH_TOAN);
            if (phuongThuc != "Tiền mặt" && phuongThuc != "Chuyển khoản")
                throw new BLLException("Vui lòng chọn phương thức thanh toán.");
            HoaDonDTO hd;
            decimal tamTinh = 0;
            try
            {
                hd = dal.LayTheoMa(maHD);
                if (hd == null || hd.TrangThai != "Chưa thanh toán")
                    throw new BLLException("Hóa đơn này đã được thanh toán hoặc đã hủy.");
                if (hd.MaBan != banHienThi)
                    throw new BLLException("Đơn đã đổi bàn. Hãy mở lại Thanh toán.");
                DataTable ct = trenManHinh;
                if (ct.Rows.Count == 0)
                    throw new BLLException("Hóa đơn chưa có món nào.");
                foreach (DataRow r in ct.Rows)
                    tamTinh += (decimal)r["ThanhTien"];
            }
            catch (SqlException ex)
            {
                throw XuLyLoi.TuSql(ex, "Không thể lưu giao dịch thanh toán.");
            }
            KiemTraGiamGia(giamGia, tamTinh);
            decimal tongTien = tamTinh - giamGia;
            int diem = KiemTra.Trong(maKH) ? 0 : TinhDiem(tongTien);

            hd.GiamGia = giamGia;
            hd.MaKH = KiemTra.Trong(maKH) ? null : maKH;
            hd.PhuongThucTT = phuongThuc;
            NhatKyDTO nk = NhatKyBLL.Tao("Thanh toán", "HoaDon",
                "Thanh toán " + maHD + ": " + tongTien.ToString("N0") + " đ, " + phuongThuc);
            try
            {
                if (!dal.ThanhToan(hd, diem, nk, trenManHinh))
                    throw new BLLException("Hóa đơn này đã được thanh toán hoặc đã hủy.");
            }
            catch (SqlException ex)
            {
                throw new BLLException("Không thể lưu giao dịch thanh toán.", ex);
            }
            return diem;
        }

       
        public string TaoLinkVietQR(string maHD, decimal soTien)
        {
            string nganHang = ConfigurationManager.AppSettings["VietQR_NganHang"];
            string soTaiKhoan = ConfigurationManager.AppSettings["VietQR_SoTaiKhoan"];
            string tenTaiKhoan = ConfigurationManager.AppSettings["VietQR_TenTaiKhoan"];
            if (KiemTra.Trong(nganHang) || KiemTra.Trong(soTaiKhoan))
                throw new BLLException("Không thể tạo mã VietQR. Chưa cấu hình tài khoản nhận tiền trong App.config.");
            return "https://img.vietqr.io/image/" + nganHang + "-" + soTaiKhoan + "-compact2.png" +
                   "?amount=" + ((long)soTien).ToString() +
                   "&addInfo=" + Uri.EscapeDataString("Thanh toan " + maHD) +
                   "&accountName=" + Uri.EscapeDataString(tenTaiKhoan ?? "");
        }

        private static readonly HttpClient http = new HttpClient() { Timeout = TimeSpan.FromSeconds(10) };

        
        public byte[] TaiAnhVietQR(string maHD, decimal soTien)
        {
            string link = TaoLinkVietQR(maHD, soTien);    
            try
            {
                HttpRequestMessage yeuCau = new HttpRequestMessage(HttpMethod.Get, link);
                yeuCau.Headers.UserAgent.ParseAdd("Mozilla/5.0 (Windows NT 10.0; Win64; x64) SuongCafe/1.0");
                yeuCau.Headers.Accept.ParseAdd("image/png");
                HttpResponseMessage phanHoi = http.Send(yeuCau);
                phanHoi.EnsureSuccessStatusCode();
                MemoryStream ms = new MemoryStream();
                phanHoi.Content.ReadAsStream().CopyTo(ms);
                byte[] anh = ms.ToArray();
                if (LaAnhPngHoacJpg(anh))
                    return anh;
                Debug.WriteLine("VietQR trả về dữ liệu không phải ảnh: " + phanHoi.Content.Headers.ContentType);
            }
            catch (Exception ex)
            {
                Debug.WriteLine("Không gọi được dịch vụ VietQR: " + ex.Message);
            }

            
            try
            {
                string noiDung = VietQR.TaoNoiDung(ConfigurationManager.AppSettings["VietQR_NganHang"],
                    ConfigurationManager.AppSettings["VietQR_SoTaiKhoan"], soTien, "Thanh toan " + maHD);
                return VietQR.TaoAnh(noiDung);
            }
            catch (Exception ex)
            {
                throw new BLLException("Không thể tạo mã VietQR.", ex);
            }
        }

        
        private static bool LaAnhPngHoacJpg(byte[] b)
        {
            if (b == null || b.Length < 4) return false;
            bool png = b[0] == 0x89 && b[1] == 0x50 && b[2] == 0x4E && b[3] == 0x47;
            bool jpg = b[0] == 0xFF && b[1] == 0xD8;
            return png || jpg;
        }

      

        public void Huy(string maHD, string lyDo, string trangThaiCu)
        {
            PhanQuyen.KiemTra(PhanQuyen.HUY_HOA_DON);
            if (KiemTra.Trong(lyDo))
                throw new BLLException("Vui lòng nhập lý do hủy hóa đơn.");
            lyDo = lyDo.Trim();
            if (lyDo.Length > 200)
                throw new BLLException("Lý do hủy không được vượt quá 200 ký tự.");
            HoaDonDTO hd;
            try
            {
                hd = dal.LayTheoMa(maHD);
            }
            catch (SqlException ex)
            {
                throw XuLyLoi.TuSql(ex, "Không thể hủy hóa đơn. Vui lòng thử lại.");
            }
            if (hd == null)
                throw new BLLException("Không tìm thấy hóa đơn.");
            if (hd.TrangThai == "Đã hủy")
                throw new BLLException("Hóa đơn này đã được hủy.");

            if (hd.TrangThai != trangThaiCu)
                throw new BLLException("Trạng thái đã thay đổi. Hãy mở lại hóa đơn.");

            
            int diemTru = hd.TrangThai == "Đã thanh toán" && hd.MaKH != null ? TinhDiem(hd.TongTien) : 0;
            hd.LyDoHuy = lyDo;
            NhatKyDTO nk = NhatKyBLL.Tao("Hủy hóa đơn", "HoaDon", "Hủy " + maHD + ": " + lyDo);
            try
            {
                if (!dal.Huy(hd, diemTru, nk))
                    throw new BLLException("Trạng thái hóa đơn vừa thay đổi. Hãy tải lại trước khi hủy.");
            }
            catch (SqlException ex)
            {
                throw new BLLException("Không thể hủy hóa đơn. Vui lòng thử lại.", ex);
            }
        }
    }
}
