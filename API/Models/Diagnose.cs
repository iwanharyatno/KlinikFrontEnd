using Newtonsoft.Json;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace KlinikFrontEnd.API.Models
{
    internal class Diagnose
    {
        [JsonProperty("kode")]
        public string Kode { get; set; }

        [JsonProperty("nama")]
        public string Nama { get; set; }

        [JsonProperty("harga")]
        public int Harga { get; set; }

        [JsonProperty("created_at")]
        public DateTime CreatedAt { get; set; }

        [JsonProperty("updated_at")]
        public DateTime UpdatedAt { get; set; }
    }
}
