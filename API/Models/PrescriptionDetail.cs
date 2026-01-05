using Newtonsoft.Json;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace KlinikFrontEnd.API.Models
{
    public class PrescriptionDetail
    {
        [JsonProperty("kode")]
        public int Kode { get; set; }

        [JsonProperty("kode_resep")]
        public int KodeResep { get; set; }

        [JsonProperty("kode_obat")]
        public int KodeObat { get; set; }

        [JsonProperty("harga")]
        public decimal? Harga { get; set; }

        [JsonProperty("kuantitas")]
        public int Kuantitas { get; set; }

        [JsonProperty("total")]
        public decimal? Total { get; set; }

        [JsonProperty("aturan_pakai")]
        public string AturanPakai { get; set; }

        [JsonProperty("created_at")]
        public DateTime CreatedAt { get; set; }

        [JsonProperty("updated_at")]
        public DateTime UpdatedAt { get; set; }

        [JsonProperty("deleted_at")]
        public DateTime? DeletedAt { get; set; }

        [JsonProperty("obat")]
        public Medicine Obat { get; set; }
    }
}
