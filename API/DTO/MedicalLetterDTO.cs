using Newtonsoft.Json;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace KlinikFrontEnd.API.DTO
{
    internal class MedicalLetterDTO
    {
        [JsonProperty("no_surat")]
        public int NoSurat { get; set; }

        [JsonProperty("no_bulan")]
        public string NoBulan { get; set; }

        [JsonProperty("no_tahun")]
        public int NoTahun { get; set; }

        [JsonProperty("no_surat_full")]
        public string NoSuratFull { get; set; }

        [JsonProperty("nama_pasien")]
        public string NamaPasien { get; set; }

        [JsonProperty("umur")]
        public int Umur { get; set; }

        [JsonProperty("alamat")]
        public string Alamat { get; set; }

        [JsonProperty("pekerjaan")]
        public string Pekerjaan { get; set; }

        [JsonProperty("mulai_istirahat")]
        public string MulaiIstirahat { get; set; }

        [JsonProperty("selesai_istirahat")]
        public string SelesaiIstirahat { get; set; }
    }
}
