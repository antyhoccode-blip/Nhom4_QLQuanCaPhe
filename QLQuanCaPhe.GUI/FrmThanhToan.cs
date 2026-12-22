using System;
using System.Data;
using System.Drawing;
using System.IO;
using System.Windows.Forms;
using QLQuanCaPhe.BLL;
using QLQuanCaPhe.DTO;

namespace QLQuanCaPhe.GUI
{
    
    public partial class FrmThanhToan : Form
    {
        private HoaDonBLL hoaDonBLL = new HoaDonBLL();
        private KhachHangBLL khachHangBLL = new KhachHangBLL();
        private string maHD;
        private HoaDonDTO hoaDon;
        private DataTable chiTiet;
        private KhachHangDTO khach;     
        private decimal tamTinh;
        private decimal canTra;          

        
        private static readonly string FileAnhQR = Path.Combine(Application.StartupPath, "maqr.png");

        public FrmThanhToan(string maHD)
        {
            InitializeComponent();
            GiaoDien.NutXanh(btnVuaDu, btnQuayLai, btnXacNhan);
            GiaoDien.VuaManHinh(this);
            GiaoDien.DinhDangLuoi(dgvChiTiet);
            this.maHD = maHD;
        }

        private void FrmThanhToan_Load(object sender, EventArgs e)
        {
            try
            {
                hoaDon = hoaDonBLL.LayTheoMa(maHD);
                if (hoaDon == null || hoaDon.TrangThai != "Chưa thanh toán")
                    throw new BLLException("Đơn không còn mở. Vui lòng làm mới.");
                chiTiet = hoaDonBLL.LayChiTiet(maHD);
                if (chiTiet.Rows.Count == 0) throw new BLLException("Đơn đã hết món. Hãy làm mới.");
                if (hoaDon.MaKH != null)
                {
                    khach = khachHangBLL.LayTheoMa(hoaDon.MaKH);
                    if (khach == null) throw new BLLException("Không tìm thấy thành viên đã lưu trên đơn.");
                    txtSDT.Text = khach.DienThoai;
                    lblKhach.Text = khach.MaKH + " · " + khach.TenKH + " · " + khach.DiemTichLuy + " điểm";
                }
            }
            catch (Exception ex)
            {
                ThongBao.Loi(ex);
                this.Close();
                return;
            }
            dgvChiTiet.DataSource = chiTiet;
            tamTinh = 0;
            foreach (DataRow r in chiTiet.Rows) tamTinh += (decimal)r["ThanhTien"];
            lblMaHD.Text = "Hóa đơn " + hoaDon.MaHD;
            lblBanHinhThuc.Text = hoaDon.HinhThuc + (hoaDon.TenBan == null ? "" : " · " + hoaDon.TenBan) + " · lập lúc " + hoaDon.NgayLap.ToString("HH:mm");
            lblTamTinh.Text = GiaoDien.Tien(tamTinh);
            txtGiamGia.Text = hoaDon.GiamGia.ToString("0");
            TinhLai();
            this.ActiveControl = txtTienKhachDua;
        }

        
        private void TinhLai()
        {
            decimal giamGia;
            try
            {
                giamGia = HoaDonBLL.DocSoTien(txtGiamGia.Text);
                HoaDonBLL.KiemTraGiamGia(giamGia, tamTinh);
            }
            catch (BLLException)
            {
                canTra = -1;
                lblCanTra.Text = "—";
                lblDiemDuKien.Text = "Số tiền giảm phải từ 0 đến tổng tiền hàng.";
                lblDiemDuKien.ForeColor = GiaoDien.DoGach;
                TinhTienThua();
                return;
            }
            canTra = tamTinh - giamGia;
            lblCanTra.Text = GiaoDien.Tien(canTra);
            lblDiemDuKien.ForeColor = GiaoDien.ChuPhu;
            lblDiemDuKien.Text = khach == null ? "Khách lẻ – không tích điểm"
                : "Dự kiến cộng " + HoaDonBLL.TinhDiem(canTra) + " điểm cho " + khach.TenKH;
            TinhTienThua();
            if (rdoVietQR.Checked)
            {
                picQR.Image = null;
                lblQRGhiChu.Text = "Số tiền đã thay đổi. Bấm \"Tạo lại mã\" để tạo mã mới.";
            }
        }

        private void TinhTienThua()
        {
            if (canTra < 0)
            {
                lblTienThua.Text = "—";
                return;
            }
            decimal tienDua;
            try
            {
                tienDua = HoaDonBLL.DocSoTien(txtTienKhachDua.Text);
            }
            catch (BLLException)
            {
                lblTienThua.Text = "—";
                return;
            }
            if (tienDua < canTra)
            {
                lblTienThua.Text = "Còn thiếu " + GiaoDien.Tien(canTra - tienDua);
                lblTienThua.ForeColor = GiaoDien.DoGach;
            }
            else
            {
                lblTienThua.Text = GiaoDien.Tien(tienDua - canTra);
                lblTienThua.ForeColor = GiaoDien.XanhReu;
            }
        }

        private void txtGiamGia_TextChanged(object sender, EventArgs e)
        {
            TinhLai();
        }

        private void txtTienKhachDua_TextChanged(object sender, EventArgs e)
        {
            TinhTienThua();
        }

        private void btnVuaDu_Click(object sender, EventArgs e)
        {
            if (canTra >= 0)
                txtTienKhachDua.Text = GiaoDien.So(canTra);
        }

        
        private void btnMenhGia_Click(object sender, EventArgs e)
        {
            txtTienKhachDua.Text = GiaoDien.So(decimal.Parse(((Button)sender).Tag.ToString()));
        }

        

        private void btnTraCuu_Click(object sender, EventArgs e)
        {
            try
            {
                khach = khachHangBLL.TraCuu(txtSDT.Text);
                if (khach == null)
                {
                    lblKhach.Text = "Không tìm thấy thành viên. Kiểm tra lại số hoặc bỏ qua tích điểm.";
                    lblKhach.ForeColor = GiaoDien.DoGach;
                }
                else
                {
                    lblKhach.Text = khach.MaKH + " · " + khach.TenKH + " · đang có " + GiaoDien.So(khach.DiemTichLuy) + " điểm";
                    lblKhach.ForeColor = GiaoDien.XanhReu;
                }
            }
            catch (Exception ex)
            {
                khach = null;
                ThongBao.Loi(ex);
            }
            TinhLai();
        }

        private void txtSDT_TextChanged(object sender, EventArgs e)
        {
            
            if (khach != null && txtSDT.Text != khach.DienThoai)
            {
                khach = null;
                lblKhach.Text = "Khách lẻ – không tích điểm";
                lblKhach.ForeColor = GiaoDien.ChuPhu;
                TinhLai();
            }
        }

        
        private void rdoPhuongThuc_CheckedChanged(object sender, EventArgs e)
        {
            if (!((RadioButton)sender).Checked) return;
            pnlTienMat.Visible = rdoTienMat.Checked;
            pnlVietQR.Visible = rdoVietQR.Checked;
            if (rdoVietQR.Checked)
                TaoMaQR();
        }

        private void btnTaoQR_Click(object sender, EventArgs e)
        {
            TaoMaQR();
        }

        
        private void TaoMaQR()
        {
            if (canTra < 0)
            {
                ThongBao.CanhBao("Số tiền giảm phải từ 0 đến tổng tiền hàng.");
                return;
            }
            try
            {
                Cursor = Cursors.WaitCursor;
                byte[] anh = hoaDonBLL.TaiAnhVietQR(maHD, canTra);
                if (picQR.Image != null) picQR.Image.Dispose();
                picQR.Image = Image.FromStream(new MemoryStream(anh));
                lblQRGhiChu.Text = "Quét để chuyển " + GiaoDien.Tien(canTra) + ". Chỉ xác nhận khi đã nhận đủ tiền.";
            }
            catch (Exception ex)
            {
                if (File.Exists(FileAnhQR))
                {
                    
                    if (picQR.Image != null) picQR.Image.Dispose();
                    picQR.Image = Image.FromStream(new MemoryStream(File.ReadAllBytes(FileAnhQR)));
                    lblQRGhiChu.Text = "Khách chuyển " + GiaoDien.Tien(canTra) + ", nội dung: " + maHD +
                                       ". Chỉ xác nhận khi đã nhận đủ tiền.";
                }
                else
                {
                    picQR.Image = null;
                    lblQRGhiChu.Text = "Không thể tạo mã VietQR. Thử lại hoặc chuyển sang tiền mặt.";
                    ThongBao.Loi(ex);    
                }
            }
            finally
            {
                Cursor = Cursors.Default;
            }
        }

      

        private void btnXacNhan_Click(object sender, EventArgs e)
        {
            try
            {
                decimal giamGia = HoaDonBLL.DocSoTien(txtGiamGia.Text);
                HoaDonBLL.KiemTraGiamGia(giamGia, tamTinh);
                decimal soTien = tamTinh - giamGia;
                decimal tienDua = 0;
                if (rdoTienMat.Checked)
                {
                    tienDua = HoaDonBLL.DocSoTien(txtTienKhachDua.Text);
                    HoaDonBLL.TinhTienThua(tienDua, soTien);   
                }
                else if (!ThongBao.XacNhan("Đã nhận đủ " + GiaoDien.Tien(soTien) + " qua chuyển khoản?"))
                {
                    return;
                }

                int diem = hoaDonBLL.ThanhToan(maHD, giamGia, khach == null ? null : khach.MaKH,
                                               rdoTienMat.Checked ? "Tiền mặt" : "Chuyển khoản", chiTiet, hoaDon.MaBan);

                string thongBao = "Thanh toán thành công.";
                if (rdoTienMat.Checked && tienDua > soTien)
                    thongBao += "\nTiền thừa trả khách: " + GiaoDien.Tien(tienDua - soTien);
                if (diem > 0)
                    thongBao += "\nĐã cộng " + diem + " điểm cho " + khach.TenKH + ".";
                ThongBao.ThanhCong(thongBao);

                if (chkInHoaDon.Checked)
                {
                    try
                    {
                        InAn.InHoaDon(hoaDonBLL.LayTheoMa(maHD), chiTiet, tienDua, false);
                    }
                    catch (Exception)
                    {
                        ThongBao.CanhBao("Không thể in hóa đơn. Vui lòng kiểm tra máy in.\nGiao dịch đã lưu vẫn có hiệu lực.");
                    }
                }
                this.DialogResult = DialogResult.OK;
                this.Close();
            }
            catch (Exception ex)
            {
                ThongBao.Loi(ex);
            }
        }

        private void btnQuayLai_Click(object sender, EventArgs e)
        {
           
            this.DialogResult = DialogResult.Cancel;
            this.Close();
        }
    }
}
