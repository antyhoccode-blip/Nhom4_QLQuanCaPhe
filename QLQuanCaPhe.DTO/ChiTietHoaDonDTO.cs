using System;

namespace QLQuanCaPhe.DTO
{
  
    public class ChiTietHoaDonDTO
    {
        public string MaHD { get; set; }
        public string MaMon { get; set; }
        public int SoLuong { get; set; }
        public decimal DonGia { get; set; }
        public string GhiChu { get; set; }

        public ChiTietHoaDonDTO()
        {
        }

        public ChiTietHoaDonDTO(string maHD, string maMon, int soLuong, decimal donGia, string ghiChu)
        {
            this.MaHD = maHD;
            this.MaMon = maMon;
            this.SoLuong = soLuong;
            this.DonGia = donGia;
            this.GhiChu = ghiChu;
        }
    }
}
