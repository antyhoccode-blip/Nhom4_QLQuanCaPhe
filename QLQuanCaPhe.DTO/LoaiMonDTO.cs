using System;

namespace QLQuanCaPhe.DTO
{
    public class LoaiMonDTO
    {
        public string MaLoai { get; set; }
        public string TenLoai { get; set; }
        public string NhomLoai { get; set; }

        public LoaiMonDTO()
        {
        }

        public LoaiMonDTO(string maLoai, string tenLoai, string nhomLoai)
        {
            this.MaLoai = maLoai;
            this.TenLoai = tenLoai;
            this.NhomLoai = nhomLoai;
        }
    }
}
