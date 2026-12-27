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
    public partial class frm_nhomNL : UserControl
    {
        public frm_nhomNL()
        {
            InitializeComponent();
        }
        thaotaccsdl db = new thaotaccsdl();
        nhomnl nnl = new nhomnl();
        private void bt_them_Click(object sender, EventArgs e)
        {
            string maNNL = txt_maNNL.Text.Trim().Replace("'", "''");
            string tenNNL = txt_tenNNL.Text.Trim().Replace("'", "''");
            if (txt_maNNL.Text == "" || txt_tenNNL.Text=="")
            {
                MessageBox.Show("Vui lòng nhập đầy đủ!");
                return;
            }
            DataTable dtMa = db.execute($"SELECT MaNNL FROM NhomNguyenLieu WHERE MaNNL = '{maNNL}'");
            if (dtMa.Rows.Count > 0)
            {
                MessageBox.Show("Mã nhóm nguyên liệu đã tồn tại!");
                txt_maNNL.Focus();
                txt_maNNL.SelectAll();
                return;
            }

            DataTable dtTen = db.execute($"SELECT MaNNL FROM NhomNguyenLieu WHERE TenNNL = N'{tenNNL}'");
            if (dtTen.Rows.Count > 0)
            {
                MessageBox.Show("Tên nhóm nguyên liệu đã tồn tại!");
                txt_tenNNL.Focus();
                txt_tenNNL.SelectAll();
                return;
            }
            string sql = "insert into NhomNguyenLieu (MaNNL,TenNNL) values('" + txt_maNNL.Text + "',N'" + txt_tenNNL.Text + "')";
            nnl.ThemNhomNL(sql);
            dgv_nhomnguyenlieu.DataSource = nnl.getAllNhomNL();
            MessageBox.Show("Đã thêm thành công!");
        }

        private void bt_sua_Click(object sender, EventArgs e)
        {
            string maNNL = txt_maNNL.Text.Trim().Replace("'", "''");
            string tenNNL = txt_tenNNL.Text.Trim().Replace("'", "''");

            if (maNNL == "" || tenNNL == "")
            {
                MessageBox.Show("Vui lòng nhập đầy đủ!");
                return;
            }
            DataTable dtTen = db.execute(
                $"SELECT MaNNL FROM NhomNguyenLieu WHERE TenNNL = N'{tenNNL}' AND MaNNL <> '{maNNL}'");
            if (dtTen.Rows.Count > 0)
            {
                MessageBox.Show("Tên nhóm nguyên liệu đã tồn tại!");
                txt_tenNNL.Focus();
                txt_tenNNL.SelectAll();
                return;
            }
            string sql = $"UPDATE NhomNguyenLieu SET TenNNL = N'{tenNNL}' WHERE MaNNL = '{maNNL}'";
            nnl.SuaNhomNL(sql);
            dgv_nhomnguyenlieu.DataSource = nnl.getAllNhomNL();
            MessageBox.Show("Sửa thành công!");
        }

        private void bt_huy_Click(object sender, EventArgs e)
        {
            txt_maNNL.Clear();
            txt_tenNNL.Clear();
            dgv_nhomnguyenlieu.DataSource = nnl.getAllNhomNL();
        }

        private void bt_xoa_Click(object sender, EventArgs e)
        {
            if (MessageBox.Show("Bạn chắc chắn muốn xóa?", "Xác nhận",
                MessageBoxButtons.YesNo) != DialogResult.Yes) return;
            string sql = "DELETE FROM NhomNguyenLieu WHERE MaNNL = '" + txt_maNNL.Text + "'";
            nnl.XoaNhomNL(sql);
            dgv_nhomnguyenlieu.DataSource = nnl.getAllNhomNL();
            MessageBox.Show("Xóa thành công!");
        }

        private void dgv_nhomnguyenlieu_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex < 0 || dgv_nhomnguyenlieu.Rows[e.RowIndex].IsNewRow) return;
            DataRowView row = dgv_nhomnguyenlieu.Rows[e.RowIndex].DataBoundItem as DataRowView;
            if (row == null) return;
            txt_maNNL.Text = row["MaNNL"].ToString();
            txt_tenNNL.Text = row["TenNNL"].ToString();
            
        }

        public void TaiDuLieu()
        {
            dgv_nhomnguyenlieu.DataSource = nnl.getAllNhomNL();
        }
        private void frm_nhomNL_Load(object sender, EventArgs e)
        {
            

        }
    }
}
