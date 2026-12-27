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
    public partial class frm_chedoannhom : UserControl
    {
        public frm_chedoannhom()
        {
            InitializeComponent();
        }
        thaotaccsdl db = new thaotaccsdl();
        chedoannhom cdan = new chedoannhom();
        private void panel6_Paint(object sender, PaintEventArgs e)
        {

        }

        private void dgv_bangluutru_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {

        }

        private void dgv_CD_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex < 0 || dgv_CD.Rows[e.RowIndex].IsNewRow) return;
            DataRowView row = dgv_CD.Rows[e.RowIndex].DataBoundItem as DataRowView;
            if (row == null) return;

            txt_maCD.Text = row["MaCD"].ToString();
            txt_tenCD.Text = row["TenCD"].ToString();
            txt_motaCD.Text = row["MoTaCD"].ToString();
            cb_yeucauDD.Text = row["YeuCauDD"].ToString();
            cb_trangthaiCD.Text = row["TrangThaiCD"].ToString();
        }

        
        

        private void bt_them_Click(object sender, EventArgs e)
        {
            string maCD = txt_maCD.Text.Trim().Replace("'", "''");
            string tenCD = txt_tenCD.Text.Trim().Replace("'", "''");
            string moTaCD = txt_motaCD.Text.Trim().Replace("'", "''");
            string yeuCauDD = cb_yeucauDD.Text.Trim().Replace("'", "''");
            string trangThaiCD = cb_trangthaiCD.Text.Trim().Replace("'", "''");

            if (maCD == "" || tenCD == "" || moTaCD == "" || yeuCauDD == "" || trangThaiCD == "")
            {
                MessageBox.Show("Vui lòng nhập đầy đủ!");
                return;
            }

            DataTable dtMa = db.execute($"SELECT MaCD FROM CheDoAnNhom WHERE MaCD = '{maCD}'");
            if (dtMa.Rows.Count > 0)
            {
                MessageBox.Show("Mã chế độ ăn đã tồn tại!");
                txt_maCD.Focus();
                txt_maCD.SelectAll();
                return;
            }

            DataTable dtTen = db.execute($"SELECT MaCD FROM CheDoAnNhom WHERE TenCD = N'{tenCD}'");
            if (dtTen.Rows.Count > 0)
            {
                MessageBox.Show("Tên chế độ ăn đã tồn tại!");
                txt_tenCD.Focus();
                txt_tenCD.SelectAll();
                return;
            }

            string sql = $@"INSERT INTO CheDoAnNhom (MaCD, TenCD, MoTaCD, YeuCauDD, TrangThaiCD)
                            VALUES ('{maCD}', N'{tenCD}', N'{moTaCD}', N'{yeuCauDD}', N'{trangThaiCD}')";
            cdan.ThemCheDoAnNhom(sql);
            dgv_CD.DataSource = cdan.getAllCheDoAnNhom();
            MessageBox.Show("Đã thêm thành công!");
        }

        private void bt_sua_Click(object sender, EventArgs e)
        {
            string maCD = txt_maCD.Text.Trim().Replace("'", "''");
            string tenCD = txt_tenCD.Text.Trim().Replace("'", "''");
            string moTaCD = txt_motaCD.Text.Trim().Replace("'", "''");
            string yeuCauDD = cb_yeucauDD.Text.Trim().Replace("'", "''");
            string trangThaiCD = cb_trangthaiCD.Text.Trim().Replace("'", "''");

            if (maCD == "" || tenCD == "" || moTaCD == "" || yeuCauDD == "" || trangThaiCD == "")
            {
                MessageBox.Show("Vui lòng nhập đầy đủ!");
                return;
            }

            DataTable dtTen = db.execute(
                $"SELECT MaCD FROM CheDoAnNhom WHERE TenCD = N'{tenCD}' AND MaCD <> '{maCD}'");
            if (dtTen.Rows.Count > 0)
            {
                MessageBox.Show("Tên chế độ ăn đã tồn tại!");
                txt_tenCD.Focus();
                txt_tenCD.SelectAll();
                return;
            }

            string sql = $@"UPDATE CheDoAnNhom
                            SET TenCD = N'{tenCD}',
                                MoTaCD = N'{moTaCD}',
                                YeuCauDD = N'{yeuCauDD}',
                                TrangThaiCD = N'{trangThaiCD}'
                            WHERE MaCD = '{maCD}'";
            cdan.SuaCheDoAnNhom(sql);
            dgv_CD.DataSource = cdan.getAllCheDoAnNhom();
            MessageBox.Show("Sửa thành công!");
        }

        private void bt_xoa_Click(object sender, EventArgs e)
        {
            if (MessageBox.Show("Bạn chắc chắn muốn xóa?", "Xác nhận",
                MessageBoxButtons.YesNo) != DialogResult.Yes) return;

            string sql = "DELETE FROM CheDoAnNhom WHERE MaCD = '" + txt_maCD.Text.Trim().Replace("'", "''") + "'";
            cdan.XoaCheDoAnNhom(sql);
            dgv_CD.DataSource = cdan.getAllCheDoAnNhom();
            MessageBox.Show("Xóa thành công!");
        }

        private void bt_huy_Click(object sender, EventArgs e)
        {
            txt_maCD.Clear();
            txt_tenCD.Clear();
            txt_motaCD.Clear();
            cb_yeucauDD.SelectedIndex = -1;
            cb_trangthaiCD.SelectedIndex = -1;
            dgv_CD.DataSource = cdan.getAllCheDoAnNhom();
        }

        private void frm_chedoannhom_Load(object sender, EventArgs e)
        {
            if (this.DesignMode || LicenseManager.UsageMode == LicenseUsageMode.Designtime)
                return;
            dgv_CD.DataSource = cdan.getAllCheDoAnNhom();
        }
    }
}
