using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Data;
using System.Windows.Forms;
namespace QLVDL
{
    internal class class_dotthuphi
    {
        thaotaccsdl db;
        public class_dotthuphi()
        {
            db = new thaotaccsdl();
        }
        public DataTable getAllDotThuPhi()
        {
            string sql = @"
        SELECT 
            dtp.MaDotThu,
            dtp.MaKP,
            kp.TenKP,
            dtp.MaLuuTru,
            dtp.KyThu,
            dtp.HanDong,
            dtp.NgayBDT
        FROM DotThuPhi dtp
        INNER JOIN KhoanPhi kp
            ON dtp.MaKP = kp.MaKP";
            return db.execute(sql);
        }
        public string TaoMaDotThu()
        {
            string sql = @"SELECT ISNULL(MAX(TRY_CONVERT(INT,
                  SUBSTRING(MaDotThu, 3, LEN(MaDotThu)))), 0) + 1
                  FROM DotThuPhi
                  WHERE MaDotThu LIKE 'DT[0-9]%'";
            DataTable dt = db.execute(sql);
            int so = Convert.ToInt32(dt.Rows[0][0]);
            return "DT" + so.ToString("D3");
        }
        public DataTable TraCuuDotThuPhi(string tuKhoa)
        {
            string sql = $@"
                SELECT dtp.MaDotThu, dtp.MaKP, kp.TenKP, dtp.MaLuuTru, dtp.KyThu, dtp.HanDong, dtp.NgayBDT
                FROM DotThuPhi dtp
                INNER JOIN KhoanPhi kp ON dtp.MaKP = kp.MaKP
                WHERE dtp.MaDotThu LIKE '%{tuKhoa}%'
                   OR dtp.MaKP LIKE '%{tuKhoa}%'
                   OR kp.TenKP LIKE N'%{tuKhoa}%'
                   OR dtp.MaLuuTru LIKE '%{tuKhoa}%'";
            return db.execute(sql);
        }
        public DataTable LocDotThuPhi(string locTheo, string kieuLoc)
        {
            string sql = @"
        SELECT
            dtp.MaDotThu,
            dtp.MaKP,
            kp.TenKP,
            dtp.MaLuuTru,
            dtp.KyThu,
            dtp.HanDong,
            dtp.NgayBDT
        FROM DotThuPhi dtp
        INNER JOIN KhoanPhi kp
            ON dtp.MaKP = kp.MaKP";

            string cotSapXep = "";
            if (locTheo == "Mã đợt thu")
                cotSapXep = "dtp.MaDotThu";
            else if (locTheo == "Mã hạn đóng" || locTheo == "Hạn đóng")
                cotSapXep = "dtp.HanDong";

            string huong = "";
            if (kieuLoc == "Tăng dần")
                huong = "ASC";
            else if (kieuLoc == "Giảm dần")
                huong = "DESC";

            if (cotSapXep != "" && huong != "")
                sql += $" ORDER BY {cotSapXep} {huong}";

            return db.execute(sql);
        }
        public void HienThiDotThu(ComboBox cb)
        {
            cb.DataSource = db.execute("SELECT MaDotThu FROM DotThuPhi");
            cb.DisplayMember = "MaDotThu";
            cb.ValueMember = "MaDotThu";
        }
        public void ThemDotThuPhi(string sql)
        {
            db.executeNonQuery(sql);
        }
        public void SuaDotThuPhi(string sql)
        {
            db.executeNonQuery(sql);
        }
        public void XoaDotThuPhi(string sql)
        {
            db.executeNonQuery(sql);
        }
    }
}
