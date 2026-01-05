using Newtonsoft.Json;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace KlinikFrontEnd.API.Models
{
    public class CurrentNumbers
    {
        [JsonProperty("no_tahun")]
        public int NoTahun { get; set; }

        [JsonProperty("no_bulan")]
        public string NoBulan { get; set; }

        [JsonProperty("no_surat")]
        public int NoSurat { get; set; }
    }

}
