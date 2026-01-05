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

namespace KlinikFrontEnd.FormDialog.Settings
{
    public partial class MedicineSettingDialog : Form
    {
        private List<Medicine> obatList = new List<Medicine>();

        public MedicineSettingDialog()
        {
            InitializeComponent();
            Init();
        }

        private void Init()
        {
            LoadComboBox();
            LoadData();
        }

        private async void LoadData()
        {
            Cursor = Cursors.WaitCursor;

            try
            {
                var response = await KlinikAPI.MedicineEndpoint.GetMedicineList();
                var medList = response.Data;
                obatList = medList.OrderBy(d => d.NamaObat).ToList();

                var limited = medList.GetRange(0, 50);

                dgvObat.Rows.Clear();
                foreach ( var item in limited )
                {
                    dgvObat.Rows.Add(new object[] {
                        item.Kode,
                        item.NamaObat,
                        item.SatuanObat,
                        item.TipeObat,
                        item.Stok,
                        item.HargaBeli,
                        item.HargaJual,
                        item.Keterangan
                    });
                }
            }
            catch (Exception)
            {
                MessageBox.Show("Gagal memuat data obat");
            } finally
            {
                Cursor = Cursors.Default;
            }
        }

        private async void LoadComboBox()
        {
            Cursor = Cursors.WaitCursor;

            try
            {
                var responseType = await KlinikAPI.MedicineTypeEndpoint.GetMedicineTypes();

                if (responseType.Meta.Status == 200)
                {
                    comboTipeObat.ValueMember = "kode";
                    comboTipeObat.DisplayMember = "nama";

                    comboTipeObat.DataSource = responseType.Data;
                }

                var responseUnit = await KlinikAPI.MedicineUnitEndpoint.GetMedicineUnits();

                if (responseUnit.Meta.Status == 200)
                {
                    comboSatuanObat.ValueMember = "kode";
                    comboSatuanObat.DisplayMember = "nama";

                    comboSatuanObat.DataSource = responseUnit.Data;
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Terjadi kesalahan: " + ex.Message, "Error");
            }
            finally
            {
                Cursor = Cursors.Default;
            }
        }

        private async void btnTambah_Click(object sender, EventArgs e)
        {
            if (!InputValid()) return;

            try
            {
                Cursor = Cursors.WaitCursor;
                btnTambah.Enabled = false;

                var medicine = new API.DTO.CreateMedicineDTO
                {
                    NamaObat = txtNamaObat.Text,
                    Keterangan = txtKeterangan.Text,
                    Satuan = int.Parse(comboSatuanObat.SelectedValue.ToString()),
                    KodeTipe = int.Parse(comboTipeObat.SelectedValue.ToString()),
                    Stok = Convert.ToInt32(numStok.Value),
                    HargaBeli = numHargaBeli.Value,
                    HargaJual = numHargaJual.Value,
                };

                var response = await KlinikAPI.MedicineEndpoint.CreateMedicine(medicine);
                AddNewMedicine(response.Data);
                Clear();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Gagal menyimpan data obat", "Error");
            }
            finally
            {
                Cursor = Cursors.Default;
                btnTambah.Enabled = true;
            }
        }

        private bool InputValid()
        {
            if (txtNamaObat.Text.Length == 0)
            {
                MessageBox.Show("Nama obat harus diisi", "Warning");
                return false;
            }

            if (comboTipeObat.SelectedIndex == -1)
            {
                MessageBox.Show("Tipe obat wajib dipilih", "Warning");
                return false;
            }

            if (comboSatuanObat.SelectedIndex == -1)
            {
                MessageBox.Show("Satuan obat wajib dipilih", "Warning");
                return false;
            }

            return true;
        }

        private void btnKeluar_Click(object sender, EventArgs e)
        {
            Dispose();
        }

        private void dgvObat_CellMouseClick(object sender, DataGridViewCellMouseEventArgs e)
        {
            if (dgvObat.SelectedRows.Count == 0) return;

            var row = dgvObat.SelectedRows[0];

            txtKodeObat.Text = row.Cells[dgvObatKode.Index].Value.ToString();
            txtNamaObat.Text = row.Cells[dgvObatNama.Index].Value.ToString();
            comboSatuanObat.SelectedValue = (row.Cells[dgvObatSatuan.Index].Value as MedicineUnit).Kode;
            comboTipeObat.SelectedValue = (row.Cells[dgvObatTipe.Index].Value as MedicineType).Kode;
            numStok.Value = decimal.Parse(row.Cells[dgvObatStok.Index].Value.ToString());
            numHargaBeli.Value = decimal.Parse(row.Cells[dgvObatHargaBeli.Index].Value.ToString());
            numHargaJual.Value = decimal.Parse(row.Cells[dgvObatHargaJual.Index].Value.ToString());
            txtKeterangan.Text = row.Cells[dgvObatKeterangan.Index].Value == null ? "" : row.Cells[dgvObatKeterangan.Index].Value.ToString();
        }

        private async void btnEdit_Click(object sender, EventArgs e)
        {
            if (dgvObat.SelectedRows.Count == 0)
            {
                MessageBox.Show("Mohon pilih salah satu kolom untuk diedit", "Warning");
                return;
            }


            if (!InputValid()) return;

            try
            {
                Cursor = Cursors.WaitCursor;
                btnEdit.Enabled = false;

                var medicine = new API.DTO.CreateMedicineDTO
                {
                    NamaObat = txtNamaObat.Text,
                    Keterangan = txtKeterangan.Text,
                    Satuan = int.Parse(comboSatuanObat.SelectedValue.ToString()),
                    KodeTipe = int.Parse(comboTipeObat.SelectedValue.ToString()),
                    Stok = Convert.ToInt32(numStok.Value),
                    HargaBeli = numHargaBeli.Value,
                    HargaJual = numHargaJual.Value,
                };

                var response = await KlinikAPI.MedicineEndpoint.UpdateMedicine(medicine, int.Parse(txtKodeObat.Text));
                UpdateMedicine(response.Data);
                Clear();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Gagal menyimpan data obat", "Error");
            }
            finally
            {
                Cursor = Cursors.Default;
                btnEdit.Enabled = true;
            }
        }

        private async void btnHapus_Click(object sender, EventArgs e)
        {
            if (dgvObat.SelectedRows.Count == 0)
            {
                MessageBox.Show("Mohon pilih salah satu kolom untuk diedit", "Warning");
                return;
            }

            DialogResult result = MessageBox.Show("Yakin ingin menghapus data obat '" + txtNamaObat.Text + "' ?", "Konfirmasi", MessageBoxButtons.YesNo, MessageBoxIcon.Question);
            if (result == DialogResult.Yes)
            {
                try
                {
                    Cursor = Cursors.WaitCursor;
                    btnHapus.Enabled = false;

                    var response = await KlinikAPI.MedicineEndpoint.DeleteMedicine(int.Parse(txtKodeObat.Text));
                    RemoveMedicine(response.Data);
                }
                catch (Exception ex)
                {
                    MessageBox.Show("Gagal menghapus obat", "Error");
                }

                Cursor = Cursors.Default;
                btnHapus.Enabled = true;
            }
            Clear();
        }

        private void SyncListWithTable()
        {
            dgvObat.Rows.Clear();
            foreach (var item in obatList)
            {
                dgvObat.Rows.Add(new object[] {
                        item.Kode,
                        item.NamaObat,
                        item.SatuanObat,
                        item.TipeObat,
                        item.Stok,
                        item.HargaBeli,
                        item.HargaJual,
                        item.Keterangan
                    });
            }
        }

        private void SyncListWithTable(List<Medicine> filtered)
        {
            dgvObat.Rows.Clear();
            foreach (var item in filtered)
            {
                dgvObat.Rows.Add(new object[] {
                        item.Kode,
                        item.NamaObat,
                        item.SatuanObat,
                        item.TipeObat,
                        item.Stok,
                        item.HargaBeli,
                        item.HargaJual,
                        item.Keterangan
                    });
            }
        }

        private void AddNewMedicine(Medicine medicine)
        {
            obatList.Add(medicine);
            obatList = obatList.OrderBy(d => d.NamaObat).ToList();
            SyncListWithTable();
        }

        private void UpdateMedicine(Medicine medicine)
        {
            obatList = obatList.OrderBy(d => d.NamaObat).ToList();
            var index = obatList.FindIndex(d => d.Kode == medicine.Kode);
            obatList[index] = medicine;
            SyncListWithTable();
        }

        private void RemoveMedicine(Medicine medicine)
        {
            obatList.RemoveAt(obatList.FindIndex(d => d.Kode == medicine.Kode));
            SyncListWithTable();
        }

        private void button1_Click(object sender, EventArgs e)
        {
            Clear();
        }

        private void Clear()
        {
            txtKodeObat.Text = "";
            txtNamaObat.Text = "";
            comboSatuanObat.SelectedIndex = 0;
            comboTipeObat.SelectedIndex = 0;
            numHargaBeli.Value = 0;
            numHargaJual.Value = 0;
            numStok.Value = 0;
            txtKeterangan.Text = "";
        }

        private void button2_Click(object sender, EventArgs e)
        {
            LoadData();
        }

        private void txtCari_TextChanged(object sender, EventArgs e)
        {
            var filtered = obatList.Where(d => d.NamaObat.ToLower().Contains(txtCari.Text.ToLower()) || d.TipeObat.Nama.ToLower().Contains(txtCari.Text.ToLower())).ToList();
            SyncListWithTable(filtered);
        }

        private void linkLabel1_LinkClicked(object sender, LinkLabelLinkClickedEventArgs e)
        {
            new MedicineTypeSettingDialog().ShowDialog();
            LoadComboBox();
        }

        private void linkLabel2_LinkClicked(object sender, LinkLabelLinkClickedEventArgs e)
        {
            new MedicineUnitSettingDialog().ShowDialog();
            LoadComboBox();
        }
    }
}
