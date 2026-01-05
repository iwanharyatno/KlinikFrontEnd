namespace KlinikFrontEnd.FormDialog
{
    partial class MedicinePaymentDialog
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
            this.panelStruk = new System.Windows.Forms.Panel();
            this.txtKembalian = new System.Windows.Forms.TextBox();
            this.label9 = new System.Windows.Forms.Label();
            this.txtBayar = new System.Windows.Forms.TextBox();
            this.label8 = new System.Windows.Forms.Label();
            this.txtTotal = new System.Windows.Forms.TextBox();
            this.label11 = new System.Windows.Forms.Label();
            this.listObat = new System.Windows.Forms.ListBox();
            this.label6 = new System.Windows.Forms.Label();
            this.label3 = new System.Windows.Forms.Label();
            this.groupBox3 = new System.Windows.Forms.GroupBox();
            this.groupBox2 = new System.Windows.Forms.GroupBox();
            this.groupBox1 = new System.Windows.Forms.GroupBox();
            this.labelDiagnosaPasien = new System.Windows.Forms.Label();
            this.labelNamaPasien = new System.Windows.Forms.Label();
            this.label7 = new System.Windows.Forms.Label();
            this.label4 = new System.Windows.Forms.Label();
            this.labelTanggal = new System.Windows.Forms.Label();
            this.labelNamaApoteker = new System.Windows.Forms.Label();
            this.label2 = new System.Windows.Forms.Label();
            this.label1 = new System.Windows.Forms.Label();
            this.label5 = new System.Windows.Forms.Label();
            this.btnCetakStruk = new System.Windows.Forms.Button();
            this.btnCetakStiker = new System.Windows.Forms.Button();
            this.panelStruk.SuspendLayout();
            this.SuspendLayout();
            // 
            // panelStruk
            // 
            this.panelStruk.Anchor = ((System.Windows.Forms.AnchorStyles)((((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom) 
            | System.Windows.Forms.AnchorStyles.Left) 
            | System.Windows.Forms.AnchorStyles.Right)));
            this.panelStruk.Controls.Add(this.txtKembalian);
            this.panelStruk.Controls.Add(this.label9);
            this.panelStruk.Controls.Add(this.txtBayar);
            this.panelStruk.Controls.Add(this.label8);
            this.panelStruk.Controls.Add(this.txtTotal);
            this.panelStruk.Controls.Add(this.label11);
            this.panelStruk.Controls.Add(this.listObat);
            this.panelStruk.Controls.Add(this.label6);
            this.panelStruk.Controls.Add(this.label3);
            this.panelStruk.Controls.Add(this.groupBox3);
            this.panelStruk.Controls.Add(this.groupBox2);
            this.panelStruk.Controls.Add(this.groupBox1);
            this.panelStruk.Controls.Add(this.labelDiagnosaPasien);
            this.panelStruk.Controls.Add(this.labelNamaPasien);
            this.panelStruk.Controls.Add(this.label7);
            this.panelStruk.Controls.Add(this.label4);
            this.panelStruk.Controls.Add(this.labelTanggal);
            this.panelStruk.Controls.Add(this.labelNamaApoteker);
            this.panelStruk.Controls.Add(this.label2);
            this.panelStruk.Controls.Add(this.label1);
            this.panelStruk.Controls.Add(this.label5);
            this.panelStruk.Location = new System.Drawing.Point(12, 12);
            this.panelStruk.Name = "panelStruk";
            this.panelStruk.Size = new System.Drawing.Size(490, 650);
            this.panelStruk.TabIndex = 0;
            // 
            // txtKembalian
            // 
            this.txtKembalian.Location = new System.Drawing.Point(332, 566);
            this.txtKembalian.Name = "txtKembalian";
            this.txtKembalian.ReadOnly = true;
            this.txtKembalian.Size = new System.Drawing.Size(129, 22);
            this.txtKembalian.TabIndex = 28;
            // 
            // label9
            // 
            this.label9.AutoSize = true;
            this.label9.Location = new System.Drawing.Point(245, 569);
            this.label9.Name = "label9";
            this.label9.Size = new System.Drawing.Size(71, 16);
            this.label9.TabIndex = 27;
            this.label9.Text = "Kembalian";
            // 
            // txtBayar
            // 
            this.txtBayar.Location = new System.Drawing.Point(332, 538);
            this.txtBayar.Name = "txtBayar";
            this.txtBayar.Size = new System.Drawing.Size(129, 22);
            this.txtBayar.TabIndex = 28;
            this.txtBayar.TextChanged += new System.EventHandler(this.txtBayar_TextChanged);
            // 
            // label8
            // 
            this.label8.AutoSize = true;
            this.label8.Location = new System.Drawing.Point(245, 541);
            this.label8.Name = "label8";
            this.label8.Size = new System.Drawing.Size(43, 16);
            this.label8.TabIndex = 27;
            this.label8.Text = "Bayar";
            // 
            // txtTotal
            // 
            this.txtTotal.Location = new System.Drawing.Point(332, 510);
            this.txtTotal.Name = "txtTotal";
            this.txtTotal.ReadOnly = true;
            this.txtTotal.Size = new System.Drawing.Size(129, 22);
            this.txtTotal.TabIndex = 28;
            // 
            // label11
            // 
            this.label11.AutoSize = true;
            this.label11.Location = new System.Drawing.Point(245, 513);
            this.label11.Name = "label11";
            this.label11.Size = new System.Drawing.Size(38, 16);
            this.label11.TabIndex = 27;
            this.label11.Text = "Total";
            // 
            // listObat
            // 
            this.listObat.FormattingEnabled = true;
            this.listObat.ItemHeight = 16;
            this.listObat.Location = new System.Drawing.Point(29, 276);
            this.listObat.Name = "listObat";
            this.listObat.Size = new System.Drawing.Size(432, 228);
            this.listObat.TabIndex = 25;
            // 
            // label6
            // 
            this.label6.Dock = System.Windows.Forms.DockStyle.Bottom;
            this.label6.Font = new System.Drawing.Font("Microsoft Sans Serif", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label6.ForeColor = System.Drawing.SystemColors.ControlDarkDark;
            this.label6.Location = new System.Drawing.Point(0, 605);
            this.label6.Name = "label6";
            this.label6.Size = new System.Drawing.Size(490, 45);
            this.label6.TabIndex = 24;
            this.label6.Text = "Semoga lekas sembuh";
            this.label6.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // label3
            // 
            this.label3.AutoSize = true;
            this.label3.Location = new System.Drawing.Point(26, 231);
            this.label3.Name = "label3";
            this.label3.Size = new System.Drawing.Size(80, 16);
            this.label3.TabIndex = 22;
            this.label3.Text = "Resep Obat";
            // 
            // groupBox3
            // 
            this.groupBox3.Location = new System.Drawing.Point(26, 255);
            this.groupBox3.Name = "groupBox3";
            this.groupBox3.Size = new System.Drawing.Size(435, 10);
            this.groupBox3.TabIndex = 21;
            this.groupBox3.TabStop = false;
            // 
            // groupBox2
            // 
            this.groupBox2.Location = new System.Drawing.Point(26, 125);
            this.groupBox2.Name = "groupBox2";
            this.groupBox2.Size = new System.Drawing.Size(435, 10);
            this.groupBox2.TabIndex = 21;
            this.groupBox2.TabStop = false;
            // 
            // groupBox1
            // 
            this.groupBox1.Location = new System.Drawing.Point(26, 76);
            this.groupBox1.Name = "groupBox1";
            this.groupBox1.Size = new System.Drawing.Size(435, 10);
            this.groupBox1.TabIndex = 21;
            this.groupBox1.TabStop = false;
            // 
            // labelDiagnosaPasien
            // 
            this.labelDiagnosaPasien.AutoSize = true;
            this.labelDiagnosaPasien.Location = new System.Drawing.Point(126, 178);
            this.labelDiagnosaPasien.Name = "labelDiagnosaPasien";
            this.labelDiagnosaPasien.Size = new System.Drawing.Size(44, 16);
            this.labelDiagnosaPasien.TabIndex = 20;
            this.labelDiagnosaPasien.Text = "label8";
            // 
            // labelNamaPasien
            // 
            this.labelNamaPasien.AutoSize = true;
            this.labelNamaPasien.Location = new System.Drawing.Point(126, 150);
            this.labelNamaPasien.Name = "labelNamaPasien";
            this.labelNamaPasien.Size = new System.Drawing.Size(44, 16);
            this.labelNamaPasien.TabIndex = 20;
            this.labelNamaPasien.Text = "label8";
            // 
            // label7
            // 
            this.label7.AutoSize = true;
            this.label7.Location = new System.Drawing.Point(23, 178);
            this.label7.Name = "label7";
            this.label7.Size = new System.Drawing.Size(66, 16);
            this.label7.TabIndex = 19;
            this.label7.Text = "Diagnosa";
            // 
            // label4
            // 
            this.label4.AutoSize = true;
            this.label4.Location = new System.Drawing.Point(23, 150);
            this.label4.Name = "label4";
            this.label4.Size = new System.Drawing.Size(44, 16);
            this.label4.TabIndex = 17;
            this.label4.Text = "Nama";
            // 
            // labelTanggal
            // 
            this.labelTanggal.Location = new System.Drawing.Point(261, 100);
            this.labelTanggal.Name = "labelTanggal";
            this.labelTanggal.Size = new System.Drawing.Size(200, 16);
            this.labelTanggal.TabIndex = 16;
            this.labelTanggal.Text = "05 September 2024";
            this.labelTanggal.TextAlign = System.Drawing.ContentAlignment.MiddleRight;
            // 
            // labelNamaApoteker
            // 
            this.labelNamaApoteker.Location = new System.Drawing.Point(94, 100);
            this.labelNamaApoteker.Name = "labelNamaApoteker";
            this.labelNamaApoteker.Size = new System.Drawing.Size(161, 16);
            this.labelNamaApoteker.TabIndex = 15;
            this.labelNamaApoteker.Text = "label3";
            // 
            // label2
            // 
            this.label2.AutoSize = true;
            this.label2.Location = new System.Drawing.Point(23, 100);
            this.label2.Name = "label2";
            this.label2.Size = new System.Drawing.Size(65, 16);
            this.label2.TabIndex = 14;
            this.label2.Text = "Apoteker:";
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.ForeColor = System.Drawing.SystemColors.ControlDarkDark;
            this.label1.Location = new System.Drawing.Point(146, 57);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(194, 16);
            this.label1.TabIndex = 13;
            this.label1.Text = "Pembayaran Obat Rawat Jalan";
            // 
            // label5
            // 
            this.label5.Dock = System.Windows.Forms.DockStyle.Top;
            this.label5.Font = new System.Drawing.Font("Microsoft Sans Serif", 13.8F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label5.Location = new System.Drawing.Point(0, 0);
            this.label5.Name = "label5";
            this.label5.Size = new System.Drawing.Size(490, 57);
            this.label5.TabIndex = 12;
            this.label5.Text = "Klinik Pratama Nuryana Husada";
            this.label5.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // btnCetakStruk
            // 
            this.btnCetakStruk.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Right)));
            this.btnCetakStruk.BackColor = System.Drawing.Color.RoyalBlue;
            this.btnCetakStruk.FlatAppearance.BorderSize = 0;
            this.btnCetakStruk.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnCetakStruk.ForeColor = System.Drawing.SystemColors.ButtonFace;
            this.btnCetakStruk.Location = new System.Drawing.Point(405, 680);
            this.btnCetakStruk.Margin = new System.Windows.Forms.Padding(3, 2, 3, 2);
            this.btnCetakStruk.Name = "btnCetakStruk";
            this.btnCetakStruk.Size = new System.Drawing.Size(97, 30);
            this.btnCetakStruk.TabIndex = 16;
            this.btnCetakStruk.Text = "Bayar";
            this.btnCetakStruk.UseVisualStyleBackColor = false;
            this.btnCetakStruk.Click += new System.EventHandler(this.btnCetakStruk_Click);
            // 
            // btnCetakStiker
            // 
            this.btnCetakStiker.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Right)));
            this.btnCetakStiker.BackColor = System.Drawing.Color.LightSeaGreen;
            this.btnCetakStiker.FlatAppearance.BorderSize = 0;
            this.btnCetakStiker.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnCetakStiker.ForeColor = System.Drawing.SystemColors.ButtonHighlight;
            this.btnCetakStiker.Location = new System.Drawing.Point(260, 680);
            this.btnCetakStiker.Margin = new System.Windows.Forms.Padding(3, 2, 3, 2);
            this.btnCetakStiker.Name = "btnCetakStiker";
            this.btnCetakStiker.Size = new System.Drawing.Size(139, 30);
            this.btnCetakStiker.TabIndex = 16;
            this.btnCetakStiker.Text = "Cetak Stiker";
            this.btnCetakStiker.UseVisualStyleBackColor = false;
            this.btnCetakStiker.Click += new System.EventHandler(this.btnCetakStiker_Click);
            // 
            // MedicinePaymentDialog
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(8F, 16F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(514, 721);
            this.Controls.Add(this.btnCetakStiker);
            this.Controls.Add(this.btnCetakStruk);
            this.Controls.Add(this.panelStruk);
            this.Name = "MedicinePaymentDialog";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "Pembayaran Obat";
            this.panelStruk.ResumeLayout(false);
            this.panelStruk.PerformLayout();
            this.ResumeLayout(false);

        }

        #endregion

        private System.Windows.Forms.Panel panelStruk;
        private System.Windows.Forms.Button btnCetakStruk;
        private System.Windows.Forms.Button btnCetakStiker;
        private System.Windows.Forms.Label label5;
        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.Label labelNamaApoteker;
        private System.Windows.Forms.Label label2;
        private System.Windows.Forms.Label labelTanggal;
        private System.Windows.Forms.GroupBox groupBox2;
        private System.Windows.Forms.GroupBox groupBox1;
        private System.Windows.Forms.Label labelDiagnosaPasien;
        private System.Windows.Forms.Label labelNamaPasien;
        private System.Windows.Forms.Label label7;
        private System.Windows.Forms.Label label4;
        private System.Windows.Forms.Label label6;
        private System.Windows.Forms.Label label3;
        private System.Windows.Forms.GroupBox groupBox3;
        private System.Windows.Forms.ListBox listObat;
        private System.Windows.Forms.Label label11;
        private System.Windows.Forms.TextBox txtKembalian;
        private System.Windows.Forms.Label label9;
        private System.Windows.Forms.TextBox txtBayar;
        private System.Windows.Forms.Label label8;
        private System.Windows.Forms.TextBox txtTotal;
    }
}