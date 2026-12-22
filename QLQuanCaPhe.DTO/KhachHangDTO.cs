using System;

namespace QLQuanCaPhe.DTO
{
    
    public class KhachHangDTO
    {
        public string MaKH { get; set; }
        public string TenKH { get; set; }
        public string DienThoai { get; set; }
        public int DiemTichLuy { get; set; }
        public DateTime NgayDangKy { get; set; }

        public KhachHangDTO()
        {
        }

        public KhachHangDTO(string maKH, string tenKH, string dienThoai, int diemTichLuy, DateTime ngayDangKy)
        {
            this.MaKH = maKH;
            this.TenKH = tenKH;
            this.DienThoai = dienThoai;
            this.DiemTichLuy = diemTichLuy;
            this.NgayDangKy = ngayDangKy;
        }
    }
}
