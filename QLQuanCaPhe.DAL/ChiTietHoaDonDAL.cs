using System.Data;
using QLQuanCaPhe.DTO;

namespace QLQuanCaPhe.DAL
{
    public class ChiTietHoaDonDAL
    {
        public DataTable LayTheoHoaDon(string maHD)
        {
            string sql = "SELECT ct.MaHD, ct.MaMon, m.TenMon, m.DVTinh, ct.SoLuong, ct.DonGia, " +
                         "       ct.SoLuong * ct.DonGia AS ThanhTien, ct.GhiChu " +
                         "FROM ChiTietHoaDon ct JOIN Mon m ON m.MaMon = ct.MaMon " +
                         "WHERE ct.MaHD = @MaHD ORDER BY m.TenMon";
            return DBConnection.LayBang(sql, DBConnection.TS("@MaHD", maHD));
        }

        public ChiTietHoaDonDTO LayMot(string maHD, string maMon)
        {
            DataTable dt = DBConnection.LayBang("SELECT * FROM ChiTietHoaDon WHERE MaHD = @MaHD AND MaMon = @MaMon",
                DBConnection.TS("@MaHD", maHD), DBConnection.TS("@MaMon", maMon));
            if (dt.Rows.Count == 0) return null;
            DataRow r = dt.Rows[0];
            return new ChiTietHoaDonDTO(r["MaHD"].ToString(), r["MaMon"].ToString(), (int)r["SoLuong"],
                (decimal)r["DonGia"], r["GhiChu"] == System.DBNull.Value ? null : r["GhiChu"].ToString());
        }

        public int DemDong(string maHD)
        {
            return (int)DBConnection.LayGiaTri("SELECT COUNT(*) FROM ChiTietHoaDon WHERE MaHD = @MaHD", DBConnection.TS("@MaHD", maHD));
        }

        public int Them(ChiTietHoaDonDTO ct)
        {
            string sql = "INSERT INTO ChiTietHoaDon (MaHD, MaMon, SoLuong, DonGia, GhiChu) VALUES (@MaHD, @MaMon, @SoLuong, @DonGia, @GhiChu)";
            return DBConnection.ThucThi(sql, DBConnection.TS("@MaHD", ct.MaHD), DBConnection.TS("@MaMon", ct.MaMon),
                DBConnection.TS("@SoLuong", ct.SoLuong), DBConnection.TS("@DonGia", ct.DonGia), DBConnection.TS("@GhiChu", ct.GhiChu));
        }

        public int CapNhatSoLuong(string maHD, string maMon, int soLuong)
        {
            return DBConnection.ThucThi("UPDATE ChiTietHoaDon SET SoLuong = @SoLuong WHERE MaHD = @MaHD AND MaMon = @MaMon",
                DBConnection.TS("@SoLuong", soLuong), DBConnection.TS("@MaHD", maHD), DBConnection.TS("@MaMon", maMon));
        }

        public int CapNhatGhiChu(string maHD, string maMon, string ghiChu)
        {
            return DBConnection.ThucThi("UPDATE ChiTietHoaDon SET GhiChu = @GhiChu WHERE MaHD = @MaHD AND MaMon = @MaMon " +
                "AND EXISTS (SELECT 1 FROM dbo.HoaDon WHERE MaHD=@MaHD AND TrangThai=N'Chưa thanh toán')",
                DBConnection.TS("@GhiChu", ghiChu), DBConnection.TS("@MaHD", maHD), DBConnection.TS("@MaMon", maMon));
        }

        public int Xoa(string maHD, string maMon)
        {
            return DBConnection.ThucThi("DELETE FROM ChiTietHoaDon WHERE MaHD = @MaHD AND MaMon = @MaMon",
                DBConnection.TS("@MaHD", maHD), DBConnection.TS("@MaMon", maMon));
        }
    }
}
