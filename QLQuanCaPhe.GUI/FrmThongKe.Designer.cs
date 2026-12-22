namespace QLQuanCaPhe.GUI
{
    partial class FrmThongKe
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
            this.components = new System.ComponentModel.Container();
            this.grpKhoang = new System.Windows.Forms.GroupBox();
            this.lblTu = new System.Windows.Forms.Label();
            this.dtpTuNgay = new System.Windows.Forms.DateTimePicker();
            this.lblDen = new System.Windows.Forms.Label();
            this.dtpDenNgay = new System.Windows.Forms.DateTimePicker();
            this.lblXemTheo = new System.Windows.Forms.Label();
            this.cboXemTheo = new System.Windows.Forms.ComboBox();
            this.btnXem = new System.Windows.Forms.Button();
            this.btnInBaoCao = new System.Windows.Forms.Button();
            this.btnXuatExcel = new System.Windows.Forms.Button();
            this.pnlThe1 = new System.Windows.Forms.Panel();
            this.lblTieuDeThe1 = new System.Windows.Forms.Label();
            this.lblDoanhThu = new System.Windows.Forms.Label();
            this.lblSoSanhDoanhThu = new System.Windows.Forms.Label();
            this.pnlThe2 = new System.Windows.Forms.Panel();
            this.lblTieuDeThe2 = new System.Windows.Forms.Label();
            this.lblSoHoaDon = new System.Windows.Forms.Label();
            this.lblSoSanhHoaDon = new System.Windows.Forms.Label();
            this.pnlThe3 = new System.Windows.Forms.Panel();
            this.lblTieuDeThe3 = new System.Windows.Forms.Label();
            this.lblTrungBinh = new System.Windows.Forms.Label();
            this.lblSoSanhTrungBinh = new System.Windows.Forms.Label();
            this.pnlThe4 = new System.Windows.Forms.Panel();
            this.lblTieuDeThe4 = new System.Windows.Forms.Label();
            this.lblMonBanChay = new System.Windows.Forms.Label();
            this.lblSoLuongMonBanChay = new System.Windows.Forms.Label();
            this.grpBieuDo = new System.Windows.Forms.GroupBox();
            this.pnlBieuDo = new System.Windows.Forms.Panel();
            this.grpTop = new System.Windows.Forms.GroupBox();
            this.pnlTop = new System.Windows.Forms.Panel();
            this.cmsBaoCao = new System.Windows.Forms.ContextMenuStrip(this.components);
            this.mnuDoanhThuNgay = new System.Windows.Forms.ToolStripMenuItem();
            this.mnuMonBanChay = new System.Windows.Forms.ToolStripMenuItem();
            this.mnuDoanhThuNhanVien = new System.Windows.Forms.ToolStripMenuItem();
            this.grpKhoang.SuspendLayout();
            this.pnlThe1.SuspendLayout();
            this.pnlThe2.SuspendLayout();
            this.pnlThe3.SuspendLayout();
            this.pnlThe4.SuspendLayout();
            this.grpBieuDo.SuspendLayout();
            this.pnlBieuDo.SuspendLayout();
            this.grpTop.SuspendLayout();
            this.pnlTop.SuspendLayout();
            this.cmsBaoCao.SuspendLayout();
            this.SuspendLayout();
            // 
            // grpKhoang
            // 
            this.grpKhoang.Controls.Add(this.lblTu);
            this.grpKhoang.Controls.Add(this.dtpTuNgay);
            this.grpKhoang.Controls.Add(this.lblDen);
            this.grpKhoang.Controls.Add(this.dtpDenNgay);
            this.grpKhoang.Controls.Add(this.lblXemTheo);
            this.grpKhoang.Controls.Add(this.cboXemTheo);
            this.grpKhoang.Controls.Add(this.btnXem);
            this.grpKhoang.Controls.Add(this.btnInBaoCao);
            this.grpKhoang.Controls.Add(this.btnXuatExcel);
            this.grpKhoang.Location = new System.Drawing.Point(16, 10);
            this.grpKhoang.Size = new System.Drawing.Size(1068, 66);
            this.grpKhoang.Name = "grpKhoang";
            this.grpKhoang.Text = "Khoảng thời gian";
            this.grpKhoang.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point);
            this.grpKhoang.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(31)))), ((int)(((byte)(58)))), ((int)(((byte)(52)))));
            this.grpKhoang.BackColor = System.Drawing.Color.White;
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
            this.dtpTuNgay.Size = new System.Drawing.Size(124, 27);
            this.dtpTuNgay.Name = "dtpTuNgay";
            this.dtpTuNgay.Format = System.Windows.Forms.DateTimePickerFormat.Custom;
            this.dtpTuNgay.CustomFormat = "dd/MM/yyyy";
            this.dtpTuNgay.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point);
            // 
            // lblDen
            // 
            this.lblDen.Location = new System.Drawing.Point(216, 31);
            this.lblDen.Name = "lblDen";
            this.lblDen.Text = "Đến:";
            this.lblDen.AutoSize = true;
            this.lblDen.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point);
            this.lblDen.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(31)))), ((int)(((byte)(58)))), ((int)(((byte)(52)))));
            // 
            // dtpDenNgay
            // 
            this.dtpDenNgay.Location = new System.Drawing.Point(254, 26);
            this.dtpDenNgay.Size = new System.Drawing.Size(124, 27);
            this.dtpDenNgay.Name = "dtpDenNgay";
            this.dtpDenNgay.Format = System.Windows.Forms.DateTimePickerFormat.Custom;
            this.dtpDenNgay.CustomFormat = "dd/MM/yyyy";
            this.dtpDenNgay.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point);
            // 
            // lblXemTheo
            // 
            this.lblXemTheo.Location = new System.Drawing.Point(392, 31);
            this.lblXemTheo.Name = "lblXemTheo";
            this.lblXemTheo.Text = "Xem theo:";
            this.lblXemTheo.AutoSize = true;
            this.lblXemTheo.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point);
            this.lblXemTheo.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(31)))), ((int)(((byte)(58)))), ((int)(((byte)(52)))));
            // 
            // cboXemTheo
            // 
            this.cboXemTheo.Items.AddRange(new object[] {
            "Ngày",
            "Tháng"});
            this.cboXemTheo.Location = new System.Drawing.Point(466, 26);
            this.cboXemTheo.Size = new System.Drawing.Size(110, 28);
            this.cboXemTheo.Name = "cboXemTheo";
            this.cboXemTheo.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cboXemTheo.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.cboXemTheo.FormattingEnabled = true;
            this.cboXemTheo.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point);
            // 
            // btnXem
            // 
            this.btnXem.Location = new System.Drawing.Point(760, 24);
            this.btnXem.Size = new System.Drawing.Size(96, 32);
            this.btnXem.Name = "btnXem";
            this.btnXem.Text = "Xem";
            this.btnXem.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(224)))), ((int)(((byte)(122)))), ((int)(((byte)(95)))));
            this.btnXem.ForeColor = System.Drawing.Color.White;
            this.btnXem.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnXem.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnXem.UseVisualStyleBackColor = false;
            this.btnXem.FlatAppearance.BorderSize = 0;
            this.btnXem.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point);
            this.btnXem.Click += new System.EventHandler(this.btnXem_Click);
            // 
            // btnInBaoCao
            // 
            this.btnInBaoCao.Location = new System.Drawing.Point(864, 24);
            this.btnInBaoCao.Size = new System.Drawing.Size(96, 32);
            this.btnInBaoCao.Name = "btnInBaoCao";
            this.btnInBaoCao.Text = "In báo cáo";
            this.btnInBaoCao.BackColor = System.Drawing.Color.White;
            this.btnInBaoCao.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(31)))), ((int)(((byte)(58)))), ((int)(((byte)(52)))));
            this.btnInBaoCao.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnInBaoCao.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnInBaoCao.UseVisualStyleBackColor = false;
            this.btnInBaoCao.FlatAppearance.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(220)))), ((int)(((byte)(231)))), ((int)(((byte)(225)))));
            this.btnInBaoCao.FlatAppearance.BorderSize = 1;
            this.btnInBaoCao.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point);
            this.btnInBaoCao.Click += new System.EventHandler(this.btnInBaoCao_Click);
            // 
            // btnXuatExcel
            // 
            this.btnXuatExcel.Location = new System.Drawing.Point(968, 24);
            this.btnXuatExcel.Size = new System.Drawing.Size(90, 32);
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
            // pnlThe1
            // 
            this.pnlThe1.Controls.Add(this.lblTieuDeThe1);
            this.pnlThe1.Controls.Add(this.lblDoanhThu);
            this.pnlThe1.Controls.Add(this.lblSoSanhDoanhThu);
            this.pnlThe1.Location = new System.Drawing.Point(16, 86);
            this.pnlThe1.Size = new System.Drawing.Size(258, 76);
            this.pnlThe1.Name = "pnlThe1";
            this.pnlThe1.BackColor = System.Drawing.Color.White;
            this.pnlThe1.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            //
            // lblTieuDeThe1
            // 
            this.lblTieuDeThe1.Location = new System.Drawing.Point(14, 8);
            this.lblTieuDeThe1.Name = "lblTieuDeThe1";
            this.lblTieuDeThe1.Text = "Doanh thu";
            this.lblTieuDeThe1.AutoSize = true;
            this.lblTieuDeThe1.Font = new System.Drawing.Font("Segoe UI", 9.5F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point);
            this.lblTieuDeThe1.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(96)))), ((int)(((byte)(112)))), ((int)(((byte)(106)))));
            // 
            // lblDoanhThu
            // 
            this.lblDoanhThu.Location = new System.Drawing.Point(12, 27);
            this.lblDoanhThu.Name = "lblDoanhThu";
            this.lblDoanhThu.Text = "0";
            this.lblDoanhThu.AutoSize = true;
            this.lblDoanhThu.Font = new System.Drawing.Font("Segoe UI", 14F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point);
            this.lblDoanhThu.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(31)))), ((int)(((byte)(58)))), ((int)(((byte)(52)))));
            // 
            // lblSoSanhDoanhThu
            // 
            this.lblSoSanhDoanhThu.Location = new System.Drawing.Point(14, 52);
            this.lblSoSanhDoanhThu.Name = "lblSoSanhDoanhThu";
            this.lblSoSanhDoanhThu.Text = "";
            this.lblSoSanhDoanhThu.AutoSize = true;
            this.lblSoSanhDoanhThu.Font = new System.Drawing.Font("Segoe UI", 8.5F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point);
            this.lblSoSanhDoanhThu.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(96)))), ((int)(((byte)(112)))), ((int)(((byte)(106)))));
            // 
            // pnlThe2
            // 
            this.pnlThe2.Controls.Add(this.lblTieuDeThe2);
            this.pnlThe2.Controls.Add(this.lblSoHoaDon);
            this.pnlThe2.Controls.Add(this.lblSoSanhHoaDon);
            this.pnlThe2.Location = new System.Drawing.Point(286, 86);
            this.pnlThe2.Size = new System.Drawing.Size(258, 76);
            this.pnlThe2.Name = "pnlThe2";
            this.pnlThe2.BackColor = System.Drawing.Color.White;
            this.pnlThe2.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            //
            // lblTieuDeThe2
            // 
            this.lblTieuDeThe2.Location = new System.Drawing.Point(14, 8);
            this.lblTieuDeThe2.Name = "lblTieuDeThe2";
            this.lblTieuDeThe2.Text = "Số hóa đơn";
            this.lblTieuDeThe2.AutoSize = true;
            this.lblTieuDeThe2.Font = new System.Drawing.Font("Segoe UI", 9.5F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point);
            this.lblTieuDeThe2.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(96)))), ((int)(((byte)(112)))), ((int)(((byte)(106)))));
            // 
            // lblSoHoaDon
            // 
            this.lblSoHoaDon.Location = new System.Drawing.Point(12, 27);
            this.lblSoHoaDon.Name = "lblSoHoaDon";
            this.lblSoHoaDon.Text = "0";
            this.lblSoHoaDon.AutoSize = true;
            this.lblSoHoaDon.Font = new System.Drawing.Font("Segoe UI", 14F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point);
            this.lblSoHoaDon.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(31)))), ((int)(((byte)(58)))), ((int)(((byte)(52)))));
            // 
            // lblSoSanhHoaDon
            // 
            this.lblSoSanhHoaDon.Location = new System.Drawing.Point(14, 52);
            this.lblSoSanhHoaDon.Name = "lblSoSanhHoaDon";
            this.lblSoSanhHoaDon.Text = "";
            this.lblSoSanhHoaDon.AutoSize = true;
            this.lblSoSanhHoaDon.Font = new System.Drawing.Font("Segoe UI", 8.5F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point);
            this.lblSoSanhHoaDon.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(96)))), ((int)(((byte)(112)))), ((int)(((byte)(106)))));
            // 
            // pnlThe3
            // 
            this.pnlThe3.Controls.Add(this.lblTieuDeThe3);
            this.pnlThe3.Controls.Add(this.lblTrungBinh);
            this.pnlThe3.Controls.Add(this.lblSoSanhTrungBinh);
            this.pnlThe3.Location = new System.Drawing.Point(556, 86);
            this.pnlThe3.Size = new System.Drawing.Size(258, 76);
            this.pnlThe3.Name = "pnlThe3";
            this.pnlThe3.BackColor = System.Drawing.Color.White;
            this.pnlThe3.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            //
            // lblTieuDeThe3
            // 
            this.lblTieuDeThe3.Location = new System.Drawing.Point(14, 8);
            this.lblTieuDeThe3.Name = "lblTieuDeThe3";
            this.lblTieuDeThe3.Text = "Trung bình / hóa đơn";
            this.lblTieuDeThe3.AutoSize = true;
            this.lblTieuDeThe3.Font = new System.Drawing.Font("Segoe UI", 9.5F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point);
            this.lblTieuDeThe3.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(96)))), ((int)(((byte)(112)))), ((int)(((byte)(106)))));
            // 
            // lblTrungBinh
            // 
            this.lblTrungBinh.Location = new System.Drawing.Point(12, 27);
            this.lblTrungBinh.Name = "lblTrungBinh";
            this.lblTrungBinh.Text = "0";
            this.lblTrungBinh.AutoSize = true;
            this.lblTrungBinh.Font = new System.Drawing.Font("Segoe UI", 14F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point);
            this.lblTrungBinh.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(31)))), ((int)(((byte)(58)))), ((int)(((byte)(52)))));
            // 
            // lblSoSanhTrungBinh
            // 
            this.lblSoSanhTrungBinh.Location = new System.Drawing.Point(14, 52);
            this.lblSoSanhTrungBinh.Name = "lblSoSanhTrungBinh";
            this.lblSoSanhTrungBinh.Text = "";
            this.lblSoSanhTrungBinh.AutoSize = true;
            this.lblSoSanhTrungBinh.Font = new System.Drawing.Font("Segoe UI", 8.5F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point);
            this.lblSoSanhTrungBinh.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(96)))), ((int)(((byte)(112)))), ((int)(((byte)(106)))));
            // 
            // pnlThe4
            // 
            this.pnlThe4.Controls.Add(this.lblTieuDeThe4);
            this.pnlThe4.Controls.Add(this.lblMonBanChay);
            this.pnlThe4.Controls.Add(this.lblSoLuongMonBanChay);
            this.pnlThe4.Location = new System.Drawing.Point(826, 86);
            this.pnlThe4.Size = new System.Drawing.Size(258, 76);
            this.pnlThe4.Name = "pnlThe4";
            this.pnlThe4.BackColor = System.Drawing.Color.White;
            this.pnlThe4.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            //
            // lblTieuDeThe4
            // 
            this.lblTieuDeThe4.Location = new System.Drawing.Point(14, 8);
            this.lblTieuDeThe4.Name = "lblTieuDeThe4";
            this.lblTieuDeThe4.Text = "Món bán chạy nhất";
            this.lblTieuDeThe4.AutoSize = true;
            this.lblTieuDeThe4.Font = new System.Drawing.Font("Segoe UI", 9.5F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point);
            this.lblTieuDeThe4.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(96)))), ((int)(((byte)(112)))), ((int)(((byte)(106)))));
            // 
            // lblMonBanChay
            // 
            this.lblMonBanChay.Location = new System.Drawing.Point(12, 27);
            this.lblMonBanChay.Name = "lblMonBanChay";
            this.lblMonBanChay.Text = "0";
            this.lblMonBanChay.AutoSize = true;
            this.lblMonBanChay.Font = new System.Drawing.Font("Segoe UI", 14F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point);
            this.lblMonBanChay.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(31)))), ((int)(((byte)(58)))), ((int)(((byte)(52)))));
            // 
            // lblSoLuongMonBanChay
            // 
            this.lblSoLuongMonBanChay.Location = new System.Drawing.Point(14, 52);
            this.lblSoLuongMonBanChay.Name = "lblSoLuongMonBanChay";
            this.lblSoLuongMonBanChay.Text = "";
            this.lblSoLuongMonBanChay.AutoSize = true;
            this.lblSoLuongMonBanChay.Font = new System.Drawing.Font("Segoe UI", 8.5F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point);
            this.lblSoLuongMonBanChay.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(96)))), ((int)(((byte)(112)))), ((int)(((byte)(106)))));
            // 
            // grpBieuDo
            // 
            this.grpBieuDo.Controls.Add(this.pnlBieuDo);
            this.grpBieuDo.Location = new System.Drawing.Point(16, 174);
            this.grpBieuDo.Size = new System.Drawing.Size(660, 363);
            this.grpBieuDo.Name = "grpBieuDo";
            this.grpBieuDo.Text = "Doanh thu theo ngày (triệu đồng)";
            this.grpBieuDo.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point);
            this.grpBieuDo.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(31)))), ((int)(((byte)(58)))), ((int)(((byte)(52)))));
            this.grpBieuDo.BackColor = System.Drawing.Color.White;
            // 
            // pnlBieuDo
            // 
            this.pnlBieuDo.Location = new System.Drawing.Point(10, 24);
            this.pnlBieuDo.Size = new System.Drawing.Size(640, 330);
            this.pnlBieuDo.Name = "pnlBieuDo";
            this.pnlBieuDo.BackColor = System.Drawing.Color.White;
            this.pnlBieuDo.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point);
            this.pnlBieuDo.Paint += new System.Windows.Forms.PaintEventHandler(this.pnlBieuDo_Paint);
            // 
            // grpTop
            // 
            this.grpTop.Controls.Add(this.pnlTop);
            this.grpTop.Location = new System.Drawing.Point(692, 174);
            this.grpTop.Size = new System.Drawing.Size(392, 363);
            this.grpTop.Name = "grpTop";
            this.grpTop.Text = "Top 5 món bán chạy";
            this.grpTop.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point);
            this.grpTop.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(31)))), ((int)(((byte)(58)))), ((int)(((byte)(52)))));
            this.grpTop.BackColor = System.Drawing.Color.White;
            // 
            // pnlTop
            // 
            this.pnlTop.Location = new System.Drawing.Point(10, 24);
            this.pnlTop.Size = new System.Drawing.Size(372, 330);
            this.pnlTop.Name = "pnlTop";
            this.pnlTop.BackColor = System.Drawing.Color.White;
            this.pnlTop.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point);
            this.pnlTop.Paint += new System.Windows.Forms.PaintEventHandler(this.pnlTop_Paint);
            // 
            // cmsBaoCao
            // 
            this.cmsBaoCao.Items.AddRange(new System.Windows.Forms.ToolStripItem[] {
            this.mnuDoanhThuNgay,
            this.mnuMonBanChay,
            this.mnuDoanhThuNhanVien});
            this.cmsBaoCao.Size = new System.Drawing.Size(220, 76);
            this.cmsBaoCao.Name = "cmsBaoCao";
            this.cmsBaoCao.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point);
            // 
            // mnuDoanhThuNgay
            // 
            this.mnuDoanhThuNgay.Size = new System.Drawing.Size(219, 24);
            this.mnuDoanhThuNgay.Name = "mnuDoanhThuNgay";
            this.mnuDoanhThuNgay.Text = "Doanh thu theo ngày";
            this.mnuDoanhThuNgay.Click += new System.EventHandler(this.mnuDoanhThuNgay_Click);
            // 
            // mnuMonBanChay
            // 
            this.mnuMonBanChay.Size = new System.Drawing.Size(219, 24);
            this.mnuMonBanChay.Name = "mnuMonBanChay";
            this.mnuMonBanChay.Text = "Món bán chạy";
            this.mnuMonBanChay.Click += new System.EventHandler(this.mnuMonBanChay_Click);
            // 
            // mnuDoanhThuNhanVien
            // 
            this.mnuDoanhThuNhanVien.Size = new System.Drawing.Size(219, 24);
            this.mnuDoanhThuNhanVien.Name = "mnuDoanhThuNhanVien";
            this.mnuDoanhThuNhanVien.Text = "Doanh thu theo nhân viên";
            this.mnuDoanhThuNhanVien.Click += new System.EventHandler(this.mnuDoanhThuNhanVien_Click);
            // 
            // FrmThongKe
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(96F, 96F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Dpi;
            this.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(244)))), ((int)(((byte)(247)))), ((int)(((byte)(245)))));
            this.ClientSize = new System.Drawing.Size(1100, 557);
            this.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point);
            this.Text = "Thống kê";
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.None;
            this.Controls.Add(this.grpKhoang);
            this.Controls.Add(this.pnlThe1);
            this.Controls.Add(this.pnlThe2);
            this.Controls.Add(this.pnlThe3);
            this.Controls.Add(this.pnlThe4);
            this.Controls.Add(this.grpBieuDo);
            this.Controls.Add(this.grpTop);
            this.Name = "FrmThongKe";
            this.Load += new System.EventHandler(this.FrmThongKe_Load);
            this.cmsBaoCao.ResumeLayout(false);
            this.pnlTop.ResumeLayout(false);
            this.pnlTop.PerformLayout();
            this.grpTop.ResumeLayout(false);
            this.grpTop.PerformLayout();
            this.pnlBieuDo.ResumeLayout(false);
            this.pnlBieuDo.PerformLayout();
            this.grpBieuDo.ResumeLayout(false);
            this.grpBieuDo.PerformLayout();
            this.pnlThe4.ResumeLayout(false);
            this.pnlThe4.PerformLayout();
            this.pnlThe3.ResumeLayout(false);
            this.pnlThe3.PerformLayout();
            this.pnlThe2.ResumeLayout(false);
            this.pnlThe2.PerformLayout();
            this.pnlThe1.ResumeLayout(false);
            this.pnlThe1.PerformLayout();
            this.grpKhoang.ResumeLayout(false);
            this.grpKhoang.PerformLayout();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.GroupBox grpKhoang;
        private System.Windows.Forms.Label lblTu;
        private System.Windows.Forms.DateTimePicker dtpTuNgay;
        private System.Windows.Forms.Label lblDen;
        private System.Windows.Forms.DateTimePicker dtpDenNgay;
        private System.Windows.Forms.Label lblXemTheo;
        private System.Windows.Forms.ComboBox cboXemTheo;
        private System.Windows.Forms.Button btnXem;
        private System.Windows.Forms.Button btnInBaoCao;
        private System.Windows.Forms.Button btnXuatExcel;
        private System.Windows.Forms.Panel pnlThe1;
        private System.Windows.Forms.Label lblTieuDeThe1;
        private System.Windows.Forms.Label lblDoanhThu;
        private System.Windows.Forms.Label lblSoSanhDoanhThu;
        private System.Windows.Forms.Panel pnlThe2;
        private System.Windows.Forms.Label lblTieuDeThe2;
        private System.Windows.Forms.Label lblSoHoaDon;
        private System.Windows.Forms.Label lblSoSanhHoaDon;
        private System.Windows.Forms.Panel pnlThe3;
        private System.Windows.Forms.Label lblTieuDeThe3;
        private System.Windows.Forms.Label lblTrungBinh;
        private System.Windows.Forms.Label lblSoSanhTrungBinh;
        private System.Windows.Forms.Panel pnlThe4;
        private System.Windows.Forms.Label lblTieuDeThe4;
        private System.Windows.Forms.Label lblMonBanChay;
        private System.Windows.Forms.Label lblSoLuongMonBanChay;
        private System.Windows.Forms.GroupBox grpBieuDo;
        private System.Windows.Forms.Panel pnlBieuDo;
        private System.Windows.Forms.GroupBox grpTop;
        private System.Windows.Forms.Panel pnlTop;
        private System.Windows.Forms.ContextMenuStrip cmsBaoCao;
        private System.Windows.Forms.ToolStripMenuItem mnuDoanhThuNgay;
        private System.Windows.Forms.ToolStripMenuItem mnuMonBanChay;
        private System.Windows.Forms.ToolStripMenuItem mnuDoanhThuNhanVien;
    }
}
