using Newtonsoft.Json;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace KlinikFrontEnd.API.Models
{
    public class Patient
    {
        [JsonProperty("no_pasien")]
        public int NoPasien { get; set; }

        [JsonProperty("nama_pasien")]
        public string NamaPasien { get; set; }

        [JsonProperty("jenis_kelamin")]
        public string JenisKelamin { get; set; }

        [JsonProperty("telepon")]
        public string Telepon { get; set; }

        [JsonProperty("email")]
        public string Email { get; set; }

        [JsonProperty("tipe")]
        public string Tipe { get; set; }

        [JsonProperty("status")]
        public string Status { get; set; }

        [JsonProperty("tempat_tgl_lahir")]
        public string TempatTglLahir { get; set; }

        [JsonProperty("tempat_lahir")]
        public string TempatLahir { get; set; }

        [JsonProperty("tanggal_lahir")]
        public string TanggalLahir { get; set; }

        [JsonProperty("umur")]
        public int? Umur { get; set; }

        [JsonProperty("alergi_obat")]
        public string AlergiObat { get; set; }

        [JsonProperty("pekerjaan")]
        public string Pekerjaan { get; set; }

        [JsonProperty("propinsi")]
        public string Propinsi { get; set; }

        [JsonProperty("kabupaten")]
        public string Kabupaten { get; set; }

        [JsonProperty("kecamatan")]
        public string Kecamatan { get; set; }

        [JsonProperty("kelurahan")]
        public string Kelurahan { get; set; }

        [JsonProperty("kode_propinsi")]
        public string KodePropinsi { get; set; }

        [JsonProperty("kode_kabupaten")]
        public string KodeKabupaten { get; set; }

        [JsonProperty("kode_kecamatan")]
        public string KodeKecamatan { get; set; }

        [JsonProperty("kode_kelurahan")]
        public string KodeKelurahan { get; set; }

        [JsonProperty("alamat")]
        public string Alamat { get; set; }

        [JsonProperty("kode_pos")]
        public string KodePos { get; set; }

        [JsonProperty("created_at")]
        public DateTime CreatedAt { get; set; }

        [JsonProperty("updated_at")]
        public DateTime UpdatedAt { get; set; }

        [JsonProperty("deleted_at")]
        public DateTime? DeletedAt { get; set; }

        public override string ToString()
        {
            return NamaPasien;
        }
    }
}
