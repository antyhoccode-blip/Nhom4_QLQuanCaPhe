using System;
using System.Data;
using System.Data.SqlClient;
using QLQuanCaPhe.DAL;
using QLQuanCaPhe.DTO;

namespace QLQuanCaPhe.BLL
{
    public class TaiKhoanBLL
    {
        private TaiKhoanDAL dal = new TaiKhoanDAL();
        private NhanVienDAL nhanVienDAL = new NhanVienDAL();
        private NhatKyBLL nhatKyBLL = new NhatKyBLL();


        public void DangNhap(string tenDangNhap, string matKhau)
        {
            if (KiemTra.Trong(tenDangNhap) || string.IsNullOrEmpty(matKhau))
                throw new BLLException("Vui lòng nhập đầy đủ tên đăng nhập và mật khẩu.");
            tenDangNhap = tenDangNhap.Trim();
            TaiKhoanDTO tk;
            try
            {
                tk = dal.LayTheoTen(tenDangNhap);
            }
            catch (SqlException ex)
            {
                throw XuLyLoi.TuSql(ex, "Không thể kết nối cơ sở dữ liệu.");
            }

            PhienDangNhap.Xoa();
            if (tk == null || !string.Equals(tk.MatKhauHash, MatKhau.Bam(tk.Salt, matKhau), StringComparison.OrdinalIgnoreCase))
            {
                
                nhatKyBLL.Ghi("Đăng nhập thất bại", "TaiKhoan",
                    tk == null ? "Tên đăng nhập không tồn tại: " + tenDangNhap : "Sai mật khẩu cho tài khoản " + tenDangNhap);
                throw new BLLException("Sai tên đăng nhập hoặc mật khẩu.");
            }
            if (!tk.TrangThai)
            {
                nhatKyBLL.Ghi("Đăng nhập thất bại", "TaiKhoan", "Tài khoản " + tenDangNhap + " đang bị khóa");
                throw new BLLException("Tài khoản đã bị khóa. Vui lòng liên hệ Quản lý.");
            }

            NhanVienDTO nv;
            try
            {
                nv = nhanVienDAL.LayTheoMa(tk.MaNV);
            }
            catch (SqlException ex)
            {
                throw XuLyLoi.TuSql(ex, "Không thể kết nối cơ sở dữ liệu.");
            }
            if (nv == null || nv.TrangThai != "Đang làm")
                throw new BLLException("Tài khoản không có hồ sơ nhân viên đang làm việc.");
            if (nv.ChucVu != PhanQuyen.QUAN_LY && nv.ChucVu != PhanQuyen.NHAN_VIEN)
                throw new BLLException("Chức vụ chưa được cập nhật. Vui lòng kiểm tra lại cơ sở dữ liệu.");

            PhienDangNhap.TenDangNhap = tk.TenDangNhap;
            PhienDangNhap.MaNV = nv.MaNV;
            PhienDangNhap.TenNV = nv.TenNV;
            PhienDangNhap.ChucVu = nv.ChucVu;
            nhatKyBLL.Ghi("Đăng nhập", "TaiKhoan", "Tài khoản " + tk.TenDangNhap + " đăng nhập thành công");
        }

        public void DangXuat()
        {
            PhienDangNhap.Xoa();
        }

       
        public void DoiMatKhau(string matKhauCu, string matKhauMoi, string nhapLai)
        {
            if (string.IsNullOrEmpty(matKhauCu) || string.IsNullOrEmpty(matKhauMoi) || string.IsNullOrEmpty(nhapLai))
                throw new BLLException("Vui lòng nhập đầy đủ mật khẩu hiện tại, mật khẩu mới và nhập lại.");
            QuyTacMatKhau.KiemTraMatKhauMoi(matKhauCu, matKhauMoi);
            if (matKhauMoi != nhapLai)
                throw new BLLException("Nhập lại mật khẩu không khớp.");
            try
            {
                TaiKhoanDTO tk = dal.LayTheoTen(PhienDangNhap.TenDangNhap);
                if (!string.Equals(tk.MatKhauHash, MatKhau.Bam(tk.Salt, matKhauCu), StringComparison.OrdinalIgnoreCase))
                    throw new BLLException("Mật khẩu hiện tại không đúng.");
                string salt = MatKhau.TaoSalt();
                dal.CapNhatMatKhau(tk.TenDangNhap, MatKhau.Bam(salt, matKhauMoi), salt);
            }
            catch (SqlException ex)
            {
                throw XuLyLoi.TuSql(ex, "Không thể đổi mật khẩu. Vui lòng thử lại.");
            }
            nhatKyBLL.Ghi("Đổi mật khẩu", "TaiKhoan", "Tài khoản " + PhienDangNhap.TenDangNhap + " đổi mật khẩu");
        }

       

        public DataTable LayDanhSach(string tuKhoa, int trangThai)
        {
            PhanQuyen.KiemTra(PhanQuyen.QUAN_TRI);
            try
            {
                return dal.LayDanhSach(tuKhoa ?? "", trangThai);
            }
            catch (SqlException ex)
            {
                throw XuLyLoi.TuSql(ex, "Không thể tải danh sách tài khoản.");
            }
        }

        public DataTable LayNhanVienChuaCoTaiKhoan()
        {
            try
            {
                return nhanVienDAL.LayChuaCoTaiKhoan();
            }
            catch (SqlException ex)
            {
                throw XuLyLoi.TuSql(ex, "Không thể tải danh sách nhân viên.");
            }
        }

        public void CapTaiKhoan(string tenDangNhap, string maNV)
        {
            PhanQuyen.KiemTra(PhanQuyen.QUAN_TRI);
            if (KiemTra.Trong(tenDangNhap) || KiemTra.Trong(maNV))
                throw new BLLException("Vui lòng nhập tên đăng nhập và chọn nhân viên.");
            tenDangNhap = tenDangNhap.Trim();
            if (tenDangNhap.Length > 30 || tenDangNhap.Contains(" "))
                throw new BLLException("Tên đăng nhập tối đa 30 ký tự và không chứa khoảng trắng.");
            try
            {
                if (dal.LayTheoTen(tenDangNhap) != null)
                    throw new BLLException("Tên đăng nhập đã tồn tại. Vui lòng chọn tên khác.");
                if (dal.LayTheoMaNV(maNV) != null)
                    throw new BLLException("Nhân viên này đã được cấp tài khoản trên hệ thống.");
                string salt = MatKhau.TaoSalt();
                dal.Them(new TaiKhoanDTO(tenDangNhap, MatKhau.Bam(salt, MatKhau.MAC_DINH), salt, maNV, true));
            }
            catch (SqlException ex)
            {
                throw XuLyLoi.TuSql(ex, "Không thể lưu dữ liệu. Vui lòng thử lại.");
            }
            nhatKyBLL.Ghi("Cấp tài khoản", "TaiKhoan", "Cấp tài khoản " + tenDangNhap + " cho " + maNV);
        }

      
        public bool KhoaMoKhoa(string tenDangNhap)
        {
            PhanQuyen.KiemTra(PhanQuyen.QUAN_TRI);
            if (KiemTra.Trong(tenDangNhap))
                throw new BLLException("Vui lòng chọn một tài khoản trong danh sách.");
            bool hoatDongMoi;
            try
            {
                TaiKhoanDTO tk = dal.LayTheoTen(tenDangNhap);
                if (tk == null)
                    throw new BLLException("Vui lòng chọn một tài khoản trong danh sách.");
                hoatDongMoi = !tk.TrangThai;
                if (!hoatDongMoi && tk.TenDangNhap == PhienDangNhap.TenDangNhap)
                    throw new BLLException("Không thể tự khóa tài khoản đang đăng nhập.");
                if (hoatDongMoi)
                {
                    NhanVienDTO nv = nhanVienDAL.LayTheoMa(tk.MaNV);
                    if (nv.TrangThai == "Nghỉ việc")
                        throw new BLLException("Không thể mở khóa tài khoản của nhân viên đã nghỉ việc.");
                }
                dal.CapNhatTrangThai(tenDangNhap, hoatDongMoi);
            }
            catch (SqlException ex)
            {
                throw XuLyLoi.TuSql(ex, "Không thể lưu dữ liệu. Vui lòng thử lại.");
            }
            nhatKyBLL.Ghi(hoatDongMoi ? "Mở khóa tài khoản" : "Khóa tài khoản", "TaiKhoan",
                (hoatDongMoi ? "Mở khóa tài khoản " : "Khóa tài khoản ") + tenDangNhap);
            return hoatDongMoi;
        }

        public void DatLaiMatKhau(string tenDangNhap)
        {
            PhanQuyen.KiemTra(PhanQuyen.QUAN_TRI);
            if (KiemTra.Trong(tenDangNhap))
                throw new BLLException("Vui lòng chọn một tài khoản trong danh sách.");
            try
            {
                string salt = MatKhau.TaoSalt();
                dal.CapNhatMatKhau(tenDangNhap, MatKhau.Bam(salt, MatKhau.MAC_DINH), salt);
            }
            catch (SqlException ex)
            {
                throw XuLyLoi.TuSql(ex, "Không thể lưu dữ liệu. Vui lòng thử lại.");
            }
            nhatKyBLL.Ghi("Đặt lại mật khẩu", "TaiKhoan", "Đặt lại mật khẩu tài khoản " + tenDangNhap);
        }
    }
}
