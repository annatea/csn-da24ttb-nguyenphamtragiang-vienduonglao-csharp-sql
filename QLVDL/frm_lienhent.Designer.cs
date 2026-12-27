namespace QLVDL
{
    partial class frm_lienhent
    {
        /// <summary> 
        /// Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary> 
        /// Clean up any resources being used.
        /// </summary>
        /// <param name="disposing">true if managed resources should be disposed; otherwise, false.</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Component Designer generated code

        /// <summary> 
        /// Required method for Designer support - do not modify 
        /// the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle1 = new System.Windows.Forms.DataGridViewCellStyle();
            System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle2 = new System.Windows.Forms.DataGridViewCellStyle();
            System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle3 = new System.Windows.Forms.DataGridViewCellStyle();
            System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle4 = new System.Windows.Forms.DataGridViewCellStyle();
            this.panel6 = new System.Windows.Forms.Panel();
            this.label4 = new System.Windows.Forms.Label();
            this.bt_huy = new System.Windows.Forms.Button();
            this.bt_xoa = new System.Windows.Forms.Button();
            this.bt_sua = new System.Windows.Forms.Button();
            this.bt_them = new System.Windows.Forms.Button();
            this.dgv_bangLienHe = new System.Windows.Forms.DataGridView();
            this.MaNCT = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.Column1 = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.Column2 = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.Column3 = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.QuanHe = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.panel1 = new System.Windows.Forms.Panel();
            this.label9 = new System.Windows.Forms.Label();
            this.label8 = new System.Windows.Forms.Label();
            this.txt_hotennt = new System.Windows.Forms.TextBox();
            this.label6 = new System.Windows.Forms.Label();
            this.txt_hotennct = new System.Windows.Forms.TextBox();
            this.label5 = new System.Windows.Forms.Label();
            this.cb_mant = new System.Windows.Forms.ComboBox();
            this.cb_manct = new System.Windows.Forms.ComboBox();
            this.label1 = new System.Windows.Forms.Label();
            this.txt_quanhe = new System.Windows.Forms.TextBox();
            this.label2 = new System.Windows.Forms.Label();
            this.label7 = new System.Windows.Forms.Label();
            this.label3 = new System.Windows.Forms.Label();
            this.bt_tracuu = new System.Windows.Forms.Button();
            this.panel6.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dgv_bangLienHe)).BeginInit();
            this.panel1.SuspendLayout();
            this.SuspendLayout();
            // 
            // panel6
            // 
            this.panel6.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(32)))), ((int)(((byte)(61)))), ((int)(((byte)(82)))));
            this.panel6.Controls.Add(this.label4);
            this.panel6.Dock = System.Windows.Forms.DockStyle.Top;
            this.panel6.Location = new System.Drawing.Point(0, 0);
            this.panel6.Name = "panel6";
            this.panel6.Size = new System.Drawing.Size(1603, 64);
            this.panel6.TabIndex = 4;
            // 
            // label4
            // 
            this.label4.AutoSize = true;
            this.label4.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(32)))), ((int)(((byte)(61)))), ((int)(((byte)(82)))));
            this.label4.Font = new System.Drawing.Font("Bahnschrift Condensed", 16F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label4.ForeColor = System.Drawing.Color.Azure;
            this.label4.Location = new System.Drawing.Point(18, 22);
            this.label4.Name = "label4";
            this.label4.Size = new System.Drawing.Size(333, 39);
            this.label4.TabIndex = 0;
            this.label4.Text = "THÔNG TIN LIÊN HỆ NGƯỜI THÂN";
            // 
            // bt_huy
            // 
            this.bt_huy.BackColor = System.Drawing.Color.CadetBlue;
            this.bt_huy.Font = new System.Drawing.Font("Bahnschrift Condensed", 11F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.bt_huy.ForeColor = System.Drawing.Color.White;
            this.bt_huy.Location = new System.Drawing.Point(881, 664);
            this.bt_huy.Name = "bt_huy";
            this.bt_huy.Size = new System.Drawing.Size(222, 48);
            this.bt_huy.TabIndex = 37;
            this.bt_huy.Text = "HỦY";
            this.bt_huy.UseVisualStyleBackColor = false;
            this.bt_huy.Click += new System.EventHandler(this.bt_huy_Click);
            // 
            // bt_xoa
            // 
            this.bt_xoa.BackColor = System.Drawing.Color.IndianRed;
            this.bt_xoa.Font = new System.Drawing.Font("Bahnschrift Condensed", 11F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.bt_xoa.ForeColor = System.Drawing.Color.White;
            this.bt_xoa.Location = new System.Drawing.Point(1143, 664);
            this.bt_xoa.Name = "bt_xoa";
            this.bt_xoa.Size = new System.Drawing.Size(221, 48);
            this.bt_xoa.TabIndex = 36;
            this.bt_xoa.Text = "XÓA";
            this.bt_xoa.UseVisualStyleBackColor = false;
            this.bt_xoa.Click += new System.EventHandler(this.bt_xoa_Click);
            // 
            // bt_sua
            // 
            this.bt_sua.BackColor = System.Drawing.Color.SteelBlue;
            this.bt_sua.Font = new System.Drawing.Font("Bahnschrift Condensed", 11F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.bt_sua.ForeColor = System.Drawing.Color.White;
            this.bt_sua.Location = new System.Drawing.Point(1143, 601);
            this.bt_sua.Name = "bt_sua";
            this.bt_sua.Size = new System.Drawing.Size(222, 48);
            this.bt_sua.TabIndex = 35;
            this.bt_sua.Text = "SỬA";
            this.bt_sua.UseVisualStyleBackColor = false;
            this.bt_sua.Click += new System.EventHandler(this.bt_sua_Click);
            // 
            // bt_them
            // 
            this.bt_them.BackColor = System.Drawing.Color.SeaGreen;
            this.bt_them.Font = new System.Drawing.Font("Bahnschrift Condensed", 11F, System.Drawing.FontStyle.Bold);
            this.bt_them.ForeColor = System.Drawing.Color.White;
            this.bt_them.Location = new System.Drawing.Point(881, 601);
            this.bt_them.Name = "bt_them";
            this.bt_them.Size = new System.Drawing.Size(222, 48);
            this.bt_them.TabIndex = 21;
            this.bt_them.Text = "THÊM";
            this.bt_them.UseVisualStyleBackColor = false;
            this.bt_them.Click += new System.EventHandler(this.bt_them_Click);
            // 
            // dgv_bangLienHe
            // 
            this.dgv_bangLienHe.AllowUserToAddRows = false;
            dataGridViewCellStyle1.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(242)))), ((int)(((byte)(246)))), ((int)(((byte)(250)))));
            this.dgv_bangLienHe.AlternatingRowsDefaultCellStyle = dataGridViewCellStyle1;
            this.dgv_bangLienHe.AutoSizeColumnsMode = System.Windows.Forms.DataGridViewAutoSizeColumnsMode.Fill;
            this.dgv_bangLienHe.BackgroundColor = System.Drawing.Color.White;
            this.dgv_bangLienHe.BorderStyle = System.Windows.Forms.BorderStyle.None;
            dataGridViewCellStyle2.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleLeft;
            dataGridViewCellStyle2.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(57)))), ((int)(((byte)(126)))), ((int)(((byte)(174)))));
            dataGridViewCellStyle2.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Bold);
            dataGridViewCellStyle2.ForeColor = System.Drawing.Color.White;
            dataGridViewCellStyle2.SelectionBackColor = System.Drawing.SystemColors.Highlight;
            dataGridViewCellStyle2.SelectionForeColor = System.Drawing.SystemColors.HighlightText;
            dataGridViewCellStyle2.WrapMode = System.Windows.Forms.DataGridViewTriState.True;
            this.dgv_bangLienHe.ColumnHeadersDefaultCellStyle = dataGridViewCellStyle2;
            this.dgv_bangLienHe.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dgv_bangLienHe.Columns.AddRange(new System.Windows.Forms.DataGridViewColumn[] {
            this.MaNCT,
            this.Column1,
            this.Column2,
            this.Column3,
            this.QuanHe});
            dataGridViewCellStyle3.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleLeft;
            dataGridViewCellStyle3.BackColor = System.Drawing.Color.White;
            dataGridViewCellStyle3.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Bold);
            dataGridViewCellStyle3.ForeColor = System.Drawing.Color.DarkSlateGray;
            dataGridViewCellStyle3.SelectionBackColor = System.Drawing.SystemColors.GradientActiveCaption;
            dataGridViewCellStyle3.SelectionForeColor = System.Drawing.Color.Azure;
            dataGridViewCellStyle3.WrapMode = System.Windows.Forms.DataGridViewTriState.False;
            this.dgv_bangLienHe.DefaultCellStyle = dataGridViewCellStyle3;
            this.dgv_bangLienHe.EnableHeadersVisualStyles = false;
            this.dgv_bangLienHe.GridColor = System.Drawing.SystemColors.ActiveCaption;
            this.dgv_bangLienHe.ImeMode = System.Windows.Forms.ImeMode.NoControl;
            this.dgv_bangLienHe.Location = new System.Drawing.Point(197, 23);
            this.dgv_bangLienHe.MultiSelect = false;
            this.dgv_bangLienHe.Name = "dgv_bangLienHe";
            this.dgv_bangLienHe.ReadOnly = true;
            dataGridViewCellStyle4.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleLeft;
            dataGridViewCellStyle4.BackColor = System.Drawing.Color.White;
            dataGridViewCellStyle4.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Bold);
            dataGridViewCellStyle4.ForeColor = System.Drawing.SystemColors.WindowText;
            dataGridViewCellStyle4.SelectionBackColor = System.Drawing.SystemColors.Highlight;
            dataGridViewCellStyle4.SelectionForeColor = System.Drawing.SystemColors.HighlightText;
            dataGridViewCellStyle4.WrapMode = System.Windows.Forms.DataGridViewTriState.True;
            this.dgv_bangLienHe.RowHeadersDefaultCellStyle = dataGridViewCellStyle4;
            this.dgv_bangLienHe.RowHeadersWidth = 62;
            this.dgv_bangLienHe.RowTemplate.Height = 28;
            this.dgv_bangLienHe.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;
            this.dgv_bangLienHe.Size = new System.Drawing.Size(1167, 457);
            this.dgv_bangLienHe.TabIndex = 38;
            this.dgv_bangLienHe.CellClick += new System.Windows.Forms.DataGridViewCellEventHandler(this.dgv_bangLienHe_CellClick);
            this.dgv_bangLienHe.CellContentClick += new System.Windows.Forms.DataGridViewCellEventHandler(this.dgv_bangLienHe_CellContentClick);
            // 
            // MaNCT
            // 
            this.MaNCT.DataPropertyName = "MaNCT";
            this.MaNCT.HeaderText = "Mã NCT";
            this.MaNCT.MinimumWidth = 8;
            this.MaNCT.Name = "MaNCT";
            this.MaNCT.ReadOnly = true;
            // 
            // Column1
            // 
            this.Column1.DataPropertyName = "HoTenNCT";
            this.Column1.HeaderText = "Họ Tên NCT";
            this.Column1.MinimumWidth = 8;
            this.Column1.Name = "Column1";
            this.Column1.ReadOnly = true;
            // 
            // Column2
            // 
            this.Column2.DataPropertyName = "MaNT";
            this.Column2.HeaderText = "Mã NT";
            this.Column2.MinimumWidth = 8;
            this.Column2.Name = "Column2";
            this.Column2.ReadOnly = true;
            // 
            // Column3
            // 
            this.Column3.DataPropertyName = "HoTenNT";
            this.Column3.HeaderText = "Họ tên NT";
            this.Column3.MinimumWidth = 8;
            this.Column3.Name = "Column3";
            this.Column3.ReadOnly = true;
            // 
            // QuanHe
            // 
            this.QuanHe.DataPropertyName = "QuanHe";
            this.QuanHe.HeaderText = "Quan hệ";
            this.QuanHe.MinimumWidth = 8;
            this.QuanHe.Name = "QuanHe";
            this.QuanHe.ReadOnly = true;
            // 
            // panel1
            // 
            this.panel1.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(242)))), ((int)(((byte)(246)))), ((int)(((byte)(250)))));
            this.panel1.Controls.Add(this.label9);
            this.panel1.Controls.Add(this.label8);
            this.panel1.Controls.Add(this.txt_hotennt);
            this.panel1.Controls.Add(this.label6);
            this.panel1.Controls.Add(this.txt_hotennct);
            this.panel1.Controls.Add(this.label5);
            this.panel1.Controls.Add(this.bt_them);
            this.panel1.Controls.Add(this.cb_mant);
            this.panel1.Controls.Add(this.bt_huy);
            this.panel1.Controls.Add(this.cb_manct);
            this.panel1.Controls.Add(this.bt_sua);
            this.panel1.Controls.Add(this.bt_xoa);
            this.panel1.Controls.Add(this.label1);
            this.panel1.Controls.Add(this.txt_quanhe);
            this.panel1.Controls.Add(this.label2);
            this.panel1.Controls.Add(this.label7);
            this.panel1.Controls.Add(this.label3);
            this.panel1.Controls.Add(this.dgv_bangLienHe);
            this.panel1.Controls.Add(this.bt_tracuu);
            this.panel1.Dock = System.Windows.Forms.DockStyle.Left;
            this.panel1.Location = new System.Drawing.Point(0, 64);
            this.panel1.Name = "panel1";
            this.panel1.Size = new System.Drawing.Size(1603, 1008);
            this.panel1.TabIndex = 40;
            this.panel1.Paint += new System.Windows.Forms.PaintEventHandler(this.panel1_Paint);
            // 
            // label9
            // 
            this.label9.AutoSize = true;
            this.label9.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(242)))), ((int)(((byte)(246)))), ((int)(((byte)(250)))));
            this.label9.Font = new System.Drawing.Font("Bahnschrift Condensed", 16F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label9.ForeColor = System.Drawing.Color.SteelBlue;
            this.label9.Location = new System.Drawing.Point(874, 522);
            this.label9.Name = "label9";
            this.label9.Size = new System.Drawing.Size(139, 39);
            this.label9.TabIndex = 51;
            this.label9.Text = "Chức năng  ";
            // 
            // label8
            // 
            this.label8.AutoSize = true;
            this.label8.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(242)))), ((int)(((byte)(246)))), ((int)(((byte)(250)))));
            this.label8.Font = new System.Drawing.Font("Bahnschrift Condensed", 16F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label8.ForeColor = System.Drawing.Color.SteelBlue;
            this.label8.Location = new System.Drawing.Point(191, 527);
            this.label8.Name = "label8";
            this.label8.Size = new System.Drawing.Size(189, 39);
            this.label8.TabIndex = 50;
            this.label8.Text = "Thông tin liên hệ";
            // 
            // txt_hotennt
            // 
            this.txt_hotennt.Location = new System.Drawing.Point(197, 837);
            this.txt_hotennt.Name = "txt_hotennt";
            this.txt_hotennt.ReadOnly = true;
            this.txt_hotennt.Size = new System.Drawing.Size(467, 26);
            this.txt_hotennt.TabIndex = 48;
            this.txt_hotennt.Text = "(Tên nt tự động theo mã)";
            // 
            // label6
            // 
            this.label6.AutoSize = true;
            this.label6.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(242)))), ((int)(((byte)(246)))), ((int)(((byte)(250)))));
            this.label6.Font = new System.Drawing.Font("Bahnschrift Condensed", 12F, System.Drawing.FontStyle.Bold);
            this.label6.ForeColor = System.Drawing.Color.SteelBlue;
            this.label6.Location = new System.Drawing.Point(192, 880);
            this.label6.Name = "label6";
            this.label6.Size = new System.Drawing.Size(82, 29);
            this.label6.TabIndex = 49;
            this.label6.Text = "Quan hệ:";
            // 
            // txt_hotennct
            // 
            this.txt_hotennct.Location = new System.Drawing.Point(198, 686);
            this.txt_hotennct.Name = "txt_hotennct";
            this.txt_hotennct.ReadOnly = true;
            this.txt_hotennct.Size = new System.Drawing.Size(467, 26);
            this.txt_hotennct.TabIndex = 46;
            // 
            // label5
            // 
            this.label5.AutoSize = true;
            this.label5.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(242)))), ((int)(((byte)(246)))), ((int)(((byte)(250)))));
            this.label5.Font = new System.Drawing.Font("Bahnschrift Condensed", 12F, System.Drawing.FontStyle.Bold);
            this.label5.ForeColor = System.Drawing.Color.SteelBlue;
            this.label5.Location = new System.Drawing.Point(193, 654);
            this.label5.Name = "label5";
            this.label5.Size = new System.Drawing.Size(185, 29);
            this.label5.TabIndex = 47;
            this.label5.Text = "Họ tên người cao tuổi:";
            // 
            // cb_mant
            // 
            this.cb_mant.BackColor = System.Drawing.SystemColors.InactiveCaption;
            this.cb_mant.FormattingEnabled = true;
            this.cb_mant.Location = new System.Drawing.Point(198, 764);
            this.cb_mant.Name = "cb_mant";
            this.cb_mant.Size = new System.Drawing.Size(467, 28);
            this.cb_mant.TabIndex = 45;
            this.cb_mant.SelectedIndexChanged += new System.EventHandler(this.cb_mant_SelectedIndexChanged_1);
            // 
            // cb_manct
            // 
            this.cb_manct.BackColor = System.Drawing.SystemColors.InactiveCaption;
            this.cb_manct.FormattingEnabled = true;
            this.cb_manct.Location = new System.Drawing.Point(198, 617);
            this.cb_manct.Name = "cb_manct";
            this.cb_manct.Size = new System.Drawing.Size(467, 28);
            this.cb_manct.TabIndex = 44;
            this.cb_manct.SelectedIndexChanged += new System.EventHandler(this.cb_manct_SelectedIndexChanged_1);
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(242)))), ((int)(((byte)(246)))), ((int)(((byte)(250)))));
            this.label1.Font = new System.Drawing.Font("Bahnschrift SemiBold Condensed", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label1.ForeColor = System.Drawing.Color.SteelBlue;
            this.label1.Location = new System.Drawing.Point(193, 585);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(159, 29);
            this.label1.TabIndex = 43;
            this.label1.Text = "Mã người cao tuổi:";
            // 
            // txt_quanhe
            // 
            this.txt_quanhe.Location = new System.Drawing.Point(197, 912);
            this.txt_quanhe.Name = "txt_quanhe";
            this.txt_quanhe.Size = new System.Drawing.Size(467, 26);
            this.txt_quanhe.TabIndex = 41;
            // 
            // label2
            // 
            this.label2.AutoSize = true;
            this.label2.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(242)))), ((int)(((byte)(246)))), ((int)(((byte)(250)))));
            this.label2.Font = new System.Drawing.Font("Bahnschrift SemiBold Condensed", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label2.ForeColor = System.Drawing.Color.SteelBlue;
            this.label2.Location = new System.Drawing.Point(192, 732);
            this.label2.Name = "label2";
            this.label2.Size = new System.Drawing.Size(132, 29);
            this.label2.TabIndex = 40;
            this.label2.Text = "Mã người thân:";
            // 
            // label7
            // 
            this.label7.AutoSize = true;
            this.label7.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(242)))), ((int)(((byte)(246)))), ((int)(((byte)(250)))));
            this.label7.Font = new System.Drawing.Font("Bahnschrift Condensed", 12F, System.Drawing.FontStyle.Bold);
            this.label7.ForeColor = System.Drawing.Color.SteelBlue;
            this.label7.Location = new System.Drawing.Point(193, 805);
            this.label7.Name = "label7";
            this.label7.Size = new System.Drawing.Size(158, 29);
            this.label7.TabIndex = 42;
            this.label7.Text = "Họ tên người thân:";
            // 
            // label3
            // 
            this.label3.AutoSize = true;
            this.label3.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(242)))), ((int)(((byte)(246)))), ((int)(((byte)(250)))));
            this.label3.Font = new System.Drawing.Font("Bahnschrift Condensed", 16F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label3.ForeColor = System.Drawing.Color.SteelBlue;
            this.label3.Location = new System.Drawing.Point(18, 23);
            this.label3.Name = "label3";
            this.label3.Size = new System.Drawing.Size(173, 39);
            this.label3.TabIndex = 39;
            this.label3.Text = "Dữ liệu liên hệ ";
            // 
            // bt_tracuu
            // 
            this.bt_tracuu.BackColor = System.Drawing.Color.OliveDrab;
            this.bt_tracuu.Font = new System.Drawing.Font("Bahnschrift Condensed", 11F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.bt_tracuu.ForeColor = System.Drawing.Color.White;
            this.bt_tracuu.Location = new System.Drawing.Point(881, 732);
            this.bt_tracuu.Name = "bt_tracuu";
            this.bt_tracuu.Size = new System.Drawing.Size(483, 48);
            this.bt_tracuu.TabIndex = 39;
            this.bt_tracuu.Text = "TRA CỨU";
            this.bt_tracuu.UseVisualStyleBackColor = false;
            this.bt_tracuu.Click += new System.EventHandler(this.bt_tracuu_Click);
            // 
            // frm_lienhent
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(9F, 20F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.Controls.Add(this.panel1);
            this.Controls.Add(this.panel6);
            this.Name = "frm_lienhent";
            this.Size = new System.Drawing.Size(1603, 1072);
            this.Load += new System.EventHandler(this.frm_lienhent_Load);
            this.panel6.ResumeLayout(false);
            this.panel6.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dgv_bangLienHe)).EndInit();
            this.panel1.ResumeLayout(false);
            this.panel1.PerformLayout();
            this.ResumeLayout(false);

        }

        #endregion

        private System.Windows.Forms.Panel panel6;
        private System.Windows.Forms.Label label4;
        private System.Windows.Forms.Button bt_huy;
        private System.Windows.Forms.Button bt_xoa;
        private System.Windows.Forms.Button bt_sua;
        private System.Windows.Forms.Button bt_them;
        private System.Windows.Forms.DataGridView dgv_bangLienHe;
        private System.Windows.Forms.Panel panel1;
        private System.Windows.Forms.Label label3;
        private System.Windows.Forms.Button bt_tracuu;
        private System.Windows.Forms.ComboBox cb_mant;
        private System.Windows.Forms.ComboBox cb_manct;
        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.TextBox txt_quanhe;
        private System.Windows.Forms.Label label2;
        private System.Windows.Forms.Label label7;
        private System.Windows.Forms.DataGridViewTextBoxColumn MaNCT;
        private System.Windows.Forms.DataGridViewTextBoxColumn Column1;
        private System.Windows.Forms.DataGridViewTextBoxColumn Column2;
        private System.Windows.Forms.DataGridViewTextBoxColumn Column3;
        private System.Windows.Forms.DataGridViewTextBoxColumn QuanHe;
        private System.Windows.Forms.TextBox txt_hotennt;
        private System.Windows.Forms.Label label6;
        private System.Windows.Forms.TextBox txt_hotennct;
        private System.Windows.Forms.Label label5;
        private System.Windows.Forms.Label label9;
        private System.Windows.Forms.Label label8;
    }
}
