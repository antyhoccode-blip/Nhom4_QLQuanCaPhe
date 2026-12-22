using System;

namespace QLQuanCaPhe.DTO
{
   
    public class MonDTO
    {
        public string MaMon { get; set; }
        public string TenMon { get; set; }
        public string DVTinh { get; set; }
        public decimal DonGia { get; set; }
        public string MaLoai { get; set; }
        public string HinhAnh { get; set; }
        public bool TrangThai { get; set; }

        public MonDTO()
        {
        }

        public MonDTO(string maMon, string tenMon, string dVTinh, decimal donGia, string maLoai, string hinhAnh, bool trangThai)
        {
            this.MaMon = maMon;
            this.TenMon = tenMon;
            this.DVTinh = dVTinh;
            this.DonGia = donGia;
            this.MaLoai = maLoai;
            this.HinhAnh = hinhAnh;
            this.TrangThai = trangThai;
        }
    }
}
