using System.Data;
using QLQuanCaPhe.DTO;

namespace QLQuanCaPhe.DAL
{
    public class LoaiMonDAL
    {
        public DataTable LayDanhSach(string tuKhoa)
        {
            return LayDanhSach(tuKhoa, "");
        }

        public DataTable LayDanhSach(string tuKhoa, string nhomLoai)
        {
            string sql = "SELECT l.MaLoai, l.TenLoai, l.NhomLoai, " +
                         "       (SELECT COUNT(*) FROM Mon m WHERE m.MaLoai = l.MaLoai) AS SoMon " +
                         "FROM LoaiMon l " +
                         "WHERE (l.MaLoai LIKE @TuKhoa OR l.TenLoai LIKE @TuKhoa) " +
                         "  AND (@NhomLoai = '' OR l.NhomLoai = @NhomLoai) " +
                         "ORDER BY l.MaLoai";
            return DBConnection.LayBang(sql, DBConnection.TS("@TuKhoa", "%" + tuKhoa + "%"),
                DBConnection.TS("@NhomLoai", nhomLoai ?? ""));
        }

        public int DemMon(string maLoai)
        {
            return (int)DBConnection.LayGiaTri("SELECT COUNT(*) FROM Mon WHERE MaLoai = @MaLoai",
                DBConnection.TS("@MaLoai", maLoai));
        }

        public string LayMaLonNhat()
        {
            object kq = DBConnection.LayGiaTri("SELECT MAX(MaLoai) FROM LoaiMon");
            return kq == null || kq == System.DBNull.Value ? null : kq.ToString();
        }

        public bool TrungTen(string tenLoai, string maBoQua)
        {
            string sql = "SELECT COUNT(*) FROM LoaiMon WHERE TenLoai = @TenLoai AND MaLoai <> @Ma";
            return (int)DBConnection.LayGiaTri(sql, DBConnection.TS("@TenLoai", tenLoai), DBConnection.TS("@Ma", maBoQua ?? "")) > 0;
        }

        public int Them(LoaiMonDTO loai)
        {
            string sql = "INSERT INTO LoaiMon (MaLoai, TenLoai, NhomLoai) VALUES (@MaLoai, @TenLoai, @NhomLoai)";
            return DBConnection.ThucThi(sql, DBConnection.TS("@MaLoai", loai.MaLoai),
                DBConnection.TS("@TenLoai", loai.TenLoai), DBConnection.TS("@NhomLoai", loai.NhomLoai));
        }

        public int Sua(LoaiMonDTO loai)
        {
            string sql = "UPDATE LoaiMon SET TenLoai = @TenLoai, NhomLoai = @NhomLoai WHERE MaLoai = @MaLoai";
            return DBConnection.ThucThi(sql, DBConnection.TS("@MaLoai", loai.MaLoai),
                DBConnection.TS("@TenLoai", loai.TenLoai), DBConnection.TS("@NhomLoai", loai.NhomLoai));
        }

        public int Xoa(string maLoai)
        {
            return DBConnection.ThucThi("DELETE FROM LoaiMon WHERE MaLoai = @MaLoai", DBConnection.TS("@MaLoai", maLoai));
        }
    }
}
