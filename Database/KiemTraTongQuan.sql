-- Mở trong SSMS, chỉ đọc số liệu. Có thể đổi @Ngay sang ngày muốn kiểm tra.
DECLARE @Ngay date = CAST(GETDATE() AS date);
SELECT @Ngay AS Ngay,
       COUNT(CASE WHEN TrangThai = N'Có khách' THEN 1 END) AS BanCoKhach,
       COUNT(*) AS TongBan
FROM QLQuanCaPhe.dbo.Ban WHERE NgungSuDung = 0;

SELECT COUNT(*) AS NhanVienDangLam FROM QLQuanCaPhe.dbo.NhanVien
WHERE TrangThai = N'Đang làm';

SELECT ISNULL(SUM(SoHoaDon), 0) AS HoaDonHomNay, ISNULL(SUM(DoanhThu), 0) AS DoanhThu
FROM QLQuanCaPhe.dbo.fn_DoanhThuTheoNgay(@Ngay, @Ngay);
