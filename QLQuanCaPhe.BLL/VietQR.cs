using System.Text;
using QRCoder;

namespace QLQuanCaPhe.BLL
{
    /// <summary>
    /// Tạo mã VietQR ngay trên máy theo chuẩn EMVCo / NAPAS (dùng khi không tải được ảnh từ img.vietqr.io).
    /// Nội dung mã gồm: mã BIN ngân hàng, số tài khoản, số tiền, nội dung chuyển khoản.
    /// </summary>
    public class VietQR
    {
        /// <summary>Một trường dữ liệu: ID (2 số) + độ dài (2 số) + giá trị.</summary>
        private static string Truong(string id, string giaTri)
        {
            return id + giaTri.Length.ToString("00") + giaTri;
        }

        public static string TaoNoiDung(string maBin, string soTaiKhoan, decimal soTien, string noiDungCK)
        {
            string taiKhoan = Truong("00", "A000000727")                                    // mã NAPAS
                            + Truong("01", Truong("00", maBin) + Truong("01", soTaiKhoan))  // ngân hàng + số TK
                            + Truong("02", "QRIBFTTA");                                     // chuyển vào tài khoản
            string chuoi = Truong("00", "01")                     // phiên bản
                         + Truong("01", "12")                     // mã động (có số tiền)
                         + Truong("38", taiKhoan)
                         + Truong("53", "704")                    // VND
                         + Truong("54", ((long)soTien).ToString())
                         + Truong("58", "VN")
                         + Truong("62", Truong("08", noiDungCK))
                         + "6304";
            return chuoi + Crc16(chuoi);
        }

        /// <summary>CRC16-CCITT (0xFFFF, đa thức 0x1021) theo chuẩn EMVCo.</summary>
        private static string Crc16(string s)
        {
            int crc = 0xFFFF;
            foreach (byte b in Encoding.UTF8.GetBytes(s))
            {
                crc ^= b << 8;
                for (int i = 0; i < 8; i++)
                    crc = (crc & 0x8000) != 0 ? ((crc << 1) ^ 0x1021) & 0xFFFF : (crc << 1) & 0xFFFF;
            }
            return crc.ToString("X4");
        }

        /// <summary>Vẽ mã QR thành ảnh PNG (thư viện QRCoder).</summary>
        public static byte[] TaoAnh(string noiDung)
        {
            QRCodeGenerator boTao = new QRCodeGenerator();
            QRCodeData duLieu = boTao.CreateQrCode(noiDung, QRCodeGenerator.ECCLevel.M);
            PngByteQRCode ma = new PngByteQRCode(duLieu);
            return ma.GetGraphic(10);
        }
    }
}
