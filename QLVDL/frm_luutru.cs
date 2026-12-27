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
    public partial class frm_luutru : UserControl
    {
        public frm_luutru()
        {
            InitializeComponent();
        }
        thaotaccsdl db= new thaotaccsdl();
        luutru lt= new luutru();
        NguoiCaoTuoi nct = new NguoiCaoTuoi();
        phong p = new phong();

        private void panel2_Paint(object sender, PaintEventArgs e)
        {

        }

        private void dgv_bangphong_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {

        }

        private void bt_them_Click(object sender, EventArgs e)
        {
            string MaLuuTru = txt_maluutru.Text.Trim();
            string MaNCT = cb_manct.SelectedValue?.ToString() ?? "";
            string MaPhong = cb_maphong.SelectedValue?.ToString() ?? "";
            // 1. Kiểm tra dữ liệu đầu vào trước tiên
            if (MaLuuTru == "" || MaNCT == "" || MaPhong == "")
            {
                MessageBox.Show("Vui lòng nhập đầy đủ thông tin!");
                return;
            }
            if (dt_batdauluutru.Value.Date > dt_ketthucluutru.Value.Date)
            {
                MessageBox.Show("Ngày kết thúc phải lớn hơn hoặc bằng ngày bắt đầu!");
                return;
            }
            string BatDau = dt_batdauluutru.Value.ToString("yyyy-MM-dd");
            string KT = dt_ketthucluutru.Value.ToString("yyyy-MM-dd");
            // 2. Kiểm tra phòng tồn tại và lấy tổng số giường
            string sqlGiuong = $"SELECT TongSoGiuong FROM Phong WHERE MaPhong = '{MaPhong}'";
            DataTable dtGiuong = db.execute(sqlGiuong);
            if (dtGiuong.Rows.Count == 0)
            {
                MessageBox.Show("Không tìm thấy thông tin phòng!");
                return;
            }
            int tongGiuong = Convert.ToInt32(dtGiuong.Rows[0]["TongSoGiuong"]);

            // 3. Kiểm tra trùng lịch người cao tuổi
            string sqlTrungNCT = $@"SELECT COUNT(*) FROM LuuTru
            WHERE MaNCT = '{MaNCT}'
            AND BatDau <= '{KT}'
            AND KT >= '{BatDau}'";
            int soLanTrung = Convert.ToInt32(db.execute(sqlTrungNCT).Rows[0][0]);
            if (soLanTrung > 0)
            {
                MessageBox.Show("Người cao tuổi này đã có lịch lưu trú trùng khoảng thời gian này!");
                return;
            }

            // 4. Kiểm tra phòng còn giường trống
            string sqlDem = $@"SELECT COUNT(*) FROM LuuTru
            WHERE MaPhong = '{MaPhong}'
            AND BatDau <= '{KT}'
            AND KT >= '{BatDau}'";
            int soNguoi = Convert.ToInt32(db.execute(sqlDem).Rows[0][0]);
            if (soNguoi >= tongGiuong)
            {
                MessageBox.Show("Phòng đã hết giường trong khoảng thời gian này!");
                return;
            }

            // 5. Hợp lệ hết mới thêm vào CSDL
            string sql = $"INSERT INTO LuuTru (MaLuuTru, MaNCT, MaPhong, BatDau, KT) " +
                         $"VALUES ('{MaLuuTru}', '{MaNCT}', '{MaPhong}', '{BatDau}', '{KT}')";
            lt.ThemLuuTru(sql);
            dgv_bangluutru.DataSource = lt.getAllLuuTru();
            MessageBox.Show("Thêm thành công!");
            txt_maluutru.Text = lt.TaoMaLuuTru();
        }

        private void dgv_bangluutru_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex < 0) return;

            DataRowView row = dgv_bangluutru.Rows[e.RowIndex].DataBoundItem as DataRowView;
            if (row == null) return;

            dangTaiForm = true;
            try
            {
                txt_maluutru.Text = row["MaLuuTru"].ToString();
                txt_sophong.Text = row["SoPhong"].ToString();
                txt_tennct.Text = row["HoTenNCT"].ToString();
                cb_manct.SelectedValue = row["MaNCT"].ToString();
                cb_maphong.SelectedValue = row["MaPhong"].ToString();
                dt_batdauluutru.Value = Convert.ToDateTime(row["BatDau"]);
                dt_ketthucluutru.Value = Convert.ToDateTime(row["KT"]);
            }
            finally
            {
                dangTaiForm = false;
            }
        }

        private void bt_sua_Click(object sender, EventArgs e)
        {

            string MaLuuTru = txt_maluutru.Text.Trim();
            string MaNCT = cb_manct.SelectedValue?.ToString() ?? "";
            string MaPhong = cb_maphong.SelectedValue?.ToString() ?? "";

            // 1. Kiểm tra dữ liệu đầu vào
            if (MaLuuTru == "" || MaNCT == "" || MaPhong == "")
            {
                MessageBox.Show("Vui lòng chọn đầy đủ thông tin!");
                return;
            }

            if (dt_batdauluutru.Value.Date > dt_ketthucluutru.Value.Date)
            {
                MessageBox.Show("Ngày kết thúc phải lớn hơn hoặc bằng ngày bắt đầu!");
                return;
            }

            // 2. Đảm bảo mã lưu trú đang sửa có thật trong CSDL
            string sqlTonTai = $"SELECT COUNT(*) FROM LuuTru WHERE MaLuuTru = '{MaLuuTru}'";
            if (Convert.ToInt32(db.execute(sqlTonTai).Rows[0][0]) == 0)
            {
                MessageBox.Show("Vui lòng chọn một dòng lưu trú có sẵn trên bảng để sửa!");
                return;
            }

            string BatDau = dt_batdauluutru.Value.ToString("yyyy-MM-dd");
            string KT = dt_ketthucluutru.Value.ToString("yyyy-MM-dd");

            // 3. Kiểm tra phòng tồn tại
            string sqlGiuong = $"SELECT TongSoGiuong FROM Phong WHERE MaPhong = '{MaPhong}'";
            DataTable dtGiuong = db.execute(sqlGiuong);
            if (dtGiuong.Rows.Count == 0)
            {
                MessageBox.Show("Không tìm thấy thông tin phòng!");
                return;
            }
            int tongGiuong = Convert.ToInt32(dtGiuong.Rows[0]["TongSoGiuong"]);

            // 4. Kiểm tra trùng lịch người cao tuổi (loại trừ chính dòng đang sửa)
            string sqlTrungNCT = $@"SELECT COUNT(*) FROM LuuTru
            WHERE MaNCT = '{MaNCT}'
            AND MaLuuTru <> '{MaLuuTru}'
            AND BatDau <= '{KT}'
            AND KT >= '{BatDau}'";
            int soLanTrung = Convert.ToInt32(db.execute(sqlTrungNCT).Rows[0][0]);
            if (soLanTrung > 0)
            {
                MessageBox.Show("Người cao tuổi này đã có lịch lưu trú trùng khoảng thời gian này!");
                return;
            }

            // 5. Kiểm tra phòng còn giường trống (loại trừ chính dòng đang sửa)
            string sqlDem = $@"SELECT COUNT(*) FROM LuuTru
            WHERE MaPhong = '{MaPhong}'
            AND MaLuuTru <> '{MaLuuTru}'
            AND BatDau <= '{KT}'
            AND KT >= '{BatDau}'";
            int soNguoi = Convert.ToInt32(db.execute(sqlDem).Rows[0][0]);
            if (soNguoi >= tongGiuong)
            {
                MessageBox.Show("Phòng đã hết giường trong khoảng thời gian này!");
                return;
            }

            // 6. Hợp lệ hết mới cập nhật CSDL
            string sql = "UPDATE LuuTru SET " +
                "MaNCT = '" + MaNCT + "', " +
                "MaPhong = '" + MaPhong + "', " +
                "BatDau = '" + BatDau + "', " +
                "KT = '" + KT + "' " +
                "WHERE MaLuuTru = '" + MaLuuTru + "'";

            lt.SuaLuuTru(sql);
            dgv_bangluutru.DataSource = lt.getAllLuuTru();
            MessageBox.Show("Sửa thành công!");
        }

        private void bt_xoa_Click(object sender, EventArgs e)
        {
            if (MessageBox.Show("Bạn chắc chắn muốn xóa?", "Xác nhận",
                MessageBoxButtons.YesNo) != DialogResult.Yes) return;
            string sql = "delete from LuuTru where MaLuuTru = '" + txt_maluutru.Text + "'";
            lt.XoaLuuTru(sql);
            dgv_bangluutru.DataSource = lt.getAllLuuTru();
            MessageBox.Show("Xoá thành công!");
        }

        private void bt_huy_Click(object sender, EventArgs e)
        {
            dangTaiForm = true;
            try
            {
                txt_maluutru.Text = lt.TaoMaLuuTru();
                txt_sophong.Clear();
                txt_tennct.Clear();
                cb_manct.SelectedIndex = -1;
                cb_maphong.SelectedIndex = -1;
                dt_batdauluutru.Value = DateTime.Today;
                dt_ketthucluutru.Value = DateTime.Today;

                if (cb_loctheo.Items.Count > 0) cb_loctheo.SelectedIndex = 0;
                if (cb_kieuloc.Items.Count > 0) cb_kieuloc.SelectedIndex = 0;
               
            }
            finally
            {
                dangTaiForm = false;
            }

            dgv_bangluutru.DataSource = lt.getAllLuuTru();

        }

        private void bt_tracuu_Click(object sender, EventArgs e)
        {
            string maNCT = cb_manct.SelectedValue?.ToString() ?? "";
            string maPhong = cb_maphong.SelectedValue?.ToString() ?? "";
            string loctheo = cb_loctheo.Text;
            string kieuloc = cb_kieuloc.Text;
            

            

            DataTable dt = lt.LocLuuTru(loctheo, maNCT, maPhong, kieuloc);
            dgv_bangluutru.DataSource = dt;

            if (dt.Rows.Count == 0)
            {
                MessageBox.Show("Không tìm thấy lịch lưu trú phù hợp!");
            }
        }

        private bool daNapDuLieu = false;
        public void NapDuLieu()
        {
            if (daNapDuLieu) return;

            dangTaiForm = true;

            try
            {
                // Nạp bảng lưu trú
                dgv_bangluutru.DataSource = lt.getAllLuuTru();

                // Nạp ComboBox
                nct.HienThiNCT(cb_manct);
                p.HienThiPhong(cb_maphong);

                // Tạo mã lưu trú
                txt_maluutru.Text = lt.TaoMaLuuTru();
                txt_maluutru.ReadOnly = true;

                // Nạp tiêu chí lọc
                cb_loctheo.Items.Clear();
                cb_loctheo.Items.AddRange(new object[]
                {
            "Tất cả", "Mã NCT", "Mã Phòng"
                });
                cb_loctheo.DropDownStyle = ComboBoxStyle.DropDownList;
                cb_loctheo.SelectedIndex = 0;

                cb_kieuloc.Items.Clear();
                cb_kieuloc.Items.AddRange(new object[]
                {
            "Mặc định",
            "Tăng dần",
            "Giảm dần",
            "Từ A đến Z",
            "Từ Z đến A"
                });
                cb_kieuloc.DropDownStyle = ComboBoxStyle.DropDownList;
                cb_kieuloc.SelectedIndex = 0;


                daNapDuLieu = true;
            }
            finally
            {
                dangTaiForm = false;
            }
        }

        private void frm_luutru_Load(object sender, EventArgs e)
        {
           
        }
            //tu dong theo loc
            private bool dangTaiForm = false;

        private void ThucHienLoc()
        {
            if (dangTaiForm) return;

            string loctheo = cb_loctheo.Text;
            string maNCT = cb_manct.SelectedValue?.ToString() ?? "";
            string maPhong = cb_maphong.SelectedValue?.ToString() ?? "";
            string kieuloc = cb_kieuloc.Text;
            dgv_bangluutru.DataSource = lt.LocLuuTru(loctheo, maNCT, maPhong, kieuloc);
        }




        
        public void HienThiNCT()
        {
            DataRowView row = cb_manct.SelectedItem as DataRowView;
            if (row != null)
            {
                txt_tennct.Text = row["HoTenNCT"].ToString();

            }
            else
            {
                txt_tennct.Clear();
            }
        }
        public void HienThiPhong()
        {
            DataRowView row = cb_maphong.SelectedItem as DataRowView;
            if (row != null)
            {
                txt_sophong.Text = row["SoPhong"].ToString();

            }
            else
            {
                txt_sophong.Clear();
            }
        }

        private void cb_manct_SelectedIndexChanged(object sender, EventArgs e)
        {
            HienThiNCT();
            if (cb_loctheo.Text == "Mã NCT") ThucHienLoc();

        }

        private void cb_maphong_SelectedIndexChanged(object sender, EventArgs e)
        {
            HienThiPhong();
            if (cb_loctheo.Text == "Mã Phòng") ThucHienLoc();
        }

        private void cb_locthongtin_SelectedIndexChanged(object sender, EventArgs e)
        {
            ThucHienLoc();
        }

        private void cb_kieuloc_SelectedIndexChanged(object sender, EventArgs e)
        {
            ThucHienLoc();
        }

        private void dt_batdauluutru_ValueChanged(object sender, EventArgs e)
        {
            ThucHienLoc();
        }

        private void num_den_ValueChanged(object sender, EventArgs e)
        {
            ThucHienLoc();
        }
    }
}
