using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Data;

namespace QLVDL.classforfrm
{
    internal class ncc
    {
        thaotaccsdl db;
        public ncc()
        {
            db = new thaotaccsdl();
        }
        public DataTable getAllNCC()
        {
            string sql = "SELECT * FROM NhaCungCap";
            DataTable dt = db.execute(sql);
            return dt;
        }
        public void ThemNCC(string sql)
        {
            db.executeNonQuery(sql);
        }
        public void SuaNCC(string sql)
        {
            db.executeNonQuery(sql);
        }
        public void XoaNCC(string sql)
        {
            db.executeNonQuery(sql);
        }
    }
}
