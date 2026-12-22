using System.Data;
using System.Data.SqlClient;
using QLQuanCaPhe.DTO;

namespace QLQuanCaPhe.DAL
{
    public class BanDAL
    {
        
        public DataTable LayDanhSach(string tuKhoa, string khuVuc, string trangThai, bool anBanNgung)
        {
            string sql = "SELECT MaBan, TenBan, KhuVuc, SoGhe, TrangThai, NgungSuDung " +
                         "FROM Ban " +
                         "WHERE (TenBan LIKE @TuKhoa OR MaBan LIKE @TuKhoa) " +
                         "  AND (@KhuVuc = '' OR KhuVuc = @KhuVuc) " +
                         "  AND (@TrangThai = '' OR TrangThai = @TrangThai) " +
                         "  AND (@AnBanNgung = 0 OR NgungSuDung = 0) " +
                         "ORDER BY KhuVuc DESC, LEN(MaBan), MaBan";
            return DBConnection.LayBang(sql, DBConnection.TS("@TuKhoa", "%" + tuKhoa + "%"),
                DBConnection.TS("@KhuVuc", khuVuc ?? ""), DBConnection.TS("@TrangThai", trangThai ?? ""),
                DBConnection.TS("@AnBanNgung", anBanNgung));
        }

        public BanDTO LayTheoMa(string maBan)
        {
            DataTable dt = DBConnection.LayBang("SELECT * FROM Ban WHERE MaBan = @MaBan", DBConnection.TS("@MaBan", maBan));
            if (dt.Rows.Count == 0) return null;
            DataRow r = dt.Rows[0];
            BanDTO ban = new BanDTO(r["MaBan"].ToString(), r["TenBan"].ToString(), r["KhuVuc"].ToString(),
                (int)r["SoGhe"], r["TrangThai"].ToString(), (bool)r["NgungSuDung"]);
            return ban;
        }

        public string LayMaLonNhat()
        {
           
            object kq = DBConnection.LayGiaTri("SELECT TOP 1 MaBan FROM Ban ORDER BY LEN(MaBan) DESC, MaBan DESC");
            return kq == null || kq == System.DBNull.Value ? null : kq.ToString();
        }

        public bool TrungTen(string tenBan, string maBoQua)
        {
            string sql = "SELECT COUNT(*) FROM Ban WHERE TenBan = @TenBan AND MaBan <> @Ma";
            return (int)DBConnection.LayGiaTri(sql, DBConnection.TS("@TenBan", tenBan), DBConnection.TS("@Ma", maBoQua ?? "")) > 0;
        }

        public int Them(BanDTO ban)
        {
            string sql = "INSERT INTO Ban (MaBan, TenBan, KhuVuc, SoGhe, TrangThai, NgungSuDung) " +
                         "VALUES (@MaBan, @TenBan, @KhuVuc, @SoGhe, N'Trống', 0)";
            return DBConnection.ThucThi(sql, DBConnection.TS("@MaBan", ban.MaBan), DBConnection.TS("@TenBan", ban.TenBan),
                DBConnection.TS("@KhuVuc", ban.KhuVuc), DBConnection.TS("@SoGhe", ban.SoGhe));
        }

        public int Sua(BanDTO ban)
        {
            string sql = "UPDATE Ban SET TenBan = @TenBan, KhuVuc = @KhuVuc, SoGhe = @SoGhe WHERE MaBan = @MaBan";
            return DBConnection.ThucThi(sql, DBConnection.TS("@MaBan", ban.MaBan), DBConnection.TS("@TenBan", ban.TenBan),
                DBConnection.TS("@KhuVuc", ban.KhuVuc), DBConnection.TS("@SoGhe", ban.SoGhe));
        }

        
        public int DatTruoc(string maBan)
        {
            string sql = "UPDATE Ban SET TrangThai = N'Đã đặt' " +
                         "WHERE MaBan = @MaBan AND TrangThai = N'Trống' AND NgungSuDung = 0";
            return DBConnection.ThucThi(sql, DBConnection.TS("@MaBan", maBan));
        }

        
        public int HuyDat(string maBan)
        {
            string sql = "UPDATE Ban SET TrangThai = N'Trống' WHERE MaBan = @MaBan AND TrangThai = N'Đã đặt'";
            return DBConnection.ThucThi(sql, DBConnection.TS("@MaBan", maBan));
        }

        
        public void NhanBan(string maBan, SqlConnection conn, SqlTransaction tran)
        {
            string sql = "UPDATE Ban SET TrangThai = N'Có khách' " +
                         "WHERE MaBan = @MaBan AND NgungSuDung = 0 AND TrangThai IN (N'Trống', N'Đã đặt')";
            SqlCommand cmd = new SqlCommand(sql, conn, tran);
            cmd.Parameters.AddWithValue("@MaBan", maBan);
            if (cmd.ExecuteNonQuery() != 1)
                throw new System.InvalidOperationException("Bàn vừa có khách khác. Hãy làm mới và chọn lại bàn.");
        }

        public int CapNhatTrangThai(string maBan, string trangThai)
        {
            return DBConnection.ThucThi("UPDATE Ban SET TrangThai = @TrangThai WHERE MaBan = @MaBan",
                DBConnection.TS("@TrangThai", trangThai), DBConnection.TS("@MaBan", maBan));
        }

        
        public void CapNhatTrangThai(string maBan, string trangThai, SqlConnection conn, SqlTransaction tran)
        {
            using (SqlCommand cmd = new SqlCommand("UPDATE Ban SET TrangThai = @TrangThai WHERE MaBan = @MaBan", conn, tran))
            {
                cmd.Parameters.AddWithValue("@TrangThai", trangThai);
                cmd.Parameters.AddWithValue("@MaBan", maBan);
                cmd.ExecuteNonQuery();
            }
        }

        public int CapNhatNgungSuDung(string maBan, bool ngung)
        {
            return DBConnection.ThucThi("UPDATE Ban SET NgungSuDung = @Ngung WHERE MaBan = @MaBan AND TrangThai=N'Trống'",
                DBConnection.TS("@Ngung", ngung), DBConnection.TS("@MaBan", maBan));
        }
    }
}
