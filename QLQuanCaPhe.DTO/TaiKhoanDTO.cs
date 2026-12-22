using System;

namespace QLQuanCaPhe.DTO
{

    public class TaiKhoanDTO
    {
        public string TenDangNhap { get; set; }
        public string MatKhauHash { get; set; }
        public string Salt { get; set; }
        public string MaNV { get; set; }
        public bool TrangThai { get; set; }

        public TaiKhoanDTO()
        {
        }

        public TaiKhoanDTO(string tenDangNhap, string matKhauHash, string salt, string maNV, bool trangThai)
        {
            this.TenDangNhap = tenDangNhap;
            this.MatKhauHash = matKhauHash;
            this.Salt = salt;
            this.MaNV = maNV;
            this.TrangThai = trangThai;
        }
    }
}
