using System;
using System.Drawing.Printing;
using System.Drawing;
using System.Windows.Forms;
using KlinikFrontEnd.API.Models;

namespace KlinikFrontEnd.Utils
{
    internal class MedicalCertificatePrintUtility
    {
        private PrintDocument printDocument;
        private MedicalCertificate template;

        public event EventHandler<EventArgs> OnPrinting;
        private bool allowed = false;

        public MedicalCertificatePrintUtility(MedicalCertificate templateToPrint)
        {
            template = templateToPrint;
            printDocument = new PrintDocument();
            printDocument.PrintPage += new PrintPageEventHandler(PrintDocument_PrintPage);
            printDocument.DefaultPageSettings.PaperSize = new PaperSize("A4", 827, 1169);
            printDocument.DefaultPageSettings.Margins = new Margins(0, 0, 0, 0);

            string savedPrinterName = Properties.Settings.Default.PrintDeviceSKD;
            if (!string.IsNullOrEmpty(savedPrinterName))
            {
                printDocument.PrinterSettings.PrinterName = savedPrinterName;
                allowed = true;
            }
            else
            {
                MessageBox.Show("Mohon atur printer terlebih dahulu di pengaturan", "Peringatan");
            }
        }

        // Event handler for PrintPage event
        private void PrintDocument_PrintPage(object sender, PrintPageEventArgs e)
        {
            // Set fonts and formatting
            Font headerFont = new Font("Arial", 16, FontStyle.Bold);
            Font bodyFont = new Font("Arial", 12);
            Font bodyFontBold = new Font("Arial", 12, FontStyle.Bold);
            Brush textBrush = Brushes.Black;

            //Pen debugPen = new Pen(Color.Red, 1);
            //e.Graphics.DrawRectangle(debugPen, e.MarginBounds);

            float marginLeft = 50;
            float marginTop = 50;

            // Define layout positions
            float startLeft = e.MarginBounds.Left + marginLeft;
            float startTop = e.MarginBounds.Top + marginTop;
            float currentY = startTop;

            // Draw the header image
            if (Properties.Resources.header != null)
            {
                e.Graphics.DrawImage(Properties.Resources.header, startLeft - marginLeft, currentY - marginTop, e.MarginBounds.Width - 15, 100); // Adjust size and position as needed
            }

            // Draw the header logo
            if (Properties.Resources.header_logo_transparent != null)
            {
                e.Graphics.DrawImage(Properties.Resources.header_logo_transparent, startLeft + 10 - marginLeft, currentY - marginTop, 300, 150); // Adjust size and position as needed
                currentY += 100; // Move down after logo
            }

            // Draw the title text (Certificate Title and Number)
            e.Graphics.DrawString("SURAT KETERANGAN DOKTER", headerFont, textBrush, startLeft + 180, currentY);

            // Move down for the body content
            currentY += 30;

            // Draw the title text (Certificate Title and Number)
            e.Graphics.DrawString("No. : " + template.CertificateNumber, headerFont, textBrush, startLeft + 240, currentY);

            currentY += 50;

            // Render the content from the template (adjust spacing as necessary)
            e.Graphics.DrawString("Dengan ini menerangkan bahwa berdasarkan hasil pemeriksaan yang telah dilakukan kepada pasien :", bodyFont, textBrush, new RectangleF(startLeft, currentY, e.MarginBounds.Width - 100, e.MarginBounds.Height - 300));
            currentY += 60;
            e.Graphics.DrawString("Nama", bodyFont, textBrush, startLeft, currentY);
            e.Graphics.DrawString(": " + template.PatientName, bodyFont, textBrush, startLeft + 100, currentY);
            currentY += 25;
            e.Graphics.DrawString("Umur", bodyFont, textBrush, startLeft, currentY);
            e.Graphics.DrawString(": " + template.PatientAge.ToString() + " tahun", bodyFont, textBrush, startLeft + 100, currentY);
            currentY += 25;
            e.Graphics.DrawString("Alamat", bodyFont, textBrush, startLeft, currentY);
            e.Graphics.DrawString(": " + template.PatientAddress, bodyFont, textBrush, startLeft + 100, currentY);
            currentY += 25;
            e.Graphics.DrawString("Pekerjaan", bodyFont, textBrush, startLeft, currentY);
            e.Graphics.DrawString(": " + template.PatientOccupation, bodyFont, textBrush, startLeft + 100, currentY);
            currentY += 50;
            e.Graphics.DrawString($"Tidak bisa mengikuti kegiatan seperti biasa dikarenakan SAKIT selama : {template.SickDuration} hari mulai dari tanggal {template.StartDate} sampai dengan tanggal {template.EndDate}.", bodyFont, textBrush, new RectangleF(startLeft, currentY, e.MarginBounds.Width - 100, e.MarginBounds.Height - 300));
            currentY += 60;
            e.Graphics.DrawString("Terima Kasih", bodyFont, textBrush, startLeft, currentY);

            currentY += 200;

            // Draw the signature image
            if (Properties.Resources.sign != null)
            {
                e.Graphics.DrawImage(Properties.Resources.sign, e.MarginBounds.Width - (startLeft + 350), currentY - 25, 350, 275); // Adjust signature placement
            }

            e.Graphics.DrawString("Purwokerto, " + template.IssueDate.ToString(), bodyFont, textBrush, e.MarginBounds.Width - (startLeft + 300), currentY);
            currentY += 25;
            e.Graphics.DrawString("Pemeriksa", bodyFont, textBrush, e.MarginBounds.Width - (startLeft + 300), currentY);
            currentY += 150;
            e.Graphics.DrawString(template.DoctorName, bodyFontBold, textBrush, e.MarginBounds.Width - (startLeft + 300), currentY);

            // Draw the footer image (for clinic info, address, etc.)
            if (Properties.Resources.footer != null)
            {
                e.Graphics.DrawImage(Properties.Resources.footer, startLeft - marginLeft, e.MarginBounds.Height - marginTop - 15, e.MarginBounds.Width - 15, 50); // Adjust size and position as needed
            }
        }

        // Print the document
        public void Print()
        {
            if (!allowed) return;
            PrintDialog printDialog = new PrintDialog
            {
                Document = printDocument
            };

            if (printDialog.ShowDialog() == DialogResult.OK)
            {
                printDocument.Print();
            }
        }

        // Directly print without showing the print dialog
        public void DirectPrint()
        {
            if (!allowed) return;
            if (printDocument.PrinterSettings.IsValid)
            {
                printDocument.Print();
            }
            else
            {
                MessageBox.Show("Mohon atur printer bawaan terlebih dahulu di pengaturan", "Tidak bisa print", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        // Show print preview
        public void ShowPrintPreview()
        {
            if (!allowed) return;
            PrintPreviewDialog previewDialog = new PrintPreviewDialog
            {
                Document = printDocument,
                Width = 800,
                Height = 600
            };

            string savedPrinterName = Properties.Settings.Default.PrintDeviceSKD;
            if (!string.IsNullOrEmpty(savedPrinterName) && printDocument.PrinterSettings.PrinterName != savedPrinterName)
            {
                printDocument.PrinterSettings.PrinterName = savedPrinterName;
            }

            var item = ((ToolStrip)(previewDialog.Controls[1])).Items[0];
            item.Click += (s, e) =>
            {
                OnPrinting.Invoke(e, EventArgs.Empty);
                previewDialog.Dispose();
            };

            previewDialog.ShowDialog();
        }
    }
}
