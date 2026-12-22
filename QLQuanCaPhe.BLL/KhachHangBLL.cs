using System.Data;
using System.Data.SqlClient;
using QLQuanCaPhe.DAL;
using QLQuanCaPhe.DTO;

namespace QLQuanCaPhe.BLL
{
    public class KhachHangBLL
    {
        private KhachHangDAL dal = new KhachHangDAL();
        private NhatKyBLL nhatKyBLL = new NhatKyBLL();

        public KhachHangDTO LayTheoMa(string maKH)
        {
            PhanQuyen.KiemTra(PhanQuyen.THANH_TOAN);
            return dal.LayTheoMa(maKH);
        }

        public DataTable LayDanhSach(string tuKhoa, int sapXep)
        {
            try
            {
                return dal.LayDanhSach((tuKhoa ?? "").Trim(), sapXep);
            }
            catch (SqlException ex)
            {
                throw XuLyLoi.TuSql(ex, "Không thể tải danh sách khách hàng.");
            }
        }

        public DataTable LayHoaDonGanDay(string maKH)
        {
            try
            {
                return dal.LayHoaDonGanDay(maKH);
            }
            catch (SqlException ex)
            {
                throw XuLyLoi.TuSql(ex, "Không thể tải hóa đơn của khách.");
            }
        }

        
        public KhachHangDTO TraCuu(string dienThoai)
        {
            if (KiemTra.Trong(dienThoai))
                throw new BLLException("Vui lòng nhập số điện thoại của khách.");
            if (!KiemTra.LaSoDienThoai(dienThoai.Trim()))
                throw new BLLException("Số điện thoại phải gồm 10 chữ số và bắt đầu bằng số 0.");
            try
            {
                return dal.LayTheoDienThoai(dienThoai.Trim());
            }
            catch (SqlException ex)
            {
                throw XuLyLoi.TuSql(ex, "Không thể tra cứu khách hàng.");
            }
        }

        public string TaoMaMoi()
        {
            try
            {
                return MaTuDong.Tao("KH", dal.LayMaLonNhat(), 3);
            }
            catch (SqlException ex)
            {
                throw XuLyLoi.TuSql(ex, "Không thể tạo mã khách hàng.");
            }
        }

        private void KiemTraDuLieu(KhachHangDTO kh)
        {
            if (KiemTra.Trong(kh.TenKH) || KiemTra.Trong(kh.DienThoai))
                throw new BLLException("Vui lòng nhập đầy đủ họ tên và số điện thoại.");
            kh.TenKH = kh.TenKH.Trim();
            kh.DienThoai = kh.DienThoai.Trim();
            if (kh.TenKH.Length > 50)
                throw new BLLException("Họ tên tối đa 50 ký tự.");
            if (!KiemTra.LaSoDienThoai(kh.DienThoai))
                throw new BLLException("Số điện thoại phải gồm 10 chữ số và bắt đầu bằng số 0.");
            if (dal.TrungDienThoai(kh.DienThoai, kh.MaKH))
                throw new BLLException("Số điện thoại đã được đăng ký thành viên.");
        }

        public void Them(KhachHangDTO kh)
        {
            PhanQuyen.KiemTra(PhanQuyen.KHACH_HANG);
            try
            {
                kh.MaKH = TaoMaMoi();
                KiemTraDuLieu(kh);
                dal.Them(kh);
            }
            catch (SqlException ex)
            {
                throw XuLyLoi.TuSql(ex, "Không thể lưu dữ liệu. Vui lòng thử lại.");
            }
            nhatKyBLL.Ghi("Thêm", "KhachHang", "Đăng ký thành viên " + kh.MaKH + " " + kh.TenKH);
        }

        public void Sua(KhachHangDTO kh)
        {
            PhanQuyen.KiemTra(PhanQuyen.KHACH_HANG);
            if (KiemTra.Trong(kh.MaKH))
                throw new BLLException("Vui lòng chọn một khách hàng trong danh sách.");
            try
            {
                KiemTraDuLieu(kh);
                dal.Sua(kh);
            }
            catch (SqlException ex)
            {
                throw XuLyLoi.TuSql(ex, "Không thể lưu dữ liệu. Vui lòng thử lại.");
            }
            nhatKyBLL.Ghi("Sửa", "KhachHang", "Sửa thông tin " + kh.MaKH + " " + kh.TenKH);
        }

       
        public void Xoa(string maKH)
        {
            PhanQuyen.KiemTra(PhanQuyen.KHACH_HANG);
            if (KiemTra.Trong(maKH))
                throw new BLLException("Vui lòng chọn một khách hàng trong danh sách.");
            try
            {
                if (dal.DemHoaDon(maKH) > 0)
                    throw new BLLException("Không thể xóa khách hàng đã có hóa đơn.");
                dal.Xoa(maKH);
            }
            catch (SqlException ex)
            {
                throw XuLyLoi.TuSql(ex, "Không thể xóa khách hàng. Vui lòng thử lại.");
            }
            nhatKyBLL.Ghi("Xóa", "KhachHang", "Xóa khách hàng " + maKH);
        }
    }
}
