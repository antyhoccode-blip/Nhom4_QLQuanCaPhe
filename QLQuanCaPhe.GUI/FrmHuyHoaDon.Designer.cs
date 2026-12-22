namespace QLQuanCaPhe.GUI
{
    partial class FrmHuyHoaDon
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
            this.lblThongTin = new System.Windows.Forms.Label();
            this.lblLuuY = new System.Windows.Forms.Label();
            this.lblLyDo = new System.Windows.Forms.Label();
            this.txtLyDo = new System.Windows.Forms.TextBox();
            this.lblDemKyTu = new System.Windows.Forms.Label();
            this.btnQuayLai = new System.Windows.Forms.Button();
            this.btnXacNhan = new System.Windows.Forms.Button();
            this.grpThongTin.SuspendLayout();
            this.SuspendLayout();
            // 
            // grpThongTin
            // 
            this.grpThongTin.Controls.Add(this.lblThongTin);
            this.grpThongTin.Controls.Add(this.lblLuuY);
            this.grpThongTin.Controls.Add(this.lblLyDo);
            this.grpThongTin.Controls.Add(this.txtLyDo);
            this.grpThongTin.Controls.Add(this.lblDemKyTu);
            this.grpThongTin.Location = new System.Drawing.Point(16, 12);
            this.grpThongTin.Size = new System.Drawing.Size(428, 250);
            this.grpThongTin.Name = "grpThongTin";
            this.grpThongTin.Text = "Thông tin hủy";
            this.grpThongTin.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point);
            this.grpThongTin.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(31)))), ((int)(((byte)(58)))), ((int)(((byte)(52)))));
            this.grpThongTin.BackColor = System.Drawing.Color.White;
            // 
            // lblThongTin
            // 
            this.lblThongTin.Location = new System.Drawing.Point(16, 30);
            this.lblThongTin.Name = "lblThongTin";
            this.lblThongTin.Text = "HD · Bàn · 0 đ";
            this.lblThongTin.AutoSize = true;
            this.lblThongTin.Font = new System.Drawing.Font("Segoe UI", 11F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point);
            this.lblThongTin.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(31)))), ((int)(((byte)(58)))), ((int)(((byte)(52)))));
            // 
            // lblLuuY
            // 
            this.lblLuuY.Location = new System.Drawing.Point(16, 58);
            this.lblLuuY.Name = "lblLuuY";
            this.lblLuuY.Text = "Hóa đơn vẫn được lưu trong lịch sử sau khi hủy.";
            this.lblLuuY.AutoSize = true;
            this.lblLuuY.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point);
            this.lblLuuY.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(96)))), ((int)(((byte)(112)))), ((int)(((byte)(106)))));
            // 
            // lblLyDo
            // 
            this.lblLyDo.Location = new System.Drawing.Point(16, 92);
            this.lblLyDo.Name = "lblLyDo";
            this.lblLyDo.Text = "Lý do hủy (bắt buộc)";
            this.lblLyDo.AutoSize = true;
            this.lblLyDo.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point);
            this.lblLyDo.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(31)))), ((int)(((byte)(58)))), ((int)(((byte)(52)))));
            // 
            // txtLyDo
            // 
            this.txtLyDo.Location = new System.Drawing.Point(16, 116);
            this.txtLyDo.Size = new System.Drawing.Size(396, 80);
            this.txtLyDo.Name = "txtLyDo";
            this.txtLyDo.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.txtLyDo.Multiline = true;
            this.txtLyDo.MaxLength = 200;
            this.txtLyDo.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point);
            this.txtLyDo.TextChanged += new System.EventHandler(this.txtLyDo_TextChanged);
            // 
            // lblDemKyTu
            // 
            this.lblDemKyTu.Location = new System.Drawing.Point(292, 200);
            this.lblDemKyTu.Size = new System.Drawing.Size(120, 18);
            this.lblDemKyTu.Name = "lblDemKyTu";
            this.lblDemKyTu.Text = "0/200";
            this.lblDemKyTu.TextAlign = System.Drawing.ContentAlignment.MiddleRight;
            this.lblDemKyTu.Font = new System.Drawing.Font("Segoe UI", 8.5F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point);
            this.lblDemKyTu.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(96)))), ((int)(((byte)(112)))), ((int)(((byte)(106)))));
            // 
            // btnQuayLai
            // 
            this.btnQuayLai.Location = new System.Drawing.Point(164, 276);
            this.btnQuayLai.Size = new System.Drawing.Size(120, 40);
            this.btnQuayLai.Name = "btnQuayLai";
            this.btnQuayLai.Text = "Quay lại";
            this.btnQuayLai.BackColor = System.Drawing.Color.FromArgb(31, 58, 52);
            this.btnQuayLai.ForeColor = System.Drawing.Color.White;
            this.btnQuayLai.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnQuayLai.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnQuayLai.UseVisualStyleBackColor = false;
            this.btnQuayLai.FlatAppearance.BorderSize = 0;
            this.btnQuayLai.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point);
            this.btnQuayLai.Click += new System.EventHandler(this.btnQuayLai_Click);
            // 
            // btnXacNhan
            // 
            this.btnXacNhan.Location = new System.Drawing.Point(292, 276);
            this.btnXacNhan.Size = new System.Drawing.Size(152, 40);
            this.btnXacNhan.Name = "btnXacNhan";
            this.btnXacNhan.Text = "Xác nhận hủy";
            this.btnXacNhan.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(166)))), ((int)(((byte)(61)))), ((int)(((byte)(42)))));
            this.btnXacNhan.ForeColor = System.Drawing.Color.White;
            this.btnXacNhan.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnXacNhan.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnXacNhan.UseVisualStyleBackColor = false;
            this.btnXacNhan.FlatAppearance.BorderSize = 0;
            this.btnXacNhan.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point);
            this.btnXacNhan.Click += new System.EventHandler(this.btnXacNhan_Click);
            // 
            // FrmHuyHoaDon
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(96F, 96F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Dpi;
            this.BackColor = System.Drawing.Color.White;
            this.ClientSize = new System.Drawing.Size(460, 330);
            this.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point);
            this.Text = "Xác nhận hủy hóa đơn";
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedDialog;
            this.MaximizeBox = false;
            this.MinimizeBox = false;
            this.ShowInTaskbar = false;
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterParent;
            this.CancelButton = this.btnQuayLai;
            this.Controls.Add(this.grpThongTin);
            this.Controls.Add(this.btnQuayLai);
            this.Controls.Add(this.btnXacNhan);
            this.Name = "FrmHuyHoaDon";
            this.Load += new System.EventHandler(this.FrmHuyHoaDon_Load);
            this.grpThongTin.ResumeLayout(false);
            this.grpThongTin.PerformLayout();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.GroupBox grpThongTin;
        private System.Windows.Forms.Label lblThongTin;
        private System.Windows.Forms.Label lblLuuY;
        private System.Windows.Forms.Label lblLyDo;
        private System.Windows.Forms.TextBox txtLyDo;
        private System.Windows.Forms.Label lblDemKyTu;
        private System.Windows.Forms.Button btnQuayLai;
        private System.Windows.Forms.Button btnXacNhan;
    }
}
