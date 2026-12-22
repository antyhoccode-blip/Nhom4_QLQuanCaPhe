using System;
using System.Data;
using System.IO;
using System.Text;
using System.Windows.Forms;

namespace QLQuanCaPhe.GUI
{
  
    public class XuatFile
    {
        public static void LuuCSV(DataTable dt, string[] cot, string[] tieuDe, string tenGoiY)
        {
            SaveFileDialog dlg = new SaveFileDialog();
            dlg.Filter = "File Excel (CSV)|*.csv";
            dlg.FileName = tenGoiY + ".csv";
            if (dlg.ShowDialog() != DialogResult.OK) return;

            StringBuilder sb = new StringBuilder();
            sb.AppendLine(string.Join(",", Array.ConvertAll(tieuDe, BaoNgoac)));
            foreach (DataRow r in dt.Rows)
            {
                string[] giaTri = new string[cot.Length];
                for (int i = 0; i < cot.Length; i++)
                {
                    object v = r[cot[i]];
                    if (v is DateTime)
                        giaTri[i] = ((DateTime)v).ToString("dd/MM/yyyy HH:mm");
                    else
                        giaTri[i] = v == DBNull.Value ? "" : v.ToString();
                    giaTri[i] = BaoNgoac(giaTri[i]);
                }
                sb.AppendLine(string.Join(",", giaTri));
            }
            File.WriteAllText(dlg.FileName, sb.ToString(), new UTF8Encoding(true));
            ThongBao.ThanhCong("Đã xuất file: " + dlg.FileName);
        }

        private static string BaoNgoac(string s)
        {
            return "\"" + (s ?? "").Replace("\"", "\"\"") + "\"";
        }
    }
}
