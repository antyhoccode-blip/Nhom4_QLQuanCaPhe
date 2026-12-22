/* =====================================================================
   QLQuanCaPhe – CSDL bản 2 cho dự án cuối kỳ (SQL Server)
   - 9 bảng: LoaiMon, Mon, Ban, NhanVien, KhachHang, HoaDon, ChiTietHoaDon, TaiKhoan, NhatKy
   - Dữ liệu mẫu: 2080 hóa đơn, 3977 dòng chi tiết từ 01/10/2026 đến 14/12/2026
   - 3 hàm thống kê: fn_DoanhThuTheoNgay, fn_MonBanChay, fn_DoanhThuTheoNhanVien


   CẢNH BÁO: script XÓA và TẠO LẠI 9 bảng trên (mọi dữ liệu đang có trong các bảng này sẽ mất).


   Tài khoản demo (mật khẩu đều là 123456):
     quanly (Quản lý) · nhanvien1, nhanvien2, nhanvien3, nhanvien4 (Nhân viên)
     nhanvien5 (NV008 đã nghỉ việc, tài khoản bị khóa)
   Phân quyền chỉ có 2 vai trò: Quản lý và Nhân viên (cột NhanVien.ChucVu).

   Quy trình hóa đơn tại chỗ:
     - Khách quét QR tại bàn gọi món -> HoaDon 'Chờ xác nhận' (chưa có MaNV)
     - Nhân viên xác nhận -> 'Chưa thanh toán' (ghi MaNV người xác nhận), bàn 'Có khách'
       (nhân viên tự tạo hóa đơn tại chỗ thì vào thẳng 'Chưa thanh toán')
     - Nhân viên thanh toán -> 'Đã thanh toán', in hóa đơn, bàn về 'Trống'
     - Nhân viên từ chối đơn -> 'Đã hủy' kèm LyDoHuy
   Cách băm: MatKhauHash = SHA-256 của chuỗi (Salt + MatKhau), mã hóa UTF-8, ghi dạng hex IN HOA.
   C# tương ứng (.NET 8):
     string hash = Convert.ToHexString(SHA256.HashData(Encoding.UTF8.GetBytes(salt + matKhau)));


   Quy ước dữ liệu:
     - HoaDon.TongTien = tổng (SoLuong * DonGia) của chi tiết − GiamGia (GiamGia tính bằng đồng)
     - Điểm tích lũy: 10.000 đ trên hóa đơn đã thanh toán = 1 điểm
     - ChiTietHoaDon.DonGia là giá lúc bán (lưu lại để sau này đổi giá món không làm sai hóa đơn cũ)
     - Mã hóa đơn dạng HD + 6 chữ số (HD000001); lớp MaTuDong cần đệm đủ 6 số cho hóa đơn
   ===================================================================== */


IF DB_ID(N'QLQuanCaPhe') IS NULL
    CREATE DATABASE QLQuanCaPhe COLLATE Vietnamese_CI_AS;
GO
USE QLQuanCaPhe;
GO
SET NOCOUNT ON;
GO


/* ---------- Xóa đối tượng cũ (theo thứ tự khóa ngoại) ---------- */
DROP FUNCTION IF EXISTS dbo.fn_DoanhThuTheoNgay, dbo.fn_MonBanChay, dbo.fn_DoanhThuTheoNhanVien;
DROP TABLE IF EXISTS dbo.ChiTietHoaDon, dbo.NhatKy, dbo.TaiKhoan, dbo.HoaDon,
                     dbo.KhachHang, dbo.Ban, dbo.Mon, dbo.LoaiMon, dbo.NhanVien;
GO


/* ---------- Tạo bảng ---------- */
CREATE TABLE dbo.LoaiMon (
    MaLoai   varchar(10)   NOT NULL CONSTRAINT PK_LoaiMon PRIMARY KEY,
    TenLoai  nvarchar(50)  NOT NULL CONSTRAINT UQ_LoaiMon_TenLoai UNIQUE,
    NhomLoai nvarchar(20)  NOT NULL CONSTRAINT CK_LoaiMon_NhomLoai CHECK (NhomLoai IN (N'Đồ uống', N'Bánh'))
);


CREATE TABLE dbo.Mon (
    MaMon     varchar(10)   NOT NULL CONSTRAINT PK_Mon PRIMARY KEY,
    TenMon    nvarchar(100) NOT NULL CONSTRAINT UQ_Mon_TenMon UNIQUE,            -- mới: không trùng tên món
    DVTinh    nvarchar(10)  NOT NULL CONSTRAINT CK_Mon_DVTinh CHECK (DVTinh IN (N'ly', N'cái', N'phần')),
    DonGia    decimal(12,0) NOT NULL CONSTRAINT CK_Mon_DonGia CHECK (DonGia BETWEEN 1 AND 1000000),
    MaLoai    varchar(10)   NOT NULL CONSTRAINT FK_Mon_LoaiMon REFERENCES dbo.LoaiMon(MaLoai),
    HinhAnh   nvarchar(255) NULL,
    TrangThai bit           NOT NULL CONSTRAINT DF_Mon_TrangThai DEFAULT 1        -- 1: đang bán, 0: ngừng bán
);


CREATE TABLE dbo.Ban (
    MaBan       varchar(10)  NOT NULL CONSTRAINT PK_Ban PRIMARY KEY,
    TenBan      nvarchar(50) NOT NULL CONSTRAINT UQ_Ban_TenBan UNIQUE,
    KhuVuc      nvarchar(30) NOT NULL CONSTRAINT CK_Ban_KhuVuc CHECK (KhuVuc IN (N'Trong nhà', N'Ngoài trời')),
    SoGhe       int          NOT NULL CONSTRAINT CK_Ban_SoGhe CHECK (SoGhe BETWEEN 1 AND 20),
    TrangThai   nvarchar(20) NOT NULL CONSTRAINT DF_Ban_TrangThai DEFAULT N'Trống'
                CONSTRAINT CK_Ban_TrangThai CHECK (TrangThai IN (N'Trống', N'Có khách', N'Đã đặt')),
    NgungSuDung bit          NOT NULL CONSTRAINT DF_Ban_NgungSuDung DEFAULT 0     -- mới: 1 = bàn hỏng / ngừng dùng
);


CREATE TABLE dbo.NhanVien (
    MaNV       varchar(10)  NOT NULL CONSTRAINT PK_NhanVien PRIMARY KEY,
    TenNV      nvarchar(50) NOT NULL,
    GioiTinh   nvarchar(3)  NOT NULL CONSTRAINT CK_NhanVien_GioiTinh CHECK (GioiTinh IN (N'Nam', N'Nữ')),
    NgaySinh   date         NOT NULL,
    DienThoai  varchar(10)  NOT NULL CONSTRAINT UQ_NhanVien_DienThoai UNIQUE
               CONSTRAINT CK_NhanVien_DienThoai CHECK (DienThoai LIKE '0[0-9][0-9][0-9][0-9][0-9][0-9][0-9][0-9][0-9]'),
    DiaChi     nvarchar(200) NULL,
    ChucVu     nvarchar(20) NOT NULL CONSTRAINT CK_NhanVien_ChucVu CHECK (ChucVu IN (N'Quản lý', N'Nhân viên')),
    NgayVaoLam date         NOT NULL,
    TrangThai  nvarchar(20) NOT NULL CONSTRAINT DF_NhanVien_TrangThai DEFAULT N'Đang làm'   -- mới
               CONSTRAINT CK_NhanVien_TrangThai CHECK (TrangThai IN (N'Đang làm', N'Nghỉ việc'))
);


CREATE TABLE dbo.KhachHang (
    MaKH        varchar(10)  NOT NULL CONSTRAINT PK_KhachHang PRIMARY KEY,
    TenKH       nvarchar(50) NOT NULL,
    DienThoai   varchar(10)  NOT NULL CONSTRAINT UQ_KhachHang_DienThoai UNIQUE
                CONSTRAINT CK_KhachHang_DienThoai CHECK (DienThoai LIKE '0[0-9][0-9][0-9][0-9][0-9][0-9][0-9][0-9][0-9]'),
    DiemTichLuy int          NOT NULL CONSTRAINT DF_KhachHang_Diem DEFAULT 0 CONSTRAINT CK_KhachHang_Diem CHECK (DiemTichLuy >= 0),
    NgayDangKy  date         NOT NULL CONSTRAINT DF_KhachHang_NgayDangKy DEFAULT CAST(GETDATE() AS date)   -- mới
);


CREATE TABLE dbo.HoaDon (
    MaHD          varchar(10)   NOT NULL CONSTRAINT PK_HoaDon PRIMARY KEY,
    NgayLap       datetime      NOT NULL CONSTRAINT DF_HoaDon_NgayLap DEFAULT GETDATE(),
    MaNV          varchar(10)   NULL     CONSTRAINT FK_HoaDon_NhanVien REFERENCES dbo.NhanVien(MaNV),
    MaBan         varchar(10)   NULL     CONSTRAINT FK_HoaDon_Ban REFERENCES dbo.Ban(MaBan),
    MaKH          varchar(10)   NULL     CONSTRAINT FK_HoaDon_KhachHang REFERENCES dbo.KhachHang(MaKH),
    HinhThuc      nvarchar(10)  NOT NULL CONSTRAINT CK_HoaDon_HinhThuc CHECK (HinhThuc IN (N'Tại chỗ', N'Mang đi')),
    GiamGia       decimal(12,0) NOT NULL CONSTRAINT DF_HoaDon_GiamGia DEFAULT 0 CONSTRAINT CK_HoaDon_GiamGia CHECK (GiamGia >= 0),
    TongTien      decimal(12,0) NOT NULL CONSTRAINT DF_HoaDon_TongTien DEFAULT 0 CONSTRAINT CK_HoaDon_TongTien CHECK (TongTien >= 0),
    TrangThai     nvarchar(20)  NOT NULL CONSTRAINT DF_HoaDon_TrangThai DEFAULT N'Chưa thanh toán'
                  CONSTRAINT CK_HoaDon_TrangThai CHECK (TrangThai IN (N'Chờ xác nhận', N'Chưa thanh toán', N'Đã thanh toán', N'Đã hủy')),
    NgayThanhToan datetime      NULL,                                                       -- mới
    PhuongThucTT  nvarchar(20)  NULL CONSTRAINT CK_HoaDon_PhuongThucTT CHECK (PhuongThucTT IN (N'Tiền mặt', N'Chuyển khoản')),  -- mới
    LyDoHuy       nvarchar(200) NULL,                                                       -- mới
    CONSTRAINT CK_HoaDon_Ban_HinhThuc CHECK ((HinhThuc = N'Tại chỗ' AND MaBan IS NOT NULL) OR (HinhThuc = N'Mang đi' AND MaBan IS NULL)),
    CONSTRAINT CK_HoaDon_ThanhToan CHECK (TrangThai <> N'Đã thanh toán' OR (NgayThanhToan IS NOT NULL AND PhuongThucTT IS NOT NULL)),
    CONSTRAINT CK_HoaDon_Huy CHECK (TrangThai <> N'Đã hủy' OR LyDoHuy IS NOT NULL),
    CONSTRAINT CK_HoaDon_NhanVien CHECK (TrangThai = N'Chờ xác nhận' OR MaNV IS NOT NULL)   -- chỉ đơn chờ xác nhận mới chưa có NV
);
CREATE INDEX IX_HoaDon_NgayThanhToan ON dbo.HoaDon(NgayThanhToan) INCLUDE (TrangThai, TongTien, MaNV);
CREATE INDEX IX_HoaDon_NgayLap ON dbo.HoaDon(NgayLap);


CREATE TABLE dbo.ChiTietHoaDon (
    MaHD    varchar(10)   NOT NULL CONSTRAINT FK_CTHD_HoaDon REFERENCES dbo.HoaDon(MaHD),
    MaMon   varchar(10)   NOT NULL CONSTRAINT FK_CTHD_Mon REFERENCES dbo.Mon(MaMon),
    SoLuong int           NOT NULL CONSTRAINT CK_CTHD_SoLuong CHECK (SoLuong > 0),
    DonGia  decimal(12,0) NOT NULL CONSTRAINT CK_CTHD_DonGia CHECK (DonGia > 0),   -- giá lúc bán
    GhiChu  nvarchar(100) NULL,
    CONSTRAINT PK_ChiTietHoaDon PRIMARY KEY (MaHD, MaMon)
);


CREATE TABLE dbo.TaiKhoan (                                                    -- mới
    TenDangNhap varchar(30) NOT NULL CONSTRAINT PK_TaiKhoan PRIMARY KEY,
    MatKhauHash char(64)    NOT NULL,
    Salt        char(32)    NOT NULL,
    MaNV        varchar(10) NOT NULL CONSTRAINT UQ_TaiKhoan_MaNV UNIQUE
                CONSTRAINT FK_TaiKhoan_NhanVien REFERENCES dbo.NhanVien(MaNV),
    TrangThai   bit         NOT NULL CONSTRAINT DF_TaiKhoan_TrangThai DEFAULT 1   -- 1: hoạt động, 0: bị khóa
);


CREATE TABLE dbo.NhatKy (                                                      -- mới
    MaNK      int IDENTITY(1,1) NOT NULL CONSTRAINT PK_NhatKy PRIMARY KEY,
    ThoiGian  datetime      NOT NULL CONSTRAINT DF_NhatKy_ThoiGian DEFAULT GETDATE(),
    MaNV      varchar(10)   NULL CONSTRAINT FK_NhatKy_NhanVien REFERENCES dbo.NhanVien(MaNV),  -- NULL: chưa đăng nhập được
    HanhDong  nvarchar(50)  NOT NULL,
    DoiTuong  nvarchar(50)  NULL,
    MoTa      nvarchar(500) NULL
);
GO


