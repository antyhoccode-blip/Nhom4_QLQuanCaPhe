# Sương Café – Phần mềm quản lý quán cà phê (WinForms, mô hình 3 lớp)

## 1. Cài đặt và chạy

1. Tạo CSDL: mở Database/QLQuanCaPhe.sql (bản CSDL hoàn chỉnh của nhóm) trong SSMS và chạy F5. Script tạo mới CSDL QLQuanCaPhe nên sẽ xóa dữ liệu cũ nếu có. Không cần chạy thêm file cập nhật nào.
   Nếu muốn kiểm tra, chạy riêng Database/KiemTraTongQuan.sql trong SSMS. File này chỉ đọc dữ liệu.
   Máy đã cấu hình là LAPTOP-78AEAI8V\MSSQLSERVER01, dùng Windows Authentication.
2. **Mở `QLQuanCaPhe.sln`** bằng Visual Studio 2022 (workload *.NET desktop development*, .NET 8).
   NuGet tự tải `System.Data.SqlClient` và `System.Configuration.ConfigurationManager` khi build.
3. Nếu chạy máy khác: sửa `Data Source` trong `QLQuanCaPhe.GUI/App.config`.
4. Chọn **QLQuanCaPhe.GUI** làm Startup Project → F5.

**Tài khoản demo** (mật khẩu đều là `123456`):

| Tài khoản | Nhân viên | Vai trò | Thấy menu |
|---|---|---|---|
| quanly | Nguyễn Thị Lan | Quản lý | Tất cả |
| nhanvien1, nhanvien2 | Trần Văn Hùng, Lê Thị Mai | Nhân viên | Tổng quan, bán hàng, thanh toán, đặt bàn, hóa đơn, bàn, khách hàng |
| nhanvien3, nhanvien4 | Hoàng Gia Bảo, Võ Ngọc Hân | Nhân viên | Cùng quyền với nhanvien1 |
| nhanvien5 | Bùi Thanh Tâm | Nhân viên | Dữ liệu mẫu khóa tài khoản do nghỉ việc |

Trạng thái trong SQL Server đang dùng quyết định quyền đăng nhập. Đổi tên không đặt lại mật khẩu. Chỉ Quản lý được hủy hóa đơn, quản lý thực đơn, loại món, nhân viên, tài khoản, xem nhật ký và thống kê.

**VietQR**: điền `VietQR_NganHang` (MB, VCB, ACB…) và `VietQR_SoTaiKhoan` thật của nhóm trong `App.config`.
Ảnh mã lấy từ `https://img.vietqr.io` nên máy cần Internet.

## 2. Cấu trúc solution (mục 5.1)

```
QLQuanCaPhe.sln
├── QLQuanCaPhe.DTO   (không tham chiếu)        – 9 lớp DTO + TongQuanDTO
├── QLQuanCaPhe.DAL   (→ DTO)                   – DBConnection + 1 lớp DAL / bảng + ThongKeDAL
├── QLQuanCaPhe.BLL   (→ DAL, DTO)              – nghiệp vụ, kiểm tra dữ liệu, phân quyền, ghi log
└── QLQuanCaPhe.GUI   (→ BLL, DTO; KHÔNG → DAL) – 17 Form + App.config
```
NuGet: `System.Data.SqlClient 4.8.6`, `System.Configuration.ConfigurationManager 8.0.0` (ở DAL, BLL).

## 3. Các cơ chế dùng chung (mục 5.3) – nằm ở đâu trong code

| Mục | Nội dung | File |
|---|---|---|
| 5.3.1 Xác thực, phân quyền | SHA-256(Salt + MatKhau), salt 16 byte ngẫu nhiên | `BLL/MatKhau.cs` |
| | Đăng nhập, khóa tài khoản, đổi / đặt lại mật khẩu | `BLL/TaiKhoanBLL.cs` |
| | Lưu phiên đăng nhập | `BLL/PhienDangNhap.cs` |
| | Ẩn menu theo chức vụ (GUI) + kiểm tra lại ở BLL | `GUI/FrmMain.cs → PhanQuyenMenu()`, `BLL/PhanQuyen.cs → KiemTra()` |
| 5.3.2 Giao dịch SQL | Thanh toán: hóa đơn + bàn + điểm + nhật ký, lỗi là rollback | `DAL/HoaDonDAL.cs → ThanhToan()` |
| | Hủy hóa đơn, mở hóa đơn (bàn → Có khách) | `HoaDonDAL.Huy()`, `HoaDonDAL.MoHoaDon()` |
| 5.3.3 Ghi log | Bảng NhatKy; 2 hàm Them (độc lập / trong giao dịch) | `DAL/NhatKyDAL.cs`, `BLL/NhatKyBLL.cs → Ghi()` |
| 5.3.4 Ngoại lệ | DAL rollback + `throw;` → BLL đổi SqlException thành `BLLException` tiếng Việt → GUI hiện MessageBox | `BLL/XuLyLoi.cs`, `BLL/BLLException.cs`, `GUI/ThongBao.cs` |
| 5.3.5 In ấn, báo cáo | Hóa đơn khổ 80 mm; 3 báo cáo A4 (doanh thu theo ngày, món bán chạy, doanh thu theo NV) | `GUI/InAn.cs`, `GUI/FrmThongKe.cs` |
| | Xuất Excel (.csv UTF-8) | `GUI/XuatFile.cs` |

Thao tác được ghi nhật ký: Đăng nhập / Đăng nhập thất bại, Thanh toán, Hủy hóa đơn, Thêm / Sửa (Mon, LoaiMon, Ban,
NhanVien, KhachHang), Xóa khách hàng, Xóa loại món, Tự cập nhật hồ sơ, Cấp / Khóa / Mở khóa tài khoản, Đặt lại mật khẩu, Đổi mật khẩu.
Không ghi: xem, lọc, in lại, thêm bớt món trên hóa đơn chưa thanh toán. Không bao giờ ghi mật khẩu.

## 4. Danh sách Form (mục 5.4)

| Form | FR | Ghi chú |
|---|---|---|
| FrmDangNhap | FR01 | Hiện/ẩn mật khẩu, ghi nhớ tên đăng nhập |
| FormMain | FR02 | Tổng quan sau đăng nhập, làm mới số liệu và mở nhanh các chức năng theo quyền |
| FrmMain | FR02 | Sidebar theo vai trò, header, thanh trạng thái, đăng xuất |
| FrmHoSo | FR01 | Tự sửa hồ sơ (tên, giới tính, ngày sinh, SĐT, địa chỉ); đổi mật khẩu có kiểm tra điều kiện và độ mạnh khi gõ |
| FrmBanHang | FR03 | Chọn bàn rồi gọi món, bán mang đi, nhận đơn khách gọi bằng QR |
| FrmDatBan | FR03, FR07 | Giữ bàn, xem thông tin và hủy đặt |
| FrmThanhToan | FR04 | Giảm giá, tích điểm, tiền mặt / VietQR, in hóa đơn |
| FrmKhachHang | FR05 | Tra cứu SĐT, đăng ký, sửa |
| FrmHoaDon + FrmChiTietHoaDon + FrmHuyHoaDon | FR06 | Lọc, chi tiết, in lại, hủy có lý do |
| FrmBan | FR07 | Thêm, sửa, đặt trước, hủy đặt, ngừng sử dụng |
| FrmMon + FrmMonChiTiet, FrmLoaiMon | FR08 | Thêm / sửa món, ngừng bán, hình ảnh; loại món: thêm, sửa, xóa khi chưa có món, lọc theo nhóm |
| FrmNhanVien | FR09 | Thêm, sửa, cho nghỉ việc |
| FrmTaiKhoan | FR10 | Cấp, khóa / mở khóa, đặt lại MK |
| FrmThongKe | FR11 | 4 thẻ chỉ số, biểu đồ, top 5, in / xuất 3 báo cáo |
| FrmNhatKy | FR12 | Lọc theo ngày, người dùng, thao tác (chỉ xem) |

Các Form chức năng mở bên trong `FrmMain` (Form con, `TopLevel = false`); các hộp thoại mở bằng `ShowDialog()`.

**Quy tắc mật khẩu khi tự đổi** (`BLL/QuyTacMatKhau.cs`): ít nhất 8 ký tự, có chữ hoa và chữ thường, có chữ số,
khác mật khẩu hiện tại. Mật khẩu đặt lại bởi Quản lý vẫn là `123456`.

## Tổng quan

- FrmMain.cs là khung cửa sổ có sẵn chứa thanh bên. FormMain.cs là trang Tổng quan mở trong khung đó.
- Mở Tổng quan hoặc bấm Làm mới để lấy lại dữ liệu. Nút truy cập nhanh gọi lại nút menu tương ứng.
- FormMain gọi ThongKeBLL.LayTongQuanHomNay. ThongKeDAL dùng DBConnection của dự án để truy vấn.
- Quản lý thấy bốn chỉ số và sáu lối tắt. Nhân viên thấy chỉ số bàn và các lối tắt được phép.
- Bàn có khách chỉ tính trên số bàn chưa ngừng sử dụng. Nhân viên đang làm tính theo trạng thái hồ sơ, không phải số người có mặt trong ca.
- Số hóa đơn và doanh thu tính theo ngày thanh toán trên máy ứng dụng. Nếu chưa thanh toán hóa đơn nào hôm nay, cả hai bằng 0.
- Để đối chiếu, đăng nhập tài khoản quản lý, xem Thống kê trong một ngày rồi quay lại Tổng quan.

## Trạng thái tài khoản
- Nhân viên nghỉ việc bị khóa bằng trigger trong SQL Server. Chuyển lại Đang làm không tự mở khóa.
- Khi đăng nhập, ứng dụng kiểm tra trạng thái tài khoản, hồ sơ và chức vụ. Trong phiên đang mở, ứng dụng kiểm tra lại mỗi 15 giây và trước các thao tác gọi PhanQuyen.KiemTra. Nếu không xác minh được phiên khi kiểm tra định kỳ, ứng dụng yêu cầu đăng nhập lại.
- File SQL cập nhật cần quyền thay đổi cấu trúc bảng, tạo chỉ mục và trigger. Không chạy file khởi tạo trên CSDL đang có.
