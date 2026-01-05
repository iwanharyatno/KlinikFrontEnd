using Newtonsoft.Json;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace KlinikFrontEnd.API.DTO
{
    internal class PrescriptionDTO
    {
        [JsonProperty("kode_obat")]
        public int KodeObat { get; set; }

        [JsonProperty("harga")]
        public decimal Harga { get; set; }

        [JsonProperty("kuantitas")]
        public int Kuantitas { get; set; }

        [JsonProperty("total")]
        public decimal Total { get; set; }

        [JsonProperty("aturan_pakai")]
        public string AturanPakai { get; set; }
    }
}
