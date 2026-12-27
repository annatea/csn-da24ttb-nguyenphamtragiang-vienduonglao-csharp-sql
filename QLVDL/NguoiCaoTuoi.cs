using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace QLVDL
{
    internal class NguoiCaoTuoi
    {
        // cach ket noi sql bang nct
        thaotaccsdl db;
        //goi thuc thi cau lenh select tu csdl
        public NguoiCaoTuoi()
        {
            db = new thaotaccsdl();
        }

        // Lay danh sach nguoi cao tuoi
        public DataTable getAllNCT()
        {
            string sql = "SELECT * FROM NguoiCaoTuoi";

            DataTable dt = db.execute(sql);

            return dt;
        }
        public void HienThiNCT(ComboBox cb)
        {
            string sql = "select MaNCT, HoTenNCT from NguoiCaoTuoi";
            cb.DataSource = db.execute(sql);
            cb.DisplayMember = "MaNCT";
            cb.ValueMember = "MaNCT";
        }
        public void ThemNCT(string sql)
        {
            db.executeNonQuery(sql);
        }
        public void SuaNCT(string sql)
        {
            db.executeNonQuery(sql);
        }
        public void XoaNCT(string sql)
        {
            db.executeNonQuery(sql);
        }

    }
}
