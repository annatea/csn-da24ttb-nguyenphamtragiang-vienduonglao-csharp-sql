using QLVDL.classforfrm;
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
    public partial class dotthuphi : UserControl
    {
        public dotthuphi()
        {
            InitializeComponent();
        }
        thaotaccsdl db = new thaotaccsdl();
        khoanphi kp = new khoanphi();
        class_dotthuphi dotthu = new class_dotthuphi();
        private bool dangNapDuLieu = false;
        private void label7_Click(object sender, EventArgs e)
        {

        }

        private void comboBox1_SelectedIndexChanged(object sender, EventArgs e)
        {

        }

        private void label5_Click(object sender, EventArgs e)
        {

        }

        private void cb_makhoanphi_SelectedIndexChanged(object sender, EventArgs e)
        {
            DataRowView row = cb_makhoanphi.SelectedItem as DataRowView;
            if (row != null)
            {
                txt_tenkhoanphi.Text = row["TenKP"].ToString();
            }
            else
            {
                txt_tenkhoanphi.Clear();
            }
        }
        private void bt_them_Click(object sender, EventArgs e)
        {
            string maDotThu = txt_madotthu.Text.Trim();
            string maKP = cb_makhoanphi.SelectedValue?.ToString() ?? "";
            string tenKP = txt_tenkhoanphi.Text.Trim();
            string maLuuTru = cb_maluutru.SelectedValue?.ToString() ?? "";
            if (maLuuTru == "" || maDotThu == "" || maKP == "" || tenKP == "")
            {
                MessageBox.Show("Vui lòng nhập đầy đủ thông tin!");
                return;
            }
            DateTime KyThu = new DateTime(dtp_kythu.Value.Year, dtp_kythu.Value.Month, 1);
            DateTime HanDong = dtp_handong.Value.Date;
            DateTime NgayBDT = dtp_ngaybatdauthu.Value.Date;
            if (KyThu > HanDong)
            {
                MessageBox.Show("Ngày hạn đóng phải trễ hơn hoặc bằng ngày kỳ thu!");
                return;
            }
            if (NgayBDT > HanDong || NgayBDT < KyThu)
            {
                MessageBox.Show("Ngày bắt đầu thu phải nằm trong khoảng từ kỳ thu đến hạn đóng!");
                return;
            }
            string kyThuSql = KyThu.ToString("yyyy-MM-dd");
            string hanDongSql = HanDong.ToString("yyyy-MM-dd");
            string ngayBDTSql = NgayBDT.ToString("yyyy-MM-dd");
            string sql = $@"INSERT INTO DotThuPhi (MaDotThu, MaKP, MaLuuTru, KyThu, HanDong, NgayBDT)
            VALUES ('{maDotThu}', '{maKP}', '{maLuuTru}', '{kyThuSql}', '{hanDongSql}', '{ngayBDTSql}')";
            dotthu.ThemDotThuPhi(sql);
            dgv_dotthuphi.DataSource = dotthu.getAllDotThuPhi();
            MessageBox.Show("Thêm thành công!");
            txt_madotthu.Text = dotthu.TaoMaDotThu();
           
        }

        private void bt_sua_Click(object sender, EventArgs e)
        {
            string maDotThu = txt_madotthu.Text.Trim();
            string maKP = cb_makhoanphi.SelectedValue?.ToString() ?? "";
            string tenKP = txt_tenkhoanphi.Text.Trim();
            string maLuuTru = cb_maluutru.SelectedValue?.ToString() ?? "";

            if (maLuuTru == "" || maDotThu == "" || maKP == "" || tenKP == "")
            {
                MessageBox.Show("Vui lòng nhập đầy đủ thông tin!");
                return;
            }

            DateTime KyThu = new DateTime(dtp_kythu.Value.Year, dtp_kythu.Value.Month, 1);
            DateTime HanDong = dtp_handong.Value.Date;
            DateTime NgayBDT = dtp_ngaybatdauthu.Value.Date;

            if (KyThu > HanDong)
            {
                MessageBox.Show("Ngày hạn đóng phải trễ hơn hoặc bằng ngày kỳ thu!");
                return;
            }

            if (NgayBDT > HanDong || NgayBDT < KyThu)
            {
                MessageBox.Show("Ngày bắt đầu thu phải nằm trong khoảng từ kỳ thu đến hạn đóng!");
                return;
            }

            string kyThuSql = KyThu.ToString("yyyy-MM-dd");
            string hanDongSql = HanDong.ToString("yyyy-MM-dd");
            string ngayBDTSql = NgayBDT.ToString("yyyy-MM-dd");

            string sql = $"UPDATE DotThuPhi SET " +
                         $"MaKP = '{maKP.Replace("'", "''")}', " +
                         $"MaLuuTru = '{maLuuTru.Replace("'", "''")}', " +
                         $"KyThu = '{kyThuSql}', " +
                         $"HanDong = '{hanDongSql}', " +
                         $"NgayBDT = '{ngayBDTSql}' " +
                         $"WHERE MaDotThu = '{maDotThu.Replace("'", "''")}'";

            dotthu.SuaDotThuPhi(sql);
            dgv_dotthuphi.DataSource = dotthu.getAllDotThuPhi();
            MessageBox.Show("Sửa thành công!");
        }

        private void bt_xoa_Click(object sender, EventArgs e)
        {
            if (MessageBox.Show("Bạn chắc chắn muốn xóa?", "Xác nhận",
            MessageBoxButtons.YesNo) != DialogResult.Yes) return;

            string sql = "delete from DotThuPhi where MaDotThu = '" + txt_madotthu.Text.Trim().Replace("'", "''") + "'";
            dotthu.XoaDotThuPhi(sql);
            dgv_dotthuphi.DataSource = dotthu.getAllDotThuPhi();
            MessageBox.Show("Xoá thành công!");
        }

        private void bt_huy_Click(object sender, EventArgs e)
        {
            txt_madotthu.Text = dotthu.TaoMaDotThu();
            cb_makhoanphi.SelectedIndex = 0;
            txt_tenkhoanphi.Clear();
            cb_maluutru.SelectedIndex = 0;
            dtp_kythu.Value = DateTime.Today;
            dtp_handong.Value = DateTime.Today;
            dtp_ngaybatdauthu.Value = DateTime.Today;
            dgv_dotthuphi.DataSource = dotthu.getAllDotThuPhi();
        }

        private void bt_tracuu_Click(object sender, EventArgs e)
        {
            string tuKhoa = txt_madotthu.Text.Trim().Replace("'", "''");
            if (tuKhoa == "")
            {
                dgv_dotthuphi.DataSource = dotthu.getAllDotThuPhi();
                return;
            }

            dgv_dotthuphi.DataSource = dotthu.TraCuuDotThuPhi(tuKhoa);
        }

        private void dgv_dotthuphi_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex < 0) return;
            DataGridViewRow row = dgv_dotthuphi.Rows[e.RowIndex];
            txt_madotthu.Text = row.Cells[0].Value?.ToString() ?? "";
            string maKP = row.Cells[1].Value?.ToString().Trim() ?? "";
            for (int i = 0; i < cb_makhoanphi.Items.Count; i++)
            {
                if (cb_makhoanphi.Items[i] is DataRowView item &&
                    item["MaKP"].ToString().Trim() == maKP)
                {
                    cb_makhoanphi.SelectedIndex = i;
                    break;
                }
            }
            txt_tenkhoanphi.Text = row.Cells[2].Value?.ToString() ?? "";
            string maLuuTru = row.Cells[3].Value?.ToString().Trim() ?? "";
            for (int i = 0; i < cb_maluutru.Items.Count; i++)
            {
                if (cb_maluutru.Items[i] is DataRowView item &&
                    item["MaLuuTru"].ToString().Trim() == maLuuTru)
                {
                    cb_maluutru.SelectedIndex = i;
                    break;
                }
            }
            if (DateTime.TryParse(row.Cells[4].Value?.ToString(), out DateTime kyThu))
                dtp_kythu.Value = kyThu;
            if (DateTime.TryParse(row.Cells[5].Value?.ToString(), out DateTime hanDong))
                dtp_handong.Value = hanDong;
            if (DateTime.TryParse(row.Cells[6].Value?.ToString(), out DateTime ngayBDT))
                dtp_ngaybatdauthu.Value = ngayBDT;
        }

        private void txt_tenkhoanphi_TextChanged(object sender, EventArgs e)
        {

        }
        private bool daNapDuLieu = false;

        public void NapDuLieu()
        {
            if (daNapDuLieu) return;

            if (this.DesignMode || LicenseManager.UsageMode == LicenseUsageMode.Designtime)
                return;
            dangNapDuLieu = true;
            try
            {
                cb_loctheo.SelectedIndex = 0;
                cb_kieuloc.SelectedIndex = 0;
                dgv_dotthuphi.DataSource = dotthu.getAllDotThuPhi();
                kp.HienThiLuuTru(cb_maluutru);
                kp.HienThiKP(cb_makhoanphi);
                txt_madotthu.Text = dotthu.TaoMaDotThu();
            }
            finally
            {
                dangNapDuLieu = false;
            }

            daNapDuLieu = true;
        }
        private void dotthuphi_Load(object sender, EventArgs e)
        {
            
           
            
        }

        private void panel2_Paint(object sender, PaintEventArgs e)
        {

        }
        private void ApDungLoc()
        {
            string locTheo = cb_loctheo.SelectedItem?.ToString() ?? "Tất cả";
            string kieuLoc = cb_kieuloc.SelectedItem?.ToString() ?? "Mặc định";
            dgv_dotthuphi.DataSource = dotthu.LocDotThuPhi(locTheo, kieuLoc);
        }

        private void cb_kieuloc_SelectedIndexChanged(object sender, EventArgs e)
        {
            ApDungLoc();
        }

        private void cb_loctheo_SelectedIndexChanged(object sender, EventArgs e)
        {
            ApDungLoc();
        }

        private void cb_maluutru_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (dangNapDuLieu)
                return;
        }

        private void txt_madotthu_TextChanged(object sender, EventArgs e)
        {

        }
    }
}
