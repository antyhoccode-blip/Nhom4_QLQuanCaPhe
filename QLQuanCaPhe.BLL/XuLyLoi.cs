using System.Data.SqlClient;
using System.Diagnostics;

namespace QLQuanCaPhe.BLL
{
  
    internal class XuLyLoi
    {
        public static BLLException TuSql(SqlException ex, string thongBao)
        {
            Debug.WriteLine("Lỗi SQL " + ex.Number + ": " + ex.Message);
            
            if (ex.Number == -2 || ex.Number == -1 || ex.Number == 2 || ex.Number == 53 || ex.Number == 26 ||
                ex.Number == 4060 || ex.Number == 18456 || ex.Number == 233 || ex.Number == 10061)
                return new BLLException("Không thể kết nối cơ sở dữ liệu.", ex);
            return new BLLException(thongBao, ex);
        }
    }
}
