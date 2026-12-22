using System.Data;
using System.Data.SqlClient;
using QLQuanCaPhe.DAL;
using QLQuanCaPhe.DTO;

namespace QLQuanCaPhe.BLL
{
    public class LoaiMonBLL
    {
        private LoaiMonDAL dal = new LoaiMonDAL();
        private NhatKyBLL nhatKyBLL = new NhatKyBLL();

        public static readonly string[] DanhSachNhom = { "Đồ uống", "Bánh" };

        public DataTable LayDanhSach(string tuKhoa)
        {
            return LayDanhSach(tuKhoa, "");
        }

        public DataTable LayDanhSach(string tuKhoa, string nhomLoai)
        {
            try
            {
                return dal.LayDanhSach((tuKhoa ?? "").Trim(), nhomLoai ?? "");
            }
            catch (SqlException ex)
            {
                throw XuLyLoi.TuSql(ex, "Không thể tải danh sách loại món.");
            }
        }

        public string TaoMaMoi()
        {
            try
            {
                return MaTuDong.Tao("LM", dal.LayMaLonNhat(), 2);
            }
            catch (SqlException ex)
            {
                throw XuLyLoi.TuSql(ex, "Không thể tạo mã loại món.");
            }
        }

        private void KiemTraDuLieu(LoaiMonDTO loai)
        {
            if (KiemTra.Trong(loai.TenLoai))
                throw new BLLException("Vui lòng nhập tên loại món.");
            if (loai.TenLoai.Trim().Length > 50)
                throw new BLLException("Tên loại món tối đa 50 ký tự.");
            if (KiemTra.Trong(loai.NhomLoai))
                throw new BLLException("Vui lòng chọn nhóm loại món.");
            loai.TenLoai = loai.TenLoai.Trim();
            if (dal.TrungTen(loai.TenLoai, loai.MaLoai))
                throw new BLLException("Tên loại món đã tồn tại.");
        }

        public void Them(LoaiMonDTO loai)
        {
            PhanQuyen.KiemTra(PhanQuyen.DANH_MUC);
            try
            {
                loai.MaLoai = TaoMaMoi();
                KiemTraDuLieu(loai);
                dal.Them(loai);
            }
            catch (SqlException ex)
            {
                throw XuLyLoi.TuSql(ex, "Không thể lưu dữ liệu. Vui lòng thử lại.");
            }
            nhatKyBLL.Ghi("Thêm", "LoaiMon", "Thêm " + loai.MaLoai + " " + loai.TenLoai);
        }

        public void Sua(LoaiMonDTO loai)
        {
            PhanQuyen.KiemTra(PhanQuyen.DANH_MUC);
            if (KiemTra.Trong(loai.MaLoai))
                throw new BLLException("Vui lòng chọn một loại món trong danh sách.");
            try
            {
                KiemTraDuLieu(loai);
                dal.Sua(loai);
            }
            catch (SqlException ex)
            {
                throw XuLyLoi.TuSql(ex, "Không thể lưu dữ liệu. Vui lòng thử lại.");
            }
            nhatKyBLL.Ghi("Sửa", "LoaiMon", "Sửa " + loai.MaLoai + " " + loai.TenLoai + " (" + loai.NhomLoai + ")");
        }

        public void Xoa(string maLoai, string tenLoai)
        {
            PhanQuyen.KiemTra(PhanQuyen.DANH_MUC);
            if (KiemTra.Trong(maLoai))
                throw new BLLException("Vui lòng chọn một loại món trong danh sách.");
            try
            {
                int soMon = dal.DemMon(maLoai);
                if (soMon > 0)
                    throw new BLLException("Loại \"" + tenLoai + "\" đang có " + soMon + " món trong thực đơn nên không xóa được.\n" +
                                           "Hãy chuyển các món này sang loại khác trước.");
                if (dal.Xoa(maLoai) == 0)
                    throw new BLLException("Loại món không còn tồn tại. Vui lòng tải lại danh sách.");
            }
            catch (SqlException ex)
            {
                // 547: vi phạm khóa ngoại (có máy khác vừa thêm món vào loại này)
                if (ex.Number == 547)
                    throw new BLLException("Loại món đang được dùng trong thực đơn nên không xóa được.", ex);
                throw XuLyLoi.TuSql(ex, "Không thể xóa loại món. Vui lòng thử lại.");
            }
            nhatKyBLL.Ghi("Xóa", "LoaiMon", "Xóa " + maLoai + " " + tenLoai);
        }
    }
}
