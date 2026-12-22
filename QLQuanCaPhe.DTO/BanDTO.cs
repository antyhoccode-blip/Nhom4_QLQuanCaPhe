using System;

namespace QLQuanCaPhe.DTO
{
   
    public class BanDTO
    {
        public string MaBan { get; set; }
        public string TenBan { get; set; }
        public string KhuVuc { get; set; }
        public int SoGhe { get; set; }
        public string TrangThai { get; set; }
        public bool NgungSuDung { get; set; }

        public BanDTO()
        {
        }

        public BanDTO(string maBan, string tenBan, string khuVuc, int soGhe, string trangThai, bool ngungSuDung)
        {
            this.MaBan = maBan;
            this.TenBan = tenBan;
            this.KhuVuc = khuVuc;
            this.SoGhe = soGhe;
            this.TrangThai = trangThai;
            this.NgungSuDung = ngungSuDung;
        }
    }
}
