using System.Text.RegularExpressions;

namespace QLQuanCaPhe.BLL
{
    internal class KiemTra
    {
        public static bool Trong(string s)
        {
            return string.IsNullOrWhiteSpace(s);
        }

        public static bool LaSoDienThoai(string s)
        {
            return s != null && Regex.IsMatch(s, @"^0\d{9}$");
        }
    }
}
