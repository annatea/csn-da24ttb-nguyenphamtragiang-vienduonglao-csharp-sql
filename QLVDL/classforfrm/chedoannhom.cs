using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Data;

namespace QLVDL
{
    
    internal class chedoannhom
    {
        thaotaccsdl db;
        public chedoannhom()
        {
            db = new thaotaccsdl();
        }
        public DataTable getAllCheDoAnNhom()
        {
            string sql = "SELECT MaCD, TenCD, MoTaCD, YeuCauDD, TrangThaiCD FROM CheDoAnNhom";
            DataTable dt = db.execute(sql);
            return dt;
        }
        public void ThemCheDoAnNhom(string sql)
        {
            db.executeNonQuery(sql);
        }
        public void SuaCheDoAnNhom(string sql)
        {
            db.executeNonQuery(sql);
        }
        public void XoaCheDoAnNhom(string sql)
        {
            db.executeNonQuery(sql);
        }
    }
}
