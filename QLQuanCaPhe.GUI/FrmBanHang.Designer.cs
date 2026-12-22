namespace QLQuanCaPhe.GUI
{
    partial class FrmBanHang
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
            this.grpBan = new System.Windows.Forms.GroupBox();
            this.rdoTaiCho = new System.Windows.Forms.RadioButton();
            this.rdoMangDi = new System.Windows.Forms.RadioButton();
            this.cboKhuVuc = new System.Windows.Forms.ComboBox();
            this.flpBan = new System.Windows.Forms.FlowLayoutPanel();
            this.pnlDonCho = new System.Windows.Forms.Panel();
            this.lblDonCho = new System.Windows.Forms.Label();
            this.lstDonCho = new System.Windows.Forms.ListBox();
            this.btnDonMoi = new System.Windows.Forms.Button();
            this.pnlMau1 = new System.Windows.Forms.Panel();
            this.lblMau1 = new System.Windows.Forms.Label();
            this.pnlMau2 = new System.Windows.Forms.Panel();
            this.lblMau2 = new System.Windows.Forms.Label();
            this.pnlMau3 = new System.Windows.Forms.Panel();
            this.lblMau3 = new System.Windows.Forms.Label();
            this.lblBanDangChon = new System.Windows.Forms.Label();
            this.grpThucDon = new System.Windows.Forms.GroupBox();
            this.txtTimMon = new System.Windows.Forms.TextBox();
            this.cboLoaiMon = new System.Windows.Forms.ComboBox();
            this.dgvThucDon = new System.Windows.Forms.DataGridView();
            this.colTMMaMon = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colTMTenMon = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colTMDonGia = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.btnThemVaoDon = new System.Windows.Forms.Button();
            this.grpDon = new System.Windows.Forms.GroupBox();
            this.lblDonInfo = new System.Windows.Forms.Label();
            this.dgvDon = new System.Windows.Forms.DataGridView();
            this.colDonTenMon = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colDonSoLuong = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colDonThanhTien = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.btnTang = new System.Windows.Forms.Button();
            this.btnGiam = new System.Windows.Forms.Button();
            this.btnBoMon = new System.Windows.Forms.Button();
            this.txtGhiChu = new System.Windows.Forms.TextBox();
            this.btnLuuGhiChu = new System.Windows.Forms.Button();
            this.pnlKe = new System.Windows.Forms.Panel();
            this.lblKTamTinh = new System.Windows.Forms.Label();
            this.lblTamTinh = new System.Windows.Forms.Label();
            this.lblKGiamGia = new System.Windows.Forms.Label();
            this.lblGiamGia = new System.Windows.Forms.Label();
            this.lblKCanTra = new System.Windows.Forms.Label();
            this.lblCanTra = new System.Windows.Forms.Label();
            this.btnThanhToan = new System.Windows.Forms.Button();
            this.btnXacNhan = new System.Windows.Forms.Button();
            this.grpBan.SuspendLayout();
            this.flpBan.SuspendLayout();
            this.pnlDonCho.SuspendLayout();
            this.pnlMau1.SuspendLayout();
            this.pnlMau2.SuspendLayout();
            this.pnlMau3.SuspendLayout();
            this.grpThucDon.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dgvThucDon)).BeginInit();
            this.grpDon.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dgvDon)).BeginInit();
            this.pnlKe.SuspendLayout();
            this.SuspendLayout();
            // 
            // grpBan
            // 
            this.grpBan.Controls.Add(this.rdoTaiCho);
            this.grpBan.Controls.Add(this.rdoMangDi);
            this.grpBan.Controls.Add(this.cboKhuVuc);
            this.grpBan.Controls.Add(this.flpBan);
            this.grpBan.Controls.Add(this.pnlDonCho);
            this.grpBan.Controls.Add(this.pnlMau1);
            this.grpBan.Controls.Add(this.lblMau1);
            this.grpBan.Controls.Add(this.pnlMau2);
            this.grpBan.Controls.Add(this.lblMau2);
            this.grpBan.Controls.Add(this.pnlMau3);
            this.grpBan.Controls.Add(this.lblMau3);
            this.grpBan.Controls.Add(this.lblBanDangChon);
            this.grpBan.Location = new System.Drawing.Point(16, 10);
            this.grpBan.Size = new System.Drawing.Size(330, 527);
            this.grpBan.Name = "grpBan";
            this.grpBan.Text = "Sơ đồ bàn";
            this.grpBan.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point);
            this.grpBan.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(31)))), ((int)(((byte)(58)))), ((int)(((byte)(52)))));
            this.grpBan.BackColor = System.Drawing.Color.White;
            // 
            // rdoTaiCho
            // 
            this.rdoTaiCho.Location = new System.Drawing.Point(14, 27);
            this.rdoTaiCho.Name = "rdoTaiCho";
            this.rdoTaiCho.Text = "Tại chỗ";
            this.rdoTaiCho.AutoSize = true;
            this.rdoTaiCho.Checked = true;
            this.rdoTaiCho.TabStop = true;
            this.rdoTaiCho.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point);
            this.rdoTaiCho.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(31)))), ((int)(((byte)(58)))), ((int)(((byte)(52)))));
            this.rdoTaiCho.CheckedChanged += new System.EventHandler(this.rdoHinhThuc_CheckedChanged);
            // 
            // rdoMangDi
            // 
            this.rdoMangDi.Location = new System.Drawing.Point(100, 27);
            this.rdoMangDi.Name = "rdoMangDi";
            this.rdoMangDi.Text = "Mang đi";
            this.rdoMangDi.AutoSize = true;
            this.rdoMangDi.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point);
            this.rdoMangDi.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(31)))), ((int)(((byte)(58)))), ((int)(((byte)(52)))));
            this.rdoMangDi.CheckedChanged += new System.EventHandler(this.rdoHinhThuc_CheckedChanged);
            // 
            // cboKhuVuc
            // 
            this.cboKhuVuc.Items.AddRange(new object[] {
            "Tất cả",
            "Trong nhà",
            "Ngoài trời"});
            this.cboKhuVuc.Location = new System.Drawing.Point(196, 24);
            this.cboKhuVuc.Size = new System.Drawing.Size(120, 28);
            this.cboKhuVuc.Name = "cboKhuVuc";
            this.cboKhuVuc.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cboKhuVuc.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.cboKhuVuc.FormattingEnabled = true;
            this.cboKhuVuc.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point);
            this.cboKhuVuc.SelectedIndexChanged += new System.EventHandler(this.cboKhuVuc_SelectedIndexChanged);
            // 
            // flpBan
            // 
            this.flpBan.Location = new System.Drawing.Point(10, 60);
            this.flpBan.Size = new System.Drawing.Size(310, 215);
            this.flpBan.Name = "flpBan";
            this.flpBan.AutoScroll = true;
            this.flpBan.BackColor = System.Drawing.Color.White;
            this.flpBan.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.flpBan.Padding = new System.Windows.Forms.Padding(4);
            this.flpBan.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point);
            // 
            // pnlDonCho
            // 
            this.pnlDonCho.Controls.Add(this.lblDonCho);
            this.pnlDonCho.Controls.Add(this.lstDonCho);
            this.pnlDonCho.Controls.Add(this.btnDonMoi);
            this.pnlDonCho.Location = new System.Drawing.Point(10, 306);
            this.pnlDonCho.Size = new System.Drawing.Size(310, 180);
            this.pnlDonCho.Name = "pnlDonCho";
            this.pnlDonCho.BackColor = System.Drawing.Color.White;
            this.pnlDonCho.Visible = true;
            this.pnlDonCho.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point);
            // 
            // lblDonCho
            // 
            this.lblDonCho.Location = new System.Drawing.Point(0, 2);
            this.lblDonCho.Name = "lblDonCho";
            this.lblDonCho.Text = "Đơn khách gọi";
            this.lblDonCho.AutoSize = true;
            this.lblDonCho.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point);
            this.lblDonCho.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(31)))), ((int)(((byte)(58)))), ((int)(((byte)(52)))));
            // 
            // lstDonCho
            // 
            this.lstDonCho.Location = new System.Drawing.Point(0, 28);
            this.lstDonCho.Size = new System.Drawing.Size(310, 104);
            this.lstDonCho.Name = "lstDonCho";
            this.lstDonCho.FormattingEnabled = true;
            this.lstDonCho.ItemHeight = 20;
            this.lstDonCho.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.lstDonCho.SelectedIndexChanged += new System.EventHandler(this.lstDonCho_SelectedIndexChanged);
            // 
            // btnDonMoi
            // 
            this.btnDonMoi.Location = new System.Drawing.Point(0, 140);
            this.btnDonMoi.Size = new System.Drawing.Size(310, 36);
            this.btnDonMoi.Name = "btnDonMoi";
            this.btnDonMoi.Text = "+ Đơn mới";
            this.btnDonMoi.BackColor = System.Drawing.Color.FromArgb(31, 58, 52);
            this.btnDonMoi.ForeColor = System.Drawing.Color.White;
            this.btnDonMoi.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnDonMoi.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnDonMoi.UseVisualStyleBackColor = false;
            this.btnDonMoi.FlatAppearance.BorderSize = 0;
            this.btnDonMoi.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point);
            this.btnDonMoi.Click += new System.EventHandler(this.btnDonMoi_Click);
            // 
            // pnlMau1
            // 
            this.pnlMau1.Location = new System.Drawing.Point(14, 284);
            this.pnlMau1.Size = new System.Drawing.Size(14, 14);
            this.pnlMau1.Name = "pnlMau1";
            this.pnlMau1.BackColor = System.Drawing.Color.White;
            this.pnlMau1.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.pnlMau1.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point);
            // 
            // lblMau1
            // 
            this.lblMau1.Location = new System.Drawing.Point(32, 281);
            this.lblMau1.Name = "lblMau1";
            this.lblMau1.Text = "Trống";
            this.lblMau1.AutoSize = true;
            this.lblMau1.Font = new System.Drawing.Font("Segoe UI", 8.5F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point);
            this.lblMau1.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(31)))), ((int)(((byte)(58)))), ((int)(((byte)(52)))));
            // 
            // pnlMau2
            // 
            this.pnlMau2.Location = new System.Drawing.Point(88, 284);
            this.pnlMau2.Size = new System.Drawing.Size(14, 14);
            this.pnlMau2.Name = "pnlMau2";
            this.pnlMau2.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(31)))), ((int)(((byte)(58)))), ((int)(((byte)(52)))));
            this.pnlMau2.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point);
            // 
            // lblMau2
            // 
            this.lblMau2.Location = new System.Drawing.Point(106, 281);
            this.lblMau2.Name = "lblMau2";
            this.lblMau2.Text = "Có khách";
            this.lblMau2.AutoSize = true;
            this.lblMau2.Font = new System.Drawing.Font("Segoe UI", 8.5F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point);
            this.lblMau2.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(31)))), ((int)(((byte)(58)))), ((int)(((byte)(52)))));
            // 
            // pnlMau3
            // 
            this.pnlMau3.Location = new System.Drawing.Point(180, 284);
            this.pnlMau3.Size = new System.Drawing.Size(14, 14);
            this.pnlMau3.Name = "pnlMau3";
            this.pnlMau3.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(251)))), ((int)(((byte)(227)))), ((int)(((byte)(220)))));
            this.pnlMau3.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.pnlMau3.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point);
            // 
            // lblMau3
            // 
            this.lblMau3.Location = new System.Drawing.Point(198, 281);
            this.lblMau3.Name = "lblMau3";
            this.lblMau3.Text = "Đã đặt";
            this.lblMau3.AutoSize = true;
            this.lblMau3.Font = new System.Drawing.Font("Segoe UI", 8.5F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point);
            this.lblMau3.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(31)))), ((int)(((byte)(58)))), ((int)(((byte)(52)))));
            // 
            // lblBanDangChon
            // 
            this.lblBanDangChon.Location = new System.Drawing.Point(14, 494);
            this.lblBanDangChon.Size = new System.Drawing.Size(302, 24);
            this.lblBanDangChon.Name = "lblBanDangChon";
            this.lblBanDangChon.Text = "Chọn bàn trên sơ đồ để gọi món";
            this.lblBanDangChon.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point);
            this.lblBanDangChon.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(224)))), ((int)(((byte)(122)))), ((int)(((byte)(95)))));
            // 
            // grpThucDon
            // 
            this.grpThucDon.Controls.Add(this.txtTimMon);
            this.grpThucDon.Controls.Add(this.cboLoaiMon);
            this.grpThucDon.Controls.Add(this.dgvThucDon);
            this.grpThucDon.Controls.Add(this.btnThemVaoDon);
            this.grpThucDon.Location = new System.Drawing.Point(358, 10);
            this.grpThucDon.Size = new System.Drawing.Size(384, 527);
            this.grpThucDon.Name = "grpThucDon";
            this.grpThucDon.Text = "Thực đơn";
            this.grpThucDon.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point);
            this.grpThucDon.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(31)))), ((int)(((byte)(58)))), ((int)(((byte)(52)))));
            this.grpThucDon.BackColor = System.Drawing.Color.White;
            // 
            // txtTimMon
            // 
            this.txtTimMon.Location = new System.Drawing.Point(14, 27);
            this.txtTimMon.Size = new System.Drawing.Size(180, 27);
            this.txtTimMon.Name = "txtTimMon";
            this.txtTimMon.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.txtTimMon.PlaceholderText = "Tìm tên hoặc mã món…";
            this.txtTimMon.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point);
            this.txtTimMon.TextChanged += new System.EventHandler(this.txtTimMon_TextChanged);
            // 
            // cboLoaiMon
            // 
            this.cboLoaiMon.Location = new System.Drawing.Point(202, 26);
            this.cboLoaiMon.Size = new System.Drawing.Size(168, 28);
            this.cboLoaiMon.Name = "cboLoaiMon";
            this.cboLoaiMon.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cboLoaiMon.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.cboLoaiMon.FormattingEnabled = true;
            this.cboLoaiMon.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point);
            this.cboLoaiMon.SelectedIndexChanged += new System.EventHandler(this.cboLoaiMon_SelectedIndexChanged);
            // 
            // dgvThucDon
            // 
            this.dgvThucDon.Columns.AddRange(new System.Windows.Forms.DataGridViewColumn[] {
            this.colTMMaMon,
            this.colTMTenMon,
            this.colTMDonGia});
            this.dgvThucDon.Location = new System.Drawing.Point(14, 62);
            this.dgvThucDon.Size = new System.Drawing.Size(356, 410);
            this.dgvThucDon.Name = "dgvThucDon";
            this.dgvThucDon.AllowUserToAddRows = false;
            this.dgvThucDon.AllowUserToDeleteRows = false;
            this.dgvThucDon.AllowUserToResizeRows = false;
            this.dgvThucDon.ReadOnly = true;
            this.dgvThucDon.MultiSelect = false;
            this.dgvThucDon.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;
            this.dgvThucDon.BackgroundColor = System.Drawing.Color.White;
            this.dgvThucDon.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.dgvThucDon.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.DisableResizing;
            this.dgvThucDon.ColumnHeadersHeight = 34;
            this.dgvThucDon.RowHeadersWidth = 24;
            this.dgvThucDon.AutoSizeColumnsMode = System.Windows.Forms.DataGridViewAutoSizeColumnsMode.Fill;
            this.dgvThucDon.RowTemplate.Height = 30;
            this.dgvThucDon.RowHeadersVisible = false;
            this.dgvThucDon.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point);
            this.dgvThucDon.CellDoubleClick += new System.Windows.Forms.DataGridViewCellEventHandler(this.dgvThucDon_CellDoubleClick);
            // 
            // colTMMaMon
            // 
            this.colTMMaMon.DataPropertyName = "MaMon";
            this.colTMMaMon.FillWeight = 50F;
            this.colTMMaMon.HeaderText = "Mã";
            this.colTMMaMon.Name = "colTMMaMon";
            this.colTMMaMon.ReadOnly = true;
            this.colTMMaMon.SortMode = System.Windows.Forms.DataGridViewColumnSortMode.NotSortable;
            // 
            // colTMTenMon
            // 
            dataGridViewCellStyle1.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point);
            this.colTMTenMon.DefaultCellStyle = dataGridViewCellStyle1;
            this.colTMTenMon.DataPropertyName = "TenMon";
            this.colTMTenMon.FillWeight = 190F;
            this.colTMTenMon.HeaderText = "Tên món";
            this.colTMTenMon.Name = "colTMTenMon";
            this.colTMTenMon.ReadOnly = true;
            this.colTMTenMon.SortMode = System.Windows.Forms.DataGridViewColumnSortMode.NotSortable;
            // 
            // colTMDonGia
            // 
            dataGridViewCellStyle2.Format = "N0";
            dataGridViewCellStyle2.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleRight;
            this.colTMDonGia.DefaultCellStyle = dataGridViewCellStyle2;
            this.colTMDonGia.DataPropertyName = "DonGia";
            this.colTMDonGia.FillWeight = 80F;
            this.colTMDonGia.HeaderText = "Giá";
            this.colTMDonGia.Name = "colTMDonGia";
            this.colTMDonGia.ReadOnly = true;
            this.colTMDonGia.SortMode = System.Windows.Forms.DataGridViewColumnSortMode.NotSortable;
            // 
            // btnThemVaoDon
            // 
            this.btnThemVaoDon.Location = new System.Drawing.Point(14, 480);
            this.btnThemVaoDon.Size = new System.Drawing.Size(356, 36);
            this.btnThemVaoDon.Name = "btnThemVaoDon";
            this.btnThemVaoDon.Text = "+ Thêm vào đơn";
            this.btnThemVaoDon.BackColor = System.Drawing.Color.FromArgb(31, 58, 52);
            this.btnThemVaoDon.ForeColor = System.Drawing.Color.White;
            this.btnThemVaoDon.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnThemVaoDon.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnThemVaoDon.UseVisualStyleBackColor = false;
            this.btnThemVaoDon.FlatAppearance.BorderSize = 0;
            this.btnThemVaoDon.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point);
            this.btnThemVaoDon.Click += new System.EventHandler(this.btnThemVaoDon_Click);
            // 
            // grpDon
            // 
            this.grpDon.Controls.Add(this.lblDonInfo);
            this.grpDon.Controls.Add(this.dgvDon);
            this.grpDon.Controls.Add(this.btnTang);
            this.grpDon.Controls.Add(this.btnGiam);
            this.grpDon.Controls.Add(this.btnBoMon);
            this.grpDon.Controls.Add(this.txtGhiChu);
            this.grpDon.Controls.Add(this.btnLuuGhiChu);
            this.grpDon.Controls.Add(this.pnlKe);
            this.grpDon.Controls.Add(this.lblKTamTinh);
            this.grpDon.Controls.Add(this.lblTamTinh);
            this.grpDon.Controls.Add(this.lblKGiamGia);
            this.grpDon.Controls.Add(this.lblGiamGia);
            this.grpDon.Controls.Add(this.lblKCanTra);
            this.grpDon.Controls.Add(this.lblCanTra);
            this.grpDon.Controls.Add(this.btnXacNhan);
            this.grpDon.Controls.Add(this.btnThanhToan);
            this.grpDon.Location = new System.Drawing.Point(754, 10);
            this.grpDon.Size = new System.Drawing.Size(330, 527);
            this.grpDon.Name = "grpDon";
            this.grpDon.Text = "Đơn hiện tại";
            this.grpDon.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point);
            this.grpDon.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(31)))), ((int)(((byte)(58)))), ((int)(((byte)(52)))));
            this.grpDon.BackColor = System.Drawing.Color.White;
            // 
            // lblDonInfo
            // 
            this.lblDonInfo.Location = new System.Drawing.Point(14, 24);
            this.lblDonInfo.Size = new System.Drawing.Size(302, 22);
            this.lblDonInfo.Name = "lblDonInfo";
            this.lblDonInfo.Text = "Chưa có đơn";
            this.lblDonInfo.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point);
            this.lblDonInfo.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(31)))), ((int)(((byte)(58)))), ((int)(((byte)(52)))));
            // 
            // dgvDon
            // 
            this.dgvDon.Columns.AddRange(new System.Windows.Forms.DataGridViewColumn[] {
            this.colDonTenMon,
            this.colDonSoLuong,
            this.colDonThanhTien});
            this.dgvDon.Location = new System.Drawing.Point(14, 50);
            this.dgvDon.Size = new System.Drawing.Size(302, 220);
            this.dgvDon.Name = "dgvDon";
            this.dgvDon.AllowUserToAddRows = false;
            this.dgvDon.AllowUserToDeleteRows = false;
            this.dgvDon.AllowUserToResizeRows = false;
            this.dgvDon.ReadOnly = true;
            this.dgvDon.MultiSelect = false;
            this.dgvDon.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;
            this.dgvDon.BackgroundColor = System.Drawing.Color.White;
            this.dgvDon.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.dgvDon.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.DisableResizing;
            this.dgvDon.ColumnHeadersHeight = 34;
            this.dgvDon.RowHeadersWidth = 24;
            this.dgvDon.AutoSizeColumnsMode = System.Windows.Forms.DataGridViewAutoSizeColumnsMode.Fill;
            this.dgvDon.RowTemplate.Height = 30;
            this.dgvDon.RowHeadersVisible = false;
            this.dgvDon.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point);
            this.dgvDon.SelectionChanged += new System.EventHandler(this.dgvDon_SelectionChanged);
            // 
            // colDonTenMon
            // 
            this.colDonTenMon.DataPropertyName = "TenMon";
            this.colDonTenMon.FillWeight = 150F;
            this.colDonTenMon.HeaderText = "Món";
            this.colDonTenMon.Name = "colDonTenMon";
            this.colDonTenMon.ReadOnly = true;
            this.colDonTenMon.SortMode = System.Windows.Forms.DataGridViewColumnSortMode.NotSortable;
            // 
            // colDonSoLuong
            // 
            dataGridViewCellStyle3.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleCenter;
            this.colDonSoLuong.DefaultCellStyle = dataGridViewCellStyle3;
            this.colDonSoLuong.DataPropertyName = "SoLuong";
            this.colDonSoLuong.FillWeight = 38F;
            this.colDonSoLuong.HeaderText = "SL";
            this.colDonSoLuong.Name = "colDonSoLuong";
            this.colDonSoLuong.ReadOnly = true;
            this.colDonSoLuong.SortMode = System.Windows.Forms.DataGridViewColumnSortMode.NotSortable;
            // 
            // colDonThanhTien
            // 
            dataGridViewCellStyle4.Format = "N0";
            dataGridViewCellStyle4.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleRight;
            this.colDonThanhTien.DefaultCellStyle = dataGridViewCellStyle4;
            this.colDonThanhTien.DataPropertyName = "ThanhTien";
            this.colDonThanhTien.FillWeight = 80F;
            this.colDonThanhTien.HeaderText = "Thành tiền";
            this.colDonThanhTien.Name = "colDonThanhTien";
            this.colDonThanhTien.ReadOnly = true;
            this.colDonThanhTien.SortMode = System.Windows.Forms.DataGridViewColumnSortMode.NotSortable;
            // 
            // btnTang
            // 
            this.btnTang.Location = new System.Drawing.Point(14, 278);
            this.btnTang.Size = new System.Drawing.Size(44, 32);
            this.btnTang.Name = "btnTang";
            this.btnTang.Text = "+";
            this.btnTang.BackColor = System.Drawing.Color.White;
            this.btnTang.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(31)))), ((int)(((byte)(58)))), ((int)(((byte)(52)))));
            this.btnTang.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnTang.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnTang.UseVisualStyleBackColor = false;
            this.btnTang.FlatAppearance.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(220)))), ((int)(((byte)(231)))), ((int)(((byte)(225)))));
            this.btnTang.FlatAppearance.BorderSize = 1;
            this.btnTang.Font = new System.Drawing.Font("Segoe UI", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point);
            this.btnTang.Click += new System.EventHandler(this.btnTang_Click);
            // 
            // btnGiam
            // 
            this.btnGiam.Location = new System.Drawing.Point(64, 278);
            this.btnGiam.Size = new System.Drawing.Size(44, 32);
            this.btnGiam.Name = "btnGiam";
            this.btnGiam.Text = "−";
            this.btnGiam.BackColor = System.Drawing.Color.White;
            this.btnGiam.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(31)))), ((int)(((byte)(58)))), ((int)(((byte)(52)))));
            this.btnGiam.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnGiam.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnGiam.UseVisualStyleBackColor = false;
            this.btnGiam.FlatAppearance.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(220)))), ((int)(((byte)(231)))), ((int)(((byte)(225)))));
            this.btnGiam.FlatAppearance.BorderSize = 1;
            this.btnGiam.Font = new System.Drawing.Font("Segoe UI", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point);
            this.btnGiam.Click += new System.EventHandler(this.btnGiam_Click);
            // 
            // btnBoMon
            // 
            this.btnBoMon.Location = new System.Drawing.Point(114, 278);
            this.btnBoMon.Size = new System.Drawing.Size(100, 32);
            this.btnBoMon.Name = "btnBoMon";
            this.btnBoMon.Text = "Bỏ món";
            this.btnBoMon.BackColor = System.Drawing.Color.White;
            this.btnBoMon.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(166)))), ((int)(((byte)(61)))), ((int)(((byte)(42)))));
            this.btnBoMon.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnBoMon.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnBoMon.UseVisualStyleBackColor = false;
            this.btnBoMon.FlatAppearance.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(224)))), ((int)(((byte)(122)))), ((int)(((byte)(95)))));
            this.btnBoMon.FlatAppearance.BorderSize = 1;
            this.btnBoMon.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point);
            this.btnBoMon.Click += new System.EventHandler(this.btnBoMon_Click);
            // 
            // txtGhiChu
            // 
            this.txtGhiChu.Location = new System.Drawing.Point(14, 320);
            this.txtGhiChu.Size = new System.Drawing.Size(210, 27);
            this.txtGhiChu.Name = "txtGhiChu";
            this.txtGhiChu.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.txtGhiChu.MaxLength = 100;
            this.txtGhiChu.PlaceholderText = "Ghi chú: ít đá, ít ngọt…";
            this.txtGhiChu.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point);
            // 
            // btnLuuGhiChu
            // 
            this.btnLuuGhiChu.Location = new System.Drawing.Point(230, 319);
            this.btnLuuGhiChu.Size = new System.Drawing.Size(86, 29);
            this.btnLuuGhiChu.Name = "btnLuuGhiChu";
            this.btnLuuGhiChu.Text = "Lưu";
            this.btnLuuGhiChu.BackColor = System.Drawing.Color.FromArgb(31, 58, 52);
            this.btnLuuGhiChu.ForeColor = System.Drawing.Color.White;
            this.btnLuuGhiChu.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnLuuGhiChu.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnLuuGhiChu.UseVisualStyleBackColor = false;
            this.btnLuuGhiChu.FlatAppearance.BorderSize = 0;
            this.btnLuuGhiChu.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point);
            this.btnLuuGhiChu.Click += new System.EventHandler(this.btnLuuGhiChu_Click);
            // 
            // pnlKe
            // 
            this.pnlKe.Location = new System.Drawing.Point(14, 362);
            this.pnlKe.Size = new System.Drawing.Size(302, 1);
            this.pnlKe.Name = "pnlKe";
            this.pnlKe.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(220)))), ((int)(((byte)(231)))), ((int)(((byte)(225)))));
            this.pnlKe.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point);
            // 
            // lblKTamTinh
            // 
            this.lblKTamTinh.Location = new System.Drawing.Point(14, 372);
            this.lblKTamTinh.Name = "lblKTamTinh";
            this.lblKTamTinh.Text = "Tạm tính";
            this.lblKTamTinh.AutoSize = true;
            this.lblKTamTinh.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point);
            this.lblKTamTinh.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(31)))), ((int)(((byte)(58)))), ((int)(((byte)(52)))));
            // 
            // lblTamTinh
            // 
            this.lblTamTinh.Location = new System.Drawing.Point(156, 370);
            this.lblTamTinh.Size = new System.Drawing.Size(160, 22);
            this.lblTamTinh.Name = "lblTamTinh";
            this.lblTamTinh.Text = "0 đ";
            this.lblTamTinh.TextAlign = System.Drawing.ContentAlignment.MiddleRight;
            this.lblTamTinh.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point);
            this.lblTamTinh.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(31)))), ((int)(((byte)(58)))), ((int)(((byte)(52)))));
            // 
            // lblKGiamGia
            // 
            this.lblKGiamGia.Location = new System.Drawing.Point(14, 396);
            this.lblKGiamGia.Name = "lblKGiamGia";
            this.lblKGiamGia.Text = "Giảm giá";
            this.lblKGiamGia.AutoSize = true;
            this.lblKGiamGia.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point);
            this.lblKGiamGia.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(31)))), ((int)(((byte)(58)))), ((int)(((byte)(52)))));
            // 
            // lblGiamGia
            // 
            this.lblGiamGia.Location = new System.Drawing.Point(156, 394);
            this.lblGiamGia.Size = new System.Drawing.Size(160, 22);
            this.lblGiamGia.Name = "lblGiamGia";
            this.lblGiamGia.Text = "0 đ";
            this.lblGiamGia.TextAlign = System.Drawing.ContentAlignment.MiddleRight;
            this.lblGiamGia.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point);
            this.lblGiamGia.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(31)))), ((int)(((byte)(58)))), ((int)(((byte)(52)))));
            // 
            // lblKCanTra
            // 
            this.lblKCanTra.Location = new System.Drawing.Point(14, 428);
            this.lblKCanTra.Name = "lblKCanTra";
            this.lblKCanTra.Text = "Khách cần trả";
            this.lblKCanTra.AutoSize = true;
            this.lblKCanTra.Font = new System.Drawing.Font("Segoe UI", 11F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point);
            this.lblKCanTra.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(31)))), ((int)(((byte)(58)))), ((int)(((byte)(52)))));
            // 
            // lblCanTra
            // 
            this.lblCanTra.Location = new System.Drawing.Point(126, 420);
            this.lblCanTra.Size = new System.Drawing.Size(190, 34);
            this.lblCanTra.Name = "lblCanTra";
            this.lblCanTra.Text = "0 đ";
            this.lblCanTra.TextAlign = System.Drawing.ContentAlignment.MiddleRight;
            this.lblCanTra.Font = new System.Drawing.Font("Segoe UI", 15F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point);
            this.lblCanTra.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(31)))), ((int)(((byte)(58)))), ((int)(((byte)(52)))));
            // 
            // btnXacNhan
            // 
            this.btnXacNhan.Location = new System.Drawing.Point(14, 474);
            this.btnXacNhan.Size = new System.Drawing.Size(146, 42);
            this.btnXacNhan.Name = "btnXacNhan";
            this.btnXacNhan.Text = "Xác nhận";
            this.btnXacNhan.BackColor = System.Drawing.Color.FromArgb(31, 58, 52);
            this.btnXacNhan.ForeColor = System.Drawing.Color.White;
            this.btnXacNhan.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnXacNhan.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnXacNhan.UseVisualStyleBackColor = false;
            this.btnXacNhan.FlatAppearance.BorderSize = 0;
            this.btnXacNhan.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point);
            this.btnXacNhan.Click += new System.EventHandler(this.btnXacNhan_Click);
            // 
            // btnThanhToan
            // 
            this.btnThanhToan.Location = new System.Drawing.Point(170, 474);
            this.btnThanhToan.Size = new System.Drawing.Size(146, 42);
            this.btnThanhToan.Name = "btnThanhToan";
            this.btnThanhToan.Text = "Thanh toán";
            this.btnThanhToan.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(224)))), ((int)(((byte)(122)))), ((int)(((byte)(95)))));
            this.btnThanhToan.ForeColor = System.Drawing.Color.White;
            this.btnThanhToan.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnThanhToan.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnThanhToan.UseVisualStyleBackColor = false;
            this.btnThanhToan.FlatAppearance.BorderSize = 0;
            this.btnThanhToan.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point);
            this.btnThanhToan.Click += new System.EventHandler(this.btnThanhToan_Click);
            // 
            // FrmBanHang
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(96F, 96F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Dpi;
            this.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(244)))), ((int)(((byte)(247)))), ((int)(((byte)(245)))));
            this.ClientSize = new System.Drawing.Size(1100, 557);
            this.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point);
            this.Text = "Bán hàng";
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.None;
            this.Controls.Add(this.grpBan);
            this.Controls.Add(this.grpThucDon);
            this.Controls.Add(this.grpDon);
            this.Name = "FrmBanHang";
            this.Load += new System.EventHandler(this.FrmBanHang_Load);
            ((System.ComponentModel.ISupportInitialize)(this.dgvDon)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.dgvThucDon)).EndInit();
            this.pnlKe.ResumeLayout(false);
            this.pnlKe.PerformLayout();
            this.grpDon.ResumeLayout(false);
            this.grpDon.PerformLayout();
            this.grpThucDon.ResumeLayout(false);
            this.grpThucDon.PerformLayout();
            this.pnlMau3.ResumeLayout(false);
            this.pnlMau3.PerformLayout();
            this.pnlMau2.ResumeLayout(false);
            this.pnlMau2.PerformLayout();
            this.pnlMau1.ResumeLayout(false);
            this.pnlMau1.PerformLayout();
            this.pnlDonCho.ResumeLayout(false);
            this.pnlDonCho.PerformLayout();
            this.flpBan.ResumeLayout(false);
            this.flpBan.PerformLayout();
            this.grpBan.ResumeLayout(false);
            this.grpBan.PerformLayout();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.GroupBox grpBan;
        private System.Windows.Forms.RadioButton rdoTaiCho;
        private System.Windows.Forms.RadioButton rdoMangDi;
        private System.Windows.Forms.ComboBox cboKhuVuc;
        private System.Windows.Forms.FlowLayoutPanel flpBan;
        private System.Windows.Forms.Panel pnlDonCho;
        private System.Windows.Forms.Label lblDonCho;
        private System.Windows.Forms.ListBox lstDonCho;
        private System.Windows.Forms.Button btnDonMoi;
        private System.Windows.Forms.Panel pnlMau1;
        private System.Windows.Forms.Label lblMau1;
        private System.Windows.Forms.Panel pnlMau2;
        private System.Windows.Forms.Label lblMau2;
        private System.Windows.Forms.Panel pnlMau3;
        private System.Windows.Forms.Label lblMau3;
        private System.Windows.Forms.Label lblBanDangChon;
        private System.Windows.Forms.GroupBox grpThucDon;
        private System.Windows.Forms.TextBox txtTimMon;
        private System.Windows.Forms.ComboBox cboLoaiMon;
        private System.Windows.Forms.DataGridView dgvThucDon;
        private System.Windows.Forms.DataGridViewTextBoxColumn colTMMaMon;
        private System.Windows.Forms.DataGridViewTextBoxColumn colTMTenMon;
        private System.Windows.Forms.DataGridViewTextBoxColumn colTMDonGia;
        private System.Windows.Forms.Button btnThemVaoDon;
        private System.Windows.Forms.GroupBox grpDon;
        private System.Windows.Forms.Label lblDonInfo;
        private System.Windows.Forms.DataGridView dgvDon;
        private System.Windows.Forms.DataGridViewTextBoxColumn colDonTenMon;
        private System.Windows.Forms.DataGridViewTextBoxColumn colDonSoLuong;
        private System.Windows.Forms.DataGridViewTextBoxColumn colDonThanhTien;
        private System.Windows.Forms.Button btnTang;
        private System.Windows.Forms.Button btnGiam;
        private System.Windows.Forms.Button btnBoMon;
        private System.Windows.Forms.TextBox txtGhiChu;
        private System.Windows.Forms.Button btnLuuGhiChu;
        private System.Windows.Forms.Panel pnlKe;
        private System.Windows.Forms.Label lblKTamTinh;
        private System.Windows.Forms.Label lblTamTinh;
        private System.Windows.Forms.Label lblKGiamGia;
        private System.Windows.Forms.Label lblGiamGia;
        private System.Windows.Forms.Label lblKCanTra;
        private System.Windows.Forms.Label lblCanTra;
        private System.Windows.Forms.Button btnThanhToan;
        private System.Windows.Forms.Button btnXacNhan;
    }
}
