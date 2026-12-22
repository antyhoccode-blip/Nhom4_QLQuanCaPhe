using System;
using System.Data;
using System.Data.SqlClient;
using QLQuanCaPhe.DAL;
using QLQuanCaPhe.DTO;

namespace QLQuanCaPhe.BLL
{
    public class NhanVienBLL
    {
        private NhanVienDAL dal = new NhanVienDAL();
        private TaiKhoanDAL taiKhoanDAL = new TaiKhoanDAL();
        private NhatKyBLL nhatKyBLL = new NhatKyBLL();

        public DataTable LayDanhSach(string tuKhoa, string chucVu, string trangThai)
        {
            try
            {
                return dal.LayDanhSach(tuKhoa ?? "", chucVu, trangThai);
            }
            catch (SqlException ex)
            {
                throw XuLyLoi.TuSql(ex, "Không thể tải danh sách nhân viên.");
            }
        }

        public NhanVienDTO LayTheoMa(string maNV)
        {
            try
            {
                return dal.LayTheoMa(maNV);
            }
            catch (SqlException ex)
            {
                throw XuLyLoi.TuSql(ex, "Không thể tải thông tin nhân viên.");
            }
        }

        public string TaoMaMoi()
        {
            try
            {
                return MaTuDong.Tao("NV", dal.LayMaLonNhat(), 3);
            }
            catch (SqlException ex)
            {
                throw XuLyLoi.TuSql(ex, "Không thể tạo mã nhân viên.");
            }
        }

        private void KiemTraDuLieu(NhanVienDTO nv)
        {
            if (KiemTra.Trong(nv.TenNV) || KiemTra.Trong(nv.DienThoai) || KiemTra.Trong(nv.ChucVu) || KiemTra.Trong(nv.GioiTinh))
                throw new BLLException("Vui lòng nhập đầy đủ thông tin bắt buộc.");
            if (nv.ChucVu != PhanQuyen.QUAN_LY && nv.ChucVu != PhanQuyen.NHAN_VIEN)
                throw new BLLException("Chỉ chọn Quản lý hoặc Nhân viên.");
            nv.TenNV = nv.TenNV.Trim();
            nv.DienThoai = nv.DienThoai.Trim();
            nv.DiaChi = KiemTra.Trong(nv.DiaChi) ? null : nv.DiaChi.Trim();
            if (!KiemTra.LaSoDienThoai(nv.DienThoai))
                throw new BLLException("Số điện thoại phải gồm 10 chữ số và bắt đầu bằng số 0.");
            if (nv.NgayVaoLam.Date > DateTime.Today)
                throw new BLLException("Ngày vào làm không được sau ngày hiện tại.");
            if (nv.NgaySinh.Date >= nv.NgayVaoLam.Date)
                throw new BLLException("Ngày sinh phải trước ngày vào làm.");
            if (nv.NgaySinh.Date.AddYears(18) > DateTime.Today)
                throw new BLLException("Nhân viên phải đủ 18 tuổi.");
            if (dal.TrungDienThoai(nv.DienThoai, nv.MaNV))
                throw new BLLException("Số điện thoại đã được dùng cho nhân viên khác.");
        }

        public void Them(NhanVienDTO nv)
        {
            PhanQuyen.KiemTra(PhanQuyen.QUAN_TRI);
            try
            {
                nv.MaNV = TaoMaMoi();
                nv.TrangThai = "Đang làm";
                KiemTraDuLieu(nv);
                dal.Them(nv);
            }
            catch (SqlException ex)
            {
                throw XuLyLoi.TuSql(ex, "Không thể lưu dữ liệu. Vui lòng thử lại.");
            }
            nhatKyBLL.Ghi("Thêm", "NhanVien", "Thêm " + nv.MaNV + " " + nv.TenNV + " (" + nv.ChucVu + ")");
        }

        public void Sua(NhanVienDTO nv)
        {
            PhanQuyen.KiemTra(PhanQuyen.QUAN_TRI);
            if (KiemTra.Trong(nv.MaNV))
                throw new BLLException("Vui lòng chọn một nhân viên trong danh sách.");
            if (nv.MaNV == PhienDangNhap.MaNV && (nv.TrangThai == "Nghỉ việc" || nv.ChucVu != PhanQuyen.QUAN_LY))
                throw new BLLException("Không thể đổi chức vụ hoặc cho nghỉ việc chính tài khoản đang đăng nhập.");
            NhanVienDTO cu;
            try
            {
                cu = dal.LayTheoMa(nv.MaNV);
                KiemTraDuLieu(nv);
                dal.Sua(nv);
                
                if (nv.TrangThai == "Nghỉ việc")
                    taiKhoanDAL.KhoaTheoNhanVien(nv.MaNV);
            }
            catch (SqlException ex)
            {
                throw XuLyLoi.TuSql(ex, "Không thể lưu dữ liệu. Vui lòng thử lại.");
            }
            string moTa = "Sửa hồ sơ " + nv.MaNV + " " + nv.TenNV;
            if (cu != null && cu.TrangThai != nv.TrangThai)
                moTa = nv.MaNV + " " + nv.TenNV + " chuyển sang " + nv.TrangThai;
            nhatKyBLL.Ghi("Sửa", "NhanVien", moTa);
        }

      
        public bool CapNhatHoSo(NhanVienDTO nv)
        {
            if (!PhienDangNhap.DaDangNhap || nv.MaNV != PhienDangNhap.MaNV)
                throw new BLLException("Bạn chỉ được sửa hồ sơ của chính mình.");
            if (!KiemTra.Trong(nv.TenNV) && nv.TenNV.Trim().Length > 50)
                throw new BLLException("Họ và tên tối đa 50 ký tự.");
            if (!KiemTra.Trong(nv.DiaChi) && nv.DiaChi.Trim().Length > 200)
                throw new BLLException("Địa chỉ tối đa 200 ký tự.");
            NhanVienDTO cu;
            try
            {
                cu = dal.LayTheoMa(nv.MaNV);
                if (cu == null)
                    throw new BLLException("Không tìm thấy hồ sơ nhân viên.");
               
                nv.ChucVu = cu.ChucVu;
                nv.NgayVaoLam = cu.NgayVaoLam;
                nv.TrangThai = cu.TrangThai;
                KiemTraDuLieu(nv);
                if (nv.TenNV == cu.TenNV && nv.GioiTinh == cu.GioiTinh && nv.NgaySinh.Date == cu.NgaySinh.Date &&
                    nv.DienThoai == cu.DienThoai && (nv.DiaChi ?? "") == (cu.DiaChi ?? ""))
                    return false;
                dal.CapNhatHoSo(nv);
            }
            catch (SqlException ex)
            {
                throw XuLyLoi.TuSql(ex, "Không thể lưu hồ sơ. Vui lòng thử lại.");
            }
            PhienDangNhap.TenNV = nv.TenNV;
            nhatKyBLL.Ghi("Sửa", "NhanVien", nv.MaNV + " tự cập nhật hồ sơ cá nhân");
            return true;
        }

        
        public void ChoNghiViec(string maNV)
        {
            PhanQuyen.KiemTra(PhanQuyen.QUAN_TRI);
            if (KiemTra.Trong(maNV))
                throw new BLLException("Vui lòng chọn một nhân viên trong danh sách.");
            if (maNV == PhienDangNhap.MaNV)
                throw new BLLException("Không thể cho nghỉ việc chính tài khoản đang đăng nhập.");
            NhanVienDTO nv;
            try
            {
                nv = dal.LayTheoMa(maNV);
                if (nv.TrangThai == "Nghỉ việc")
                    throw new BLLException("Nhân viên này đã ở trạng thái Nghỉ việc.");
                dal.CapNhatTrangThai(maNV, "Nghỉ việc");
                taiKhoanDAL.KhoaTheoNhanVien(maNV);
            }
            catch (SqlException ex)
            {
                throw XuLyLoi.TuSql(ex, "Không thể lưu dữ liệu. Vui lòng thử lại.");
            }
            nhatKyBLL.Ghi("Sửa", "NhanVien", nv.MaNV + " " + nv.TenNV + " chuyển sang Nghỉ việc");
        }
    }
}
