using KlinikFrontEnd.API;
using KlinikFrontEnd.API.Endpoints;
using KlinikFrontEnd.API.Models;
using KlinikFrontEnd.FormDialog;
using KlinikFrontEnd.FormDialog.Settings;
using KlinikFrontEnd.Utils;
using Newtonsoft.Json;
using Newtonsoft.Json.Linq;
using Newtonsoft.Json.Schema;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Globalization;
using System.Linq;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace KlinikFrontEnd
{
    using static GlobalVariables;
    public partial class MainMenuForm : Form
    {
        private LaravelReverbWebsocket reverbWebsocket = new LaravelReverbWebsocket();

        public MainMenuForm()
        {
            InitializeComponent();

            reverbWebsocket.OnOpen = (sender, e) =>
            {
                reverbWebsocket.Subscribe("rekam_medis");
            };

            reverbWebsocket.OnMessage = (sender, e) =>
            {
                var obj = JObject.Parse(e.Data);
                JSchema broadcastReverbSchema = JSchema.Parse(/*lang=json*/ @"{
    'type':'object',
    'properties': {
        'event':{'type':'string'},
        'data':{'type':'string'},
        'channel':{'value': 'rekam_medis'}
    }
}");
                if (!obj.IsValid(broadcastReverbSchema)) return;
                var data = obj.ToString();
                var response = JsonConvert.DeserializeObject<ReverbMessage>(data);

                if (response.Channel != "rekam_medis") return;
                var responseData = JsonConvert.DeserializeObject<ReverbMessageData>(response.Data);
                if (responseData.Message == null) return;
                var record = JsonConvert.DeserializeObject<MedicalRecord>(responseData.Message);

                switch (response.Event)
                {
                    case "insert":
                        Invoke(new Action(() => AddLiveAdvMedicalRecord(record)));
                        break;
                    case "delete":
                        Invoke(new Action(() => RemoveLiveAdvMedicalRecord(record)));
                        break;
                }
            };

            reverbWebsocket.OnError = (sender, e) =>
            {
                MessageBox.Show("Tidak dapat memperbarui data secara otomatis. Gunakan tombol refresh. " + e.Message, "Warning");
            };
        }

        protected override void OnShown(EventArgs e)
        {
            ShowTabsBasedOnRole();
            LoadData();
        }

        private void ShowTabsBasedOnRole()
        {
            var userRoles = CurrentUser.Roles.Select(d => d.Name).ToList();

            tabSiKlinik.TabPages.Remove(tabRegister);
            tabSiKlinik.TabPages.Remove(tabAdvancedAssesement);
            tabSiKlinik.TabPages.Remove(tabPayment);
            tabSiKlinik.TabPages.Remove(tabSkd);
            tabSiKlinik.TabPages.Remove(tabPengaturan);
            tabSiKlinik.TabPages.Remove(tabInsight);

            homeButton_PemeriksaanLanjutan.Visible = false;
            homeButton_Pendaftaran.Visible = false;
            homeButton_TebusOBat.Visible = false;
            homeButton_PrintSKD.Visible = false;

            btnPengaturanDataObat.Visible = false;
            btnPengaturanPasien.Visible = false;
            btnPengaturanTipeObat.Visible = false;
            btnPengaturanPrinter.Visible = false;
            btnPengaturanSatuan.Visible = false;

            if (userRoles.Contains("Owner"))
            {
                tabSiKlinik.TabPages.AddRange(new TabPage[]
                {
                    tabInsight,
                    tabRegister,
                    tabAdvancedAssesement,
                    tabPayment,
                    tabSkd,
                    tabPengaturan,
                });
                homeButton_PemeriksaanLanjutan.Visible = true;
                homeButton_Pendaftaran.Visible = true;
                homeButton_PrintSKD.Visible = true;
                homeButton_TebusOBat.Visible = true;

                btnPengaturanDataObat.Visible = true;
                btnPengaturanPasien.Visible = true;
                btnPengaturanTipeObat.Visible = true;
                btnPengaturanPrinter.Visible = true;
                btnPengaturanSatuan.Visible = true;
            }

            if (userRoles.Contains("Doctor"))
            {
                tabSiKlinik.TabPages.AddRange(new TabPage[]
                {
                    tabAdvancedAssesement,
                    tabSkd,
                    tabPengaturan
                });
                homeButton_PemeriksaanLanjutan.Visible = true;
                homeButton_PrintSKD.Visible = true;

                btnPengaturanDataObat.Visible = true;
                btnPengaturanPasien.Visible = true;
                btnPengaturanTipeObat.Visible = true;
                btnPengaturanPrinter.Visible = true;
                btnPengaturanSatuan.Visible = true;
            }

            if (userRoles.Contains("Assistant"))
            {
                tabSiKlinik.TabPages.AddRange(new TabPage[]
                {
                    tabRegister
                });
                homeButton_Pendaftaran.Visible = true;
            }

            if (userRoles.Contains("Pharmacist"))
            {
                tabSiKlinik.TabPages.AddRange(new TabPage[]
                {
                    tabPayment,
                    tabPengaturan,
                });
                homeButton_TebusOBat.Visible = true;

                btnPengaturanPrinter.Visible = true;
            }
        }

        private async void btnKeluar_Click(object sender, EventArgs e)
        {
            if (reverbWebsocket.IsAlive)
            {
                reverbWebsocket.Close();
            }
            await Logout();
            Back();
        }

        private async Task Logout()
        {
            Cursor = Cursors.WaitCursor;
            await KlinikAPI.AuthEndpoint.Logout();
            Cursor = Cursors.Default;
        }

        private void tabRegister_SelectedIndexChanged(object sender, EventArgs e)
        {
            LoadData();
        }

        private void LoadData()
        {

            if (tabSiKlinik.SelectedTab == tabRegister)
            {
                Register_LoadData();
            }
            if (tabSiKlinik.SelectedTab == tabHome)
            {
                Home_LoadData();
            }
            if (tabSiKlinik.SelectedTab == tabAdvancedAssesement)
            {
                AdvancedAssesement_LoadData();
            }
            if (tabSiKlinik.SelectedTab == tabPayment)
            {
                Payment_LoadUserData();
            }
            if (tabSiKlinik.SelectedTab == tabSkd)
            {
                Skd_LoadUserData();
            }
        }

        private List<MedicalRecord> adv_medicalRecords = new List<MedicalRecord>();
        private void AddLiveAdvMedicalRecord(MedicalRecord record)
        {
            adv_medicalRecords.Add(record);
            adv_medicalRecords = adv_medicalRecords.OrderBy(d => d.Status).ToList();
            if (!register_patientsData.Where(d => d.NoPasien == record.Patient.NoPasien).Any())
            {
                register_patientsData.Add(record.Patient);
            }
            AdvancedAssesement_Refresh();
        }

        private void RemoveLiveAdvMedicalRecord(MedicalRecord record)
        {
            var index = adv_medicalRecords.FindIndex(d => d.Kode == record.Kode);
            if (index < 0) return;

            adv_medicalRecords.RemoveAt(index);

            AdvancedAssesement_Refresh();
        }

        private void AdvancedAssesement_Refresh()
        {
            if (adv_medicalRecords != null)
            {
                dgvAdvancedAssesement.Rows.Clear();
                foreach (MedicalRecord record in adv_medicalRecords)
                {
                    var umur = record.Patient.Umur;
                    if (umur == null && record.Patient.TanggalLahir != null)
                    {
                        var tglLahir = DateTime.ParseExact(record.Patient.TanggalLahir, "yyyy-MM-dd", CultureInfo.InvariantCulture);
                        umur = (DateTime.Now - tglLahir).Days / 365;
                    }
                    dgvAdvancedAssesement.Rows.Add(new object[]
                    {
                        record.Kode,
                        record.Status,
                        record.NoPasien,
                        record.NoAntrian,
                        record.Patient.NamaPasien,
                        umur + " th",
                        record.TinggiBadan + " cm",
                        record.BeratBadan + " Kg",
                        record.DenyutNadi + " bpm",
                        record.SuhuTubuh + " °C",
                        record.TekananDarahSistole + "/" + record.TekananDarahDiastole + " mMHg",
                        record.RatePernafasan,
                        record.KeluhanAwal,
                        record.KeluhanTambahan,
                        record.Patient.AlergiObat,
                        record.DiagnosaAkhir,
                        record.CreatedAt
                    });
                }
            }
        }

        private async void AdvancedAssesement_LoadData()
        {
            Cursor = Cursors.WaitCursor;
            try
            {
                var result = await KlinikAPI.MedicalRecordEndpoint.GetAllMedicalRecords();
                dgvAdvancedAssesement.Rows.Clear();
                adv_medicalRecords = result.Data;
                foreach (MedicalRecord record in result.Data)
                {
                    var umur = record.Patient.Umur;
                    if (umur == null && record.Patient.TanggalLahir != null)
                    {
                        var tglLahir = DateTime.ParseExact(record.Patient.TanggalLahir, "yyyy-MM-dd", CultureInfo.InvariantCulture);
                        umur = (DateTime.Now - tglLahir).Days / 365;
                    }
                    dgvAdvancedAssesement.Rows.Add(new object[]
                    {
                        record.Kode,
                        record.Status,
                        record.NoPasien,
                        record.NoAntrian,
                        record.Patient.NamaPasien,
                        umur + " th",
                        record.TinggiBadan + " cm",
                        record.BeratBadan + " Kg",
                        record.DenyutNadi + " bpm",
                        record.SuhuTubuh + " °C",
                        record.TekananDarahSistole + "/" + record.TekananDarahDiastole + " mMHg",
                        record.RatePernafasan,
                        record.KeluhanAwal,
                        record.KeluhanTambahan,
                        record.Patient.AlergiObat,
                        record.DiagnosaAkhir,
                        record.CreatedAt
                    });
                }

                if (!reverbWebsocket.IsAlive)
                {
                    reverbWebsocket.ConnectAsync();
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Gagal memuat data: " + ex.Message);
            }
            Cursor = Cursors.Default;
        }

        private void Home_LoadData()
        {
            txtGreetings.Text = "Halo, selamat datang " + CurrentUser.Nama + "!";
        }

        private async void Register_LoadData()
        {
            Cursor = Cursors.WaitCursor;
            try
            {
                var result = await KlinikAPI.MedicalRecordEndpoint.GetAllMedicalRecords();
                dgvRegistration.Rows.Clear();
                foreach (MedicalRecord record in result.Data)
                {
                    var umur = record.Patient.Umur;
                    if (umur == null && record.Patient.TanggalLahir != null)
                    {
                        var tglLahir = DateTime.ParseExact(record.Patient.TanggalLahir, "yyyy-MM-dd", CultureInfo.InvariantCulture);
                        umur = (DateTime.Now - tglLahir).Days / 365;
                    }
                    dgvRegistration.Rows.Add(new object[]
                    {
                        record.Kode,
                        record.NoPasien,
                        record.NoAntrian,
                        record.Patient.NamaPasien,
                        umur + " th",
                        record.TinggiBadan + " cm",
                        record.BeratBadan + " Kg",
                        record.DenyutNadi + " bpm",
                        record.SuhuTubuh + " °C",
                        record.TekananDarahSistole + "/" + record.TekananDarahDiastole + " mMHg",
                        record.RatePernafasan,
                        record.KeluhanAwal,
                        record.Patient.AlergiObat,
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

        protected override async void OnClosing(CancelEventArgs e)
        {
            e.Cancel = true;
            await Logout();
            Back();
        }

        private void Back()
        {
            Dispose();
            loginForm.Show();
        }

        private void btnPendaftaranTambah_Click(object sender, EventArgs e)
        {
            new RegisterFormDialog().ShowDialog();
            Register_LoadData();
        }

        private void btnPendaftaran_Click(object sender, EventArgs e)
        {
            tabSiKlinik.SelectedTab = tabRegister;
        }

        private int SelectedPatientId = -1;
        private int SelectedRecordId = -1;
        private string adv_SelectedPatientString = "";
        private string adv_SelectedPatientStatus = "";

        private void dgvAdvancedAssesement_SelectionChanged(object sender, EventArgs e)
        {
            if (dgvAdvancedAssesement.SelectedRows.Count > 0)
            {
                var row = dgvAdvancedAssesement.SelectedRows[0];

                SelectedPatientId = Convert.ToInt32(row.Cells[dgvAdvancedAssesementColumnNoPasien.Index].Value.ToString());
                SelectedRecordId = Convert.ToInt32(row.Cells[dgvAdvancedAssesementColumnKode.Index].Value.ToString());

                adv_SelectedPatientString = "Nomor antrian: " + row.Cells[dgvAdvancedAssesementColumnNoAntrian.Index].Value.ToString() + "; Atas nama: " + row.Cells[dgvAdvancedAssesementColumnNamaPasien.Index].Value.ToString();
                adv_SelectedPatientStatus = row.Cells[dgvAdvancedAssesementColumnStatus.Index].Value.ToString();
            }
        }

        private void btnAdvancedAssesmentEdit_Click(object sender, EventArgs e)
        {
            StartAdvancedAssesement();
        }

        private void StartAdvancedAssesement()
        {
            new AdvancedAssesementFormDialog(SelectedPatientId, SelectedRecordId).ShowDialog();
            AdvancedAssesement_LoadData();
        }

        private void btnPemeriksaanLanjutan_Click(object sender, EventArgs e)
        {
            tabSiKlinik.SelectedTab = tabAdvancedAssesement;
        }

        private async void btnPaymentCek_Click(object sender, EventArgs e)
        {
            if (payment_selectedPatient != null)
            {
                try
                {
                    Cursor = Cursors.WaitCursor;
                    var records = await KlinikAPI.MedicalRecordEndpoint.GetPatientRecords(payment_selectedPatient.NoPasien, new API.DTO.PatientRecordsQuery
                    {
                        Limit = 5
                    });

                    comboPaymentPemeriksaan.ValueMember = "Kode";
                    comboPaymentPemeriksaan.DisplayMember = "CreatedAt";
                    comboPaymentPemeriksaan.DataSource = records.Data;
                }
                catch (Exception ex)
                {
                    MessageBox.Show("Gagal memuat data pasien", "Error");
                }
                finally
                {
                    Cursor = Cursors.Default;
                }
            }
        }

        private Patient payment_selectedPatient = null;

        private async void Payment_LoadUserData()
        {
            if (Cursor != Cursors.WaitCursor) Cursor = Cursors.WaitCursor;
            txtPaymentNamaPasien.Enabled = false;
            linkPaymentCariPasien.Enabled = false;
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

                txtPaymentNamaPasien.AutoCompleteCustomSource = patientsAutoCompletsSource;
            }
            catch (Exception)
            {
                MessageBox.Show("Gagal memuat data");
            }
            Cursor = Cursors.Default;
            txtPaymentNamaPasien.Enabled = true;
            linkPaymentCariPasien.Enabled = true;
        }

        private void txtPaymentNamaPasien_TextChanged(object sender, EventArgs e)
        {
            if (register_patientsData == null) return;
            if (register_patientsData.Count == 0) return;
            var patient = register_patientsData.Where(d => d.NamaPasien.ToLower().StartsWith(txtPaymentNamaPasien.Text.ToLower())).FirstOrDefault();
            if (patient == null)
            {
                txtPaymentAlamatPasien.Clear();
                payment_selectedPatient = null;

                return;
            }
            txtPaymentAlamatPasien.Text = patient.Kelurahan + ", " + patient.Kecamatan + ", " + patient.Kabupaten + ", " + patient.Propinsi;
            if (patient.Kelurahan == null || patient.Kecamatan == null || patient.Kabupaten == null || patient.Propinsi == null) txtPaymentAlamatPasien.Text = patient.Alamat;
            payment_selectedPatient = patient;
        }

        private async void btnPaymentCek_Click_1(object sender, EventArgs e)
        {
            var selectedRecord = comboPaymentPemeriksaan.SelectedItem as MedicalRecord;
            btnPaymentPay.Enabled = true;
            if (selectedRecord != null)
            {
                try
                {
                    Cursor = Cursors.WaitCursor;
                    var response = await KlinikAPI.PrescriptionEndpoint.GetPrescriptionList(selectedRecord.Kode);
                    if (response != null)
                    {
                        dgvPrescriptionPayments.Rows.Clear();

                        if (response.Data.Status == "Lunas")
                        {
                            btnPaymentPay.Enabled = false;
                        }
                        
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

        private void btnPaymentPay_Click(object sender, EventArgs e)
        {
            var selectedRecord = comboPaymentPemeriksaan.SelectedItem as MedicalRecord;
            new MedicinePaymentDialog(selectedRecord).ShowDialog();
        }

        private void btnTebusObat_Click(object sender, EventArgs e)
        {
            tabSiKlinik.SelectedTab = tabPayment;
        }

        private void homeButton_PrintSKD_Click(object sender, EventArgs e)
        {
            tabSiKlinik.SelectedTab = tabSkd;
        }

        private void btnSkdCetakSurat_Click(object sender, EventArgs e)
        {
            var printer = new MedicalCertificatePrintUtility(new MedicalCertificate
            {
                CertificateNumber = txtNoSurat.Text,
                DoctorName = "CHASAN",
                EndDate = dtpSKDEnd.Value.ToString("dd/MM/yyyy"),
                StartDate = dtpSKDStart.Value.ToString("dd/MM/yyyy"),
                IssueDate = DateTime.Now.ToString("dd MMMM yyyy", new CultureInfo("id_ID")),
                PatientAddress = txtSkdAlamat.Text,
                PatientAge = txtSkdUmur.Text,
                PatientName = txtSkdNamaPasien.Text,
                PatientOccupation = txtSkdPekerjaan.Text,
                SickDuration = skd_CalculateLamaIstirahat().ToString(),
            });
            printer.OnPrinting += SkdPrinter_OnPrinting;
            printer.ShowPrintPreview();

            skd_Reset();
        }

        private async void SkdPrinter_OnPrinting(object sender, EventArgs e)
        {
            if (!skd_saved)
            {
                try
                {
                    Cursor = Cursors.WaitCursor;
                    var response = await KlinikAPI.MedicalLetterEndpoint.CreateMedicalLetter(new API.DTO.MedicalLetterDTO
                    {
                        Alamat = txtSkdAlamat.Text,
                        MulaiIstirahat = dtpSKDStart.Value.Date.ToString("yyyy-MM-dd"),
                        NamaPasien = txtSkdNamaPasien.Text,
                        NoBulan = skd_currentNumbers.NoBulan,
                        NoSurat = skd_currentNumbers.NoSurat,
                        NoSuratFull = txtNoSurat.Text,
                        NoTahun = skd_currentNumbers.NoTahun,
                        Pekerjaan = txtSkdPekerjaan.Text,
                        SelesaiIstirahat = dtpSKDEnd.Value.Date.ToString("yyyy-MM-dd"),
                        Umur = txtSkdUmur.Text.Length != 0 ? Convert.ToInt32(txtSkdUmur.Text) : 0
                    });
                    skd_saved = true;
                }
                catch (Exception) { }
                finally
                {
                    Cursor = Cursors.Default;
                }
            }
        }

        private bool skd_saved = false;
        private CurrentNumbers skd_currentNumbers;

        private async void Skd_LoadUserData()
        {
            if (Cursor != Cursors.WaitCursor) Cursor = Cursors.WaitCursor;
            txtSkdNamaPasien.Enabled = false;
            linkSkdCariData.Enabled = false;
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

                txtSkdNamaPasien.AutoCompleteCustomSource = patientsAutoCompletsSource;

                skd_Clear();

                var numberResponse = await KlinikAPI.MedicalLetterEndpoint.GetCurrentNumbers();
                skd_currentNumbers = numberResponse.Data;
                txtNoSurat.Text = skd_currentNumbers.NoSurat + "/SKD/" + skd_currentNumbers.NoBulan + "/" + skd_currentNumbers.NoTahun;
            }
            catch (Exception)
            {
                MessageBox.Show("Gagal memuat data");
            }
            txtSkdNamaPasien.Enabled = true;
            linkSkdCariData.Enabled = true;
            Cursor = Cursors.Default;
        }

        private void txtSkdNamaPasien_TextChanged(object sender, EventArgs e)
        {
            if (register_patientsData.Count == 0 || checkTulisSkdManual.Checked) return;
            var patient = register_patientsData.Where(d => d.NamaPasien.ToLower().StartsWith(txtSkdNamaPasien.Text.ToLower())).FirstOrDefault();
            if (patient == null)
            {
                txtSkdAlamat.Clear();
                txtSkdPekerjaan.Clear();
                txtSkdUmur.Clear();
                return;
            }
            txtSkdAlamat.Text = patient.Kelurahan + ", " + patient.Kecamatan + ", " + patient.Kabupaten + ", " + patient.Propinsi;
            if (patient.Kelurahan == null || patient.Kecamatan == null || patient.Kabupaten == null || patient.Propinsi == null) txtSkdAlamat.Text = patient.Alamat;

            txtSkdPekerjaan.Text = patient.Pekerjaan;
            var umur = patient.Umur;
            if (umur == null && patient.TanggalLahir != null)
            {
                var tglLahir = DateTime.ParseExact(patient.TanggalLahir, "yyyy-MM-dd", CultureInfo.InvariantCulture);
                umur = (DateTime.Now - tglLahir).Days / 365;
            }
            txtSkdUmur.Text = umur?.ToString();
        }

        private void button1_Click(object sender, EventArgs e)
        {
            new MedicineSettingDialog().ShowDialog();
        }

        private void btnTipe_Click(object sender, EventArgs e)
        {
            new MedicineTypeSettingDialog().ShowDialog();
        }

        private void btnSatuan_Click(object sender, EventArgs e)
        {
            new MedicineUnitSettingDialog().ShowDialog();
        }

        private void button1_Click_1(object sender, EventArgs e)
        {
            new PatientSettingDialog().ShowDialog();
        }

        private async void btnPanggilPasien_Click(object sender, EventArgs e)
        {
            var confirm = MessageBox.Show("Panggil '" + adv_SelectedPatientString + "' untuk pemeriksaan lanjutan?", "Konfirmasi", MessageBoxButtons.YesNo, MessageBoxIcon.Question);
            if (confirm == DialogResult.Yes)
            {
                await CallPatient();
            }
            AdvancedAssesement_LoadData();
        }

        private async Task CallPatient()
        {
            Cursor = Cursors.WaitCursor;
            await KlinikAPI.MedicalRecordEndpoint.ChangeStatus(SelectedRecordId, "Selesai");
            Cursor = Cursors.Default;

            StartAdvancedAssesement();
        }

        private void dgvAdvancedAssesement_CellFormatting(object sender, DataGridViewCellFormattingEventArgs e)
        {
            if (dgvAdvancedAssesement.Rows[e.RowIndex].Cells[dgvAdvancedAssesementColumnStatus.Index].Value.ToString() == "Menunggu")
            {
                e.CellStyle.BackColor = Color.LightYellow;
                e.CellStyle.SelectionBackColor = Color.DarkOrange;
                e.CellStyle.SelectionForeColor = Color.White;
            } else
            {
                e.CellStyle.BackColor = Color.LightGreen;
                e.CellStyle.SelectionBackColor = Color.Green;
                e.CellStyle.SelectionForeColor = Color.White;
            }
        }

        private void checkBox1_CheckedChanged(object sender, EventArgs e)
        {
            if (checkBox1.Checked)
            {
                txtNoSurat.Enabled = true;
            } else
            {
                txtNoSurat.Enabled = false;
                skd_Clear();
                Skd_LoadUserData();
            }
        }

        private async void txtNoSurat_TextChanged(object sender, EventArgs e)
        {
            if (txtNoSurat.Enabled)
            {
                Cursor = Cursors.WaitCursor;
                try
                {
                    var response = await KlinikAPI.MedicalLetterEndpoint.GetMedicalLetter(txtNoSurat.Text);
                    if (response != null)
                    {
                        txtSkdNamaPasien.Text = response.Data.NamaPasien;
                        txtSkdPekerjaan.Text = response.Data.Pekerjaan;
                        txtSkdUmur.Text = response.Data.Umur.ToString();
                        txtSkdAlamat.Text = response.Data.Alamat;
                        dtpSKDStart.Value = response.Data.MulaiIstirahat;
                        dtpSKDEnd.Value = response.Data.SelesaiIstirahat;
                        skd_saved = true;
                    } else
                    {
                        skd_saved = false;
                    }
                }
                catch (Exception)
                {
                    txtSkdNamaPasien.Text = "";
                    txtSkdAlamat.Text = "";
                    txtSkdPekerjaan.Text = "";
                    txtSkdUmur.Text = "";
                    dtpSKDStart.Value = DateTime.Now;
                    dtpSKDEnd.Value = DateTime.Now.AddDays(3);
                    skd_saved = false;
                }
                finally
                {
                    Cursor = Cursors.Default;
                }
            }
        }

        private void btnSKDClear_Click(object sender, EventArgs e)
        {
            skd_Reset();
        }

        private void skd_Reset()
        {
            skd_Clear();
            Skd_LoadUserData();
        }

        private void skd_Clear()
        {
            skd_saved = false;
            txtNoSurat.Text = "";
            txtSkdAlamat.Text = "";
            txtSkdNamaPasien.Text = "";
            txtSkdPekerjaan.Text = "";
            txtSkdUmur.Text = "";
            dtpSKDEnd.Value = DateTime.Now;
            dtpSKDEnd.Value = DateTime.Now.AddDays(3);
        }

        private void dtpSKDStart_ValueChanged(object sender, EventArgs e)
        {
            lblLamaIstirahat.Text = skd_CalculateLamaIstirahat().ToString();
        }

        private int skd_CalculateLamaIstirahat()
        {
            return (dtpSKDEnd.Value - dtpSKDStart.Value).Days + 1;
        }

        private void dtpSKDEnd_ValueChanged(object sender, EventArgs e)
        {
            lblLamaIstirahat.Text = skd_CalculateLamaIstirahat().ToString();
        }

        private void btnPendaftaranEdit_Click(object sender, EventArgs e)
        {
            new RegisterFormDialog(reg_SelectedRecordId).ShowDialog();
            Register_LoadData();
        }

        private async void btnPendaftaranHapus_Click(object sender, EventArgs e)
        {
            var confirm = MessageBox.Show("Yakin ingin menghapus data pendaftaran '" + reg_SelectedPatientString + "'?", "Konfirmasi", MessageBoxButtons.YesNo, MessageBoxIcon.Question);
            if (confirm == DialogResult.Yes)
            {
                try
                {
                    Cursor = Cursors.WaitCursor;
                    await KlinikAPI.MedicalRecordEndpoint.DeleteRecord(reg_SelectedRecordId);
                    Register_LoadData();
                }
                catch (Exception)
                {
                    MessageBox.Show("Terjadi kesalahan. Silahkan hubungi developer");
                }
                finally
                {
                    Cursor = Cursors.Default;
                }
            }
        }

        private string reg_SelectedPatientString = "";
        private int reg_SelectedRecordId = -1;

        private void dgvRegistration_SelectionChanged(object sender, EventArgs e)
        {
            if (dgvRegistration.SelectedRows.Count > 0)
            {
                var row = dgvRegistration.SelectedRows[0];

                reg_SelectedRecordId = Convert.ToInt32(row.Cells[dgvRegisterKodePeriksaColumn.Index].Value.ToString());
                reg_SelectedPatientString = "nomor antrian: " + row.Cells[dgvRegisterNoAntrianColumn.Index].Value.ToString() + ". atas nama: " + row.Cells[dgvRegisterNamaPasienColumn.Index].Value.ToString();
            }
        }

        private void btnCetakStiker_Click(object sender, EventArgs e)
        {
            var notes = new List<MedicineNote>();
            foreach (DataGridViewRow row in dgvPrescriptionPayments.Rows)
            {
                notes.Add(new MedicineNote
                {
                    MedicineName = row.Cells[dgvResepObatColumnNamaObat.Index].Value.ToString(),
                    Note = row.Cells[dgvResepObatColumnAturanPakai.Index].Value.ToString(),
                    PatientName = payment_selectedPatient.NamaPasien,
                    Date = DateTime.ParseExact(row.Cells[dgvResepObatColumnTanggalPeriksa.Index].Value.ToString(), "dd MMM yyyy HH:mm", CultureInfo.InvariantCulture),
                    NoteId = int.Parse(row.Cells[dgvResepObatColumnKode.Index].Value.ToString())
                });
            }

            var printDialog = new DailyMedicineConsumptionPrintUtility(notes);
            printDialog.DirectPrint();
        }

        private void btnDefaultPrinterSetting_Click(object sender, EventArgs e)
        {
            new PrinterSettingDialog().ShowDialog();
        }

        private void linkLabel1_LinkClicked(object sender, LinkLabelLinkClickedEventArgs e)
        {
            var formCariPasien = new SearchPatientDialog();
            formCariPasien.StartSearch(register_patientsData);

            if (formCariPasien.SelectedPatient != null)
            {
                var patient = formCariPasien.SelectedPatient;
                txtPaymentNamaPasien.Text = patient.NamaPasien;

                txtPaymentAlamatPasien.Text = patient.Kelurahan + ", " + patient.Kecamatan + ", " + patient.Kabupaten + ", " + patient.Propinsi;
                if (patient.Kelurahan == null || patient.Kecamatan == null || patient.Kabupaten == null || patient.Propinsi == null) txtPaymentAlamatPasien.Text = patient.Alamat;
            } else
            {
                txtPaymentNamaPasien.Text = "";
                txtPaymentAlamatPasien.Text = "";
            }

            payment_selectedPatient = formCariPasien.SelectedPatient;
        }

        private void btnRefresh_Click(object sender, EventArgs e)
        {
            AdvancedAssesement_LoadData();
        }

        private void checkTulisSkdManual_CheckedChanged(object sender, EventArgs e)
        {
            if (checkTulisSkdManual.Checked)
            {
                txtSkdUmur.Enabled = true;
                txtSkdAlamat.Enabled = true;
                txtSkdPekerjaan.Enabled = true;

                txtSkdNamaPasien.AutoCompleteMode = AutoCompleteMode.None;
            } else
            {
                txtSkdUmur.Enabled = false;
                txtSkdAlamat.Enabled = false;
                txtSkdPekerjaan.Enabled = false;

                txtSkdNamaPasien.AutoCompleteMode = AutoCompleteMode.SuggestAppend;
            }
        }

        private void linkSkdCariData_LinkClicked(object sender, LinkLabelLinkClickedEventArgs e)
        {
            var searchDialog = new SearchPatientDialog();
            searchDialog.StartSearch(register_patientsData);

            var patient = searchDialog.SelectedPatient;

            if (patient == null)
            {
                txtSkdNamaPasien.Clear();
                txtSkdAlamat.Clear();
                txtSkdPekerjaan.Clear();
                txtSkdUmur.Clear();
                return;
            }
            txtSkdNamaPasien.Text = patient.NamaPasien;

            txtSkdAlamat.Text = patient.Kelurahan + ", " + patient.Kecamatan + ", " + patient.Kabupaten + ", " + patient.Propinsi;
            if (patient.Kelurahan == null || patient.Kecamatan == null || patient.Kabupaten == null || patient.Propinsi == null) txtSkdAlamat.Text = patient.Alamat;

            txtSkdPekerjaan.Text = patient.Pekerjaan;
            var umur = patient.Umur;
            if (umur == null)
            {
                var tglLahir = DateTime.ParseExact(patient.TanggalLahir, "yyyy-MM-dd", CultureInfo.InvariantCulture);
                umur = (DateTime.Now - tglLahir).Days / 365;
            }
            txtSkdUmur.Text = ((int) umur).ToString();
        }
    }
}
