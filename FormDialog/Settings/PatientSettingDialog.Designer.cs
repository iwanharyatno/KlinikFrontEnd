namespace KlinikFrontEnd.FormDialog.Settings
{
    partial class PatientSettingDialog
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
            this.label1 = new System.Windows.Forms.Label();
            this.groupBox1 = new System.Windows.Forms.GroupBox();
            this.txtTTL = new System.Windows.Forms.TextBox();
            this.numUmur = new System.Windows.Forms.NumericUpDown();
            this.comboJenisKelamin = new System.Windows.Forms.ComboBox();
            this.txtPekerjaan = new System.Windows.Forms.TextBox();
            this.label7 = new System.Windows.Forms.Label();
            this.label6 = new System.Windows.Forms.Label();
            this.label5 = new System.Windows.Forms.Label();
            this.label4 = new System.Windows.Forms.Label();
            this.txtNamaPasien = new System.Windows.Forms.TextBox();
            this.label3 = new System.Windows.Forms.Label();
            this.txtNoPasien = new System.Windows.Forms.TextBox();
            this.label2 = new System.Windows.Forms.Label();
            this.groupBox2 = new System.Windows.Forms.GroupBox();
            this.numKodePos = new System.Windows.Forms.NumericUpDown();
            this.comboKelurahan = new System.Windows.Forms.ComboBox();
            this.label11 = new System.Windows.Forms.Label();
            this.comboKecamatan = new System.Windows.Forms.ComboBox();
            this.label10 = new System.Windows.Forms.Label();
            this.comboKabupaten = new System.Windows.Forms.ComboBox();
            this.label9 = new System.Windows.Forms.Label();
            this.label12 = new System.Windows.Forms.Label();
            this.comboPropinsi = new System.Windows.Forms.ComboBox();
            this.label13 = new System.Windows.Forms.Label();
            this.txtAlamat = new System.Windows.Forms.TextBox();
            this.label16 = new System.Windows.Forms.Label();
            this.txtEmail = new System.Windows.Forms.TextBox();
            this.label14 = new System.Windows.Forms.Label();
            this.txtTelepon = new System.Windows.Forms.TextBox();
            this.label15 = new System.Windows.Forms.Label();
            this.txtCari = new System.Windows.Forms.TextBox();
            this.btnBersihkan = new System.Windows.Forms.Button();
            this.btnTambah = new System.Windows.Forms.Button();
            this.btnKeluar = new System.Windows.Forms.Button();
            this.btnHapus = new System.Windows.Forms.Button();
            this.btnRefresh = new System.Windows.Forms.Button();
            this.btnEdit = new System.Windows.Forms.Button();
            this.dgvPasien = new System.Windows.Forms.DataGridView();
            this.dgvPasienNomor = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.dgvPasienNamaPasien = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.dgvPasienJenisKelamin = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.dgvPasienTelepon = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.dgvPasienEmail = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.dgvPasienStatus = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.dgvPasienTTL = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.dgvPasienUmur = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.dgvPasienPekerjaan = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.dgvPasienPropinsi = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.dgvPasienKabupaten = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.dgvPasienKecamatan = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.dgvPasienKelurahan = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.dgvPasienKodePos = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.dgvPasienAlamat = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.dgvPasienCreatedAt = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.dgvPasienKodePropinsi = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.dgvPasienKodeKabupaten = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.dgvPasienKodeKecamatan = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.dgvPasienKodeKelurahan = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.groupBox1.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.numUmur)).BeginInit();
            this.groupBox2.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.numKodePos)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.dgvPasien)).BeginInit();
            this.SuspendLayout();
            // 
            // label1
            // 
            this.label1.Dock = System.Windows.Forms.DockStyle.Top;
            this.label1.Font = new System.Drawing.Font("Microsoft Sans Serif", 16.2F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label1.Location = new System.Drawing.Point(0, 0);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(1079, 76);
            this.label1.TabIndex = 0;
            this.label1.Text = "Kelola Data Pasien";
            this.label1.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // groupBox1
            // 
            this.groupBox1.Controls.Add(this.txtTTL);
            this.groupBox1.Controls.Add(this.numUmur);
            this.groupBox1.Controls.Add(this.comboJenisKelamin);
            this.groupBox1.Controls.Add(this.txtPekerjaan);
            this.groupBox1.Controls.Add(this.label7);
            this.groupBox1.Controls.Add(this.label6);
            this.groupBox1.Controls.Add(this.label5);
            this.groupBox1.Controls.Add(this.label4);
            this.groupBox1.Controls.Add(this.txtNamaPasien);
            this.groupBox1.Controls.Add(this.label3);
            this.groupBox1.Controls.Add(this.txtNoPasien);
            this.groupBox1.Controls.Add(this.label2);
            this.groupBox1.Location = new System.Drawing.Point(23, 92);
            this.groupBox1.Name = "groupBox1";
            this.groupBox1.Size = new System.Drawing.Size(431, 207);
            this.groupBox1.TabIndex = 1;
            this.groupBox1.TabStop = false;
            this.groupBox1.Text = "Identitas Pasien";
            // 
            // txtTTL
            // 
            this.txtTTL.Location = new System.Drawing.Point(201, 111);
            this.txtTTL.Name = "txtTTL";
            this.txtTTL.Size = new System.Drawing.Size(200, 22);
            this.txtTTL.TabIndex = 5;
            // 
            // numUmur
            // 
            this.numUmur.Location = new System.Drawing.Point(201, 139);
            this.numUmur.Name = "numUmur";
            this.numUmur.Size = new System.Drawing.Size(200, 22);
            this.numUmur.TabIndex = 4;
            // 
            // comboJenisKelamin
            // 
            this.comboJenisKelamin.FormattingEnabled = true;
            this.comboJenisKelamin.Items.AddRange(new object[] {
            "Laki-laki",
            "Perempuan"});
            this.comboJenisKelamin.Location = new System.Drawing.Point(201, 82);
            this.comboJenisKelamin.Name = "comboJenisKelamin";
            this.comboJenisKelamin.Size = new System.Drawing.Size(200, 24);
            this.comboJenisKelamin.TabIndex = 2;
            // 
            // txtPekerjaan
            // 
            this.txtPekerjaan.Location = new System.Drawing.Point(201, 166);
            this.txtPekerjaan.Name = "txtPekerjaan";
            this.txtPekerjaan.Size = new System.Drawing.Size(200, 22);
            this.txtPekerjaan.TabIndex = 1;
            // 
            // label7
            // 
            this.label7.AutoSize = true;
            this.label7.Location = new System.Drawing.Point(24, 169);
            this.label7.Name = "label7";
            this.label7.Size = new System.Drawing.Size(69, 16);
            this.label7.TabIndex = 0;
            this.label7.Text = "Pekerjaan";
            // 
            // label6
            // 
            this.label6.AutoSize = true;
            this.label6.Location = new System.Drawing.Point(24, 141);
            this.label6.Name = "label6";
            this.label6.Size = new System.Drawing.Size(39, 16);
            this.label6.TabIndex = 0;
            this.label6.Text = "Umur";
            // 
            // label5
            // 
            this.label5.AutoSize = true;
            this.label5.Location = new System.Drawing.Point(24, 113);
            this.label5.Name = "label5";
            this.label5.Size = new System.Drawing.Size(147, 16);
            this.label5.TabIndex = 0;
            this.label5.Text = "Tempat / Tanggal Lahir";
            // 
            // label4
            // 
            this.label4.AutoSize = true;
            this.label4.Location = new System.Drawing.Point(24, 85);
            this.label4.Name = "label4";
            this.label4.Size = new System.Drawing.Size(90, 16);
            this.label4.TabIndex = 0;
            this.label4.Text = "Jenis Kelamin";
            // 
            // txtNamaPasien
            // 
            this.txtNamaPasien.Location = new System.Drawing.Point(201, 54);
            this.txtNamaPasien.Name = "txtNamaPasien";
            this.txtNamaPasien.Size = new System.Drawing.Size(200, 22);
            this.txtNamaPasien.TabIndex = 1;
            // 
            // label3
            // 
            this.label3.AutoSize = true;
            this.label3.Location = new System.Drawing.Point(24, 57);
            this.label3.Name = "label3";
            this.label3.Size = new System.Drawing.Size(89, 16);
            this.label3.TabIndex = 0;
            this.label3.Text = "Nama Pasien";
            // 
            // txtNoPasien
            // 
            this.txtNoPasien.Enabled = false;
            this.txtNoPasien.Location = new System.Drawing.Point(201, 26);
            this.txtNoPasien.Name = "txtNoPasien";
            this.txtNoPasien.Size = new System.Drawing.Size(200, 22);
            this.txtNoPasien.TabIndex = 1;
            // 
            // label2
            // 
            this.label2.AutoSize = true;
            this.label2.Location = new System.Drawing.Point(24, 29);
            this.label2.Name = "label2";
            this.label2.Size = new System.Drawing.Size(70, 16);
            this.label2.TabIndex = 0;
            this.label2.Text = "No Pasien";
            // 
            // groupBox2
            // 
            this.groupBox2.Controls.Add(this.numKodePos);
            this.groupBox2.Controls.Add(this.comboKelurahan);
            this.groupBox2.Controls.Add(this.label11);
            this.groupBox2.Controls.Add(this.comboKecamatan);
            this.groupBox2.Controls.Add(this.label10);
            this.groupBox2.Controls.Add(this.comboKabupaten);
            this.groupBox2.Controls.Add(this.label9);
            this.groupBox2.Controls.Add(this.label12);
            this.groupBox2.Controls.Add(this.comboPropinsi);
            this.groupBox2.Controls.Add(this.label13);
            this.groupBox2.Controls.Add(this.txtAlamat);
            this.groupBox2.Controls.Add(this.label16);
            this.groupBox2.Controls.Add(this.txtEmail);
            this.groupBox2.Controls.Add(this.label14);
            this.groupBox2.Controls.Add(this.txtTelepon);
            this.groupBox2.Controls.Add(this.label15);
            this.groupBox2.Location = new System.Drawing.Point(476, 92);
            this.groupBox2.Name = "groupBox2";
            this.groupBox2.Size = new System.Drawing.Size(431, 319);
            this.groupBox2.TabIndex = 1;
            this.groupBox2.TabStop = false;
            this.groupBox2.Text = "Kontak Pasien";
            // 
            // numKodePos
            // 
            this.numKodePos.Location = new System.Drawing.Point(201, 202);
            this.numKodePos.Maximum = new decimal(new int[] {
            999999999,
            0,
            0,
            0});
            this.numKodePos.Name = "numKodePos";
            this.numKodePos.Size = new System.Drawing.Size(200, 22);
            this.numKodePos.TabIndex = 4;
            // 
            // comboKelurahan
            // 
            this.comboKelurahan.DisplayMember = "RegionName";
            this.comboKelurahan.FormattingEnabled = true;
            this.comboKelurahan.Location = new System.Drawing.Point(201, 172);
            this.comboKelurahan.Name = "comboKelurahan";
            this.comboKelurahan.Size = new System.Drawing.Size(200, 24);
            this.comboKelurahan.TabIndex = 2;
            this.comboKelurahan.ValueMember = "RegionCode";
            this.comboKelurahan.SelectedIndexChanged += new System.EventHandler(this.comboKelurahan_SelectedIndexChanged);
            // 
            // label11
            // 
            this.label11.AutoSize = true;
            this.label11.Location = new System.Drawing.Point(24, 175);
            this.label11.Name = "label11";
            this.label11.Size = new System.Drawing.Size(67, 16);
            this.label11.TabIndex = 0;
            this.label11.Text = "Kelurahan";
            // 
            // comboKecamatan
            // 
            this.comboKecamatan.DisplayMember = "RegionName";
            this.comboKecamatan.FormattingEnabled = true;
            this.comboKecamatan.Location = new System.Drawing.Point(201, 142);
            this.comboKecamatan.Name = "comboKecamatan";
            this.comboKecamatan.Size = new System.Drawing.Size(200, 24);
            this.comboKecamatan.TabIndex = 2;
            this.comboKecamatan.ValueMember = "RegionCode";
            this.comboKecamatan.SelectedIndexChanged += new System.EventHandler(this.comboKecamatan_SelectedIndexChanged);
            // 
            // label10
            // 
            this.label10.AutoSize = true;
            this.label10.Location = new System.Drawing.Point(24, 145);
            this.label10.Name = "label10";
            this.label10.Size = new System.Drawing.Size(75, 16);
            this.label10.TabIndex = 0;
            this.label10.Text = "Kecamatan";
            // 
            // comboKabupaten
            // 
            this.comboKabupaten.DisplayMember = "RegionName";
            this.comboKabupaten.FormattingEnabled = true;
            this.comboKabupaten.Location = new System.Drawing.Point(201, 112);
            this.comboKabupaten.Name = "comboKabupaten";
            this.comboKabupaten.Size = new System.Drawing.Size(200, 24);
            this.comboKabupaten.TabIndex = 2;
            this.comboKabupaten.ValueMember = "RegionCode";
            this.comboKabupaten.SelectedIndexChanged += new System.EventHandler(this.comboKabupaten_SelectedIndexChanged);
            // 
            // label9
            // 
            this.label9.AutoSize = true;
            this.label9.Location = new System.Drawing.Point(24, 115);
            this.label9.Name = "label9";
            this.label9.Size = new System.Drawing.Size(72, 16);
            this.label9.TabIndex = 0;
            this.label9.Text = "Kabupaten";
            // 
            // label12
            // 
            this.label12.AutoSize = true;
            this.label12.Location = new System.Drawing.Point(24, 204);
            this.label12.Name = "label12";
            this.label12.Size = new System.Drawing.Size(66, 16);
            this.label12.TabIndex = 0;
            this.label12.Text = "Kode Pos";
            // 
            // comboPropinsi
            // 
            this.comboPropinsi.DisplayMember = "RegionName";
            this.comboPropinsi.FormattingEnabled = true;
            this.comboPropinsi.Location = new System.Drawing.Point(201, 82);
            this.comboPropinsi.Name = "comboPropinsi";
            this.comboPropinsi.Size = new System.Drawing.Size(200, 24);
            this.comboPropinsi.TabIndex = 2;
            this.comboPropinsi.ValueMember = "RegionCode";
            this.comboPropinsi.SelectedIndexChanged += new System.EventHandler(this.comboProvinsi_SelectedIndexChanged);
            this.comboPropinsi.TextUpdate += new System.EventHandler(this.comboProvinsi_SelectedIndexChanged);
            // 
            // label13
            // 
            this.label13.AutoSize = true;
            this.label13.Location = new System.Drawing.Point(24, 85);
            this.label13.Name = "label13";
            this.label13.Size = new System.Drawing.Size(56, 16);
            this.label13.TabIndex = 0;
            this.label13.Text = "Propinsi";
            // 
            // txtAlamat
            // 
            this.txtAlamat.Location = new System.Drawing.Point(201, 230);
            this.txtAlamat.Multiline = true;
            this.txtAlamat.Name = "txtAlamat";
            this.txtAlamat.Size = new System.Drawing.Size(200, 70);
            this.txtAlamat.TabIndex = 1;
            // 
            // label16
            // 
            this.label16.AutoSize = true;
            this.label16.Location = new System.Drawing.Point(24, 233);
            this.label16.Name = "label16";
            this.label16.Size = new System.Drawing.Size(49, 16);
            this.label16.TabIndex = 0;
            this.label16.Text = "Alamat";
            // 
            // txtEmail
            // 
            this.txtEmail.Location = new System.Drawing.Point(201, 54);
            this.txtEmail.Name = "txtEmail";
            this.txtEmail.Size = new System.Drawing.Size(200, 22);
            this.txtEmail.TabIndex = 1;
            // 
            // label14
            // 
            this.label14.AutoSize = true;
            this.label14.Location = new System.Drawing.Point(24, 57);
            this.label14.Name = "label14";
            this.label14.Size = new System.Drawing.Size(41, 16);
            this.label14.TabIndex = 0;
            this.label14.Text = "Email";
            // 
            // txtTelepon
            // 
            this.txtTelepon.Location = new System.Drawing.Point(201, 26);
            this.txtTelepon.Name = "txtTelepon";
            this.txtTelepon.Size = new System.Drawing.Size(200, 22);
            this.txtTelepon.TabIndex = 1;
            // 
            // label15
            // 
            this.label15.AutoSize = true;
            this.label15.Location = new System.Drawing.Point(24, 29);
            this.label15.Name = "label15";
            this.label15.Size = new System.Drawing.Size(58, 16);
            this.label15.TabIndex = 0;
            this.label15.Text = "Telepon";
            // 
            // txtCari
            // 
            this.txtCari.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right)));
            this.txtCari.Location = new System.Drawing.Point(852, 496);
            this.txtCari.Name = "txtCari";
            this.txtCari.Size = new System.Drawing.Size(215, 22);
            this.txtCari.TabIndex = 48;
            this.txtCari.TextChanged += new System.EventHandler(this.txtCari_TextChanged);
            // 
            // btnBersihkan
            // 
            this.btnBersihkan.BackColor = System.Drawing.Color.RoyalBlue;
            this.btnBersihkan.FlatAppearance.BorderSize = 0;
            this.btnBersihkan.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnBersihkan.ForeColor = System.Drawing.SystemColors.ButtonFace;
            this.btnBersihkan.Location = new System.Drawing.Point(863, 426);
            this.btnBersihkan.Margin = new System.Windows.Forms.Padding(3, 2, 3, 2);
            this.btnBersihkan.Name = "btnBersihkan";
            this.btnBersihkan.Size = new System.Drawing.Size(91, 30);
            this.btnBersihkan.TabIndex = 47;
            this.btnBersihkan.Text = "Bersihkan";
            this.btnBersihkan.UseVisualStyleBackColor = false;
            this.btnBersihkan.Click += new System.EventHandler(this.button1_Click);
            // 
            // btnTambah
            // 
            this.btnTambah.BackColor = System.Drawing.Color.RoyalBlue;
            this.btnTambah.FlatAppearance.BorderSize = 0;
            this.btnTambah.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnTambah.ForeColor = System.Drawing.SystemColors.ButtonFace;
            this.btnTambah.Location = new System.Drawing.Point(476, 426);
            this.btnTambah.Margin = new System.Windows.Forms.Padding(3, 2, 3, 2);
            this.btnTambah.Name = "btnTambah";
            this.btnTambah.Size = new System.Drawing.Size(91, 30);
            this.btnTambah.TabIndex = 46;
            this.btnTambah.Text = "Tambah";
            this.btnTambah.UseVisualStyleBackColor = false;
            this.btnTambah.Click += new System.EventHandler(this.btnTambah_Click);
            // 
            // btnKeluar
            // 
            this.btnKeluar.BackColor = System.Drawing.Color.IndianRed;
            this.btnKeluar.FlatAppearance.BorderSize = 0;
            this.btnKeluar.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnKeluar.ForeColor = System.Drawing.SystemColors.ButtonFace;
            this.btnKeluar.Location = new System.Drawing.Point(766, 426);
            this.btnKeluar.Margin = new System.Windows.Forms.Padding(3, 2, 3, 2);
            this.btnKeluar.Name = "btnKeluar";
            this.btnKeluar.Size = new System.Drawing.Size(91, 30);
            this.btnKeluar.TabIndex = 43;
            this.btnKeluar.Text = "Keluar";
            this.btnKeluar.UseVisualStyleBackColor = false;
            this.btnKeluar.Click += new System.EventHandler(this.btnKeluar_Click);
            // 
            // btnHapus
            // 
            this.btnHapus.BackColor = System.Drawing.Color.IndianRed;
            this.btnHapus.FlatAppearance.BorderSize = 0;
            this.btnHapus.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnHapus.ForeColor = System.Drawing.SystemColors.ButtonFace;
            this.btnHapus.Location = new System.Drawing.Point(669, 426);
            this.btnHapus.Margin = new System.Windows.Forms.Padding(3, 2, 3, 2);
            this.btnHapus.Name = "btnHapus";
            this.btnHapus.Size = new System.Drawing.Size(91, 30);
            this.btnHapus.TabIndex = 42;
            this.btnHapus.Text = "Hapus";
            this.btnHapus.UseVisualStyleBackColor = false;
            this.btnHapus.Click += new System.EventHandler(this.btnHapus_Click);
            // 
            // btnRefresh
            // 
            this.btnRefresh.BackColor = System.Drawing.Color.RoyalBlue;
            this.btnRefresh.FlatAppearance.BorderSize = 0;
            this.btnRefresh.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnRefresh.ForeColor = System.Drawing.SystemColors.ButtonFace;
            this.btnRefresh.Location = new System.Drawing.Point(12, 492);
            this.btnRefresh.Margin = new System.Windows.Forms.Padding(3, 2, 3, 2);
            this.btnRefresh.Name = "btnRefresh";
            this.btnRefresh.Size = new System.Drawing.Size(91, 30);
            this.btnRefresh.TabIndex = 45;
            this.btnRefresh.Text = "Refresh";
            this.btnRefresh.UseVisualStyleBackColor = false;
            this.btnRefresh.Click += new System.EventHandler(this.button2_Click);
            // 
            // btnEdit
            // 
            this.btnEdit.BackColor = System.Drawing.Color.LightSeaGreen;
            this.btnEdit.FlatAppearance.BorderSize = 0;
            this.btnEdit.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnEdit.ForeColor = System.Drawing.SystemColors.ButtonFace;
            this.btnEdit.Location = new System.Drawing.Point(572, 426);
            this.btnEdit.Margin = new System.Windows.Forms.Padding(3, 2, 3, 2);
            this.btnEdit.Name = "btnEdit";
            this.btnEdit.Size = new System.Drawing.Size(91, 30);
            this.btnEdit.TabIndex = 44;
            this.btnEdit.Text = "Edit";
            this.btnEdit.UseVisualStyleBackColor = false;
            this.btnEdit.Click += new System.EventHandler(this.btnEdit_Click);
            // 
            // dgvPasien
            // 
            this.dgvPasien.AllowUserToAddRows = false;
            this.dgvPasien.AllowUserToDeleteRows = false;
            this.dgvPasien.Anchor = ((System.Windows.Forms.AnchorStyles)((((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom) 
            | System.Windows.Forms.AnchorStyles.Left) 
            | System.Windows.Forms.AnchorStyles.Right)));
            this.dgvPasien.BackgroundColor = System.Drawing.Color.WhiteSmoke;
            this.dgvPasien.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dgvPasien.Columns.AddRange(new System.Windows.Forms.DataGridViewColumn[] {
            this.dgvPasienNomor,
            this.dgvPasienNamaPasien,
            this.dgvPasienJenisKelamin,
            this.dgvPasienTelepon,
            this.dgvPasienEmail,
            this.dgvPasienStatus,
            this.dgvPasienTTL,
            this.dgvPasienUmur,
            this.dgvPasienPekerjaan,
            this.dgvPasienPropinsi,
            this.dgvPasienKabupaten,
            this.dgvPasienKecamatan,
            this.dgvPasienKelurahan,
            this.dgvPasienKodePos,
            this.dgvPasienAlamat,
            this.dgvPasienCreatedAt,
            this.dgvPasienKodePropinsi,
            this.dgvPasienKodeKabupaten,
            this.dgvPasienKodeKecamatan,
            this.dgvPasienKodeKelurahan});
            this.dgvPasien.Location = new System.Drawing.Point(12, 540);
            this.dgvPasien.Name = "dgvPasien";
            this.dgvPasien.ReadOnly = true;
            this.dgvPasien.RowHeadersWidth = 51;
            this.dgvPasien.RowTemplate.Height = 24;
            this.dgvPasien.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;
            this.dgvPasien.Size = new System.Drawing.Size(1055, 283);
            this.dgvPasien.TabIndex = 49;
            this.dgvPasien.CellMouseClick += new System.Windows.Forms.DataGridViewCellMouseEventHandler(this.dgvPasien_CellMouseClick);
            // 
            // dgvPasienNomor
            // 
            this.dgvPasienNomor.HeaderText = "No";
            this.dgvPasienNomor.MinimumWidth = 6;
            this.dgvPasienNomor.Name = "dgvPasienNomor";
            this.dgvPasienNomor.ReadOnly = true;
            this.dgvPasienNomor.Width = 125;
            // 
            // dgvPasienNamaPasien
            // 
            this.dgvPasienNamaPasien.HeaderText = "Nama Pasien";
            this.dgvPasienNamaPasien.MinimumWidth = 6;
            this.dgvPasienNamaPasien.Name = "dgvPasienNamaPasien";
            this.dgvPasienNamaPasien.ReadOnly = true;
            this.dgvPasienNamaPasien.Width = 125;
            // 
            // dgvPasienJenisKelamin
            // 
            this.dgvPasienJenisKelamin.HeaderText = "Jenis Kelamin";
            this.dgvPasienJenisKelamin.MinimumWidth = 6;
            this.dgvPasienJenisKelamin.Name = "dgvPasienJenisKelamin";
            this.dgvPasienJenisKelamin.ReadOnly = true;
            this.dgvPasienJenisKelamin.Width = 125;
            // 
            // dgvPasienTelepon
            // 
            this.dgvPasienTelepon.HeaderText = "Telepon";
            this.dgvPasienTelepon.MinimumWidth = 6;
            this.dgvPasienTelepon.Name = "dgvPasienTelepon";
            this.dgvPasienTelepon.ReadOnly = true;
            this.dgvPasienTelepon.Width = 125;
            // 
            // dgvPasienEmail
            // 
            this.dgvPasienEmail.HeaderText = "Email";
            this.dgvPasienEmail.MinimumWidth = 6;
            this.dgvPasienEmail.Name = "dgvPasienEmail";
            this.dgvPasienEmail.ReadOnly = true;
            this.dgvPasienEmail.Width = 125;
            // 
            // dgvPasienStatus
            // 
            this.dgvPasienStatus.HeaderText = "Status";
            this.dgvPasienStatus.MinimumWidth = 6;
            this.dgvPasienStatus.Name = "dgvPasienStatus";
            this.dgvPasienStatus.ReadOnly = true;
            this.dgvPasienStatus.Width = 125;
            // 
            // dgvPasienTTL
            // 
            this.dgvPasienTTL.HeaderText = "Tanggal Lahir";
            this.dgvPasienTTL.MinimumWidth = 6;
            this.dgvPasienTTL.Name = "dgvPasienTTL";
            this.dgvPasienTTL.ReadOnly = true;
            this.dgvPasienTTL.Width = 125;
            // 
            // dgvPasienUmur
            // 
            this.dgvPasienUmur.HeaderText = "Umur";
            this.dgvPasienUmur.MinimumWidth = 6;
            this.dgvPasienUmur.Name = "dgvPasienUmur";
            this.dgvPasienUmur.ReadOnly = true;
            this.dgvPasienUmur.Width = 125;
            // 
            // dgvPasienPekerjaan
            // 
            this.dgvPasienPekerjaan.HeaderText = "Pekerjaan";
            this.dgvPasienPekerjaan.MinimumWidth = 6;
            this.dgvPasienPekerjaan.Name = "dgvPasienPekerjaan";
            this.dgvPasienPekerjaan.ReadOnly = true;
            this.dgvPasienPekerjaan.Width = 125;
            // 
            // dgvPasienPropinsi
            // 
            this.dgvPasienPropinsi.HeaderText = "Propinsi";
            this.dgvPasienPropinsi.MinimumWidth = 6;
            this.dgvPasienPropinsi.Name = "dgvPasienPropinsi";
            this.dgvPasienPropinsi.ReadOnly = true;
            this.dgvPasienPropinsi.Width = 125;
            // 
            // dgvPasienKabupaten
            // 
            this.dgvPasienKabupaten.HeaderText = "Kabupaten";
            this.dgvPasienKabupaten.MinimumWidth = 6;
            this.dgvPasienKabupaten.Name = "dgvPasienKabupaten";
            this.dgvPasienKabupaten.ReadOnly = true;
            this.dgvPasienKabupaten.Width = 125;
            // 
            // dgvPasienKecamatan
            // 
            this.dgvPasienKecamatan.HeaderText = "Kecamatan";
            this.dgvPasienKecamatan.MinimumWidth = 6;
            this.dgvPasienKecamatan.Name = "dgvPasienKecamatan";
            this.dgvPasienKecamatan.ReadOnly = true;
            this.dgvPasienKecamatan.Width = 125;
            // 
            // dgvPasienKelurahan
            // 
            this.dgvPasienKelurahan.HeaderText = "Kelurahan";
            this.dgvPasienKelurahan.MinimumWidth = 6;
            this.dgvPasienKelurahan.Name = "dgvPasienKelurahan";
            this.dgvPasienKelurahan.ReadOnly = true;
            this.dgvPasienKelurahan.Width = 125;
            // 
            // dgvPasienKodePos
            // 
            this.dgvPasienKodePos.HeaderText = "Kode Pos";
            this.dgvPasienKodePos.MinimumWidth = 6;
            this.dgvPasienKodePos.Name = "dgvPasienKodePos";
            this.dgvPasienKodePos.ReadOnly = true;
            this.dgvPasienKodePos.Width = 125;
            // 
            // dgvPasienAlamat
            // 
            this.dgvPasienAlamat.HeaderText = "Alamat";
            this.dgvPasienAlamat.MinimumWidth = 6;
            this.dgvPasienAlamat.Name = "dgvPasienAlamat";
            this.dgvPasienAlamat.ReadOnly = true;
            this.dgvPasienAlamat.Width = 125;
            // 
            // dgvPasienCreatedAt
            // 
            this.dgvPasienCreatedAt.HeaderText = "Tanggal Daftar";
            this.dgvPasienCreatedAt.MinimumWidth = 6;
            this.dgvPasienCreatedAt.Name = "dgvPasienCreatedAt";
            this.dgvPasienCreatedAt.ReadOnly = true;
            this.dgvPasienCreatedAt.Width = 125;
            // 
            // dgvPasienKodePropinsi
            // 
            this.dgvPasienKodePropinsi.HeaderText = "KodePropinsi";
            this.dgvPasienKodePropinsi.MinimumWidth = 6;
            this.dgvPasienKodePropinsi.Name = "dgvPasienKodePropinsi";
            this.dgvPasienKodePropinsi.ReadOnly = true;
            this.dgvPasienKodePropinsi.Visible = false;
            this.dgvPasienKodePropinsi.Width = 125;
            // 
            // dgvPasienKodeKabupaten
            // 
            this.dgvPasienKodeKabupaten.HeaderText = "KodeKabupaten";
            this.dgvPasienKodeKabupaten.MinimumWidth = 6;
            this.dgvPasienKodeKabupaten.Name = "dgvPasienKodeKabupaten";
            this.dgvPasienKodeKabupaten.ReadOnly = true;
            this.dgvPasienKodeKabupaten.Visible = false;
            this.dgvPasienKodeKabupaten.Width = 125;
            // 
            // dgvPasienKodeKecamatan
            // 
            this.dgvPasienKodeKecamatan.HeaderText = "KodeKecamatan";
            this.dgvPasienKodeKecamatan.MinimumWidth = 6;
            this.dgvPasienKodeKecamatan.Name = "dgvPasienKodeKecamatan";
            this.dgvPasienKodeKecamatan.ReadOnly = true;
            this.dgvPasienKodeKecamatan.Visible = false;
            this.dgvPasienKodeKecamatan.Width = 125;
            // 
            // dgvPasienKodeKelurahan
            // 
            this.dgvPasienKodeKelurahan.HeaderText = "KodeKelurahan";
            this.dgvPasienKodeKelurahan.MinimumWidth = 6;
            this.dgvPasienKodeKelurahan.Name = "dgvPasienKodeKelurahan";
            this.dgvPasienKodeKelurahan.ReadOnly = true;
            this.dgvPasienKodeKelurahan.Visible = false;
            this.dgvPasienKodeKelurahan.Width = 125;
            // 
            // PatientSettingDialog
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(8F, 16F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(1079, 835);
            this.Controls.Add(this.dgvPasien);
            this.Controls.Add(this.txtCari);
            this.Controls.Add(this.btnBersihkan);
            this.Controls.Add(this.btnTambah);
            this.Controls.Add(this.btnKeluar);
            this.Controls.Add(this.btnHapus);
            this.Controls.Add(this.btnRefresh);
            this.Controls.Add(this.btnEdit);
            this.Controls.Add(this.groupBox2);
            this.Controls.Add(this.groupBox1);
            this.Controls.Add(this.label1);
            this.Name = "PatientSettingDialog";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "Kelola Data Pasien";
            this.groupBox1.ResumeLayout(false);
            this.groupBox1.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.numUmur)).EndInit();
            this.groupBox2.ResumeLayout(false);
            this.groupBox2.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.numKodePos)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.dgvPasien)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.GroupBox groupBox1;
        private System.Windows.Forms.Label label2;
        private System.Windows.Forms.ComboBox comboJenisKelamin;
        private System.Windows.Forms.TextBox txtPekerjaan;
        private System.Windows.Forms.Label label7;
        private System.Windows.Forms.Label label6;
        private System.Windows.Forms.Label label5;
        private System.Windows.Forms.Label label4;
        private System.Windows.Forms.TextBox txtNamaPasien;
        private System.Windows.Forms.Label label3;
        private System.Windows.Forms.TextBox txtNoPasien;
        private System.Windows.Forms.NumericUpDown numUmur;
        private System.Windows.Forms.GroupBox groupBox2;
        private System.Windows.Forms.ComboBox comboPropinsi;
        private System.Windows.Forms.Label label13;
        private System.Windows.Forms.TextBox txtEmail;
        private System.Windows.Forms.Label label14;
        private System.Windows.Forms.TextBox txtTelepon;
        private System.Windows.Forms.Label label15;
        private System.Windows.Forms.NumericUpDown numKodePos;
        private System.Windows.Forms.ComboBox comboKelurahan;
        private System.Windows.Forms.Label label11;
        private System.Windows.Forms.ComboBox comboKecamatan;
        private System.Windows.Forms.Label label10;
        private System.Windows.Forms.ComboBox comboKabupaten;
        private System.Windows.Forms.Label label9;
        private System.Windows.Forms.Label label12;
        private System.Windows.Forms.TextBox txtAlamat;
        private System.Windows.Forms.Label label16;
        private System.Windows.Forms.TextBox txtCari;
        private System.Windows.Forms.Button btnBersihkan;
        private System.Windows.Forms.Button btnTambah;
        private System.Windows.Forms.Button btnKeluar;
        private System.Windows.Forms.Button btnHapus;
        private System.Windows.Forms.Button btnRefresh;
        private System.Windows.Forms.Button btnEdit;
        private System.Windows.Forms.DataGridView dgvPasien;
        private System.Windows.Forms.TextBox txtTTL;
        private System.Windows.Forms.DataGridViewTextBoxColumn dgvPasienNomor;
        private System.Windows.Forms.DataGridViewTextBoxColumn dgvPasienNamaPasien;
        private System.Windows.Forms.DataGridViewTextBoxColumn dgvPasienJenisKelamin;
        private System.Windows.Forms.DataGridViewTextBoxColumn dgvPasienTelepon;
        private System.Windows.Forms.DataGridViewTextBoxColumn dgvPasienEmail;
        private System.Windows.Forms.DataGridViewTextBoxColumn dgvPasienStatus;
        private System.Windows.Forms.DataGridViewTextBoxColumn dgvPasienTTL;
        private System.Windows.Forms.DataGridViewTextBoxColumn dgvPasienUmur;
        private System.Windows.Forms.DataGridViewTextBoxColumn dgvPasienPekerjaan;
        private System.Windows.Forms.DataGridViewTextBoxColumn dgvPasienPropinsi;
        private System.Windows.Forms.DataGridViewTextBoxColumn dgvPasienKabupaten;
        private System.Windows.Forms.DataGridViewTextBoxColumn dgvPasienKecamatan;
        private System.Windows.Forms.DataGridViewTextBoxColumn dgvPasienKelurahan;
        private System.Windows.Forms.DataGridViewTextBoxColumn dgvPasienKodePos;
        private System.Windows.Forms.DataGridViewTextBoxColumn dgvPasienAlamat;
        private System.Windows.Forms.DataGridViewTextBoxColumn dgvPasienCreatedAt;
        private System.Windows.Forms.DataGridViewTextBoxColumn dgvPasienKodePropinsi;
        private System.Windows.Forms.DataGridViewTextBoxColumn dgvPasienKodeKabupaten;
        private System.Windows.Forms.DataGridViewTextBoxColumn dgvPasienKodeKecamatan;
        private System.Windows.Forms.DataGridViewTextBoxColumn dgvPasienKodeKelurahan;
    }
}