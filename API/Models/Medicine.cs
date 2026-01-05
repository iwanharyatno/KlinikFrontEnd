using Newtonsoft.Json;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace KlinikFrontEnd.API.Models
{
    public class Medicine
    {
        [JsonProperty("kode")]
        public int Kode { get; set; }

        [JsonProperty("nama_obat")]
        public string NamaObat { get; set; }

        [JsonProperty("kode_tipe")]
        public int KodeTipe { get; set; }

        [JsonProperty("satuan")]
        public int Satuan { get; set; }

        [JsonProperty("harga_beli")]
        public decimal HargaBeli { get; set; }

        [JsonProperty("harga_jual")]
        public decimal HargaJual { get; set; }

        [JsonProperty("stok")]
        public int Stok { get; set; }

        [JsonProperty("keterangan")]
        public string Keterangan { get; set; }

        [JsonProperty("created_at")]
        public DateTime CreatedAt { get; set; }

        [JsonProperty("updated_at")]
        public DateTime UpdatedAt { get; set; }

        [JsonProperty("deleted_at")]
        public DateTime? DeletedAt { get; set; }

        [JsonProperty("satuan_obat")]
        public MedicineUnit SatuanObat { get; set; }

        [JsonProperty("tipe_obat")]
        public MedicineType TipeObat { get; set; }
    }
}
