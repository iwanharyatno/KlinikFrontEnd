using KlinikFrontEnd.API;
using KlinikFrontEnd.API.Endpoints;
using KlinikFrontEnd.API.Models;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace KlinikFrontEnd.FormDialog
{
    using static GlobalVariables;
    public partial class RegisterFormDialog : Form
    {
        private Patient register_selectedPatient;
        private MedicalRecord editMedicalRecord = null;

        public RegisterFormDialog(int medId)
        {
            InitializeComponent();
            Register_LoadUserData(medId);

            txtRegisterNamaPasien.Enabled = false;
            btnPendaftaranTambah.Text = "Simpan";
        }

        private async void Register_LoadUserData(int medId)
        {
            if (Cursor != Cursors.WaitCursor) Cursor = Cursors.WaitCursor;
            txtRegisterNamaPasien.Enabled = false;
            try
            {
                if (register_patientsData == null || register_patientsData.Count == 0)
                {
                    var apiResponse = await KlinikAPI.PatientEndpoint.GetAllPatients();
                    register_patientsData = apiResponse.Data;
                }

                var medRecords = await KlinikAPI.MedicalRecordEndpoint.GetFullMedicalRecord(medId);
                editMedicalRecord = medRecords.Data;
                register_selectedPatient = medRecords.Data.Patient;

                var patientsName = register_patientsData.Select(d => d.NamaPasien);
                var patientsAutoCompletsSource = new AutoCompleteStringCollection();
                patientsAutoCompletsSource.AddRange(patientsName.ToArray());

                txtRegisterNamaPasien.AutoCompleteCustomSource = patientsAutoCompletsSource;

                txtRegisterNamaPasien.Text = register_selectedPatient.NamaPasien;
                txtRegisterAlamatPasien.Text = register_selectedPatient.Kelurahan + ", " + register_selectedPatient.Kecamatan + ", " + register_selectedPatient.Kabupaten + ", " + register_selectedPatient.Propinsi;

                txtAlergiObat.Text = editMedicalRecord.Patient.AlergiObat;

                numRegisterBeratBadan.Value = editMedicalRecord.BeratBadan ?? 0;
                numRegisterDenyutNadi.Value = editMedicalRecord.DenyutNadi ?? 0;
                numRegisterRatePernafasan.Value = editMedicalRecord.RatePernafasan ?? 0;
                numRegisterSuhuTubuh.Value = editMedicalRecord.SuhuTubuh ?? 0;
                numRegisterTDDiastol.Value = editMedicalRecord.TekananDarahDiastole ?? 0;
                numRegisterTDSistole.Value = editMedicalRecord.TekananDarahSistole ?? 0;
                numRegisterTinggiBadan.Value = editMedicalRecord.TinggiBadan ?? 0;

                txtRegisterKeluhanAwal.Text = editMedicalRecord.KeluhanAwal;
            }
            catch (Exception)
            {
                MessageBox.Show("Gagal memuat data");
            }
            txtRegisterNamaPasien.Enabled = true;
            Cursor = Cursors.Default;
        }

        private async void Register_LoadUserData()
        {
            if (Cursor != Cursors.WaitCursor) Cursor = Cursors.WaitCursor;
            txtRegisterNamaPasien.Enabled = false;
            linkCariData.Enabled = false;
            linkPasienBaru.Enabled = false;
            try
            {
                if (register_patientsData == null || register_patientsData.Count == 0)
                {
                    var apiResponse = await KlinikAPI.PatientEndpoint.GetAllPatients();
                    register_patientsData = apiResponse.Data;
                }

                var patientsName = register_patientsData.Select(d => d.NamaPasien);
                var patientsAutoCompletsSource = new AutoCompleteStringCollection();
                patientsAutoCompletsSource.AddRange(patientsName.ToArray());

                txtRegisterNamaPasien.AutoCompleteCustomSource = patientsAutoCompletsSource;
            }
            catch (Exception)
            {
                MessageBox.Show("Gagal memuat data");
            }
            txtRegisterNamaPasien.Enabled = true;
            linkCariData.Enabled = true;
            linkPasienBaru.Enabled = true;
            Cursor = Cursors.Default;
        }

        private bool Register_InputValid()
        {
            if (txtRegisterKeluhanAwal.Text.Length == 0)
            {
                MessageBox.Show("Keluhan awal tidak boleh kosong");
                return false;
            }

            return true;
        }

        private void Register_CLearForm()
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

        public RegisterFormDialog()
        {
            InitializeComponent();
            Register_LoadUserData();
        }

        public RegisterFormDialog(MedicalRecord medicalRecord)
        {
            InitializeComponent();
            editMedicalRecord = medicalRecord;
            Register_LoadUserData();
        }

        private void txtRegisterNamaPasien_TextChanged(object sender, EventArgs e)
        {
            if (register_patientsData.Count == 0) return;
            var patient = register_patientsData.Where(d => d.NamaPasien.ToLower().StartsWith(txtRegisterNamaPasien.Text.ToLower())).FirstOrDefault();
            if (patient == null)
            {
                txtRegisterAlamatPasien.Clear();
                register_selectedPatient = null;

                return;
            }
            txtRegisterAlamatPasien.Text = patient.Kelurahan + ", " + patient.Kecamatan + ", " + patient.Kabupaten + ", " + patient.Propinsi;
            if (patient.Kelurahan == null || patient.Kecamatan == null || patient.Kabupaten == null || patient.Propinsi == null) txtRegisterAlamatPasien.Text = patient.Alamat;
            txtAlergiObat.Text = patient.AlergiObat;
            register_selectedPatient = patient;
        }

        private async void btnPendaftaranTambah_Click(object sender, EventArgs e)
        {
            if (Register_InputValid())
            {
                Cursor = Cursors.WaitCursor;
                try
                {
                    if (editMedicalRecord != null)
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
                            AlergiObat = txtAlergiObat.Text,
                        };
                        await KlinikAPI.MedicalRecordEndpoint.UpdateRecord(records, register_selectedPatient.NoPasien, editMedicalRecord.Kode);
                    } else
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
                            AlergiObat = txtAlergiObat.Text,
                        };
                        await KlinikAPI.MedicalRecordEndpoint.InsertRecord(records, register_selectedPatient.NoPasien);
                    }

                    Register_CLearForm();
                    Dispose();
                }
                catch (Exception)
                {

                    throw;
                }
                Cursor = Cursors.Default;
            }
        }

        private void btnPendaftaranHapus_Click(object sender, EventArgs e)
        {
            Dispose();
        }

        private void linkLabel1_LinkClicked(object sender, LinkLabelLinkClickedEventArgs e)
        {
            var searchDialog = new SearchPatientDialog();
            searchDialog.StartSearch(register_patientsData);

            if (searchDialog.SelectedPatient != null)
            {
                var patient = searchDialog.SelectedPatient;
                txtRegisterNamaPasien.Text = patient.NamaPasien;
                txtRegisterAlamatPasien.Text = patient.Kelurahan + ", " + patient.Kecamatan + ", " + patient.Kabupaten + ", " + patient.Propinsi;
                if (patient.Kelurahan == null || patient.Kecamatan == null || patient.Kabupaten == null || patient.Propinsi == null) txtRegisterAlamatPasien.Text = patient.Alamat;

                txtAlergiObat.Text = patient.AlergiObat;

                register_selectedPatient = searchDialog.SelectedPatient;
            }
        }

        private void linkLabel1_LinkClicked_1(object sender, LinkLabelLinkClickedEventArgs e)
        {
            new PatientFormDialog().ShowDialog();
            RefreshUserData();
        }

        private void RefreshUserData()
        {
            var patientsName = register_patientsData.Select(d => d.NamaPasien);
            var patientsAutoCompletsSource = new AutoCompleteStringCollection();
            patientsAutoCompletsSource.AddRange(patientsName.ToArray());

            txtRegisterNamaPasien.AutoCompleteCustomSource = patientsAutoCompletsSource;
        }
    }
}
