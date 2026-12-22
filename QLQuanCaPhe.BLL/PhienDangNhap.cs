namespace QLQuanCaPhe.BLL
{
    public class PhienDangNhap
    {
        public static string TenDangNhap { get; set; }
        public static string MaNV { get; set; }
        public static string TenNV { get; set; }
        public static string ChucVu { get; set; }

        public static bool DaDangNhap
        {
            get { return MaNV != null; }
        }

        public static void Xoa()
        {
            TenDangNhap = null;
            MaNV = null;
            TenNV = null;
            ChucVu = null;
        }
    }
}
