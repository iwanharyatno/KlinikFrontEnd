using Newtonsoft.Json;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace KlinikFrontEnd.API.DTO
{
    internal class CreateMedicineUnitDTO
    {

        [JsonProperty("nama")]
        public string Nama { get; set; }

        [JsonProperty("keterangan")]
        public string Keterangan { get; set; }
    }
}
