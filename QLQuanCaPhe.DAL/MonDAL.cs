using System.Data;
using QLQuanCaPhe.DTO;

namespace QLQuanCaPhe.DAL
{
    public class MonDAL
    {
        
        public DataTable LayDanhSach(string tuKhoa, string maLoai, int trangThai)
        {
            string sql = "SELECT m.MaMon, m.TenMon, m.DVTinh, m.DonGia, m.MaLoai, l.TenLoai, m.HinhAnh, m.TrangThai, " +
                         "       CASE WHEN m.TrangThai = 1 THEN N'Đang bán' ELSE N'Ngừng bán' END AS TrangThaiText " +
                         "FROM Mon m JOIN LoaiMon l ON l.MaLoai = m.MaLoai " +
                         "WHERE (m.MaMon LIKE @TuKhoa OR m.TenMon LIKE @TuKhoa) " +
                         "  AND (@MaLoai = '' OR m.MaLoai = @MaLoai) " +
                         "  AND (@TrangThai = -1 OR m.TrangThai = @TrangThai) " +
                         "ORDER BY m.MaMon";
            return DBConnection.LayBang(sql, DBConnection.TS("@TuKhoa", "%" + tuKhoa + "%"),
                DBConnection.TS("@MaLoai", maLoai ?? ""), DBConnection.TS("@TrangThai", trangThai));
        }

        public MonDTO LayTheoMa(string maMon)
        {
            DataTable dt = DBConnection.LayBang("SELECT * FROM Mon WHERE MaMon = @MaMon", DBConnection.TS("@MaMon", maMon));
            if (dt.Rows.Count == 0) return null;
            DataRow r = dt.Rows[0];
            return new MonDTO(r["MaMon"].ToString(), r["TenMon"].ToString(), r["DVTinh"].ToString(),
                (decimal)r["DonGia"], r["MaLoai"].ToString(),
                r["HinhAnh"] == System.DBNull.Value ? null : r["HinhAnh"].ToString(), (bool)r["TrangThai"]);
        }

        public string LayMaLonNhat()
        {
            object kq = DBConnection.LayGiaTri("SELECT MAX(MaMon) FROM Mon");
            return kq == null || kq == System.DBNull.Value ? null : kq.ToString();
        }

        public bool TrungTen(string tenMon, string maBoQua)
        {
            string sql = "SELECT COUNT(*) FROM Mon WHERE TenMon = @TenMon AND MaMon <> @Ma";
            return (int)DBConnection.LayGiaTri(sql, DBConnection.TS("@TenMon", tenMon), DBConnection.TS("@Ma", maBoQua ?? "")) > 0;
        }

        public int Them(MonDTO mon)
        {
            string sql = "INSERT INTO Mon (MaMon, TenMon, DVTinh, DonGia, MaLoai, HinhAnh, TrangThai) " +
                         "VALUES (@MaMon, @TenMon, @DVTinh, @DonGia, @MaLoai, @HinhAnh, @TrangThai)";
            return DBConnection.ThucThi(sql, ThamSo(mon));
        }

        public int Sua(MonDTO mon)
        {
            string sql = "UPDATE Mon SET TenMon = @TenMon, DVTinh = @DVTinh, DonGia = @DonGia, MaLoai = @MaLoai, " +
                         "HinhAnh = @HinhAnh, TrangThai = @TrangThai WHERE MaMon = @MaMon";
            return DBConnection.ThucThi(sql, ThamSo(mon));
        }

        public int CapNhatTrangThai(string maMon, bool dangBan)
        {
            return DBConnection.ThucThi("UPDATE Mon SET TrangThai = @TrangThai WHERE MaMon = @MaMon",
                DBConnection.TS("@TrangThai", dangBan), DBConnection.TS("@MaMon", maMon));
        }

        private System.Data.SqlClient.SqlParameter[] ThamSo(MonDTO mon)
        {
            return new System.Data.SqlClient.SqlParameter[] {
                DBConnection.TS("@MaMon", mon.MaMon), DBConnection.TS("@TenMon", mon.TenMon),
                DBConnection.TS("@DVTinh", mon.DVTinh), DBConnection.TS("@DonGia", mon.DonGia),
                DBConnection.TS("@MaLoai", mon.MaLoai), DBConnection.TS("@HinhAnh", mon.HinhAnh),
                DBConnection.TS("@TrangThai", mon.TrangThai) };
        }
    }
}
