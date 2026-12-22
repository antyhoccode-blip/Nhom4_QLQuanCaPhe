using System;

namespace QLQuanCaPhe.DTO
{
    
    public class NhatKyDTO
    {
        public int MaNK { get; set; }
        public DateTime ThoiGian { get; set; }
        public string MaNV { get; set; }
        public string HanhDong { get; set; }
        public string DoiTuong { get; set; }
        public string MoTa { get; set; }

        public NhatKyDTO()
        {
        }

        public NhatKyDTO(string maNV, string hanhDong, string doiTuong, string moTa)
        {
            this.MaNV = maNV;
            this.HanhDong = hanhDong;
            this.DoiTuong = doiTuong;
            this.MoTa = moTa;
        }
    }
}
