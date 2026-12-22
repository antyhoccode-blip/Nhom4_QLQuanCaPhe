using System;
using System.Data;
using System.Data.SqlClient;
using System.Diagnostics;
using QLQuanCaPhe.DAL;
using QLQuanCaPhe.DTO;

namespace QLQuanCaPhe.BLL
{
    public class NhatKyBLL
    {
        private NhatKyDAL dal = new NhatKyDAL();

        
        public static NhatKyDTO Tao(string hanhDong, string doiTuong, string moTa)
        {
            return new NhatKyDTO(PhienDangNhap.MaNV, hanhDong, doiTuong,
                moTa != null && moTa.Length > 500 ? moTa.Substring(0, 500) : moTa);
        }

        
        public void Ghi(string hanhDong, string doiTuong, string moTa)
        {
            try
            {
                dal.Them(Tao(hanhDong, doiTuong, moTa));
            }
            catch (SqlException ex)
            {
                Debug.WriteLine("Không ghi được nhật ký: " + ex.Message);
            }
        }

        public DataTable LayDanhSach(DateTime tuNgay, DateTime denNgay, string maNV, string hanhDong)
        {
            PhanQuyen.KiemTra(PhanQuyen.QUAN_TRI);
            if (tuNgay.Date > denNgay.Date)
                throw new BLLException("Ngày bắt đầu không được sau ngày kết thúc.");
            try
            {
                return dal.LayDanhSach(tuNgay, denNgay, maNV, hanhDong);
            }
            catch (SqlException ex)
            {
                throw XuLyLoi.TuSql(ex, "Không thể tải nhật ký.");
            }
        }

        public DataTable LayDanhSachHanhDong()
        {
            try
            {
                return dal.LayDanhSachHanhDong();
            }
            catch (SqlException ex)
            {
                throw XuLyLoi.TuSql(ex, "Không thể tải danh sách thao tác.");
            }
        }
    }
}
