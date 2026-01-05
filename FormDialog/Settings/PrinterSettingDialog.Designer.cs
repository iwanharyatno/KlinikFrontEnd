namespace KlinikFrontEnd.FormDialog.Settings
{
    partial class PrinterSettingDialog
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
            this.comboSkdPrint = new System.Windows.Forms.ComboBox();
            this.btnCetakStruk = new System.Windows.Forms.Button();
            this.label4 = new System.Windows.Forms.Label();
            this.comboStrukObatPrint = new System.Windows.Forms.ComboBox();
            this.label5 = new System.Windows.Forms.Label();
            this.comboStikerAturanPrint = new System.Windows.Forms.ComboBox();
            this.button1 = new System.Windows.Forms.Button();
            this.SuspendLayout();
            // 
            // label1
            // 
            this.label1.Dock = System.Windows.Forms.DockStyle.Top;
            this.label1.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label1.Location = new System.Drawing.Point(0, 0);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(463, 56);
            this.label1.TabIndex = 0;
            this.label1.Text = "Atur Printer Bawaan";
            this.label1.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // label2
            // 
            this.label2.AutoSize = true;
            this.label2.Font = new System.Drawing.Font("Microsoft Sans Serif", 7.8F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label2.Location = new System.Drawing.Point(13, 89);
            this.label2.Name = "label2";
            this.label2.Size = new System.Drawing.Size(189, 16);
            this.label2.TabIndex = 1;
            this.label2.Text = "Atur Printer Bawaan Untuk:";
            // 
            // label3
            // 
            this.label3.AutoSize = true;
            this.label3.Location = new System.Drawing.Point(16, 133);
            this.label3.Name = "label3";
            this.label3.Size = new System.Drawing.Size(72, 16);
            this.label3.TabIndex = 2;
            this.label3.Text = "Cetak SKD";
            // 
            // comboSkdPrint
            // 
            this.comboSkdPrint.Anchor = ((System.Windows.Forms.AnchorStyles)(((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left) 
            | System.Windows.Forms.AnchorStyles.Right)));
            this.comboSkdPrint.FormattingEnabled = true;
            this.comboSkdPrint.Location = new System.Drawing.Point(195, 130);
            this.comboSkdPrint.Name = "comboSkdPrint";
            this.comboSkdPrint.Size = new System.Drawing.Size(256, 24);
            this.comboSkdPrint.TabIndex = 3;
            // 
            // btnCetakStruk
            // 
            this.btnCetakStruk.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Right)));
            this.btnCetakStruk.BackColor = System.Drawing.Color.RoyalBlue;
            this.btnCetakStruk.FlatAppearance.BorderSize = 0;
            this.btnCetakStruk.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnCetakStruk.ForeColor = System.Drawing.SystemColors.ButtonFace;
            this.btnCetakStruk.Location = new System.Drawing.Point(354, 249);
            this.btnCetakStruk.Margin = new System.Windows.Forms.Padding(3, 2, 3, 2);
            this.btnCetakStruk.Name = "btnCetakStruk";
            this.btnCetakStruk.Size = new System.Drawing.Size(97, 30);
            this.btnCetakStruk.TabIndex = 17;
            this.btnCetakStruk.Text = "Simpan";
            this.btnCetakStruk.UseVisualStyleBackColor = false;
            this.btnCetakStruk.Click += new System.EventHandler(this.btnCetakStruk_Click);
            // 
            // label4
            // 
            this.label4.AutoSize = true;
            this.label4.Location = new System.Drawing.Point(16, 163);
            this.label4.Name = "label4";
            this.label4.Size = new System.Drawing.Size(107, 16);
            this.label4.TabIndex = 2;
            this.label4.Text = "Cetak Struk Obat";
            // 
            // comboStrukObatPrint
            // 
            this.comboStrukObatPrint.Anchor = ((System.Windows.Forms.AnchorStyles)(((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left) 
            | System.Windows.Forms.AnchorStyles.Right)));
            this.comboStrukObatPrint.FormattingEnabled = true;
            this.comboStrukObatPrint.Location = new System.Drawing.Point(195, 160);
            this.comboStrukObatPrint.Name = "comboStrukObatPrint";
            this.comboStrukObatPrint.Size = new System.Drawing.Size(256, 24);
            this.comboStrukObatPrint.TabIndex = 3;
            // 
            // label5
            // 
            this.label5.AutoSize = true;
            this.label5.Location = new System.Drawing.Point(16, 193);
            this.label5.Name = "label5";
            this.label5.Size = new System.Drawing.Size(158, 16);
            this.label5.TabIndex = 2;
            this.label5.Text = "Cetak Stiker Aturan Pakai";
            // 
            // comboStikerAturanPrint
            // 
            this.comboStikerAturanPrint.Anchor = ((System.Windows.Forms.AnchorStyles)(((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left) 
            | System.Windows.Forms.AnchorStyles.Right)));
            this.comboStikerAturanPrint.FormattingEnabled = true;
            this.comboStikerAturanPrint.Location = new System.Drawing.Point(195, 190);
            this.comboStikerAturanPrint.Name = "comboStikerAturanPrint";
            this.comboStikerAturanPrint.Size = new System.Drawing.Size(256, 24);
            this.comboStikerAturanPrint.TabIndex = 3;
            // 
            // button1
            // 
            this.button1.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Right)));
            this.button1.BackColor = System.Drawing.Color.RoyalBlue;
            this.button1.FlatAppearance.BorderSize = 0;
            this.button1.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.button1.ForeColor = System.Drawing.SystemColors.ButtonFace;
            this.button1.Location = new System.Drawing.Point(19, 249);
            this.button1.Margin = new System.Windows.Forms.Padding(3, 2, 3, 2);
            this.button1.Name = "button1";
            this.button1.Size = new System.Drawing.Size(97, 30);
            this.button1.TabIndex = 17;
            this.button1.Text = "Refresh";
            this.button1.UseVisualStyleBackColor = false;
            this.button1.Click += new System.EventHandler(this.button1_Click);
            // 
            // PrinterSettingDialog
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(8F, 16F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(463, 304);
            this.Controls.Add(this.button1);
            this.Controls.Add(this.btnCetakStruk);
            this.Controls.Add(this.comboStikerAturanPrint);
            this.Controls.Add(this.label5);
            this.Controls.Add(this.comboStrukObatPrint);
            this.Controls.Add(this.label4);
            this.Controls.Add(this.comboSkdPrint);
            this.Controls.Add(this.label3);
            this.Controls.Add(this.label2);
            this.Controls.Add(this.label1);
            this.Name = "PrinterSettingDialog";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "Atur Printer Bawaan";
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.Label label2;
        private System.Windows.Forms.Label label3;
        private System.Windows.Forms.ComboBox comboSkdPrint;
        private System.Windows.Forms.Button btnCetakStruk;
        private System.Windows.Forms.Label label4;
        private System.Windows.Forms.ComboBox comboStrukObatPrint;
        private System.Windows.Forms.Label label5;
        private System.Windows.Forms.ComboBox comboStikerAturanPrint;
        private System.Windows.Forms.Button button1;
    }
}