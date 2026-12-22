using System;
using System.Data;
using System.Data.SqlClient;
using QLQuanCaPhe.DAL;
using QLQuanCaPhe.DTO;

namespace QLQuanCaPhe.BLL
{
    
    public class ThongKeBLL
    {
        private ThongKeDAL dal = new ThongKeDAL();

        public TongQuanDTO LayTongQuanHomNay(DateTime ngay)
        {
            PhanQuyen.KiemTra(PhanQuyen.BAN);
            TongQuanDTO kq = new TongQuanDTO();
            try
            {
                DataRow ban = dal.DemBan().Rows[0];
                kq.TongBan = (int)ban["TongBan"];
                kq.BanCoKhach = (int)ban["BanCoKhach"];

                
                if (PhanQuyen.CoQuyen(PhanQuyen.QUAN_TRI))
                {
                    kq.SoNhanVien = dal.DemNhanVien();
                    DataTable dt = dal.DoanhThuTheoNgay(ngay, ngay);
                    if (dt.Rows.Count > 0)
                    {
                        kq.SoHoaDon = (int)dt.Rows[0]["SoHoaDon"];
                        kq.DoanhThu = (decimal)dt.Rows[0]["DoanhThu"];
                    }
                }
                return kq;
            }
            catch (SqlException ex)
            {
                throw XuLyLoi.TuSql(ex, "Không thể tải dữ liệu tổng quan.");
            }
        }

        private void KiemTraKhoang(DateTime tuNgay, DateTime denNgay)
        {
            PhanQuyen.KiemTra(PhanQuyen.QUAN_TRI);
            if (tuNgay.Date > denNgay.Date)
                throw new BLLException("Ngày bắt đầu không được sau ngày kết thúc.");
        }

        public DataTable DoanhThu(DateTime tuNgay, DateTime denNgay, bool theoThang)
        {
            KiemTraKhoang(tuNgay, denNgay);
            try
            {
                return theoThang ? dal.DoanhThuTheoThang(tuNgay, denNgay) : dal.DoanhThuTheoNgay(tuNgay, denNgay);
            }
            catch (SqlException ex)
            {
                throw XuLyLoi.TuSql(ex, "Không thể tải số liệu doanh thu.");
            }
        }

        public DataTable MonBanChay(DateTime tuNgay, DateTime denNgay)
        {
            KiemTraKhoang(tuNgay, denNgay);
            try
            {
                return dal.MonBanChay(tuNgay, denNgay);
            }
            catch (SqlException ex)
            {
                throw XuLyLoi.TuSql(ex, "Không thể tải số liệu món bán chạy.");
            }
        }

        public DataTable DoanhThuNhanVien(DateTime tuNgay, DateTime denNgay)
        {
            KiemTraKhoang(tuNgay, denNgay);
            try
            {
                return dal.DoanhThuTheoNhanVien(tuNgay, denNgay);
            }
            catch (SqlException ex)
            {
                throw XuLyLoi.TuSql(ex, "Không thể tải doanh thu theo nhân viên.");
            }
        }

        
        public TongQuanDTO TongQuan(DateTime tuNgay, DateTime denNgay)
        {
            KiemTraKhoang(tuNgay, denNgay);
            TongQuanDTO tq = new TongQuanDTO();
            int soNgay = (denNgay.Date - tuNgay.Date).Days + 1;
            try
            {
                foreach (DataRow r in dal.DoanhThuTheoNgay(tuNgay, denNgay).Rows)
                {
                    tq.DoanhThu += (decimal)r["DoanhThu"];
                    tq.SoHoaDon += (int)r["SoHoaDon"];
                }
                foreach (DataRow r in dal.DoanhThuTheoNgay(tuNgay.AddDays(-soNgay), tuNgay.AddDays(-1)).Rows)
                {
                    tq.DoanhThuKyTruoc += (decimal)r["DoanhThu"];
                    tq.SoHoaDonKyTruoc += (int)r["SoHoaDon"];
                }
                DataTable mon = dal.MonBanChay(tuNgay, denNgay);
                if (mon.Rows.Count > 0)
                {
                    tq.MonBanChay = mon.Rows[0]["TenMon"].ToString();
                    tq.SoLuongMonBanChay = (int)mon.Rows[0]["SoLuongBan"];
                    tq.DVTMonBanChay = mon.Rows[0]["DVTinh"].ToString();
                }
            }
            catch (SqlException ex)
            {
                throw XuLyLoi.TuSql(ex, "Không thể tải số liệu thống kê.");
            }
            tq.TrungBinh = tq.SoHoaDon == 0 ? 0 : Math.Round(tq.DoanhThu / tq.SoHoaDon);
            tq.TrungBinhKyTruoc = tq.SoHoaDonKyTruoc == 0 ? 0 : Math.Round(tq.DoanhThuKyTruoc / tq.SoHoaDonKyTruoc);
            return tq;
        }
    }
}
