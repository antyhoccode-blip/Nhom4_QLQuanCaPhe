namespace QLQuanCaPhe.GUI
{
    partial class FrmKhachHang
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
            System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle1 = new System.Windows.Forms.DataGridViewCellStyle();
            System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle2 = new System.Windows.Forms.DataGridViewCellStyle();
            System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle3 = new System.Windows.Forms.DataGridViewCellStyle();
            System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle4 = new System.Windows.Forms.DataGridViewCellStyle();
            System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle5 = new System.Windows.Forms.DataGridViewCellStyle();
            System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle6 = new System.Windows.Forms.DataGridViewCellStyle();
            this.grpThongTin = new System.Windows.Forms.GroupBox();
            this.lblMaKH = new System.Windows.Forms.Label();
            this.txtMaKH = new System.Windows.Forms.TextBox();
            this.lblTenKH = new System.Windows.Forms.Label();
            this.txtTenKH = new System.Windows.Forms.TextBox();
            this.lblDienThoai = new System.Windows.Forms.Label();
            this.txtDienThoai = new System.Windows.Forms.TextBox();
            this.pnlDiem = new System.Windows.Forms.Panel();
            this.lblDiemTieuDe = new System.Windows.Forms.Label();
            this.lblDiem = new System.Windows.Forms.Label();
            this.lblNgayDangKy = new System.Windows.Forms.Label();
            this.btnThem = new System.Windows.Forms.Button();
            this.btnSua = new System.Windows.Forms.Button();
            this.btnXoa = new System.Windows.Forms.Button();
            this.btnLamMoi = new System.Windows.Forms.Button();
            this.grpTimKiem = new System.Windows.Forms.GroupBox();
            this.txtTim = new System.Windows.Forms.TextBox();
            this.lblSapXep = new System.Windows.Forms.Label();
            this.cboSapXep = new System.Windows.Forms.ComboBox();
            this.btnTim = new System.Windows.Forms.Button();
            this.dgvKhachHang = new System.Windows.Forms.DataGridView();
            this.colMaKH = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colTenKH = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colDienThoai = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colDiemTichLuy = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colSoLanMua = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colNgayDangKy = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.lblHoaDonGanDay = new System.Windows.Forms.Label();
            this.dgvHoaDonKH = new System.Windows.Forms.DataGridView();
            this.colHDMa = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colHDNgay = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colHDHinhThuc = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colHDTong = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colHDTrangThai = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.grpThongTin.SuspendLayout();
            this.pnlDiem.SuspendLayout();
            this.grpTimKiem.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dgvKhachHang)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.dgvHoaDonKH)).BeginInit();
            this.SuspendLayout();
            // 
            // grpThongTin
            // 
            this.grpThongTin.Controls.Add(this.lblMaKH);
            this.grpThongTin.Controls.Add(this.txtMaKH);
            this.grpThongTin.Controls.Add(this.lblTenKH);
            this.grpThongTin.Controls.Add(this.txtTenKH);
            this.grpThongTin.Controls.Add(this.lblDienThoai);
            this.grpThongTin.Controls.Add(this.txtDienThoai);
            this.grpThongTin.Controls.Add(this.pnlDiem);
            this.grpThongTin.Controls.Add(this.btnThem);
            this.grpThongTin.Controls.Add(this.btnSua);
            this.grpThongTin.Controls.Add(this.btnXoa);
            this.grpThongTin.Controls.Add(this.btnLamMoi);
            this.grpThongTin.Location = new System.Drawing.Point(16, 10);
            this.grpThongTin.Size = new System.Drawing.Size(330, 527);
            this.grpThongTin.Name = "grpThongTin";
            this.grpThongTin.Text = "Thông tin khách hàng";
            this.grpThongTin.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point);
            this.grpThongTin.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(31)))), ((int)(((byte)(58)))), ((int)(((byte)(52)))));
            this.grpThongTin.BackColor = System.Drawing.Color.White;
            // 
            // lblMaKH
            // 
            this.lblMaKH.Location = new System.Drawing.Point(14, 34);
            this.lblMaKH.Name = "lblMaKH";
            this.lblMaKH.Text = "Mã KH";
            this.lblMaKH.AutoSize = true;
            this.lblMaKH.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point);
            this.lblMaKH.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(31)))), ((int)(((byte)(58)))), ((int)(((byte)(52)))));
            // 
            // txtMaKH
            // 
            this.txtMaKH.Size = new System.Drawing.Size(206, 27);
            this.txtMaKH.Name = "txtMaKH";
            this.txtMaKH.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.txtMaKH.ReadOnly = true;
            this.txtMaKH.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(238)))), ((int)(((byte)(243)))), ((int)(((byte)(240)))));
            this.txtMaKH.TabStop = false;
            this.txtMaKH.Location = new System.Drawing.Point(110, 30);
            this.txtMaKH.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point);
            // 
            // lblTenKH
            // 
            this.lblTenKH.Location = new System.Drawing.Point(14, 76);
            this.lblTenKH.Name = "lblTenKH";
            this.lblTenKH.Text = "Họ và tên *";
            this.lblTenKH.AutoSize = true;
            this.lblTenKH.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point);
            this.lblTenKH.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(31)))), ((int)(((byte)(58)))), ((int)(((byte)(52)))));
            // 
            // txtTenKH
            // 
            this.txtTenKH.Size = new System.Drawing.Size(206, 27);
            this.txtTenKH.Name = "txtTenKH";
            this.txtTenKH.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.txtTenKH.MaxLength = 50;
            this.txtTenKH.Location = new System.Drawing.Point(110, 72);
            this.txtTenKH.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point);
            // 
            // lblDienThoai
            // 
            this.lblDienThoai.Location = new System.Drawing.Point(14, 118);
            this.lblDienThoai.Name = "lblDienThoai";
            this.lblDienThoai.Text = "Điện thoại *";
            this.lblDienThoai.AutoSize = true;
            this.lblDienThoai.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point);
            this.lblDienThoai.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(31)))), ((int)(((byte)(58)))), ((int)(((byte)(52)))));
            // 
            // txtDienThoai
            // 
            this.txtDienThoai.Size = new System.Drawing.Size(206, 27);
            this.txtDienThoai.Name = "txtDienThoai";
            this.txtDienThoai.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.txtDienThoai.MaxLength = 10;
            this.txtDienThoai.Location = new System.Drawing.Point(110, 114);
            this.txtDienThoai.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point);
            //
            // pnlDiem
            // 
            this.pnlDiem.Controls.Add(this.lblDiemTieuDe);
            this.pnlDiem.Controls.Add(this.lblDiem);
            this.pnlDiem.Controls.Add(this.lblNgayDangKy);
            this.pnlDiem.Location = new System.Drawing.Point(14, 162);
            this.pnlDiem.Size = new System.Drawing.Size(302, 96);
            this.pnlDiem.Name = "pnlDiem";
            this.pnlDiem.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(240)))), ((int)(((byte)(245)))), ((int)(((byte)(242)))));
            this.pnlDiem.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.pnlDiem.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point);
            // 
            // lblDiemTieuDe
            // 
            this.lblDiemTieuDe.Location = new System.Drawing.Point(10, 8);
            this.lblDiemTieuDe.Name = "lblDiemTieuDe";
            this.lblDiemTieuDe.Text = "Điểm tích lũy";
            this.lblDiemTieuDe.AutoSize = true;
            this.lblDiemTieuDe.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point);
            this.lblDiemTieuDe.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(96)))), ((int)(((byte)(112)))), ((int)(((byte)(106)))));
            // 
            // lblDiem
            // 
            this.lblDiem.Location = new System.Drawing.Point(8, 28);
            this.lblDiem.Name = "lblDiem";
            this.lblDiem.Text = "0";
            this.lblDiem.AutoSize = true;
            this.lblDiem.Font = new System.Drawing.Font("Segoe UI", 22F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point);
            this.lblDiem.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(31)))), ((int)(((byte)(58)))), ((int)(((byte)(52)))));
            // 
            // lblNgayDangKy
            // 
            this.lblNgayDangKy.Location = new System.Drawing.Point(10, 72);
            this.lblNgayDangKy.Name = "lblNgayDangKy";
            this.lblNgayDangKy.Text = "Ngày đăng ký: —";
            this.lblNgayDangKy.AutoSize = true;
            this.lblNgayDangKy.Font = new System.Drawing.Font("Segoe UI", 8.5F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point);
            this.lblNgayDangKy.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(96)))), ((int)(((byte)(112)))), ((int)(((byte)(106)))));
            //
            // btnThem
            // 
            this.btnThem.Location = new System.Drawing.Point(14, 278);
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
            this.btnSua.Location = new System.Drawing.Point(170, 278);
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
            // btnXoa
            // 
            this.btnXoa.Location = new System.Drawing.Point(14, 320);
            this.btnXoa.Size = new System.Drawing.Size(146, 34);
            this.btnXoa.Name = "btnXoa";
            this.btnXoa.Text = "Xóa";
            this.btnXoa.BackColor = System.Drawing.Color.White;
            this.btnXoa.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(166)))), ((int)(((byte)(61)))), ((int)(((byte)(42)))));
            this.btnXoa.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnXoa.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnXoa.UseVisualStyleBackColor = false;
            this.btnXoa.FlatAppearance.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(224)))), ((int)(((byte)(122)))), ((int)(((byte)(95)))));
            this.btnXoa.FlatAppearance.BorderSize = 1;
            this.btnXoa.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point);
            this.btnXoa.Click += new System.EventHandler(this.btnXoa_Click);
            // 
            // btnLamMoi
            // 
            this.btnLamMoi.Location = new System.Drawing.Point(170, 320);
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
            // grpTimKiem
            // 
            this.grpTimKiem.Controls.Add(this.txtTim);
            this.grpTimKiem.Controls.Add(this.lblSapXep);
            this.grpTimKiem.Controls.Add(this.cboSapXep);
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
            this.txtTim.Size = new System.Drawing.Size(300, 27);
            this.txtTim.Name = "txtTim";
            this.txtTim.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.txtTim.PlaceholderText = "Nhập số điện thoại hoặc tên khách…";
            this.txtTim.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point);
            // 
            // lblSapXep
            // 
            this.lblSapXep.Location = new System.Drawing.Point(330, 31);
            this.lblSapXep.Name = "lblSapXep";
            this.lblSapXep.Text = "Sắp xếp:";
            this.lblSapXep.AutoSize = true;
            this.lblSapXep.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point);
            this.lblSapXep.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(31)))), ((int)(((byte)(58)))), ((int)(((byte)(52)))));
            // 
            // cboSapXep
            // 
            this.cboSapXep.Items.AddRange(new object[] {
            "Điểm cao nhất",
            "Mới đăng ký",
            "Tên A – Z"});
            this.cboSapXep.Location = new System.Drawing.Point(394, 26);
            this.cboSapXep.Size = new System.Drawing.Size(150, 28);
            this.cboSapXep.Name = "cboSapXep";
            this.cboSapXep.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cboSapXep.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.cboSapXep.FormattingEnabled = true;
            this.cboSapXep.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point);
            // 
            // btnTim
            // 
            this.btnTim.Location = new System.Drawing.Point(622, 24);
            this.btnTim.Size = new System.Drawing.Size(88, 32);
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
            // dgvKhachHang
            // 
            this.dgvKhachHang.Columns.AddRange(new System.Windows.Forms.DataGridViewColumn[] {
            this.colMaKH,
            this.colTenKH,
            this.colDienThoai,
            this.colDiemTichLuy,
            this.colSoLanMua,
            this.colNgayDangKy});
            this.dgvKhachHang.Location = new System.Drawing.Point(362, 88);
            this.dgvKhachHang.Size = new System.Drawing.Size(722, 248);
            this.dgvKhachHang.Name = "dgvKhachHang";
            this.dgvKhachHang.AllowUserToAddRows = false;
            this.dgvKhachHang.AllowUserToDeleteRows = false;
            this.dgvKhachHang.AllowUserToResizeRows = false;
            this.dgvKhachHang.ReadOnly = true;
            this.dgvKhachHang.MultiSelect = false;
            this.dgvKhachHang.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;
            this.dgvKhachHang.BackgroundColor = System.Drawing.Color.White;
            this.dgvKhachHang.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.dgvKhachHang.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.DisableResizing;
            this.dgvKhachHang.ColumnHeadersHeight = 34;
            this.dgvKhachHang.RowHeadersWidth = 24;
            this.dgvKhachHang.AutoSizeColumnsMode = System.Windows.Forms.DataGridViewAutoSizeColumnsMode.Fill;
            this.dgvKhachHang.RowTemplate.Height = 30;
            this.dgvKhachHang.SelectionChanged += new System.EventHandler(this.dgvKhachHang_SelectionChanged);
            // 
            // colMaKH
            // 
            this.colMaKH.DataPropertyName = "MaKH";
            this.colMaKH.FillWeight = 62F;
            this.colMaKH.HeaderText = "Mã KH";
            this.colMaKH.Name = "colMaKH";
            this.colMaKH.ReadOnly = true;
            this.colMaKH.SortMode = System.Windows.Forms.DataGridViewColumnSortMode.NotSortable;
            // 
            // colTenKH
            // 
            this.colTenKH.DataPropertyName = "TenKH";
            this.colTenKH.FillWeight = 160F;
            this.colTenKH.HeaderText = "Họ và tên";
            this.colTenKH.Name = "colTenKH";
            this.colTenKH.ReadOnly = true;
            this.colTenKH.SortMode = System.Windows.Forms.DataGridViewColumnSortMode.NotSortable;
            // 
            // colDienThoai
            // 
            this.colDienThoai.DataPropertyName = "DienThoai";
            this.colDienThoai.FillWeight = 100F;
            this.colDienThoai.HeaderText = "Điện thoại";
            this.colDienThoai.Name = "colDienThoai";
            this.colDienThoai.ReadOnly = true;
            this.colDienThoai.SortMode = System.Windows.Forms.DataGridViewColumnSortMode.NotSortable;
            // 
            // colDiemTichLuy
            // 
            dataGridViewCellStyle1.Format = "N0";
            dataGridViewCellStyle1.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleRight;
            this.colDiemTichLuy.DefaultCellStyle = dataGridViewCellStyle1;
            this.colDiemTichLuy.DataPropertyName = "DiemTichLuy";
            this.colDiemTichLuy.FillWeight = 90F;
            this.colDiemTichLuy.HeaderText = "Điểm tích lũy";
            this.colDiemTichLuy.Name = "colDiemTichLuy";
            this.colDiemTichLuy.ReadOnly = true;
            this.colDiemTichLuy.SortMode = System.Windows.Forms.DataGridViewColumnSortMode.NotSortable;
            // 
            // colSoLanMua
            // 
            dataGridViewCellStyle2.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleRight;
            this.colSoLanMua.DefaultCellStyle = dataGridViewCellStyle2;
            this.colSoLanMua.DataPropertyName = "SoLanMua";
            this.colSoLanMua.FillWeight = 80F;
            this.colSoLanMua.HeaderText = "Số lần mua";
            this.colSoLanMua.Name = "colSoLanMua";
            this.colSoLanMua.ReadOnly = true;
            this.colSoLanMua.SortMode = System.Windows.Forms.DataGridViewColumnSortMode.NotSortable;
            // 
            // colNgayDangKy
            // 
            dataGridViewCellStyle3.Format = "dd/MM/yyyy";
            this.colNgayDangKy.DefaultCellStyle = dataGridViewCellStyle3;
            this.colNgayDangKy.DataPropertyName = "NgayDangKy";
            this.colNgayDangKy.FillWeight = 92F;
            this.colNgayDangKy.HeaderText = "Ngày đăng ký";
            this.colNgayDangKy.Name = "colNgayDangKy";
            this.colNgayDangKy.ReadOnly = true;
            this.colNgayDangKy.SortMode = System.Windows.Forms.DataGridViewColumnSortMode.NotSortable;
            // 
            // lblHoaDonGanDay
            // 
            this.lblHoaDonGanDay.Location = new System.Drawing.Point(362, 346);
            this.lblHoaDonGanDay.Name = "lblHoaDonGanDay";
            this.lblHoaDonGanDay.Text = "Hóa đơn gần đây của khách";
            this.lblHoaDonGanDay.AutoSize = true;
            this.lblHoaDonGanDay.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point);
            this.lblHoaDonGanDay.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(31)))), ((int)(((byte)(58)))), ((int)(((byte)(52)))));
            // 
            // dgvHoaDonKH
            // 
            this.dgvHoaDonKH.Columns.AddRange(new System.Windows.Forms.DataGridViewColumn[] {
            this.colHDMa,
            this.colHDNgay,
            this.colHDHinhThuc,
            this.colHDTong,
            this.colHDTrangThai});
            this.dgvHoaDonKH.Location = new System.Drawing.Point(362, 372);
            this.dgvHoaDonKH.Size = new System.Drawing.Size(722, 165);
            this.dgvHoaDonKH.Name = "dgvHoaDonKH";
            this.dgvHoaDonKH.AllowUserToAddRows = false;
            this.dgvHoaDonKH.AllowUserToDeleteRows = false;
            this.dgvHoaDonKH.AllowUserToResizeRows = false;
            this.dgvHoaDonKH.ReadOnly = true;
            this.dgvHoaDonKH.MultiSelect = false;
            this.dgvHoaDonKH.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;
            this.dgvHoaDonKH.BackgroundColor = System.Drawing.Color.White;
            this.dgvHoaDonKH.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.dgvHoaDonKH.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.DisableResizing;
            this.dgvHoaDonKH.ColumnHeadersHeight = 34;
            this.dgvHoaDonKH.RowHeadersWidth = 24;
            this.dgvHoaDonKH.AutoSizeColumnsMode = System.Windows.Forms.DataGridViewAutoSizeColumnsMode.Fill;
            this.dgvHoaDonKH.RowTemplate.Height = 30;
            this.dgvHoaDonKH.RowHeadersVisible = false;
            // 
            // colHDMa
            // 
            dataGridViewCellStyle4.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point);
            this.colHDMa.DefaultCellStyle = dataGridViewCellStyle4;
            this.colHDMa.DataPropertyName = "MaHD";
            this.colHDMa.FillWeight = 90F;
            this.colHDMa.HeaderText = "Mã HĐ";
            this.colHDMa.Name = "colHDMa";
            this.colHDMa.ReadOnly = true;
            this.colHDMa.SortMode = System.Windows.Forms.DataGridViewColumnSortMode.NotSortable;
            // 
            // colHDNgay
            // 
            dataGridViewCellStyle5.Format = "dd/MM/yyyy HH:mm";
            this.colHDNgay.DefaultCellStyle = dataGridViewCellStyle5;
            this.colHDNgay.DataPropertyName = "NgayLap";
            this.colHDNgay.FillWeight = 120F;
            this.colHDNgay.HeaderText = "Ngày lập";
            this.colHDNgay.Name = "colHDNgay";
            this.colHDNgay.ReadOnly = true;
            this.colHDNgay.SortMode = System.Windows.Forms.DataGridViewColumnSortMode.NotSortable;
            // 
            // colHDHinhThuc
            // 
            this.colHDHinhThuc.DataPropertyName = "HinhThuc";
            this.colHDHinhThuc.FillWeight = 80F;
            this.colHDHinhThuc.HeaderText = "Hình thức";
            this.colHDHinhThuc.Name = "colHDHinhThuc";
            this.colHDHinhThuc.ReadOnly = true;
            this.colHDHinhThuc.SortMode = System.Windows.Forms.DataGridViewColumnSortMode.NotSortable;
            // 
            // colHDTong
            // 
            dataGridViewCellStyle6.Format = "N0";
            dataGridViewCellStyle6.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleRight;
            this.colHDTong.DefaultCellStyle = dataGridViewCellStyle6;
            this.colHDTong.DataPropertyName = "TongTien";
            this.colHDTong.FillWeight = 90F;
            this.colHDTong.HeaderText = "Tổng tiền";
            this.colHDTong.Name = "colHDTong";
            this.colHDTong.ReadOnly = true;
            this.colHDTong.SortMode = System.Windows.Forms.DataGridViewColumnSortMode.NotSortable;
            // 
            // colHDTrangThai
            // 
            this.colHDTrangThai.DataPropertyName = "TrangThai";
            this.colHDTrangThai.FillWeight = 110F;
            this.colHDTrangThai.HeaderText = "Trạng thái";
            this.colHDTrangThai.Name = "colHDTrangThai";
            this.colHDTrangThai.ReadOnly = true;
            this.colHDTrangThai.SortMode = System.Windows.Forms.DataGridViewColumnSortMode.NotSortable;
            // 
            // FrmKhachHang
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(96F, 96F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Dpi;
            this.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(244)))), ((int)(((byte)(247)))), ((int)(((byte)(245)))));
            this.ClientSize = new System.Drawing.Size(1100, 557);
            this.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point);
            this.Text = "Khách hàng";
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.None;
            this.Controls.Add(this.grpThongTin);
            this.Controls.Add(this.grpTimKiem);
            this.Controls.Add(this.dgvKhachHang);
            this.Controls.Add(this.lblHoaDonGanDay);
            this.Controls.Add(this.dgvHoaDonKH);
            this.Name = "FrmKhachHang";
            this.Load += new System.EventHandler(this.FrmKhachHang_Load);
            ((System.ComponentModel.ISupportInitialize)(this.dgvHoaDonKH)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.dgvKhachHang)).EndInit();
            this.grpTimKiem.ResumeLayout(false);
            this.grpTimKiem.PerformLayout();
            this.pnlDiem.ResumeLayout(false);
            this.pnlDiem.PerformLayout();
            this.grpThongTin.ResumeLayout(false);
            this.grpThongTin.PerformLayout();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.GroupBox grpThongTin;
        private System.Windows.Forms.Label lblMaKH;
        private System.Windows.Forms.TextBox txtMaKH;
        private System.Windows.Forms.Label lblTenKH;
        private System.Windows.Forms.TextBox txtTenKH;
        private System.Windows.Forms.Label lblDienThoai;
        private System.Windows.Forms.TextBox txtDienThoai;
        private System.Windows.Forms.Panel pnlDiem;
        private System.Windows.Forms.Label lblDiemTieuDe;
        private System.Windows.Forms.Label lblDiem;
        private System.Windows.Forms.Label lblNgayDangKy;
        private System.Windows.Forms.Button btnThem;
        private System.Windows.Forms.Button btnSua;
        private System.Windows.Forms.Button btnXoa;
        private System.Windows.Forms.Button btnLamMoi;
        private System.Windows.Forms.GroupBox grpTimKiem;
        private System.Windows.Forms.TextBox txtTim;
        private System.Windows.Forms.Label lblSapXep;
        private System.Windows.Forms.ComboBox cboSapXep;
        private System.Windows.Forms.Button btnTim;
        private System.Windows.Forms.DataGridView dgvKhachHang;
        private System.Windows.Forms.DataGridViewTextBoxColumn colMaKH;
        private System.Windows.Forms.DataGridViewTextBoxColumn colTenKH;
        private System.Windows.Forms.DataGridViewTextBoxColumn colDienThoai;
        private System.Windows.Forms.DataGridViewTextBoxColumn colDiemTichLuy;
        private System.Windows.Forms.DataGridViewTextBoxColumn colSoLanMua;
        private System.Windows.Forms.DataGridViewTextBoxColumn colNgayDangKy;
        private System.Windows.Forms.Label lblHoaDonGanDay;
        private System.Windows.Forms.DataGridView dgvHoaDonKH;
        private System.Windows.Forms.DataGridViewTextBoxColumn colHDMa;
        private System.Windows.Forms.DataGridViewTextBoxColumn colHDNgay;
        private System.Windows.Forms.DataGridViewTextBoxColumn colHDHinhThuc;
        private System.Windows.Forms.DataGridViewTextBoxColumn colHDTong;
        private System.Windows.Forms.DataGridViewTextBoxColumn colHDTrangThai;
    }
}
