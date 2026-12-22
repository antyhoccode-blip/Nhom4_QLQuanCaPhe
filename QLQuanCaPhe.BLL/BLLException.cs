using System;

namespace QLQuanCaPhe.BLL
{
 
    public class BLLException : Exception
    {
        public BLLException(string thongBao) : base(thongBao)
        {
        }

        public BLLException(string thongBao, Exception loiGoc) : base(thongBao, loiGoc)
        {
        }
    }
}
