namespace QLQuanCaPhe.GUI
{
    partial class FrmBan
    {
       
        private System.ComponentModel.IContainer components = null;

        
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        /// <summary>
        /// Required method for Designer support - do not modify
        /// the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            this.grpThongTin = new System.Windows.Forms.GroupBox();
            this.lblMaBan = new System.Windows.Forms.Label();
            this.txtMaBan = new System.Windows.Forms.TextBox();
            this.lblTenBan = new System.Windows.Forms.Label();
            this.txtTenBan = new System.Windows.Forms.TextBox();
            this.lblKhuVuc = new System.Windows.Forms.Label();
            this.cboKhuVuc = new System.Windows.Forms.ComboBox();
            this.lblSoGhe = new System.Windows.Forms.Label();
            this.nudSoGhe = new System.Windows.Forms.NumericUpDown();
            this.lblTrangThai = new System.Windows.Forms.Label();
            this.txtTrangThai = new System.Windows.Forms.TextBox();
            this.btnThem = new System.Windows.Forms.Button();
            this.btnSua = new System.Windows.Forms.Button();
            this.btnDatTruoc = new System.Windows.Forms.Button();
            this.btnHuyDat = new System.Windows.Forms.Button();
            this.btnNgungSuDung = new System.Windows.Forms.Button();
            this.btnLamMoi = new System.Windows.Forms.Button();
            this.pnlHoaDonMo = new System.Windows.Forms.Panel();
            this.lblHDMoTieuDe = new System.Windows.Forms.Label();
            this.lblHDMoMa = new System.Windows.Forms.Label();
            this.lblHDMoTong = new System.Windows.Forms.Label();
            this.lnkXemHoaDon = new System.Windows.Forms.LinkLabel();
            this.grpTimKiem = new System.Windows.Forms.GroupBox();
            this.txtTim = new System.Windows.Forms.TextBox();
            this.lblLocKhuVuc = new System.Windows.Forms.Label();
            this.cboLocKhuVuc = new System.Windows.Forms.ComboBox();
            this.lblLocTrangThai = new System.Windows.Forms.Label();
            this.cboLocTrangThai = new System.Windows.Forms.ComboBox();
            this.btnTim = new System.Windows.Forms.Button();
            this.pnlMauTrong = new System.Windows.Forms.Panel();
            this.lblDemTrong = new System.Windows.Forms.Label();
            this.pnlMauCoKhach = new System.Windows.Forms.Panel();
            this.lblDemCoKhach = new System.Windows.Forms.Label();
            this.pnlMauDaDat = new System.Windows.Forms.Panel();
            this.lblDemDaDat = new System.Windows.Forms.Label();
            this.lblTongBan = new System.Windows.Forms.Label();
            this.flpSoDo = new System.Windows.Forms.FlowLayoutPanel();
            this.grpThongTin.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.nudSoGhe)).BeginInit();
            this.pnlHoaDonMo.SuspendLayout();
            this.grpTimKiem.SuspendLayout();
            this.pnlMauTrong.SuspendLayout();
            this.pnlMauCoKhach.SuspendLayout();
            this.pnlMauDaDat.SuspendLayout();
            this.flpSoDo.SuspendLayout();
            this.SuspendLayout();
            // 
            // grpThongTin
            // 
            this.grpThongTin.Controls.Add(this.lblMaBan);
            this.grpThongTin.Controls.Add(this.txtMaBan);
            this.grpThongTin.Controls.Add(this.lblTenBan);
            this.grpThongTin.Controls.Add(this.txtTenBan);
            this.grpThongTin.Controls.Add(this.lblKhuVuc);
            this.grpThongTin.Controls.Add(this.cboKhuVuc);
            this.grpThongTin.Controls.Add(this.lblSoGhe);
            this.grpThongTin.Controls.Add(this.nudSoGhe);
            this.grpThongTin.Controls.Add(this.lblTrangThai);
            this.grpThongTin.Controls.Add(this.txtTrangThai);
            this.grpThongTin.Controls.Add(this.btnThem);
            this.grpThongTin.Controls.Add(this.btnSua);
            this.grpThongTin.Controls.Add(this.btnDatTruoc);
            this.grpThongTin.Controls.Add(this.btnHuyDat);
            this.grpThongTin.Controls.Add(this.btnNgungSuDung);
            this.grpThongTin.Controls.Add(this.btnLamMoi);
            this.grpThongTin.Controls.Add(this.pnlHoaDonMo);
            this.grpThongTin.Location = new System.Drawing.Point(16, 10);
            this.grpThongTin.Size = new System.Drawing.Size(330, 527);
            this.grpThongTin.Name = "grpThongTin";
            this.grpThongTin.Text = "Thông tin bàn";
            this.grpThongTin.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point);
            this.grpThongTin.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(31)))), ((int)(((byte)(58)))), ((int)(((byte)(52)))));
            this.grpThongTin.BackColor = System.Drawing.Color.White;
            // 
            // lblMaBan
            // 
            this.lblMaBan.Location = new System.Drawing.Point(14, 34);
            this.lblMaBan.Name = "lblMaBan";
            this.lblMaBan.Text = "Mã bàn";
            this.lblMaBan.AutoSize = true;
            this.lblMaBan.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point);
            this.lblMaBan.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(31)))), ((int)(((byte)(58)))), ((int)(((byte)(52)))));
            // 
            // txtMaBan
            // 
            this.txtMaBan.Size = new System.Drawing.Size(206, 27);
            this.txtMaBan.Name = "txtMaBan";
            this.txtMaBan.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.txtMaBan.ReadOnly = true;
            this.txtMaBan.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(238)))), ((int)(((byte)(243)))), ((int)(((byte)(240)))));
            this.txtMaBan.TabStop = false;
            this.txtMaBan.Location = new System.Drawing.Point(110, 30);
            this.txtMaBan.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point);
            // 
            // lblTenBan
            // 
            this.lblTenBan.Location = new System.Drawing.Point(14, 76);
            this.lblTenBan.Name = "lblTenBan";
            this.lblTenBan.Text = "Tên bàn *";
            this.lblTenBan.AutoSize = true;
            this.lblTenBan.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point);
            this.lblTenBan.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(31)))), ((int)(((byte)(58)))), ((int)(((byte)(52)))));
            // 
            // txtTenBan
            // 
            this.txtTenBan.Size = new System.Drawing.Size(206, 27);
            this.txtTenBan.Name = "txtTenBan";
            this.txtTenBan.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.txtTenBan.Location = new System.Drawing.Point(110, 72);
            this.txtTenBan.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point);
            // 
            // lblKhuVuc
            // 
            this.lblKhuVuc.Location = new System.Drawing.Point(14, 118);
            this.lblKhuVuc.Name = "lblKhuVuc";
            this.lblKhuVuc.Text = "Khu vực *";
            this.lblKhuVuc.AutoSize = true;
            this.lblKhuVuc.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point);
            this.lblKhuVuc.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(31)))), ((int)(((byte)(58)))), ((int)(((byte)(52)))));
            // 
            // cboKhuVuc
            // 
            this.cboKhuVuc.Items.AddRange(new object[] {
            "Trong nhà",
            "Ngoài trời"});
            this.cboKhuVuc.Size = new System.Drawing.Size(206, 28);
            this.cboKhuVuc.Name = "cboKhuVuc";
            this.cboKhuVuc.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cboKhuVuc.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.cboKhuVuc.FormattingEnabled = true;
            this.cboKhuVuc.Location = new System.Drawing.Point(110, 114);
            this.cboKhuVuc.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point);
            // 
            // lblSoGhe
            // 
            this.lblSoGhe.Location = new System.Drawing.Point(14, 160);
            this.lblSoGhe.Name = "lblSoGhe";
            this.lblSoGhe.Text = "Số ghế *";
            this.lblSoGhe.AutoSize = true;
            this.lblSoGhe.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point);
            this.lblSoGhe.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(31)))), ((int)(((byte)(58)))), ((int)(((byte)(52)))));
            // 
            // nudSoGhe
            // 
            this.nudSoGhe.Size = new System.Drawing.Size(206, 27);
            this.nudSoGhe.Name = "nudSoGhe";
            this.nudSoGhe.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.nudSoGhe.Minimum = new decimal(new int[] {1, 0, 0, 0});
            this.nudSoGhe.Maximum = new decimal(new int[] {20, 0, 0, 0});
            this.nudSoGhe.Value = new decimal(new int[] {4, 0, 0, 0});
            this.nudSoGhe.Location = new System.Drawing.Point(110, 156);
            this.nudSoGhe.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point);
            // 
            // lblTrangThai
            // 
            this.lblTrangThai.Location = new System.Drawing.Point(14, 202);
            this.lblTrangThai.Name = "lblTrangThai";
            this.lblTrangThai.Text = "Trạng thái";
            this.lblTrangThai.AutoSize = true;
            this.lblTrangThai.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point);
            this.lblTrangThai.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(31)))), ((int)(((byte)(58)))), ((int)(((byte)(52)))));
            // 
            // txtTrangThai
            // 
            this.txtTrangThai.Size = new System.Drawing.Size(206, 27);
            this.txtTrangThai.Name = "txtTrangThai";
            this.txtTrangThai.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.txtTrangThai.ReadOnly = true;
            this.txtTrangThai.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(238)))), ((int)(((byte)(243)))), ((int)(((byte)(240)))));
            this.txtTrangThai.TabStop = false;
            this.txtTrangThai.Location = new System.Drawing.Point(110, 198);
            this.txtTrangThai.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point);
            //
            // btnThem
            // 
            this.btnThem.Location = new System.Drawing.Point(14, 262);
            this.btnThem.Size = new System.Drawing.Size(146, 34);
            this.btnThem.Name = "btnThem";
            this.btnThem.Text = "Thêm";
            this.btnThem.BackColor = System.Drawing.Color.FromArgb(31, 58, 52);
            this.btnThem.ForeColor = System.Drawing.Color.White;
            this.btnThem.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnThem.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnThem.UseVisualStyleBackColor = false;
            this.btnThem.FlatAppearance.BorderSize = 0;
            this.btnThem.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point);
            this.btnThem.Click += new System.EventHandler(this.btnThem_Click);
            // 
            // btnSua
            // 
            this.btnSua.Location = new System.Drawing.Point(170, 262);
            this.btnSua.Size = new System.Drawing.Size(146, 34);
            this.btnSua.Name = "btnSua";
            this.btnSua.Text = "Sửa";
            this.btnSua.BackColor = System.Drawing.Color.White;
            this.btnSua.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(31)))), ((int)(((byte)(58)))), ((int)(((byte)(52)))));
            this.btnSua.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnSua.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnSua.UseVisualStyleBackColor = false;
            this.btnSua.FlatAppearance.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(220)))), ((int)(((byte)(231)))), ((int)(((byte)(225)))));
            this.btnSua.FlatAppearance.BorderSize = 1;
            this.btnSua.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point);
            this.btnSua.Click += new System.EventHandler(this.btnSua_Click);
            // 
            // btnDatTruoc
            // 
            this.btnDatTruoc.Location = new System.Drawing.Point(14, 304);
            this.btnDatTruoc.Size = new System.Drawing.Size(146, 34);
            this.btnDatTruoc.Name = "btnDatTruoc";
            this.btnDatTruoc.Text = "Đặt trước";
            this.btnDatTruoc.BackColor = System.Drawing.Color.FromArgb(31, 58, 52);
            this.btnDatTruoc.ForeColor = System.Drawing.Color.White;
            this.btnDatTruoc.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnDatTruoc.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnDatTruoc.UseVisualStyleBackColor = false;
            this.btnDatTruoc.FlatAppearance.BorderSize = 0;
            this.btnDatTruoc.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point);
            this.btnDatTruoc.Click += new System.EventHandler(this.btnDatTruoc_Click);
            // 
            // btnHuyDat
            // 
            this.btnHuyDat.Location = new System.Drawing.Point(170, 304);
            this.btnHuyDat.Size = new System.Drawing.Size(146, 34);
            this.btnHuyDat.Name = "btnHuyDat";
            this.btnHuyDat.Text = "Hủy đặt";
            this.btnHuyDat.BackColor = System.Drawing.Color.FromArgb(31, 58, 52);
            this.btnHuyDat.ForeColor = System.Drawing.Color.White;
            this.btnHuyDat.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnHuyDat.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnHuyDat.UseVisualStyleBackColor = false;
            this.btnHuyDat.FlatAppearance.BorderSize = 0;
            this.btnHuyDat.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point);
            this.btnHuyDat.Click += new System.EventHandler(this.btnHuyDat_Click);
            // 
            // btnNgungSuDung
            // 
            this.btnNgungSuDung.Location = new System.Drawing.Point(14, 346);
            this.btnNgungSuDung.Size = new System.Drawing.Size(146, 34);
            this.btnNgungSuDung.Name = "btnNgungSuDung";
            this.btnNgungSuDung.Text = "Ngừng sử dụng";
            this.btnNgungSuDung.BackColor = System.Drawing.Color.White;
            this.btnNgungSuDung.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(166)))), ((int)(((byte)(61)))), ((int)(((byte)(42)))));
            this.btnNgungSuDung.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnNgungSuDung.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnNgungSuDung.UseVisualStyleBackColor = false;
            this.btnNgungSuDung.FlatAppearance.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(224)))), ((int)(((byte)(122)))), ((int)(((byte)(95)))));
            this.btnNgungSuDung.FlatAppearance.BorderSize = 1;
            this.btnNgungSuDung.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point);
            this.btnNgungSuDung.Click += new System.EventHandler(this.btnNgungSuDung_Click);
            // 
            // btnLamMoi
            // 
            this.btnLamMoi.Location = new System.Drawing.Point(170, 346);
            this.btnLamMoi.Size = new System.Drawing.Size(146, 34);
            this.btnLamMoi.Name = "btnLamMoi";
            this.btnLamMoi.Text = "Làm mới";
            this.btnLamMoi.BackColor = System.Drawing.Color.FromArgb(31, 58, 52);
            this.btnLamMoi.ForeColor = System.Drawing.Color.White;
            this.btnLamMoi.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnLamMoi.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnLamMoi.UseVisualStyleBackColor = false;
            this.btnLamMoi.FlatAppearance.BorderSize = 0;
            this.btnLamMoi.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point);
            this.btnLamMoi.Click += new System.EventHandler(this.btnLamMoi_Click);
            // 
            // pnlHoaDonMo
            // 
            this.pnlHoaDonMo.Controls.Add(this.lblHDMoTieuDe);
            this.pnlHoaDonMo.Controls.Add(this.lblHDMoMa);
            this.pnlHoaDonMo.Controls.Add(this.lblHDMoTong);
            this.pnlHoaDonMo.Controls.Add(this.lnkXemHoaDon);
            this.pnlHoaDonMo.Location = new System.Drawing.Point(14, 396);
            this.pnlHoaDonMo.Size = new System.Drawing.Size(302, 96);
            this.pnlHoaDonMo.Name = "pnlHoaDonMo";
            this.pnlHoaDonMo.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(240)))), ((int)(((byte)(245)))), ((int)(((byte)(242)))));
            this.pnlHoaDonMo.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.pnlHoaDonMo.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point);
            // 
            // lblHDMoTieuDe
            // 
            this.lblHDMoTieuDe.Location = new System.Drawing.Point(10, 8);
            this.lblHDMoTieuDe.Name = "lblHDMoTieuDe";
            this.lblHDMoTieuDe.Text = "Hóa đơn đang mở";
            this.lblHDMoTieuDe.AutoSize = true;
            this.lblHDMoTieuDe.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point);
            this.lblHDMoTieuDe.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(96)))), ((int)(((byte)(112)))), ((int)(((byte)(106)))));
            // 
            // lblHDMoMa
            // 
            this.lblHDMoMa.Location = new System.Drawing.Point(10, 30);
            this.lblHDMoMa.Name = "lblHDMoMa";
            this.lblHDMoMa.Text = "—";
            this.lblHDMoMa.AutoSize = true;
            this.lblHDMoMa.Font = new System.Drawing.Font("Segoe UI", 10.5F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point);
            this.lblHDMoMa.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(31)))), ((int)(((byte)(58)))), ((int)(((byte)(52)))));
            // 
            // lblHDMoTong
            // 
            this.lblHDMoTong.Location = new System.Drawing.Point(10, 62);
            this.lblHDMoTong.Name = "lblHDMoTong";
            this.lblHDMoTong.Text = "Chọn một bàn trên sơ đồ";
            this.lblHDMoTong.AutoSize = true;
            this.lblHDMoTong.Font = new System.Drawing.Font("Segoe UI", 9.5F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point);
            this.lblHDMoTong.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(31)))), ((int)(((byte)(58)))), ((int)(((byte)(52)))));
            // 
            // lnkXemHoaDon
            // 
            this.lnkXemHoaDon.Location = new System.Drawing.Point(196, 62);
            this.lnkXemHoaDon.Name = "lnkXemHoaDon";
            this.lnkXemHoaDon.Text = "Xem hóa đơn ›";
            this.lnkXemHoaDon.AutoSize = true;
            this.lnkXemHoaDon.Font = new System.Drawing.Font("Segoe UI", 9.5F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point);
            this.lnkXemHoaDon.LinkColor = System.Drawing.Color.FromArgb(((int)(((byte)(166)))), ((int)(((byte)(61)))), ((int)(((byte)(42)))));
            this.lnkXemHoaDon.LinkBehavior = System.Windows.Forms.LinkBehavior.HoverUnderline;
            this.lnkXemHoaDon.Visible = false;
            this.lnkXemHoaDon.LinkClicked += new System.Windows.Forms.LinkLabelLinkClickedEventHandler(this.lnkXemHoaDon_LinkClicked);
            // 
            // grpTimKiem
            // 
            this.grpTimKiem.Controls.Add(this.txtTim);
            this.grpTimKiem.Controls.Add(this.lblLocKhuVuc);
            this.grpTimKiem.Controls.Add(this.cboLocKhuVuc);
            this.grpTimKiem.Controls.Add(this.lblLocTrangThai);
            this.grpTimKiem.Controls.Add(this.cboLocTrangThai);
            this.grpTimKiem.Controls.Add(this.btnTim);
            this.grpTimKiem.Location = new System.Drawing.Point(362, 10);
            this.grpTimKiem.Size = new System.Drawing.Size(722, 66);
            this.grpTimKiem.Name = "grpTimKiem";
            this.grpTimKiem.Text = "Tìm kiếm";
            this.grpTimKiem.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point);
            this.grpTimKiem.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(31)))), ((int)(((byte)(58)))), ((int)(((byte)(52)))));
            this.grpTimKiem.BackColor = System.Drawing.Color.White;
            // 
            // txtTim
            // 
            this.txtTim.Location = new System.Drawing.Point(14, 27);
            this.txtTim.Size = new System.Drawing.Size(200, 27);
            this.txtTim.Name = "txtTim";
            this.txtTim.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.txtTim.PlaceholderText = "Nhập tên bàn…";
            this.txtTim.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point);
            // 
            // lblLocKhuVuc
            // 
            this.lblLocKhuVuc.Location = new System.Drawing.Point(226, 31);
            this.lblLocKhuVuc.Name = "lblLocKhuVuc";
            this.lblLocKhuVuc.Text = "Khu vực:";
            this.lblLocKhuVuc.AutoSize = true;
            this.lblLocKhuVuc.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point);
            this.lblLocKhuVuc.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(31)))), ((int)(((byte)(58)))), ((int)(((byte)(52)))));
            // 
            // cboLocKhuVuc
            // 
            this.cboLocKhuVuc.Items.AddRange(new object[] {
            "Tất cả",
            "Trong nhà",
            "Ngoài trời"});
            this.cboLocKhuVuc.Location = new System.Drawing.Point(290, 26);
            this.cboLocKhuVuc.Size = new System.Drawing.Size(130, 28);
            this.cboLocKhuVuc.Name = "cboLocKhuVuc";
            this.cboLocKhuVuc.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cboLocKhuVuc.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.cboLocKhuVuc.FormattingEnabled = true;
            this.cboLocKhuVuc.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point);
            // 
            // lblLocTrangThai
            // 
            this.lblLocTrangThai.Location = new System.Drawing.Point(432, 31);
            this.lblLocTrangThai.Name = "lblLocTrangThai";
            this.lblLocTrangThai.Text = "Trạng thái:";
            this.lblLocTrangThai.AutoSize = true;
            this.lblLocTrangThai.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point);
            this.lblLocTrangThai.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(31)))), ((int)(((byte)(58)))), ((int)(((byte)(52)))));
            // 
            // cboLocTrangThai
            // 
            this.cboLocTrangThai.Items.AddRange(new object[] {
            "Tất cả",
            "Trống",
            "Có khách",
            "Đã đặt",
            "Ngừng sử dụng"});
            this.cboLocTrangThai.Location = new System.Drawing.Point(508, 26);
            this.cboLocTrangThai.Size = new System.Drawing.Size(120, 28);
            this.cboLocTrangThai.Name = "cboLocTrangThai";
            this.cboLocTrangThai.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cboLocTrangThai.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.cboLocTrangThai.FormattingEnabled = true;
            this.cboLocTrangThai.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point);
            // 
            // btnTim
            // 
            this.btnTim.Location = new System.Drawing.Point(640, 24);
            this.btnTim.Size = new System.Drawing.Size(70, 32);
            this.btnTim.Name = "btnTim";
            this.btnTim.Text = "Tìm";
            this.btnTim.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(224)))), ((int)(((byte)(122)))), ((int)(((byte)(95)))));
            this.btnTim.ForeColor = System.Drawing.Color.White;
            this.btnTim.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnTim.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnTim.UseVisualStyleBackColor = false;
            this.btnTim.FlatAppearance.BorderSize = 0;
            this.btnTim.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point);
            this.btnTim.Click += new System.EventHandler(this.btnTim_Click);
            // 
            // pnlMauTrong
            // 
            this.pnlMauTrong.Location = new System.Drawing.Point(362, 92);
            this.pnlMauTrong.Size = new System.Drawing.Size(16, 16);
            this.pnlMauTrong.Name = "pnlMauTrong";
            this.pnlMauTrong.BackColor = System.Drawing.Color.White;
            this.pnlMauTrong.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            // 
            // lblDemTrong
            // 
            this.lblDemTrong.Location = new System.Drawing.Point(384, 89);
            this.lblDemTrong.Name = "lblDemTrong";
            this.lblDemTrong.Text = "Trống: 0";
            this.lblDemTrong.AutoSize = true;
            // 
            // pnlMauCoKhach
            // 
            this.pnlMauCoKhach.Location = new System.Drawing.Point(492, 92);
            this.pnlMauCoKhach.Size = new System.Drawing.Size(16, 16);
            this.pnlMauCoKhach.Name = "pnlMauCoKhach";
            this.pnlMauCoKhach.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(31)))), ((int)(((byte)(58)))), ((int)(((byte)(52)))));
            // 
            // lblDemCoKhach
            // 
            this.lblDemCoKhach.Location = new System.Drawing.Point(514, 89);
            this.lblDemCoKhach.Name = "lblDemCoKhach";
            this.lblDemCoKhach.Text = "Có khách: 0";
            this.lblDemCoKhach.AutoSize = true;
            // 
            // pnlMauDaDat
            // 
            this.pnlMauDaDat.Location = new System.Drawing.Point(640, 92);
            this.pnlMauDaDat.Size = new System.Drawing.Size(16, 16);
            this.pnlMauDaDat.Name = "pnlMauDaDat";
            this.pnlMauDaDat.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(251)))), ((int)(((byte)(227)))), ((int)(((byte)(220)))));
            this.pnlMauDaDat.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            // 
            // lblDemDaDat
            // 
            this.lblDemDaDat.Location = new System.Drawing.Point(662, 89);
            this.lblDemDaDat.Name = "lblDemDaDat";
            this.lblDemDaDat.Text = "Đã đặt: 0";
            this.lblDemDaDat.AutoSize = true;
            // 
            // lblTongBan
            // 
            this.lblTongBan.Location = new System.Drawing.Point(844, 89);
            this.lblTongBan.Size = new System.Drawing.Size(240, 20);
            this.lblTongBan.Name = "lblTongBan";
            this.lblTongBan.Text = "Tổng: 0 bàn · 0 ghế";
            this.lblTongBan.TextAlign = System.Drawing.ContentAlignment.MiddleRight;
            this.lblTongBan.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(31)))), ((int)(((byte)(58)))), ((int)(((byte)(52)))));
            // 
            // flpSoDo
            // 
            this.flpSoDo.Location = new System.Drawing.Point(362, 116);
            this.flpSoDo.Size = new System.Drawing.Size(722, 421);
            this.flpSoDo.Name = "flpSoDo";
            this.flpSoDo.AutoScroll = true;
            this.flpSoDo.BackColor = System.Drawing.Color.White;
            this.flpSoDo.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.flpSoDo.Padding = new System.Windows.Forms.Padding(8);
            // 
            // FrmBan
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(96F, 96F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Dpi;
            this.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(244)))), ((int)(((byte)(247)))), ((int)(((byte)(245)))));
            this.ClientSize = new System.Drawing.Size(1100, 557);
            this.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point);
            this.Text = "Quản lý bàn";
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.None;
            this.Controls.Add(this.grpThongTin);
            this.Controls.Add(this.grpTimKiem);
            this.Controls.Add(this.pnlMauTrong);
            this.Controls.Add(this.lblDemTrong);
            this.Controls.Add(this.pnlMauCoKhach);
            this.Controls.Add(this.lblDemCoKhach);
            this.Controls.Add(this.pnlMauDaDat);
            this.Controls.Add(this.lblDemDaDat);
            this.Controls.Add(this.lblTongBan);
            this.Controls.Add(this.flpSoDo);
            this.Name = "FrmBan";
            this.Load += new System.EventHandler(this.FrmBan_Load);
            ((System.ComponentModel.ISupportInitialize)(this.nudSoGhe)).EndInit();
            this.flpSoDo.ResumeLayout(false);
            this.flpSoDo.PerformLayout();
            this.pnlMauDaDat.ResumeLayout(false);
            this.pnlMauDaDat.PerformLayout();
            this.pnlMauCoKhach.ResumeLayout(false);
            this.pnlMauCoKhach.PerformLayout();
            this.pnlMauTrong.ResumeLayout(false);
            this.pnlMauTrong.PerformLayout();
            this.grpTimKiem.ResumeLayout(false);
            this.grpTimKiem.PerformLayout();
            this.pnlHoaDonMo.ResumeLayout(false);
            this.pnlHoaDonMo.PerformLayout();
            this.grpThongTin.ResumeLayout(false);
            this.grpThongTin.PerformLayout();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.GroupBox grpThongTin;
        private System.Windows.Forms.Label lblMaBan;
        private System.Windows.Forms.TextBox txtMaBan;
        private System.Windows.Forms.Label lblTenBan;
        private System.Windows.Forms.TextBox txtTenBan;
        private System.Windows.Forms.Label lblKhuVuc;
        private System.Windows.Forms.ComboBox cboKhuVuc;
        private System.Windows.Forms.Label lblSoGhe;
        private System.Windows.Forms.NumericUpDown nudSoGhe;
        private System.Windows.Forms.Label lblTrangThai;
        private System.Windows.Forms.TextBox txtTrangThai;
        private System.Windows.Forms.Button btnThem;
        private System.Windows.Forms.Button btnSua;
        private System.Windows.Forms.Button btnDatTruoc;
        private System.Windows.Forms.Button btnHuyDat;
        private System.Windows.Forms.Button btnNgungSuDung;
        private System.Windows.Forms.Button btnLamMoi;
        private System.Windows.Forms.Panel pnlHoaDonMo;
        private System.Windows.Forms.Label lblHDMoTieuDe;
        private System.Windows.Forms.Label lblHDMoMa;
        private System.Windows.Forms.Label lblHDMoTong;
        private System.Windows.Forms.LinkLabel lnkXemHoaDon;
        private System.Windows.Forms.GroupBox grpTimKiem;
        private System.Windows.Forms.TextBox txtTim;
        private System.Windows.Forms.Label lblLocKhuVuc;
        private System.Windows.Forms.ComboBox cboLocKhuVuc;
        private System.Windows.Forms.Label lblLocTrangThai;
        private System.Windows.Forms.ComboBox cboLocTrangThai;
        private System.Windows.Forms.Button btnTim;
        private System.Windows.Forms.Panel pnlMauTrong;
        private System.Windows.Forms.Label lblDemTrong;
        private System.Windows.Forms.Panel pnlMauCoKhach;
        private System.Windows.Forms.Label lblDemCoKhach;
        private System.Windows.Forms.Panel pnlMauDaDat;
        private System.Windows.Forms.Label lblDemDaDat;
        private System.Windows.Forms.Label lblTongBan;
        private System.Windows.Forms.FlowLayoutPanel flpSoDo;
    }
}
