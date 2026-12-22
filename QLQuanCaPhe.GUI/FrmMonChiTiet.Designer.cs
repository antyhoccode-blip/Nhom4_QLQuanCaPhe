namespace QLQuanCaPhe.GUI
{
    partial class FrmMonChiTiet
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
            this.lblMaMon = new System.Windows.Forms.Label();
            this.txtMaMon = new System.Windows.Forms.TextBox();
            this.lblTenMon = new System.Windows.Forms.Label();
            this.txtTenMon = new System.Windows.Forms.TextBox();
            this.lblLoaiMon = new System.Windows.Forms.Label();
            this.cboLoaiMon = new System.Windows.Forms.ComboBox();
            this.lblDVTinh = new System.Windows.Forms.Label();
            this.cboDVTinh = new System.Windows.Forms.ComboBox();
            this.lblDonGia = new System.Windows.Forms.Label();
            this.txtDonGia = new System.Windows.Forms.TextBox();
            this.lblTrangThai = new System.Windows.Forms.Label();
            this.cboTrangThai = new System.Windows.Forms.ComboBox();
            this.picHinh = new System.Windows.Forms.PictureBox();
            this.lblHinhAnh = new System.Windows.Forms.Label();
            this.lnkChonHinh = new System.Windows.Forms.LinkLabel();
            this.lnkBoHinh = new System.Windows.Forms.LinkLabel();
            this.lblTenFile = new System.Windows.Forms.Label();
            this.btnBoQua = new System.Windows.Forms.Button();
            this.btnLuu = new System.Windows.Forms.Button();
            this.grpThongTin.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.picHinh)).BeginInit();
            this.SuspendLayout();
            // 
            // grpThongTin
            // 
            this.grpThongTin.Controls.Add(this.lblMaMon);
            this.grpThongTin.Controls.Add(this.txtMaMon);
            this.grpThongTin.Controls.Add(this.lblTenMon);
            this.grpThongTin.Controls.Add(this.txtTenMon);
            this.grpThongTin.Controls.Add(this.lblLoaiMon);
            this.grpThongTin.Controls.Add(this.cboLoaiMon);
            this.grpThongTin.Controls.Add(this.lblDVTinh);
            this.grpThongTin.Controls.Add(this.cboDVTinh);
            this.grpThongTin.Controls.Add(this.lblDonGia);
            this.grpThongTin.Controls.Add(this.txtDonGia);
            this.grpThongTin.Controls.Add(this.lblTrangThai);
            this.grpThongTin.Controls.Add(this.cboTrangThai);
            this.grpThongTin.Controls.Add(this.picHinh);
            this.grpThongTin.Controls.Add(this.lblHinhAnh);
            this.grpThongTin.Controls.Add(this.lnkChonHinh);
            this.grpThongTin.Controls.Add(this.lnkBoHinh);
            this.grpThongTin.Controls.Add(this.lblTenFile);
            this.grpThongTin.Location = new System.Drawing.Point(16, 12);
            this.grpThongTin.Size = new System.Drawing.Size(528, 324);
            this.grpThongTin.Name = "grpThongTin";
            this.grpThongTin.Text = "Thông tin món";
            this.grpThongTin.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point);
            this.grpThongTin.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(31)))), ((int)(((byte)(58)))), ((int)(((byte)(52)))));
            this.grpThongTin.BackColor = System.Drawing.Color.White;
            // 
            // lblMaMon
            // 
            this.lblMaMon.Location = new System.Drawing.Point(16, 30);
            this.lblMaMon.Name = "lblMaMon";
            this.lblMaMon.Text = "Mã món";
            this.lblMaMon.AutoSize = true;
            this.lblMaMon.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point);
            this.lblMaMon.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(31)))), ((int)(((byte)(58)))), ((int)(((byte)(52)))));
            // 
            // txtMaMon
            // 
            this.txtMaMon.Location = new System.Drawing.Point(16, 56);
            this.txtMaMon.Size = new System.Drawing.Size(150, 27);
            this.txtMaMon.Name = "txtMaMon";
            this.txtMaMon.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.txtMaMon.ReadOnly = true;
            this.txtMaMon.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(238)))), ((int)(((byte)(243)))), ((int)(((byte)(240)))));
            this.txtMaMon.TabStop = false;
            this.txtMaMon.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point);
            // 
            // lblTenMon
            // 
            this.lblTenMon.Location = new System.Drawing.Point(184, 30);
            this.lblTenMon.Name = "lblTenMon";
            this.lblTenMon.Text = "Tên món *";
            this.lblTenMon.AutoSize = true;
            this.lblTenMon.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point);
            this.lblTenMon.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(31)))), ((int)(((byte)(58)))), ((int)(((byte)(52)))));
            // 
            // txtTenMon
            // 
            this.txtTenMon.Location = new System.Drawing.Point(184, 56);
            this.txtTenMon.Size = new System.Drawing.Size(328, 27);
            this.txtTenMon.Name = "txtTenMon";
            this.txtTenMon.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.txtTenMon.MaxLength = 100;
            this.txtTenMon.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point);
            // 
            // lblLoaiMon
            // 
            this.lblLoaiMon.Location = new System.Drawing.Point(16, 94);
            this.lblLoaiMon.Name = "lblLoaiMon";
            this.lblLoaiMon.Text = "Loại món *";
            this.lblLoaiMon.AutoSize = true;
            this.lblLoaiMon.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point);
            this.lblLoaiMon.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(31)))), ((int)(((byte)(58)))), ((int)(((byte)(52)))));
            // 
            // cboLoaiMon
            // 
            this.cboLoaiMon.Location = new System.Drawing.Point(16, 120);
            this.cboLoaiMon.Size = new System.Drawing.Size(240, 28);
            this.cboLoaiMon.Name = "cboLoaiMon";
            this.cboLoaiMon.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cboLoaiMon.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.cboLoaiMon.FormattingEnabled = true;
            this.cboLoaiMon.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point);
            // 
            // lblDVTinh
            // 
            this.lblDVTinh.Location = new System.Drawing.Point(272, 94);
            this.lblDVTinh.Name = "lblDVTinh";
            this.lblDVTinh.Text = "Đơn vị tính *";
            this.lblDVTinh.AutoSize = true;
            this.lblDVTinh.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point);
            this.lblDVTinh.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(31)))), ((int)(((byte)(58)))), ((int)(((byte)(52)))));
            // 
            // cboDVTinh
            // 
            this.cboDVTinh.Items.AddRange(new object[] {
            "ly",
            "cái",
            "phần"});
            this.cboDVTinh.Location = new System.Drawing.Point(272, 120);
            this.cboDVTinh.Size = new System.Drawing.Size(240, 28);
            this.cboDVTinh.Name = "cboDVTinh";
            this.cboDVTinh.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cboDVTinh.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.cboDVTinh.FormattingEnabled = true;
            this.cboDVTinh.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point);
            // 
            // lblDonGia
            // 
            this.lblDonGia.Location = new System.Drawing.Point(16, 158);
            this.lblDonGia.Name = "lblDonGia";
            this.lblDonGia.Text = "Đơn giá (đồng) *";
            this.lblDonGia.AutoSize = true;
            this.lblDonGia.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point);
            this.lblDonGia.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(31)))), ((int)(((byte)(58)))), ((int)(((byte)(52)))));
            // 
            // txtDonGia
            // 
            this.txtDonGia.Location = new System.Drawing.Point(16, 184);
            this.txtDonGia.Size = new System.Drawing.Size(240, 27);
            this.txtDonGia.Name = "txtDonGia";
            this.txtDonGia.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.txtDonGia.TextAlign = System.Windows.Forms.HorizontalAlignment.Right;
            this.txtDonGia.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point);
            // 
            // lblTrangThai
            // 
            this.lblTrangThai.Location = new System.Drawing.Point(272, 158);
            this.lblTrangThai.Name = "lblTrangThai";
            this.lblTrangThai.Text = "Trạng thái";
            this.lblTrangThai.AutoSize = true;
            this.lblTrangThai.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point);
            this.lblTrangThai.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(31)))), ((int)(((byte)(58)))), ((int)(((byte)(52)))));
            // 
            // cboTrangThai
            // 
            this.cboTrangThai.Items.AddRange(new object[] {
            "Đang bán",
            "Ngừng bán"});
            this.cboTrangThai.Location = new System.Drawing.Point(272, 184);
            this.cboTrangThai.Size = new System.Drawing.Size(240, 28);
            this.cboTrangThai.Name = "cboTrangThai";
            this.cboTrangThai.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cboTrangThai.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.cboTrangThai.FormattingEnabled = true;
            this.cboTrangThai.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point);
            // 
            // picHinh
            // 
            this.picHinh.Location = new System.Drawing.Point(16, 228);
            this.picHinh.Size = new System.Drawing.Size(76, 76);
            this.picHinh.Name = "picHinh";
            this.picHinh.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(240)))), ((int)(((byte)(245)))), ((int)(((byte)(242)))));
            this.picHinh.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.picHinh.SizeMode = System.Windows.Forms.PictureBoxSizeMode.Zoom;
            this.picHinh.TabStop = false;
            this.picHinh.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point);
            // 
            // lblHinhAnh
            // 
            this.lblHinhAnh.Location = new System.Drawing.Point(104, 232);
            this.lblHinhAnh.Name = "lblHinhAnh";
            this.lblHinhAnh.Text = "Hình ảnh món";
            this.lblHinhAnh.AutoSize = true;
            this.lblHinhAnh.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point);
            this.lblHinhAnh.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(31)))), ((int)(((byte)(58)))), ((int)(((byte)(52)))));
            // 
            // lnkChonHinh
            // 
            this.lnkChonHinh.Location = new System.Drawing.Point(104, 258);
            this.lnkChonHinh.Name = "lnkChonHinh";
            this.lnkChonHinh.Text = "Chọn hình ảnh";
            this.lnkChonHinh.AutoSize = true;
            this.lnkChonHinh.LinkColor = System.Drawing.Color.FromArgb(((int)(((byte)(31)))), ((int)(((byte)(58)))), ((int)(((byte)(52)))));
            this.lnkChonHinh.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point);
            this.lnkChonHinh.LinkClicked += new System.Windows.Forms.LinkLabelLinkClickedEventHandler(this.lnkChonHinh_LinkClicked);
            // 
            // lnkBoHinh
            // 
            this.lnkBoHinh.Location = new System.Drawing.Point(220, 258);
            this.lnkBoHinh.Name = "lnkBoHinh";
            this.lnkBoHinh.Text = "Bỏ hình";
            this.lnkBoHinh.AutoSize = true;
            this.lnkBoHinh.LinkColor = System.Drawing.Color.FromArgb(((int)(((byte)(166)))), ((int)(((byte)(61)))), ((int)(((byte)(42)))));
            this.lnkBoHinh.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point);
            this.lnkBoHinh.LinkClicked += new System.Windows.Forms.LinkLabelLinkClickedEventHandler(this.lnkBoHinh_LinkClicked);
            // 
            // lblTenFile
            // 
            this.lblTenFile.Location = new System.Drawing.Point(104, 282);
            this.lblTenFile.Name = "lblTenFile";
            this.lblTenFile.Text = "Chưa có hình";
            this.lblTenFile.AutoSize = true;
            this.lblTenFile.Font = new System.Drawing.Font("Segoe UI", 8.5F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point);
            this.lblTenFile.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(96)))), ((int)(((byte)(112)))), ((int)(((byte)(106)))));
            // 
            // btnBoQua
            // 
            this.btnBoQua.Location = new System.Drawing.Point(288, 352);
            this.btnBoQua.Size = new System.Drawing.Size(120, 40);
            this.btnBoQua.Name = "btnBoQua";
            this.btnBoQua.Text = "Bỏ qua";
            this.btnBoQua.BackColor = System.Drawing.Color.FromArgb(31, 58, 52);
            this.btnBoQua.ForeColor = System.Drawing.Color.White;
            this.btnBoQua.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnBoQua.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnBoQua.UseVisualStyleBackColor = false;
            this.btnBoQua.FlatAppearance.BorderSize = 0;
            this.btnBoQua.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point);
            this.btnBoQua.Click += new System.EventHandler(this.btnBoQua_Click);
            // 
            // btnLuu
            // 
            this.btnLuu.Location = new System.Drawing.Point(416, 352);
            this.btnLuu.Size = new System.Drawing.Size(128, 40);
            this.btnLuu.Name = "btnLuu";
            this.btnLuu.Text = "Lưu món";
            this.btnLuu.BackColor = System.Drawing.Color.FromArgb(31, 58, 52);
            this.btnLuu.ForeColor = System.Drawing.Color.White;
            this.btnLuu.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnLuu.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnLuu.UseVisualStyleBackColor = false;
            this.btnLuu.FlatAppearance.BorderSize = 0;
            this.btnLuu.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point);
            this.btnLuu.Click += new System.EventHandler(this.btnLuu_Click);
            // 
            // FrmMonChiTiet
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(96F, 96F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Dpi;
            this.BackColor = System.Drawing.Color.White;
            this.ClientSize = new System.Drawing.Size(560, 410);
            this.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point);
            this.Text = "Thêm món";
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedDialog;
            this.MaximizeBox = false;
            this.MinimizeBox = false;
            this.ShowInTaskbar = false;
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterParent;
            this.AcceptButton = this.btnLuu;
            this.CancelButton = this.btnBoQua;
            this.Controls.Add(this.grpThongTin);
            this.Controls.Add(this.btnBoQua);
            this.Controls.Add(this.btnLuu);
            this.Name = "FrmMonChiTiet";
            this.Load += new System.EventHandler(this.FrmMonChiTiet_Load);
            ((System.ComponentModel.ISupportInitialize)(this.picHinh)).EndInit();
            this.grpThongTin.ResumeLayout(false);
            this.grpThongTin.PerformLayout();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.GroupBox grpThongTin;
        private System.Windows.Forms.Label lblMaMon;
        private System.Windows.Forms.TextBox txtMaMon;
        private System.Windows.Forms.Label lblTenMon;
        private System.Windows.Forms.TextBox txtTenMon;
        private System.Windows.Forms.Label lblLoaiMon;
        private System.Windows.Forms.ComboBox cboLoaiMon;
        private System.Windows.Forms.Label lblDVTinh;
        private System.Windows.Forms.ComboBox cboDVTinh;
        private System.Windows.Forms.Label lblDonGia;
        private System.Windows.Forms.TextBox txtDonGia;
        private System.Windows.Forms.Label lblTrangThai;
        private System.Windows.Forms.ComboBox cboTrangThai;
        private System.Windows.Forms.PictureBox picHinh;
        private System.Windows.Forms.Label lblHinhAnh;
        private System.Windows.Forms.LinkLabel lnkChonHinh;
        private System.Windows.Forms.LinkLabel lnkBoHinh;
        private System.Windows.Forms.Label lblTenFile;
        private System.Windows.Forms.Button btnBoQua;
        private System.Windows.Forms.Button btnLuu;
    }
}
