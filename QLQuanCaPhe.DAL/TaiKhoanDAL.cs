using System.Data;
using QLQuanCaPhe.DTO;

namespace QLQuanCaPhe.DAL
{
    public class TaiKhoanDAL
    {
        public bool ConHieuLuc(string ten, string maNV, string chucVu)
        {
            string sql = "SELECT COUNT(*) FROM dbo.TaiKhoan tk JOIN dbo.NhanVien nv ON tk.MaNV=nv.MaNV " +
                         "WHERE tk.TenDangNhap=@Ten AND tk.MaNV=@Ma AND tk.TrangThai=1 " +
                         "AND nv.TrangThai=N'Đang làm' AND nv.ChucVu=@CV";
            return (int)DBConnection.LayGiaTri(sql, DBConnection.TS("@Ten", ten),
                DBConnection.TS("@Ma", maNV), DBConnection.TS("@CV", chucVu)) == 1;
        }

        public TaiKhoanDTO LayTheoTen(string tenDangNhap)
        {
            DataTable dt = DBConnection.LayBang("SELECT * FROM TaiKhoan WHERE TenDangNhap = @Ten", DBConnection.TS("@Ten", tenDangNhap));
            if (dt.Rows.Count == 0) return null;
            DataRow r = dt.Rows[0];
            return new TaiKhoanDTO(r["TenDangNhap"].ToString(), r["MatKhauHash"].ToString().Trim(), r["Salt"].ToString().Trim(),
                r["MaNV"].ToString(), (bool)r["TrangThai"]);
        }

        public TaiKhoanDTO LayTheoMaNV(string maNV)
        {
            object ten = DBConnection.LayGiaTri("SELECT TenDangNhap FROM TaiKhoan WHERE MaNV = @MaNV", DBConnection.TS("@MaNV", maNV));
            return ten == null ? null : LayTheoTen(ten.ToString());
        }

        /// <param name="trangThai">-1 tất cả, 1 hoạt động, 0 đã khóa</param>
        public DataTable LayDanhSach(string tuKhoa, int trangThai)
        {
            string sql = "SELECT tk.TenDangNhap, tk.MaNV, nv.TenNV, nv.ChucVu, nv.TrangThai AS TrangThaiNV, tk.TrangThai, " +
                         "       CASE WHEN tk.TrangThai = 1 THEN N'Hoạt động' ELSE N'Đã khóa' END AS TrangThaiText " +
                         "FROM TaiKhoan tk JOIN NhanVien nv ON nv.MaNV = tk.MaNV " +
                         "WHERE (tk.TenDangNhap LIKE @TuKhoa OR nv.TenNV LIKE @TuKhoa) " +
                         "  AND (@TrangThai = -1 OR tk.TrangThai = @TrangThai) " +
                         "ORDER BY tk.MaNV";
            return DBConnection.LayBang(sql, DBConnection.TS("@TuKhoa", "%" + tuKhoa + "%"), DBConnection.TS("@TrangThai", trangThai));
        }

        public int Them(TaiKhoanDTO tk)
        {
            string sql = "INSERT INTO TaiKhoan (TenDangNhap, MatKhauHash, Salt, MaNV, TrangThai) VALUES (@Ten, @Hash, @Salt, @MaNV, 1)";
            return DBConnection.ThucThi(sql, DBConnection.TS("@Ten", tk.TenDangNhap), DBConnection.TS("@Hash", tk.MatKhauHash),
                DBConnection.TS("@Salt", tk.Salt), DBConnection.TS("@MaNV", tk.MaNV));
        }

        public int CapNhatTrangThai(string tenDangNhap, bool hoatDong)
        {
            return DBConnection.ThucThi("UPDATE TaiKhoan SET TrangThai = @TrangThai WHERE TenDangNhap = @Ten",
                DBConnection.TS("@TrangThai", hoatDong), DBConnection.TS("@Ten", tenDangNhap));
        }

        /// <summary>Khóa tài khoản của nhân viên (dùng khi nhân viên nghỉ việc).</summary>
        public int KhoaTheoNhanVien(string maNV)
        {
            return DBConnection.ThucThi("UPDATE TaiKhoan SET TrangThai = 0 WHERE MaNV = @MaNV",
                DBConnection.TS("@MaNV", maNV));
        }

        public int CapNhatMatKhau(string tenDangNhap, string hash, string salt)
        {
            return DBConnection.ThucThi("UPDATE TaiKhoan SET MatKhauHash = @Hash, Salt = @Salt WHERE TenDangNhap = @Ten",
                DBConnection.TS("@Hash", hash), DBConnection.TS("@Salt", salt), DBConnection.TS("@Ten", tenDangNhap));
        }
    }
}
