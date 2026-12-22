using System;
using System.Data;
using System.Data.SqlClient;
using QLQuanCaPhe.DTO;

namespace QLQuanCaPhe.DAL
{
    public class KhachHangDAL
    {
        
        public DataTable LayDanhSach(string tuKhoa, int sapXep)
        {
            string orderBy = sapXep == 1 ? "kh.NgayDangKy DESC, kh.MaKH DESC" : sapXep == 2 ? "kh.TenKH" : "kh.DiemTichLuy DESC";
            string sql = "SELECT kh.MaKH, kh.TenKH, kh.DienThoai, kh.DiemTichLuy, kh.NgayDangKy, " +
                         "       (SELECT COUNT(*) FROM HoaDon hd WHERE hd.MaKH = kh.MaKH AND hd.TrangThai = N'Đã thanh toán') AS SoLanMua " +
                         "FROM KhachHang kh " +
                         "WHERE kh.MaKH LIKE @TuKhoa OR kh.TenKH LIKE @TuKhoa OR kh.DienThoai LIKE @TuKhoa " +
                         "ORDER BY " + orderBy;
            return DBConnection.LayBang(sql, DBConnection.TS("@TuKhoa", "%" + tuKhoa + "%"));
        }

        public KhachHangDTO LayTheoDienThoai(string dienThoai)
        {
            return LayMot("SELECT * FROM KhachHang WHERE DienThoai = @GiaTri", dienThoai);
        }

        public KhachHangDTO LayTheoMa(string maKH)
        {
            return LayMot("SELECT * FROM KhachHang WHERE MaKH = @GiaTri", maKH);
        }

        private KhachHangDTO LayMot(string sql, string giaTri)
        {
            DataTable dt = DBConnection.LayBang(sql, DBConnection.TS("@GiaTri", giaTri));
            if (dt.Rows.Count == 0) return null;
            DataRow r = dt.Rows[0];
            return new KhachHangDTO(r["MaKH"].ToString(), r["TenKH"].ToString(), r["DienThoai"].ToString(),
                (int)r["DiemTichLuy"], (DateTime)r["NgayDangKy"]);
        }

        
        public DataTable LayHoaDonGanDay(string maKH)
        {
            string sql = "SELECT TOP 20 MaHD, NgayLap, HinhThuc, TongTien, TrangThai FROM HoaDon " +
                         "WHERE MaKH = @MaKH ORDER BY NgayLap DESC";
            return DBConnection.LayBang(sql, DBConnection.TS("@MaKH", maKH));
        }

        public string LayMaLonNhat()
        {
            object kq = DBConnection.LayGiaTri("SELECT MAX(MaKH) FROM KhachHang");
            return kq == null || kq == DBNull.Value ? null : kq.ToString();
        }

        public bool TrungDienThoai(string dienThoai, string maBoQua)
        {
            string sql = "SELECT COUNT(*) FROM KhachHang WHERE DienThoai = @DienThoai AND MaKH <> @Ma";
            return (int)DBConnection.LayGiaTri(sql, DBConnection.TS("@DienThoai", dienThoai), DBConnection.TS("@Ma", maBoQua ?? "")) > 0;
        }

        public int DemHoaDon(string maKH)
        {
            return (int)DBConnection.LayGiaTri("SELECT COUNT(*) FROM HoaDon WHERE MaKH = @MaKH", DBConnection.TS("@MaKH", maKH));
        }

        public int Them(KhachHangDTO kh)
        {
            string sql = "INSERT INTO KhachHang (MaKH, TenKH, DienThoai, DiemTichLuy, NgayDangKy) " +
                         "VALUES (@MaKH, @TenKH, @DienThoai, 0, CAST(GETDATE() AS date))";
            return DBConnection.ThucThi(sql, DBConnection.TS("@MaKH", kh.MaKH), DBConnection.TS("@TenKH", kh.TenKH),
                DBConnection.TS("@DienThoai", kh.DienThoai));
        }

       
        public int Sua(KhachHangDTO kh)
        {
            string sql = "UPDATE KhachHang SET TenKH = @TenKH, DienThoai = @DienThoai WHERE MaKH = @MaKH";
            return DBConnection.ThucThi(sql, DBConnection.TS("@MaKH", kh.MaKH), DBConnection.TS("@TenKH", kh.TenKH),
                DBConnection.TS("@DienThoai", kh.DienThoai));
        }

        public int Xoa(string maKH)
        {
            return DBConnection.ThucThi("DELETE FROM KhachHang WHERE MaKH = @MaKH", DBConnection.TS("@MaKH", maKH));
        }

        
        public void CongDiem(string maKH, int diem, SqlConnection conn, SqlTransaction tran)
        {
            string sql = "UPDATE KhachHang SET DiemTichLuy = CASE WHEN DiemTichLuy + @Diem < 0 THEN 0 ELSE DiemTichLuy + @Diem END " +
                         "WHERE MaKH = @MaKH";
            using (SqlCommand cmd = new SqlCommand(sql, conn, tran))
            {
                cmd.Parameters.AddWithValue("@Diem", diem);
                cmd.Parameters.AddWithValue("@MaKH", maKH);
                cmd.ExecuteNonQuery();
            }
        }
    }
}
