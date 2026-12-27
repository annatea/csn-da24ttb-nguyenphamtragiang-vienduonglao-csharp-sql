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
    public partial class frm_lienhent : UserControl
    {
        public frm_lienhent()
        {
            InitializeComponent();
        }
        thaotaccsdl db = new thaotaccsdl();
        NguoiThan nt = new NguoiThan();
        lienhenguoithan lhnt = new lienhenguoithan();
        
        private void bt_them_Click(object sender, EventArgs e)
        {
            string maNCT = cb_manct.SelectedValue.ToString();
            string maNT = cb_mant.SelectedValue.ToString();
            string quanHe = txt_quanhe.Text.Trim();

            if (quanHe == "")
            {
                MessageBox.Show("Vui lòng nhập quan hệ!");
                return;
            }

            string sqlCheck = "SELECT * FROM LienHeNT WHERE MaNCT = '"
                              + maNCT + "' AND MaNT = '" + maNT + "'";

            DataTable dt = db.execute(sqlCheck);

            if (dt.Rows.Count > 0)
            {
                MessageBox.Show("Mối liên hệ này đã tồn tại!");
                return;
            }

            string sql = "INSERT INTO LienHeNT (MaNCT, MaNT, QuanHe) VALUES ('"
                         + maNCT + "', '" + maNT + "', N'" + quanHe + "')";

            lhnt.ThemLienHeNT(sql);

            dgv_bangLienHe.DataSource = lhnt.getAllLienHeNT();

            MessageBox.Show("Thêm thành công!");
        }
        private bool daNapDuLieu = false;

        public void NapDuLieu()
        {
            if (daNapDuLieu) return;

            if (this.DesignMode || LicenseManager.UsageMode == LicenseUsageMode.Designtime)
                return;

            try
            {
                db.kiemTraKetNoi();
                lhnt.HienThiLienHeNCT(cb_manct);
                lhnt.HienThiNguoiThan(cb_mant);
                dgv_bangLienHe.DataSource = lhnt.getAllLienHeNT();
                txt_hotennct.ReadOnly = true;
                txt_hotennt.ReadOnly = true;
            }
            catch (Exception ex)
            {
                MessageBox.Show("Lỗi: " + ex.Message);
            }

            daNapDuLieu = true;
        }
        private void frm_lienhent_Load(object sender, EventArgs e)
        {
            
        }

        private void HienThiTenNCT()
        {
            if (cb_manct.SelectedItem != null)
            {
                DataRowView row = cb_manct.SelectedItem as DataRowView;
                if(row != null)
                {
                    txt_hotennct.Text = row["HoTenNCT"].ToString();
                }
                else
                {
                    txt_hotennct.Clear();
                }
            }
        }

        private void HienThiTenNT()
        {
            
                DataRowView row = cb_mant.SelectedItem as DataRowView;

                if(row != null)
                {
                    txt_hotennt.Text = row["HoTenNT"].ToString();
                }
                else
                {
                //txt_hotennt.Text = "";
                txt_hotennt.Clear();
                }
            
        }
        private void dgv_bangLienHe_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {
            
        }

        private void dgv_bangLienHe_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex < 0) return;

            DataRowView row = dgv_bangLienHe.Rows[e.RowIndex].DataBoundItem as DataRowView;
            if (row == null) return;
            cb_manct.SelectedValue = row["MaNCT"].ToString();
            cb_mant.SelectedValue = row["MaNT"].ToString();
            txt_quanhe.Text = row["QuanHe"].ToString();
            txt_hotennct.Text = row["HoTenNCT"].ToString();
            txt_hotennt.Text = row["HoTenNT"].ToString();

        }
            

        private void cbnt_mouseclick(object sender, MouseEventArgs e)
        {

        }

        private void cb_manct_SelectedIndexChanged(object sender, EventArgs e)
        {
            HienThiTenNCT();
        }

        private void cb_mant_SelectedIndexChanged(object sender, EventArgs e)
        {
            HienThiTenNT();
        }
        
        
        private void panel2_Paint(object sender, PaintEventArgs e)
        {

        }

        private void cb_mant_SelectedIndexChanged_1(object sender, EventArgs e)
        {
            HienThiTenNT();
        }

        private void cb_manct_SelectedIndexChanged_1(object sender, EventArgs e)
        {
            HienThiTenNCT();   
        }

        private void bt_sua_Click(object sender, EventArgs e)
        {
            string maNCT = cb_manct.SelectedValue.ToString();
            string maNT = cb_mant.SelectedValue.ToString();
            string quanHe = txt_quanhe.Text.Trim();
            if (quanHe == "")
            {
                MessageBox.Show("Vui lòng nhập quan hệ!");
                return;
            }
            string sql = "UPDATE LienHeNT SET QuanHe = N'" + quanHe + "' WHERE MaNCT = '" + maNCT + "' AND MaNT = '" + maNT + "'";
            lhnt.SuaLienHeNT(sql);
            dgv_bangLienHe.DataSource = lhnt.getAllLienHeNT();
            MessageBox.Show("Sửa thành công!");
          
        }

        private void bt_huy_Click(object sender, EventArgs e)
        {
            cb_manct.SelectedIndex = -1;
            cb_mant.SelectedIndex = -1;
            txt_quanhe.Clear();
            txt_quanhe.Focus();
            txt_hotennct.Clear();
            dgv_bangLienHe.DataSource = lhnt.getAllLienHeNT();
        }

        private void bt_xoa_Click(object sender, EventArgs e)
        {
            
            if (MessageBox.Show("Bạn chắc chắn muốn xóa?", "Xác nhận",
                MessageBoxButtons.YesNo) != DialogResult.Yes) return;
            string sql = "DELETE FROM lienhent WHERE MANCT = '" + cb_manct.Text + "' AND MANT ='" + cb_mant.Text + "'";
            lhnt.XoaLienHeNT(sql);
            dgv_bangLienHe.DataSource = lhnt.getAllLienHeNT();
            MessageBox.Show("Xoá thành công!");
            
        }

        private void bt_tracuu_Click(object sender, EventArgs e)
        {
            string maNCT = "";
            string maNT = "";

            if (cb_manct.SelectedValue != null)
                maNCT = cb_manct.SelectedValue?.ToString()??"";

            if (cb_mant.SelectedValue != null)
                maNT = cb_mant.SelectedValue?.ToString()??"";

            DataTable dt = lhnt.TraCuuLienHeNT(maNCT, "");

            dgv_bangLienHe.DataSource = dt;

            if (dt.Rows.Count == 0)
            {
                MessageBox.Show("Không tìm thấy thông tin liên hệ!");
            }
        }

        private void panel1_Paint(object sender, PaintEventArgs e)
        {

        }
    }
}
