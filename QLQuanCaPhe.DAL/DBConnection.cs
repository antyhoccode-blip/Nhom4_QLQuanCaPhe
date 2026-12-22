using System.Configuration;
using System.Data;
using System.Data.SqlClient;

namespace QLQuanCaPhe.DAL
{
  
    public class DBConnection
    {
        public static SqlConnection GetConnection()
        {
            string chuoiKetNoi = ConfigurationManager.ConnectionStrings["QLQuanCaPhe"].ConnectionString;
            return new SqlConnection(chuoiKetNoi);
        }

       
        public static DataTable LayBang(string sql, params SqlParameter[] thamSo)
        {
            using (SqlConnection conn = GetConnection())
            {
                SqlCommand cmd = new SqlCommand(sql, conn);
                cmd.Parameters.AddRange(thamSo);
                SqlDataAdapter da = new SqlDataAdapter(cmd);
                DataTable dt = new DataTable();
                da.Fill(dt);
                return dt;
            }
        }

       
        public static int ThucThi(string sql, params SqlParameter[] thamSo)
        {
            using (SqlConnection conn = GetConnection())
            {
                SqlCommand cmd = new SqlCommand(sql, conn);
                cmd.Parameters.AddRange(thamSo);
                conn.Open();
                return cmd.ExecuteNonQuery();
            }
        }

       
        public static object LayGiaTri(string sql, params SqlParameter[] thamSo)
        {
            using (SqlConnection conn = GetConnection())
            {
                SqlCommand cmd = new SqlCommand(sql, conn);
                cmd.Parameters.AddRange(thamSo);
                conn.Open();
                return cmd.ExecuteScalar();
            }
        }

       
        public static SqlParameter TS(string ten, object giaTri)
        {
            return new SqlParameter(ten, giaTri ?? System.DBNull.Value);
        }
    }
}
