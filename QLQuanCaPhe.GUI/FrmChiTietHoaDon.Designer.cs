namespace QLQuanCaPhe.GUI
{
    partial class FrmChiTietHoaDon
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
            this.lblTieuDe = new System.Windows.Forms.Label();
            this.lblTrangThai = new System.Windows.Forms.Label();
            this.grpChiTiet = new System.Windows.Forms.GroupBox();
            this.lblKThoiGian = new System.Windows.Forms.Label();
            this.lblThoiGian = new System.Windows.Forms.Label();
            this.lblKNhanVien = new System.Windows.Forms.Label();
            this.lblNhanVien = new System.Windows.Forms.Label();
            this.lblKKhach = new System.Windows.Forms.Label();
            this.lblKhach = new System.Windows.Forms.Label();
            this.lblKHinhThuc = new System.Windows.Forms.Label();
            this.lblHinhThuc = new System.Windows.Forms.Label();
            this.dgvChiTiet = new System.Windows.Forms.DataGridView();
            this.colTenMon = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colSoLuong = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colDonGia = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colThanhTien = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colGhiChu = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.lblKTongHang = new System.Windows.Forms.Label();
            this.lblTongHang = new System.Windows.Forms.Label();
            this.lblKGiamGia = new System.Windows.Forms.Label();
            this.lblGiamGia = new System.Windows.Forms.Label();
            this.lblKCanTra = new System.Windows.Forms.Label();
            this.lblCanTra = new System.Windows.Forms.Label();
            this.lblThanhToan = new System.Windows.Forms.Label();
            this.btnHuy = new System.Windows.Forms.Button();
            this.btnInLai = new System.Windows.Forms.Button();
            this.btnDong = new System.Windows.Forms.Button();
            this.grpChiTiet.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dgvChiTiet)).BeginInit();
            this.SuspendLayout();
            // 
            // lblTieuDe
            // 
            this.lblTieuDe.Location = new System.Drawing.Point(14, 12);
            this.lblTieuDe.Name = "lblTieuDe";
            this.lblTieuDe.Text = "Hóa đơn";
            this.lblTieuDe.AutoSize = true;
            this.lblTieuDe.Font = new System.Drawing.Font("Segoe UI", 14F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point);
            this.lblTieuDe.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(31)))), ((int)(((byte)(58)))), ((int)(((byte)(52)))));
            // 
            // lblTrangThai
            // 
            this.lblTrangThai.Location = new System.Drawing.Point(360, 16);
            this.lblTrangThai.Size = new System.Drawing.Size(224, 24);
            this.lblTrangThai.Name = "lblTrangThai";
            this.lblTrangThai.Text = "";
            this.lblTrangThai.TextAlign = System.Drawing.ContentAlignment.MiddleRight;
            this.lblTrangThai.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point);
            this.lblTrangThai.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(166)))), ((int)(((byte)(61)))), ((int)(((byte)(42)))));
            // 
            // grpChiTiet
            // 
            this.grpChiTiet.Controls.Add(this.lblKThoiGian);
            this.grpChiTiet.Controls.Add(this.lblThoiGian);
            this.grpChiTiet.Controls.Add(this.lblKNhanVien);
            this.grpChiTiet.Controls.Add(this.lblNhanVien);
            this.grpChiTiet.Controls.Add(this.lblKKhach);
            this.grpChiTiet.Controls.Add(this.lblKhach);
            this.grpChiTiet.Controls.Add(this.lblKHinhThuc);
            this.grpChiTiet.Controls.Add(this.lblHinhThuc);
            this.grpChiTiet.Controls.Add(this.dgvChiTiet);
            this.grpChiTiet.Controls.Add(this.lblKTongHang);
            this.grpChiTiet.Controls.Add(this.lblTongHang);
            this.grpChiTiet.Controls.Add(this.lblKGiamGia);
            this.grpChiTiet.Controls.Add(this.lblGiamGia);
            this.grpChiTiet.Controls.Add(this.lblKCanTra);
            this.grpChiTiet.Controls.Add(this.lblCanTra);
            this.grpChiTiet.Controls.Add(this.lblThanhToan);
            this.grpChiTiet.Location = new System.Drawing.Point(16, 50);
            this.grpChiTiet.Size = new System.Drawing.Size(568, 440);
            this.grpChiTiet.Name = "grpChiTiet";
            this.grpChiTiet.Text = "Chi tiết hóa đơn";
            this.grpChiTiet.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point);
            this.grpChiTiet.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(31)))), ((int)(((byte)(58)))), ((int)(((byte)(52)))));
            this.grpChiTiet.BackColor = System.Drawing.Color.White;
            // 
            // lblKThoiGian
            // 
            this.lblKThoiGian.Location = new System.Drawing.Point(16, 28);
            this.lblKThoiGian.Name = "lblKThoiGian";
            this.lblKThoiGian.Text = "Thời gian lập";
            this.lblKThoiGian.AutoSize = true;
            this.lblKThoiGian.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point);
            this.lblKThoiGian.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(96)))), ((int)(((byte)(112)))), ((int)(((byte)(106)))));
            // 
            // lblThoiGian
            // 
            this.lblThoiGian.Location = new System.Drawing.Point(16, 46);
            this.lblThoiGian.Name = "lblThoiGian";
            this.lblThoiGian.Text = "—";
            this.lblThoiGian.AutoSize = false;
            this.lblThoiGian.AutoEllipsis = true;
            this.lblThoiGian.Size = new System.Drawing.Size(250, 24);
            this.lblThoiGian.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point);
            this.lblThoiGian.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(31)))), ((int)(((byte)(58)))), ((int)(((byte)(52)))));
            // 
            // lblKNhanVien
            // 
            this.lblKNhanVien.Location = new System.Drawing.Point(300, 28);
            this.lblKNhanVien.Name = "lblKNhanVien";
            this.lblKNhanVien.Text = "Nhân viên";
            this.lblKNhanVien.AutoSize = true;
            this.lblKNhanVien.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point);
            this.lblKNhanVien.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(96)))), ((int)(((byte)(112)))), ((int)(((byte)(106)))));
            // 
            // lblNhanVien
            // 
            this.lblNhanVien.Location = new System.Drawing.Point(300, 46);
            this.lblNhanVien.Name = "lblNhanVien";
            this.lblNhanVien.Text = "—";
            this.lblNhanVien.AutoSize = false;
            this.lblNhanVien.AutoEllipsis = true;
            this.lblNhanVien.Size = new System.Drawing.Size(250, 24);
            this.lblNhanVien.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point);
            this.lblNhanVien.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(31)))), ((int)(((byte)(58)))), ((int)(((byte)(52)))));
            // 
            // lblKKhach
            // 
            this.lblKKhach.Location = new System.Drawing.Point(16, 76);
            this.lblKKhach.Name = "lblKKhach";
            this.lblKKhach.Text = "Khách hàng";
            this.lblKKhach.AutoSize = true;
            this.lblKKhach.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point);
            this.lblKKhach.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(96)))), ((int)(((byte)(112)))), ((int)(((byte)(106)))));
            // 
            // lblKhach
            // 
            this.lblKhach.Location = new System.Drawing.Point(16, 94);
            this.lblKhach.Name = "lblKhach";
            this.lblKhach.Text = "—";
            this.lblKhach.AutoSize = false;
            this.lblKhach.AutoEllipsis = true;
            this.lblKhach.Size = new System.Drawing.Size(250, 24);
            this.lblKhach.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point);
            this.lblKhach.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(31)))), ((int)(((byte)(58)))), ((int)(((byte)(52)))));
            // 
            // lblKHinhThuc
            // 
            this.lblKHinhThuc.Location = new System.Drawing.Point(300, 76);
            this.lblKHinhThuc.Name = "lblKHinhThuc";
            this.lblKHinhThuc.Text = "Hình thức";
            this.lblKHinhThuc.AutoSize = true;
            this.lblKHinhThuc.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point);
            this.lblKHinhThuc.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(96)))), ((int)(((byte)(112)))), ((int)(((byte)(106)))));
            // 
            // lblHinhThuc
            // 
            this.lblHinhThuc.Location = new System.Drawing.Point(300, 94);
            this.lblHinhThuc.Name = "lblHinhThuc";
            this.lblHinhThuc.Text = "—";
            this.lblHinhThuc.AutoSize = false;
            this.lblHinhThuc.AutoEllipsis = true;
            this.lblHinhThuc.Size = new System.Drawing.Size(250, 24);
            this.lblHinhThuc.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point);
            this.lblHinhThuc.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(31)))), ((int)(((byte)(58)))), ((int)(((byte)(52)))));
            // 
            // dgvChiTiet
            // 
            this.dgvChiTiet.Columns.AddRange(new System.Windows.Forms.DataGridViewColumn[] {
            this.colTenMon,
            this.colSoLuong,
            this.colDonGia,
            this.colThanhTien,
            this.colGhiChu});
            this.dgvChiTiet.Location = new System.Drawing.Point(16, 124);
            this.dgvChiTiet.Size = new System.Drawing.Size(536, 170);
            this.dgvChiTiet.Name = "dgvChiTiet";
            this.dgvChiTiet.AllowUserToAddRows = false;
            this.dgvChiTiet.AllowUserToDeleteRows = false;
            this.dgvChiTiet.AllowUserToResizeRows = false;
            this.dgvChiTiet.ReadOnly = true;
            this.dgvChiTiet.MultiSelect = false;
            this.dgvChiTiet.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;
            this.dgvChiTiet.BackgroundColor = System.Drawing.Color.White;
            this.dgvChiTiet.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.dgvChiTiet.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.DisableResizing;
            this.dgvChiTiet.ColumnHeadersHeight = 34;
            this.dgvChiTiet.RowHeadersWidth = 24;
            this.dgvChiTiet.AutoSizeColumnsMode = System.Windows.Forms.DataGridViewAutoSizeColumnsMode.Fill;
            this.dgvChiTiet.RowTemplate.Height = 30;
            this.dgvChiTiet.RowHeadersVisible = false;
            this.dgvChiTiet.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point);
            // 
            // colTenMon
            // 
            this.colTenMon.DataPropertyName = "TenMon";
            this.colTenMon.FillWeight = 170F;
            this.colTenMon.HeaderText = "Tên món";
            this.colTenMon.Name = "colTenMon";
            this.colTenMon.ReadOnly = true;
            this.colTenMon.SortMode = System.Windows.Forms.DataGridViewColumnSortMode.NotSortable;
            // 
            // colSoLuong
            // 
            dataGridViewCellStyle1.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleRight;
            this.colSoLuong.DefaultCellStyle = dataGridViewCellStyle1;
            this.colSoLuong.DataPropertyName = "SoLuong";
            this.colSoLuong.FillWeight = 40F;
            this.colSoLuong.HeaderText = "SL";
            this.colSoLuong.Name = "colSoLuong";
            this.colSoLuong.ReadOnly = true;
            this.colSoLuong.SortMode = System.Windows.Forms.DataGridViewColumnSortMode.NotSortable;
            // 
            // colDonGia
            // 
            dataGridViewCellStyle2.Format = "N0";
            dataGridViewCellStyle2.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleRight;
            this.colDonGia.DefaultCellStyle = dataGridViewCellStyle2;
            this.colDonGia.DataPropertyName = "DonGia";
            this.colDonGia.FillWeight = 80F;
            this.colDonGia.HeaderText = "Đơn giá";
            this.colDonGia.Name = "colDonGia";
            this.colDonGia.ReadOnly = true;
            this.colDonGia.SortMode = System.Windows.Forms.DataGridViewColumnSortMode.NotSortable;
            // 
            // colThanhTien
            // 
            dataGridViewCellStyle3.Format = "N0";
            dataGridViewCellStyle3.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleRight;
            this.colThanhTien.DefaultCellStyle = dataGridViewCellStyle3;
            this.colThanhTien.DataPropertyName = "ThanhTien";
            this.colThanhTien.FillWeight = 90F;
            this.colThanhTien.HeaderText = "Thành tiền";
            this.colThanhTien.Name = "colThanhTien";
            this.colThanhTien.ReadOnly = true;
            this.colThanhTien.SortMode = System.Windows.Forms.DataGridViewColumnSortMode.NotSortable;
            // 
            // colGhiChu
            // 
            this.colGhiChu.DataPropertyName = "GhiChu";
            this.colGhiChu.FillWeight = 90F;
            this.colGhiChu.HeaderText = "Ghi chú";
            this.colGhiChu.Name = "colGhiChu";
            this.colGhiChu.ReadOnly = true;
            this.colGhiChu.SortMode = System.Windows.Forms.DataGridViewColumnSortMode.NotSortable;
            // 
            // lblKTongHang
            // 
            this.lblKTongHang.Location = new System.Drawing.Point(16, 306);
            this.lblKTongHang.Name = "lblKTongHang";
            this.lblKTongHang.Text = "Tổng tiền hàng";
            this.lblKTongHang.AutoSize = true;
            this.lblKTongHang.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point);
            this.lblKTongHang.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(31)))), ((int)(((byte)(58)))), ((int)(((byte)(52)))));
            // 
            // lblTongHang
            // 
            this.lblTongHang.Location = new System.Drawing.Point(352, 304);
            this.lblTongHang.Size = new System.Drawing.Size(200, 22);
            this.lblTongHang.Name = "lblTongHang";
            this.lblTongHang.Text = "0 đ";
            this.lblTongHang.TextAlign = System.Drawing.ContentAlignment.MiddleRight;
            this.lblTongHang.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point);
            this.lblTongHang.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(31)))), ((int)(((byte)(58)))), ((int)(((byte)(52)))));
            // 
            // lblKGiamGia
            // 
            this.lblKGiamGia.Location = new System.Drawing.Point(16, 332);
            this.lblKGiamGia.Name = "lblKGiamGia";
            this.lblKGiamGia.Text = "Giảm giá";
            this.lblKGiamGia.AutoSize = true;
            this.lblKGiamGia.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point);
            this.lblKGiamGia.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(31)))), ((int)(((byte)(58)))), ((int)(((byte)(52)))));
            // 
            // lblGiamGia
            // 
            this.lblGiamGia.Location = new System.Drawing.Point(352, 330);
            this.lblGiamGia.Size = new System.Drawing.Size(200, 22);
            this.lblGiamGia.Name = "lblGiamGia";
            this.lblGiamGia.Text = "0 đ";
            this.lblGiamGia.TextAlign = System.Drawing.ContentAlignment.MiddleRight;
            this.lblGiamGia.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point);
            this.lblGiamGia.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(31)))), ((int)(((byte)(58)))), ((int)(((byte)(52)))));
            // 
            // lblKCanTra
            // 
            this.lblKCanTra.Location = new System.Drawing.Point(16, 364);
            this.lblKCanTra.Name = "lblKCanTra";
            this.lblKCanTra.Text = "Khách cần trả";
            this.lblKCanTra.AutoSize = true;
            this.lblKCanTra.Font = new System.Drawing.Font("Segoe UI", 11F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point);
            this.lblKCanTra.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(31)))), ((int)(((byte)(58)))), ((int)(((byte)(52)))));
            // 
            // lblCanTra
            // 
            this.lblCanTra.Location = new System.Drawing.Point(312, 358);
            this.lblCanTra.Size = new System.Drawing.Size(240, 32);
            this.lblCanTra.Name = "lblCanTra";
            this.lblCanTra.Text = "0 đ";
            this.lblCanTra.TextAlign = System.Drawing.ContentAlignment.MiddleRight;
            this.lblCanTra.Font = new System.Drawing.Font("Segoe UI", 16F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point);
            this.lblCanTra.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(31)))), ((int)(((byte)(58)))), ((int)(((byte)(52)))));
            // 
            // lblThanhToan
            // 
            this.lblThanhToan.Location = new System.Drawing.Point(16, 396);
            this.lblThanhToan.Size = new System.Drawing.Size(536, 38);
            this.lblThanhToan.Name = "lblThanhToan";
            this.lblThanhToan.Text = "";
            this.lblThanhToan.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point);
            this.lblThanhToan.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(96)))), ((int)(((byte)(112)))), ((int)(((byte)(106)))));
            // 
            // btnHuy
            // 
            this.btnHuy.Location = new System.Drawing.Point(16, 504);
            this.btnHuy.Size = new System.Drawing.Size(150, 40);
            this.btnHuy.Name = "btnHuy";
            this.btnHuy.Text = "Hủy hóa đơn";
            this.btnHuy.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(251)))), ((int)(((byte)(227)))), ((int)(((byte)(220)))));
            this.btnHuy.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(166)))), ((int)(((byte)(61)))), ((int)(((byte)(42)))));
            this.btnHuy.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnHuy.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnHuy.UseVisualStyleBackColor = false;
            this.btnHuy.FlatAppearance.BorderSize = 0;
            this.btnHuy.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point);
            this.btnHuy.Click += new System.EventHandler(this.btnHuy_Click);
            // 
            // btnInLai
            // 
            this.btnInLai.Location = new System.Drawing.Point(300, 504);
            this.btnInLai.Size = new System.Drawing.Size(130, 40);
            this.btnInLai.Name = "btnInLai";
            this.btnInLai.Text = "In lại";
            this.btnInLai.BackColor = System.Drawing.Color.White;
            this.btnInLai.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(31)))), ((int)(((byte)(58)))), ((int)(((byte)(52)))));
            this.btnInLai.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnInLai.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnInLai.UseVisualStyleBackColor = false;
            this.btnInLai.FlatAppearance.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(220)))), ((int)(((byte)(231)))), ((int)(((byte)(225)))));
            this.btnInLai.FlatAppearance.BorderSize = 1;
            this.btnInLai.Click += new System.EventHandler(this.btnInLai_Click);
            // 
            // btnDong
            // 
            this.btnDong.Location = new System.Drawing.Point(440, 504);
            this.btnDong.Size = new System.Drawing.Size(144, 40);
            this.btnDong.Name = "btnDong";
            this.btnDong.Text = "Đóng";
            this.btnDong.BackColor = System.Drawing.Color.FromArgb(31, 58, 52);
            this.btnDong.ForeColor = System.Drawing.Color.White;
            this.btnDong.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnDong.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnDong.UseVisualStyleBackColor = false;
            this.btnDong.FlatAppearance.BorderSize = 0;
            this.btnDong.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point);
            this.btnDong.Click += new System.EventHandler(this.btnDong_Click);
            // 
            // FrmChiTietHoaDon
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(96F, 96F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Dpi;
            this.BackColor = System.Drawing.Color.White;
            this.ClientSize = new System.Drawing.Size(600, 560);
            this.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point);
            this.Text = "Chi tiết hóa đơn";
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedDialog;
            this.MaximizeBox = false;
            this.MinimizeBox = false;
            this.ShowInTaskbar = false;
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterParent;
            this.CancelButton = this.btnDong;
            this.Controls.Add(this.lblTieuDe);
            this.Controls.Add(this.lblTrangThai);
            this.Controls.Add(this.grpChiTiet);
            this.Controls.Add(this.btnHuy);
            this.Controls.Add(this.btnInLai);
            this.Controls.Add(this.btnDong);
            this.Name = "FrmChiTietHoaDon";
            this.Load += new System.EventHandler(this.FrmChiTietHoaDon_Load);
            ((System.ComponentModel.ISupportInitialize)(this.dgvChiTiet)).EndInit();
            this.grpChiTiet.ResumeLayout(false);
            this.grpChiTiet.PerformLayout();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.Label lblTieuDe;
        private System.Windows.Forms.Label lblTrangThai;
        private System.Windows.Forms.GroupBox grpChiTiet;
        private System.Windows.Forms.Label lblKThoiGian;
        private System.Windows.Forms.Label lblThoiGian;
        private System.Windows.Forms.Label lblKNhanVien;
        private System.Windows.Forms.Label lblNhanVien;
        private System.Windows.Forms.Label lblKKhach;
        private System.Windows.Forms.Label lblKhach;
        private System.Windows.Forms.Label lblKHinhThuc;
        private System.Windows.Forms.Label lblHinhThuc;
        private System.Windows.Forms.DataGridView dgvChiTiet;
        private System.Windows.Forms.DataGridViewTextBoxColumn colTenMon;
        private System.Windows.Forms.DataGridViewTextBoxColumn colSoLuong;
        private System.Windows.Forms.DataGridViewTextBoxColumn colDonGia;
        private System.Windows.Forms.DataGridViewTextBoxColumn colThanhTien;
        private System.Windows.Forms.DataGridViewTextBoxColumn colGhiChu;
        private System.Windows.Forms.Label lblKTongHang;
        private System.Windows.Forms.Label lblTongHang;
        private System.Windows.Forms.Label lblKGiamGia;
        private System.Windows.Forms.Label lblGiamGia;
        private System.Windows.Forms.Label lblKCanTra;
        private System.Windows.Forms.Label lblCanTra;
        private System.Windows.Forms.Label lblThanhToan;
        private System.Windows.Forms.Button btnHuy;
        private System.Windows.Forms.Button btnInLai;
        private System.Windows.Forms.Button btnDong;
    }
}
