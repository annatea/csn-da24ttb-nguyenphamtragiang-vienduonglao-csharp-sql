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
    public partial class frm_phong : UserControl
    {
        public frm_phong()
        {
            InitializeComponent();
        }
        thaotaccsdl db = new thaotaccsdl();
        phong p = new phong();

        private bool daNapDuLieu = false;

        public void NapDuLieu()
        {
            if (daNapDuLieu) return;

            db.kiemTraKetNoi();
            p.HienThiKhu(cb_makhu);
            txt_maphong.Text = p.TaoMaPhong();
            txt_maphong.ReadOnly = true;

            dgv_bangphong.DataSource = p.getAllPhong();

            daNapDuLieu = true;
        }
        private void frm_phong_Load(object sender, EventArgs e)
        {
            

        }

        private void bt_them_Click(object sender, EventArgs e)
        {
            string maPhong = txt_maphong.Text.Trim();
            string SoPhong = txt_sophong.Text.Trim();
            string TongSoGiuong = txt_tongsogiuong.Text.Trim();
            string maKhu = cb_makhu.SelectedValue.ToString();
            
            if (maPhong=="" || SoPhong==""|| TongSoGiuong=="")
            {
                MessageBox.Show("Vui lòng nhập đầy đủ thông tin!");
                return;
            }
            string sql = $"INSERT INTO Phong (MaPhong, SoPhong,TongSoGiuong, MaKhu) VALUES ('{maPhong}', '{SoPhong}', '{TongSoGiuong}', '{maKhu}')";
            p.ThemPhong(sql);
            dgv_bangphong.DataSource = p.getAllPhong();
            MessageBox.Show("Thêm thành công!");
            txt_maphong.Text = p.TaoMaPhong();
        }
        public void HienThiKhu()
        {
            DataRowView row = cb_makhu.SelectedItem as DataRowView;
            if (row != null)
            {
                txt_tenkhu.Text = row["TenKhu"].ToString();
            }
            else
            {
                txt_tenkhu.Clear();
            }
            
        }

        private void cb_makhu_SelectedIndexChanged(object sender, EventArgs e)
        {
            HienThiKhu();
        }

        private void dgv_bangphong_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {

        }

        private void dgv_bangphong_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex >= 0)
            {
                if (e.RowIndex < 0) return;

                DataRowView row = dgv_bangphong.Rows[e.RowIndex].DataBoundItem as DataRowView;

                if (row == null) return;
                txt_maphong.Text = row["MaPhong"].ToString();
                txt_sophong.Text = row["SoPhong"].ToString();
                txt_tongsogiuong.Text = row["TongSoGiuong"].ToString();
                cb_makhu.SelectedValue = row["MaKhu"];
                txt_tenkhu.Text = row["TenKhu"].ToString();
            }
        }

        private void bt_sua_Click(object sender, EventArgs e)
        {
            string maPhong = txt_maphong.Text.Trim();
            string SoPhong = txt_sophong.Text.Trim();
            string TongSoGiuong = txt_tongsogiuong.Text.Trim();
            string maKhu = cb_makhu.SelectedValue.ToString();
            if (maPhong == "" || SoPhong == "" || TongSoGiuong == "")
            {
                MessageBox.Show("Vui lòng nhập đầy đủ thông tin!");
                return;
            }
            string sql = "UPDATE Phong SET SoPhong = '" + SoPhong + "'," +
                " TongSoGiuong = '" + TongSoGiuong + "'," +
                " MaKhu = '" + maKhu + "' WHERE MaPhong = '" + maPhong + "'";
            p.SuaPhong(sql);
            dgv_bangphong.DataSource = p.getAllPhong();
            MessageBox.Show("Sửa thành công!");

        }

        private void bt_xoa_Click(object sender, EventArgs e)
        {

            if (MessageBox.Show("Bạn chắc chắn muốn xóa?", "Xác nhận",
                MessageBoxButtons.YesNo) != DialogResult.Yes) return;
            string sql = "DELETE FROM Phong WHERE MaPhong = '" + txt_maphong.Text + "'";
            p.XoaPhong(sql);
            dgv_bangphong.DataSource = p.getAllPhong();
            MessageBox.Show("Xoá thành công!");
        }

        private void bt_huy_Click(object sender, EventArgs e)
        {
            txt_sophong.Clear();
            txt_tongsogiuong.Clear();
            cb_makhu.SelectedIndex = -1;
            txt_maphong.Text = p.TaoMaPhong();
            txt_tenkhu.Clear();
            txt_sophong.Focus();
            dgv_bangphong.DataSource = p.getAllPhong();
        }

        private void bt_tracuu_Click(object sender, EventArgs e)
        {
            string SoPhong = txt_sophong.Text.Trim();
            string maKhu = "";
            if (cb_makhu.SelectedValue != null)
                maKhu = cb_makhu.SelectedValue?.ToString() ?? "";
            DataTable dt = p.TraCuuPhong("", SoPhong, maKhu);
            dgv_bangphong.DataSource = dt;
            if (dt.Rows.Count == 0)
            {
                MessageBox.Show("Không tìm thấy thông tin phòng!");
            }
            
        }
    }
}
