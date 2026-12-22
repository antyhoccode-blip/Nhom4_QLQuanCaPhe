using System;
using System.Data;
using System.Data.SqlClient;
using QLQuanCaPhe.DAL;
using QLQuanCaPhe.DTO;

namespace QLQuanCaPhe.BLL
{
    public class BanBLL
    {
        private BanDAL dal = new BanDAL();
        private NhatKyBLL nhatKyBLL = new NhatKyBLL();

        public DataTable LayDanhSach(string tuKhoa, string khuVuc, string trangThai, bool anBanNgung)
        {
            try
            {
                return dal.LayDanhSach(tuKhoa ?? "", khuVuc, trangThai, anBanNgung);
            }
            catch (SqlException ex)
            {
                throw XuLyLoi.TuSql(ex, "Không thể tải danh sách bàn.");
            }
        }

        public BanDTO LayTheoMa(string maBan)
        {
            try
            {
                return dal.LayTheoMa(maBan);
            }
            catch (SqlException ex)
            {
                throw XuLyLoi.TuSql(ex, "Không thể tải thông tin bàn.");
            }
        }

        public string TaoMaMoi()
        {
            try
            {
                return MaTuDong.Tao("B", dal.LayMaLonNhat(), 2);
            }
            catch (SqlException ex)
            {
                throw XuLyLoi.TuSql(ex, "Không thể tạo mã bàn.");
            }
        }

        private void KiemTraDuLieu(BanDTO ban)
        {
            if (KiemTra.Trong(ban.TenBan) || KiemTra.Trong(ban.KhuVuc))
                throw new BLLException("Vui lòng nhập tên bàn và chọn khu vực.");
            ban.TenBan = ban.TenBan.Trim();
            if (ban.SoGhe < 1 || ban.SoGhe > 20)
                throw new BLLException("Số ghế phải là số nguyên lớn hơn 0 (tối đa 20).");
            if (dal.TrungTen(ban.TenBan, ban.MaBan))
                throw new BLLException("Tên bàn đã tồn tại.");
        }

        public void Them(BanDTO ban)
        {
            PhanQuyen.KiemTra(PhanQuyen.BAN);
            try
            {
                ban.MaBan = TaoMaMoi();
                KiemTraDuLieu(ban);
                dal.Them(ban);
            }
            catch (SqlException ex)
            {
                throw XuLyLoi.TuSql(ex, "Không thể lưu dữ liệu. Vui lòng thử lại.");
            }
            nhatKyBLL.Ghi("Thêm", "Ban", "Thêm " + ban.MaBan + " " + ban.TenBan + " (" + ban.KhuVuc + ", " + ban.SoGhe + " ghế)");
        }

        public void Sua(BanDTO ban)
        {
            PhanQuyen.KiemTra(PhanQuyen.BAN);
            if (KiemTra.Trong(ban.MaBan))
                throw new BLLException("Vui lòng chọn một bàn trong danh sách.");
            try
            {
                KiemTraDuLieu(ban);
                if (dal.Sua(ban) == 0) throw new BLLException("Số ghế phải đủ cho lượt đặt.");
            }
            catch (SqlException ex)
            {
                throw XuLyLoi.TuSql(ex, "Không thể lưu dữ liệu. Vui lòng thử lại.");
            }
            nhatKyBLL.Ghi("Sửa", "Ban", "Sửa " + ban.MaBan + " " + ban.TenBan + " (" + ban.KhuVuc + ", " + ban.SoGhe + " ghế)");
        }

        private BanDTO LayBanDaChon(string maBan)
        {
            if (KiemTra.Trong(maBan))
                throw new BLLException("Vui lòng chọn một bàn trong danh sách.");
            BanDTO ban = dal.LayTheoMa(maBan);
            if (ban == null)
                throw new BLLException("Vui lòng chọn một bàn trong danh sách.");
            return ban;
        }

        
        public void DatTruoc(string maBan, string tenKhach, string sdt, int soKhach, DateTime gioHen)
        {
            PhanQuyen.KiemTra(PhanQuyen.BAN);
            if (KiemTra.Trong(tenKhach))
                throw new BLLException("Vui lòng nhập tên khách.");
            if (!KiemTra.LaSoDienThoai(sdt))
                throw new BLLException("Số điện thoại phải có 10 chữ số và bắt đầu bằng 0.");
            if (gioHen < DateTime.Now)
                throw new BLLException("Giờ hẹn đã qua.");
            BanDTO ban;
            try
            {
                ban = LayBanDaChon(maBan);
                if (soKhach < 1 || soKhach > ban.SoGhe)
                    throw new BLLException("Số khách phải từ 1 đến " + ban.SoGhe + " (số ghế của bàn).");
                if (ban.TrangThai != "Trống")
                    throw new BLLException("Chỉ có thể đặt trước bàn đang trống.");
                if (dal.DatTruoc(maBan) != 1)
                    throw new BLLException("Bàn vừa thay đổi trạng thái. Vui lòng làm mới.");
            }
            catch (SqlException ex)
            {
                throw XuLyLoi.TuSql(ex, "Không thể lưu dữ liệu. Vui lòng thử lại.");
            }
            nhatKyBLL.Ghi("Sửa", "Ban", ban.TenBan + " đặt trước cho " + tenKhach.Trim() + " - " + sdt +
                " - " + soKhach + " khách - hẹn " + gioHen.ToString("HH:mm dd/MM/yyyy"));
        }

        public void HuyDat(string maBan)
        {
            PhanQuyen.KiemTra(PhanQuyen.BAN);
            BanDTO ban;
            try
            {
                ban = LayBanDaChon(maBan);
                if (ban.TrangThai != "Đã đặt")
                    throw new BLLException("Bàn này chưa được đặt trước.");
                if (dal.HuyDat(maBan) != 1)
                    throw new BLLException("Bàn vừa thay đổi trạng thái. Vui lòng làm mới.");
            }
            catch (SqlException ex)
            {
                throw XuLyLoi.TuSql(ex, "Không thể lưu dữ liệu. Vui lòng thử lại.");
            }
            nhatKyBLL.Ghi("Sửa", "Ban", ban.TenBan + " hủy đặt, trả về Trống");
        }

      
        public bool DoiNgungSuDung(string maBan)
        {
            PhanQuyen.KiemTra(PhanQuyen.BAN);
            BanDTO ban;
            bool ngungMoi;
            try
            {
                ban = LayBanDaChon(maBan);
                ngungMoi = !ban.NgungSuDung;
                if (ngungMoi && ban.TrangThai == "Có khách")
                    throw new BLLException("Không thể ngừng sử dụng bàn đang có khách.");
                if (dal.CapNhatNgungSuDung(maBan, ngungMoi) != 1)
                    throw new BLLException("Chỉ ngừng sử dụng bàn trống. Hãy kiểm tra lượt đặt và hóa đơn.");
            }
            catch (SqlException ex)
            {
                throw XuLyLoi.TuSql(ex, "Không thể lưu dữ liệu. Vui lòng thử lại.");
            }
            nhatKyBLL.Ghi("Sửa", "Ban", ban.TenBan + (ngungMoi ? " chuyển sang Ngừng sử dụng" : " được sử dụng lại"));
            return ngungMoi;
        }
    }
}
