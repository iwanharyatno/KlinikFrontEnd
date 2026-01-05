using Newtonsoft.Json;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace KlinikFrontEnd.API.Models
{
    internal class Region
    {
        [JsonProperty("id")]
        public int Id { get; set; }

        [JsonProperty("region_code")]
        public string RegionCode { get; set; }

        [JsonProperty("region_name")]
        public string RegionName { get; set; }

        [JsonProperty("parent_code")]
        public string ParentCode { get; set; }

        public override string ToString()
        {
            return RegionName;
        }
    }
}
