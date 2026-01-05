using Newtonsoft.Json;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Text.Json;
using System.Threading.Tasks;

namespace KlinikFrontEnd.API.DTO
{
    internal class PrescriptionPaymentDTO
    {
        [JsonProperty("jml_bayar")]
        public decimal JmlBayar { get; set; }

        [JsonProperty("total")]
        public decimal Total { get; set; }
    }
}
