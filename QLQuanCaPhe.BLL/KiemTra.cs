using System.Text.RegularExpressions;

namespace QLQuanCaPhe.BLL
{
    /// <summary>Các hàm kiểm tra định dạng dùng chung.</summary>
    internal class KiemTra
    {
        public static bool Trong(string s)
        {
            return string.IsNullOrWhiteSpace(s);
        }

        /// <summary>10 chữ số, bắt đầu bằng 0.</summary>
        public static bool LaSoDienThoai(string s)
        {
            return s != null && Regex.IsMatch(s, @"^0\d{9}$");
        }
    }
}
