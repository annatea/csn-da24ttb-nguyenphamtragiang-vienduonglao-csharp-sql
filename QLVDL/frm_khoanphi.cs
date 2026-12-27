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
    public partial class frm_khoanphi : UserControl
    {
        public frm_khoanphi()
        {
            InitializeComponent();
        }
        thaotaccsdl db = new thaotaccsdl();
        khoanphi kp = new khoanphi();
        private void panel2_Paint(object sender, PaintEventArgs e)
        {

        }

        private void bt_tracuu_Click(object sender, EventArgs e)
        {

        }

        private void bt_huy_Click(object sender, EventArgs e)
        {
            txt_maKP.Text = kp.TaoMaKP();
            txt_tenKP.Clear();
            txt_sotien.Clear();
            cb_maluutru.SelectedIndex = -1;
            txt_tenKP.Focus();
            dgv_bangKP.DataSource = kp.getAllKhoanPhi();
        }

        private void bt_xoa_Click(object sender, EventArgs e)
        {
            string maKP = txt_maKP.Text.Trim();
            if (maKP == "")
            {
                MessageBox.Show("Vui lòng chọn khoản phí cần xóa!");
                return;
            }
            string sqlKiemTra = $"SELECT COUNT(*) FROM DotThuPhi WHERE MaKP = '{maKP}'";
            int soDongLienQuan = Convert.ToInt32(db.execute(sqlKiemTra).Rows[0][0]);
            if (soDongLienQuan > 0)
            {
                MessageBox.Show("Không thể xóa khoản phí này vì đã có đợt thu phí liên quan!");
                return;
            }
            if (MessageBox.Show("Bạn chắc chắn muốn xóa?", "Xác nhận",
                MessageBoxButtons.YesNo) != DialogResult.Yes) return;
            string sql = $"DELETE FROM KhoanPhi WHERE MaKP = '{maKP}'";
            kp.XoaKhoanPhi(sql);
            dgv_bangKP.DataSource = kp.getAllKhoanPhi();
            txt_maKP.Text = kp.TaoMaKP();
            MessageBox.Show("Xoá thành công!");
        }

        private void bt_sua_Click(object sender, EventArgs e)
        {
            string maKP = txt_maKP.Text.Trim();
            string tenKP = txt_tenKP.Text.Trim();
            string soTien = txt_sotien.Text.Trim();
            string maLuuTru = cb_maluutru.SelectedValue?.ToString() ?? "";

            if (maKP == "" || tenKP == "" || soTien == "" || maLuuTru == "")
            {
                MessageBox.Show("Vui lòng nhập đầy đủ thông tin!");
                return;
            }

            if (!decimal.TryParse(soTien, out decimal tien) || tien < 0)
            {
                MessageBox.Show("Vui lòng nhập số tiền bằng số!");
                txt_sotien.Focus();
                txt_sotien.SelectAll();
                return;
            }
            string tienSql = tien.ToString(System.Globalization.CultureInfo.InvariantCulture);
            string sql = $"UPDATE KhoanPhi SET " +
                         $"TenKP = N'{tenKP.Replace("'", "''")}', " +
                         $"SoTien = {tienSql}, " +
                         $"MaLuuTru = '{maLuuTru}' " +
                         $"WHERE MaKP = '{maKP}'";
            kp.SuaKhoanPhi(sql);
            dgv_bangKP.DataSource = kp.getAllKhoanPhi();
            MessageBox.Show("Sửa thành công!");
        }

        private void bt_them_Click(object sender, EventArgs e)
        {
            string maKP = txt_maKP.Text.Trim();
            string tenKP = txt_tenKP.Text.Trim();
            string soTien = txt_sotien.Text.Trim();
            string maLuuTru = cb_maluutru.SelectedValue?.ToString()??"";
            if (tenKP == "" || soTien == "")
            {
                MessageBox.Show("Vui lòng nhập đầy đủ!");
                return;
            }
            if (!decimal.TryParse(soTien, out decimal tien) || tien < 0)
            {
                MessageBox.Show("Vui lòng nhập số tiền bằng số!");
                txt_sotien.Focus();
                txt_sotien.SelectAll();
                return;
            }
            string tienSql = tien.ToString(System.Globalization.CultureInfo.InvariantCulture);
            string sql = $"INSERT INTO KhoanPhi (MaKP, TenKP, SoTien, MaLuuTru) " +
                         $"VALUES ('{maKP}', N'{tenKP.Replace("'", "''")}', {tienSql}, '{maLuuTru}')";
            kp.ThemKhoanPhi(sql);
            dgv_bangKP.DataSource = kp.getAllKhoanPhi();
            MessageBox.Show("Thêm thành công!");
            txt_maKP.Text = kp.TaoMaKP();
        }

        private void dgv_bangKP_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            
            
                if (e.RowIndex < 0) return;
            
            DataRowView row = dgv_bangKP.Rows[e.RowIndex].DataBoundItem as DataRowView;
            if (row == null) return;
            txt_maKP.Text = row["MaKP"].ToString();
            txt_tenKP.Text = row["TenKP"].ToString();
            txt_sotien.Text = row["SoTien"].ToString();
            cb_maluutru.SelectedValue = row["MaLuuTru"];
           
        }
        private bool daNapDuLieu = false;

        public void NapDuLieu()
        {
            DataTable dt = kp.getAllKhoanPhi();

            dgv_bangKP.DataSource = null;
            dgv_bangKP.Columns.Clear();

            dgv_bangKP.AutoGenerateColumns = true;
            dgv_bangKP.ReadOnly = true;
            dgv_bangKP.AllowUserToAddRows = false;

            dgv_bangKP.DataSource = dt;

            dgv_bangKP.Refresh();


        }
        private void frm_khoanphi_Load(object sender, EventArgs e)
        {

           
        }
    }
}
