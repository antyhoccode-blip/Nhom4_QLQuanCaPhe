namespace QLQuanCaPhe.GUI
{
    partial class FrmThanhToan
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
            System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle4 = new System.Windows.Forms.DataGridViewCellStyle();
            System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle5 = new System.Windows.Forms.DataGridViewCellStyle();
            System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle6 = new System.Windows.Forms.DataGridViewCellStyle();
            grpHoaDon = new System.Windows.Forms.GroupBox();
            lblMaHD = new System.Windows.Forms.Label();
            lblBanHinhThuc = new System.Windows.Forms.Label();
            dgvChiTiet = new System.Windows.Forms.DataGridView();
            colTenMon = new System.Windows.Forms.DataGridViewTextBoxColumn();
            colSoLuong = new System.Windows.Forms.DataGridViewTextBoxColumn();
            colDonGia = new System.Windows.Forms.DataGridViewTextBoxColumn();
            colThanhTien = new System.Windows.Forms.DataGridViewTextBoxColumn();
            lblKTamTinh = new System.Windows.Forms.Label();
            lblTamTinh = new System.Windows.Forms.Label();
            lblKGiamGia = new System.Windows.Forms.Label();
            txtGiamGia = new System.Windows.Forms.TextBox();
            lblKCanTra = new System.Windows.Forms.Label();
            lblCanTra = new System.Windows.Forms.Label();
            lblDiemDuKien = new System.Windows.Forms.Label();
            grpKhach = new System.Windows.Forms.GroupBox();
            txtSDT = new System.Windows.Forms.TextBox();
            btnTraCuu = new System.Windows.Forms.Button();
            lblKhach = new System.Windows.Forms.Label();
            grpPhuongThuc = new System.Windows.Forms.GroupBox();
            rdoTienMat = new System.Windows.Forms.RadioButton();
            rdoVietQR = new System.Windows.Forms.RadioButton();
            pnlTienMat = new System.Windows.Forms.Panel();
            lblKTienDua = new System.Windows.Forms.Label();
            txtTienKhachDua = new System.Windows.Forms.TextBox();
            btnVuaDu = new System.Windows.Forms.Button();
            btn50 = new System.Windows.Forms.Button();
            btn100 = new System.Windows.Forms.Button();
            btn200 = new System.Windows.Forms.Button();
            btn500 = new System.Windows.Forms.Button();
            lblKTienThua = new System.Windows.Forms.Label();
            lblTienThua = new System.Windows.Forms.Label();
            pnlVietQR = new System.Windows.Forms.Panel();
            picQR = new System.Windows.Forms.PictureBox();
            lblQRGhiChu = new System.Windows.Forms.Label();
            btnTaoQR = new System.Windows.Forms.Button();
            chkInHoaDon = new System.Windows.Forms.CheckBox();
            btnQuayLai = new System.Windows.Forms.Button();
            btnXacNhan = new System.Windows.Forms.Button();
            grpHoaDon.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)dgvChiTiet).BeginInit();
            grpKhach.SuspendLayout();
            grpPhuongThuc.SuspendLayout();
            pnlTienMat.SuspendLayout();
            pnlVietQR.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)picQR).BeginInit();
            SuspendLayout();
            // 
            // grpHoaDon
            // 
            grpHoaDon.BackColor = System.Drawing.Color.White;
            grpHoaDon.Controls.Add(lblMaHD);
            grpHoaDon.Controls.Add(lblBanHinhThuc);
            grpHoaDon.Controls.Add(dgvChiTiet);
            grpHoaDon.Controls.Add(lblKTamTinh);
            grpHoaDon.Controls.Add(lblTamTinh);
            grpHoaDon.Controls.Add(lblKGiamGia);
            grpHoaDon.Controls.Add(txtGiamGia);
            grpHoaDon.Controls.Add(lblKCanTra);
            grpHoaDon.Controls.Add(lblCanTra);
            grpHoaDon.Controls.Add(lblDiemDuKien);
            grpHoaDon.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Bold);
            grpHoaDon.ForeColor = System.Drawing.Color.FromArgb(31, 58, 52);
            grpHoaDon.Location = new System.Drawing.Point(16, 12);
            grpHoaDon.Name = "grpHoaDon";
            grpHoaDon.Size = new System.Drawing.Size(370, 486);
            grpHoaDon.TabIndex = 0;
            grpHoaDon.TabStop = false;
            grpHoaDon.Text = "Hóa đơn";
            // 
            // lblMaHD
            // 
            lblMaHD.AutoSize = true;
            lblMaHD.Font = new System.Drawing.Font("Segoe UI", 11F, System.Drawing.FontStyle.Bold);
            lblMaHD.ForeColor = System.Drawing.Color.FromArgb(31, 58, 52);
            lblMaHD.Location = new System.Drawing.Point(14, 26);
            lblMaHD.Name = "lblMaHD";
            lblMaHD.Size = new System.Drawing.Size(41, 25);
            lblMaHD.TabIndex = 0;
            lblMaHD.Text = "HD";
            // 
            // lblBanHinhThuc
            // 
            lblBanHinhThuc.AutoSize = false;
            lblBanHinhThuc.AutoEllipsis = true;
            lblBanHinhThuc.Font = new System.Drawing.Font("Segoe UI", 9F);
            lblBanHinhThuc.ForeColor = System.Drawing.Color.FromArgb(96, 112, 106);
            lblBanHinhThuc.Location = new System.Drawing.Point(14, 50);
            lblBanHinhThuc.Name = "lblBanHinhThuc";
            lblBanHinhThuc.Size = new System.Drawing.Size(342, 22);
            lblBanHinhThuc.TabIndex = 1;
            // 
            // dgvChiTiet
            // 
            dgvChiTiet.AllowUserToAddRows = false;
            dgvChiTiet.AllowUserToDeleteRows = false;
            dgvChiTiet.AllowUserToResizeRows = false;
            dgvChiTiet.AutoSizeColumnsMode = System.Windows.Forms.DataGridViewAutoSizeColumnsMode.Fill;
            dgvChiTiet.BackgroundColor = System.Drawing.Color.White;
            dgvChiTiet.ColumnHeadersHeight = 34;
            dgvChiTiet.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.DisableResizing;
            dgvChiTiet.Columns.AddRange(new System.Windows.Forms.DataGridViewColumn[] { colTenMon, colSoLuong, colDonGia, colThanhTien });
            dgvChiTiet.Font = new System.Drawing.Font("Segoe UI", 10F);
            dgvChiTiet.Location = new System.Drawing.Point(14, 76);
            dgvChiTiet.MultiSelect = false;
            dgvChiTiet.Name = "dgvChiTiet";
            dgvChiTiet.ReadOnly = true;
            dgvChiTiet.RowHeadersVisible = false;
            dgvChiTiet.RowHeadersWidth = 24;
            dgvChiTiet.RowTemplate.Height = 30;
            dgvChiTiet.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;
            dgvChiTiet.Size = new System.Drawing.Size(342, 250);
            dgvChiTiet.TabIndex = 2;
            // 
            // colTenMon
            // 
            colTenMon.DataPropertyName = "TenMon";
            colTenMon.FillWeight = 160F;
            colTenMon.HeaderText = "Tên món";
            colTenMon.MinimumWidth = 6;
            colTenMon.Name = "colTenMon";
            colTenMon.ReadOnly = true;
            colTenMon.SortMode = System.Windows.Forms.DataGridViewColumnSortMode.NotSortable;
            // 
            // colSoLuong
            // 
            colSoLuong.DataPropertyName = "SoLuong";
            dataGridViewCellStyle4.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleCenter;
            colSoLuong.DefaultCellStyle = dataGridViewCellStyle4;
            colSoLuong.FillWeight = 38F;
            colSoLuong.HeaderText = "SL";
            colSoLuong.MinimumWidth = 6;
            colSoLuong.Name = "colSoLuong";
            colSoLuong.ReadOnly = true;
            colSoLuong.SortMode = System.Windows.Forms.DataGridViewColumnSortMode.NotSortable;
            // 
            // colDonGia
            // 
            colDonGia.DataPropertyName = "DonGia";
            dataGridViewCellStyle5.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleRight;
            dataGridViewCellStyle5.Format = "N0";
            colDonGia.DefaultCellStyle = dataGridViewCellStyle5;
            colDonGia.FillWeight = 72F;
            colDonGia.HeaderText = "Đơn giá";
            colDonGia.MinimumWidth = 6;
            colDonGia.Name = "colDonGia";
            colDonGia.ReadOnly = true;
            colDonGia.SortMode = System.Windows.Forms.DataGridViewColumnSortMode.NotSortable;
            // 
            // colThanhTien
            // 
            colThanhTien.DataPropertyName = "ThanhTien";
            dataGridViewCellStyle6.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleRight;
            dataGridViewCellStyle6.Format = "N0";
            colThanhTien.DefaultCellStyle = dataGridViewCellStyle6;
            colThanhTien.FillWeight = 82F;
            colThanhTien.HeaderText = "Thành tiền";
            colThanhTien.MinimumWidth = 6;
            colThanhTien.Name = "colThanhTien";
            colThanhTien.ReadOnly = true;
            colThanhTien.SortMode = System.Windows.Forms.DataGridViewColumnSortMode.NotSortable;
            // 
            // lblKTamTinh
            // 
            lblKTamTinh.AutoSize = true;
            lblKTamTinh.Font = new System.Drawing.Font("Segoe UI", 10F);
            lblKTamTinh.ForeColor = System.Drawing.Color.FromArgb(31, 58, 52);
            lblKTamTinh.Location = new System.Drawing.Point(14, 342);
            lblKTamTinh.Name = "lblKTamTinh";
            lblKTamTinh.Size = new System.Drawing.Size(127, 23);
            lblKTamTinh.TabIndex = 3;
            lblKTamTinh.Text = "Tổng tiền hàng";
            // 
            // lblTamTinh
            // 
            lblTamTinh.Font = new System.Drawing.Font("Segoe UI", 10F);
            lblTamTinh.ForeColor = System.Drawing.Color.FromArgb(31, 58, 52);
            lblTamTinh.Location = new System.Drawing.Point(196, 340);
            lblTamTinh.Name = "lblTamTinh";
            lblTamTinh.Size = new System.Drawing.Size(160, 22);
            lblTamTinh.TabIndex = 4;
            lblTamTinh.Text = "0 đ";
            lblTamTinh.TextAlign = System.Drawing.ContentAlignment.MiddleRight;
            // 
            // lblKGiamGia
            // 
            lblKGiamGia.AutoSize = true;
            lblKGiamGia.Font = new System.Drawing.Font("Segoe UI", 10F);
            lblKGiamGia.ForeColor = System.Drawing.Color.FromArgb(31, 58, 52);
            lblKGiamGia.Location = new System.Drawing.Point(14, 376);
            lblKGiamGia.Name = "lblKGiamGia";
            lblKGiamGia.Size = new System.Drawing.Size(133, 23);
            lblKGiamGia.TabIndex = 5;
            lblKGiamGia.Text = "Giảm giá (đồng)";
            // 
            // txtGiamGia
            // 
            txtGiamGia.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            txtGiamGia.Font = new System.Drawing.Font("Segoe UI", 10F);
            txtGiamGia.Location = new System.Drawing.Point(236, 372);
            txtGiamGia.Name = "txtGiamGia";
            txtGiamGia.Size = new System.Drawing.Size(120, 30);
            txtGiamGia.TabIndex = 6;
            txtGiamGia.TextAlign = System.Windows.Forms.HorizontalAlignment.Right;
            txtGiamGia.TextChanged += txtGiamGia_TextChanged;
            // 
            // lblKCanTra
            // 
            lblKCanTra.AutoSize = false;
            lblKCanTra.Font = new System.Drawing.Font("Segoe UI", 11F, System.Drawing.FontStyle.Bold);
            lblKCanTra.ForeColor = System.Drawing.Color.FromArgb(31, 58, 52);
            lblKCanTra.Location = new System.Drawing.Point(14, 418);
            lblKCanTra.Name = "lblKCanTra";
            lblKCanTra.Size = new System.Drawing.Size(131, 25);
            lblKCanTra.TabIndex = 7;
            lblKCanTra.Text = "Khách cần trả";
            // 
            // lblCanTra
            // 
            lblCanTra.Font = new System.Drawing.Font("Segoe UI", 16F, System.Drawing.FontStyle.Bold);
            lblCanTra.ForeColor = System.Drawing.Color.FromArgb(31, 58, 52);
            lblCanTra.Location = new System.Drawing.Point(151, 410);
            lblCanTra.Name = "lblCanTra";
            lblCanTra.Size = new System.Drawing.Size(205, 34);
            lblCanTra.TabIndex = 8;
            lblCanTra.Text = "0 đ";
            lblCanTra.TextAlign = System.Drawing.ContentAlignment.MiddleRight;
            // 
            // lblDiemDuKien
            // 
            lblDiemDuKien.Font = new System.Drawing.Font("Segoe UI", 9F);
            lblDiemDuKien.ForeColor = System.Drawing.Color.FromArgb(96, 112, 106);
            lblDiemDuKien.Location = new System.Drawing.Point(14, 452);
            lblDiemDuKien.Name = "lblDiemDuKien";
            lblDiemDuKien.Size = new System.Drawing.Size(342, 22);
            lblDiemDuKien.TabIndex = 9;
            // 
            // grpKhach
            // 
            grpKhach.BackColor = System.Drawing.Color.White;
            grpKhach.Controls.Add(txtSDT);
            grpKhach.Controls.Add(btnTraCuu);
            grpKhach.Controls.Add(lblKhach);
            grpKhach.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Bold);
            grpKhach.ForeColor = System.Drawing.Color.FromArgb(31, 58, 52);
            grpKhach.Location = new System.Drawing.Point(398, 12);
            grpKhach.Name = "grpKhach";
            grpKhach.Size = new System.Drawing.Size(366, 106);
            grpKhach.TabIndex = 1;
            grpKhach.TabStop = false;
            grpKhach.Text = "Khách thành viên";
            // 
            // txtSDT
            // 
            txtSDT.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            txtSDT.Font = new System.Drawing.Font("Segoe UI", 10F);
            txtSDT.Location = new System.Drawing.Point(14, 30);
            txtSDT.MaxLength = 10;
            txtSDT.Name = "txtSDT";
            txtSDT.PlaceholderText = "Số điện thoại thành viên";
            txtSDT.Size = new System.Drawing.Size(200, 30);
            txtSDT.TabIndex = 0;
            txtSDT.TextChanged += txtSDT_TextChanged;
            // 
            // btnTraCuu
            // 
            btnTraCuu.BackColor = System.Drawing.Color.White;
            btnTraCuu.Cursor = System.Windows.Forms.Cursors.Hand;
            btnTraCuu.FlatAppearance.BorderColor = System.Drawing.Color.FromArgb(220, 231, 225);
            btnTraCuu.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            btnTraCuu.Font = new System.Drawing.Font("Segoe UI", 10F);
            btnTraCuu.ForeColor = System.Drawing.Color.FromArgb(31, 58, 52);
            btnTraCuu.Location = new System.Drawing.Point(222, 28);
            btnTraCuu.Name = "btnTraCuu";
            btnTraCuu.Size = new System.Drawing.Size(130, 31);
            btnTraCuu.TabIndex = 1;
            btnTraCuu.Text = "Tra cứu";
            btnTraCuu.UseVisualStyleBackColor = false;
            btnTraCuu.Click += btnTraCuu_Click;
            // 
            // lblKhach
            // 
            lblKhach.Font = new System.Drawing.Font("Segoe UI", 9.5F);
            lblKhach.ForeColor = System.Drawing.Color.FromArgb(96, 112, 106);
            lblKhach.Location = new System.Drawing.Point(14, 62);
            lblKhach.Name = "lblKhach";
            lblKhach.Size = new System.Drawing.Size(338, 40);
            lblKhach.AutoEllipsis = true;
            lblKhach.TabIndex = 2;
            lblKhach.Text = "Khách lẻ – không tích điểm";
            // 
            // grpPhuongThuc
            // 
            grpPhuongThuc.BackColor = System.Drawing.Color.White;
            grpPhuongThuc.Controls.Add(rdoTienMat);
            grpPhuongThuc.Controls.Add(rdoVietQR);
            grpPhuongThuc.Controls.Add(pnlTienMat);
            grpPhuongThuc.Controls.Add(pnlVietQR);
            grpPhuongThuc.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Bold);
            grpPhuongThuc.ForeColor = System.Drawing.Color.FromArgb(31, 58, 52);
            grpPhuongThuc.Location = new System.Drawing.Point(398, 126);
            grpPhuongThuc.Name = "grpPhuongThuc";
            grpPhuongThuc.Size = new System.Drawing.Size(366, 330);
            grpPhuongThuc.TabIndex = 2;
            grpPhuongThuc.TabStop = false;
            grpPhuongThuc.Text = "Phương thức thanh toán";
            // 
            // rdoTienMat
            // 
            rdoTienMat.AutoSize = true;
            rdoTienMat.Checked = true;
            rdoTienMat.Font = new System.Drawing.Font("Segoe UI", 10F);
            rdoTienMat.ForeColor = System.Drawing.Color.FromArgb(31, 58, 52);
            rdoTienMat.Location = new System.Drawing.Point(14, 28);
            rdoTienMat.Name = "rdoTienMat";
            rdoTienMat.Size = new System.Drawing.Size(98, 27);
            rdoTienMat.TabIndex = 0;
            rdoTienMat.TabStop = true;
            rdoTienMat.Text = "Tiền mặt";
            rdoTienMat.CheckedChanged += rdoPhuongThuc_CheckedChanged;
            // 
            // rdoVietQR
            // 
            rdoVietQR.AutoSize = true;
            rdoVietQR.Font = new System.Drawing.Font("Segoe UI", 10F);
            rdoVietQR.ForeColor = System.Drawing.Color.FromArgb(31, 58, 52);
            rdoVietQR.Location = new System.Drawing.Point(140, 28);
            rdoVietQR.Name = "rdoVietQR";
            rdoVietQR.Size = new System.Drawing.Size(209, 27);
            rdoVietQR.TabIndex = 1;
            rdoVietQR.Text = "Chuyển khoản (VietQR)";
            rdoVietQR.CheckedChanged += rdoPhuongThuc_CheckedChanged;
            // 
            // pnlTienMat
            // 
            pnlTienMat.Controls.Add(lblKTienDua);
            pnlTienMat.Controls.Add(txtTienKhachDua);
            pnlTienMat.Controls.Add(btnVuaDu);
            pnlTienMat.Controls.Add(btn50);
            pnlTienMat.Controls.Add(btn100);
            pnlTienMat.Controls.Add(btn200);
            pnlTienMat.Controls.Add(btn500);
            pnlTienMat.Controls.Add(lblKTienThua);
            pnlTienMat.Controls.Add(lblTienThua);
            pnlTienMat.Font = new System.Drawing.Font("Segoe UI", 10F);
            pnlTienMat.Location = new System.Drawing.Point(10, 58);
            pnlTienMat.Name = "pnlTienMat";
            pnlTienMat.Size = new System.Drawing.Size(346, 262);
            pnlTienMat.TabIndex = 2;
            // 
            // lblKTienDua
            // 
            lblKTienDua.AutoSize = true;
            lblKTienDua.Location = new System.Drawing.Point(4, 4);
            lblKTienDua.Name = "lblKTienDua";
            lblKTienDua.Size = new System.Drawing.Size(126, 23);
            lblKTienDua.TabIndex = 0;
            lblKTienDua.Text = "Tiền khách đưa";
            // 
            // txtTienKhachDua
            // 
            txtTienKhachDua.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            txtTienKhachDua.Font = new System.Drawing.Font("Segoe UI", 12F);
            txtTienKhachDua.Location = new System.Drawing.Point(4, 28);
            txtTienKhachDua.Name = "txtTienKhachDua";
            txtTienKhachDua.Size = new System.Drawing.Size(220, 34);
            txtTienKhachDua.TabIndex = 1;
            txtTienKhachDua.TextAlign = System.Windows.Forms.HorizontalAlignment.Right;
            txtTienKhachDua.TextChanged += txtTienKhachDua_TextChanged;
            // 
            // btnVuaDu
            // 
            btnVuaDu.BackColor = System.Drawing.Color.FromArgb(31, 58, 52);
            btnVuaDu.Cursor = System.Windows.Forms.Cursors.Hand;
            btnVuaDu.FlatAppearance.BorderSize = 0;
            btnVuaDu.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            btnVuaDu.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Bold);
            btnVuaDu.ForeColor = System.Drawing.Color.White;
            btnVuaDu.Location = new System.Drawing.Point(232, 28);
            btnVuaDu.Name = "btnVuaDu";
            btnVuaDu.Size = new System.Drawing.Size(110, 32);
            btnVuaDu.TabIndex = 2;
            btnVuaDu.Text = "Vừa đủ";
            btnVuaDu.UseVisualStyleBackColor = false;
            btnVuaDu.Click += btnVuaDu_Click;
            // 
            // btn50
            // 
            btn50.BackColor = System.Drawing.Color.White;
            btn50.Cursor = System.Windows.Forms.Cursors.Hand;
            btn50.FlatAppearance.BorderColor = System.Drawing.Color.FromArgb(220, 231, 225);
            btn50.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            btn50.ForeColor = System.Drawing.Color.FromArgb(31, 58, 52);
            btn50.Location = new System.Drawing.Point(4, 70);
            btn50.Name = "btn50";
            btn50.Size = new System.Drawing.Size(80, 32);
            btn50.TabIndex = 3;
            btn50.Tag = "50000";
            btn50.Text = "50.000";
            btn50.UseVisualStyleBackColor = false;
            btn50.Click += btnMenhGia_Click;
            // 
            // btn100
            // 
            btn100.BackColor = System.Drawing.Color.White;
            btn100.Cursor = System.Windows.Forms.Cursors.Hand;
            btn100.FlatAppearance.BorderColor = System.Drawing.Color.FromArgb(220, 231, 225);
            btn100.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            btn100.ForeColor = System.Drawing.Color.FromArgb(31, 58, 52);
            btn100.Location = new System.Drawing.Point(90, 70);
            btn100.Name = "btn100";
            btn100.Size = new System.Drawing.Size(80, 32);
            btn100.TabIndex = 4;
            btn100.Tag = "100000";
            btn100.Text = "100.000";
            btn100.UseVisualStyleBackColor = false;
            btn100.Click += btnMenhGia_Click;
            // 
            // btn200
            // 
            btn200.BackColor = System.Drawing.Color.White;
            btn200.Cursor = System.Windows.Forms.Cursors.Hand;
            btn200.FlatAppearance.BorderColor = System.Drawing.Color.FromArgb(220, 231, 225);
            btn200.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            btn200.ForeColor = System.Drawing.Color.FromArgb(31, 58, 52);
            btn200.Location = new System.Drawing.Point(176, 70);
            btn200.Name = "btn200";
            btn200.Size = new System.Drawing.Size(80, 32);
            btn200.TabIndex = 5;
            btn200.Tag = "200000";
            btn200.Text = "200.000";
            btn200.UseVisualStyleBackColor = false;
            btn200.Click += btnMenhGia_Click;
            // 
            // btn500
            // 
            btn500.BackColor = System.Drawing.Color.White;
            btn500.Cursor = System.Windows.Forms.Cursors.Hand;
            btn500.FlatAppearance.BorderColor = System.Drawing.Color.FromArgb(220, 231, 225);
            btn500.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            btn500.ForeColor = System.Drawing.Color.FromArgb(31, 58, 52);
            btn500.Location = new System.Drawing.Point(262, 70);
            btn500.Name = "btn500";
            btn500.Size = new System.Drawing.Size(80, 32);
            btn500.TabIndex = 6;
            btn500.Tag = "500000";
            btn500.Text = "500.000";
            btn500.UseVisualStyleBackColor = false;
            btn500.Click += btnMenhGia_Click;
            // 
            // lblKTienThua
            // 
            lblKTienThua.AutoSize = true;
            lblKTienThua.Location = new System.Drawing.Point(4, 122);
            lblKTienThua.Name = "lblKTienThua";
            lblKTienThua.Size = new System.Drawing.Size(158, 23);
            lblKTienThua.TabIndex = 7;
            lblKTienThua.Text = "Tiền thừa trả khách";
            // 
            // lblTienThua
            // 
            lblTienThua.AutoSize = false;
            lblTienThua.Font = new System.Drawing.Font("Segoe UI", 18F, System.Drawing.FontStyle.Bold);
            lblTienThua.ForeColor = System.Drawing.Color.FromArgb(31, 58, 52);
            lblTienThua.Location = new System.Drawing.Point(2, 146);
            lblTienThua.Name = "lblTienThua";
            lblTienThua.Size = new System.Drawing.Size(340, 90);
            lblTienThua.TabIndex = 8;
            lblTienThua.Text = "0 đ";
            // 
            // pnlVietQR
            // 
            pnlVietQR.Controls.Add(picQR);
            pnlVietQR.Controls.Add(lblQRGhiChu);
            pnlVietQR.Controls.Add(btnTaoQR);
            pnlVietQR.Font = new System.Drawing.Font("Segoe UI", 10F);
            pnlVietQR.Location = new System.Drawing.Point(10, 58);
            pnlVietQR.Name = "pnlVietQR";
            pnlVietQR.Size = new System.Drawing.Size(346, 262);
            pnlVietQR.TabIndex = 3;
            pnlVietQR.Visible = false;
            // 
            // picQR
            // 
            picQR.BackColor = System.Drawing.Color.White;
            picQR.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            picQR.Location = new System.Drawing.Point(83, 0);
            picQR.Name = "picQR";
            picQR.Size = new System.Drawing.Size(180, 180);
            picQR.SizeMode = System.Windows.Forms.PictureBoxSizeMode.Zoom;
            picQR.TabIndex = 0;
            picQR.TabStop = false;
            // 
            // lblQRGhiChu
            // 
            lblQRGhiChu.Font = new System.Drawing.Font("Segoe UI", 8.5F);
            lblQRGhiChu.ForeColor = System.Drawing.Color.FromArgb(96, 112, 106);
            lblQRGhiChu.Location = new System.Drawing.Point(4, 186);
            lblQRGhiChu.Name = "lblQRGhiChu";
            lblQRGhiChu.Size = new System.Drawing.Size(338, 36);
            lblQRGhiChu.TabIndex = 1;
            lblQRGhiChu.Text = "Khách quét mã bằng ứng dụng ngân hàng. Chỉ xác nhận khi đã nhận đủ tiền.";
            lblQRGhiChu.TextAlign = System.Drawing.ContentAlignment.TopCenter;
            // 
            // btnTaoQR
            // 
            btnTaoQR.BackColor = System.Drawing.Color.White;
            btnTaoQR.Cursor = System.Windows.Forms.Cursors.Hand;
            btnTaoQR.FlatAppearance.BorderColor = System.Drawing.Color.FromArgb(220, 231, 225);
            btnTaoQR.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            btnTaoQR.ForeColor = System.Drawing.Color.FromArgb(31, 58, 52);
            btnTaoQR.Location = new System.Drawing.Point(100, 226);
            btnTaoQR.Name = "btnTaoQR";
            btnTaoQR.Size = new System.Drawing.Size(146, 32);
            btnTaoQR.TabIndex = 2;
            btnTaoQR.Text = "Tạo lại mã";
            btnTaoQR.UseVisualStyleBackColor = false;
            btnTaoQR.Click += btnTaoQR_Click;
            // 
            // chkInHoaDon
            // 
            chkInHoaDon.AutoSize = true;
            chkInHoaDon.Checked = true;
            chkInHoaDon.CheckState = System.Windows.Forms.CheckState.Checked;
            chkInHoaDon.ForeColor = System.Drawing.Color.FromArgb(31, 58, 52);
            chkInHoaDon.Location = new System.Drawing.Point(400, 466);
            chkInHoaDon.Name = "chkInHoaDon";
            chkInHoaDon.Size = new System.Drawing.Size(264, 27);
            chkInHoaDon.TabIndex = 3;
            chkInHoaDon.Text = "In hóa đơn sau khi thanh toán";
            // 
            // btnQuayLai
            // 
            btnQuayLai.BackColor = System.Drawing.Color.FromArgb(31, 58, 52);
            btnQuayLai.Cursor = System.Windows.Forms.Cursors.Hand;
            btnQuayLai.FlatAppearance.BorderSize = 0;
            btnQuayLai.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            btnQuayLai.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Bold);
            btnQuayLai.ForeColor = System.Drawing.Color.White;
            btnQuayLai.Location = new System.Drawing.Point(412, 506);
            btnQuayLai.Name = "btnQuayLai";
            btnQuayLai.Size = new System.Drawing.Size(130, 44);
            btnQuayLai.TabIndex = 4;
            btnQuayLai.Text = "Quay lại";
            btnQuayLai.UseVisualStyleBackColor = false;
            btnQuayLai.Click += btnQuayLai_Click;
            // 
            // btnXacNhan
            // 
            btnXacNhan.BackColor = System.Drawing.Color.FromArgb(31, 58, 52);
            btnXacNhan.Cursor = System.Windows.Forms.Cursors.Hand;
            btnXacNhan.FlatAppearance.BorderSize = 0;
            btnXacNhan.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            btnXacNhan.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Bold);
            btnXacNhan.ForeColor = System.Drawing.Color.White;
            btnXacNhan.Location = new System.Drawing.Point(576, 506);
            btnXacNhan.Name = "btnXacNhan";
            btnXacNhan.Size = new System.Drawing.Size(188, 44);
            btnXacNhan.TabIndex = 5;
            btnXacNhan.Text = "Xác nhận thanh toán";
            btnXacNhan.UseVisualStyleBackColor = false;
            btnXacNhan.Click += btnXacNhan_Click;
            // 
            // FrmThanhToan
            // 
            AutoScaleDimensions = new System.Drawing.SizeF(96F, 96F);
            AutoScaleMode = System.Windows.Forms.AutoScaleMode.Dpi;
            BackColor = System.Drawing.Color.White;
            CancelButton = btnQuayLai;
            ClientSize = new System.Drawing.Size(780, 562);
            Controls.Add(grpHoaDon);
            Controls.Add(grpKhach);
            Controls.Add(grpPhuongThuc);
            Controls.Add(chkInHoaDon);
            Controls.Add(btnQuayLai);
            Controls.Add(btnXacNhan);
            Font = new System.Drawing.Font("Segoe UI", 10F);
            FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedDialog;
            MaximizeBox = false;
            MinimizeBox = false;
            Name = "FrmThanhToan";
            ShowInTaskbar = false;
            StartPosition = System.Windows.Forms.FormStartPosition.CenterParent;
            Text = "Thanh toán hóa đơn";
            Load += FrmThanhToan_Load;
            grpHoaDon.ResumeLayout(false);
            grpHoaDon.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)dgvChiTiet).EndInit();
            grpKhach.ResumeLayout(false);
            grpKhach.PerformLayout();
            grpPhuongThuc.ResumeLayout(false);
            grpPhuongThuc.PerformLayout();
            pnlTienMat.ResumeLayout(false);
            pnlTienMat.PerformLayout();
            pnlVietQR.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)picQR).EndInit();
            ResumeLayout(false);
            PerformLayout();

        }

        #endregion

        private System.Windows.Forms.GroupBox grpHoaDon;
        private System.Windows.Forms.Label lblMaHD;
        private System.Windows.Forms.Label lblBanHinhThuc;
        private System.Windows.Forms.DataGridView dgvChiTiet;
        private System.Windows.Forms.DataGridViewTextBoxColumn colTenMon;
        private System.Windows.Forms.DataGridViewTextBoxColumn colSoLuong;
        private System.Windows.Forms.DataGridViewTextBoxColumn colDonGia;
        private System.Windows.Forms.DataGridViewTextBoxColumn colThanhTien;
        private System.Windows.Forms.Label lblKTamTinh;
        private System.Windows.Forms.Label lblTamTinh;
        private System.Windows.Forms.Label lblKGiamGia;
        private System.Windows.Forms.TextBox txtGiamGia;
        private System.Windows.Forms.Label lblKCanTra;
        private System.Windows.Forms.Label lblCanTra;
        private System.Windows.Forms.Label lblDiemDuKien;
        private System.Windows.Forms.GroupBox grpKhach;
        private System.Windows.Forms.TextBox txtSDT;
        private System.Windows.Forms.Button btnTraCuu;
        private System.Windows.Forms.Label lblKhach;
        private System.Windows.Forms.GroupBox grpPhuongThuc;
        private System.Windows.Forms.RadioButton rdoTienMat;
        private System.Windows.Forms.RadioButton rdoVietQR;
        private System.Windows.Forms.Panel pnlTienMat;
        private System.Windows.Forms.Label lblKTienDua;
        private System.Windows.Forms.TextBox txtTienKhachDua;
        private System.Windows.Forms.Button btnVuaDu;
        private System.Windows.Forms.Button btn50;
        private System.Windows.Forms.Button btn100;
        private System.Windows.Forms.Button btn200;
        private System.Windows.Forms.Button btn500;
        private System.Windows.Forms.Label lblKTienThua;
        private System.Windows.Forms.Label lblTienThua;
        private System.Windows.Forms.Panel pnlVietQR;
        private System.Windows.Forms.PictureBox picQR;
        private System.Windows.Forms.Label lblQRGhiChu;
        private System.Windows.Forms.Button btnTaoQR;
        private System.Windows.Forms.CheckBox chkInHoaDon;
        private System.Windows.Forms.Button btnQuayLai;
        private System.Windows.Forms.Button btnXacNhan;
    }
}
