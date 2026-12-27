using System;
using System.Windows.Forms;

namespace QLVDL
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }

        private void label3_Click(object sender, EventArgs e)
        {

        }

        private void button1_Click(object sender, EventArgs e)
        {
            dotthuphi1.Visible = false;
            vien_dashboard1.Visible = true;
            frm_nct1.Visible = false;
            frm_NguoiThan1.Visible = false;
            frm_lienhent1.Visible = false;
            frm_khu1.Visible = false;
            frm_phong1.Visible = false;
            frm_luutru1.Visible = false;
            frm_khoanphi1.Visible = false;
            frm_thanhtoan1.Visible = false;
            frm_nhomNL1.Visible = false;
            frm_monanuong1.Visible = false;
            frm_chedoannhom1.Visible = false;
            frm_theodoichedo1.Visible = false;
            frm_chitietdiung1.Visible = false;
            frm_nguyenlieu1.Visible = false;
            frm_ncc1.Visible = false;
        }

        private void Form1_Load(object sender, EventArgs e)
        {

        }

        private void button3_Click(object sender, EventArgs e)
        {
            frm_lienhent1.NapDuLieu();
            dotthuphi1.Visible = false;
            vien_dashboard1.Visible = false;
            frm_nct1.Visible = false;
            frm_NguoiThan1.Visible = false;
            frm_lienhent1.Visible = true;
            frm_khu1.Visible = false;
            frm_phong1.Visible = false;
            frm_luutru1.Visible = false;
            frm_khoanphi1.Visible = false;
            frm_thanhtoan1.Visible = false;
            frm_nhomNL1.Visible = false;
            frm_monanuong1.Visible = false;
            frm_chedoannhom1.Visible = false;
            frm_theodoichedo1.Visible = false;
            frm_chitietdiung1.Visible = false;
            frm_nguyenlieu1.Visible = false;
            frm_ncc1.Visible = false;
        }

        private void button14_Click(object sender, EventArgs e)
        {
            frm_nhomNL1.TaiDuLieu();
            dotthuphi1.Visible = false;
            vien_dashboard1.Visible = false;
            frm_nct1.Visible = false;
            frm_NguoiThan1.Visible = false;
            frm_lienhent1.Visible = false;
            frm_khu1.Visible = false;
            frm_phong1.Visible = false;
            frm_luutru1.Visible = false;
            frm_khoanphi1.Visible = false;
            frm_thanhtoan1.Visible = false;
            frm_nhomNL1.Visible = true;
            frm_monanuong1.Visible = false;
            frm_chedoannhom1.Visible = false;
            frm_theodoichedo1.Visible = false;
            frm_chitietdiung1.Visible = false;
            frm_nguyenlieu1.Visible = false;
            frm_ncc1.Visible = false;
        }

        private void bt_nct_Click(object sender, EventArgs e)
        {
            frm_nct1.NapDuLieu();
            dotthuphi1.Visible = false;
            vien_dashboard1.Visible = false;
            frm_nct1.Visible = true;
            frm_NguoiThan1.Visible = false;
            frm_lienhent1.Visible = false;
            frm_khu1.Visible = false;
            frm_phong1.Visible = false;
            frm_luutru1.Visible = false;
            frm_khoanphi1.Visible = false;
            frm_thanhtoan1.Visible = false;
            frm_nhomNL1.Visible = false;
            frm_monanuong1.Visible = false;
            frm_chedoannhom1.Visible = false;
            frm_theodoichedo1.Visible = false;
            frm_chitietdiung1.Visible = false;
            frm_nguyenlieu1.Visible = false;
            frm_ncc1.Visible = false;
        }

        private void bt_nt_Click(object sender, EventArgs e)
        {
            frm_NguoiThan1.NapDuLieu();
            dotthuphi1.Visible = false;
            vien_dashboard1.Visible = false;
            frm_nct1.Visible = false;
            frm_NguoiThan1.Visible = true;
            frm_lienhent1.Visible = false;
            frm_khu1.Visible = false;
            frm_phong1.Visible = false;
            frm_luutru1.Visible = false;
            frm_khoanphi1.Visible = false;
            frm_thanhtoan1.Visible = false;
            frm_nhomNL1.Visible = false;
            frm_monanuong1.Visible = false;
            frm_chedoannhom1.Visible = false;
            frm_theodoichedo1.Visible = false;
            frm_chitietdiung1.Visible = false;
            frm_nguyenlieu1.Visible = false;
            frm_ncc1.Visible = false;
        }

        private void bt_luutru_Click(object sender, EventArgs e)
        {
            frm_luutru1.NapDuLieu();
            dotthuphi1.Visible = false;
            vien_dashboard1.Visible = false;
            frm_nct1.Visible = false;
            frm_NguoiThan1.Visible = false;
            frm_lienhent1.Visible = false;
            frm_khu1.Visible = false;
            frm_phong1.Visible = false;
            frm_luutru1.Visible = true;
            frm_khoanphi1.Visible = false;
            frm_thanhtoan1.Visible = false;
            frm_nhomNL1.Visible = false;
            frm_monanuong1.Visible = false;
            frm_chedoannhom1.Visible = false;
            frm_theodoichedo1.Visible = false;
            frm_chitietdiung1.Visible = false;
            frm_nguyenlieu1.Visible = false;
            frm_ncc1.Visible = false;
        }

        private void bt_phong_Click(object sender, EventArgs e)
        {
            frm_phong1.NapDuLieu();
            dotthuphi1.Visible = false;
            vien_dashboard1.Visible = false;
            frm_nct1.Visible = false;
            frm_NguoiThan1.Visible = false;
            frm_lienhent1.Visible = false;
            frm_khu1.Visible = false;
            frm_phong1.Visible = true;
            frm_luutru1.Visible = false;
            frm_khoanphi1.Visible = false;
            frm_thanhtoan1.Visible = false;
            frm_nhomNL1.Visible = false;
            frm_monanuong1.Visible = false;
            frm_chedoannhom1.Visible = false;
            frm_theodoichedo1.Visible = false;
            frm_chitietdiung1.Visible = false;
            frm_nguyenlieu1.Visible = false;
            frm_ncc1.Visible = false;
        }

        private void bt_khu_Click(object sender, EventArgs e)
        {
            frm_khu1.NapDuLieu();
            dotthuphi1.Visible = false;
            vien_dashboard1.Visible = false;
            frm_nct1.Visible = false;
            frm_NguoiThan1.Visible = false;
            frm_lienhent1.Visible = false;
            frm_khu1.Visible = true;
            frm_phong1.Visible = false;
            frm_luutru1.Visible = false;
            frm_khoanphi1.Visible = false;
            frm_thanhtoan1.Visible = false;
            frm_nhomNL1.Visible = false;
            frm_monanuong1.Visible = false;
            frm_chedoannhom1.Visible = false;
            frm_theodoichedo1.Visible = false;
            frm_chitietdiung1.Visible = false;
            frm_nguyenlieu1.Visible = false;
            frm_ncc1.Visible = false;
        }

        private void bt_dotthuphi_Click(object sender, EventArgs e)
        {
            dotthuphi1.NapDuLieu();
            frm_thanhtoan1.Visible = false;
            dotthuphi1.Visible = true;
            vien_dashboard1.Visible = false;
            frm_nct1.Visible = false;
            frm_NguoiThan1.Visible = false;
            frm_lienhent1.Visible = false;
            frm_khu1.Visible = false;
            frm_phong1.Visible = false;
            frm_luutru1.Visible = false;
            frm_khoanphi1.Visible = false;
            frm_nhomNL1.Visible = false;
            frm_monanuong1.Visible = false;
            frm_chedoannhom1.Visible = false;
            frm_theodoichedo1.Visible = false;
            frm_chitietdiung1.Visible = false;
            frm_nguyenlieu1.Visible = false;
            frm_ncc1.Visible = false;
        }

        private void bt_khoanphi_Click(object sender, EventArgs e)
        {
            frm_khoanphi1.NapDuLieu();
            frm_thanhtoan1.Visible = false;
            frm_khoanphi1.Visible = true;
            dotthuphi1.Visible = false;
            vien_dashboard1.Visible = false;
            frm_nct1.Visible = false;
            frm_NguoiThan1.Visible = false;
            frm_lienhent1.Visible = false;
            frm_khu1.Visible = false;
            frm_phong1.Visible = false;
            frm_luutru1.Visible = false;
            frm_nhomNL1.Visible = false;
            frm_monanuong1.Visible = false;
            frm_chedoannhom1.Visible = false;
            frm_theodoichedo1.Visible = false;
            frm_chitietdiung1.Visible = false;
            frm_nguyenlieu1.Visible = false;
            frm_ncc1.Visible = false;
        }

        private void bt_thanhtoan_Click(object sender, EventArgs e)
        {
            frm_thanhtoan1.NapDuLieu();
            frm_khoanphi1.Visible = false;
            dotthuphi1.Visible = false;
            vien_dashboard1.Visible = false;
            frm_nct1.Visible = false;
            frm_NguoiThan1.Visible = false;
            frm_lienhent1.Visible = false;
            frm_khu1.Visible = false;
            frm_phong1.Visible = false;
            frm_luutru1.Visible = false;
            frm_thanhtoan1.Visible = true;
            frm_nhomNL1.Visible = false;
            frm_monanuong1.Visible = false;
            frm_chedoannhom1.Visible = false;
            frm_theodoichedo1.Visible = false;
            frm_chitietdiung1.Visible = false;
            frm_nguyenlieu1.Visible = false;
            frm_ncc1.Visible = false;
        }

        private void bt_monanuong_Click(object sender, EventArgs e)
        {
            frm_khoanphi1.Visible = false;
            dotthuphi1.Visible = false;
            vien_dashboard1.Visible = false;
            frm_nct1.Visible = false;
            frm_NguoiThan1.Visible = false;
            frm_lienhent1.Visible = false;
            frm_khu1.Visible = false;
            frm_phong1.Visible = false;
            frm_luutru1.Visible = false;
            frm_thanhtoan1.Visible = false;
            frm_nhomNL1.Visible = false;
            frm_monanuong1.Visible = true;
            frm_chedoannhom1.Visible = false;
            frm_theodoichedo1.Visible = false;
            frm_chitietdiung1.Visible = false;
            frm_nguyenlieu1.Visible = false;
            frm_ncc1.Visible = false;
        }

        private void bt_chedoannhom_Click(object sender, EventArgs e)
        {
            frm_khoanphi1.Visible = false;
            dotthuphi1.Visible = false;
            vien_dashboard1.Visible = false;
            frm_nct1.Visible = false;
            frm_NguoiThan1.Visible = false;
            frm_lienhent1.Visible = false;
            frm_khu1.Visible = false;
            frm_phong1.Visible = false;
            frm_luutru1.Visible = false;
            frm_thanhtoan1.Visible = false;
            frm_nhomNL1.Visible = false;
            frm_monanuong1.Visible = false;
            frm_chedoannhom1.Visible = true;
            frm_theodoichedo1.Visible = false;
            frm_chitietdiung1.Visible = false;
            frm_nguyenlieu1.Visible = false;
            frm_ncc1.Visible = false;
        }

        private void bt_theodochedo_Click(object sender, EventArgs e)
        {
            frm_khoanphi1.Visible = false;
            dotthuphi1.Visible = false;
            vien_dashboard1.Visible = false;
            frm_nct1.Visible = false;
            frm_NguoiThan1.Visible = false;
            frm_lienhent1.Visible = false;
            frm_khu1.Visible = false;
            frm_phong1.Visible = false;
            frm_luutru1.Visible = false;
            frm_thanhtoan1.Visible = false;
            frm_nhomNL1.Visible = false;
            frm_monanuong1.Visible = false;
            frm_chedoannhom1.Visible = false;
            frm_theodoichedo1.Visible = true;
            frm_chitietdiung1.Visible = false;
            frm_nguyenlieu1.Visible = false;
            frm_ncc1.Visible = false;
        }

        private void bt_chitietdiung_Click(object sender, EventArgs e)
        {
            frm_chitietdiung1.Visible = true;
            frm_khoanphi1.Visible = false;
            dotthuphi1.Visible = false;
            vien_dashboard1.Visible = false;
            frm_nct1.Visible = false;
            frm_NguoiThan1.Visible = false;
            frm_lienhent1.Visible = false;
            frm_khu1.Visible = false;
            frm_phong1.Visible = false;
            frm_luutru1.Visible = false;
            frm_thanhtoan1.Visible = false;
            frm_nhomNL1.Visible = false;
            frm_monanuong1.Visible = false;
            frm_chedoannhom1.Visible = false;
            frm_theodoichedo1.Visible = false;
            frm_nguyenlieu1.Visible = false;
            frm_ncc1.Visible = false;
        }

        private void bt_nguyenlieu_Click(object sender, EventArgs e)
        {
            frm_chitietdiung1.Visible = false;
            frm_khoanphi1.Visible = false;
            dotthuphi1.Visible = false;
            vien_dashboard1.Visible = false;
            frm_nct1.Visible = false;
            frm_NguoiThan1.Visible = false;
            frm_lienhent1.Visible = false;
            frm_khu1.Visible = false;
            frm_phong1.Visible = false;
            frm_luutru1.Visible = false;
            frm_thanhtoan1.Visible = false;
            frm_nhomNL1.Visible = false;
            frm_monanuong1.Visible = false;
            frm_chedoannhom1.Visible = false;
            frm_theodoichedo1.Visible = false;
            frm_nguyenlieu1.Visible = true;
            frm_ncc1.Visible = false;
        }

        private void bt_ncc_Click(object sender, EventArgs e)
        {
            frm_chitietdiung1.Visible = false;
            frm_khoanphi1.Visible = false;
            dotthuphi1.Visible = false;
            vien_dashboard1.Visible = false;
            frm_nct1.Visible = false;
            frm_NguoiThan1.Visible = false;
            frm_lienhent1.Visible = false;
            frm_khu1.Visible = false;
            frm_phong1.Visible = false;
            frm_luutru1.Visible = false;
            frm_thanhtoan1.Visible = false;
            frm_nhomNL1.Visible = false;
            frm_monanuong1.Visible = false;
            frm_chedoannhom1.Visible = false;
            frm_theodoichedo1.Visible = false;
            frm_nguyenlieu1.Visible = false;
            frm_ncc1.Visible = true;
        }

        private void frm_nct1_Load(object sender, EventArgs e)
        {

        }

        private void vien_dashboard1_Load(object sender, EventArgs e)
        {

        }

        private void frm_ncc1_Load(object sender, EventArgs e)
        {

        }
    }
}
