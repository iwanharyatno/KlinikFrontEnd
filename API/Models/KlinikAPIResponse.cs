using Newtonsoft.Json;
using Refit;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace KlinikFrontEnd.API.Models
{
    internal class KlinikAPIResponse<T>
    {
        [JsonProperty("meta")]
        public ResponseMeta Meta { get; set; }

        [JsonProperty("data")]
        public T Data { get; set; }
    }
}
