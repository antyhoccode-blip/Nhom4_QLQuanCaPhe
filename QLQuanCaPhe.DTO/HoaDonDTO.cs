using System;

namespace QLQuanCaPhe.DTO
{
    
    public class HoaDonDTO
    {
        public string MaHD { get; set; }
        public DateTime NgayLap { get; set; }
        public string MaNV { get; set; }
        public string MaBan { get; set; }         
        public string MaKH { get; set; }           
        public string HinhThuc { get; set; }       
        public decimal GiamGia { get; set; }
        public decimal TongTien { get; set; }
        public string TrangThai { get; set; }      
        public DateTime? NgayThanhToan { get; set; }
        public string PhuongThucTT { get; set; }   
        public string LyDoHuy { get; set; }

        public string TenNV { get; set; }
        public string TenKH { get; set; }
        public string TenBan { get; set; }

        public HoaDonDTO()
        {
        }

        public HoaDonDTO(string maHD, DateTime ngayLap, string maNV, string maBan, string maKH, string hinhThuc,
                         decimal giamGia, decimal tongTien, string trangThai)
        {
            this.MaHD = maHD;
            this.NgayLap = ngayLap;
            this.MaNV = maNV;
            this.MaBan = maBan;
            this.MaKH = maKH;
            this.HinhThuc = hinhThuc;
            this.GiamGia = giamGia;
            this.TongTien = tongTien;
            this.TrangThai = trangThai;
        }
    }
}
