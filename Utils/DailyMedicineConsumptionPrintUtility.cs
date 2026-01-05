using System;
using System.Drawing.Printing;
using System.Drawing;
using System.Collections.Generic;
using System.Windows.Forms;
using KlinikFrontEnd.API.Models;

namespace KlinikFrontEnd.Utils
{
    internal class DailyMedicineConsumptionPrintUtility
    {
        private PrintDocument printDocument;
        private List<MedicineNote> medicineNotes;
        private bool allowed = false;

        public DailyMedicineConsumptionPrintUtility(List<MedicineNote> notes)
        {
            medicineNotes = notes;
            printDocument = new PrintDocument();
            printDocument.PrintPage += new PrintPageEventHandler(PrintDocument_PrintPage);
            printDocument.DefaultPageSettings.PaperSize = new PaperSize("A4", 827, 1169);

            string savedPrinterName = Properties.Settings.Default.PrintDeviceSticker;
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

        private void PrintDocument_PrintPage(object sender, PrintPageEventArgs e)
        {
            // Set fonts and formatting
            Font headerFont = new Font("Arial", 10, FontStyle.Bold);
            Font bodyFont = new Font("Arial", 8);
            Brush textBrush = Brushes.Black;

            // Calculate layout positions
            float marginX = 0;
            float marginY = 0;
            int stickersPerRow = 3;
            float stickerWidth = ((e.PageBounds.Width - 2 * marginX) / stickersPerRow) - 12;
            float stickerHeight = 180;
            float currentX = marginX;
            float currentY = marginY;
            int stickersPerColumn = e.PageBounds.Height / (int)stickerHeight;
            int stickersPerPage = stickersPerRow * stickersPerColumn;

            // String format for word wrap
            StringFormat stringFormat = new StringFormat
            {
                Alignment = StringAlignment.Center,
                LineAlignment = StringAlignment.Near,
                Trimming = StringTrimming.Word,
                FormatFlags = StringFormatFlags.LineLimit
            };

            Image background = Properties.Resources.sticker_background;

            for (int i = 0; i < medicineNotes.Count; i++)
            {
                if (background != null)
                {
                    e.Graphics.DrawImage(background, currentX, currentY, stickerWidth, stickerHeight);
                }

                // Draw each note
                e.Graphics.DrawRectangle(Pens.Black, currentX, currentY, stickerWidth, stickerHeight);
                e.Graphics.DrawString($"No: {medicineNotes[i].NoteId}", bodyFont, textBrush, currentX + 10, currentY + 70);
                e.Graphics.DrawString($"Tgl: {medicineNotes[i].Date.ToString("dd/MM/yyyy")}", bodyFont, textBrush, currentX + 180, currentY + 70);
                e.Graphics.DrawString($"Obat: {medicineNotes[i].MedicineName}", bodyFont, textBrush, currentX + 10, currentY + 90);
                e.Graphics.DrawString($"Pasien: {medicineNotes[i].PatientName}", bodyFont, textBrush, currentX + 10, currentY + 105);

                // Word wrap for the consumption note
                e.Graphics.DrawString(medicineNotes[i].Note, headerFont, textBrush, new RectangleF(currentX + 10, currentY + 125, stickerWidth - 20, 40), stringFormat);

                currentX += stickerWidth; // Move to the next sticker position

                // Move to the next row if end of current row is reached
                if ((i + 1) % stickersPerRow == 0)
                {
                    currentX = marginX;
                    currentY += stickerHeight;
                }

                // Break if page is full
                if ((i + 1) % stickersPerPage == 0)
                {
                    e.HasMorePages = true;
                    return;
                }
            }

            e.HasMorePages = false;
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

            previewDialog.ShowDialog();
        }
    }
}
