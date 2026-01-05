namespace KlinikFrontEnd.FormDialog.Settings
{
    partial class MedicineSettingDialog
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
            this.txtKodeObat = new System.Windows.Forms.TextBox();
            this.label1 = new System.Windows.Forms.Label();
            this.label2 = new System.Windows.Forms.Label();
            this.txtNamaObat = new System.Windows.Forms.TextBox();
            this.label3 = new System.Windows.Forms.Label();
            this.label4 = new System.Windows.Forms.Label();
            this.label5 = new System.Windows.Forms.Label();
            this.label6 = new System.Windows.Forms.Label();
            this.numHargaBeli = new System.Windows.Forms.NumericUpDown();
            this.label7 = new System.Windows.Forms.Label();
            this.numHargaJual = new System.Windows.Forms.NumericUpDown();
            this.label8 = new System.Windows.Forms.Label();
            this.numStok = new System.Windows.Forms.NumericUpDown();
            this.label9 = new System.Windows.Forms.Label();
            this.txtKeterangan = new System.Windows.Forms.TextBox();
            this.btnHapus = new System.Windows.Forms.Button();
            this.btnEdit = new System.Windows.Forms.Button();
            this.btnTambah = new System.Windows.Forms.Button();
            this.btnKeluar = new System.Windows.Forms.Button();
            this.dgvObat = new System.Windows.Forms.DataGridView();
            this.txtCari = new System.Windows.Forms.TextBox();
            this.comboTipeObat = new System.Windows.Forms.ComboBox();
            this.comboSatuanObat = new System.Windows.Forms.ComboBox();
            this.dgvObatKode = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.dgvObatNama = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.dgvObatSatuan = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.dgvObatTipe = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.dgvObatStok = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.dgvObatHargaBeli = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.dgvObatHargaJual = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.dgvObatKeterangan = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.button1 = new System.Windows.Forms.Button();
            this.button2 = new System.Windows.Forms.Button();
            this.linkLabel1 = new System.Windows.Forms.LinkLabel();
            this.linkLabel2 = new System.Windows.Forms.LinkLabel();
            ((System.ComponentModel.ISupportInitialize)(this.numHargaBeli)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.numHargaJual)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.numStok)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.dgvObat)).BeginInit();
            this.SuspendLayout();
            // 
            // txtKodeObat
            // 
            this.txtKodeObat.Enabled = false;
            this.txtKodeObat.Location = new System.Drawing.Point(147, 80);
            this.txtKodeObat.Name = "txtKodeObat";
            this.txtKodeObat.Size = new System.Drawing.Size(100, 22);
            this.txtKodeObat.TabIndex = 0;
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.Location = new System.Drawing.Point(12, 83);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(39, 16);
            this.label1.TabIndex = 1;
            this.label1.Text = "Kode";
            // 
            // label2
            // 
            this.label2.Dock = System.Windows.Forms.DockStyle.Top;
            this.label2.Font = new System.Drawing.Font("Microsoft Sans Serif", 16.2F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label2.Location = new System.Drawing.Point(0, 0);
            this.label2.Name = "label2";
            this.label2.Size = new System.Drawing.Size(1055, 62);
            this.label2.TabIndex = 2;
            this.label2.Text = "KELOLA DATA OBAT";
            this.label2.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // txtNamaObat
            // 
            this.txtNamaObat.Location = new System.Drawing.Point(147, 108);
            this.txtNamaObat.Name = "txtNamaObat";
            this.txtNamaObat.Size = new System.Drawing.Size(326, 22);
            this.txtNamaObat.TabIndex = 0;
            // 
            // label3
            // 
            this.label3.AutoSize = true;
            this.label3.Location = new System.Drawing.Point(12, 111);
            this.label3.Name = "label3";
            this.label3.Size = new System.Drawing.Size(76, 16);
            this.label3.TabIndex = 1;
            this.label3.Text = "Nama Obat";
            // 
            // label4
            // 
            this.label4.AutoSize = true;
            this.label4.Location = new System.Drawing.Point(12, 139);
            this.label4.Name = "label4";
            this.label4.Size = new System.Drawing.Size(35, 16);
            this.label4.TabIndex = 1;
            this.label4.Text = "Tipe";
            // 
            // label5
            // 
            this.label5.AutoSize = true;
            this.label5.Location = new System.Drawing.Point(12, 167);
            this.label5.Name = "label5";
            this.label5.Size = new System.Drawing.Size(49, 16);
            this.label5.TabIndex = 1;
            this.label5.Text = "Satuan";
            // 
            // label6
            // 
            this.label6.AutoSize = true;
            this.label6.Location = new System.Drawing.Point(12, 197);
            this.label6.Name = "label6";
            this.label6.Size = new System.Drawing.Size(71, 16);
            this.label6.TabIndex = 1;
            this.label6.Text = "Harga Beli";
            // 
            // numHargaBeli
            // 
            this.numHargaBeli.DecimalPlaces = 2;
            this.numHargaBeli.Location = new System.Drawing.Point(147, 194);
            this.numHargaBeli.Maximum = new decimal(new int[] {
            999999,
            0,
            0,
            0});
            this.numHargaBeli.Name = "numHargaBeli";
            this.numHargaBeli.Size = new System.Drawing.Size(136, 22);
            this.numHargaBeli.TabIndex = 4;
            // 
            // label7
            // 
            this.label7.AutoSize = true;
            this.label7.Location = new System.Drawing.Point(12, 225);
            this.label7.Name = "label7";
            this.label7.Size = new System.Drawing.Size(73, 16);
            this.label7.TabIndex = 1;
            this.label7.Text = "Harga Jual";
            // 
            // numHargaJual
            // 
            this.numHargaJual.DecimalPlaces = 2;
            this.numHargaJual.Location = new System.Drawing.Point(147, 222);
            this.numHargaJual.Maximum = new decimal(new int[] {
            999999,
            0,
            0,
            0});
            this.numHargaJual.Name = "numHargaJual";
            this.numHargaJual.Size = new System.Drawing.Size(136, 22);
            this.numHargaJual.TabIndex = 4;
            // 
            // label8
            // 
            this.label8.AutoSize = true;
            this.label8.Location = new System.Drawing.Point(12, 253);
            this.label8.Name = "label8";
            this.label8.Size = new System.Drawing.Size(34, 16);
            this.label8.TabIndex = 1;
            this.label8.Text = "Stok";
            // 
            // numStok
            // 
            this.numStok.DecimalPlaces = 2;
            this.numStok.Location = new System.Drawing.Point(147, 250);
            this.numStok.Maximum = new decimal(new int[] {
            999999,
            0,
            0,
            0});
            this.numStok.Name = "numStok";
            this.numStok.Size = new System.Drawing.Size(136, 22);
            this.numStok.TabIndex = 4;
            // 
            // label9
            // 
            this.label9.AutoSize = true;
            this.label9.Location = new System.Drawing.Point(12, 281);
            this.label9.Name = "label9";
            this.label9.Size = new System.Drawing.Size(76, 16);
            this.label9.TabIndex = 1;
            this.label9.Text = "Keterangan";
            // 
            // txtKeterangan
            // 
            this.txtKeterangan.Location = new System.Drawing.Point(147, 278);
            this.txtKeterangan.Multiline = true;
            this.txtKeterangan.Name = "txtKeterangan";
            this.txtKeterangan.Size = new System.Drawing.Size(326, 72);
            this.txtKeterangan.TabIndex = 5;
            // 
            // btnHapus
            // 
            this.btnHapus.BackColor = System.Drawing.Color.IndianRed;
            this.btnHapus.FlatAppearance.BorderSize = 0;
            this.btnHapus.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnHapus.ForeColor = System.Drawing.SystemColors.ButtonFace;
            this.btnHapus.Location = new System.Drawing.Point(702, 320);
            this.btnHapus.Margin = new System.Windows.Forms.Padding(3, 2, 3, 2);
            this.btnHapus.Name = "btnHapus";
            this.btnHapus.Size = new System.Drawing.Size(91, 30);
            this.btnHapus.TabIndex = 9;
            this.btnHapus.Text = "Hapus";
            this.btnHapus.UseVisualStyleBackColor = false;
            this.btnHapus.Click += new System.EventHandler(this.btnHapus_Click);
            // 
            // btnEdit
            // 
            this.btnEdit.BackColor = System.Drawing.Color.LightSeaGreen;
            this.btnEdit.FlatAppearance.BorderSize = 0;
            this.btnEdit.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnEdit.ForeColor = System.Drawing.SystemColors.ButtonFace;
            this.btnEdit.Location = new System.Drawing.Point(605, 320);
            this.btnEdit.Margin = new System.Windows.Forms.Padding(3, 2, 3, 2);
            this.btnEdit.Name = "btnEdit";
            this.btnEdit.Size = new System.Drawing.Size(91, 30);
            this.btnEdit.TabIndex = 10;
            this.btnEdit.Text = "Edit";
            this.btnEdit.UseVisualStyleBackColor = false;
            this.btnEdit.Click += new System.EventHandler(this.btnEdit_Click);
            // 
            // btnTambah
            // 
            this.btnTambah.BackColor = System.Drawing.Color.RoyalBlue;
            this.btnTambah.FlatAppearance.BorderSize = 0;
            this.btnTambah.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnTambah.ForeColor = System.Drawing.SystemColors.ButtonFace;
            this.btnTambah.Location = new System.Drawing.Point(509, 320);
            this.btnTambah.Margin = new System.Windows.Forms.Padding(3, 2, 3, 2);
            this.btnTambah.Name = "btnTambah";
            this.btnTambah.Size = new System.Drawing.Size(91, 30);
            this.btnTambah.TabIndex = 15;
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
            this.btnKeluar.Location = new System.Drawing.Point(799, 320);
            this.btnKeluar.Margin = new System.Windows.Forms.Padding(3, 2, 3, 2);
            this.btnKeluar.Name = "btnKeluar";
            this.btnKeluar.Size = new System.Drawing.Size(91, 30);
            this.btnKeluar.TabIndex = 9;
            this.btnKeluar.Text = "Keluar";
            this.btnKeluar.UseVisualStyleBackColor = false;
            this.btnKeluar.Click += new System.EventHandler(this.btnKeluar_Click);
            // 
            // dgvObat
            // 
            this.dgvObat.AllowUserToAddRows = false;
            this.dgvObat.AllowUserToDeleteRows = false;
            this.dgvObat.Anchor = ((System.Windows.Forms.AnchorStyles)((((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom) 
            | System.Windows.Forms.AnchorStyles.Left) 
            | System.Windows.Forms.AnchorStyles.Right)));
            this.dgvObat.BackgroundColor = System.Drawing.SystemColors.ButtonFace;
            this.dgvObat.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dgvObat.Columns.AddRange(new System.Windows.Forms.DataGridViewColumn[] {
            this.dgvObatKode,
            this.dgvObatNama,
            this.dgvObatSatuan,
            this.dgvObatTipe,
            this.dgvObatStok,
            this.dgvObatHargaBeli,
            this.dgvObatHargaJual,
            this.dgvObatKeterangan});
            this.dgvObat.Location = new System.Drawing.Point(15, 428);
            this.dgvObat.Name = "dgvObat";
            this.dgvObat.ReadOnly = true;
            this.dgvObat.RowHeadersWidth = 51;
            this.dgvObat.RowTemplate.Height = 24;
            this.dgvObat.Size = new System.Drawing.Size(1028, 295);
            this.dgvObat.TabIndex = 16;
            this.dgvObat.CellMouseClick += new System.Windows.Forms.DataGridViewCellMouseEventHandler(this.dgvObat_CellMouseClick);
            // 
            // txtCari
            // 
            this.txtCari.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right)));
            this.txtCari.Location = new System.Drawing.Point(828, 401);
            this.txtCari.Name = "txtCari";
            this.txtCari.Size = new System.Drawing.Size(215, 22);
            this.txtCari.TabIndex = 17;
            this.txtCari.TextChanged += new System.EventHandler(this.txtCari_TextChanged);
            // 
            // comboTipeObat
            // 
            this.comboTipeObat.FormattingEnabled = true;
            this.comboTipeObat.Location = new System.Drawing.Point(147, 136);
            this.comboTipeObat.Name = "comboTipeObat";
            this.comboTipeObat.Size = new System.Drawing.Size(326, 24);
            this.comboTipeObat.TabIndex = 18;
            // 
            // comboSatuanObat
            // 
            this.comboSatuanObat.FormattingEnabled = true;
            this.comboSatuanObat.Location = new System.Drawing.Point(147, 166);
            this.comboSatuanObat.Name = "comboSatuanObat";
            this.comboSatuanObat.Size = new System.Drawing.Size(326, 24);
            this.comboSatuanObat.TabIndex = 18;
            // 
            // dgvObatKode
            // 
            this.dgvObatKode.AutoSizeMode = System.Windows.Forms.DataGridViewAutoSizeColumnMode.Fill;
            this.dgvObatKode.HeaderText = "Kode";
            this.dgvObatKode.MinimumWidth = 6;
            this.dgvObatKode.Name = "dgvObatKode";
            this.dgvObatKode.ReadOnly = true;
            // 
            // dgvObatNama
            // 
            this.dgvObatNama.AutoSizeMode = System.Windows.Forms.DataGridViewAutoSizeColumnMode.Fill;
            this.dgvObatNama.FillWeight = 150F;
            this.dgvObatNama.HeaderText = "Nama";
            this.dgvObatNama.MinimumWidth = 6;
            this.dgvObatNama.Name = "dgvObatNama";
            this.dgvObatNama.ReadOnly = true;
            // 
            // dgvObatSatuan
            // 
            this.dgvObatSatuan.AutoSizeMode = System.Windows.Forms.DataGridViewAutoSizeColumnMode.Fill;
            this.dgvObatSatuan.HeaderText = "Satuan";
            this.dgvObatSatuan.MinimumWidth = 6;
            this.dgvObatSatuan.Name = "dgvObatSatuan";
            this.dgvObatSatuan.ReadOnly = true;
            // 
            // dgvObatTipe
            // 
            this.dgvObatTipe.AutoSizeMode = System.Windows.Forms.DataGridViewAutoSizeColumnMode.Fill;
            this.dgvObatTipe.HeaderText = "Tipe";
            this.dgvObatTipe.MinimumWidth = 6;
            this.dgvObatTipe.Name = "dgvObatTipe";
            this.dgvObatTipe.ReadOnly = true;
            // 
            // dgvObatStok
            // 
            this.dgvObatStok.AutoSizeMode = System.Windows.Forms.DataGridViewAutoSizeColumnMode.Fill;
            this.dgvObatStok.HeaderText = "Stok";
            this.dgvObatStok.MinimumWidth = 6;
            this.dgvObatStok.Name = "dgvObatStok";
            this.dgvObatStok.ReadOnly = true;
            // 
            // dgvObatHargaBeli
            // 
            this.dgvObatHargaBeli.AutoSizeMode = System.Windows.Forms.DataGridViewAutoSizeColumnMode.Fill;
            this.dgvObatHargaBeli.HeaderText = "Harga Beli";
            this.dgvObatHargaBeli.MinimumWidth = 6;
            this.dgvObatHargaBeli.Name = "dgvObatHargaBeli";
            this.dgvObatHargaBeli.ReadOnly = true;
            // 
            // dgvObatHargaJual
            // 
            this.dgvObatHargaJual.AutoSizeMode = System.Windows.Forms.DataGridViewAutoSizeColumnMode.Fill;
            this.dgvObatHargaJual.HeaderText = "Harga Jual";
            this.dgvObatHargaJual.MinimumWidth = 6;
            this.dgvObatHargaJual.Name = "dgvObatHargaJual";
            this.dgvObatHargaJual.ReadOnly = true;
            // 
            // dgvObatKeterangan
            // 
            this.dgvObatKeterangan.AutoSizeMode = System.Windows.Forms.DataGridViewAutoSizeColumnMode.Fill;
            this.dgvObatKeterangan.FillWeight = 200F;
            this.dgvObatKeterangan.HeaderText = "Keterangan";
            this.dgvObatKeterangan.MinimumWidth = 6;
            this.dgvObatKeterangan.Name = "dgvObatKeterangan";
            this.dgvObatKeterangan.ReadOnly = true;
            // 
            // button1
            // 
            this.button1.BackColor = System.Drawing.Color.RoyalBlue;
            this.button1.FlatAppearance.BorderSize = 0;
            this.button1.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.button1.ForeColor = System.Drawing.SystemColors.ButtonFace;
            this.button1.Location = new System.Drawing.Point(952, 320);
            this.button1.Margin = new System.Windows.Forms.Padding(3, 2, 3, 2);
            this.button1.Name = "button1";
            this.button1.Size = new System.Drawing.Size(91, 30);
            this.button1.TabIndex = 15;
            this.button1.Text = "Bersihkan";
            this.button1.UseVisualStyleBackColor = false;
            this.button1.Click += new System.EventHandler(this.button1_Click);
            // 
            // button2
            // 
            this.button2.BackColor = System.Drawing.Color.RoyalBlue;
            this.button2.FlatAppearance.BorderSize = 0;
            this.button2.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.button2.ForeColor = System.Drawing.SystemColors.ButtonFace;
            this.button2.Location = new System.Drawing.Point(15, 393);
            this.button2.Margin = new System.Windows.Forms.Padding(3, 2, 3, 2);
            this.button2.Name = "button2";
            this.button2.Size = new System.Drawing.Size(91, 30);
            this.button2.TabIndex = 15;
            this.button2.Text = "Refresh";
            this.button2.UseVisualStyleBackColor = false;
            this.button2.Click += new System.EventHandler(this.button2_Click);
            // 
            // linkLabel1
            // 
            this.linkLabel1.AutoSize = true;
            this.linkLabel1.Location = new System.Drawing.Point(479, 139);
            this.linkLabel1.Name = "linkLabel1";
            this.linkLabel1.Size = new System.Drawing.Size(102, 16);
            this.linkLabel1.TabIndex = 19;
            this.linkLabel1.TabStop = true;
            this.linkLabel1.Text = "Kelola tipe Obat";
            this.linkLabel1.LinkClicked += new System.Windows.Forms.LinkLabelLinkClickedEventHandler(this.linkLabel1_LinkClicked);
            // 
            // linkLabel2
            // 
            this.linkLabel2.AutoSize = true;
            this.linkLabel2.Location = new System.Drawing.Point(479, 169);
            this.linkLabel2.Name = "linkLabel2";
            this.linkLabel2.Size = new System.Drawing.Size(118, 16);
            this.linkLabel2.TabIndex = 20;
            this.linkLabel2.TabStop = true;
            this.linkLabel2.Text = "Kelola satuan obat";
            this.linkLabel2.LinkClicked += new System.Windows.Forms.LinkLabelLinkClickedEventHandler(this.linkLabel2_LinkClicked);
            // 
            // MedicineSettingDialog
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(8F, 16F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(1055, 735);
            this.Controls.Add(this.linkLabel2);
            this.Controls.Add(this.linkLabel1);
            this.Controls.Add(this.comboSatuanObat);
            this.Controls.Add(this.comboTipeObat);
            this.Controls.Add(this.txtCari);
            this.Controls.Add(this.dgvObat);
            this.Controls.Add(this.button2);
            this.Controls.Add(this.button1);
            this.Controls.Add(this.btnTambah);
            this.Controls.Add(this.btnKeluar);
            this.Controls.Add(this.btnHapus);
            this.Controls.Add(this.btnEdit);
            this.Controls.Add(this.txtKeterangan);
            this.Controls.Add(this.numStok);
            this.Controls.Add(this.numHargaJual);
            this.Controls.Add(this.label9);
            this.Controls.Add(this.numHargaBeli);
            this.Controls.Add(this.label8);
            this.Controls.Add(this.label7);
            this.Controls.Add(this.label6);
            this.Controls.Add(this.label2);
            this.Controls.Add(this.label5);
            this.Controls.Add(this.label4);
            this.Controls.Add(this.label3);
            this.Controls.Add(this.label1);
            this.Controls.Add(this.txtNamaObat);
            this.Controls.Add(this.txtKodeObat);
            this.Name = "MedicineSettingDialog";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "Kelola Obat";
            ((System.ComponentModel.ISupportInitialize)(this.numHargaBeli)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.numHargaJual)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.numStok)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.dgvObat)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.TextBox txtKodeObat;
        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.Label label2;
        private System.Windows.Forms.TextBox txtNamaObat;
        private System.Windows.Forms.Label label3;
        private System.Windows.Forms.Label label4;
        private System.Windows.Forms.Label label5;
        private System.Windows.Forms.Label label6;
        private System.Windows.Forms.NumericUpDown numHargaBeli;
        private System.Windows.Forms.Label label7;
        private System.Windows.Forms.NumericUpDown numHargaJual;
        private System.Windows.Forms.Label label8;
        private System.Windows.Forms.NumericUpDown numStok;
        private System.Windows.Forms.Label label9;
        private System.Windows.Forms.TextBox txtKeterangan;
        private System.Windows.Forms.Button btnHapus;
        private System.Windows.Forms.Button btnEdit;
        private System.Windows.Forms.Button btnTambah;
        private System.Windows.Forms.Button btnKeluar;
        private System.Windows.Forms.DataGridView dgvObat;
        private System.Windows.Forms.TextBox txtCari;
        private System.Windows.Forms.ComboBox comboTipeObat;
        private System.Windows.Forms.ComboBox comboSatuanObat;
        private System.Windows.Forms.DataGridViewTextBoxColumn dgvObatKode;
        private System.Windows.Forms.DataGridViewTextBoxColumn dgvObatNama;
        private System.Windows.Forms.DataGridViewTextBoxColumn dgvObatSatuan;
        private System.Windows.Forms.DataGridViewTextBoxColumn dgvObatTipe;
        private System.Windows.Forms.DataGridViewTextBoxColumn dgvObatStok;
        private System.Windows.Forms.DataGridViewTextBoxColumn dgvObatHargaBeli;
        private System.Windows.Forms.DataGridViewTextBoxColumn dgvObatHargaJual;
        private System.Windows.Forms.DataGridViewTextBoxColumn dgvObatKeterangan;
        private System.Windows.Forms.Button button1;
        private System.Windows.Forms.Button button2;
        private System.Windows.Forms.LinkLabel linkLabel1;
        private System.Windows.Forms.LinkLabel linkLabel2;
    }
}