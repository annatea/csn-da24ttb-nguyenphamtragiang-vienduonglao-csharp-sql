using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Data;
using System.Windows.Forms;
namespace QLVDL.classforfrm
{
    internal class phong
    {
        thaotaccsdl db;
        public phong()
        {
            db = new thaotaccsdl();
        }
        public DataTable getAllPhong()
        {
            string sql = @"SELECT Phong.MaPhong,
                          Phong.SoPhong,
                          Phong.TongSoGiuong,
                          Khu.TenKhu,
                          Phong.MaKhu
                   FROM Phong
                   INNER JOIN Khu
                   ON Phong.MaKhu = Khu.MaKhu";
            DataTable dt = db.execute(sql);
            return dt;
        }
        public void HienThiKhu(ComboBox cb)
        {
            string sql = "SELECT * FROM Khu";
            cb.DataSource = db.execute(sql);
            cb.DisplayMember = "MaKhu";
            cb.ValueMember = "MaKhu";
           
        }
        public void HienThiPhong(ComboBox cb)
        {
            string sql = "select * from Phong";
            cb.DataSource = db.execute(sql);
            cb.DisplayMember = "MaPhong";
            cb.ValueMember = "MaPhong";
        }
        public void ThemPhong(string sql)
        {
            db.executeNonQuery(sql);
        }
        public void SuaPhong(string sql)
        {
            db.executeNonQuery(sql);
        }
        public void XoaPhong(string sql)
        {
            db.executeNonQuery(sql);
        }
        //tao thu tu cho ma phong tu dong 
        public string TaoMaPhong()
        {
            string sql = @"SELECT ISNULL(MAX(TRY_CONVERT(INT,
                  SUBSTRING(MaPhong, 2, LEN(MaPhong)))), 0) + 1
                  FROM Phong
                  WHERE MaPhong LIKE 'P[0-9]%'";

            DataTable dt = db.execute(sql);

            int so = Convert.ToInt32(dt.Rows[0][0]);

            return "P" + so.ToString("D3");
        }
        public DataTable TraCuuPhong(string maPhong, string SoPhong, string maKhu)
        {
            string sql = @"SELECT Phong.MaPhong,
                          Phong.SoPhong,
                          Phong.TongSoGiuong,
                          Khu.TenKhu,
                          Phong.MaKhu
                   FROM Phong
                   INNER JOIN Khu
                   ON Phong.MaKhu = Khu.MaKhu";
            if (maPhong != "")
            {
                sql += " WHERE Phong.MaPhong LIKE '%" + maPhong + "%'";
            }
            if (SoPhong != "")
            {
                sql += " AND Phong.SoPhong LIKE '%" + SoPhong + "%'";
            }
            if (maKhu != "")
            {
                sql += " AND Phong.MaKhu LIKE '%" + maKhu + "%'";
            }
            return db.execute(sql);
        }
        
    }
}
