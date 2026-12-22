using System;
using System.Data;
using System.Data.SqlClient;
using QLQuanCaPhe.DTO;

namespace QLQuanCaPhe.DAL
{
    public class HoaDonDAL
    {
        private BanDAL banDAL = new BanDAL();
        private KhachHangDAL khachHangDAL = new KhachHangDAL();
        private NhatKyDAL nhatKyDAL = new NhatKyDAL();

       
        public DataTable LayDanhSach(string tuKhoa, DateTime tuNgay, DateTime denNgay, string hinhThuc, string trangThai)
        {
            string sql = "SELECT hd.MaHD, hd.NgayLap, hd.MaNV, ISNULL(nv.TenNV, N'Chưa có người nhận') AS TenNV, hd.MaKH, ISNULL(kh.TenKH, N'Khách lẻ') AS TenKH, " +
                         "       hd.HinhThuc, hd.MaBan, ISNULL(b.TenBan, N'—') AS TenBan, hd.GiamGia, hd.TongTien, hd.TrangThai, " +
                         "       hd.NgayThanhToan, hd.PhuongThucTT " +
                         "FROM HoaDon hd LEFT JOIN NhanVien nv ON nv.MaNV = hd.MaNV " +
                         "     LEFT JOIN KhachHang kh ON kh.MaKH = hd.MaKH " +
                         "     LEFT JOIN Ban b ON b.MaBan = hd.MaBan " +
                         "WHERE hd.MaHD LIKE @TuKhoa " +
                         "  AND hd.NgayLap >= @TuNgay AND hd.NgayLap < DATEADD(DAY, 1, @DenNgay) " +
                         "  AND (@HinhThuc = '' OR hd.HinhThuc = @HinhThuc) " +
                         "  AND (@TrangThai = '' OR hd.TrangThai = @TrangThai) " +
                         "ORDER BY hd.NgayLap DESC";
            return DBConnection.LayBang(sql, DBConnection.TS("@TuKhoa", "%" + tuKhoa + "%"),
                DBConnection.TS("@TuNgay", tuNgay.Date), DBConnection.TS("@DenNgay", denNgay.Date),
                DBConnection.TS("@HinhThuc", hinhThuc ?? ""), DBConnection.TS("@TrangThai", trangThai ?? ""));
        }

        public HoaDonDTO LayTheoMa(string maHD)
        {
            string sql = "SELECT hd.*, ISNULL(nv.TenNV, N'Chưa có người nhận') AS TenNV, kh.TenKH, b.TenBan " +
                         "FROM HoaDon hd LEFT JOIN NhanVien nv ON nv.MaNV = hd.MaNV " +
                         "     LEFT JOIN KhachHang kh ON kh.MaKH = hd.MaKH " +
                         "     LEFT JOIN Ban b ON b.MaBan = hd.MaBan " +
                         "WHERE hd.MaHD = @MaHD";
            DataTable dt = DBConnection.LayBang(sql, DBConnection.TS("@MaHD", maHD));
            if (dt.Rows.Count == 0) return null;
            DataRow r = dt.Rows[0];
            HoaDonDTO hd = new HoaDonDTO(r["MaHD"].ToString(), (DateTime)r["NgayLap"], ChuoiHoacNull(r["MaNV"]),
                ChuoiHoacNull(r["MaBan"]), ChuoiHoacNull(r["MaKH"]), r["HinhThuc"].ToString(),
                (decimal)r["GiamGia"], (decimal)r["TongTien"], r["TrangThai"].ToString());
            hd.NgayThanhToan = r["NgayThanhToan"] == DBNull.Value ? (DateTime?)null : (DateTime)r["NgayThanhToan"];
            hd.PhuongThucTT = ChuoiHoacNull(r["PhuongThucTT"]);
            hd.LyDoHuy = ChuoiHoacNull(r["LyDoHuy"]);
            hd.TenNV = r["TenNV"].ToString();
            hd.TenKH = ChuoiHoacNull(r["TenKH"]);
            hd.TenBan = ChuoiHoacNull(r["TenBan"]);
            return hd;
        }

        
        public void NhanDon(HoaDonDTO hd, NhatKyDTO nk)
        {
            using (SqlConnection conn = DBConnection.GetConnection())
            {
                conn.Open();
                SqlTransaction tran = conn.BeginTransaction();
                try
                {
                    if (hd.MaBan != null)
                        banDAL.NhanBan(hd.MaBan, conn, tran);

                    string sql = "UPDATE HoaDon SET MaNV = @MaNV, TrangThai = N'Chưa thanh toán', " +
                                 "       TongTien = (SELECT SUM(SoLuong * DonGia) FROM ChiTietHoaDon WHERE MaHD = @MaHD) - GiamGia " +
                                 "WHERE MaHD = @MaHD AND TrangThai = N'Chờ xác nhận'";
                    SqlCommand cmd = new SqlCommand(sql, conn, tran);
                    cmd.Parameters.AddWithValue("@MaNV", nk.MaNV);
                    cmd.Parameters.AddWithValue("@MaHD", hd.MaHD);
                    if (cmd.ExecuteNonQuery() != 1)
                        throw new InvalidOperationException("Đơn này đã có người nhận. Hãy tải lại danh sách.");

                    nhatKyDAL.Them(nk, conn, tran);
                    tran.Commit();
                }
                catch
                {
                    tran.Rollback();
                    throw;
                }
            }
        }

        public string LayHoaDonMoCuaBan(string maBan)
        {
            object kq = DBConnection.LayGiaTri("SELECT TOP 1 MaHD FROM HoaDon WHERE MaBan = @MaBan AND TrangThai = N'Chưa thanh toán' " +
                                               "ORDER BY NgayLap DESC", DBConnection.TS("@MaBan", maBan));
            return kq == null || kq == DBNull.Value ? null : kq.ToString();
        }

      
        public DataTable LayDonMangDi()
        {
            string sql = "SELECT MaHD, NgayLap, TongTien FROM HoaDon " +
                         "WHERE HinhThuc = N'Mang đi' AND TrangThai = N'Chưa thanh toán' ORDER BY NgayLap";
            return DBConnection.LayBang(sql);
        }

        
        public DataTable LayDonChoXacNhan()
        {
            string sql = "SELECT hd.MaHD, hd.NgayLap, b.TenBan, " +
                         "       (SELECT ISNULL(SUM(SoLuong * DonGia), 0) FROM ChiTietHoaDon WHERE MaHD = hd.MaHD) AS TongTien " +
                         "FROM HoaDon hd LEFT JOIN Ban b ON b.MaBan = hd.MaBan " +
                         "WHERE hd.TrangThai = N'Chờ xác nhận' ORDER BY hd.NgayLap";
            return DBConnection.LayBang(sql);
        }

        public string LayMaLonNhat()
        {
            object kq = DBConnection.LayGiaTri("SELECT MAX(MaHD) FROM HoaDon");
            return kq == null || kq == DBNull.Value ? null : kq.ToString();
        }

        private object KhoaDon(string maHD, SqlConnection conn, SqlTransaction tran)
        {
            string sql = "SELECT MaBan FROM HoaDon " +
                         "WHERE MaHD=@HD AND TrangThai=N'Chưa thanh toán'";
            using (SqlCommand cmd = new SqlCommand(sql, conn, tran))
            {
                cmd.Parameters.AddWithValue("@HD", maHD);
                object ban = cmd.ExecuteScalar();
                if (ban == null)
                    throw new InvalidOperationException("Đơn không còn mở (đã thanh toán hoặc bị hủy).");
                return ban; 
            }
        }

       
        private void ThemChiTiet(string maHD, DataTable gioHang, SqlConnection conn, SqlTransaction tran)
        {
            string sql = "INSERT INTO ChiTietHoaDon (MaHD, MaMon, SoLuong, DonGia, GhiChu) " +
                         "VALUES (@MaHD, @MaMon, @SoLuong, @DonGia, @GhiChu)";
            foreach (DataRow r in gioHang.Rows)
            {
                SqlCommand cmd = new SqlCommand(sql, conn, tran);
                cmd.Parameters.AddWithValue("@MaHD", maHD);
                cmd.Parameters.AddWithValue("@MaMon", r["MaMon"]);
                cmd.Parameters.AddWithValue("@SoLuong", r["SoLuong"]);
                cmd.Parameters.AddWithValue("@DonGia", r["DonGia"]);
                string ghiChu = r["GhiChu"].ToString().Trim();
                cmd.Parameters.AddWithValue("@GhiChu", ghiChu == "" ? (object)DBNull.Value : ghiChu);
                cmd.ExecuteNonQuery();
            }
        }

        
        public void ThemDonMoi(HoaDonDTO hd, DataTable gioHang)
        {
            using (SqlConnection conn = DBConnection.GetConnection())
            {
                conn.Open();
                SqlTransaction tran = conn.BeginTransaction();
                try
                {
                    if (hd.MaBan != null)
                        banDAL.NhanBan(hd.MaBan, conn, tran);

                    string sql = "INSERT INTO HoaDon (MaHD, NgayLap, MaNV, MaBan, MaKH, HinhThuc, GiamGia, TongTien, TrangThai) " +
                                 "VALUES (@MaHD, GETDATE(), @MaNV, @MaBan, NULL, @HinhThuc, 0, @TongTien, N'Chưa thanh toán')";
                    SqlCommand cmd = new SqlCommand(sql, conn, tran);
                    cmd.Parameters.AddWithValue("@MaHD", hd.MaHD);
                    cmd.Parameters.AddWithValue("@MaNV", hd.MaNV);
                    cmd.Parameters.AddWithValue("@MaBan", (object)hd.MaBan ?? DBNull.Value);
                    cmd.Parameters.AddWithValue("@HinhThuc", hd.HinhThuc);
                    cmd.Parameters.AddWithValue("@TongTien", hd.TongTien);
                    cmd.ExecuteNonQuery();

                    ThemChiTiet(hd.MaHD, gioHang, conn, tran);
                    tran.Commit();
                }
                catch
                {
                    tran.Rollback();
                    throw;
                }
            }
        }

       
        public void CapNhatMonCuaDon(string maHD, DataTable gioHang)
        {
            using (SqlConnection conn = DBConnection.GetConnection())
            {
                conn.Open();
                SqlTransaction tran = conn.BeginTransaction();
                try
                {
                    KhoaDon(maHD, conn, tran);   

                    SqlCommand xoa = new SqlCommand("DELETE FROM ChiTietHoaDon WHERE MaHD = @MaHD", conn, tran);
                    xoa.Parameters.AddWithValue("@MaHD", maHD);
                    xoa.ExecuteNonQuery();

                    ThemChiTiet(maHD, gioHang, conn, tran);

                    string sql = "UPDATE HoaDon SET TongTien = " +
                                 "(SELECT SUM(SoLuong * DonGia) FROM ChiTietHoaDon WHERE MaHD = @MaHD) - GiamGia " +
                                 "WHERE MaHD = @MaHD";
                    SqlCommand tong = new SqlCommand(sql, conn, tran);
                    tong.Parameters.AddWithValue("@MaHD", maHD);
                    tong.ExecuteNonQuery();
                    tran.Commit();
                }
                catch
                {
                    tran.Rollback();
                    throw;
                }
            }
        }

        private void KiemTraMon(DataTable trenManHinh, SqlConnection conn, SqlTransaction tran, string maHD)
        {
            string sql = "SELECT MaMon, SoLuong, DonGia, GhiChu FROM dbo.ChiTietHoaDon WHERE MaHD=@HD";
            using (SqlCommand cmd = new SqlCommand(sql, conn, tran))
            {
                cmd.Parameters.AddWithValue("@HD", maHD);
                using (SqlDataReader doc = cmd.ExecuteReader())
                {
                    int dem = 0, soDong = 0;
                    while (doc.Read())
                    {
                        soDong++;
                        foreach (DataRow r in trenManHinh.Rows)
                        {
                            if (r["MaMon"].Equals(doc["MaMon"]) && r["SoLuong"].Equals(doc["SoLuong"]) &&
                                r["DonGia"].Equals(doc["DonGia"]) && r["GhiChu"].Equals(doc["GhiChu"]))
                            {
                                dem++;
                                break;
                            }
                        }
                    }
                    if (dem != soDong || dem != trenManHinh.Rows.Count || dem == 0)
                        throw new InvalidOperationException("Danh sách món vừa thay đổi. Hãy mở lại đơn để kiểm tra.");
                }
            }
        }

        
        public bool ThanhToan(HoaDonDTO hd, int diemCong, NhatKyDTO nk, DataTable trenManHinh)
        {
            using (SqlConnection conn = DBConnection.GetConnection())
            {
                conn.Open();
                SqlTransaction tran = conn.BeginTransaction();
                try
                {
                    object ban = KhoaDon(hd.MaHD, conn, tran);
                    if ((ban as string) != hd.MaBan)
                        throw new InvalidOperationException("Đơn đã đổi bàn. Hãy mở lại Thanh toán.");
                    KiemTraMon(trenManHinh, conn, tran, hd.MaHD);
                    string sql = "UPDATE HoaDon SET GiamGia = @GiamGia, " +
                                 "       TongTien = (SELECT SUM(SoLuong * DonGia) FROM ChiTietHoaDon WHERE MaHD = @MaHD) - @GiamGia, " +
                                 "       MaKH = @MaKH, PhuongThucTT = @PhuongThucTT, NgayThanhToan = GETDATE(), " +
                                 "       TrangThai = N'Đã thanh toán' " +
                                 "WHERE MaHD = @MaHD AND TrangThai = N'Chưa thanh toán'";
                    int soDong;
                    using (SqlCommand cmd = new SqlCommand(sql, conn, tran))
                    {
                        cmd.Parameters.AddWithValue("@GiamGia", hd.GiamGia);
                        cmd.Parameters.AddWithValue("@MaKH", (object)hd.MaKH ?? DBNull.Value);
                        cmd.Parameters.AddWithValue("@PhuongThucTT", hd.PhuongThucTT);
                        cmd.Parameters.AddWithValue("@MaHD", hd.MaHD);
                        soDong = cmd.ExecuteNonQuery();
                    }
                    if (soDong == 0)
                    {
                        tran.Rollback();
                        return false;
                    }
                    string traBan = "UPDATE dbo.Ban SET TrangThai=N'Trống' WHERE TrangThai=N'Có khách' " +
                                    "AND MaBan=(SELECT MaBan FROM dbo.HoaDon WHERE MaHD=@HD)";
                    using (SqlCommand cmd = new SqlCommand(traBan, conn, tran))
                    {
                        cmd.Parameters.AddWithValue("@HD", hd.MaHD);
                        cmd.ExecuteNonQuery();
                    }
                    if (hd.MaKH != null && diemCong > 0)
                        khachHangDAL.CongDiem(hd.MaKH, diemCong, conn, tran);
                    nhatKyDAL.Them(nk, conn, tran);
                    tran.Commit();
                    return true;
                }
                catch
                {
                    tran.Rollback();
                    throw;   
                }
            }
        }

        
        public bool Huy(HoaDonDTO hd, int diemTru, NhatKyDTO nk)
        {
            using (SqlConnection conn = DBConnection.GetConnection())
            {
                conn.Open();
                SqlTransaction tran = conn.BeginTransaction();
                try
                {
                    int soDong;
                    string sql = "UPDATE HoaDon SET TrangThai = N'Đã hủy', LyDoHuy = @LyDoHuy, MaNV=COALESCE(MaNV,@NguoiHuy) " +
                                 "WHERE MaHD = @MaHD AND TrangThai = @TrangThaiCu AND TrangThai <> N'Đã hủy'";
                    using (SqlCommand cmd = new SqlCommand(sql, conn, tran))
                    {
                        cmd.Parameters.AddWithValue("@NguoiHuy", nk.MaNV);
                        cmd.Parameters.AddWithValue("@TrangThaiCu", hd.TrangThai);
                        cmd.Parameters.AddWithValue("@LyDoHuy", hd.LyDoHuy);
                        cmd.Parameters.AddWithValue("@MaHD", hd.MaHD);
                        soDong = cmd.ExecuteNonQuery();
                    }
                    if (soDong == 0)
                    {
                        tran.Rollback();
                        return false;
                    }
                    using (SqlCommand lay = new SqlCommand("SELECT MaBan FROM dbo.HoaDon WHERE MaHD=@HD", conn, tran))
                    {
                        lay.Parameters.AddWithValue("@HD", hd.MaHD);
                        hd.MaBan = lay.ExecuteScalar() as string;
                    }
                    if (hd.TrangThai == "Chưa thanh toán" && hd.MaBan != null)
                    {
                        string sqlBan = "UPDATE Ban SET TrangThai = N'Trống' WHERE MaBan = @MaBan AND TrangThai = N'Có khách' " +
                                        "AND NOT EXISTS (SELECT 1 FROM HoaDon WHERE MaBan = @MaBan AND TrangThai = N'Chưa thanh toán')";
                        using (SqlCommand cmd = new SqlCommand(sqlBan, conn, tran))
                        {
                            cmd.Parameters.AddWithValue("@MaBan", hd.MaBan);
                            cmd.ExecuteNonQuery();
                        }
                    }
                    if (hd.MaKH != null && diemTru > 0)
                        khachHangDAL.CongDiem(hd.MaKH, -diemTru, conn, tran);
                    nhatKyDAL.Them(nk, conn, tran);   
                    tran.Commit();
                    return true;
                }
                catch
                {
                    tran.Rollback();
                    throw;
                }
            }
        }

        private string ChuoiHoacNull(object giaTri)
        {
            return giaTri == DBNull.Value ? null : giaTri.ToString();
        }
    }
}
