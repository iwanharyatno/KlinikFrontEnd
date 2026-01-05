using Newtonsoft.Json;
using Refit;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace KlinikFrontEnd.API.Models
{
    public class MedicalRecord
    {
        [JsonProperty("kode")]
        public int Kode { get; set; }

        [JsonProperty("no_pasien")]
        public int NoPasien { get; set; }

        [JsonProperty("no_antrian")]
        public int NoAntrian { get; set; }

        [JsonProperty("pasien")]
        public Patient Patient { get; set; }

        [JsonProperty("resep_obat")]
        public Prescription ResepObat { get; set; }

        [JsonProperty("tinggi_badan")]
        public decimal? TinggiBadan { get; set; }

        [JsonProperty("berat_badan")]
        public decimal? BeratBadan { get; set; }

        [JsonProperty("denyut_nadi")]
        public int? DenyutNadi { get; set; }

        [JsonProperty("suhu_tubuh")]
        public decimal? SuhuTubuh { get; set; }

        [JsonProperty("tekanan_darah_sistole")]
        public int? TekananDarahSistole { get; set; }

        [JsonProperty("tekanan_darah_diastole")]
        public int? TekananDarahDiastole { get; set; }

        [JsonProperty("rate_pernafasan")]
        public int? RatePernafasan { get; set; }

        [JsonProperty("keluhan_awal")]
        public string KeluhanAwal { get; set; }

        [JsonProperty("keluhan_tambahan")]
        public string KeluhanTambahan { get; set; }

        [JsonProperty("diagnosa_akhir")]
        public string DiagnosaAkhir { get; set; }

        [JsonProperty("status")]
        public string Status { get; set; }

        [JsonProperty("jenis_tindakan")]
        public string JenisTindakan { get; set; }

        [JsonProperty("created_at")]
        public DateTime CreatedAt { get; set; }

        [JsonProperty("updated_at")]
        public DateTime UpdatedAt { get; set; }

        [JsonProperty("deleted_at")]
        public DateTime? DeletedAt { get; set; }
    }

}
