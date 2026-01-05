using Newtonsoft.Json;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace KlinikFrontEnd.API.Models
{
    internal class UserRolePivot
    {
        [JsonProperty("model_type")]
        public string ModelType { get; set; }

        [JsonProperty("model_id")]
        public int ModelId { get; set; }

        [JsonProperty("role_id")]
        public int RoleId { get; set; }
    }
}
