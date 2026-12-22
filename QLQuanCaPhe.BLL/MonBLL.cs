using System.Data;
using System.Data.SqlClient;
using QLQuanCaPhe.DAL;
using QLQuanCaPhe.DTO;

namespace QLQuanCaPhe.BLL
{
    public class MonBLL
    {
        private MonDAL dal = new MonDAL();
        private NhatKyBLL nhatKyBLL = new NhatKyBLL();

        public DataTable LayDanhSach(string tuKhoa, string maLoai, int trangThai)
        {
            try
            {
                return dal.LayDanhSach(tuKhoa ?? "", maLoai ?? "", trangThai);
            }
            catch (SqlException ex)
            {
                throw XuLyLoi.TuSql(ex, "Không thể tải thực đơn.");
            }
        }

        
        public DataTable LayMonDangBan(string tuKhoa, string maLoai)
        {
            return LayDanhSach(tuKhoa, maLoai, 1);
        }

        public MonDTO LayTheoMa(string maMon)
        {
            try
            {
                return dal.LayTheoMa(maMon);
            }
            catch (SqlException ex)
            {
                throw XuLyLoi.TuSql(ex, "Không thể tải thông tin món.");
            }
        }

        public string TaoMaMoi()
        {
            try
            {
                return MaTuDong.Tao("M", dal.LayMaLonNhat(), 3);
            }
            catch (SqlException ex)
            {
                throw XuLyLoi.TuSql(ex, "Không thể tạo mã món.");
            }
        }

       
        public static decimal DocDonGia(string chuoi)
        {
            decimal donGia;
            string s = (chuoi ?? "").Replace(".", "").Replace(",", "").Replace("đ", "").Trim();
            if (!decimal.TryParse(s, out donGia))
                throw new BLLException("Vui lòng nhập đơn giá hợp lệ.");
            return donGia;
        }

        private void KiemTraDuLieu(MonDTO mon)
        {
            if (KiemTra.Trong(mon.TenMon))
                throw new BLLException("Vui lòng nhập tên món.");
            mon.TenMon = mon.TenMon.Trim();
            if (mon.TenMon.Length > 100)
                throw new BLLException("Tên món tối đa 100 ký tự.");
            if (KiemTra.Trong(mon.MaLoai))
                throw new BLLException("Vui lòng chọn loại món.");
            if (KiemTra.Trong(mon.DVTinh))
                throw new BLLException("Vui lòng chọn đơn vị tính.");
            if (mon.DonGia < 1 || mon.DonGia > 1000000)
                throw new BLLException("Đơn giá phải từ 1 đến 1.000.000 đồng.");
            if (dal.TrungTen(mon.TenMon, mon.MaMon))
                throw new BLLException("Tên món đã tồn tại.");
        }

        public void Them(MonDTO mon)
        {
            PhanQuyen.KiemTra(PhanQuyen.DANH_MUC);
            try
            {
                if (KiemTra.Trong(mon.MaMon))
                    mon.MaMon = TaoMaMoi();
                KiemTraDuLieu(mon);
                dal.Them(mon);
            }
            catch (SqlException ex)
            {
                throw XuLyLoi.TuSql(ex, "Không thể lưu dữ liệu. Vui lòng thử lại.");
            }
            nhatKyBLL.Ghi("Thêm", "Mon", "Thêm " + mon.MaMon + " " + mon.TenMon + ", giá " + mon.DonGia.ToString("N0") + " đ");
        }

        public void Sua(MonDTO mon)
        {
            PhanQuyen.KiemTra(PhanQuyen.DANH_MUC);
            MonDTO cu;
            try
            {
                cu = dal.LayTheoMa(mon.MaMon);
                if (cu == null)
                    throw new BLLException("Không tìm thấy món cần sửa.");
                KiemTraDuLieu(mon);
                dal.Sua(mon);
            }
            catch (SqlException ex)
            {
                throw XuLyLoi.TuSql(ex, "Không thể lưu dữ liệu. Vui lòng thử lại.");
            }
            string moTa = "Sửa " + mon.MaMon + " " + mon.TenMon;
            if (cu.DonGia != mon.DonGia)
                moTa += ": đổi giá " + cu.DonGia.ToString("N0") + " → " + mon.DonGia.ToString("N0") + " đ";
            if (cu.TrangThai != mon.TrangThai)
                moTa += mon.TrangThai ? ", bán lại" : ", ngừng bán";
            nhatKyBLL.Ghi("Sửa", "Mon", moTa);
        }

       
        public void DoiTrangThai(string maMon, bool dangBan)
        {
            PhanQuyen.KiemTra(PhanQuyen.DANH_MUC);
            MonDTO mon;
            try
            {
                mon = dal.LayTheoMa(maMon);
                if (mon == null)
                    throw new BLLException("Vui lòng chọn một món trong danh sách.");
                dal.CapNhatTrangThai(maMon, dangBan);
            }
            catch (SqlException ex)
            {
                throw XuLyLoi.TuSql(ex, "Không thể lưu dữ liệu. Vui lòng thử lại.");
            }
            nhatKyBLL.Ghi("Sửa", "Mon", (dangBan ? "Bán lại " : "Ngừng bán ") + mon.MaMon + " " + mon.TenMon);
        }
    }
}
