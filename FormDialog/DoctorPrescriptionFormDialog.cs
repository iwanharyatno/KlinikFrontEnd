using KlinikFrontEnd.API;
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
    public partial class DoctorPrescriptionFormDialog : Form
    {
        private MedicalRecord medicalRecord;
        private List<Medicine> medicines = new List<Medicine>();
        private Medicine selectedMedicine = null;
        private int selectedPrescriptionId = -1;
        private bool editMode = false;

        public DoctorPrescriptionFormDialog()
        {
            InitializeComponent();
        }

        public DoctorPrescriptionFormDialog(MedicalRecord record)
        {
            InitializeComponent();
            medicalRecord = record;

            txtRegisterKeluhanAwal.Text = record.KeluhanAwal;
            txtDiagnosaAkhir.Text = record.DiagnosaAkhir;
            txtKeluhanTambahan.Text = record.KeluhanTambahan;

            LoadData();
        }

        private void EditMode(bool edit)
        {
            editMode = edit;
            if (edit)
            {
                btnHapus.Text = "Batal";
                btnEdit.Enabled = false;
                btnEdit.BackColor = Color.White;
                btnTambah.Text = "Simpan";
            } else
            {
                btnHapus.Text = "Hapus";
                btnEdit.Enabled = true;
                btnEdit.BackColor = Color.LightSeaGreen;
                btnTambah.Text = "Tambah";
            }
        }

        private void LoadData()
        {
            LoadTextNamaObat();
            LoadPrescriptions();
        }

        private async void LoadTextNamaObat()
        {
            try
            {
                var response = await KlinikAPI.MedicineEndpoint.GetMedicineList();
                medicines = response.Data.Where(d => d.Stok > 0).ToList();

                var autoComplete = new AutoCompleteStringCollection();
                autoComplete.AddRange(medicines.Select(d => d.NamaObat).ToArray());

                txtNamaObat.AutoCompleteCustomSource = autoComplete;
            }
            catch (Exception)
            {
                MessageBox.Show("Gagal memuat data obat");
            }
        }

        private async void LoadPrescriptions()
        {
            try
            {
                var responsePrescriptions = await KlinikAPI.PrescriptionEndpoint.GetPrescriptionList(medicalRecord.Kode);
                dgvPrescriptions.Rows.Clear();
                if (responsePrescriptions.Data.DetailResepObats != null)
                {
                    foreach (var item in responsePrescriptions.Data.DetailResepObats)
                    {
                        dgvPrescriptions.Rows.Add(new object[]
                        {
                            item.Kode,
                            item.KodeObat,
                            item.Obat.NamaObat,
                            item.Obat.TipeObat.Nama,
                            item.Obat.SatuanObat.Nama,
                            item.Harga?.ToString("C"),
                            item.Kuantitas,
                            item.Total?.ToString("C"),
                            item.AturanPakai
                        });
                    }
                }
            }
            catch (Exception)
            {
                MessageBox.Show("Gagal memuat resep obat", "Peringatan");
            }
        }

        private void comboObat_SelectedIndexChanged(object sender, EventArgs e)
        {
            CalculateTotal();
        }

        private void CalculateTotal()
        {
            if (selectedMedicine != null)
            {
                txtHarga.Text = selectedMedicine.HargaJual.ToString("C");
                txtTotal.Text = (selectedMedicine.HargaJual * (int)numKuantitas.Value).ToString("C");
            }
        }

        private void numKuantitas_ValueChanged(object sender, EventArgs e)
        {
            CalculateTotal();
        }

        private async void btnPendaftaranTambah_Click(object sender, EventArgs e)
        {
            if (IsInputValid())
            {
                Cursor = Cursors.WaitCursor;
                try
                {
                    var prescriptionDto = new API.DTO.PrescriptionDTO
                    {
                        AturanPakai = txtAturanPakai.Text,
                        Harga = selectedMedicine.HargaJual,
                        KodeObat = selectedMedicine.Kode,
                        Kuantitas = (int)numKuantitas.Value,
                        Total = selectedMedicine.HargaJual * (int)numKuantitas.Value
                    };

                    if (!editMode)
                    {
                        await KlinikAPI.PrescriptionEndpoint.InsertNewPrescription(prescriptionDto, medicalRecord.Kode);
                        MessageBox.Show("Resep Ditambahkan!", "Informasi");
                    } else if (editMode && selectedPrescriptionId > 0)
                    {
                        await KlinikAPI.PrescriptionEndpoint.UpdatePrescription(prescriptionDto, medicalRecord.Kode, selectedPrescriptionId);
                        MessageBox.Show("Resep Diubah!", "Informasi");
                        EditMode(false);
                    }

                    LoadPrescriptions();
                    Clear();
                }
                catch (Exception)
                {
                    MessageBox.Show("Gagal menyimpan resep obat");
                }
                Cursor = Cursors.Default;
            }
        }

        private bool IsInputValid()
        {
            if (txtNamaObat.Text.Length == 0)
            {
                MessageBox.Show("Silahkan pilih obat terlebih dahulu", "Peringatan");
                return false;
            }

            if (txtHarga.Text.Length == 0)
            {
                MessageBox.Show("Silahkan pilih obat dengan benar", "Peringatan");
                return false;
            }

            if (txtAturanPakai.Text.Length == 0)
            {
                MessageBox.Show("Silahkan masukan aturan pakai untuk obat", "Peringatan");
                return false;
            }

            return true;
        }

        private async void btnEdit_Click(object sender, EventArgs e)
        {
            if (selectedPrescriptionId > 0)
            {
                try
                {
                    Cursor = Cursors.WaitCursor;
                    var resepResponse = await KlinikAPI.PrescriptionEndpoint.GetPrescriptionById(medicalRecord.Kode, selectedPrescriptionId);
                    Cursor = Cursors.Default;
                    if (resepResponse != null)
                    {
                        var prescription = resepResponse.Data;
                        selectedMedicine = medicines.Where(d => d.Kode == prescription.KodeObat).FirstOrDefault();

                        txtNamaObat.Text = selectedMedicine.NamaObat;
                        txtHarga.Text = prescription.Harga?.ToString("C");
                        numKuantitas.Value = prescription.Kuantitas;
                        txtTotal.Text = prescription.Total?.ToString("C");
                        txtAturanPakai.Text = prescription.AturanPakai;

                        EditMode(true);
                    }
                }
                catch (Exception)
                {
                    MessageBox.Show("Gagal mengubah informasi obat");
                }
            }
        }

        private void dgvPrescriptions_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex < 0) return;

            if (dgvPrescriptions.Rows[e.RowIndex] is DataGridViewRow row)
            {
                var kode = row.Cells[dgvResepObatColumnKode.Index].Value.ToString();
                selectedPrescriptionId = int.Parse(kode);
            }
        }

        private async void btnHapus_Click(object sender, EventArgs e)
        {
            if (editMode)
            {
                EditMode(false);
            } else if (!editMode && selectedPrescriptionId > 0)
            {
                try
                {
                    Cursor = Cursors.WaitCursor;
                    await KlinikAPI.PrescriptionEndpoint.DeletePrescription(medicalRecord.Kode, selectedPrescriptionId);
                    Cursor = Cursors.Default;
                    EditMode(false);

                    LoadPrescriptions();
                    Clear();
                }
                catch (Exception)
                {
                    MessageBox.Show("Gagal menghapus data");
                }
            } else
            {
                MessageBox.Show("Pilih salah satu record terlebih dahulu", "Peringatan");
            }
        }

        private void Clear()
        {
            txtNamaObat.Clear();
            selectedMedicine = null;
        }

        private void txtNamaObat_TextChanged(object sender, EventArgs e)
        {
            selectedMedicine = medicines.Where(d => d.NamaObat.ToLower().StartsWith(txtNamaObat.Text.ToLower())).FirstOrDefault();
            if (selectedMedicine != null)
            {
                txtHarga.Text = selectedMedicine.HargaJual.ToString();
                CalculateTotal();

                btnTambah.Enabled = selectedMedicine.Stok > 0;
            } else
            {
                Clear();
            }
        }

        private void btnOk_Click(object sender, EventArgs e)
        {
            Dispose();
        }
    }
}
