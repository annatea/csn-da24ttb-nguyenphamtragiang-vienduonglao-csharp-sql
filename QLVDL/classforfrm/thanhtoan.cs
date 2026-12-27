using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Data;


namespace QLVDL.classforfrm
{
    internal class thanhtoan
    {
        thaotaccsdl db;

        public thanhtoan()
        {
            db = new thaotaccsdl();
        }
        public DataTable getAllThanhToan()
        {
            string sql = @"
                SELECT
                    tt.MaTT,
                    tt.MaDotThu,
                    dtp.MaKP,
                    kp.TenKP,
                    tt.MaNCT,
                    nct.HoTenNCT,
                    tt.NgayTT,
                    tt.SoTienDaDong,
                    tt.PhuongThucTT,
                    tt.GhiChu
                FROM ThanhToan tt
                INNER JOIN DotThuPhi dtp ON tt.MaDotThu = dtp.MaDotThu
                INNER JOIN KhoanPhi kp ON dtp.MaKP = kp.MaKP
                INNER JOIN NguoiCaoTuoi nct ON tt.MaNCT = nct.MaNCT";
            return db.execute(sql);
        }
        public string TaoMaTT()
        {
            string sql = @"SELECT ISNULL(MAX(TRY_CONVERT(INT,
                  SUBSTRING(MaTT, 3, LEN(MaTT)))), 0) + 1
                  FROM ThanhToan
                  WHERE MaTT LIKE 'TT[0-9]%'";
            DataTable dt = db.execute(sql);
            int so = Convert.ToInt32(dt.Rows[0][0]);
            return "TT" + so.ToString("D3");
        }
        public DataTable TraCuuThanhToan(string tuKhoa)
        {
            string sql = $@"
        SELECT
            tt.MaTT,
            tt.MaDotThu,
            dtp.MaKP,
            kp.TenKP,
            tt.MaNCT,
            tt.NgayTT,
            tt.SoTienDaDong,
            tt.PhuongThucTT,
            tt.GhiChu
        FROM ThanhToan tt
        INNER JOIN DotThuPhi dtp
            ON tt.MaDotThu = dtp.MaDotThu
        INNER JOIN KhoanPhi kp
            ON dtp.MaKP = kp.MaKP
        WHERE tt.MaTT LIKE '%{tuKhoa}%'
           OR tt.MaDotThu LIKE '%{tuKhoa}%'
           OR tt.MaNCT LIKE '%{tuKhoa}%'
           OR dtp.MaKP LIKE '%{tuKhoa}%'
           OR kp.TenKP LIKE N'%{tuKhoa}%'
           OR tt.PhuongThucTT LIKE N'%{tuKhoa}%'";
            return db.execute(sql);
        }
        public void ThemThanhToan(string sql)
        {
            db.executeNonQuery(sql);
        }
        public void SuaThanhToan(string sql)
        {
            db.executeNonQuery(sql);
        }
        public void XoaThanhToan(string sql)
        {
            db.executeNonQuery(sql);
        }
    }
}
