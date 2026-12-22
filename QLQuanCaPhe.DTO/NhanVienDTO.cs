using System;

namespace QLQuanCaPhe.DTO
{
    
    public class NhanVienDTO
    {
        public string MaNV { get; set; }
        public string TenNV { get; set; }
        public string GioiTinh { get; set; }
        public DateTime NgaySinh { get; set; }
        public string DienThoai { get; set; }
        public string DiaChi { get; set; }
        public string ChucVu { get; set; }
        public DateTime NgayVaoLam { get; set; }
        public string TrangThai { get; set; }

        public NhanVienDTO()
        {
        }

        public NhanVienDTO(string maNV, string tenNV, string gioiTinh, DateTime ngaySinh, string dienThoai, string diaChi, string chucVu, DateTime ngayVaoLam, string trangThai)
        {
            this.MaNV = maNV;
            this.TenNV = tenNV;
            this.GioiTinh = gioiTinh;
            this.NgaySinh = ngaySinh;
            this.DienThoai = dienThoai;
            this.DiaChi = diaChi;
            this.ChucVu = chucVu;
            this.NgayVaoLam = ngayVaoLam;
            this.TrangThai = trangThai;
        }
    }
}
