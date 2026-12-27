using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Data;

namespace QLVDL.classforfrm
{
    internal class theodoichedo
    {
        thaotaccsdl db;
        public theodoichedo()
        {
            db = new thaotaccsdl();
        }
        public DataTable getAllCheDo()
        {
            string sql = "SELECT * FROM CheDo";
            DataTable dt = db.execute(sql);
            return dt;
        }
        public void ThemCheDo(string sql)
        {
            db.executeNonQuery(sql);
        }
        public void SuaCheDo(string sql)
        {
            db.executeNonQuery(sql);
        }
        public void XoaCheDo(string sql)
        {
            db.executeNonQuery(sql);
        }
    }
}
