using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Drawing.Printing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace KlinikFrontEnd.FormDialog.Settings
{
    public partial class PrinterSettingDialog : Form
    {
        public PrinterSettingDialog()
        {
            InitializeComponent();
            LoadPrinters();
        }

        private void LoadPrinters()
        {
            comboSkdPrint.Items.Clear();
            comboStrukObatPrint.Items.Clear();
            comboStikerAturanPrint.Items.Clear();
            foreach (string printer in PrinterSettings.InstalledPrinters)
            {
                comboSkdPrint.Items.Add(printer);
                comboStrukObatPrint.Items.Add(printer);
                comboStikerAturanPrint.Items.Add(printer);
            }

            comboSkdPrint.SelectedItem = Properties.Settings.Default.PrintDeviceSKD;
            comboStrukObatPrint.SelectedItem = Properties.Settings.Default.PrintDeviceStruct;
            comboStikerAturanPrint.SelectedItem = Properties.Settings.Default.PrintDeviceSticker;
        }

        private void btnCetakStruk_Click(object sender, EventArgs e)
        {
            Properties.Settings.Default.PrintDeviceSKD = comboSkdPrint.Text;
            Properties.Settings.Default.PrintDeviceStruct = comboStrukObatPrint.Text;
            Properties.Settings.Default.PrintDeviceSticker = comboStikerAturanPrint.Text;

            Properties.Settings.Default.Save();
            Dispose();
        }

        private void button1_Click(object sender, EventArgs e)
        {
            LoadPrinters();
        }
    }
}
