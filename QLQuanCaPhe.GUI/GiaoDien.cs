using System;
using System.Collections.Generic;
using System.Drawing;
using System.Globalization;
using System.Windows.Forms;

namespace QLQuanCaPhe.GUI
{
   
    public class GiaoDien
    {
        
        public static void NutXanh(params Button[] danhSach)
        {
            foreach (Button nut in danhSach)
                nut.Paint += VeNutChuaBat;
        }

        private static void VeNutChuaBat(object sender, PaintEventArgs e)
        {
            Button nut = (Button)sender;
            if (nut.Enabled) return;
            e.Graphics.Clear(Color.FromArgb(82, 110, 102));
            TextRenderer.DrawText(e.Graphics, nut.Text, nut.Font, nut.ClientRectangle, Color.White,
                TextFormatFlags.HorizontalCenter | TextFormatFlags.VerticalCenter |
                TextFormatFlags.SingleLine | TextFormatFlags.EndEllipsis);
        }

        public static readonly Color XanhReu = Color.FromArgb(31, 58, 52);    
        public static readonly Color CamDat = Color.FromArgb(224, 122, 95);   
        public static readonly Color Matcha = Color.FromArgb(127, 174, 139);  
        public static readonly Color SuongMu = Color.FromArgb(220, 231, 225);  
        public static readonly Color TrangSuong = Color.FromArgb(244, 247, 245); 
        public static readonly Color DoGach = Color.FromArgb(166, 61, 42);
        public static readonly Color CamNhat = Color.FromArgb(251, 227, 220);
        public static readonly Color XanhDangBan = Color.FromArgb(46, 110, 74);
        public static readonly Color ChuPhu = Color.FromArgb(96, 112, 106);
        public static readonly Color NenMenuChon = Color.FromArgb(52, 88, 79);

        private static readonly CultureInfo vn = new CultureInfo("vi-VN");

        
        public static string Tien(decimal soTien)
        {
            return soTien.ToString("N0", vn) + " đ";
        }

        public static string So(decimal so)
        {
            return so.ToString("N0", vn);
        }

        
        public static string ChuCaiDau(string hoTen)
        {
            if (string.IsNullOrWhiteSpace(hoTen)) return "?";
            string[] tu = hoTen.Trim().Split(new[] { ' ' }, System.StringSplitOptions.RemoveEmptyEntries);
            if (tu.Length == 1) return tu[0].Substring(0, 1).ToUpper();
            return (tu[tu.Length - 2].Substring(0, 1) + tu[tu.Length - 1].Substring(0, 1)).ToUpper();
        }

       
        public static void DinhDangLuoi(DataGridView dgv)
        {
            dgv.AutoGenerateColumns = false;
            dgv.RowTemplate.Height = Math.Max(dgv.RowTemplate.Height, dgv.Font.Height + 10);
            dgv.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dgv.ShowCellToolTips = true;
            dgv.EnableHeadersVisualStyles = false;
            dgv.ColumnHeadersDefaultCellStyle.BackColor = SuongMu;
            dgv.ColumnHeadersDefaultCellStyle.ForeColor = XanhReu;
            dgv.ColumnHeadersDefaultCellStyle.SelectionBackColor = SuongMu;
            dgv.ColumnHeadersDefaultCellStyle.Font = new Font("Segoe UI", 9.75F, FontStyle.Bold);
            dgv.ColumnHeadersBorderStyle = DataGridViewHeaderBorderStyle.Single;
            dgv.DefaultCellStyle.ForeColor = XanhReu;
            dgv.DefaultCellStyle.SelectionBackColor = SuongMu;
            dgv.DefaultCellStyle.SelectionForeColor = XanhReu;
            dgv.DefaultCellStyle.Padding = new Padding(4, 0, 4, 0);
            dgv.RowHeadersDefaultCellStyle.BackColor = Color.White;
            dgv.RowHeadersDefaultCellStyle.SelectionBackColor = SuongMu;
            dgv.RowHeadersBorderStyle = DataGridViewHeaderBorderStyle.None;
            dgv.CellBorderStyle = DataGridViewCellBorderStyle.SingleHorizontal;
            dgv.GridColor = SuongMu;
        }

       
        public static void MauBan(Button nut, string trangThai, bool ngungSuDung)
        {
            nut.FlatAppearance.BorderColor = SuongMu;
            nut.FlatAppearance.BorderSize = 1;
            if (ngungSuDung)
            {
                nut.BackColor = Color.FromArgb(232, 232, 232);
                nut.ForeColor = Color.Gray;
            }
            else if (trangThai == "Có khách")
            {
                nut.BackColor = XanhReu;
                nut.ForeColor = Color.White;
            }
            else if (trangThai == "Đã đặt")
            {
                nut.BackColor = CamNhat;
                nut.ForeColor = DoGach;
            }
            else
            {
                nut.BackColor = Color.White;
                nut.ForeColor = XanhReu;
            }
        }

       
        public static void DanhDauChon(Button nut, bool dangChon)
        {
            nut.FlatAppearance.BorderColor = dangChon ? CamDat : SuongMu;
            nut.FlatAppearance.BorderSize = dangChon ? 2 : 1;
        }

        
        public static void DatTrangThai(Form formCon, string trai, string phai)
        {
            FrmMain main = formCon.ParentForm as FrmMain;
            if (main != null)
                main.DatTrangThai(trai, phai);
        }

        
        public static void VuaManHinh(Form form)
        {
            form.Load += (s, e) =>
            {
                Rectangle vung = Screen.FromControl(form.Owner ?? form).WorkingArea;
                if (form.Width <= vung.Width && form.Height <= vung.Height) return;
                form.AutoScroll = true;
                form.AutoScrollMinSize = form.ClientSize;
                form.Size = new Size(Math.Min(vung.Width, form.Width), Math.Min(vung.Height, form.Height));
                form.Location = new Point(vung.Left + (vung.Width - form.Width) / 2,
                    vung.Top + (vung.Height - form.Height) / 2);
            };
        }

        

        private static Dictionary<Control, Rectangle> viTriGoc = new Dictionary<Control, Rectangle>();
        private static Dictionary<Control, Size> kichThuocGoc = new Dictionary<Control, Size>();

        
        public static void CoGian(Control cha)
        {
            if (kichThuocGoc.ContainsKey(cha)) return;
            kichThuocGoc[cha] = cha.ClientSize;
            foreach (Control c in cha.Controls)
            {
                if (c.Dock == DockStyle.None && !(c is TabPage))
                {
                    c.Anchor = AnchorStyles.Top | AnchorStyles.Left;
                    viTriGoc[c] = c.Bounds;
                    c.Disposed += Control_Disposed;
                }
               
                if (c is GroupBox || c is TabControl || c is TabPage || (c is Panel && !(c is FlowLayoutPanel)))
                    CoGian(c);
            }
            cha.Resize += Cha_Resize;
            cha.Disposed += Control_Disposed;
        }

        private static bool KeoCao(Control c)
        {
            return c is DataGridView || c is GroupBox || c is Panel || c is ListBox || c is TabControl ||
                   c is PictureBox || c is RichTextBox || (c is TextBox && ((TextBox)c).Multiline) ||
                   c.GetType().Name == "Chart";
        }

        private static void Cha_Resize(object sender, EventArgs e)
        {
            Control cha = (Control)sender;
            if (!kichThuocGoc.ContainsKey(cha)) return;
            Size goc = kichThuocGoc[cha];
            if (goc.Width == 0 || goc.Height == 0 || cha.ClientSize.Width == 0 || cha.ClientSize.Height == 0) return;
            float tiLeNgang = (float)cha.ClientSize.Width / goc.Width;
            float tiLeDoc = (float)cha.ClientSize.Height / goc.Height;
            if (tiLeNgang < 1) tiLeNgang = 1;   
            if (tiLeDoc < 1) tiLeDoc = 1;
            foreach (Control c in cha.Controls)
            {
                if (!viTriGoc.ContainsKey(c)) continue;
                Rectangle r = viTriGoc[c];
                int cao = KeoCao(c) ? (int)(r.Height * tiLeDoc) : r.Height;
                c.SetBounds((int)(r.X * tiLeNgang), (int)(r.Y * tiLeDoc), (int)(r.Width * tiLeNgang), cao);
            }
        }

      
        private static void Control_Disposed(object sender, EventArgs e)
        {
            Control c = (Control)sender;
            viTriGoc.Remove(c);
            kichThuocGoc.Remove(c);
        }
    }
}
