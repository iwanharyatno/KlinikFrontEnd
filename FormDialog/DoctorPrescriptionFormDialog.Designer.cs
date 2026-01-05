namespace KlinikFrontEnd.FormDialog
{
    partial class DoctorPrescriptionFormDialog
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
            this.groupBox1 = new System.Windows.Forms.GroupBox();
            this.txtRegisterKeluhanAwal = new System.Windows.Forms.TextBox();
            this.label14 = new System.Windows.Forms.Label();
            this.txtDiagnosaAkhir = new System.Windows.Forms.TextBox();
            this.txtKeluhanTambahan = new System.Windows.Forms.TextBox();
            this.label2 = new System.Windows.Forms.Label();
            this.label1 = new System.Windows.Forms.Label();
            this.label4 = new System.Windows.Forms.Label();
            this.groupBox2 = new System.Windows.Forms.GroupBox();
            this.txtNamaObat = new System.Windows.Forms.TextBox();
            this.txtAturanPakai = new System.Windows.Forms.TextBox();
            this.label8 = new System.Windows.Forms.Label();
            this.numKuantitas = new System.Windows.Forms.NumericUpDown();
            this.label6 = new System.Windows.Forms.Label();
            this.txtTotal = new System.Windows.Forms.TextBox();
            this.label7 = new System.Windows.Forms.Label();
            this.txtHarga = new System.Windows.Forms.TextBox();
            this.label5 = new System.Windows.Forms.Label();
            this.label3 = new System.Windows.Forms.Label();
            this.btnOk = new System.Windows.Forms.Button();
            this.dgvPrescriptions = new System.Windows.Forms.DataGridView();
            this.dgvResepObatColumnKode = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.dgvResepObatColumnKodeObat = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.dgvResepObatColumnNamaObat = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.dgvResepObatColumnTipeObat = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.dgvResepObatColumnSatuan = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.dgvResepObatColumnHargaObat = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.dgvResepObatColumnKuantitas = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.dgvResepObatColumnTotal = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.dgvResepObatColumnAturanPakai = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.btnTambah = new System.Windows.Forms.Button();
            this.btnHapus = new System.Windows.Forms.Button();
            this.btnEdit = new System.Windows.Forms.Button();
            this.groupBox1.SuspendLayout();
            this.groupBox2.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.numKuantitas)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.dgvPrescriptions)).BeginInit();
            this.SuspendLayout();
            // 
            // groupBox1
            // 
            this.groupBox1.Controls.Add(this.txtRegisterKeluhanAwal);
            this.groupBox1.Controls.Add(this.label14);
            this.groupBox1.Controls.Add(this.txtDiagnosaAkhir);
            this.groupBox1.Controls.Add(this.txtKeluhanTambahan);
            this.groupBox1.Controls.Add(this.label2);
            this.groupBox1.Controls.Add(this.label1);
            this.groupBox1.Location = new System.Drawing.Point(24, 59);
            this.groupBox1.Margin = new System.Windows.Forms.Padding(2, 2, 2, 2);
            this.groupBox1.Name = "groupBox1";
            this.groupBox1.Padding = new System.Windows.Forms.Padding(2, 2, 2, 2);
            this.groupBox1.Size = new System.Drawing.Size(540, 258);
            this.groupBox1.TabIndex = 0;
            this.groupBox1.TabStop = false;
            this.groupBox1.Text = "Diagnosa";
            // 
            // txtRegisterKeluhanAwal
            // 
            this.txtRegisterKeluhanAwal.Location = new System.Drawing.Point(18, 41);
            this.txtRegisterKeluhanAwal.Margin = new System.Windows.Forms.Padding(2, 2, 2, 2);
            this.txtRegisterKeluhanAwal.Multiline = true;
            this.txtRegisterKeluhanAwal.Name = "txtRegisterKeluhanAwal";
            this.txtRegisterKeluhanAwal.ReadOnly = true;
            this.txtRegisterKeluhanAwal.Size = new System.Drawing.Size(210, 83);
            this.txtRegisterKeluhanAwal.TabIndex = 11;
            // 
            // label14
            // 
            this.label14.AutoSize = true;
            this.label14.Location = new System.Drawing.Point(16, 24);
            this.label14.Margin = new System.Windows.Forms.Padding(2, 0, 2, 0);
            this.label14.Name = "label14";
            this.label14.Size = new System.Drawing.Size(72, 13);
            this.label14.TabIndex = 10;
            this.label14.Text = "Keluhan Awal";
            // 
            // txtDiagnosaAkhir
            // 
            this.txtDiagnosaAkhir.Location = new System.Drawing.Point(250, 41);
            this.txtDiagnosaAkhir.Margin = new System.Windows.Forms.Padding(2, 2, 2, 2);
            this.txtDiagnosaAkhir.Multiline = true;
            this.txtDiagnosaAkhir.Name = "txtDiagnosaAkhir";
            this.txtDiagnosaAkhir.ReadOnly = true;
            this.txtDiagnosaAkhir.Size = new System.Drawing.Size(210, 83);
            this.txtDiagnosaAkhir.TabIndex = 8;
            // 
            // txtKeluhanTambahan
            // 
            this.txtKeluhanTambahan.Location = new System.Drawing.Point(18, 154);
            this.txtKeluhanTambahan.Margin = new System.Windows.Forms.Padding(2, 2, 2, 2);
            this.txtKeluhanTambahan.Multiline = true;
            this.txtKeluhanTambahan.Name = "txtKeluhanTambahan";
            this.txtKeluhanTambahan.ReadOnly = true;
            this.txtKeluhanTambahan.Size = new System.Drawing.Size(210, 83);
            this.txtKeluhanTambahan.TabIndex = 9;
            // 
            // label2
            // 
            this.label2.AutoSize = true;
            this.label2.Location = new System.Drawing.Point(248, 24);
            this.label2.Margin = new System.Windows.Forms.Padding(2, 0, 2, 0);
            this.label2.Name = "label2";
            this.label2.Size = new System.Drawing.Size(79, 13);
            this.label2.TabIndex = 6;
            this.label2.Text = "Diagnosa Akhir";
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.Location = new System.Drawing.Point(16, 136);
            this.label1.Margin = new System.Windows.Forms.Padding(2, 0, 2, 0);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(100, 13);
            this.label1.TabIndex = 7;
            this.label1.Text = "Keluhan Tambahan";
            // 
            // label4
            // 
            this.label4.AutoSize = true;
            this.label4.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label4.Location = new System.Drawing.Point(20, 19);
            this.label4.Margin = new System.Windows.Forms.Padding(2, 0, 2, 0);
            this.label4.Name = "label4";
            this.label4.Size = new System.Drawing.Size(95, 20);
            this.label4.TabIndex = 11;
            this.label4.Text = "Resep Obat";
            // 
            // groupBox2
            // 
            this.groupBox2.Controls.Add(this.txtNamaObat);
            this.groupBox2.Controls.Add(this.txtAturanPakai);
            this.groupBox2.Controls.Add(this.label8);
            this.groupBox2.Controls.Add(this.numKuantitas);
            this.groupBox2.Controls.Add(this.label6);
            this.groupBox2.Controls.Add(this.txtTotal);
            this.groupBox2.Controls.Add(this.label7);
            this.groupBox2.Controls.Add(this.txtHarga);
            this.groupBox2.Controls.Add(this.label5);
            this.groupBox2.Controls.Add(this.label3);
            this.groupBox2.Location = new System.Drawing.Point(24, 335);
            this.groupBox2.Margin = new System.Windows.Forms.Padding(2, 2, 2, 2);
            this.groupBox2.Name = "groupBox2";
            this.groupBox2.Padding = new System.Windows.Forms.Padding(2, 2, 2, 2);
            this.groupBox2.Size = new System.Drawing.Size(540, 128);
            this.groupBox2.TabIndex = 12;
            this.groupBox2.TabStop = false;
            this.groupBox2.Text = "Resep";
            // 
            // txtNamaObat
            // 
            this.txtNamaObat.AutoCompleteMode = System.Windows.Forms.AutoCompleteMode.SuggestAppend;
            this.txtNamaObat.AutoCompleteSource = System.Windows.Forms.AutoCompleteSource.CustomSource;
            this.txtNamaObat.Location = new System.Drawing.Point(111, 25);
            this.txtNamaObat.Margin = new System.Windows.Forms.Padding(2, 2, 2, 2);
            this.txtNamaObat.Name = "txtNamaObat";
            this.txtNamaObat.Size = new System.Drawing.Size(138, 20);
            this.txtNamaObat.TabIndex = 6;
            this.txtNamaObat.TextChanged += new System.EventHandler(this.txtNamaObat_TextChanged);
            // 
            // txtAturanPakai
            // 
            this.txtAturanPakai.Location = new System.Drawing.Point(294, 50);
            this.txtAturanPakai.Margin = new System.Windows.Forms.Padding(2, 2, 2, 2);
            this.txtAturanPakai.Multiline = true;
            this.txtAturanPakai.Name = "txtAturanPakai";
            this.txtAturanPakai.Size = new System.Drawing.Size(224, 64);
            this.txtAturanPakai.TabIndex = 5;
            // 
            // label8
            // 
            this.label8.AutoSize = true;
            this.label8.Location = new System.Drawing.Point(292, 27);
            this.label8.Margin = new System.Windows.Forms.Padding(2, 0, 2, 0);
            this.label8.Name = "label8";
            this.label8.Size = new System.Drawing.Size(68, 13);
            this.label8.TabIndex = 4;
            this.label8.Text = "Aturan Pakai";
            // 
            // numKuantitas
            // 
            this.numKuantitas.Location = new System.Drawing.Point(111, 72);
            this.numKuantitas.Margin = new System.Windows.Forms.Padding(2, 2, 2, 2);
            this.numKuantitas.Name = "numKuantitas";
            this.numKuantitas.Size = new System.Drawing.Size(66, 20);
            this.numKuantitas.TabIndex = 3;
            this.numKuantitas.ValueChanged += new System.EventHandler(this.numKuantitas_ValueChanged);
            // 
            // label6
            // 
            this.label6.AutoSize = true;
            this.label6.Location = new System.Drawing.Point(16, 75);
            this.label6.Margin = new System.Windows.Forms.Padding(2, 0, 2, 0);
            this.label6.Name = "label6";
            this.label6.Size = new System.Drawing.Size(51, 13);
            this.label6.TabIndex = 0;
            this.label6.Text = "Kuantitas";
            // 
            // txtTotal
            // 
            this.txtTotal.Location = new System.Drawing.Point(111, 95);
            this.txtTotal.Margin = new System.Windows.Forms.Padding(2, 2, 2, 2);
            this.txtTotal.Name = "txtTotal";
            this.txtTotal.ReadOnly = true;
            this.txtTotal.Size = new System.Drawing.Size(103, 20);
            this.txtTotal.TabIndex = 2;
            // 
            // label7
            // 
            this.label7.AutoSize = true;
            this.label7.Location = new System.Drawing.Point(16, 98);
            this.label7.Margin = new System.Windows.Forms.Padding(2, 0, 2, 0);
            this.label7.Name = "label7";
            this.label7.Size = new System.Drawing.Size(31, 13);
            this.label7.TabIndex = 0;
            this.label7.Text = "Total";
            // 
            // txtHarga
            // 
            this.txtHarga.Location = new System.Drawing.Point(111, 50);
            this.txtHarga.Margin = new System.Windows.Forms.Padding(2, 2, 2, 2);
            this.txtHarga.Name = "txtHarga";
            this.txtHarga.ReadOnly = true;
            this.txtHarga.Size = new System.Drawing.Size(103, 20);
            this.txtHarga.TabIndex = 2;
            // 
            // label5
            // 
            this.label5.AutoSize = true;
            this.label5.Location = new System.Drawing.Point(16, 52);
            this.label5.Margin = new System.Windows.Forms.Padding(2, 0, 2, 0);
            this.label5.Name = "label5";
            this.label5.Size = new System.Drawing.Size(36, 13);
            this.label5.TabIndex = 0;
            this.label5.Text = "Harga";
            // 
            // label3
            // 
            this.label3.AutoSize = true;
            this.label3.Location = new System.Drawing.Point(16, 28);
            this.label3.Margin = new System.Windows.Forms.Padding(2, 0, 2, 0);
            this.label3.Name = "label3";
            this.label3.Size = new System.Drawing.Size(30, 13);
            this.label3.TabIndex = 0;
            this.label3.Text = "Obat";
            // 
            // btnOk
            // 
            this.btnOk.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Right)));
            this.btnOk.BackColor = System.Drawing.Color.RoyalBlue;
            this.btnOk.FlatAppearance.BorderSize = 0;
            this.btnOk.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnOk.ForeColor = System.Drawing.SystemColors.ButtonFace;
            this.btnOk.Location = new System.Drawing.Point(664, 689);
            this.btnOk.Margin = new System.Windows.Forms.Padding(2, 2, 2, 2);
            this.btnOk.Name = "btnOk";
            this.btnOk.Size = new System.Drawing.Size(68, 24);
            this.btnOk.TabIndex = 14;
            this.btnOk.Text = "OK";
            this.btnOk.UseVisualStyleBackColor = false;
            this.btnOk.Click += new System.EventHandler(this.btnOk_Click);
            // 
            // dgvPrescriptions
            // 
            this.dgvPrescriptions.AllowUserToAddRows = false;
            this.dgvPrescriptions.AllowUserToDeleteRows = false;
            this.dgvPrescriptions.Anchor = ((System.Windows.Forms.AnchorStyles)((((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom) 
            | System.Windows.Forms.AnchorStyles.Left) 
            | System.Windows.Forms.AnchorStyles.Right)));
            this.dgvPrescriptions.BackgroundColor = System.Drawing.SystemColors.ButtonFace;
            this.dgvPrescriptions.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dgvPrescriptions.Columns.AddRange(new System.Windows.Forms.DataGridViewColumn[] {
            this.dgvResepObatColumnKode,
            this.dgvResepObatColumnKodeObat,
            this.dgvResepObatColumnNamaObat,
            this.dgvResepObatColumnTipeObat,
            this.dgvResepObatColumnSatuan,
            this.dgvResepObatColumnHargaObat,
            this.dgvResepObatColumnKuantitas,
            this.dgvResepObatColumnTotal,
            this.dgvResepObatColumnAturanPakai});
            this.dgvPrescriptions.Location = new System.Drawing.Point(24, 517);
            this.dgvPrescriptions.Margin = new System.Windows.Forms.Padding(2, 2, 2, 2);
            this.dgvPrescriptions.Name = "dgvPrescriptions";
            this.dgvPrescriptions.ReadOnly = true;
            this.dgvPrescriptions.RowHeadersWidth = 51;
            this.dgvPrescriptions.RowTemplate.Height = 24;
            this.dgvPrescriptions.Size = new System.Drawing.Size(708, 155);
            this.dgvPrescriptions.TabIndex = 15;
            this.dgvPrescriptions.CellClick += new System.Windows.Forms.DataGridViewCellEventHandler(this.dgvPrescriptions_CellClick);
            // 
            // dgvResepObatColumnKode
            // 
            this.dgvResepObatColumnKode.HeaderText = "Kode";
            this.dgvResepObatColumnKode.MinimumWidth = 6;
            this.dgvResepObatColumnKode.Name = "dgvResepObatColumnKode";
            this.dgvResepObatColumnKode.ReadOnly = true;
            this.dgvResepObatColumnKode.Visible = false;
            this.dgvResepObatColumnKode.Width = 125;
            // 
            // dgvResepObatColumnKodeObat
            // 
            this.dgvResepObatColumnKodeObat.AutoSizeMode = System.Windows.Forms.DataGridViewAutoSizeColumnMode.Fill;
            this.dgvResepObatColumnKodeObat.HeaderText = "KodeObat";
            this.dgvResepObatColumnKodeObat.MinimumWidth = 6;
            this.dgvResepObatColumnKodeObat.Name = "dgvResepObatColumnKodeObat";
            this.dgvResepObatColumnKodeObat.ReadOnly = true;
            this.dgvResepObatColumnKodeObat.Visible = false;
            // 
            // dgvResepObatColumnNamaObat
            // 
            this.dgvResepObatColumnNamaObat.AutoSizeMode = System.Windows.Forms.DataGridViewAutoSizeColumnMode.Fill;
            this.dgvResepObatColumnNamaObat.HeaderText = "Nama Obat";
            this.dgvResepObatColumnNamaObat.MinimumWidth = 6;
            this.dgvResepObatColumnNamaObat.Name = "dgvResepObatColumnNamaObat";
            this.dgvResepObatColumnNamaObat.ReadOnly = true;
            // 
            // dgvResepObatColumnTipeObat
            // 
            this.dgvResepObatColumnTipeObat.AutoSizeMode = System.Windows.Forms.DataGridViewAutoSizeColumnMode.Fill;
            this.dgvResepObatColumnTipeObat.HeaderText = "Tipe";
            this.dgvResepObatColumnTipeObat.MinimumWidth = 6;
            this.dgvResepObatColumnTipeObat.Name = "dgvResepObatColumnTipeObat";
            this.dgvResepObatColumnTipeObat.ReadOnly = true;
            // 
            // dgvResepObatColumnSatuan
            // 
            this.dgvResepObatColumnSatuan.AutoSizeMode = System.Windows.Forms.DataGridViewAutoSizeColumnMode.Fill;
            this.dgvResepObatColumnSatuan.HeaderText = "Satuan Obat";
            this.dgvResepObatColumnSatuan.MinimumWidth = 6;
            this.dgvResepObatColumnSatuan.Name = "dgvResepObatColumnSatuan";
            this.dgvResepObatColumnSatuan.ReadOnly = true;
            // 
            // dgvResepObatColumnHargaObat
            // 
            this.dgvResepObatColumnHargaObat.AutoSizeMode = System.Windows.Forms.DataGridViewAutoSizeColumnMode.Fill;
            this.dgvResepObatColumnHargaObat.HeaderText = "Harga";
            this.dgvResepObatColumnHargaObat.MinimumWidth = 6;
            this.dgvResepObatColumnHargaObat.Name = "dgvResepObatColumnHargaObat";
            this.dgvResepObatColumnHargaObat.ReadOnly = true;
            // 
            // dgvResepObatColumnKuantitas
            // 
            this.dgvResepObatColumnKuantitas.AutoSizeMode = System.Windows.Forms.DataGridViewAutoSizeColumnMode.Fill;
            this.dgvResepObatColumnKuantitas.HeaderText = "Jumlah";
            this.dgvResepObatColumnKuantitas.MinimumWidth = 6;
            this.dgvResepObatColumnKuantitas.Name = "dgvResepObatColumnKuantitas";
            this.dgvResepObatColumnKuantitas.ReadOnly = true;
            // 
            // dgvResepObatColumnTotal
            // 
            this.dgvResepObatColumnTotal.AutoSizeMode = System.Windows.Forms.DataGridViewAutoSizeColumnMode.Fill;
            this.dgvResepObatColumnTotal.HeaderText = "Total";
            this.dgvResepObatColumnTotal.MinimumWidth = 6;
            this.dgvResepObatColumnTotal.Name = "dgvResepObatColumnTotal";
            this.dgvResepObatColumnTotal.ReadOnly = true;
            // 
            // dgvResepObatColumnAturanPakai
            // 
            this.dgvResepObatColumnAturanPakai.AutoSizeMode = System.Windows.Forms.DataGridViewAutoSizeColumnMode.Fill;
            this.dgvResepObatColumnAturanPakai.FillWeight = 200F;
            this.dgvResepObatColumnAturanPakai.HeaderText = "Aturan Pakai";
            this.dgvResepObatColumnAturanPakai.MinimumWidth = 6;
            this.dgvResepObatColumnAturanPakai.Name = "dgvResepObatColumnAturanPakai";
            this.dgvResepObatColumnAturanPakai.ReadOnly = true;
            // 
            // btnTambah
            // 
            this.btnTambah.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Right)));
            this.btnTambah.BackColor = System.Drawing.Color.RoyalBlue;
            this.btnTambah.FlatAppearance.BorderSize = 0;
            this.btnTambah.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnTambah.ForeColor = System.Drawing.SystemColors.ButtonFace;
            this.btnTambah.Location = new System.Drawing.Point(664, 488);
            this.btnTambah.Margin = new System.Windows.Forms.Padding(2, 2, 2, 2);
            this.btnTambah.Name = "btnTambah";
            this.btnTambah.Size = new System.Drawing.Size(68, 24);
            this.btnTambah.TabIndex = 14;
            this.btnTambah.Text = "Tambah";
            this.btnTambah.UseVisualStyleBackColor = false;
            this.btnTambah.Click += new System.EventHandler(this.btnPendaftaranTambah_Click);
            // 
            // btnHapus
            // 
            this.btnHapus.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Right)));
            this.btnHapus.BackColor = System.Drawing.Color.IndianRed;
            this.btnHapus.FlatAppearance.BorderSize = 0;
            this.btnHapus.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnHapus.ForeColor = System.Drawing.SystemColors.ButtonFace;
            this.btnHapus.Location = new System.Drawing.Point(519, 488);
            this.btnHapus.Margin = new System.Windows.Forms.Padding(2, 2, 2, 2);
            this.btnHapus.Name = "btnHapus";
            this.btnHapus.Size = new System.Drawing.Size(68, 24);
            this.btnHapus.TabIndex = 16;
            this.btnHapus.Text = "Hapus";
            this.btnHapus.UseVisualStyleBackColor = false;
            this.btnHapus.Click += new System.EventHandler(this.btnHapus_Click);
            // 
            // btnEdit
            // 
            this.btnEdit.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Right)));
            this.btnEdit.BackColor = System.Drawing.Color.LightSeaGreen;
            this.btnEdit.FlatAppearance.BorderSize = 0;
            this.btnEdit.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnEdit.ForeColor = System.Drawing.SystemColors.ButtonFace;
            this.btnEdit.Location = new System.Drawing.Point(591, 488);
            this.btnEdit.Margin = new System.Windows.Forms.Padding(2, 2, 2, 2);
            this.btnEdit.Name = "btnEdit";
            this.btnEdit.Size = new System.Drawing.Size(68, 24);
            this.btnEdit.TabIndex = 17;
            this.btnEdit.Text = "Edit";
            this.btnEdit.UseVisualStyleBackColor = false;
            this.btnEdit.Click += new System.EventHandler(this.btnEdit_Click);
            // 
            // DoctorPrescriptionFormDialog
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(750, 730);
            this.Controls.Add(this.btnHapus);
            this.Controls.Add(this.btnEdit);
            this.Controls.Add(this.dgvPrescriptions);
            this.Controls.Add(this.btnTambah);
            this.Controls.Add(this.btnOk);
            this.Controls.Add(this.groupBox2);
            this.Controls.Add(this.label4);
            this.Controls.Add(this.groupBox1);
            this.Margin = new System.Windows.Forms.Padding(2, 2, 2, 2);
            this.Name = "DoctorPrescriptionFormDialog";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "Resep Obat";
            this.groupBox1.ResumeLayout(false);
            this.groupBox1.PerformLayout();
            this.groupBox2.ResumeLayout(false);
            this.groupBox2.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.numKuantitas)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.dgvPrescriptions)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.GroupBox groupBox1;
        private System.Windows.Forms.Label label4;
        private System.Windows.Forms.TextBox txtDiagnosaAkhir;
        private System.Windows.Forms.TextBox txtKeluhanTambahan;
        private System.Windows.Forms.Label label2;
        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.TextBox txtRegisterKeluhanAwal;
        private System.Windows.Forms.Label label14;
        private System.Windows.Forms.GroupBox groupBox2;
        private System.Windows.Forms.Label label3;
        private System.Windows.Forms.TextBox txtHarga;
        private System.Windows.Forms.Label label5;
        private System.Windows.Forms.NumericUpDown numKuantitas;
        private System.Windows.Forms.Label label6;
        private System.Windows.Forms.TextBox txtTotal;
        private System.Windows.Forms.Label label7;
        private System.Windows.Forms.Label label8;
        private System.Windows.Forms.TextBox txtAturanPakai;
        private System.Windows.Forms.Button btnOk;
        private System.Windows.Forms.DataGridView dgvPrescriptions;
        private System.Windows.Forms.DataGridViewTextBoxColumn dgvResepObatColumnKode;
        private System.Windows.Forms.DataGridViewTextBoxColumn dgvResepObatColumnKodeObat;
        private System.Windows.Forms.DataGridViewTextBoxColumn dgvResepObatColumnNamaObat;
        private System.Windows.Forms.DataGridViewTextBoxColumn dgvResepObatColumnTipeObat;
        private System.Windows.Forms.DataGridViewTextBoxColumn dgvResepObatColumnSatuan;
        private System.Windows.Forms.DataGridViewTextBoxColumn dgvResepObatColumnHargaObat;
        private System.Windows.Forms.DataGridViewTextBoxColumn dgvResepObatColumnKuantitas;
        private System.Windows.Forms.DataGridViewTextBoxColumn dgvResepObatColumnTotal;
        private System.Windows.Forms.DataGridViewTextBoxColumn dgvResepObatColumnAturanPakai;
        private System.Windows.Forms.Button btnTambah;
        private System.Windows.Forms.Button btnHapus;
        private System.Windows.Forms.Button btnEdit;
        private System.Windows.Forms.TextBox txtNamaObat;
    }
}