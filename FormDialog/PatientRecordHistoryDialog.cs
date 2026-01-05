using KlinikFrontEnd.API;
using KlinikFrontEnd.API.Models;
using System;
using System.Windows.Forms;

namespace KlinikFrontEnd.FormDialog
{
    public partial class PatientRecordHistoryDialog : Form
    {
        private Patient patient;
        private MedicalRecord selectedRecord;
        public PatientRecordHistoryDialog(Patient patient)
        {
            this.patient = patient;
            InitializeComponent();
            Init();
        }

        private async void Init()
        {
            lblNamaPasien.Text = patient.NamaPasien;
            lblAlamat.Text = patient.Kelurahan + ", " + patient.Kecamatan + ", " + patient.Kabupaten + ", " + patient.Propinsi;
            if (patient.Kelurahan == null || patient.Kecamatan == null || patient.Kabupaten == null || patient.Propinsi == null) lblAlamat.Text = patient.Alamat;

            Cursor = Cursors.WaitCursor;
            try
            {
                var result = await KlinikAPI.MedicalRecordEndpoint.GetPatientRecords(patient.NoPasien);
                dgvAsessmentHistory.Rows.Clear();
                foreach (MedicalRecord record in result.Data)
                {
                    dgvAsessmentHistory.Rows.Add(new object[]
                    {
                        record.Kode,
                        record.Status,
                        record.NoPasien,
                        record.NoAntrian,
                        record.Patient.NamaPasien,
                        record.TinggiBadan,
                        record.BeratBadan,
                        record.DenyutNadi,
                        record.SuhuTubuh,
                        record.TekananDarahSistole + "/" + record.TekananDarahDiastole,
                        record.RatePernafasan,
                        record.KeluhanAwal,
                        record.KeluhanTambahan,
                        record.DiagnosaAkhir,
                        record.CreatedAt
                    });
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Gagal memuat data: " + ex.Message);
            }
            Cursor = Cursors.Default;
        }

        private void dgvAsessmentHistory_SelectionChanged(object sender, EventArgs e)
        {
            if (dgvAsessmentHistory.SelectedRows.Count == 0) return;
            var row = dgvAsessmentHistory.SelectedRows[0];
            selectedRecord = new MedicalRecord
            {
                Kode = Convert.ToInt32(row.Cells[dgvAdvancedAssesementColumnKode.Index].Value.ToString())
            };
        }

        private async void btnPaymentCek_Click(object sender, EventArgs e)
        {
            if (selectedRecord != null)
            {
                try
                {
                    Cursor = Cursors.WaitCursor;
                    var response = await KlinikAPI.PrescriptionEndpoint.GetPrescriptionList(selectedRecord.Kode);
                    if (response != null)
                    {
                        dgvPrescriptionPayments.Rows.Clear();

                        if (response.Data.DetailResepObats != null)
                        {
                            foreach (PrescriptionDetail item in response.Data.DetailResepObats)
                            {
                                dgvPrescriptionPayments.Rows.Add(new object[]
                                {
                                item.Kode,
                                item.KodeObat,
                                response.Data.KodeRekamMedis,
                                response.Data.RekamMedis.CreatedAt.ToString("dd MMM yyyy HH:mm"),
                                item.Obat.NamaObat,
                                item.Obat.TipeObat.Nama,
                                item.Obat.SatuanObat.Nama,
                                item.Harga?.ToString("C"),
                                item.Kuantitas,
                                item.Total?.ToString("C"),
                                item.AturanPakai,
                                response.Data.Status
                                });
                            }
                        }
                    }
                }
                catch (Exception)
                {
                    MessageBox.Show("Gagal memuat data resep obat");
                }
                finally
                {
                    Cursor = Cursors.Default;
                }
            }
        }
    }
}
