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
    public partial class frm_NguoiThan : UserControl
    {
        public frm_NguoiThan()
        {
            InitializeComponent();
        }
        NguoiThan nt = new NguoiThan();
        thaotaccsdl db = new thaotaccsdl();
        private void label4_Click(object sender, EventArgs e)
        {

        }

        private void label6_Click(object sender, EventArgs e)
        {

        }

        private void dgv_bangnt_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex < 0 || dgv_bangnt.Rows[e.RowIndex].IsNewRow) return;
            int rowIndex = e.RowIndex;
            this.txt_mant.Text = dgv_bangnt.Rows[rowIndex].Cells[0].Value.ToString();
            this.txt_hotennt.Text = dgv_bangnt.Rows[rowIndex].Cells[1].Value.ToString();
            this.txt_sdt.Text = dgv_bangnt.Rows[rowIndex].Cells[2].Value.ToString();
            this.cb_phuongxa.Text = dgv_bangnt.Rows[rowIndex].Cells[3].Value.ToString();
            this.cb_tinhthanh.Text = dgv_bangnt.Rows[rowIndex].Cells[4].Value.ToString();
        }

        private void bt_them_Click(object sender, EventArgs e)
        {
            string sql = "INSERT INTO NguoiThan (MaNT, HoTenNT, SDT, PhuongXa, TinhThanh) " +
                "VALUES ('" + txt_mant.Text + "', N'" + txt_hotennt.Text + "', '" + txt_sdt.Text +
                "', N'" + cb_phuongxa.Text + "', N'" + cb_tinhthanh.Text + "')";
            nt.ThemNguoiThan(sql);
            dgv_bangnt.DataSource = nt.getAllNguoiThan();
            MessageBox.Show("Thêm thành công!");
        }

        private void panel2_Paint(object sender, PaintEventArgs e)
        {

        }
        private bool daNapDuLieu = false;

        public void NapDuLieu()
        {
            if (daNapDuLieu) return;

            try
            {
                db.kiemTraKetNoi();

                dgv_bangnt.DataSource = nt.getAllNguoiThan();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Lỗi: " + ex.Message);
            }

            daNapDuLieu = true;
        }
        private void frm_NguoiThan_Load(object sender, EventArgs e)
        {
            
        }

        private void dgv_bangnt_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex < 0) return;
            var row = dgv_bangnt.Rows[e.RowIndex].DataBoundItem as DataRowView;
            if (row == null) return;
            txt_mant.Text = row["MaNT"].ToString();
            txt_hotennt.Text = row["HoTenNT"].ToString();
            txt_sdt.Text = row["SDT"].ToString();
            cb_phuongxa.Text = row["PhuongXa"].ToString();
            cb_tinhthanh.Text = row["TinhThanh"].ToString();
            
        }

        private void bt_sua_Click(object sender, EventArgs e)
        {
            string sql = "UPDATE NguoiThan SET HoTenNT = N'" + txt_hotennt.Text + "', SDT = '" + txt_sdt.Text +
                "', PhuongXa = N'" + cb_phuongxa.Text + "', TinhThanh = N'" + cb_tinhthanh.Text +
                "' WHERE MaNT = '" + txt_mant.Text + "'";
            nt.SuaNguoiThan(sql);
            dgv_bangnt.DataSource = nt.getAllNguoiThan();
            MessageBox.Show("Sửa thành công!");
        }

        private void bt_xoa_Click(object sender, EventArgs e)
        {
            if (MessageBox.Show("Bạn có chắc chắn muốn xóa người thân này không?", "Xác nhận xóa", MessageBoxButtons.YesNo) == DialogResult.Yes)
            {
                string sql = "DELETE FROM NguoiThan WHERE MaNT = '" + txt_mant.Text + "'";
                nt.XoaNguoiThan(sql);
                dgv_bangnt.DataSource = nt.getAllNguoiThan();
                MessageBox.Show("Xóa thành công!");
            }
        }

        private void bt_huy_Click(object sender, EventArgs e)
        {
            txt_mant.Clear();
            txt_hotennt.Clear();
            txt_sdt.Clear();
            cb_phuongxa.SelectedIndex = -1;
            cb_tinhthanh.SelectedIndex = -1;
            txt_mant.Focus();
        }
    }
}