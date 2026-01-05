using KlinikFrontEnd.API.Models;
using KlinikFrontEnd.API;
using System;
using System.Data;
using System.Linq;
using System.Windows.Forms;
using KlinikFrontEnd.API.Endpoints;
using System.Threading.Tasks;
using System.Collections.Generic;

namespace KlinikFrontEnd.FormDialog
{
    public partial class AdvancedAssesementFormDialog : Form
    {
        private MedicalRecord editMedicalRecord;
        private Patient patient;

        private Diagnose selectedDiagnose;
        private List<Diagnose> diagnoses;

        private bool InputValid()
        {
            if (txtRegisterKeluhanAwal.Text.Length == 0)
            {
                MessageBox.Show("Keluhan awal tidak boleh kosong");
                return false;
            }

            return true;
        }

        private void ClearForm()
        {
            txtRegisterAlamatPasien.Clear();
            txtRegisterNamaPasien.Clear();
            numRegisterBeratBadan.Value = 0;
            numRegisterDenyutNadi.Value = 0;
            numRegisterRatePernafasan.Value = 0;
            numRegisterSuhuTubuh.Value = 0;
            numRegisterTDDiastol.Value = 0;
            numRegisterTDSistole.Value = 0;
            numRegisterTinggiBadan.Value = 0;
            txtRegisterKeluhanAwal.Clear();
        }

        public AdvancedAssesementFormDialog()
        {
            InitializeComponent();
        }

        public AdvancedAssesementFormDialog(int patientId, int recordId)
        {
            InitializeComponent();
            LoadRecordData(patientId, recordId);
            comboJenisTindakan.SelectedIndex = 0;
        }

        private async void LoadRecordData(int patientId, int recordId)
        {
            try
            {
                Cursor = Cursors.WaitCursor;
                var medicalRecord = await KlinikAPI.MedicalRecordEndpoint.GetRecord(patientId, recordId);

                editMedicalRecord = medicalRecord.Data;
                patient = medicalRecord.Data.Patient;

                txtRegisterNamaPasien.Text = editMedicalRecord.Patient.NamaPasien;

                txtRegisterAlamatPasien.Text = patient.Kelurahan + ", " + patient.Kecamatan + ", " + patient.Kabupaten + ", " + patient.Propinsi;
                if (patient.Kelurahan == null || patient.Kecamatan == null || patient.Kabupaten == null || patient.Propinsi == null) txtRegisterAlamatPasien.Text = patient.Alamat;

                txtAlergiObat.Text = patient.AlergiObat;

                numRegisterTinggiBadan.Value = editMedicalRecord.TinggiBadan ?? 0;
                numRegisterBeratBadan.Value = editMedicalRecord.BeratBadan ?? 0;
                numRegisterSuhuTubuh.Value = editMedicalRecord.SuhuTubuh ?? 0;
                numRegisterRatePernafasan.Value = editMedicalRecord.RatePernafasan ?? 0;
                numRegisterDenyutNadi.Value = editMedicalRecord.DenyutNadi ?? 0;
                numRegisterTDDiastol.Value = editMedicalRecord.TekananDarahDiastole ?? 0;
                numRegisterTDSistole.Value = editMedicalRecord.TekananDarahSistole ?? 0;

                txtRegisterKeluhanAwal.Text = editMedicalRecord.KeluhanAwal;

                txtKeluhanTambahan.Text = editMedicalRecord.KeluhanTambahan;
                txtDiagnosaAkhir.Text = editMedicalRecord.DiagnosaAkhir;

                btnResepkanObat.Visible = editMedicalRecord.DiagnosaAkhir != null;

                var response = await KlinikAPI.DiagnoseEndpoint.GetAll();
                diagnoses = response.Data;

                var diagnoseNames = diagnoses.Select(d => d.Nama).ToList();
                var autoCompleteSource = new AutoCompleteStringCollection();
                autoCompleteSource.AddRange(diagnoseNames.ToArray());

                txtDiagnosaAkhir.AutoCompleteCustomSource = autoCompleteSource;

                comboJenisTindakan.Text = editMedicalRecord.JenisTindakan;
            }
            catch (Exception)
            {
                MessageBox.Show("Gagal memuat detail rekam medis: ");
            }
            Cursor = Cursors.Default;
        }

        private async void btnPendaftaranTambah_Click(object sender, EventArgs e)
        {
            if (InputValid())
            {
                Cursor = Cursors.WaitCursor;
                try
                {
                    var records = new API.DTO.MedicalRecordDTO
                    {
                        TinggiBadan = numRegisterTinggiBadan.Value,
                        BeratBadan = numRegisterBeratBadan.Value,
                        SuhuTubuh = numRegisterSuhuTubuh.Value,
                        TekananDarahDiastole = Convert.ToInt32(numRegisterTDDiastol.Value),
                        TekananDarahSistole = Convert.ToInt32(numRegisterTDSistole.Value),
                        RatePernafasan = Convert.ToInt32(numRegisterRatePernafasan.Value),
                        DenyutNadi = Convert.ToInt32(numRegisterDenyutNadi.Value),
                        KeluhanAwal = txtRegisterKeluhanAwal.Text,
                        KeluhanTambahan = txtKeluhanTambahan.Text,
                        DiagnosaAkhir = txtDiagnosaAkhir.Text,
                        JenisTindakan = comboJenisTindakan.Text,
                    };
                    var result = await KlinikAPI.MedicalRecordEndpoint.UpdateRecord(records, editMedicalRecord.Patient.NoPasien, editMedicalRecord.Kode);

                    MessageBox.Show("Data tersimpan!", "Informasi");

                    btnResepkanObat.Visible = result.Data.DiagnosaAkhir != null;
                }
                catch (Exception ex)
                {
                    MessageBox.Show("Gagal menyimpan data");
                }
                Cursor = Cursors.Default;
            }
        }

        private void btnPendaftaranHapus_Click(object sender, EventArgs e)
        {
            Dispose();
        }

        private async void btnResepkanObat_Click(object sender, EventArgs e)
        {
            try
            {
                var apiResponse = await KlinikAPI.MedicalRecordEndpoint.GetRecord(editMedicalRecord.NoPasien, editMedicalRecord.Kode);
                editMedicalRecord = apiResponse.Data;

                Cursor = Cursors.WaitCursor;
                new DoctorPrescriptionFormDialog(editMedicalRecord).ShowDialog();
            }
            catch (Exception)
            {
                MessageBox.Show("Gagal memuat penyiapan resep obat", "Error");
            }
            Cursor = Cursors.Default;
        }

        private void btnRiwayatPemeriksaan_Click(object sender, EventArgs e)
        {
            new PatientRecordHistoryDialog(patient).ShowDialog();
        }

        private void txtDiagnosaAkhir_TextChanged(object sender, EventArgs e)
        {
            if (diagnoses != null) selectedDiagnose = diagnoses.Where(d => d.Nama.ToLower().StartsWith(txtDiagnosaAkhir.Text.ToLower())).FirstOrDefault();
            else selectedDiagnose = null;
        }
    }
}
