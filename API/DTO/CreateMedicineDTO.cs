using KlinikFrontEnd.API.Models;
using Newtonsoft.Json;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace KlinikFrontEnd.API.DTO
{
    internal class CreateMedicineDTO
    {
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
    }
}
