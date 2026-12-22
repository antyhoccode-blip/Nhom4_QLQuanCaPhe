using System;
using System.Data;

namespace QLQuanCaPhe.DAL
{
   
    public class ThongKeDAL
    {
        
        public DataTable DemBan()
        {
            string sql = "SELECT COUNT(*) AS TongBan, " +
                         "COUNT(CASE WHEN TrangThai = N'Có khách' THEN 1 END) AS BanCoKhach " +
                         "FROM dbo.Ban WHERE NgungSuDung = 0";
            return DBConnection.LayBang(sql);
        }

        public int DemNhanVien()
        {
            string sql = "SELECT COUNT(*) FROM dbo.NhanVien WHERE TrangThai = N'Đang làm'";
            return (int)DBConnection.LayGiaTri(sql);
        }

        public DataTable DoanhThuTheoNgay(DateTime tuNgay, DateTime denNgay)
        {
            return DBConnection.LayBang("SELECT Ngay, SoHoaDon, DoanhThu FROM dbo.fn_DoanhThuTheoNgay(@Tu, @Den) ORDER BY Ngay",
                DBConnection.TS("@Tu", tuNgay.Date), DBConnection.TS("@Den", denNgay.Date));
        }

        public DataTable DoanhThuTheoThang(DateTime tuNgay, DateTime denNgay)
        {
            string sql = "SELECT DATEFROMPARTS(YEAR(Ngay), MONTH(Ngay), 1) AS Ngay, SUM(SoHoaDon) AS SoHoaDon, SUM(DoanhThu) AS DoanhThu " +
                         "FROM dbo.fn_DoanhThuTheoNgay(@Tu, @Den) " +
                         "GROUP BY DATEFROMPARTS(YEAR(Ngay), MONTH(Ngay), 1) ORDER BY Ngay";
            return DBConnection.LayBang(sql, DBConnection.TS("@Tu", tuNgay.Date), DBConnection.TS("@Den", denNgay.Date));
        }

        public DataTable MonBanChay(DateTime tuNgay, DateTime denNgay)
        {
            
            return DBConnection.LayBang("SELECT f.MaMon, f.TenMon, f.TenLoai, m.DVTinh, f.SoLuongBan, f.DoanhThu " +
                                        "FROM dbo.fn_MonBanChay(@Tu, @Den) f JOIN Mon m ON m.MaMon = f.MaMon " +
                                        "ORDER BY f.SoLuongBan DESC, f.DoanhThu DESC",
                DBConnection.TS("@Tu", tuNgay.Date), DBConnection.TS("@Den", denNgay.Date));
        }

        public DataTable DoanhThuTheoNhanVien(DateTime tuNgay, DateTime denNgay)
        {
            return DBConnection.LayBang("SELECT MaNV, TenNV, ChucVu, SoHoaDon, DoanhThu FROM dbo.fn_DoanhThuTheoNhanVien(@Tu, @Den) " +
                                        "ORDER BY DoanhThu DESC",
                DBConnection.TS("@Tu", tuNgay.Date), DBConnection.TS("@Den", denNgay.Date));
        }
    }
}
