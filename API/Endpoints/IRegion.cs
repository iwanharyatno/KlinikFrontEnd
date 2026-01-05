using KlinikFrontEnd.API.Models;
using Refit;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace KlinikFrontEnd.API.Endpoints
{
    internal interface IRegion
    {
        [Get("/api/regions/{code}")]
        Task<KlinikAPIResponse<List<Region>>> GetRegions(string code);
    }
}
