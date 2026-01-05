
using Newtonsoft.Json;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace KlinikFrontEnd.API.Models
{
    public class MedicineType
    {
        [JsonProperty("kode")]
        public int Kode { get; set; }

        [JsonProperty("nama")]
        public string Nama { get; set; }

        [JsonProperty("keterangan")]
        public string Keterangan { get; set; }

        [JsonProperty("created_at")]
        public DateTime CreatedAt { get; set; }

        [JsonProperty("updated_at")]
        public DateTime UpdatedAt { get; set; }

        [JsonProperty("deleted_at")]
        public DateTime? DeletedAt { get; set; }

        public override string ToString()
        {
            return Nama;
        }
    }
}
