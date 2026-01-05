using KlinikFrontEnd.API;
using KlinikFrontEnd.API.Models;
using Refit;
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
    public partial class PatientFormDialog : Form
    {
        private string KodeProvinsi;
        private string KodeKabupaten;
        private string KodeKecamatan;
        private string KodeKelurahan;

        public PatientFormDialog()
        {
            InitializeComponent();
        }

        protected override async void OnShown(EventArgs e)
        {
            base.OnShown(e);

            await LoadRegion(comboProvinsi);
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
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Gagal mengambil info daerah");
                Console.WriteLine(ex.Message);
                Console.WriteLine(ex.StackTrace);
            }
            Cursor = Cursors.Default;
        }

        private async void btnTambah_Click(object sender, EventArgs e)
        {
            if (InputValid())
            {
                try
                {
                    var apiResponse = await KlinikAPI.PatientEndpoint.InsertNewPatient(new API.DTO.PatientDTO
                    {
                        NamaPasien = txtNamaPasien.Text,
                        JenisKelamin = comboJenisKelamin.Text,
                        TempatTglLahir = txtTempatTanggalLahir.Text,
                        Umur = Convert.ToInt32(numUmur.Value),
                        Pekerjaan = txtPekerjaan.Text,
                        Telepon = txtTelepon.Text,
                        Email = txtEmail.Text,
                        Propinsi = comboProvinsi.Text.ToString(),
                        Kabupaten = comboKabupaten.Text.ToString(),
                        Kecamatan = comboKecamatan.Text.ToString(),
                        Kelurahan = comboKelurahan.Text.ToString(),
                        KodeKabupaten = KodeKabupaten,
                        KodeKecamatan = KodeKecamatan,
                        KodeKelurahan = KodeKelurahan,
                        KodePropinsi = KodeProvinsi,
                        AlergiObat = txtAlergiObat.Text,
                    });

                    register_patientsData.Add(apiResponse.Data);

                    Dispose();
                }
                catch (Exception)
                {
                    MessageBox.Show("Gagal menambahkan pasien baru");
                }
            }
        }

        private bool InputValid()
        {
            if (txtNamaPasien.Text.Length == 0)
            {
                MessageBox.Show("Mohon isi nama pasien", "Peringatan");
                return false;
            }

            if (comboKelurahan.SelectedIndex == 0)
            {
                MessageBox.Show("Mohon isi kelurahan pasien", "Peringatan");
                return false;
            }

            return true;
        }

        private async void comboProvinsi_SelectedIndexChanged(object sender, EventArgs e)
        {
            KodeProvinsi = comboProvinsi.SelectedValue?.ToString();
            KodeKabupaten = null;
            KodeKecamatan = null;
            KodeKelurahan = null;

            if (KodeProvinsi != null)
            {
                await LoadRegion(comboKabupaten, KodeProvinsi);
                comboKabupaten.SelectedValue = -1;
                comboKecamatan.SelectedValue = -1;
                comboKelurahan.SelectedValue = -1;
            }
        }

        private async void comboKabupaten_SelectedIndexChanged(object sender, EventArgs e)
        {
            KodeKabupaten = comboKabupaten.SelectedValue?.ToString();
            KodeKecamatan = null;
            KodeKelurahan = null;

            if (KodeKabupaten != null)
            {
                await LoadRegion(comboKecamatan, KodeKabupaten);
                comboKecamatan.SelectedValue = -1;
                comboKelurahan.SelectedValue = -1;
            }
        }

        private async void comboKecamatan_SelectedIndexChanged(object sender, EventArgs e)
        {
            KodeKecamatan = comboKecamatan.SelectedValue?.ToString();
            KodeKelurahan = null;

            if (KodeKecamatan != null)
            {
                await LoadRegion(comboKelurahan, KodeKecamatan);
                comboKelurahan.SelectedValue = -1;
            }
        }

        private void comboKelurahan_SelectedIndexChanged(object sender, EventArgs e)
        {
            KodeKelurahan = comboKelurahan.SelectedValue?.ToString();
        }

        private void btnBatal_Click(object sender, EventArgs e)
        {
            Dispose();
        }
    }
}
