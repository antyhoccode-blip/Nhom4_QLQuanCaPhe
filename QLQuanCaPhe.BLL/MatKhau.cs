using System;
using System.Security.Cryptography;
using System.Text;

namespace QLQuanCaPhe.BLL
{
    
    public class MatKhau
    {
        public const string MAC_DINH = "123456";

        public static string TaoSalt()
        {
            return Convert.ToHexString(RandomNumberGenerator.GetBytes(16));
        }

        public static string Bam(string salt, string matKhau)
        {
            return Convert.ToHexString(SHA256.HashData(Encoding.UTF8.GetBytes(salt + matKhau)));
        }
    }
}
