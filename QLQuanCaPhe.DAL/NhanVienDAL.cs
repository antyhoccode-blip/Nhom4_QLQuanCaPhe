using System;
using System.Data;
using QLQuanCaPhe.DTO;

namespace QLQuanCaPhe.DAL
{
    public class NhanVienDAL
    {
        public DataTable LayDanhSach(string tuKhoa, string chucVu, string trangThai)
        {
            string sql = "SELECT MaNV, TenNV, GioiTinh, NgaySinh, DienThoai, DiaChi, ChucVu, NgayVaoLam, TrangThai " +
                         "FROM NhanVien " +
                         "WHERE (MaNV LIKE @TuKhoa OR TenNV LIKE @TuKhoa OR DienThoai LIKE @TuKhoa) " +
                         "  AND (@ChucVu = '' OR ChucVu = @ChucVu) " +
                         "  AND (@TrangThai = '' OR TrangThai = @TrangThai) " +
                         "ORDER BY MaNV";
            return DBConnection.LayBang(sql, DBConnection.TS("@TuKhoa", "%" + tuKhoa + "%"),
                DBConnection.TS("@ChucVu", chucVu ?? ""), DBConnection.TS("@TrangThai", trangThai ?? ""));
        }

       
        public DataTable LayChuaCoTaiKhoan()
        {
            string sql = "SELECT MaNV, MaNV + ' - ' + TenNV + ' (' + ChucVu + ')' AS HienThi FROM NhanVien " +
                         "WHERE TrangThai = N'Đang làm' AND MaNV NOT IN (SELECT MaNV FROM TaiKhoan) ORDER BY MaNV";
            return DBConnection.LayBang(sql);
        }

        public NhanVienDTO LayTheoMa(string maNV)
        {
            DataTable dt = DBConnection.LayBang("SELECT * FROM NhanVien WHERE MaNV = @MaNV", DBConnection.TS("@MaNV", maNV));
            if (dt.Rows.Count == 0) return null;
            DataRow r = dt.Rows[0];
            return new NhanVienDTO(r["MaNV"].ToString(), r["TenNV"].ToString(), r["GioiTinh"].ToString(),
                (DateTime)r["NgaySinh"], r["DienThoai"].ToString(), r["DiaChi"].ToString(), r["ChucVu"].ToString(),
                (DateTime)r["NgayVaoLam"], r["TrangThai"].ToString());
        }

        public string LayMaLonNhat()
        {
            object kq = DBConnection.LayGiaTri("SELECT MAX(MaNV) FROM NhanVien");
            return kq == null || kq == DBNull.Value ? null : kq.ToString();
        }

        public bool TrungDienThoai(string dienThoai, string maBoQua)
        {
            string sql = "SELECT COUNT(*) FROM NhanVien WHERE DienThoai = @DienThoai AND MaNV <> @Ma";
            return (int)DBConnection.LayGiaTri(sql, DBConnection.TS("@DienThoai", dienThoai), DBConnection.TS("@Ma", maBoQua ?? "")) > 0;
        }

        public int Them(NhanVienDTO nv)
        {
            string sql = "INSERT INTO NhanVien (MaNV, TenNV, GioiTinh, NgaySinh, DienThoai, DiaChi, ChucVu, NgayVaoLam, TrangThai) " +
                         "VALUES (@MaNV, @TenNV, @GioiTinh, @NgaySinh, @DienThoai, @DiaChi, @ChucVu, @NgayVaoLam, @TrangThai)";
            return DBConnection.ThucThi(sql, ThamSo(nv));
        }

        public int Sua(NhanVienDTO nv)
        {
            string sql = "UPDATE NhanVien SET TenNV = @TenNV, GioiTinh = @GioiTinh, NgaySinh = @NgaySinh, DienThoai = @DienThoai, " +
                         "DiaChi = @DiaChi, ChucVu = @ChucVu, NgayVaoLam = @NgayVaoLam, TrangThai = @TrangThai WHERE MaNV = @MaNV";
            return DBConnection.ThucThi(sql, ThamSo(nv));
        }

        
        public int CapNhatHoSo(NhanVienDTO nv)
        {
            string sql = "UPDATE NhanVien SET TenNV = @TenNV, GioiTinh = @GioiTinh, NgaySinh = @NgaySinh, " +
                         "DienThoai = @DienThoai, DiaChi = @DiaChi WHERE MaNV = @MaNV";
            return DBConnection.ThucThi(sql, DBConnection.TS("@MaNV", nv.MaNV), DBConnection.TS("@TenNV", nv.TenNV),
                DBConnection.TS("@GioiTinh", nv.GioiTinh), DBConnection.TS("@NgaySinh", nv.NgaySinh.Date),
                DBConnection.TS("@DienThoai", nv.DienThoai), DBConnection.TS("@DiaChi", nv.DiaChi));
        }

        public int CapNhatTrangThai(string maNV, string trangThai)
        {
            return DBConnection.ThucThi("UPDATE NhanVien SET TrangThai = @TrangThai WHERE MaNV = @MaNV",
                DBConnection.TS("@TrangThai", trangThai), DBConnection.TS("@MaNV", maNV));
        }

        private System.Data.SqlClient.SqlParameter[] ThamSo(NhanVienDTO nv)
        {
            return new System.Data.SqlClient.SqlParameter[] {
                DBConnection.TS("@MaNV", nv.MaNV), DBConnection.TS("@TenNV", nv.TenNV),
                DBConnection.TS("@GioiTinh", nv.GioiTinh), DBConnection.TS("@NgaySinh", nv.NgaySinh.Date),
                DBConnection.TS("@DienThoai", nv.DienThoai), DBConnection.TS("@DiaChi", nv.DiaChi),
                DBConnection.TS("@ChucVu", nv.ChucVu), DBConnection.TS("@NgayVaoLam", nv.NgayVaoLam.Date),
                DBConnection.TS("@TrangThai", nv.TrangThai) };
        }
    }
}
