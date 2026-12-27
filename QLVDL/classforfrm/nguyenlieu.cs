using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Data;

namespace QLVDL.classforfrm
{
    internal class nguyenlieu
    {
        thaotaccsdl db;
        public nguyenlieu()
        {
            db = new thaotaccsdl();
        }
        public DataTable getAllNguyenLieu()
        {
            string sql = "SELECT * FROM NguyenLieu";
            DataTable dt = db.execute(sql);
            return dt;
        }
        public void ThemNguyenLieu(string sql)
        {
            db.executeNonQuery(sql);
        }
        public void SuaNguyenLieu(string sql)
        {
            db.executeNonQuery(sql);
        }
        public void XoaNguyenLieu(string sql)
        {
            db.executeNonQuery(sql);
        }
    }
}
