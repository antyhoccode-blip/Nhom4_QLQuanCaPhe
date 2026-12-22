namespace QLQuanCaPhe.GUI
{
    partial class FrmNhatKy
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
            this.grpLoc = new System.Windows.Forms.GroupBox();
            this.lblTu = new System.Windows.Forms.Label();
            this.dtpTuNgay = new System.Windows.Forms.DateTimePicker();
            this.lblDen = new System.Windows.Forms.Label();
            this.dtpDenNgay = new System.Windows.Forms.DateTimePicker();
            this.lblNguoiDung = new System.Windows.Forms.Label();
            this.cboNguoiDung = new System.Windows.Forms.ComboBox();
            this.lblThaoTac = new System.Windows.Forms.Label();
            this.cboThaoTac = new System.Windows.Forms.ComboBox();
            this.btnLoc = new System.Windows.Forms.Button();
            this.btnLamMoi = new System.Windows.Forms.Button();
            this.btnXuatExcel = new System.Windows.Forms.Button();
            this.dgvNhatKy = new System.Windows.Forms.DataGridView();
            this.colThoiGian = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colNguoiDung = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colHanhDong = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colDoiTuong = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colMoTa = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.grpChiTiet = new System.Windows.Forms.GroupBox();
            this.lblKThoiGian = new System.Windows.Forms.Label();
            this.lblCTThoiGian = new System.Windows.Forms.Label();
            this.lblKNguoiDung = new System.Windows.Forms.Label();
            this.lblCTNguoiDung = new System.Windows.Forms.Label();
            this.lblKVaiTro = new System.Windows.Forms.Label();
            this.lblCTVaiTro = new System.Windows.Forms.Label();
            this.lblKHanhDong = new System.Windows.Forms.Label();
            this.lblCTHanhDong = new System.Windows.Forms.Label();
            this.lblKDoiTuong = new System.Windows.Forms.Label();
            this.lblCTDoiTuong = new System.Windows.Forms.Label();
            this.lblKNoiDung = new System.Windows.Forms.Label();
            this.txtNoiDung = new System.Windows.Forms.TextBox();
            this.grpLoc.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dgvNhatKy)).BeginInit();
            this.grpChiTiet.SuspendLayout();
            this.SuspendLayout();
            // 
            // grpLoc
            // 
            this.grpLoc.Controls.Add(this.lblTu);
            this.grpLoc.Controls.Add(this.dtpTuNgay);
            this.grpLoc.Controls.Add(this.lblDen);
            this.grpLoc.Controls.Add(this.dtpDenNgay);
            this.grpLoc.Controls.Add(this.lblNguoiDung);
            this.grpLoc.Controls.Add(this.cboNguoiDung);
            this.grpLoc.Controls.Add(this.lblThaoTac);
            this.grpLoc.Controls.Add(this.cboThaoTac);
            this.grpLoc.Controls.Add(this.btnLoc);
            this.grpLoc.Controls.Add(this.btnLamMoi);
            this.grpLoc.Controls.Add(this.btnXuatExcel);
            this.grpLoc.Location = new System.Drawing.Point(16, 10);
            this.grpLoc.Size = new System.Drawing.Size(1068, 66);
            this.grpLoc.Name = "grpLoc";
            this.grpLoc.Text = "Lọc nhật ký";
            this.grpLoc.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point);
            this.grpLoc.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(31)))), ((int)(((byte)(58)))), ((int)(((byte)(52)))));
            this.grpLoc.BackColor = System.Drawing.Color.White;
            // 
            // lblTu
            // 
            this.lblTu.Location = new System.Drawing.Point(14, 31);
            this.lblTu.Name = "lblTu";
            this.lblTu.Text = "Từ ngày:";
            this.lblTu.AutoSize = true;
            this.lblTu.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point);
            this.lblTu.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(31)))), ((int)(((byte)(58)))), ((int)(((byte)(52)))));
            // 
            // dtpTuNgay
            // 
            this.dtpTuNgay.Location = new System.Drawing.Point(80, 26);
            this.dtpTuNgay.Size = new System.Drawing.Size(118, 27);
            this.dtpTuNgay.Name = "dtpTuNgay";
            this.dtpTuNgay.Format = System.Windows.Forms.DateTimePickerFormat.Custom;
            this.dtpTuNgay.CustomFormat = "dd/MM/yyyy";
            this.dtpTuNgay.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point);
            // 
            // lblDen
            // 
            this.lblDen.Location = new System.Drawing.Point(208, 31);
            this.lblDen.Name = "lblDen";
            this.lblDen.Text = "Đến:";
            this.lblDen.AutoSize = true;
            this.lblDen.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point);
            this.lblDen.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(31)))), ((int)(((byte)(58)))), ((int)(((byte)(52)))));
            // 
            // dtpDenNgay
            // 
            this.dtpDenNgay.Location = new System.Drawing.Point(246, 26);
            this.dtpDenNgay.Size = new System.Drawing.Size(118, 27);
            this.dtpDenNgay.Name = "dtpDenNgay";
            this.dtpDenNgay.Format = System.Windows.Forms.DateTimePickerFormat.Custom;
            this.dtpDenNgay.CustomFormat = "dd/MM/yyyy";
            this.dtpDenNgay.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point);
            // 
            // lblNguoiDung
            // 
            this.lblNguoiDung.Location = new System.Drawing.Point(376, 31);
            this.lblNguoiDung.Name = "lblNguoiDung";
            this.lblNguoiDung.Text = "Người dùng:";
            this.lblNguoiDung.AutoSize = true;
            this.lblNguoiDung.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point);
            this.lblNguoiDung.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(31)))), ((int)(((byte)(58)))), ((int)(((byte)(52)))));
            // 
            // cboNguoiDung
            // 
            this.cboNguoiDung.Location = new System.Drawing.Point(462, 26);
            this.cboNguoiDung.Size = new System.Drawing.Size(140, 28);
            this.cboNguoiDung.Name = "cboNguoiDung";
            this.cboNguoiDung.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cboNguoiDung.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.cboNguoiDung.FormattingEnabled = true;
            this.cboNguoiDung.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point);
            // 
            // lblThaoTac
            // 
            this.lblThaoTac.Location = new System.Drawing.Point(612, 31);
            this.lblThaoTac.Name = "lblThaoTac";
            this.lblThaoTac.Text = "Thao tác:";
            this.lblThaoTac.AutoSize = true;
            this.lblThaoTac.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point);
            this.lblThaoTac.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(31)))), ((int)(((byte)(58)))), ((int)(((byte)(52)))));
            // 
            // cboThaoTac
            // 
            this.cboThaoTac.Location = new System.Drawing.Point(680, 26);
            this.cboThaoTac.Size = new System.Drawing.Size(140, 28);
            this.cboThaoTac.Name = "cboThaoTac";
            this.cboThaoTac.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cboThaoTac.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.cboThaoTac.FormattingEnabled = true;
            this.cboThaoTac.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point);
            // 
            // btnLoc
            // 
            this.btnLoc.Location = new System.Drawing.Point(830, 24);
            this.btnLoc.Size = new System.Drawing.Size(60, 32);
            this.btnLoc.Name = "btnLoc";
            this.btnLoc.Text = "Lọc";
            this.btnLoc.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(224)))), ((int)(((byte)(122)))), ((int)(((byte)(95)))));
            this.btnLoc.ForeColor = System.Drawing.Color.White;
            this.btnLoc.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnLoc.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnLoc.UseVisualStyleBackColor = false;
            this.btnLoc.FlatAppearance.BorderSize = 0;
            this.btnLoc.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point);
            this.btnLoc.Click += new System.EventHandler(this.btnLoc_Click);
            // 
            // btnLamMoi
            // 
            this.btnLamMoi.Location = new System.Drawing.Point(896, 24);
            this.btnLamMoi.Size = new System.Drawing.Size(76, 32);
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
            // btnXuatExcel
            // 
            this.btnXuatExcel.Location = new System.Drawing.Point(978, 24);
            this.btnXuatExcel.Size = new System.Drawing.Size(84, 32);
            this.btnXuatExcel.Name = "btnXuatExcel";
            this.btnXuatExcel.Text = "Xuất Excel";
            this.btnXuatExcel.BackColor = System.Drawing.Color.White;
            this.btnXuatExcel.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(31)))), ((int)(((byte)(58)))), ((int)(((byte)(52)))));
            this.btnXuatExcel.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnXuatExcel.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnXuatExcel.UseVisualStyleBackColor = false;
            this.btnXuatExcel.FlatAppearance.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(220)))), ((int)(((byte)(231)))), ((int)(((byte)(225)))));
            this.btnXuatExcel.FlatAppearance.BorderSize = 1;
            this.btnXuatExcel.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point);
            this.btnXuatExcel.Click += new System.EventHandler(this.btnXuatExcel_Click);
            // 
            // dgvNhatKy
            // 
            this.dgvNhatKy.Columns.AddRange(new System.Windows.Forms.DataGridViewColumn[] {
            this.colThoiGian,
            this.colNguoiDung,
            this.colHanhDong,
            this.colDoiTuong,
            this.colMoTa});
            this.dgvNhatKy.Location = new System.Drawing.Point(16, 88);
            this.dgvNhatKy.Size = new System.Drawing.Size(720, 449);
            this.dgvNhatKy.Name = "dgvNhatKy";
            this.dgvNhatKy.AllowUserToAddRows = false;
            this.dgvNhatKy.AllowUserToDeleteRows = false;
            this.dgvNhatKy.AllowUserToResizeRows = false;
            this.dgvNhatKy.ReadOnly = true;
            this.dgvNhatKy.MultiSelect = false;
            this.dgvNhatKy.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;
            this.dgvNhatKy.BackgroundColor = System.Drawing.Color.White;
            this.dgvNhatKy.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.dgvNhatKy.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.DisableResizing;
            this.dgvNhatKy.ColumnHeadersHeight = 34;
            this.dgvNhatKy.RowHeadersWidth = 24;
            this.dgvNhatKy.AutoSizeColumnsMode = System.Windows.Forms.DataGridViewAutoSizeColumnsMode.Fill;
            this.dgvNhatKy.RowTemplate.Height = 30;
            this.dgvNhatKy.SelectionChanged += new System.EventHandler(this.dgvNhatKy_SelectionChanged);
            this.dgvNhatKy.CellFormatting += new System.Windows.Forms.DataGridViewCellFormattingEventHandler(this.dgvNhatKy_CellFormatting);
            // 
            // colThoiGian
            // 
            dataGridViewCellStyle1.Format = "dd/MM/yyyy HH:mm";
            this.colThoiGian.DefaultCellStyle = dataGridViewCellStyle1;
            this.colThoiGian.DataPropertyName = "ThoiGian";
            this.colThoiGian.FillWeight = 118F;
            this.colThoiGian.HeaderText = "Thời gian";
            this.colThoiGian.Name = "colThoiGian";
            this.colThoiGian.ReadOnly = true;
            this.colThoiGian.SortMode = System.Windows.Forms.DataGridViewColumnSortMode.NotSortable;
            // 
            // colNguoiDung
            // 
            this.colNguoiDung.DataPropertyName = "TenNV";
            this.colNguoiDung.FillWeight = 125F;
            this.colNguoiDung.HeaderText = "Người dùng";
            this.colNguoiDung.Name = "colNguoiDung";
            this.colNguoiDung.ReadOnly = true;
            this.colNguoiDung.SortMode = System.Windows.Forms.DataGridViewColumnSortMode.NotSortable;
            // 
            // colHanhDong
            // 
            this.colHanhDong.DataPropertyName = "HanhDong";
            this.colHanhDong.FillWeight = 115F;
            this.colHanhDong.HeaderText = "Thao tác";
            this.colHanhDong.Name = "colHanhDong";
            this.colHanhDong.ReadOnly = true;
            this.colHanhDong.SortMode = System.Windows.Forms.DataGridViewColumnSortMode.NotSortable;
            // 
            // colDoiTuong
            // 
            this.colDoiTuong.DataPropertyName = "DoiTuong";
            this.colDoiTuong.FillWeight = 80F;
            this.colDoiTuong.HeaderText = "Đối tượng";
            this.colDoiTuong.Name = "colDoiTuong";
            this.colDoiTuong.ReadOnly = true;
            this.colDoiTuong.SortMode = System.Windows.Forms.DataGridViewColumnSortMode.NotSortable;
            // 
            // colMoTa
            // 
            this.colMoTa.DataPropertyName = "MoTa";
            this.colMoTa.FillWeight = 230F;
            this.colMoTa.HeaderText = "Nội dung";
            this.colMoTa.Name = "colMoTa";
            this.colMoTa.ReadOnly = true;
            this.colMoTa.SortMode = System.Windows.Forms.DataGridViewColumnSortMode.NotSortable;
            // 
            // grpChiTiet
            // 
            this.grpChiTiet.Controls.Add(this.lblKThoiGian);
            this.grpChiTiet.Controls.Add(this.lblCTThoiGian);
            this.grpChiTiet.Controls.Add(this.lblKNguoiDung);
            this.grpChiTiet.Controls.Add(this.lblCTNguoiDung);
            this.grpChiTiet.Controls.Add(this.lblKVaiTro);
            this.grpChiTiet.Controls.Add(this.lblCTVaiTro);
            this.grpChiTiet.Controls.Add(this.lblKHanhDong);
            this.grpChiTiet.Controls.Add(this.lblCTHanhDong);
            this.grpChiTiet.Controls.Add(this.lblKDoiTuong);
            this.grpChiTiet.Controls.Add(this.lblCTDoiTuong);
            this.grpChiTiet.Controls.Add(this.lblKNoiDung);
            this.grpChiTiet.Controls.Add(this.txtNoiDung);
            this.grpChiTiet.Location = new System.Drawing.Point(748, 80);
            this.grpChiTiet.Size = new System.Drawing.Size(336, 457);
            this.grpChiTiet.Name = "grpChiTiet";
            this.grpChiTiet.Text = "Chi tiết thao tác";
            this.grpChiTiet.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point);
            this.grpChiTiet.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(31)))), ((int)(((byte)(58)))), ((int)(((byte)(52)))));
            this.grpChiTiet.BackColor = System.Drawing.Color.White;
            // 
            // lblKThoiGian
            // 
            this.lblKThoiGian.Location = new System.Drawing.Point(16, 32);
            this.lblKThoiGian.Name = "lblKThoiGian";
            this.lblKThoiGian.Text = "Thời gian";
            this.lblKThoiGian.AutoSize = true;
            this.lblKThoiGian.Font = new System.Drawing.Font("Segoe UI", 9.5F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point);
            this.lblKThoiGian.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(96)))), ((int)(((byte)(112)))), ((int)(((byte)(106)))));
            // 
            // lblCTThoiGian
            // 
            this.lblCTThoiGian.Location = new System.Drawing.Point(110, 32);
            this.lblCTThoiGian.Size = new System.Drawing.Size(210, 20);
            this.lblCTThoiGian.Name = "lblCTThoiGian";
            this.lblCTThoiGian.Text = "—";
            this.lblCTThoiGian.Font = new System.Drawing.Font("Segoe UI", 9.5F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point);
            this.lblCTThoiGian.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(31)))), ((int)(((byte)(58)))), ((int)(((byte)(52)))));
            // 
            // lblKNguoiDung
            // 
            this.lblKNguoiDung.Location = new System.Drawing.Point(16, 62);
            this.lblKNguoiDung.Name = "lblKNguoiDung";
            this.lblKNguoiDung.Text = "Người dùng";
            this.lblKNguoiDung.AutoSize = true;
            this.lblKNguoiDung.Font = new System.Drawing.Font("Segoe UI", 9.5F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point);
            this.lblKNguoiDung.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(96)))), ((int)(((byte)(112)))), ((int)(((byte)(106)))));
            // 
            // lblCTNguoiDung
            // 
            this.lblCTNguoiDung.Location = new System.Drawing.Point(110, 62);
            this.lblCTNguoiDung.Size = new System.Drawing.Size(210, 20);
            this.lblCTNguoiDung.Name = "lblCTNguoiDung";
            this.lblCTNguoiDung.Text = "—";
            this.lblCTNguoiDung.Font = new System.Drawing.Font("Segoe UI", 9.5F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point);
            this.lblCTNguoiDung.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(31)))), ((int)(((byte)(58)))), ((int)(((byte)(52)))));
            // 
            // lblKVaiTro
            // 
            this.lblKVaiTro.Location = new System.Drawing.Point(16, 92);
            this.lblKVaiTro.Name = "lblKVaiTro";
            this.lblKVaiTro.Text = "Vai trò";
            this.lblKVaiTro.AutoSize = true;
            this.lblKVaiTro.Font = new System.Drawing.Font("Segoe UI", 9.5F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point);
            this.lblKVaiTro.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(96)))), ((int)(((byte)(112)))), ((int)(((byte)(106)))));
            // 
            // lblCTVaiTro
            // 
            this.lblCTVaiTro.Location = new System.Drawing.Point(110, 92);
            this.lblCTVaiTro.Size = new System.Drawing.Size(210, 20);
            this.lblCTVaiTro.Name = "lblCTVaiTro";
            this.lblCTVaiTro.Text = "—";
            this.lblCTVaiTro.Font = new System.Drawing.Font("Segoe UI", 9.5F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point);
            this.lblCTVaiTro.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(31)))), ((int)(((byte)(58)))), ((int)(((byte)(52)))));
            // 
            // lblKHanhDong
            // 
            this.lblKHanhDong.Location = new System.Drawing.Point(16, 122);
            this.lblKHanhDong.Name = "lblKHanhDong";
            this.lblKHanhDong.Text = "Thao tác";
            this.lblKHanhDong.AutoSize = true;
            this.lblKHanhDong.Font = new System.Drawing.Font("Segoe UI", 9.5F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point);
            this.lblKHanhDong.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(96)))), ((int)(((byte)(112)))), ((int)(((byte)(106)))));
            // 
            // lblCTHanhDong
            // 
            this.lblCTHanhDong.Location = new System.Drawing.Point(110, 122);
            this.lblCTHanhDong.Size = new System.Drawing.Size(210, 20);
            this.lblCTHanhDong.Name = "lblCTHanhDong";
            this.lblCTHanhDong.Text = "—";
            this.lblCTHanhDong.Font = new System.Drawing.Font("Segoe UI", 9.5F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point);
            this.lblCTHanhDong.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(31)))), ((int)(((byte)(58)))), ((int)(((byte)(52)))));
            // 
            // lblKDoiTuong
            // 
            this.lblKDoiTuong.Location = new System.Drawing.Point(16, 152);
            this.lblKDoiTuong.Name = "lblKDoiTuong";
            this.lblKDoiTuong.Text = "Đối tượng";
            this.lblKDoiTuong.AutoSize = true;
            this.lblKDoiTuong.Font = new System.Drawing.Font("Segoe UI", 9.5F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point);
            this.lblKDoiTuong.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(96)))), ((int)(((byte)(112)))), ((int)(((byte)(106)))));
            // 
            // lblCTDoiTuong
            // 
            this.lblCTDoiTuong.Location = new System.Drawing.Point(110, 152);
            this.lblCTDoiTuong.Size = new System.Drawing.Size(210, 20);
            this.lblCTDoiTuong.Name = "lblCTDoiTuong";
            this.lblCTDoiTuong.Text = "—";
            this.lblCTDoiTuong.Font = new System.Drawing.Font("Segoe UI", 9.5F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point);
            this.lblCTDoiTuong.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(31)))), ((int)(((byte)(58)))), ((int)(((byte)(52)))));
            // 
            // lblKNoiDung
            // 
            this.lblKNoiDung.Location = new System.Drawing.Point(16, 186);
            this.lblKNoiDung.Name = "lblKNoiDung";
            this.lblKNoiDung.Text = "Nội dung";
            this.lblKNoiDung.AutoSize = true;
            this.lblKNoiDung.Font = new System.Drawing.Font("Segoe UI", 9.5F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point);
            this.lblKNoiDung.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(96)))), ((int)(((byte)(112)))), ((int)(((byte)(106)))));
            // 
            // txtNoiDung
            // 
            this.txtNoiDung.Location = new System.Drawing.Point(16, 210);
            this.txtNoiDung.Size = new System.Drawing.Size(304, 222);
            this.txtNoiDung.Name = "txtNoiDung";
            this.txtNoiDung.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.txtNoiDung.ReadOnly = true;
            this.txtNoiDung.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(238)))), ((int)(((byte)(243)))), ((int)(((byte)(240)))));
            this.txtNoiDung.TabStop = false;
            this.txtNoiDung.Multiline = true;
            this.txtNoiDung.ScrollBars = System.Windows.Forms.ScrollBars.Vertical;
            this.txtNoiDung.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point);
            //
            // FrmNhatKy
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(96F, 96F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Dpi;
            this.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(244)))), ((int)(((byte)(247)))), ((int)(((byte)(245)))));
            this.ClientSize = new System.Drawing.Size(1100, 557);
            this.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point);
            this.Text = "Nhật ký hoạt động";
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.None;
            this.Controls.Add(this.grpLoc);
            this.Controls.Add(this.dgvNhatKy);
            this.Controls.Add(this.grpChiTiet);
            this.Name = "FrmNhatKy";
            this.Load += new System.EventHandler(this.FrmNhatKy_Load);
            ((System.ComponentModel.ISupportInitialize)(this.dgvNhatKy)).EndInit();
            this.grpChiTiet.ResumeLayout(false);
            this.grpChiTiet.PerformLayout();
            this.grpLoc.ResumeLayout(false);
            this.grpLoc.PerformLayout();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.GroupBox grpLoc;
        private System.Windows.Forms.Label lblTu;
        private System.Windows.Forms.DateTimePicker dtpTuNgay;
        private System.Windows.Forms.Label lblDen;
        private System.Windows.Forms.DateTimePicker dtpDenNgay;
        private System.Windows.Forms.Label lblNguoiDung;
        private System.Windows.Forms.ComboBox cboNguoiDung;
        private System.Windows.Forms.Label lblThaoTac;
        private System.Windows.Forms.ComboBox cboThaoTac;
        private System.Windows.Forms.Button btnLoc;
        private System.Windows.Forms.Button btnLamMoi;
        private System.Windows.Forms.Button btnXuatExcel;
        private System.Windows.Forms.DataGridView dgvNhatKy;
        private System.Windows.Forms.DataGridViewTextBoxColumn colThoiGian;
        private System.Windows.Forms.DataGridViewTextBoxColumn colNguoiDung;
        private System.Windows.Forms.DataGridViewTextBoxColumn colHanhDong;
        private System.Windows.Forms.DataGridViewTextBoxColumn colDoiTuong;
        private System.Windows.Forms.DataGridViewTextBoxColumn colMoTa;
        private System.Windows.Forms.GroupBox grpChiTiet;
        private System.Windows.Forms.Label lblKThoiGian;
        private System.Windows.Forms.Label lblCTThoiGian;
        private System.Windows.Forms.Label lblKNguoiDung;
        private System.Windows.Forms.Label lblCTNguoiDung;
        private System.Windows.Forms.Label lblKVaiTro;
        private System.Windows.Forms.Label lblCTVaiTro;
        private System.Windows.Forms.Label lblKHanhDong;
        private System.Windows.Forms.Label lblCTHanhDong;
        private System.Windows.Forms.Label lblKDoiTuong;
        private System.Windows.Forms.Label lblCTDoiTuong;
        private System.Windows.Forms.Label lblKNoiDung;
        private System.Windows.Forms.TextBox txtNoiDung;
    }
}
