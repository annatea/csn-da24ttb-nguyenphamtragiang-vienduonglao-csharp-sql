using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Data;
namespace QLVDL.classforfrm
{
    internal class chitietdiung
    {
        thaotaccsdl db;
        public chitietdiung()
        {
            db = new thaotaccsdl();
        }
        public DataTable getAllChiTietDiUng()
        {
            string sql = "SELECT * FROM ChiTietDU";
            DataTable dt = db.execute(sql);
            return dt;
        }
        public void ThemChiTietDiUng(string sql)
        {
            db.executeNonQuery(sql);
        }
        public void SuaChiTietDiUng(string sql)
        {
            db.executeNonQuery(sql);
        }
        public void XoaChiTietDiUng(string sql)
        {
            db.executeNonQuery(sql);
        }
    }
}
