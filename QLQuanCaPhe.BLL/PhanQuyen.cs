using System;

namespace QLQuanCaPhe.BLL
{
    public class PhanQuyen
    {
        public const string QUAN_LY = "Quản lý";
        public const string NHAN_VIEN = "Nhân viên";
        public static readonly string[] BAN_HANG = { QUAN_LY, NHAN_VIEN };
        public static readonly string[] THANH_TOAN = { QUAN_LY, NHAN_VIEN };
        public static readonly string[] HOA_DON = { QUAN_LY, NHAN_VIEN };
        public static readonly string[] HUY_HOA_DON = { QUAN_LY };
        public static readonly string[] KHACH_HANG = { QUAN_LY, NHAN_VIEN };
        public static readonly string[] BAN = { QUAN_LY, NHAN_VIEN };
        public static readonly string[] DANH_MUC = { QUAN_LY };  
        public static readonly string[] QUAN_TRI = { QUAN_LY }; 

        public static bool CoQuyen(string[] chucVuDuocPhep)
        {
            if (!PhienDangNhap.DaDangNhap) return false;
            return Array.IndexOf(chucVuDuocPhep, PhienDangNhap.ChucVu) >= 0;
        }

        public static bool PhienHopLe()
        {
            if (!PhienDangNhap.DaDangNhap) return false;
            QLQuanCaPhe.DAL.TaiKhoanDAL dal = new QLQuanCaPhe.DAL.TaiKhoanDAL();
            return dal.ConHieuLuc(PhienDangNhap.TenDangNhap, PhienDangNhap.MaNV, PhienDangNhap.ChucVu);
        }

        public static void KiemTra(string[] chucVuDuocPhep)
        {
            if (!PhienHopLe())
                throw new BLLException("Phiên đăng nhập không còn hợp lệ. Vui lòng đăng nhập lại.");
            if (!CoQuyen(chucVuDuocPhep))
                throw new BLLException("Bạn không có quyền thực hiện chức năng này.");
        }
    }
}
