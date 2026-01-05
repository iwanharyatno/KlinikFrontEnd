using KlinikFrontEnd.API.Models;
using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Windows.Forms;

namespace KlinikFrontEnd.FormDialog
{
    public partial class SearchPatientDialog : Form
    {
        private List<Patient> patients;
        private Patient selectedPatient;

        public SearchPatientDialog()
        {
            InitializeComponent();
        }

        public Patient SelectedPatient
        {
            get
            {
                return selectedPatient;
            }
        }

        public void StartSearch(List<Patient> patients)
        {
            this.patients = patients;
            dataGridView1.DataSource = patients;
            ShowDialog();
        }

        private void txtCari_TextChanged(object sender, EventArgs e)
        {
            dataGridView1.DataSource = patients.Where(d =>
                d.NamaPasien.ToLower().Contains(txtCari.Text.ToLower()) ||
                (d.Kelurahan != null ? d.Kelurahan.ToLower() : "").Contains(txtCari.Text.ToLower()) ||
                (d.Kecamatan != null ? d.Kecamatan.ToLower() : "").Contains(txtCari.Text.ToLower()) ||
                (d.Kabupaten != null ? d.Kabupaten.ToLower() : "").Contains(txtCari.Text.ToLower()) ||
                (d.Propinsi != null ? d.Propinsi.ToLower() : "").Contains(txtCari.Text.ToLower()) ||
                (d.Alamat != null ? d.Alamat.ToLower() : "").Contains(txtCari.Text.ToLower())
            ).ToList();
        }

        private void btnSelect_Click(object sender, EventArgs e)
        {
            if (dataGridView1.SelectedRows.Count >= 1)
            {
                var row = dataGridView1.SelectedRows[0];
                selectedPatient = row.DataBoundItem as Patient;

                Close();
            }
        }
    }
}
