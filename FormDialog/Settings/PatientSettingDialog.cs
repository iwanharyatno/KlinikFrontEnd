using KlinikFrontEnd.API.Models;
using KlinikFrontEnd.API;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using System.Security;
using KlinikFrontEnd.API.Endpoints;

namespace KlinikFrontEnd.FormDialog.Settings
{
    using static GlobalVariables;
    public partial class PatientSettingDialog : Form
    {
        private List<Patient> patientList = new List<Patient>();

        private string KodeProvinsi = null;
        private string KodeKabupaten = null;
        private string KodeKecamatan = null;
        private string KodeKelurahan = null;

        private string SelectedKodeKabupaten = null;
        private string SelectedKodeKecamatan = null;
        private string SelectedKodeKelurahan = null;

        public PatientSettingDialog()
        {
            InitializeComponent();

            Init();
        }

        private async void Init()
        {
            LoadData();
            await LoadRegion(comboPropinsi, "0");
        }

        private async void LoadData()
        {
            Cursor = Cursors.WaitCursor;

            try
            {
                var response = await KlinikAPI.PatientEndpoint.GetAllPatients();
                var resList = response.Data;
                patientList = resList.ToList();

                var limited = resList.GetRange(0, 100);

                dgvPasien.Rows.Clear();
                foreach (var item in limited)
                {
                    dgvPasien.Rows.Add(new object[] {
                        item.NoPasien,
                        item.NamaPasien,
                        item.JenisKelamin,
                        item.Telepon,
                        item.Email,
                        item.Status,
                        item.TempatTglLahir,
                        item.Umur,
                        item.Pekerjaan,
                        item.Propinsi,
                        item.Kabupaten,
                        item.Kecamatan,
                        item.Kelurahan,
                        item.KodePos,
                        item.Alamat,
                        item.CreatedAt,
                        item.KodePropinsi,
                        item.KodeKabupaten,
                        item.KodeKecamatan,
                        item.KodeKelurahan,
                    });
                }
            }
            catch (Exception)
            {
                MessageBox.Show("Gagal memuat data pasien");
            }
            finally
            {
                Cursor = Cursors.Default;
            }
        }
        private async Task LoadRegion(ComboBox target, string code = "0")
        {
            Cursor = Cursors.WaitCursor;
            try
            {
                var apiResponse = await KlinikAPI.RegionEndpoint.GetRegions(code);

                if (apiResponse != null)
                {
                    target.DataSource = apiResponse.Data.ToList();
                    target.SelectedIndex = -1;
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Gagal mengambil info daerah");
            }
            Cursor = Cursors.Default;
        }

        private async Task LoadRegion(ComboBox target, string code = "0", string selected = null)
        {
            Cursor = Cursors.WaitCursor;
            try
            {
                var apiResponse = await KlinikAPI.RegionEndpoint.GetRegions(code);

                if (apiResponse != null)
                {
                    target.DataSource = apiResponse.Data.ToList();
                    if (selected != null) target.SelectedValue = selected;
                    else target.SelectedIndex = -1;
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Gagal mengambil info daerah");
            }
            Cursor = Cursors.Default;
        }

        private async void btnTambah_Click(object sender, EventArgs e)
        {
            if (!InputValid()) return;

            try
            {
                Cursor = Cursors.WaitCursor;
                btnTambah.Enabled = false;

                var Patient = new API.DTO.PatientDTO
                {
                    NamaPasien = txtNamaPasien.Text,
                    JenisKelamin = comboJenisKelamin.SelectedItem.ToString(),
                    TempatTglLahir = txtTTL.Text,
                    Umur = Convert.ToInt32(numUmur.Value),
                    Pekerjaan = txtPekerjaan.Text,
                    Telepon = txtTelepon.Text,
                    Email = txtEmail.Text,
                    Propinsi = comboPropinsi.SelectedItem.ToString(),
                    Kabupaten = comboKabupaten.SelectedItem.ToString(),
                    Kecamatan = comboKecamatan.SelectedItem.ToString(),
                    Kelurahan = comboKelurahan.SelectedItem.ToString(),
                    KodePos = numKodePos.Value.ToString(),
                    Alamat = txtAlamat.Text.ToString(),
                    KodePropinsi = KodeProvinsi,
                    KodeKabupaten = KodeKabupaten,
                    KodeKecamatan = KodeKecamatan,
                    KodeKelurahan = KodeKelurahan,
                };

                var response = await KlinikAPI.PatientEndpoint.InsertNewPatient(Patient);
                AddNewPatient(response.Data);
                Clear();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Gagal menyimpan data tipe obat", "Error");
            }
            finally
            {
                Cursor = Cursors.Default;
                btnTambah.Enabled = true;
            }
        }

        private bool InputValid()
        {
            if (txtNamaPasien.Text.Length == 0)
            {
                MessageBox.Show("Nama tipe obat harus diisi", "Warning");
                return false;
            }
            if (comboJenisKelamin.SelectedIndex == -1)
            {
                MessageBox.Show("Mohon pilih jenis kelamin", "Warning");
                return false;
            }

            return true;
        }

        private async void comboProvinsi_SelectedIndexChanged(object sender, EventArgs e)
        {
            KodeProvinsi = comboPropinsi.SelectedValue?.ToString();
            KodeKabupaten = null;
            KodeKecamatan = null;
            KodeKelurahan = null;

            if (KodeProvinsi != null)
            {
                await LoadRegion(comboKabupaten, KodeProvinsi, SelectedKodeKabupaten);
            }
        }

        private async void comboKabupaten_SelectedIndexChanged(object sender, EventArgs e)
        {
            KodeKabupaten = comboKabupaten.SelectedValue?.ToString();
            KodeKecamatan = null;
            KodeKelurahan = null;

            if (KodeKabupaten != null)
            {
                await LoadRegion(comboKecamatan, KodeKabupaten, SelectedKodeKecamatan);
            }
        }

        private async void comboKecamatan_SelectedIndexChanged(object sender, EventArgs e)
        {
            KodeKecamatan = comboKecamatan.SelectedValue?.ToString();

            if (KodeKecamatan != null)
            {
                await LoadRegion(comboKelurahan, KodeKecamatan, SelectedKodeKelurahan);
            }
        }

        private void comboKelurahan_SelectedIndexChanged(object sender, EventArgs e)
        {
            KodeKelurahan = comboKelurahan.SelectedValue?.ToString();
        }

        private void btnKeluar_Click(object sender, EventArgs e)
        {
            Dispose();
        }

        private void dgvPasien_CellMouseClick(object sender, DataGridViewCellMouseEventArgs e)
        {
            if (dgvPasien.SelectedRows.Count == 0) return;

            comboPropinsi.SelectedIndex = -1;
            var row = dgvPasien.SelectedRows[0];

            txtNoPasien.Text = row.Cells[dgvPasienNomor.Index].Value?.ToString();
            txtNamaPasien.Text = row.Cells[dgvPasienNamaPasien.Index].Value?.ToString();
            comboJenisKelamin.Text = row.Cells[dgvPasienJenisKelamin.Index].Value?.ToString();
            txtTTL.Text = row.Cells[dgvPasienTTL.Index].Value?.ToString();
            numUmur.Value = row.Cells[dgvPasienUmur.Index].Value != null ? int.Parse(row.Cells[dgvPasienUmur.Index].Value.ToString()) : 0;
            txtPekerjaan.Text = row.Cells[dgvPasienPekerjaan.Index].Value?.ToString();
            txtTelepon.Text = row.Cells[dgvPasienTelepon.Index].Value?.ToString();
            txtEmail.Text = row.Cells[dgvPasienEmail.Index].Value?.ToString();
            numKodePos.Value = row.Cells[dgvPasienKodePos.Index].Value != null ? int.Parse(row.Cells[dgvPasienKodePos.Index].Value.ToString()) : 0;
            txtAlamat.Text = row.Cells[dgvPasienAlamat.Index].Value?.ToString();

            SelectedKodeKabupaten = row.Cells[dgvPasienKodeKabupaten.Index].Value?.ToString();
            SelectedKodeKecamatan = row.Cells[dgvPasienKodeKecamatan.Index].Value?.ToString();
            SelectedKodeKelurahan = row.Cells[dgvPasienKodeKelurahan.Index].Value?.ToString();

            if (row.Cells[dgvPasienKodePropinsi.Index].Value != null) comboPropinsi.SelectedValue = row.Cells[dgvPasienKodePropinsi.Index].Value.ToString();
        }

        private async void btnEdit_Click(object sender, EventArgs e)
        {
            if (dgvPasien.SelectedRows.Count == 0)
            {
                MessageBox.Show("Mohon pilih salah satu kolom untuk diedit", "Warning");
                return;
            }


            if (!InputValid()) return;

            try
            {
                Cursor = Cursors.WaitCursor;
                btnEdit.Enabled = false;

                var Patient = new API.DTO.PatientDTO
                {
                    NamaPasien = txtNamaPasien.Text,
                    JenisKelamin = comboJenisKelamin.SelectedItem?.ToString(),
                    TempatTglLahir = txtTTL.Text,
                    Umur = Convert.ToInt32(numUmur.Value),
                    Pekerjaan = txtPekerjaan.Text,
                    Telepon = txtTelepon.Text,
                    Email = txtEmail.Text,
                    Propinsi = comboPropinsi.SelectedItem?.ToString(),
                    Kabupaten = comboKabupaten.SelectedItem?.ToString(),
                    Kecamatan = comboKecamatan.SelectedItem?.ToString(),
                    Kelurahan = comboKelurahan.SelectedItem?.ToString(),
                    KodePos = numKodePos.Value.ToString(),
                    Alamat = txtAlamat.Text.ToString(),
                    KodePropinsi = KodeProvinsi,
                    KodeKabupaten = KodeKabupaten,
                    KodeKecamatan = KodeKecamatan,
                    KodeKelurahan = KodeKelurahan,
                };

                var response = await KlinikAPI.PatientEndpoint.Update(Patient, int.Parse(txtNoPasien.Text));
                UpdateLivePatientLists(response.Data);
                UpdatePatient(response.Data);
                Clear();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Gagal menyimpan data tipe obat", "Error");
            }
            finally
            {
                Cursor = Cursors.Default;
                btnEdit.Enabled = true;
            }
        }
        private void RemoveLivePatientLists(int NoPasien)
        {
            var index = register_patientsData.FindIndex(d => d.NoPasien == NoPasien);
            if (index < 0) return;

            register_patientsData.RemoveAt(index);
        }

        private void UpdateLivePatientLists(Patient patient)
        {
            var index = register_patientsData.FindIndex(d => d.NoPasien == patient.NoPasien);
            if (index < 0) return;

            register_patientsData[index] = patient;
        }

        private async void btnHapus_Click(object sender, EventArgs e)
        {
            if (dgvPasien.SelectedRows.Count == 0)
            {
                MessageBox.Show("Mohon pilih salah satu kolom untuk diedit", "Warning");
                return;
            }

            DialogResult result = MessageBox.Show("Yakin ingin menghapus data pasien '" + txtNamaPasien.Text + "' ?", "Konfirmasi", MessageBoxButtons.YesNo, MessageBoxIcon.Question);
            if (result == DialogResult.Yes)
            {
                try
                {
                    Cursor = Cursors.WaitCursor;
                    btnHapus.Enabled = false;

                    var response = await KlinikAPI.PatientEndpoint.Delete(int.Parse(txtNoPasien.Text));
                    RemoveLivePatientLists(int.Parse(txtNoPasien.Text));
                    RemovePatient(response.Data);
                }
                catch (Exception ex)
                {
                    MessageBox.Show("Gagal menghapus tipe obat", "Error");
                }

                Cursor = Cursors.Default;
                btnHapus.Enabled = true;
            }
            Clear();
        }

        private void SyncListWithTable()
        {
            dgvPasien.Rows.Clear();
            foreach (var item in patientList)
            {
                dgvPasien.Rows.Add(new object[] {
                        item.NoPasien,
                        item.NamaPasien,
                        item.JenisKelamin,
                        item.Telepon,
                        item.Email,
                        item.Status,
                        item.TempatTglLahir,
                        item.Umur,
                        item.Pekerjaan,
                        item.Propinsi,
                        item.Kabupaten,
                        item.Kecamatan,
                        item.Kelurahan,
                        item.KodePos,
                        item.Alamat,
                        item.CreatedAt,
                        item.KodePropinsi,
                        item.KodeKabupaten,
                        item.KodeKecamatan,
                        item.KodeKelurahan,
                    });
            }
        }

        private void SyncListWithTable(List<Patient> filtered)
        {
            dgvPasien.Rows.Clear();
            foreach (var item in filtered)
            {
                dgvPasien.Rows.Add(new object[] {
                        item.NoPasien,
                        item.NamaPasien,
                        item.JenisKelamin,
                        item.Telepon,
                        item.Email,
                        item.Status,
                        item.TempatTglLahir,
                        item.Umur,
                        item.Pekerjaan,
                        item.Propinsi,
                        item.Kabupaten,
                        item.Kecamatan,
                        item.Kelurahan,
                        item.KodePos,
                        item.Alamat,
                        item.CreatedAt,
                        item.KodePropinsi,
                        item.KodeKabupaten,
                        item.KodeKecamatan,
                        item.KodeKelurahan,
                    });
            }
        }

        private void AddNewPatient(Patient Patient)
        {
            patientList.Add(Patient);
            SyncListWithTable();
        }

        private void UpdatePatient(Patient Patient)
        {
            var index = patientList.FindIndex(d => d.NoPasien == Patient.NoPasien);
            patientList[index] = Patient;
            SyncListWithTable();
        }

        private void RemovePatient(Patient Patient)
        {
            patientList.RemoveAt(patientList.FindIndex(d => d.NoPasien == Patient.NoPasien));
            SyncListWithTable();
        }

        private void button1_Click(object sender, EventArgs e)
        {
            Clear();
        }

        private void Clear()
        {
            txtNoPasien.Text = "";
            txtNamaPasien.Text = "";
            comboJenisKelamin.SelectedIndex = -1;
            txtTTL.Text = "";
            numUmur.Value = 0;
            txtPekerjaan.Text = "";
            txtTelepon.Text = "";
            txtEmail.Text = "";
            comboPropinsi.SelectedIndex = -1;
            comboKabupaten.SelectedIndex = -1;
            comboKecamatan.SelectedIndex = -1;
            comboKelurahan.SelectedIndex = -1;
            numKodePos.Value = 0;
            txtAlamat.Text = "";

            KodeProvinsi = null;
            KodeKecamatan = null;
            KodeKabupaten = null;
            KodeKelurahan = null;

            SelectedKodeKecamatan = null;
            SelectedKodeKabupaten = null;
            SelectedKodeKelurahan = null;
        }

        private void button2_Click(object sender, EventArgs e)
        {
            LoadData();
        }

        private void txtCari_TextChanged(object sender, EventArgs e)
        {
            var filtered = patientList.Where(d =>
                d.NamaPasien.ToLower().Contains(txtCari.Text.ToLower()) ||
                (d.Kelurahan != null ? d.Kelurahan.ToLower() : "").Contains(txtCari.Text.ToLower()) ||
                (d.Kecamatan != null ? d.Kecamatan.ToLower() : "").Contains(txtCari.Text.ToLower()) ||
                (d.Kabupaten != null ? d.Kabupaten.ToLower() : "").Contains(txtCari.Text.ToLower()) ||
                (d.Propinsi != null ? d.Propinsi.ToLower() : "").Contains(txtCari.Text.ToLower()) ||
                (d.Alamat != null ? d.Alamat.ToLower() : "").Contains(txtCari.Text.ToLower())
            ).ToList();
            SyncListWithTable(filtered);
        }
    }
}
