using Newtonsoft.Json;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace KlinikFrontEnd.API.Models
{
    public class Prescription
    {
        [JsonProperty("kode")]
        public int Kode { get; set; }

        [JsonProperty("kode_rekam_medis")]
        public int KodeRekamMedis { get; set; }

        [JsonProperty("total")]
        public decimal Total { get; set; }

        [JsonProperty("jml_bayar")]
        public decimal? JmlBayar { get; set; }

        [JsonProperty("status")]
        public string Status { get; set; }

        [JsonProperty("created_at")]
        public DateTime CreatedAt { get; set; }

        [JsonProperty("updated_at")]
        public DateTime UpdatedAt { get; set; }

        [JsonProperty("deleted_at")]
        public DateTime? DeletedAt { get; set; }

        [JsonProperty("detail_resep_obats")]
        public List<PrescriptionDetail> DetailResepObats { get; set; }

        [JsonProperty("rekam_medis")]
        public MedicalRecord RekamMedis { get; set; }
    }
}
