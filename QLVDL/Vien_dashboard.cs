using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace QLVDL
{
    public partial class Vien_dashboard : UserControl
    {
        internal static bool visible;

        public Vien_dashboard()
        {
            InitializeComponent();
        }

        private void label2_Click(object sender, EventArgs e)
        {

        }

        private void Vien_dashboard_Load(object sender, EventArgs e)
        {


            if (this.DesignMode || LicenseManager.UsageMode == LicenseUsageMode.Designtime)
                return;

            thaotaccsdl db = new thaotaccsdl();
           
            L_tongnct.Text = db.execute("SELECT COUNT(*) FROM NguoiCaoTuoi").Rows[0][0].ToString();
            L_tongsogiuong.Text = db.execute("SELECT COUNT(*) FROM Phong").Rows[0][0].ToString();
            L_tongsonguyenlieu.Text = db.execute("SELECT COUNT(*) FROM NguyenLieu").Rows[0][0].ToString();

            
            dgv_sapdenhan.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.DisplayedCells;
            dgv_sapdenhan.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.DisableResizing;
            dgv_sapdenhan.ColumnHeadersHeight = 36;
            dgv_sapdenhan.ReadOnly = true;
            dgv_sapdenhan.AllowUserToAddRows = false;
            dgv_sapdenhan.RowHeadersVisible = false;

            string sql = @"
        SELECT TOP 10
        dtp.MaDotThu AS [Mã đợt thu],
        kp.TenKP AS [Tên khoản phí],
        dtp.MaLuuTru AS [Mã lưu trú],
        dtp.KyThu AS [Kỳ thu],
        dtp.NgayBDT AS [Ngày bắt đầu],
        dtp.HanDong AS [Hạn đóng]
        FROM DotThuPhi dtp
        INNER JOIN KhoanPhi kp
        ON dtp.MaKP = kp.MaKP
        ORDER BY dtp.HanDong DESC";

            dgv_sapdenhan.Columns.Clear();
            dgv_sapdenhan.AutoGenerateColumns = true;
            dgv_sapdenhan.DataSource = db.execute(sql);

        }
    }
}

