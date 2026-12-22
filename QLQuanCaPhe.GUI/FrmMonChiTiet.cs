using System;
using System.Drawing;
using System.IO;
using System.Windows.Forms;
using QLQuanCaPhe.BLL;
using QLQuanCaPhe.DTO;

namespace QLQuanCaPhe.GUI
{
    
    public partial class FrmMonChiTiet : Form
    {
        private MonBLL monBLL = new MonBLL();
        private LoaiMonBLL loaiMonBLL = new LoaiMonBLL();
        private string maMon;            
        private string hinhAnh;          
        private string fileAnhMoi;      

        
        public static readonly string ThuMucAnh = Path.Combine(Application.StartupPath, "HinhAnh");

        public FrmMonChiTiet(string maMon)
        {
            InitializeComponent();
            GiaoDien.NutXanh(btnBoQua, btnLuu);
            GiaoDien.VuaManHinh(this);
            this.maMon = maMon;
        }

        private void FrmMonChiTiet_Load(object sender, EventArgs e)
        {
            try
            {
                cboLoaiMon.DataSource = loaiMonBLL.LayDanhSach("");
                cboLoaiMon.DisplayMember = "TenLoai";
                cboLoaiMon.ValueMember = "MaLoai";

                if (maMon == null)
                {
                    this.Text = "Thêm món";
                    txtMaMon.Text = monBLL.TaoMaMoi();
                    cboLoaiMon.SelectedIndex = -1;
                    cboDVTinh.SelectedIndex = 0;
                    cboTrangThai.SelectedIndex = 0;
                    btnLuu.Text = "Lưu món";
                }
                else
                {
                    this.Text = "Chỉnh sửa món";
                    btnLuu.Text = "Lưu thay đổi";
                    MonDTO mon = monBLL.LayTheoMa(maMon);
                    txtMaMon.Text = mon.MaMon;
                    txtTenMon.Text = mon.TenMon;
                    cboLoaiMon.SelectedValue = mon.MaLoai;
                    cboDVTinh.Text = mon.DVTinh;
                    txtDonGia.Text = GiaoDien.So(mon.DonGia);
                    cboTrangThai.SelectedIndex = mon.TrangThai ? 0 : 1;
                    hinhAnh = mon.HinhAnh;
                    HienAnh(hinhAnh == null ? null : Path.Combine(ThuMucAnh, hinhAnh));
                }
            }
            catch (Exception ex)
            {
                ThongBao.Loi(ex);
            }
        }

        private void HienAnh(string duongDan)
        {
            if (picHinh.Image != null)
            {
                picHinh.Image.Dispose();
                picHinh.Image = null;
            }
            if (duongDan != null && File.Exists(duongDan))
            {
                
                picHinh.Image = Image.FromStream(new MemoryStream(File.ReadAllBytes(duongDan)));
                lblTenFile.Text = Path.GetFileName(duongDan);
            }
            else
            {
                lblTenFile.Text = "Chưa có hình";
            }
        }

        private void lnkChonHinh_LinkClicked(object sender, LinkLabelLinkClickedEventArgs e)
        {
            OpenFileDialog dlg = new OpenFileDialog();
            dlg.Filter = "Hình ảnh|*.jpg;*.jpeg;*.png;*.bmp";
            if (dlg.ShowDialog() == DialogResult.OK)
            {
                fileAnhMoi = dlg.FileName;
                HienAnh(fileAnhMoi);
            }
        }

        private void lnkBoHinh_LinkClicked(object sender, LinkLabelLinkClickedEventArgs e)
        {
            fileAnhMoi = null;
            hinhAnh = null;
            HienAnh(null);
        }

        private void btnLuu_Click(object sender, EventArgs e)
        {
            try
            {
                MonDTO mon = new MonDTO();
                mon.MaMon = txtMaMon.Text;
                mon.TenMon = txtTenMon.Text;
                mon.MaLoai = cboLoaiMon.SelectedValue == null ? "" : cboLoaiMon.SelectedValue.ToString();
                mon.DVTinh = cboDVTinh.Text;
                mon.DonGia = MonBLL.DocDonGia(txtDonGia.Text);
                mon.TrangThai = cboTrangThai.SelectedIndex == 0;
                if (fileAnhMoi != null)
                    hinhAnh = mon.MaMon + Path.GetExtension(fileAnhMoi).ToLower();
                mon.HinhAnh = hinhAnh;

                if (maMon == null)
                    monBLL.Them(mon);
                else
                    monBLL.Sua(mon);

                if (fileAnhMoi != null)
                {
                    Directory.CreateDirectory(ThuMucAnh);
                    File.Copy(fileAnhMoi, Path.Combine(ThuMucAnh, hinhAnh), true);
                }
                ThongBao.ThanhCong(maMon == null ? "Thêm món thành công." : "Cập nhật món thành công.");
                this.DialogResult = DialogResult.OK;
                this.Close();
            }
            catch (Exception ex)
            {
                ThongBao.Loi(ex);
            }
        }

        private void btnBoQua_Click(object sender, EventArgs e)
        {
            this.DialogResult = DialogResult.Cancel;
            this.Close();
        }
    }
}
