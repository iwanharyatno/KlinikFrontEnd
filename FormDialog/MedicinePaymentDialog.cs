using KlinikFrontEnd.API;
using KlinikFrontEnd.API.Models;
using KlinikFrontEnd.Utils;
using System;
using System.Collections.Generic;
using System.Text.RegularExpressions;
using System.Windows.Forms;

namespace KlinikFrontEnd.FormDialog
{
    using static GlobalVariables;
    public partial class MedicinePaymentDialog : Form
    {
        private MedicalRecord medRecord;
        private MedicalRecord recordFullResponse;

        public MedicinePaymentDialog(MedicalRecord record)
        {
            InitializeComponent();
            medRecord = record;

            LoadData();
        }

        private async void LoadData()
        {
            try
            {
                Cursor = Cursors.WaitCursor;
                var recordFullResponse = await KlinikAPI.MedicalRecordEndpoint.GetFullMedicalRecord(medRecord.Kode);

                if (recordFullResponse != null)
                {
                    this.recordFullResponse = recordFullResponse.Data;
                    labelNamaApoteker.Text = CurrentUser.Username;
                    labelNamaPasien.Text = recordFullResponse.Data.Patient.NamaPasien;
                    labelTanggal.Text = recordFullResponse.Data.CreatedAt.ToString("dd MMMM yyyy");
                    labelDiagnosaPasien.Text = recordFullResponse.Data.DiagnosaAkhir;

                    listObat.Items.Clear();
                    decimal total = 0;
                    foreach (PrescriptionDetail detail in recordFullResponse.Data.ResepObat.DetailResepObats)
                    {
                        listObat.Items.Add(detail.Obat.NamaObat + "\t\t" + detail.Kuantitas + " x " + detail.Harga + "\t" + detail.Total);
                        total += (decimal)detail.Total;
                    }
                    txtTotal.Text = total.ToString();
                }
            }
            catch (Exception)
            {
                MessageBox.Show("Gagal memuat rincian", "Eror");
            }
            finally
            {
                Cursor = Cursors.Default;
            }
        }

        private async void btnCetakStruk_Click(object sender, EventArgs e)
        {
            if (InputValid())
            {
                try
                {
                    Cursor = Cursors.WaitCursor;
                    await KlinikAPI.PrescriptionEndpoint.PayPrescription(new API.DTO.PrescriptionPaymentDTO
                    {
                        Total = decimal.Parse(txtTotal.Text.ToString()),
                        JmlBayar = decimal.Parse(txtBayar.Text.ToString())
                    }, medRecord.Kode);

                    MessageBox.Show("Pembayaran Berhasil", "Informasi");

                    string savedPrinterName = Properties.Settings.Default.PrintDeviceStruct;
                    if (!string.IsNullOrEmpty(savedPrinterName))
                    {
                        var utils = new PrintUtility(panelStruk);
                        utils.SetCustomPaperSize(400, 530);
                        utils.SetPrinter(savedPrinterName);
                        utils.DirectPrint();
                    } else
                    {
                        MessageBox.Show("Gagal mencetak struk, mohon atur printer bawaan di pengaturan", "Informasi");
                    }
                }
                catch (Exception ex)
                {
                    MessageBox.Show("Gagal memuat pembayaran");
                }
                finally
                {
                    Cursor = Cursors.Default;
                }
            }
        }

        private bool InputValid()
        {
            if (txtBayar.Text.Length == 0 || !Regex.IsMatch(txtBayar.Text, "^\\d+$"))
            {
                MessageBox.Show("Mohon isi kolom bayar dengan nilai yang sesuai", "Peringatan");
                return false;
            }

            if (decimal.Parse(txtBayar.Text) < decimal.Parse(txtTotal.Text))
            {
                MessageBox.Show("Jumlah pembayaran kurang dari total", "Peringatan");
                return false;
            }

            return true;
        }

        private void txtBayar_TextChanged(object sender, EventArgs e)
        {
            decimal bayar = Convert.ToDecimal(txtBayar.Text);
            decimal total = decimal.Parse(txtTotal.Text);
            txtKembalian.Text = (bayar - total).ToString();
        }

        private void btnCetakStiker_Click(object sender, EventArgs e)
        {
            var notes = new List<MedicineNote>();
            foreach (PrescriptionDetail detail in recordFullResponse.ResepObat.DetailResepObats)
            {
                notes.Add(new MedicineNote
                {
                    MedicineName = detail.Obat.NamaObat,
                    Note = detail.AturanPakai,
                    Date = detail.CreatedAt,
                    NoteId = detail.KodeResep,
                    PatientName = recordFullResponse.Patient.NamaPasien
                });
            }

            var printDialog = new DailyMedicineConsumptionPrintUtility(notes);
            printDialog.Print();
        }
    }
}
