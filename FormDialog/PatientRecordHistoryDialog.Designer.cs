namespace KlinikFrontEnd.FormDialog
{
    partial class PatientRecordHistoryDialog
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
            this.label2 = new System.Windows.Forms.Label();
            this.label3 = new System.Windows.Forms.Label();
            this.dgvAsessmentHistory = new System.Windows.Forms.DataGridView();
            this.dgvAdvancedAssesementColumnKode = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.dgvAdvancedAssesementColumnStatus = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.dgvAdvancedAssesementColumnNoPasien = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.dgvAdvancedAssesementColumnNoAntrian = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.dgvAdvancedAssesementColumnNamaPasien = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.dgvAdvancedAssesementColumnTinggiBadan = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.dgvAdvancedAssesementColumnBeratBadan = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.dgvAdvancedAssesementColumnDenyutNadi = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.dgvAdvancedAssesementColumnSuhuTubuh = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.dgvAdvancedAssesementColumnTekananDarah = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.dgvAdvancedAssesementColumnRatePernafasan = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.dgvAdvancedAssesementColumnKeluhanAwal = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.dgvAdvancedAssesementColumnKeluhanTambahan = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.dgvAdvancedAssesementColumnDiagnosaAkhir = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.dataGridViewTextBoxColumn11 = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.lblNamaPasien = new System.Windows.Forms.Label();
            this.lblAlamat = new System.Windows.Forms.Label();
            this.label4 = new System.Windows.Forms.Label();
            this.dgvPrescriptionPayments = new System.Windows.Forms.DataGridView();
            this.dgvResepObatColumnKode = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.dgvResepObatColumnKodeObat = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.dgvResepObatColumnKodeRekamMedis = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.dgvResepObatColumnTanggalPeriksa = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.dgvResepObatColumnNamaObat = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.dgvResepObatColumnTipeObat = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.dgvResepObatColumnSatuan = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.dgvResepObatColumnHargaObat = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.dgvResepObatColumnKuantitas = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.dgvResepObatColumnTotal = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.dgvResepObatColumnAturanPakai = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.dgvResepObatColumnStatus = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.btnPaymentCek = new System.Windows.Forms.Button();
            ((System.ComponentModel.ISupportInitialize)(this.dgvAsessmentHistory)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.dgvPrescriptionPayments)).BeginInit();
            this.SuspendLayout();
            // 
            // label1
            // 
            this.label1.Dock = System.Windows.Forms.DockStyle.Top;
            this.label1.Font = new System.Drawing.Font("Microsoft Sans Serif", 13.8F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label1.Location = new System.Drawing.Point(0, 0);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(1317, 47);
            this.label1.TabIndex = 0;
            this.label1.Text = "Riwayat Pemeriksaan";
            this.label1.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // label2
            // 
            this.label2.AutoSize = true;
            this.label2.Location = new System.Drawing.Point(13, 62);
            this.label2.Name = "label2";
            this.label2.Size = new System.Drawing.Size(89, 16);
            this.label2.TabIndex = 2;
            this.label2.Text = "Nama Pasien";
            // 
            // label3
            // 
            this.label3.AutoSize = true;
            this.label3.Location = new System.Drawing.Point(13, 88);
            this.label3.Name = "label3";
            this.label3.Size = new System.Drawing.Size(49, 16);
            this.label3.TabIndex = 2;
            this.label3.Text = "Alamat";
            // 
            // dgvAsessmentHistory
            // 
            this.dgvAsessmentHistory.AllowUserToAddRows = false;
            this.dgvAsessmentHistory.AllowUserToDeleteRows = false;
            this.dgvAsessmentHistory.Anchor = ((System.Windows.Forms.AnchorStyles)((((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom) 
            | System.Windows.Forms.AnchorStyles.Left) 
            | System.Windows.Forms.AnchorStyles.Right)));
            this.dgvAsessmentHistory.BackgroundColor = System.Drawing.SystemColors.ButtonFace;
            this.dgvAsessmentHistory.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dgvAsessmentHistory.Columns.AddRange(new System.Windows.Forms.DataGridViewColumn[] {
            this.dgvAdvancedAssesementColumnKode,
            this.dgvAdvancedAssesementColumnStatus,
            this.dgvAdvancedAssesementColumnNoPasien,
            this.dgvAdvancedAssesementColumnNoAntrian,
            this.dgvAdvancedAssesementColumnNamaPasien,
            this.dgvAdvancedAssesementColumnTinggiBadan,
            this.dgvAdvancedAssesementColumnBeratBadan,
            this.dgvAdvancedAssesementColumnDenyutNadi,
            this.dgvAdvancedAssesementColumnSuhuTubuh,
            this.dgvAdvancedAssesementColumnTekananDarah,
            this.dgvAdvancedAssesementColumnRatePernafasan,
            this.dgvAdvancedAssesementColumnKeluhanAwal,
            this.dgvAdvancedAssesementColumnKeluhanTambahan,
            this.dgvAdvancedAssesementColumnDiagnosaAkhir,
            this.dataGridViewTextBoxColumn11});
            this.dgvAsessmentHistory.Location = new System.Drawing.Point(16, 129);
            this.dgvAsessmentHistory.Margin = new System.Windows.Forms.Padding(3, 2, 3, 2);
            this.dgvAsessmentHistory.Name = "dgvAsessmentHistory";
            this.dgvAsessmentHistory.ReadOnly = true;
            this.dgvAsessmentHistory.RowHeadersWidth = 51;
            this.dgvAsessmentHistory.RowTemplate.Height = 24;
            this.dgvAsessmentHistory.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;
            this.dgvAsessmentHistory.Size = new System.Drawing.Size(1289, 308);
            this.dgvAsessmentHistory.TabIndex = 11;
            this.dgvAsessmentHistory.SelectionChanged += new System.EventHandler(this.dgvAsessmentHistory_SelectionChanged);
            // 
            // dgvAdvancedAssesementColumnKode
            // 
            this.dgvAdvancedAssesementColumnKode.AutoSizeMode = System.Windows.Forms.DataGridViewAutoSizeColumnMode.Fill;
            this.dgvAdvancedAssesementColumnKode.HeaderText = "Kode";
            this.dgvAdvancedAssesementColumnKode.MinimumWidth = 6;
            this.dgvAdvancedAssesementColumnKode.Name = "dgvAdvancedAssesementColumnKode";
            this.dgvAdvancedAssesementColumnKode.ReadOnly = true;
            this.dgvAdvancedAssesementColumnKode.Visible = false;
            // 
            // dgvAdvancedAssesementColumnStatus
            // 
            this.dgvAdvancedAssesementColumnStatus.AutoSizeMode = System.Windows.Forms.DataGridViewAutoSizeColumnMode.Fill;
            this.dgvAdvancedAssesementColumnStatus.HeaderText = "Status";
            this.dgvAdvancedAssesementColumnStatus.MinimumWidth = 6;
            this.dgvAdvancedAssesementColumnStatus.Name = "dgvAdvancedAssesementColumnStatus";
            this.dgvAdvancedAssesementColumnStatus.ReadOnly = true;
            // 
            // dgvAdvancedAssesementColumnNoPasien
            // 
            this.dgvAdvancedAssesementColumnNoPasien.AutoSizeMode = System.Windows.Forms.DataGridViewAutoSizeColumnMode.Fill;
            this.dgvAdvancedAssesementColumnNoPasien.HeaderText = "No Pasien";
            this.dgvAdvancedAssesementColumnNoPasien.MinimumWidth = 6;
            this.dgvAdvancedAssesementColumnNoPasien.Name = "dgvAdvancedAssesementColumnNoPasien";
            this.dgvAdvancedAssesementColumnNoPasien.ReadOnly = true;
            // 
            // dgvAdvancedAssesementColumnNoAntrian
            // 
            this.dgvAdvancedAssesementColumnNoAntrian.AutoSizeMode = System.Windows.Forms.DataGridViewAutoSizeColumnMode.Fill;
            this.dgvAdvancedAssesementColumnNoAntrian.HeaderText = "No Antrian";
            this.dgvAdvancedAssesementColumnNoAntrian.MinimumWidth = 6;
            this.dgvAdvancedAssesementColumnNoAntrian.Name = "dgvAdvancedAssesementColumnNoAntrian";
            this.dgvAdvancedAssesementColumnNoAntrian.ReadOnly = true;
            // 
            // dgvAdvancedAssesementColumnNamaPasien
            // 
            this.dgvAdvancedAssesementColumnNamaPasien.AutoSizeMode = System.Windows.Forms.DataGridViewAutoSizeColumnMode.Fill;
            this.dgvAdvancedAssesementColumnNamaPasien.HeaderText = "Nama Pasien";
            this.dgvAdvancedAssesementColumnNamaPasien.MinimumWidth = 6;
            this.dgvAdvancedAssesementColumnNamaPasien.Name = "dgvAdvancedAssesementColumnNamaPasien";
            this.dgvAdvancedAssesementColumnNamaPasien.ReadOnly = true;
            // 
            // dgvAdvancedAssesementColumnTinggiBadan
            // 
            this.dgvAdvancedAssesementColumnTinggiBadan.AutoSizeMode = System.Windows.Forms.DataGridViewAutoSizeColumnMode.Fill;
            this.dgvAdvancedAssesementColumnTinggiBadan.HeaderText = "Tinggi Badan";
            this.dgvAdvancedAssesementColumnTinggiBadan.MinimumWidth = 6;
            this.dgvAdvancedAssesementColumnTinggiBadan.Name = "dgvAdvancedAssesementColumnTinggiBadan";
            this.dgvAdvancedAssesementColumnTinggiBadan.ReadOnly = true;
            // 
            // dgvAdvancedAssesementColumnBeratBadan
            // 
            this.dgvAdvancedAssesementColumnBeratBadan.AutoSizeMode = System.Windows.Forms.DataGridViewAutoSizeColumnMode.Fill;
            this.dgvAdvancedAssesementColumnBeratBadan.HeaderText = "Berat Badan";
            this.dgvAdvancedAssesementColumnBeratBadan.MinimumWidth = 6;
            this.dgvAdvancedAssesementColumnBeratBadan.Name = "dgvAdvancedAssesementColumnBeratBadan";
            this.dgvAdvancedAssesementColumnBeratBadan.ReadOnly = true;
            // 
            // dgvAdvancedAssesementColumnDenyutNadi
            // 
            this.dgvAdvancedAssesementColumnDenyutNadi.AutoSizeMode = System.Windows.Forms.DataGridViewAutoSizeColumnMode.Fill;
            this.dgvAdvancedAssesementColumnDenyutNadi.HeaderText = "Denyut Nadi";
            this.dgvAdvancedAssesementColumnDenyutNadi.MinimumWidth = 6;
            this.dgvAdvancedAssesementColumnDenyutNadi.Name = "dgvAdvancedAssesementColumnDenyutNadi";
            this.dgvAdvancedAssesementColumnDenyutNadi.ReadOnly = true;
            // 
            // dgvAdvancedAssesementColumnSuhuTubuh
            // 
            this.dgvAdvancedAssesementColumnSuhuTubuh.AutoSizeMode = System.Windows.Forms.DataGridViewAutoSizeColumnMode.Fill;
            this.dgvAdvancedAssesementColumnSuhuTubuh.HeaderText = "Suhu Tubuh";
            this.dgvAdvancedAssesementColumnSuhuTubuh.MinimumWidth = 6;
            this.dgvAdvancedAssesementColumnSuhuTubuh.Name = "dgvAdvancedAssesementColumnSuhuTubuh";
            this.dgvAdvancedAssesementColumnSuhuTubuh.ReadOnly = true;
            // 
            // dgvAdvancedAssesementColumnTekananDarah
            // 
            this.dgvAdvancedAssesementColumnTekananDarah.AutoSizeMode = System.Windows.Forms.DataGridViewAutoSizeColumnMode.Fill;
            this.dgvAdvancedAssesementColumnTekananDarah.HeaderText = "Tekanan Darah";
            this.dgvAdvancedAssesementColumnTekananDarah.MinimumWidth = 6;
            this.dgvAdvancedAssesementColumnTekananDarah.Name = "dgvAdvancedAssesementColumnTekananDarah";
            this.dgvAdvancedAssesementColumnTekananDarah.ReadOnly = true;
            // 
            // dgvAdvancedAssesementColumnRatePernafasan
            // 
            this.dgvAdvancedAssesementColumnRatePernafasan.AutoSizeMode = System.Windows.Forms.DataGridViewAutoSizeColumnMode.Fill;
            this.dgvAdvancedAssesementColumnRatePernafasan.HeaderText = "Rate Pernafasan";
            this.dgvAdvancedAssesementColumnRatePernafasan.MinimumWidth = 6;
            this.dgvAdvancedAssesementColumnRatePernafasan.Name = "dgvAdvancedAssesementColumnRatePernafasan";
            this.dgvAdvancedAssesementColumnRatePernafasan.ReadOnly = true;
            // 
            // dgvAdvancedAssesementColumnKeluhanAwal
            // 
            this.dgvAdvancedAssesementColumnKeluhanAwal.AutoSizeMode = System.Windows.Forms.DataGridViewAutoSizeColumnMode.Fill;
            this.dgvAdvancedAssesementColumnKeluhanAwal.FillWeight = 200F;
            this.dgvAdvancedAssesementColumnKeluhanAwal.HeaderText = "Keluhan Awal";
            this.dgvAdvancedAssesementColumnKeluhanAwal.MinimumWidth = 6;
            this.dgvAdvancedAssesementColumnKeluhanAwal.Name = "dgvAdvancedAssesementColumnKeluhanAwal";
            this.dgvAdvancedAssesementColumnKeluhanAwal.ReadOnly = true;
            // 
            // dgvAdvancedAssesementColumnKeluhanTambahan
            // 
            this.dgvAdvancedAssesementColumnKeluhanTambahan.AutoSizeMode = System.Windows.Forms.DataGridViewAutoSizeColumnMode.Fill;
            this.dgvAdvancedAssesementColumnKeluhanTambahan.FillWeight = 200F;
            this.dgvAdvancedAssesementColumnKeluhanTambahan.HeaderText = "Keluhan Tambahan";
            this.dgvAdvancedAssesementColumnKeluhanTambahan.MinimumWidth = 6;
            this.dgvAdvancedAssesementColumnKeluhanTambahan.Name = "dgvAdvancedAssesementColumnKeluhanTambahan";
            this.dgvAdvancedAssesementColumnKeluhanTambahan.ReadOnly = true;
            // 
            // dgvAdvancedAssesementColumnDiagnosaAkhir
            // 
            this.dgvAdvancedAssesementColumnDiagnosaAkhir.AutoSizeMode = System.Windows.Forms.DataGridViewAutoSizeColumnMode.Fill;
            this.dgvAdvancedAssesementColumnDiagnosaAkhir.HeaderText = "Diagnosa Akhir";
            this.dgvAdvancedAssesementColumnDiagnosaAkhir.MinimumWidth = 6;
            this.dgvAdvancedAssesementColumnDiagnosaAkhir.Name = "dgvAdvancedAssesementColumnDiagnosaAkhir";
            this.dgvAdvancedAssesementColumnDiagnosaAkhir.ReadOnly = true;
            // 
            // dataGridViewTextBoxColumn11
            // 
            this.dataGridViewTextBoxColumn11.AutoSizeMode = System.Windows.Forms.DataGridViewAutoSizeColumnMode.Fill;
            this.dataGridViewTextBoxColumn11.HeaderText = "Tanggal Periksa";
            this.dataGridViewTextBoxColumn11.MinimumWidth = 6;
            this.dataGridViewTextBoxColumn11.Name = "dataGridViewTextBoxColumn11";
            this.dataGridViewTextBoxColumn11.ReadOnly = true;
            // 
            // lblNamaPasien
            // 
            this.lblNamaPasien.AutoSize = true;
            this.lblNamaPasien.Location = new System.Drawing.Point(133, 62);
            this.lblNamaPasien.Name = "lblNamaPasien";
            this.lblNamaPasien.Size = new System.Drawing.Size(44, 16);
            this.lblNamaPasien.TabIndex = 12;
            this.lblNamaPasien.Text = "label4";
            // 
            // lblAlamat
            // 
            this.lblAlamat.AutoSize = true;
            this.lblAlamat.Location = new System.Drawing.Point(133, 88);
            this.lblAlamat.Name = "lblAlamat";
            this.lblAlamat.Size = new System.Drawing.Size(44, 16);
            this.lblAlamat.TabIndex = 12;
            this.lblAlamat.Text = "label4";
            // 
            // label4
            // 
            this.label4.AutoSize = true;
            this.label4.Location = new System.Drawing.Point(13, 453);
            this.label4.Name = "label4";
            this.label4.Size = new System.Drawing.Size(80, 16);
            this.label4.TabIndex = 13;
            this.label4.Text = "Resep Obat";
            // 
            // dgvPrescriptionPayments
            // 
            this.dgvPrescriptionPayments.AllowUserToAddRows = false;
            this.dgvPrescriptionPayments.AllowUserToDeleteRows = false;
            this.dgvPrescriptionPayments.Anchor = ((System.Windows.Forms.AnchorStyles)((((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom) 
            | System.Windows.Forms.AnchorStyles.Left) 
            | System.Windows.Forms.AnchorStyles.Right)));
            this.dgvPrescriptionPayments.BackgroundColor = System.Drawing.SystemColors.ButtonFace;
            this.dgvPrescriptionPayments.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dgvPrescriptionPayments.Columns.AddRange(new System.Windows.Forms.DataGridViewColumn[] {
            this.dgvResepObatColumnKode,
            this.dgvResepObatColumnKodeObat,
            this.dgvResepObatColumnKodeRekamMedis,
            this.dgvResepObatColumnTanggalPeriksa,
            this.dgvResepObatColumnNamaObat,
            this.dgvResepObatColumnTipeObat,
            this.dgvResepObatColumnSatuan,
            this.dgvResepObatColumnHargaObat,
            this.dgvResepObatColumnKuantitas,
            this.dgvResepObatColumnTotal,
            this.dgvResepObatColumnAturanPakai,
            this.dgvResepObatColumnStatus});
            this.dgvPrescriptionPayments.Location = new System.Drawing.Point(16, 481);
            this.dgvPrescriptionPayments.Name = "dgvPrescriptionPayments";
            this.dgvPrescriptionPayments.ReadOnly = true;
            this.dgvPrescriptionPayments.RowHeadersWidth = 51;
            this.dgvPrescriptionPayments.RowTemplate.Height = 24;
            this.dgvPrescriptionPayments.Size = new System.Drawing.Size(1289, 240);
            this.dgvPrescriptionPayments.TabIndex = 17;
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
            // dgvResepObatColumnKodeRekamMedis
            // 
            this.dgvResepObatColumnKodeRekamMedis.AutoSizeMode = System.Windows.Forms.DataGridViewAutoSizeColumnMode.Fill;
            this.dgvResepObatColumnKodeRekamMedis.HeaderText = "Kode Periksa";
            this.dgvResepObatColumnKodeRekamMedis.MinimumWidth = 6;
            this.dgvResepObatColumnKodeRekamMedis.Name = "dgvResepObatColumnKodeRekamMedis";
            this.dgvResepObatColumnKodeRekamMedis.ReadOnly = true;
            // 
            // dgvResepObatColumnTanggalPeriksa
            // 
            this.dgvResepObatColumnTanggalPeriksa.AutoSizeMode = System.Windows.Forms.DataGridViewAutoSizeColumnMode.Fill;
            this.dgvResepObatColumnTanggalPeriksa.HeaderText = "Tanggal Periksa";
            this.dgvResepObatColumnTanggalPeriksa.MinimumWidth = 6;
            this.dgvResepObatColumnTanggalPeriksa.Name = "dgvResepObatColumnTanggalPeriksa";
            this.dgvResepObatColumnTanggalPeriksa.ReadOnly = true;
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
            // dgvResepObatColumnStatus
            // 
            this.dgvResepObatColumnStatus.AutoSizeMode = System.Windows.Forms.DataGridViewAutoSizeColumnMode.Fill;
            this.dgvResepObatColumnStatus.HeaderText = "Status";
            this.dgvResepObatColumnStatus.MinimumWidth = 6;
            this.dgvResepObatColumnStatus.Name = "dgvResepObatColumnStatus";
            this.dgvResepObatColumnStatus.ReadOnly = true;
            // 
            // btnPaymentCek
            // 
            this.btnPaymentCek.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Left)));
            this.btnPaymentCek.BackColor = System.Drawing.Color.RoyalBlue;
            this.btnPaymentCek.FlatAppearance.BorderSize = 0;
            this.btnPaymentCek.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnPaymentCek.ForeColor = System.Drawing.SystemColors.ButtonFace;
            this.btnPaymentCek.Location = new System.Drawing.Point(1208, 446);
            this.btnPaymentCek.Margin = new System.Windows.Forms.Padding(3, 2, 3, 2);
            this.btnPaymentCek.Name = "btnPaymentCek";
            this.btnPaymentCek.Size = new System.Drawing.Size(97, 30);
            this.btnPaymentCek.TabIndex = 18;
            this.btnPaymentCek.Text = "Cek Obat";
            this.btnPaymentCek.UseVisualStyleBackColor = false;
            this.btnPaymentCek.Click += new System.EventHandler(this.btnPaymentCek_Click);
            // 
            // PatientRecordHistoryDialog
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(8F, 16F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(1317, 733);
            this.Controls.Add(this.btnPaymentCek);
            this.Controls.Add(this.dgvPrescriptionPayments);
            this.Controls.Add(this.label4);
            this.Controls.Add(this.lblAlamat);
            this.Controls.Add(this.lblNamaPasien);
            this.Controls.Add(this.dgvAsessmentHistory);
            this.Controls.Add(this.label3);
            this.Controls.Add(this.label2);
            this.Controls.Add(this.label1);
            this.Name = "PatientRecordHistoryDialog";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "Riwayat Pemeriksaan Pasien";
            ((System.ComponentModel.ISupportInitialize)(this.dgvAsessmentHistory)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.dgvPrescriptionPayments)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.Label label2;
        private System.Windows.Forms.Label label3;
        private System.Windows.Forms.DataGridView dgvAsessmentHistory;
        private System.Windows.Forms.DataGridViewTextBoxColumn dgvAdvancedAssesementColumnKode;
        private System.Windows.Forms.DataGridViewTextBoxColumn dgvAdvancedAssesementColumnStatus;
        private System.Windows.Forms.DataGridViewTextBoxColumn dgvAdvancedAssesementColumnNoPasien;
        private System.Windows.Forms.DataGridViewTextBoxColumn dgvAdvancedAssesementColumnNoAntrian;
        private System.Windows.Forms.DataGridViewTextBoxColumn dgvAdvancedAssesementColumnNamaPasien;
        private System.Windows.Forms.DataGridViewTextBoxColumn dgvAdvancedAssesementColumnTinggiBadan;
        private System.Windows.Forms.DataGridViewTextBoxColumn dgvAdvancedAssesementColumnBeratBadan;
        private System.Windows.Forms.DataGridViewTextBoxColumn dgvAdvancedAssesementColumnDenyutNadi;
        private System.Windows.Forms.DataGridViewTextBoxColumn dgvAdvancedAssesementColumnSuhuTubuh;
        private System.Windows.Forms.DataGridViewTextBoxColumn dgvAdvancedAssesementColumnTekananDarah;
        private System.Windows.Forms.DataGridViewTextBoxColumn dgvAdvancedAssesementColumnRatePernafasan;
        private System.Windows.Forms.DataGridViewTextBoxColumn dgvAdvancedAssesementColumnKeluhanAwal;
        private System.Windows.Forms.DataGridViewTextBoxColumn dgvAdvancedAssesementColumnKeluhanTambahan;
        private System.Windows.Forms.DataGridViewTextBoxColumn dgvAdvancedAssesementColumnDiagnosaAkhir;
        private System.Windows.Forms.DataGridViewTextBoxColumn dataGridViewTextBoxColumn11;
        private System.Windows.Forms.Label lblNamaPasien;
        private System.Windows.Forms.Label lblAlamat;
        private System.Windows.Forms.Label label4;
        private System.Windows.Forms.DataGridView dgvPrescriptionPayments;
        private System.Windows.Forms.DataGridViewTextBoxColumn dgvResepObatColumnKode;
        private System.Windows.Forms.DataGridViewTextBoxColumn dgvResepObatColumnKodeObat;
        private System.Windows.Forms.DataGridViewTextBoxColumn dgvResepObatColumnKodeRekamMedis;
        private System.Windows.Forms.DataGridViewTextBoxColumn dgvResepObatColumnTanggalPeriksa;
        private System.Windows.Forms.DataGridViewTextBoxColumn dgvResepObatColumnNamaObat;
        private System.Windows.Forms.DataGridViewTextBoxColumn dgvResepObatColumnTipeObat;
        private System.Windows.Forms.DataGridViewTextBoxColumn dgvResepObatColumnSatuan;
        private System.Windows.Forms.DataGridViewTextBoxColumn dgvResepObatColumnHargaObat;
        private System.Windows.Forms.DataGridViewTextBoxColumn dgvResepObatColumnKuantitas;
        private System.Windows.Forms.DataGridViewTextBoxColumn dgvResepObatColumnTotal;
        private System.Windows.Forms.DataGridViewTextBoxColumn dgvResepObatColumnAturanPakai;
        private System.Windows.Forms.DataGridViewTextBoxColumn dgvResepObatColumnStatus;
        private System.Windows.Forms.Button btnPaymentCek;
    }
}