using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Data;
namespace QLVDL
{
    internal class NguoiThan
    {
        thaotaccsdl db;
        public NguoiThan()
        {
            db = new thaotaccsdl();
        }
        public DataTable getAllNguoiThan()
        {
            string sql = "SELECT * FROM NguoiThan";
            DataTable dt = db.execute(sql);
            return dt;
        }
        public void ThemNguoiThan(string sql)
        {
            db.executeNonQuery(sql);
        }
        public void SuaNguoiThan(string sql)
        {
            db.executeNonQuery(sql);
        }
        public void XoaNguoiThan(string sql)
        {
            db.executeNonQuery(sql);
        }
    }
}
