using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Data;
namespace QLVDL.classforfrm
{
    internal class khu
    {
        thaotaccsdl db;
        public khu()
        {
            db = new thaotaccsdl();
        }

        public DataTable getAllKhu()
        {
            string sql = "SELECT * FROM Khu";
            DataTable dt = db.execute(sql);
            return dt;
        }
        public void ThemKhu(string sql)
        {
            db.executeNonQuery(sql);
        }
        public void SuaKhu(string sql)
        {
            db.executeNonQuery(sql);
        }
        public void XoaKhu(string sql)
        {
            db.executeNonQuery(sql);
        }
    }
}
