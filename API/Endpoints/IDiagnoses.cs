using KlinikFrontEnd.API.Models;
using Refit;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace KlinikFrontEnd.API.Endpoints
{
    internal interface IDiagnoses
    {
        [Get("/api/diagnoses")]
        Task<KlinikAPIResponse<List<Diagnose>>> GetAll();
    }
}
