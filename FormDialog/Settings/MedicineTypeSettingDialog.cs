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
    public partial class MedicineTypeSettingDialog : Form
    {
        private List<MedicineType> tipeObatList = new List<MedicineType>();

        public MedicineTypeSettingDialog()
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
                var response = await KlinikAPI.MedicineTypeEndpoint.GetMedicineTypes();
                var medList = response.Data;
                tipeObatList = medList.ToList();

                dgvTipe.Rows.Clear();
                foreach (var item in medList)
                {
                    dgvTipe.Rows.Add(new object[] {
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

                var MedicineType = new API.DTO.CreateMedicineTypeDTO
                {
                    Nama = txtNama.Text,
                    Keterangan = txtKeterangan.Text,
                };

                var response = await KlinikAPI.MedicineTypeEndpoint.CreateType(MedicineType);
                AddNewMedicineType(response.Data);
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

        private void dgvTipe_CellMouseClick(object sender, DataGridViewCellMouseEventArgs e)
        {
            if (dgvTipe.SelectedRows.Count == 0) return;

            var row = dgvTipe.SelectedRows[0];

            txtKode.Text = row.Cells[dgvTipeKode.Index].Value.ToString();
            txtNama.Text = row.Cells[dgvTipeNama.Index].Value.ToString();
            txtKeterangan.Text = row.Cells[dgvTipeKeterangan.Index].Value == null ? "" : row.Cells[dgvTipeKeterangan.Index].Value.ToString();
        }

        private async void btnEdit_Click(object sender, EventArgs e)
        {
            if (dgvTipe.SelectedRows.Count == 0)
            {
                MessageBox.Show("Mohon pilih salah satu kolom untuk diedit", "Warning");
                return;
            }


            if (!InputValid()) return;

            try
            {
                Cursor = Cursors.WaitCursor;
                btnEdit.Enabled = false;

                var MedicineType = new API.DTO.CreateMedicineTypeDTO
                {
                    Nama = txtNama.Text,
                    Keterangan = txtKeterangan.Text
                };

                var response = await KlinikAPI.MedicineTypeEndpoint.UpdateType(MedicineType, int.Parse(txtKode.Text));
                UpdateMedicineType(response.Data);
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
            if (dgvTipe.SelectedRows.Count == 0)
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

                    var response = await KlinikAPI.MedicineTypeEndpoint.DeleteType(int.Parse(txtKode.Text));
                    RemoveMedicineType(response.Data);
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
            dgvTipe.Rows.Clear();
            foreach (var item in tipeObatList)
            {
                dgvTipe.Rows.Add(new object[] {
                        item.Kode,
                        item.Nama,
                        item.Keterangan
                    });
            }
        }

        private void SyncListWithTable(List<MedicineType> filtered)
        {
            dgvTipe.Rows.Clear();
            foreach (var item in filtered)
            {
                dgvTipe.Rows.Add(new object[] {
                        item.Kode,
                        item.Nama,
                        item.Keterangan
                    });
            }
        }

        private void AddNewMedicineType(MedicineType MedicineType)
        {
            tipeObatList.Add(MedicineType);
            SyncListWithTable();
        }

        private void UpdateMedicineType(MedicineType MedicineType)
        {
            var index = tipeObatList.FindIndex(d => d.Kode == MedicineType.Kode);
            tipeObatList[index] = MedicineType;
            SyncListWithTable();
        }

        private void RemoveMedicineType(MedicineType MedicineType)
        {
            tipeObatList.RemoveAt(tipeObatList.FindIndex(d => d.Kode == MedicineType.Kode));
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
