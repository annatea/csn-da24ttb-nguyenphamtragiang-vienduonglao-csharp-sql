using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Data;
using System.Windows.Forms;
namespace QLVDL.classforfrm
{
    internal class lienhenguoithan
    {
        thaotaccsdl db;
        public lienhenguoithan()
        {
            db = new thaotaccsdl();
        }

        public DataTable getAllLienHeNT()
        {
            string sql = @"select nct.MaNCT, nct.HoTenNCT, nt.MaNT, nt.HoTenNT,
            lh.QuanHe from LienHeNT lh, NguoiCaoTuoi nct, NguoiThan nt 
            where lh.MaNCT = nct.MaNCT AND lh.MaNT = nt.MaNT";
            DataTable dt = db.execute(sql);
            return dt;
        }


        public DataTable TraCuuLienHeNT(string maNCT, string maNT)
        {
            string sql = @"
        SELECT nct.MaNCT, nct.HoTenNCT,
               nt.MaNT, nt.HoTenNT, lh.QuanHe
        FROM LienHeNT lh,
             NguoiCaoTuoi nct,
             NguoiThan nt
        WHERE lh.MaNCT = nct.MaNCT
        AND lh.MaNT = nt.MaNT";

            if (maNCT != "")
            {
                sql += " AND lh.MaNCT = '" + maNCT + "'";
            }

            if (maNT != "")
            {
                sql += " AND lh.MaNT = '" + maNT + "'";
            }

            return db.execute(sql);
        }

        public void HienThiLienHeNCT(ComboBox cb)
        {
            string sql = "select MaNCT, HoTenNCT from NguoiCaoTuoi";
            cb.DataSource = db.execute(sql);
            cb.DisplayMember = "MaNCT";
            cb.ValueMember = "MaNCT";
        }
        public void HienThiNguoiThan(ComboBox cb)
        {
            string sql = "select MaNT, HoTenNT from NguoiThan";
            cb.DataSource = db.execute(sql);
            cb.DisplayMember = "MaNT";
            cb.ValueMember = "MaNT";
        }
        
        public void ThemLienHeNT(string sql)
        {
            db.executeNonQuery(sql);
        }
        public void SuaLienHeNT(string sql)
        {
            db.executeNonQuery(sql);
        }
        public void XoaLienHeNT(string sql)
        {
            db.executeNonQuery(sql);
        }
    }
}
    