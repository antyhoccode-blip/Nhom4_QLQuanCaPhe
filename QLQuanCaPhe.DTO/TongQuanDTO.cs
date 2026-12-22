namespace QLQuanCaPhe.DTO
{
  
    public class TongQuanDTO
    {
        public int BanCoKhach { get; set; }
        public int TongBan { get; set; }
        public int SoNhanVien { get; set; }
        public decimal DoanhThu { get; set; }
        public int SoHoaDon { get; set; }
        public decimal TrungBinh { get; set; }
        public decimal DoanhThuKyTruoc { get; set; }
        public int SoHoaDonKyTruoc { get; set; }
        public decimal TrungBinhKyTruoc { get; set; }
        public string MonBanChay { get; set; }
        public int SoLuongMonBanChay { get; set; }
        public string DVTMonBanChay { get; set; }

        public TongQuanDTO()
        {
        }
    }
}
