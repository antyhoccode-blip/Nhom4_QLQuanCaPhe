namespace QLQuanCaPhe.BLL
{
    /// <summary>
    /// Sinh mã tiếp theo từ mã lớn nhất hiện có. Ví dụ: ("HD", "HD002075", 6) → "HD002076".
    /// </summary>
    public class MaTuDong
    {
        public static string Tao(string tienTo, string maLonNhat, int soChuSo)
        {
            int so = 0;
            if (!string.IsNullOrEmpty(maLonNhat) && maLonNhat.Length > tienTo.Length)
                int.TryParse(maLonNhat.Substring(tienTo.Length), out so);
            return tienTo + (so + 1).ToString().PadLeft(soChuSo, '0');
        }
    }
}
