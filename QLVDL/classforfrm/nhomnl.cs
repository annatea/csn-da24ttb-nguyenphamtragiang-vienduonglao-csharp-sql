using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Data;

namespace QLVDL.classforfrm
{
    internal class nhomnl
    {
        thaotaccsdl db;
        public nhomnl()
        {
            db = new thaotaccsdl();
        }
        public DataTable getAllNhomNL()
        {
            string sql = "SELECT * FROM NhomNguyenLieu";
            DataTable dt = db.execute(sql);
            return dt;
        }
        public void ThemNhomNL(string sql)
        {
            db.executeNonQuery(sql);
        }
        public void SuaNhomNL(string sql)
        {
            db.executeNonQuery(sql);
        }
        public void XoaNhomNL(string sql)
        {
            db.executeNonQuery(sql);
        }
    }
}
