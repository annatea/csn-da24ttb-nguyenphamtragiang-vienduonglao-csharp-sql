using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Data;

namespace QLVDL.classforfrm
{
    internal class luutru
    {
        thaotaccsdl db;
        public luutru()
        {
            db = new thaotaccsdl();
        }
        public DataTable getAllLuuTru()
        {
            string sql = @"
        SELECT 
            lt.MaLuuTru,
            lt.MaNCT,
            n.HoTenNCT,
            lt.MaPhong,
            p.SoPhong,
            lt.BatDau,
            lt.KT
        FROM LuuTru lt
        INNER JOIN NguoiCaoTuoi n
            ON lt.MaNCT = n.MaNCT
        INNER JOIN Phong p
            ON lt.MaPhong = p.MaPhong";

            return db.execute(sql);
        }
        public string TaoMaLuuTru()
        {
            string sql = @"
            SELECT ISNULL(MAX(
            TRY_CONVERT(INT,
                SUBSTRING(MaLuuTru, 3, LEN(MaLuuTru))
            )
             ), 0) + 1
            FROM LuuTru
            WHERE MaLuuTru LIKE 'LT[0-9]%';";

            DataTable dt = db.execute(sql);

            int so = Convert.ToInt32(dt.Rows[0][0]);

            return "LT" + so.ToString("D3");
      
        }
        public DataTable TraCuuLuuTru(string maNCT, string maPhong)
        {
            string sql = @"
        SELECT 
            lt.MaLuuTru,
            lt.MaNCT,
            n.HoTenNCT,
            lt.MaPhong,
            p.SoPhong,
            lt.BatDau,
            lt.KT
        FROM LuuTru lt
        INNER JOIN NguoiCaoTuoi n
            ON lt.MaNCT = n.MaNCT
        INNER JOIN Phong p
            ON lt.MaPhong = p.MaPhong
        WHERE 1 = 1";

            if (!string.IsNullOrWhiteSpace(maNCT))
            {
                sql += " AND lt.MaNCT = '" + maNCT.Replace("'", "''") + "'";
            }

            if (!string.IsNullOrWhiteSpace(maPhong))
            {
                sql += " AND lt.MaPhong = '" + maPhong.Replace("'", "''") + "'";
            }

            return db.execute(sql);
        }
        public DataTable LocLuuTru(string loctheo, string maNCT, string maPhong, string kieuLoc)
{
            string sql = @"
        SELECT 
            lt.MaLuuTru,
            lt.MaNCT,
            n.HoTenNCT,
            lt.MaPhong,
            p.SoPhong,
            lt.BatDau,
            lt.KT
        FROM LuuTru lt
        INNER JOIN NguoiCaoTuoi n
            ON lt.MaNCT = n.MaNCT
        INNER JOIN Phong p
            ON lt.MaPhong = p.MaPhong
        WHERE 1 = 1";

            if (loctheo == "Mã NCT" && !string.IsNullOrWhiteSpace(maNCT))
            {
                sql += " AND lt.MaNCT = '" + maNCT.Replace("'", "''") + "'";
            }
            else if (loctheo == "Mã Phòng" && !string.IsNullOrWhiteSpace(maPhong))
            {
                sql += " AND lt.MaPhong = '" + maPhong.Replace("'", "''") + "'";
            }
            string cotSapXep = "lt.MaLuuTru";
            if (loctheo == "Mã NCT")
            {
                cotSapXep = "lt.MaNCT";
            }
            else if (loctheo == "Mã Phòng")
            {
                cotSapXep = "lt.MaPhong";
            }
            if (kieuLoc == "Tăng dần")
            {
                sql += $" ORDER BY {cotSapXep} ASC, lt.BatDau ASC";
            }
            else if (kieuLoc == "Giảm dần")
            {
                sql += $" ORDER BY {cotSapXep} DESC, lt.BatDau DESC";
            }
            else if (kieuLoc == "Từ A đến Z")
            {
                sql += " ORDER BY n.HoTenNCT ASC";
            }
            else if (kieuLoc == "Từ Z đến A")
            {
                sql += " ORDER BY n.HoTenNCT DESC";
            }

            return db.execute(sql);
        }


        public void ThemLuuTru(string sql)
        {
            db.executeNonQuery(sql);
        }
        public void SuaLuuTru(string sql)
        {
            db.executeNonQuery(sql);
        }
        public void XoaLuuTru(string sql)
        {
            db.executeNonQuery(sql);
        }
    }
}
