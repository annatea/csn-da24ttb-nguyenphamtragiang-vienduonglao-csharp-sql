using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using System.Data.SqlClient;

namespace QLVDL
{
    public partial class frm_nct : UserControl
    {
        
        public frm_nct()
        {
            InitializeComponent();
            
        }
        NguoiCaoTuoi nct = new NguoiCaoTuoi();
        thaotaccsdl db = new thaotaccsdl();

        private void bt_them_Click(object sender, EventArgs e)
        {
            //ngày sinh cần định dạng yyyy-MM-dd để phù hợp với kiểu dữ liệu ngày tháng trong SQL Server (kiểm tra lại )
            DateTime ngaySinh;
            if (!DateTime.TryParseExact(txt_ngaysinh.Text.Trim(),
                    new[] { "d/M/yyyy", "yyyy-MM-dd" },
                    System.Globalization.CultureInfo.InvariantCulture,
                    System.Globalization.DateTimeStyles.None, out ngaySinh))
            {
                MessageBox.Show("Ngày sinh nhập theo dạng ngày/tháng/năm, ví dụ 24/09/1936");
                txt_ngaysinh.Focus();
                return;
            }
            string sql = "INSERT INTO NguoiCaoTuoi (MaNCT, HoTenNCT, NgaySinh, GioiTinh, DiaChiNha, BenhLy, TinhTrangSK) " +
                "VALUES ('" + txt_manct.Text + "', N'" + txt_hotennct.Text + "', '" + ngaySinh.ToString("yyyy-MM-dd") +
                "', N'" + cb_gioitinhnct.Text + "', N'" + txt_diachinha.Text +
                "', N'" + txt_benhly.Text + "', N'" + cb_tinhtrangsk.Text + "')";
            
            // Thực hiện thêm dữ liệu vào cơ sở dữ liệu
            nct.ThemNCT(sql);
            dgv_bangnct.DataSource = nct.getAllNCT();
            MessageBox.Show("Thêm thành công!");
        }
        private bool daNapDuLieu = false;

        public void NapDuLieu()
        {
            if (this.DesignMode || LicenseManager.UsageMode == LicenseUsageMode.Designtime)
                return;
            try
            {
                db.kiemTraKetNoi();

                dgv_bangnct.DataSource = nct.getAllNCT();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Lỗi: " + ex.Message);
            }
            daNapDuLieu = true;
        }
        private void frm_nct_Load(object sender, EventArgs e)
        {
            
        }

        private void dgv_bangnct_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex < 0 || dgv_bangnct.Rows[e.RowIndex].IsNewRow) return;
            int rowIndex = e.RowIndex;
           this.txt_manct.Text = dgv_bangnct.Rows[rowIndex].Cells[0].Value.ToString();
            this.txt_hotennct.Text = dgv_bangnct.Rows[rowIndex].Cells[1].Value.ToString();
            this.txt_ngaysinh.Text = dgv_bangnct.Rows[rowIndex].Cells[2].Value.ToString();
            this.cb_gioitinhnct.Text = dgv_bangnct.Rows[rowIndex].Cells[3].Value.ToString();
            this.txt_diachinha.Text = dgv_bangnct.Rows[rowIndex].Cells[4].Value.ToString();
            this.txt_benhly.Text = dgv_bangnct.Rows[rowIndex].Cells[5].Value.ToString();
            this.cb_tinhtrangsk.Text = dgv_bangnct.Rows[rowIndex].Cells[6].Value.ToString();

        }

        private void bt_sua_Click(object sender, EventArgs e)
        {
            DateTime ngaySinh;
            if (!DateTime.TryParseExact(txt_ngaysinh.Text.Trim(),
                    new[] { "d/M/yyyy", "yyyy-MM-dd" },
                    System.Globalization.CultureInfo.InvariantCulture,
                    System.Globalization.DateTimeStyles.None, out ngaySinh))
            {
                MessageBox.Show("Ngày sinh nhập theo dạng ngày/tháng/năm, ví dụ 24/09/1936");
                txt_ngaysinh.Focus();
                return;
            }
            string sql = "UPDATE NguoiCaoTuoi SET HoTenNCT = '" + txt_hotennct.Text + 
                "', NgaySinh = '" + ngaySinh.ToString("yyyy-MM-dd") + 
                "', GioiTinh = '" + cb_gioitinhnct.Text +
                "', DiaChiNha = '" + txt_diachinha.Text + 
                "', BenhLy = '" + txt_benhly.Text +
                "', TinhTrangSK = '" + cb_tinhtrangsk.Text + 
                "' WHERE MaNCT = '" + txt_manct.Text + "'";
            nct.SuaNCT(sql);
            dgv_bangnct.DataSource = nct.getAllNCT();
            MessageBox.Show("Sửa thành công!"); 
        }

        private void bt_xoa_Click(object sender, EventArgs e)
        {
            if (MessageBox.Show("Bạn chắc chắn muốn xóa?", "Xác nhận",
                MessageBoxButtons.YesNo) != DialogResult.Yes) return;
            string sql = "DELETE FROM NguoiCaoTuoi WHERE MaNCT = '" + txt_manct.Text + "'";
            nct.XoaNCT(sql);
            dgv_bangnct.DataSource = nct.getAllNCT();
            MessageBox.Show("Xóa thành công!");
        }

        
        private void bt_huy_Click(object sender, EventArgs e)
        {
            txt_manct.Clear();
            txt_hotennct.Clear();
            txt_ngaysinh.Clear();
            cb_gioitinhnct.SelectedIndex = -1;
            txt_diachinha.Clear();
            txt_benhly.Clear();
            cb_tinhtrangsk.SelectedIndex = -1;

            txt_manct.Focus();// dua con tro ve txt_manct
        }

        private void bt_chen_Click(object sender, EventArgs e)
        {
        }

        private void label6_Click(object sender, EventArgs e)
        {

        }

        private void dgv_bangnct_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex < 0) return;
            var row = dgv_bangnct.Rows[e.RowIndex].DataBoundItem as DataRowView;
            if (row == null) return;
            txt_manct.Text = row["MaNCT"].ToString();
            txt_hotennct.Text = row["HoTenNCT"].ToString();
            txt_ngaysinh.Text = row["NgaySinh"] is DateTime d ? d.ToString("yyyy-MM-dd") : "";
            cb_gioitinhnct.Text = row["GioiTinh"].ToString();
            txt_diachinha.Text = row["DiaChiNha"].ToString();
            txt_benhly.Text = row["BenhLy"].ToString();
            cb_tinhtrangsk.Text = row["TinhTrangSK"].ToString();
        }

        private void txt_manct_TextChanged(object sender, EventArgs e)
        {

        }
    }
}
