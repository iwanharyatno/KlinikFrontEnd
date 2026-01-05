using System;
using System.Drawing;
using System.Drawing.Printing;
using System.Windows.Forms;

namespace KlinikFrontEnd.Utils
{
    public class PrintUtility
    {
        private PrintDocument printDocument;
        private Control printControl;
        private Bitmap memoryImage;
        private PaperSize customPaperSize;

        public PrintUtility(Control controlToPrint)
        {
            printControl = controlToPrint;
            printDocument = new PrintDocument();
            printDocument.PrintPage += new PrintPageEventHandler(PrintDocument_PrintPage);
        }

        // Capture the control as an image
        private void CaptureControlImage()
        {
            Graphics graphics = printControl.CreateGraphics();
            Size controlSize = printControl.Size;
            memoryImage = new Bitmap(controlSize.Width, controlSize.Height, graphics);
            printControl.DrawToBitmap(memoryImage, new Rectangle(0, 0, controlSize.Width, controlSize.Height));
        }

        // Event handler for PrintPage event
        private void PrintDocument_PrintPage(object sender, PrintPageEventArgs e)
        {
            if (memoryImage != null)
            {
                // Calculate the scaling factor to fit the image into the custom paper size
                float scale = Math.Min(
                    e.PageBounds.Width / (float)memoryImage.Width,
                    e.PageBounds.Height / (float)memoryImage.Height);

                int scaledWidth = (int)(memoryImage.Width * scale);
                int scaledHeight = (int)(memoryImage.Height * scale);

                // Center the image on the page
                int offsetX = (e.PageBounds.Width - scaledWidth) / 2;
                int offsetY = (e.PageBounds.Height - scaledHeight) / 2;

                e.Graphics.DrawImage(memoryImage, offsetX, offsetY, scaledWidth, scaledHeight);
            }
        }

        // Set custom paper size
        public void SetCustomPaperSize(int width, int height) // width and height in hundredths of an inch
        {
            customPaperSize = new PaperSize("Custom", width, height);

            // Apply custom paper size to both the DefaultPageSettings and PrinterSettings
            printDocument.DefaultPageSettings.PaperSize = customPaperSize;
            printDocument.PrinterSettings.DefaultPageSettings.PaperSize = customPaperSize;

            // Explicitly apply PageSettings with custom PaperSize
            PageSettings pageSettings = new PageSettings();
            pageSettings.PaperSize = customPaperSize;
            printDocument.DefaultPageSettings = pageSettings;
        }

        // Specify the printer by name
        public void SetPrinter(string printerName)
        {
            printDocument.PrinterSettings.PrinterName = printerName;
        }

        // Directly print the control without showing the print dialog
        public void DirectPrint()
        {
            CaptureControlImage();
            if (printDocument.PrinterSettings.IsValid)
            {
                printDocument.Print();
            }
            else
            {
                MessageBox.Show("The specified printer is not valid.", "Printer Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        public void Print()
        {
            CaptureControlImage();
            PrintDialog printDialog = new PrintDialog();
            printDialog.Document = printDocument;

            if (printDialog.ShowDialog() == DialogResult.OK)
            {
                printDocument.Print();
            }
        }

        // Save the control as an image file
        public void SaveAsImage(string filePath)
        {
            CaptureControlImage();
            memoryImage.Save(filePath);
        }
    }
}
