using QLVDL.classforfrm;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Globalization;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace QLVDL
{
    public partial class frm_thanhtoan : UserControl
    {
        public frm_thanhtoan()
        {
            InitializeComponent();
        }
        thaotaccsdl db = new thaotaccsdl();
        thanhtoan tt = new thanhtoan();
        class_dotthuphi dotthu = new class_dotthuphi();
        
        NguoiCaoTuoi nct = new NguoiCaoTuoi();

        private void bt_them_Click(object sender, EventArgs e)
        {
            string maTT = txt_mathanhtoan.Text.Trim();
            string maDotThu = cb_madotthu.SelectedValue?.ToString() ?? "";
            string maNCT = cb_manct.SelectedValue?.ToString() ?? "";
            string soTien = txt_sotiendadong.Text.Trim();
            string phuongThuc = cb_phuongthuctt.Text.Trim();
            string ghiChu = txt_ghichu.Text.Trim();
            

            if (maTT == "" || maDotThu == "" || maNCT == "" || soTien == ""||phuongThuc=="")
            {
                MessageBox.Show("Vui lòng nhập đầy đủ thông tin!");
                return;
            }

            if (!decimal.TryParse(soTien, out decimal tien) || tien < 0)
            {
                MessageBox.Show("Vui lòng nhập số tiền bằng số!");
                txt_sotiendadong.Focus();
                txt_sotiendadong.SelectAll();
                return;
            }
            string tienSql = tien.ToString(CultureInfo.InvariantCulture);
            string ngaySql = dt_ngaythanhtoan.Value.Date.ToString("yyyy-MM-dd");

            string sql = $@"INSERT INTO ThanhToan (MaTT, MaDotThu, MaNCT, NgayTT, SoTienDaDong, PhuongThucTT, GhiChu)
                            VALUES ('{maTT.Replace("'", "''")}',
                                    '{maDotThu.Replace("'", "''")}',
                                    '{maNCT.Replace("'", "''")}',
                                    '{ngaySql}',
                                    {tienSql},
                                    N'{phuongThuc.Replace("'", "''")}',
                                    N'{ghiChu.Replace("'", "''")}')";

            tt.ThemThanhToan(sql);
            dgv_thanhtoan.DataSource = tt.getAllThanhToan();
            MessageBox.Show("Thêm thành công!");
            txt_mathanhtoan.Text = tt.TaoMaTT();
        }

        private void bt_sua_Click(object sender, EventArgs e)
        {
            string maTT = txt_mathanhtoan.Text.Trim();
            string maDotThu = cb_madotthu.SelectedValue?.ToString() ?? "";
            string maNCT = cb_manct.SelectedValue?.ToString() ?? "";
            string soTien = txt_sotiendadong.Text.Trim();
            string phuongThuc = cb_phuongthuctt.Text.Trim();
            string ghiChu = txt_ghichu.Text.Trim();

            if (maTT == "" || maDotThu == "" || maNCT == "" || soTien == ""||phuongThuc=="")
            {
                MessageBox.Show("Vui lòng nhập đầy đủ thông tin!");
                return;
            }

            if (!decimal.TryParse(soTien, out decimal tien) || tien < 0)
            {
                MessageBox.Show("Vui lòng nhập số tiền bằng số!");
                txt_sotiendadong.Focus();
                txt_sotiendadong.SelectAll();
                return;
            }

            string tienSql = tien.ToString(CultureInfo.InvariantCulture);
            string ngaySql = dt_ngaythanhtoan.Value.Date.ToString("yyyy-MM-dd");

            string sql = $"UPDATE ThanhToan SET " +
                         $"MaDotThu = '{maDotThu.Replace("'", "''")}', " +
                         $"MaNCT = '{maNCT.Replace("'", "''")}', " +
                         $"NgayTT = '{ngaySql}', " +
                         $"SoTienDaDong = {tienSql}, " +
                         $"PhuongThucTT = N'{phuongThuc.Replace("'", "''")}', " +
                         $"GhiChu = N'{ghiChu.Replace("'", "''")}' " +
                         $"WHERE MaTT = '{maTT.Replace("'", "''")}'";

            tt.SuaThanhToan(sql);
            dgv_thanhtoan.DataSource = tt.getAllThanhToan();
            MessageBox.Show("Sửa thành công!");
        }

        private void bt_xoa_Click(object sender, EventArgs e)
        {
            if (MessageBox.Show("Bạn chắc chắn muốn xóa?", "Xác nhận",
                MessageBoxButtons.YesNo) != DialogResult.Yes) return;

            string sql = "delete from ThanhToan where MaTT = '" + txt_mathanhtoan.Text.Trim().Replace("'", "''") + "'";
            tt.XoaThanhToan(sql);
            dgv_thanhtoan.DataSource = tt.getAllThanhToan();
            MessageBox.Show("Xoá thành công!");
        }

        private void bt_huy_Click(object sender, EventArgs e)
        {
            txt_mathanhtoan.Text = tt.TaoMaTT();
            cb_manct.SelectedIndex = -1;
            txt_hotenNCT.Clear();
            cb_madotthu.SelectedIndex = -1;
            dt_ngaythanhtoan.Value = DateTime.Today;
            txt_sotiendadong.Clear();
            txt_ghichu.Clear();
            cb_phuongthuctt.SelectedIndex = 0;
            dgv_thanhtoan.DataSource = tt.getAllThanhToan();
        }

        private void bt_tracuu_Click(object sender, EventArgs e)
        {
            string tuKhoa = "";

            if (cb_manct.SelectedValue != null)
                tuKhoa = cb_manct.SelectedValue.ToString().Trim();
            else if (cb_madotthu.SelectedValue != null)
                tuKhoa = cb_madotthu.SelectedValue.ToString().Trim();
            else
                tuKhoa = txt_mathanhtoan.Text.Trim();

            tuKhoa = tuKhoa.Replace("'", "''");

            if (tuKhoa == "")
            {
                dgv_thanhtoan.DataSource = tt.getAllThanhToan();
                return;
            }

            dgv_thanhtoan.DataSource = tt.TraCuuThanhToan(tuKhoa);
        }

        private void dgv_thanhtoan_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex < 0) return;

            DataRowView row = dgv_thanhtoan.Rows[e.RowIndex].DataBoundItem as DataRowView;
            if (row == null) return;
            txt_mathanhtoan.Text = row["MaTT"].ToString();
            txt_hotenNCT.Text = row["HoTenNCT"].ToString();
            txt_sotiendadong.Text = row["SoTienDaDong"].ToString();
            txt_ghichu.Text = row["GhiChu"].ToString();
            cb_madotthu.SelectedValue = row["MaDotThu"];
            cb_manct.SelectedValue = row["MaNCT"];
            if (DateTime.TryParse(row["NgayTT"]?.ToString(), out DateTime ngayTT))
                dt_ngaythanhtoan.Value = ngayTT;
        }

        private void frm_thanhtoan_Load(object sender, EventArgs e)
        {
        }
        public void NapDuLieu()
        {
            dotthu.HienThiDotThu(cb_madotthu);
            nct.HienThiNCT(cb_manct);

            dgv_thanhtoan.DataSource = tt.getAllThanhToan();

            txt_mathanhtoan.Text = tt.TaoMaTT();
        }
        private void cb_manct_SelectedIndexChanged(object sender, EventArgs e)
        {
            DataRowView row = cb_manct.SelectedItem as DataRowView;
            if (row != null)
            {
                txt_hotenNCT.Text = row["HoTenNCT"].ToString();
            }
            else
            {
                txt_hotenNCT.Clear();
            }
        }
    }
}
