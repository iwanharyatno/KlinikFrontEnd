using Refit;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace KlinikFrontEnd.API.DTO
{
    internal class PatientRecordsQuery
    {
        [AliasAs("limit")]
        public int? Limit { get; set; }
    }
}
