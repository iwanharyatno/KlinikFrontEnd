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

namespace KlinikFrontEnd.FormDialog.Settings
{
    public partial class MedicineUnitSettingDialog : Form
    {
        private List<MedicineUnit> tipeObatList = new List<MedicineUnit>();

        public MedicineUnitSettingDialog()
        {
            InitializeComponent();

            Init();
        }

        private void Init()
        {
            LoadData();
        }

        private async void LoadData()
        {
            Cursor = Cursors.WaitCursor;

            try
            {
                var response = await KlinikAPI.MedicineUnitEndpoint.GetMedicineUnits();
                var medList = response.Data;
                tipeObatList = medList.ToList();

                dgvSatuan.Rows.Clear();
                foreach (var item in medList)
                {
                    dgvSatuan.Rows.Add(new object[] {
                        item.Kode,
                        item.Nama,
                        item.Keterangan
                    });
                }
            }
            catch (Exception)
            {
                MessageBox.Show("Gagal memuat data tipe obat");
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

                var MedicineUnit = new API.DTO.CreateMedicineUnitDTO
                {
                    Nama = txtNama.Text,
                    Keterangan = txtKeterangan.Text,
                };

                var response = await KlinikAPI.MedicineUnitEndpoint.CreateUnit(MedicineUnit);
                AddNewMedicineUnit(response.Data);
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
            if (txtNama.Text.Length == 0)
            {
                MessageBox.Show("Nama tipe obat harus diisi", "Warning");
                return false;
            }

            return true;
        }

        private void btnKeluar_Click(object sender, EventArgs e)
        {
            Dispose();
        }

        private void dgvSatuan_CellMouseClick(object sender, DataGridViewCellMouseEventArgs e)
        {
            if (dgvSatuan.SelectedRows.Count == 0) return;

            var row = dgvSatuan.SelectedRows[0];

            txtKode.Text = row.Cells[dgvSatuanKode.Index].Value.ToString();
            txtNama.Text = row.Cells[dgvSatuanNama.Index].Value.ToString();
            txtKeterangan.Text = row.Cells[dgvSatuanKeterangan.Index].Value == null ? "" : row.Cells[dgvSatuanKeterangan.Index].Value.ToString();
        }

        private async void btnEdit_Click(object sender, EventArgs e)
        {
            if (dgvSatuan.SelectedRows.Count == 0)
            {
                MessageBox.Show("Mohon pilih salah satu kolom untuk diedit", "Warning");
                return;
            }


            if (!InputValid()) return;

            try
            {
                Cursor = Cursors.WaitCursor;
                btnEdit.Enabled = false;

                var MedicineUnit = new API.DTO.CreateMedicineUnitDTO
                {
                    Nama = txtNama.Text,
                    Keterangan = txtKeterangan.Text
                };

                var response = await KlinikAPI.MedicineUnitEndpoint.UpdateUnit(MedicineUnit, int.Parse(txtKode.Text));
                UpdateMedicineUnit(response.Data);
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

        private async void btnHapus_Click(object sender, EventArgs e)
        {
            if (dgvSatuan.SelectedRows.Count == 0)
            {
                MessageBox.Show("Mohon pilih salah satu kolom untuk diedit", "Warning");
                return;
            }

            DialogResult result = MessageBox.Show("Yakin ingin menghapus data obat '" + txtNama.Text + "' ?", "Konfirmasi", MessageBoxButtons.YesNo, MessageBoxIcon.Question);
            if (result == DialogResult.Yes)
            {
                try
                {
                    Cursor = Cursors.WaitCursor;
                    btnHapus.Enabled = false;

                    var response = await KlinikAPI.MedicineUnitEndpoint.DeleteUnit(int.Parse(txtKode.Text));
                    RemoveMedicineUnit(response.Data);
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
            dgvSatuan.Rows.Clear();
            foreach (var item in tipeObatList)
            {
                dgvSatuan.Rows.Add(new object[] {
                        item.Kode,
                        item.Nama,
                        item.Keterangan
                    });
            }
        }

        private void SyncListWithTable(List<MedicineUnit> filtered)
        {
            dgvSatuan.Rows.Clear();
            foreach (var item in filtered)
            {
                dgvSatuan.Rows.Add(new object[] {
                        item.Kode,
                        item.Nama,
                        item.Keterangan
                    });
            }
        }

        private void AddNewMedicineUnit(MedicineUnit MedicineUnit)
        {
            tipeObatList.Add(MedicineUnit);
            SyncListWithTable();
        }

        private void UpdateMedicineUnit(MedicineUnit MedicineUnit)
        {
            var index = tipeObatList.FindIndex(d => d.Kode == MedicineUnit.Kode);
            tipeObatList[index] = MedicineUnit;
            SyncListWithTable();
        }

        private void RemoveMedicineUnit(MedicineUnit MedicineUnit)
        {
            tipeObatList.RemoveAt(tipeObatList.FindIndex(d => d.Kode == MedicineUnit.Kode));
            SyncListWithTable();
        }

        private void button1_Click(object sender, EventArgs e)
        {
            Clear();
        }

        private void Clear()
        {
            txtKode.Text = "";
            txtNama.Text = "";
            txtKeterangan.Text = "";
        }

        private void button2_Click(object sender, EventArgs e)
        {
            LoadData();
        }

        private void txtCari_TextChanged(object sender, EventArgs e)
        {
            var filtered = tipeObatList.Where(d => d.Nama.ToLower().Contains(txtCari.Text.ToLower())).ToList();
            SyncListWithTable(filtered);
        }
    }
}
