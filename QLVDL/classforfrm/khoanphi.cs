using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Data;
using System.Windows.Forms;

namespace QLVDL.classforfrm
{
    internal class khoanphi
    {
        thaotaccsdl db;
        public khoanphi()
        {
            db = new thaotaccsdl();
        }
        public DataTable getAllKhoanPhi()
        {
            string sql = @"SELECT * FROM KhoanPhi;";
            DataTable dt = db.execute(sql);
            return dt;
            
        }
        public string TaoMaKP()
        {
            string sql = @"SELECT ISNULL(MAX(TRY_CONVERT(INT,
                  SUBSTRING(MaKP, 3, LEN(MaKP)))), 0) + 1
                  FROM KhoanPhi
                  WHERE MaKP LIKE 'KP[0-9]%'";
            DataTable dt = db.execute(sql);
            int so = Convert.ToInt32(dt.Rows[0][0]);
            return "KP" + so.ToString("D3");
        }
        public void ThemKhoanPhi(string sql)
        {
            db.executeNonQuery(sql);
        }
        public void SuaKhoanPhi(string sql)
        {
            db.executeNonQuery(sql);
        }
        public void XoaKhoanPhi(string sql)
        {
            db.executeNonQuery(sql);
        }
        public void HienThiLuuTru(ComboBox cb)
        {
            string sql = "select * from LuuTru";
            cb.DataSource = db.execute(sql);
            cb.DisplayMember = "MaLuuTru";
            cb.ValueMember = "MaLuuTru"; 
        }
        public void HienThiKP(ComboBox cb)
        {
            string sql = "select * from KhoanPhi";
            cb.DataSource = db.execute(sql);
            cb.DisplayMember = "MaKP";
            cb.ValueMember = "MaKP";
        }
    }
}
