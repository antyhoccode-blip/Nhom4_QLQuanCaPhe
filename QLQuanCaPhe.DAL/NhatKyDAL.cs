using System;
using System.Data;
using System.Data.SqlClient;
using QLQuanCaPhe.DTO;

namespace QLQuanCaPhe.DAL
{
    
    public class NhatKyDAL
    {
        private const string SQL_THEM =
            "INSERT INTO NhatKy (MaNV, HanhDong, DoiTuong, MoTa) " +
            "VALUES (@MaNV, @HanhDong, @DoiTuong, @MoTa)";   
        public void Them(NhatKyDTO nk)
        {
            using (SqlConnection conn = DBConnection.GetConnection())
            {
                conn.Open();
                Them(nk, conn, null);
            }
        }

       
        public void Them(NhatKyDTO nk, SqlConnection conn, SqlTransaction tran)
        {
            using (SqlCommand cmd = new SqlCommand(SQL_THEM, conn, tran))
            {
                cmd.Parameters.AddWithValue("@MaNV", (object)nk.MaNV ?? DBNull.Value);
                cmd.Parameters.AddWithValue("@HanhDong", nk.HanhDong);
                cmd.Parameters.AddWithValue("@DoiTuong", (object)nk.DoiTuong ?? DBNull.Value);
                cmd.Parameters.AddWithValue("@MoTa", (object)nk.MoTa ?? DBNull.Value);
                cmd.ExecuteNonQuery();
            }
        }

        public DataTable LayDanhSach(DateTime tuNgay, DateTime denNgay, string maNV, string hanhDong)
        {
            string sql = "SELECT nk.MaNK, nk.ThoiGian, nk.MaNV, ISNULL(nv.TenNV, N'—') AS TenNV, nv.ChucVu, " +
                         "       nk.HanhDong, nk.DoiTuong, nk.MoTa " +
                         "FROM NhatKy nk LEFT JOIN NhanVien nv ON nv.MaNV = nk.MaNV " +
                         "WHERE nk.ThoiGian >= @TuNgay AND nk.ThoiGian < DATEADD(DAY, 1, @DenNgay) " +
                         "  AND (@MaNV = '' OR nk.MaNV = @MaNV) " +
                         "  AND (@HanhDong = '' OR nk.HanhDong = @HanhDong) " +
                         "ORDER BY nk.ThoiGian DESC, nk.MaNK DESC";
            return DBConnection.LayBang(sql, DBConnection.TS("@TuNgay", tuNgay.Date), DBConnection.TS("@DenNgay", denNgay.Date),
                DBConnection.TS("@MaNV", maNV ?? ""), DBConnection.TS("@HanhDong", hanhDong ?? ""));
        }

        public DataTable LayDanhSachHanhDong()
        {
            return DBConnection.LayBang("SELECT DISTINCT HanhDong FROM NhatKy ORDER BY HanhDong");
        }
    }
}
