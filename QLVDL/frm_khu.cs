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
    public partial class frm_khu : UserControl
    {
        public frm_khu()
        {
            InitializeComponent();
        }

        thaotaccsdl db = new thaotaccsdl();
        khu k = new khu();

        private void bt_them_Click(object sender, EventArgs e)
        {
            if (txt_makhu.Text == "")
            {
                MessageBox.Show("Vui lòng nhập mã khu!");
                return;
            }
            if (txt_tenkhu.Text == "")
            {
                MessageBox.Show("Vui lòng nhập tên khu!");
                return;
            }
            string sql = "INSERT INTO Khu (MaKhu, TenKhu) VALUES ('" + txt_makhu.Text + "', N'" + txt_tenkhu.Text + "')";
            k.ThemKhu(sql);
            dgv_bangkhu.DataSource = k.getAllKhu();
            MessageBox.Show("Thêm thành công!");
        }
        private bool daNapDuLieu = false;

        public void NapDuLieu()
        {
            if (daNapDuLieu) return;

            dgv_bangkhu.DataSource = k.getAllKhu();

            daNapDuLieu = true;
        }
        private void frm_khu_Load(object sender, EventArgs e)
        {
            

            
        }

        private void bt_sua_Click(object sender, EventArgs e)
        {
            string sql = "UPDATE Khu SET TenKhu = N'" + txt_tenkhu.Text + "' WHERE MaKhu = '" + txt_makhu.Text + "'";
            k.SuaKhu(sql);
            dgv_bangkhu.DataSource = k.getAllKhu();
            MessageBox.Show("Sửa thành công!");
        }

        private void bt_xoa_Click(object sender, EventArgs e)
        {
            if (MessageBox.Show("Bạn chắc chắn muốn xóa?", "Xác nhận",
                MessageBoxButtons.YesNo) != DialogResult.Yes) return;
            string sql = "DELETE FROM Khu WHERE MaKhu = '" + txt_makhu.Text + "'";
            k.XoaKhu(sql);
            dgv_bangkhu.DataSource = k.getAllKhu();
            MessageBox.Show("Xóa thành công!");
        }

        private void dgv_bangkhu_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {

        }

        private void dgv_bangkhu_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex < 0 || dgv_bangkhu.Rows[e.RowIndex].IsNewRow) return;
            //if (e.RowIndex < 0) return;

            DataRowView row = dgv_bangkhu.Rows[e.RowIndex].DataBoundItem as DataRowView;

            if (row == null) return;
            txt_makhu.Text = row["MaKhu"].ToString();
            txt_tenkhu.Text = row["TenKhu"].ToString();
            
        }

        private void bt_huy_Click(object sender, EventArgs e)
        {
            txt_makhu.Clear();
            txt_tenkhu.Clear();
            txt_makhu.Focus();

        }
    }
}
