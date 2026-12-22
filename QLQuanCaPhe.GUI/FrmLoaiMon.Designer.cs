namespace QLQuanCaPhe.GUI
{
    partial class FrmLoaiMon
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
            this.lblMaLoai = new System.Windows.Forms.Label();
            this.txtMaLoai = new System.Windows.Forms.TextBox();
            this.lblTenLoai = new System.Windows.Forms.Label();
            this.txtTenLoai = new System.Windows.Forms.TextBox();
            this.lblNhomLoai = new System.Windows.Forms.Label();
            this.cboNhomLoai = new System.Windows.Forms.ComboBox();
            this.btnThem = new System.Windows.Forms.Button();
            this.btnSua = new System.Windows.Forms.Button();
            this.btnXoa = new System.Windows.Forms.Button();
            this.btnLamMoi = new System.Windows.Forms.Button();
            this.grpTimKiem = new System.Windows.Forms.GroupBox();
            this.txtTim = new System.Windows.Forms.TextBox();
            this.lblLocNhom = new System.Windows.Forms.Label();
            this.cboLocNhom = new System.Windows.Forms.ComboBox();
            this.btnTim = new System.Windows.Forms.Button();
            this.dgvLoaiMon = new System.Windows.Forms.DataGridView();
            this.colMaLoai = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colTenLoai = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colNhomLoai = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colSoMon = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.grpThongTin.SuspendLayout();
            this.grpTimKiem.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dgvLoaiMon)).BeginInit();
            this.SuspendLayout();
            // 
            // grpThongTin
            // 
            this.grpThongTin.Name = "grpThongTin";
            this.grpThongTin.Location = new System.Drawing.Point(16, 10);
            this.grpThongTin.Size = new System.Drawing.Size(340, 308);
            this.grpThongTin.Text = "Thông tin loại món";
            this.grpThongTin.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point);
            this.grpThongTin.ForeColor = System.Drawing.Color.FromArgb(31, 58, 52);
            this.grpThongTin.BackColor = System.Drawing.Color.White;
            this.grpThongTin.TabStop = false;
            this.grpThongTin.Controls.Add(this.lblMaLoai);
            this.grpThongTin.Controls.Add(this.txtMaLoai);
            this.grpThongTin.Controls.Add(this.lblTenLoai);
            this.grpThongTin.Controls.Add(this.txtTenLoai);
            this.grpThongTin.Controls.Add(this.lblNhomLoai);
            this.grpThongTin.Controls.Add(this.cboNhomLoai);
            this.grpThongTin.Controls.Add(this.btnThem);
            this.grpThongTin.Controls.Add(this.btnSua);
            this.grpThongTin.Controls.Add(this.btnXoa);
            this.grpThongTin.Controls.Add(this.btnLamMoi);
            // 
            // lblMaLoai
            // 
            this.lblMaLoai.Name = "lblMaLoai";
            this.lblMaLoai.AutoSize = true;
            this.lblMaLoai.Location = new System.Drawing.Point(16, 40);
            this.lblMaLoai.Text = "Mã loại";
            this.lblMaLoai.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point);
            this.lblMaLoai.ForeColor = System.Drawing.Color.FromArgb(31, 58, 52);
            // 
            // txtMaLoai
            // 
            this.txtMaLoai.Name = "txtMaLoai";
            this.txtMaLoai.Location = new System.Drawing.Point(109, 34);
            this.txtMaLoai.Size = new System.Drawing.Size(215, 30);
            this.txtMaLoai.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.txtMaLoai.Font = new System.Drawing.Font("Segoe UI", 10.5F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point);
            this.txtMaLoai.ForeColor = System.Drawing.Color.FromArgb(31, 58, 52);
            this.txtMaLoai.ReadOnly = true;
            this.txtMaLoai.TabStop = false;
            this.txtMaLoai.BackColor = System.Drawing.Color.FromArgb(238, 243, 240);
            // 
            // lblTenLoai
            // 
            this.lblTenLoai.Name = "lblTenLoai";
            this.lblTenLoai.AutoSize = true;
            this.lblTenLoai.Location = new System.Drawing.Point(16, 88);
            this.lblTenLoai.Text = "Tên loại *";
            this.lblTenLoai.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point);
            this.lblTenLoai.ForeColor = System.Drawing.Color.FromArgb(31, 58, 52);
            // 
            // txtTenLoai
            // 
            this.txtTenLoai.Name = "txtTenLoai";
            this.txtTenLoai.Location = new System.Drawing.Point(109, 82);
            this.txtTenLoai.Size = new System.Drawing.Size(215, 30);
            this.txtTenLoai.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.txtTenLoai.Font = new System.Drawing.Font("Segoe UI", 10.5F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point);
            this.txtTenLoai.ForeColor = System.Drawing.Color.FromArgb(31, 58, 52);
            this.txtTenLoai.MaxLength = 50;
            this.txtTenLoai.TabIndex = 0;
            // 
            // lblNhomLoai
            // 
            this.lblNhomLoai.Name = "lblNhomLoai";
            this.lblNhomLoai.AutoSize = true;
            this.lblNhomLoai.Location = new System.Drawing.Point(16, 136);
            this.lblNhomLoai.Text = "Nhóm loại *";
            this.lblNhomLoai.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point);
            this.lblNhomLoai.ForeColor = System.Drawing.Color.FromArgb(31, 58, 52);
            // 
            // cboNhomLoai
            // 
            this.cboNhomLoai.Name = "cboNhomLoai";
            this.cboNhomLoai.Location = new System.Drawing.Point(109, 130);
            this.cboNhomLoai.Size = new System.Drawing.Size(215, 31);
            this.cboNhomLoai.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cboNhomLoai.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.cboNhomLoai.Font = new System.Drawing.Font("Segoe UI", 10.5F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point);
            this.cboNhomLoai.ForeColor = System.Drawing.Color.FromArgb(31, 58, 52);
            this.cboNhomLoai.FormattingEnabled = true;
            this.cboNhomLoai.TabIndex = 1;
            this.cboNhomLoai.Items.AddRange(new object[] {
            "Đồ uống",
            "Bánh"});
            //
            // btnThem
            // 
            this.btnThem.Name = "btnThem";
            this.btnThem.Location = new System.Drawing.Point(15, 182);
            this.btnThem.Size = new System.Drawing.Size(150, 34);
            this.btnThem.Text = "Thêm";
            this.btnThem.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnThem.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnThem.UseVisualStyleBackColor = false;
            this.btnThem.BackColor = System.Drawing.Color.FromArgb(31, 58, 52);
            this.btnThem.ForeColor = System.Drawing.Color.White;
            this.btnThem.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point);
            this.btnThem.FlatAppearance.BorderSize = 0;
            this.btnThem.TabIndex = 2;
            this.btnThem.Click += new System.EventHandler(this.btnThem_Click);
            // 
            // btnSua
            // 
            this.btnSua.Name = "btnSua";
            this.btnSua.Location = new System.Drawing.Point(174, 182);
            this.btnSua.Size = new System.Drawing.Size(150, 34);
            this.btnSua.Text = "Sửa";
            this.btnSua.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnSua.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnSua.UseVisualStyleBackColor = false;
            this.btnSua.BackColor = System.Drawing.Color.White;
            this.btnSua.ForeColor = System.Drawing.Color.FromArgb(31, 58, 52);
            this.btnSua.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point);
            this.btnSua.FlatAppearance.BorderColor = System.Drawing.Color.FromArgb(31, 58, 52);
            this.btnSua.FlatAppearance.BorderSize = 1;
            this.btnSua.TabIndex = 3;
            this.btnSua.Click += new System.EventHandler(this.btnSua_Click);
            // 
            // btnXoa
            // 
            this.btnXoa.Name = "btnXoa";
            this.btnXoa.Location = new System.Drawing.Point(15, 232);
            this.btnXoa.Size = new System.Drawing.Size(150, 34);
            this.btnXoa.Text = "Xóa";
            this.btnXoa.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnXoa.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnXoa.UseVisualStyleBackColor = false;
            this.btnXoa.BackColor = System.Drawing.Color.White;
            this.btnXoa.ForeColor = System.Drawing.Color.FromArgb(166, 61, 42);
            this.btnXoa.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point);
            this.btnXoa.FlatAppearance.BorderColor = System.Drawing.Color.FromArgb(224, 122, 95);
            this.btnXoa.FlatAppearance.BorderSize = 1;
            this.btnXoa.TabIndex = 4;
            this.btnXoa.Click += new System.EventHandler(this.btnXoa_Click);
            // 
            // btnLamMoi
            // 
            this.btnLamMoi.Name = "btnLamMoi";
            this.btnLamMoi.Location = new System.Drawing.Point(174, 232);
            this.btnLamMoi.Size = new System.Drawing.Size(150, 34);
            this.btnLamMoi.Text = "Làm mới";
            this.btnLamMoi.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnLamMoi.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnLamMoi.UseVisualStyleBackColor = false;
            this.btnLamMoi.BackColor = System.Drawing.Color.FromArgb(31, 58, 52);
            this.btnLamMoi.ForeColor = System.Drawing.Color.White;
            this.btnLamMoi.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point);
            this.btnLamMoi.FlatAppearance.BorderColor = System.Drawing.Color.FromArgb(127, 174, 139);
            this.btnLamMoi.FlatAppearance.BorderSize = 1;
            this.btnLamMoi.TabIndex = 5;
            this.btnLamMoi.Click += new System.EventHandler(this.btnLamMoi_Click);
            //
            // grpTimKiem
            // 
            this.grpTimKiem.Name = "grpTimKiem";
            this.grpTimKiem.Location = new System.Drawing.Point(372, 10);
            this.grpTimKiem.Size = new System.Drawing.Size(712, 73);
            this.grpTimKiem.Text = "Tìm kiếm";
            this.grpTimKiem.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point);
            this.grpTimKiem.ForeColor = System.Drawing.Color.FromArgb(31, 58, 52);
            this.grpTimKiem.BackColor = System.Drawing.Color.White;
            this.grpTimKiem.Anchor = ((System.Windows.Forms.AnchorStyles)(((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left) | System.Windows.Forms.AnchorStyles.Right)));
            this.grpTimKiem.Controls.Add(this.txtTim);
            this.grpTimKiem.Controls.Add(this.lblLocNhom);
            this.grpTimKiem.Controls.Add(this.cboLocNhom);
            this.grpTimKiem.Controls.Add(this.btnTim);
            // 
            // txtTim
            // 
            this.txtTim.Name = "txtTim";
            this.txtTim.Location = new System.Drawing.Point(14, 30);
            this.txtTim.Size = new System.Drawing.Size(300, 30);
            this.txtTim.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.txtTim.Font = new System.Drawing.Font("Segoe UI", 10.5F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point);
            this.txtTim.ForeColor = System.Drawing.Color.FromArgb(31, 58, 52);
            this.txtTim.PlaceholderText = "Nhập mã hoặc tên loại...";
            this.txtTim.KeyDown += new System.Windows.Forms.KeyEventHandler(this.txtTim_KeyDown);
            // 
            // lblLocNhom
            // 
            this.lblLocNhom.Name = "lblLocNhom";
            this.lblLocNhom.AutoSize = true;
            this.lblLocNhom.Location = new System.Drawing.Point(330, 34);
            this.lblLocNhom.Text = "Nhóm:";
            this.lblLocNhom.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point);
            this.lblLocNhom.ForeColor = System.Drawing.Color.FromArgb(31, 58, 52);
            // 
            // cboLocNhom
            // 
            this.cboLocNhom.Name = "cboLocNhom";
            this.cboLocNhom.Location = new System.Drawing.Point(378, 30);
            this.cboLocNhom.Size = new System.Drawing.Size(170, 31);
            this.cboLocNhom.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cboLocNhom.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.cboLocNhom.Font = new System.Drawing.Font("Segoe UI", 10.5F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point);
            this.cboLocNhom.ForeColor = System.Drawing.Color.FromArgb(31, 58, 52);
            this.cboLocNhom.FormattingEnabled = true;
            this.cboLocNhom.Items.AddRange(new object[] {
            "Tất cả",
            "Đồ uống",
            "Bánh"});
            this.cboLocNhom.SelectedIndexChanged += new System.EventHandler(this.cboLocNhom_SelectedIndexChanged);
            // 
            // btnTim
            // 
            this.btnTim.Name = "btnTim";
            this.btnTim.Location = new System.Drawing.Point(562, 28);
            this.btnTim.Size = new System.Drawing.Size(136, 32);
            this.btnTim.Text = "Tìm";
            this.btnTim.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnTim.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnTim.UseVisualStyleBackColor = false;
            this.btnTim.BackColor = System.Drawing.Color.FromArgb(224, 122, 95);
            this.btnTim.ForeColor = System.Drawing.Color.White;
            this.btnTim.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point);
            this.btnTim.FlatAppearance.BorderSize = 0;
            this.btnTim.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right)));
            this.btnTim.Click += new System.EventHandler(this.btnTim_Click);
            // 
            // dgvLoaiMon
            // 
            this.dgvLoaiMon.Name = "dgvLoaiMon";
            this.dgvLoaiMon.Location = new System.Drawing.Point(372, 102);
            this.dgvLoaiMon.Size = new System.Drawing.Size(712, 429);
            this.dgvLoaiMon.Anchor = ((System.Windows.Forms.AnchorStyles)((((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom) | System.Windows.Forms.AnchorStyles.Left) | System.Windows.Forms.AnchorStyles.Right)));
            this.dgvLoaiMon.AllowUserToAddRows = false;
            this.dgvLoaiMon.AllowUserToDeleteRows = false;
            this.dgvLoaiMon.AllowUserToResizeRows = false;
            this.dgvLoaiMon.ReadOnly = true;
            this.dgvLoaiMon.MultiSelect = false;
            this.dgvLoaiMon.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;
            this.dgvLoaiMon.BackgroundColor = System.Drawing.Color.White;
            this.dgvLoaiMon.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.dgvLoaiMon.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.DisableResizing;
            this.dgvLoaiMon.ColumnHeadersHeight = 34;
            this.dgvLoaiMon.RowHeadersWidth = 28;
            this.dgvLoaiMon.RowHeadersWidthSizeMode = System.Windows.Forms.DataGridViewRowHeadersWidthSizeMode.DisableResizing;
            this.dgvLoaiMon.AutoSizeColumnsMode = System.Windows.Forms.DataGridViewAutoSizeColumnsMode.Fill;
            this.dgvLoaiMon.RowTemplate.Height = 30;
            this.dgvLoaiMon.Columns.AddRange(new System.Windows.Forms.DataGridViewColumn[] {
            this.colMaLoai,
            this.colTenLoai,
            this.colNhomLoai,
            this.colSoMon});
            this.dgvLoaiMon.SelectionChanged += new System.EventHandler(this.dgvLoaiMon_SelectionChanged);
            this.dgvLoaiMon.CellFormatting += new System.Windows.Forms.DataGridViewCellFormattingEventHandler(this.dgvLoaiMon_CellFormatting);
            // 
            // colMaLoai
            // 
            this.colMaLoai.Name = "colMaLoai";
            this.colMaLoai.DataPropertyName = "MaLoai";
            this.colMaLoai.HeaderText = "Mã loại";
            this.colMaLoai.FillWeight = 110F;
            this.colMaLoai.ReadOnly = true;
            this.colMaLoai.SortMode = System.Windows.Forms.DataGridViewColumnSortMode.NotSortable;
            // 
            // colTenLoai
            // 
            this.colTenLoai.Name = "colTenLoai";
            this.colTenLoai.DataPropertyName = "TenLoai";
            this.colTenLoai.HeaderText = "Tên loại";
            this.colTenLoai.FillWeight = 260F;
            this.colTenLoai.ReadOnly = true;
            this.colTenLoai.SortMode = System.Windows.Forms.DataGridViewColumnSortMode.NotSortable;
            // 
            // colNhomLoai
            // 
            this.colNhomLoai.Name = "colNhomLoai";
            this.colNhomLoai.DataPropertyName = "NhomLoai";
            this.colNhomLoai.HeaderText = "Nhóm loại";
            this.colNhomLoai.FillWeight = 170F;
            this.colNhomLoai.ReadOnly = true;
            this.colNhomLoai.SortMode = System.Windows.Forms.DataGridViewColumnSortMode.NotSortable;
            // 
            // colSoMon
            // 
            this.colSoMon.Name = "colSoMon";
            this.colSoMon.DataPropertyName = "SoMon";
            this.colSoMon.HeaderText = "Số món";
            this.colSoMon.FillWeight = 144F;
            this.colSoMon.ReadOnly = true;
            this.colSoMon.SortMode = System.Windows.Forms.DataGridViewColumnSortMode.NotSortable;
            // 
            // FrmLoaiMon
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(96F, 96F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Dpi;
            this.BackColor = System.Drawing.Color.FromArgb(244, 247, 245);
            this.ClientSize = new System.Drawing.Size(1100, 557);
            this.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point);
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.None;
            this.Text = "Loại món";
            this.Controls.Add(this.grpThongTin);
            this.Controls.Add(this.grpTimKiem);
            this.Controls.Add(this.dgvLoaiMon);
            this.Name = "FrmLoaiMon";
            this.Load += new System.EventHandler(this.FrmLoaiMon_Load);
            ((System.ComponentModel.ISupportInitialize)(this.dgvLoaiMon)).EndInit();
            this.grpTimKiem.ResumeLayout(false);
            this.grpTimKiem.PerformLayout();
            this.grpThongTin.ResumeLayout(false);
            this.grpThongTin.PerformLayout();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.GroupBox grpThongTin;
        private System.Windows.Forms.Label lblMaLoai;
        private System.Windows.Forms.TextBox txtMaLoai;
        private System.Windows.Forms.Label lblTenLoai;
        private System.Windows.Forms.TextBox txtTenLoai;
        private System.Windows.Forms.Label lblNhomLoai;
        private System.Windows.Forms.ComboBox cboNhomLoai;
        private System.Windows.Forms.Button btnThem;
        private System.Windows.Forms.Button btnSua;
        private System.Windows.Forms.Button btnXoa;
        private System.Windows.Forms.Button btnLamMoi;
        private System.Windows.Forms.GroupBox grpTimKiem;
        private System.Windows.Forms.TextBox txtTim;
        private System.Windows.Forms.Label lblLocNhom;
        private System.Windows.Forms.ComboBox cboLocNhom;
        private System.Windows.Forms.Button btnTim;
        private System.Windows.Forms.DataGridView dgvLoaiMon;
        private System.Windows.Forms.DataGridViewTextBoxColumn colMaLoai;
        private System.Windows.Forms.DataGridViewTextBoxColumn colTenLoai;
        private System.Windows.Forms.DataGridViewTextBoxColumn colNhomLoai;
        private System.Windows.Forms.DataGridViewTextBoxColumn colSoMon;
    }
}
