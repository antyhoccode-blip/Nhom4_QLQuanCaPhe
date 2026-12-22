using System;
using System.Linq;

namespace QLQuanCaPhe.BLL
{
    public class QuyTacMatKhau
    {
        public const int DO_DAI_TOI_THIEU = 8;

        public static bool DuDoDai(string mk)
        {
            return mk != null && mk.Length >= DO_DAI_TOI_THIEU;
        }

        public static bool CoHoaVaThuong(string mk)
        {
            return mk != null && mk.Any(char.IsUpper) && mk.Any(char.IsLower);
        }

        public static bool CoChuSo(string mk)
        {
            return mk != null && mk.Any(char.IsDigit);
        }

        public static bool CoKyTuDacBiet(string mk)
        {
            return mk != null && mk.Any(c => !char.IsLetterOrDigit(c));
        }

  
        public static int DoManh(string mk)
        {
            if (string.IsNullOrEmpty(mk)) return 0;
            int diem = 0;
            if (DuDoDai(mk)) diem++;
            if (CoHoaVaThuong(mk)) diem++;
            if (CoChuSo(mk)) diem++;
            if (CoKyTuDacBiet(mk) || mk.Length >= 12) diem++;
            if (!DuDoDai(mk) && diem > 1) diem = 1;  
            return diem == 0 ? 1 : diem;
        }

        public static string TenDoManh(int doManh)
        {
            switch (doManh)
            {
                case 1: return "Yếu";
                case 2: return "Trung bình";
                case 3: return "Khá";
                case 4: return "Mạnh";
                default: return "";
            }
        }

        public static void KiemTraMatKhauMoi(string matKhauCu, string matKhauMoi)
        {
            if (!DuDoDai(matKhauMoi))
                throw new BLLException("Mật khẩu mới phải có ít nhất " + DO_DAI_TOI_THIEU + " ký tự.");
            if (!CoHoaVaThuong(matKhauMoi))
                throw new BLLException("Mật khẩu mới phải có cả chữ hoa và chữ thường.");
            if (!CoChuSo(matKhauMoi))
                throw new BLLException("Mật khẩu mới phải có ít nhất 1 chữ số.");
            if (matKhauMoi == matKhauCu)
                throw new BLLException("Mật khẩu mới phải khác mật khẩu hiện tại.");
        }
    }
}
