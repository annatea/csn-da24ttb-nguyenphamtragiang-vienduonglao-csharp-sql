using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Data;

namespace QLVDL.classforfrm
{
    internal class monanuong
    {
        thaotaccsdl db;
        public monanuong()
        {
            db = new thaotaccsdl();
        }
        public DataTable getAllMonAnUong()
        {
            string sql = "SELECT * FROM MonAnUong";
            DataTable dt = db.execute(sql);
            return dt;
        }
        public void ThemMonAnUong(string sql)
        {
            db.executeNonQuery(sql);
        }
        public void SuaMonAnUong(string sql)
        {
            db.executeNonQuery(sql);
        }
        public void XoaMonAnUong(string sql)
        {
            db.executeNonQuery(sql);
        }
    }
}
