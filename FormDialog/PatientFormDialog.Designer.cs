namespace KlinikFrontEnd.FormDialog
{
    partial class PatientFormDialog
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

        #region Windows Form Designer generated code

        /// <summary>
        /// Required method for Designer support - do not modify
        /// the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            this.label4 = new System.Windows.Forms.Label();
            this.groupBox1 = new System.Windows.Forms.GroupBox();
            this.numUmur = new System.Windows.Forms.NumericUpDown();
            this.comboJenisKelamin = new System.Windows.Forms.ComboBox();
            this.label2 = new System.Windows.Forms.Label();
            this.label5 = new System.Windows.Forms.Label();
            this.txtPekerjaan = new System.Windows.Forms.TextBox();
            this.label6 = new System.Windows.Forms.Label();
            this.txtTempatTanggalLahir = new System.Windows.Forms.TextBox();
            this.label3 = new System.Windows.Forms.Label();
            this.txtNamaPasien = new System.Windows.Forms.TextBox();
            this.label1 = new System.Windows.Forms.Label();
            this.groupBox2 = new System.Windows.Forms.GroupBox();
            this.comboKelurahan = new System.Windows.Forms.ComboBox();
            this.comboKecamatan = new System.Windows.Forms.ComboBox();
            this.comboKabupaten = new System.Windows.Forms.ComboBox();
            this.comboProvinsi = new System.Windows.Forms.ComboBox();
            this.label12 = new System.Windows.Forms.Label();
            this.label11 = new System.Windows.Forms.Label();
            this.label10 = new System.Windows.Forms.Label();
            this.label9 = new System.Windows.Forms.Label();
            this.txtEmail = new System.Windows.Forms.TextBox();
            this.label8 = new System.Windows.Forms.Label();
            this.txtTelepon = new System.Windows.Forms.TextBox();
            this.label7 = new System.Windows.Forms.Label();
            this.btnBatal = new System.Windows.Forms.Button();
            this.btnTambah = new System.Windows.Forms.Button();
            this.groupBox3 = new System.Windows.Forms.GroupBox();
            this.label13 = new System.Windows.Forms.Label();
            this.txtAlergiObat = new System.Windows.Forms.TextBox();
            this.groupBox1.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.numUmur)).BeginInit();
            this.groupBox2.SuspendLayout();
            this.groupBox3.SuspendLayout();
            this.SuspendLayout();
            // 
            // label4
            // 
            this.label4.AutoSize = true;
            this.label4.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label4.Location = new System.Drawing.Point(19, 21);
            this.label4.Margin = new System.Windows.Forms.Padding(2, 0, 2, 0);
            this.label4.Name = "label4";
            this.label4.Size = new System.Drawing.Size(96, 20);
            this.label4.TabIndex = 6;
            this.label4.Text = "Data Pasien";
            // 
            // groupBox1
            // 
            this.groupBox1.Controls.Add(this.numUmur);
            this.groupBox1.Controls.Add(this.comboJenisKelamin);
            this.groupBox1.Controls.Add(this.label2);
            this.groupBox1.Controls.Add(this.label5);
            this.groupBox1.Controls.Add(this.txtPekerjaan);
            this.groupBox1.Controls.Add(this.label6);
            this.groupBox1.Controls.Add(this.txtTempatTanggalLahir);
            this.groupBox1.Controls.Add(this.label3);
            this.groupBox1.Controls.Add(this.txtNamaPasien);
            this.groupBox1.Controls.Add(this.label1);
            this.groupBox1.Location = new System.Drawing.Point(22, 66);
            this.groupBox1.Margin = new System.Windows.Forms.Padding(2, 2, 2, 2);
            this.groupBox1.Name = "groupBox1";
            this.groupBox1.Padding = new System.Windows.Forms.Padding(2, 2, 2, 2);
            this.groupBox1.Size = new System.Drawing.Size(358, 154);
            this.groupBox1.TabIndex = 7;
            this.groupBox1.TabStop = false;
            this.groupBox1.Text = "Biodata Pasien";
            // 
            // numUmur
            // 
            this.numUmur.Location = new System.Drawing.Point(172, 93);
            this.numUmur.Margin = new System.Windows.Forms.Padding(2, 2, 2, 2);
            this.numUmur.Name = "numUmur";
            this.numUmur.Size = new System.Drawing.Size(90, 20);
            this.numUmur.TabIndex = 3;
            // 
            // comboJenisKelamin
            // 
            this.comboJenisKelamin.FormattingEnabled = true;
            this.comboJenisKelamin.Items.AddRange(new object[] {
            "Laki-laki",
            "Perempuan"});
            this.comboJenisKelamin.Location = new System.Drawing.Point(172, 45);
            this.comboJenisKelamin.Margin = new System.Windows.Forms.Padding(2, 2, 2, 2);
            this.comboJenisKelamin.Name = "comboJenisKelamin";
            this.comboJenisKelamin.Size = new System.Drawing.Size(166, 21);
            this.comboJenisKelamin.TabIndex = 2;
            // 
            // label2
            // 
            this.label2.AutoSize = true;
            this.label2.Location = new System.Drawing.Point(14, 47);
            this.label2.Margin = new System.Windows.Forms.Padding(2, 0, 2, 0);
            this.label2.Name = "label2";
            this.label2.Size = new System.Drawing.Size(71, 13);
            this.label2.TabIndex = 0;
            this.label2.Text = "Jenis Kelamin";
            // 
            // label5
            // 
            this.label5.AutoSize = true;
            this.label5.Location = new System.Drawing.Point(14, 94);
            this.label5.Margin = new System.Windows.Forms.Padding(2, 0, 2, 0);
            this.label5.Name = "label5";
            this.label5.Size = new System.Drawing.Size(32, 13);
            this.label5.TabIndex = 0;
            this.label5.Text = "Umur";
            // 
            // txtPekerjaan
            // 
            this.txtPekerjaan.Location = new System.Drawing.Point(172, 115);
            this.txtPekerjaan.Margin = new System.Windows.Forms.Padding(2, 2, 2, 2);
            this.txtPekerjaan.Name = "txtPekerjaan";
            this.txtPekerjaan.Size = new System.Drawing.Size(166, 20);
            this.txtPekerjaan.TabIndex = 1;
            // 
            // label6
            // 
            this.label6.AutoSize = true;
            this.label6.Location = new System.Drawing.Point(14, 118);
            this.label6.Margin = new System.Windows.Forms.Padding(2, 0, 2, 0);
            this.label6.Name = "label6";
            this.label6.Size = new System.Drawing.Size(55, 13);
            this.label6.TabIndex = 0;
            this.label6.Text = "Pekerjaan";
            // 
            // txtTempatTanggalLahir
            // 
            this.txtTempatTanggalLahir.Location = new System.Drawing.Point(172, 69);
            this.txtTempatTanggalLahir.Margin = new System.Windows.Forms.Padding(2, 2, 2, 2);
            this.txtTempatTanggalLahir.Name = "txtTempatTanggalLahir";
            this.txtTempatTanggalLahir.Size = new System.Drawing.Size(166, 20);
            this.txtTempatTanggalLahir.TabIndex = 1;
            // 
            // label3
            // 
            this.label3.AutoSize = true;
            this.label3.Location = new System.Drawing.Point(14, 72);
            this.label3.Margin = new System.Windows.Forms.Padding(2, 0, 2, 0);
            this.label3.Name = "label3";
            this.label3.Size = new System.Drawing.Size(113, 13);
            this.label3.TabIndex = 0;
            this.label3.Text = "Tempat/Tanggal Lahir";
            // 
            // txtNamaPasien
            // 
            this.txtNamaPasien.Location = new System.Drawing.Point(172, 22);
            this.txtNamaPasien.Margin = new System.Windows.Forms.Padding(2, 2, 2, 2);
            this.txtNamaPasien.Name = "txtNamaPasien";
            this.txtNamaPasien.Size = new System.Drawing.Size(166, 20);
            this.txtNamaPasien.TabIndex = 1;
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.Location = new System.Drawing.Point(14, 24);
            this.label1.Margin = new System.Windows.Forms.Padding(2, 0, 2, 0);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(74, 13);
            this.label1.TabIndex = 0;
            this.label1.Text = "Nama Pasien*";
            // 
            // groupBox2
            // 
            this.groupBox2.Controls.Add(this.comboKelurahan);
            this.groupBox2.Controls.Add(this.comboKecamatan);
            this.groupBox2.Controls.Add(this.comboKabupaten);
            this.groupBox2.Controls.Add(this.comboProvinsi);
            this.groupBox2.Controls.Add(this.label12);
            this.groupBox2.Controls.Add(this.label11);
            this.groupBox2.Controls.Add(this.label10);
            this.groupBox2.Controls.Add(this.label9);
            this.groupBox2.Controls.Add(this.txtEmail);
            this.groupBox2.Controls.Add(this.label8);
            this.groupBox2.Controls.Add(this.txtTelepon);
            this.groupBox2.Controls.Add(this.label7);
            this.groupBox2.Location = new System.Drawing.Point(22, 234);
            this.groupBox2.Margin = new System.Windows.Forms.Padding(2, 2, 2, 2);
            this.groupBox2.Name = "groupBox2";
            this.groupBox2.Padding = new System.Windows.Forms.Padding(2, 2, 2, 2);
            this.groupBox2.Size = new System.Drawing.Size(358, 197);
            this.groupBox2.TabIndex = 8;
            this.groupBox2.TabStop = false;
            this.groupBox2.Text = "Kontak Pasien";
            // 
            // comboKelurahan
            // 
            this.comboKelurahan.DisplayMember = "RegionName";
            this.comboKelurahan.FormattingEnabled = true;
            this.comboKelurahan.Location = new System.Drawing.Point(172, 143);
            this.comboKelurahan.Margin = new System.Windows.Forms.Padding(2, 2, 2, 2);
            this.comboKelurahan.Name = "comboKelurahan";
            this.comboKelurahan.Size = new System.Drawing.Size(166, 21);
            this.comboKelurahan.TabIndex = 2;
            this.comboKelurahan.ValueMember = "RegionCode";
            this.comboKelurahan.SelectedIndexChanged += new System.EventHandler(this.comboKelurahan_SelectedIndexChanged);
            // 
            // comboKecamatan
            // 
            this.comboKecamatan.DisplayMember = "RegionName";
            this.comboKecamatan.FormattingEnabled = true;
            this.comboKecamatan.Location = new System.Drawing.Point(172, 119);
            this.comboKecamatan.Margin = new System.Windows.Forms.Padding(2, 2, 2, 2);
            this.comboKecamatan.Name = "comboKecamatan";
            this.comboKecamatan.Size = new System.Drawing.Size(166, 21);
            this.comboKecamatan.TabIndex = 2;
            this.comboKecamatan.ValueMember = "RegionCode";
            this.comboKecamatan.SelectedIndexChanged += new System.EventHandler(this.comboKecamatan_SelectedIndexChanged);
            // 
            // comboKabupaten
            // 
            this.comboKabupaten.DisplayMember = "RegionName";
            this.comboKabupaten.FormattingEnabled = true;
            this.comboKabupaten.Location = new System.Drawing.Point(172, 94);
            this.comboKabupaten.Margin = new System.Windows.Forms.Padding(2, 2, 2, 2);
            this.comboKabupaten.Name = "comboKabupaten";
            this.comboKabupaten.Size = new System.Drawing.Size(166, 21);
            this.comboKabupaten.TabIndex = 2;
            this.comboKabupaten.ValueMember = "RegionCode";
            this.comboKabupaten.SelectedIndexChanged += new System.EventHandler(this.comboKabupaten_SelectedIndexChanged);
            // 
            // comboProvinsi
            // 
            this.comboProvinsi.DisplayMember = "RegionName";
            this.comboProvinsi.FormattingEnabled = true;
            this.comboProvinsi.Location = new System.Drawing.Point(172, 70);
            this.comboProvinsi.Margin = new System.Windows.Forms.Padding(2, 2, 2, 2);
            this.comboProvinsi.Name = "comboProvinsi";
            this.comboProvinsi.Size = new System.Drawing.Size(166, 21);
            this.comboProvinsi.TabIndex = 2;
            this.comboProvinsi.ValueMember = "RegionCode";
            this.comboProvinsi.SelectedIndexChanged += new System.EventHandler(this.comboProvinsi_SelectedIndexChanged);
            // 
            // label12
            // 
            this.label12.AutoSize = true;
            this.label12.Location = new System.Drawing.Point(14, 145);
            this.label12.Margin = new System.Windows.Forms.Padding(2, 0, 2, 0);
            this.label12.Name = "label12";
            this.label12.Size = new System.Drawing.Size(55, 13);
            this.label12.TabIndex = 0;
            this.label12.Text = "Kelurahan";
            // 
            // label11
            // 
            this.label11.AutoSize = true;
            this.label11.Location = new System.Drawing.Point(14, 121);
            this.label11.Margin = new System.Windows.Forms.Padding(2, 0, 2, 0);
            this.label11.Name = "label11";
            this.label11.Size = new System.Drawing.Size(61, 13);
            this.label11.TabIndex = 0;
            this.label11.Text = "Kecamatan";
            // 
            // label10
            // 
            this.label10.AutoSize = true;
            this.label10.Location = new System.Drawing.Point(14, 97);
            this.label10.Margin = new System.Windows.Forms.Padding(2, 0, 2, 0);
            this.label10.Name = "label10";
            this.label10.Size = new System.Drawing.Size(59, 13);
            this.label10.TabIndex = 0;
            this.label10.Text = "Kabupaten";
            // 
            // label9
            // 
            this.label9.AutoSize = true;
            this.label9.Location = new System.Drawing.Point(14, 72);
            this.label9.Margin = new System.Windows.Forms.Padding(2, 0, 2, 0);
            this.label9.Name = "label9";
            this.label9.Size = new System.Drawing.Size(44, 13);
            this.label9.TabIndex = 0;
            this.label9.Text = "Provinsi";
            // 
            // txtEmail
            // 
            this.txtEmail.Location = new System.Drawing.Point(172, 47);
            this.txtEmail.Margin = new System.Windows.Forms.Padding(2, 2, 2, 2);
            this.txtEmail.Name = "txtEmail";
            this.txtEmail.Size = new System.Drawing.Size(166, 20);
            this.txtEmail.TabIndex = 1;
            // 
            // label8
            // 
            this.label8.AutoSize = true;
            this.label8.Location = new System.Drawing.Point(14, 50);
            this.label8.Margin = new System.Windows.Forms.Padding(2, 0, 2, 0);
            this.label8.Name = "label8";
            this.label8.Size = new System.Drawing.Size(32, 13);
            this.label8.TabIndex = 0;
            this.label8.Text = "Email";
            // 
            // txtTelepon
            // 
            this.txtTelepon.Location = new System.Drawing.Point(172, 24);
            this.txtTelepon.Margin = new System.Windows.Forms.Padding(2, 2, 2, 2);
            this.txtTelepon.Name = "txtTelepon";
            this.txtTelepon.Size = new System.Drawing.Size(166, 20);
            this.txtTelepon.TabIndex = 1;
            // 
            // label7
            // 
            this.label7.AutoSize = true;
            this.label7.Location = new System.Drawing.Point(14, 27);
            this.label7.Margin = new System.Windows.Forms.Padding(2, 0, 2, 0);
            this.label7.Name = "label7";
            this.label7.Size = new System.Drawing.Size(46, 13);
            this.label7.TabIndex = 0;
            this.label7.Text = "Telepon";
            // 
            // btnBatal
            // 
            this.btnBatal.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Right)));
            this.btnBatal.BackColor = System.Drawing.Color.IndianRed;
            this.btnBatal.FlatAppearance.BorderSize = 0;
            this.btnBatal.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnBatal.ForeColor = System.Drawing.SystemColors.ButtonFace;
            this.btnBatal.Location = new System.Drawing.Point(239, 569);
            this.btnBatal.Margin = new System.Windows.Forms.Padding(2, 2, 2, 2);
            this.btnBatal.Name = "btnBatal";
            this.btnBatal.Size = new System.Drawing.Size(68, 24);
            this.btnBatal.TabIndex = 9;
            this.btnBatal.Text = "Batal";
            this.btnBatal.UseVisualStyleBackColor = false;
            this.btnBatal.Click += new System.EventHandler(this.btnBatal_Click);
            // 
            // btnTambah
            // 
            this.btnTambah.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Right)));
            this.btnTambah.BackColor = System.Drawing.Color.RoyalBlue;
            this.btnTambah.FlatAppearance.BorderSize = 0;
            this.btnTambah.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnTambah.ForeColor = System.Drawing.SystemColors.ButtonFace;
            this.btnTambah.Location = new System.Drawing.Point(312, 569);
            this.btnTambah.Margin = new System.Windows.Forms.Padding(2, 2, 2, 2);
            this.btnTambah.Name = "btnTambah";
            this.btnTambah.Size = new System.Drawing.Size(68, 24);
            this.btnTambah.TabIndex = 10;
            this.btnTambah.Text = "Tambah";
            this.btnTambah.UseVisualStyleBackColor = false;
            this.btnTambah.Click += new System.EventHandler(this.btnTambah_Click);
            // 
            // groupBox3
            // 
            this.groupBox3.Controls.Add(this.txtAlergiObat);
            this.groupBox3.Controls.Add(this.label13);
            this.groupBox3.Location = new System.Drawing.Point(23, 447);
            this.groupBox3.Name = "groupBox3";
            this.groupBox3.Size = new System.Drawing.Size(357, 100);
            this.groupBox3.TabIndex = 11;
            this.groupBox3.TabStop = false;
            this.groupBox3.Text = "Riwayat Medis";
            // 
            // label13
            // 
            this.label13.AutoSize = true;
            this.label13.Location = new System.Drawing.Point(13, 32);
            this.label13.Margin = new System.Windows.Forms.Padding(2, 0, 2, 0);
            this.label13.Name = "label13";
            this.label13.Size = new System.Drawing.Size(59, 13);
            this.label13.TabIndex = 0;
            this.label13.Text = "Alergi Obat";
            // 
            // txtAlergiObat
            // 
            this.txtAlergiObat.Location = new System.Drawing.Point(171, 29);
            this.txtAlergiObat.Margin = new System.Windows.Forms.Padding(2);
            this.txtAlergiObat.Multiline = true;
            this.txtAlergiObat.Name = "txtAlergiObat";
            this.txtAlergiObat.Size = new System.Drawing.Size(166, 53);
            this.txtAlergiObat.TabIndex = 1;
            // 
            // PatientFormDialog
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(406, 614);
            this.Controls.Add(this.groupBox3);
            this.Controls.Add(this.btnBatal);
            this.Controls.Add(this.btnTambah);
            this.Controls.Add(this.groupBox2);
            this.Controls.Add(this.groupBox1);
            this.Controls.Add(this.label4);
            this.Margin = new System.Windows.Forms.Padding(2, 2, 2, 2);
            this.Name = "PatientFormDialog";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "Form Data Pasien";
            this.groupBox1.ResumeLayout(false);
            this.groupBox1.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.numUmur)).EndInit();
            this.groupBox2.ResumeLayout(false);
            this.groupBox2.PerformLayout();
            this.groupBox3.ResumeLayout(false);
            this.groupBox3.PerformLayout();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.Label label4;
        private System.Windows.Forms.GroupBox groupBox1;
        private System.Windows.Forms.TextBox txtNamaPasien;
        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.ComboBox comboJenisKelamin;
        private System.Windows.Forms.Label label2;
        private System.Windows.Forms.TextBox txtTempatTanggalLahir;
        private System.Windows.Forms.Label label3;
        private System.Windows.Forms.Label label5;
        private System.Windows.Forms.NumericUpDown numUmur;
        private System.Windows.Forms.TextBox txtPekerjaan;
        private System.Windows.Forms.Label label6;
        private System.Windows.Forms.GroupBox groupBox2;
        private System.Windows.Forms.TextBox txtEmail;
        private System.Windows.Forms.Label label8;
        private System.Windows.Forms.TextBox txtTelepon;
        private System.Windows.Forms.Label label7;
        private System.Windows.Forms.Button btnBatal;
        private System.Windows.Forms.Button btnTambah;
        private System.Windows.Forms.Label label11;
        private System.Windows.Forms.Label label10;
        private System.Windows.Forms.Label label9;
        private System.Windows.Forms.ComboBox comboKelurahan;
        private System.Windows.Forms.ComboBox comboKecamatan;
        private System.Windows.Forms.ComboBox comboKabupaten;
        private System.Windows.Forms.ComboBox comboProvinsi;
        private System.Windows.Forms.Label label12;
        private System.Windows.Forms.GroupBox groupBox3;
        private System.Windows.Forms.TextBox txtAlergiObat;
        private System.Windows.Forms.Label label13;
    }
}