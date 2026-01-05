using Newtonsoft.Json;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace KlinikFrontEnd.API.DTO
{
    internal class MedicalRecordDTO
    {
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

        [JsonProperty("alergi_obat")]
        public string AlergiObat { get; set; }

        [JsonProperty("jenis_tindakan")]
        public string JenisTindakan { get; set; }
    }
}
