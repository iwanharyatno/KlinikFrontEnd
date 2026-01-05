using KlinikFrontEnd.API.DTO;
using KlinikFrontEnd.API.Models;
using Refit;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace KlinikFrontEnd.API.Endpoints
{
    internal interface IMedicalLetter
    {
        [Post("/api/skd")]
        Task<KlinikAPIResponse<MedicalLetter>> CreateMedicalLetter([Body] MedicalLetterDTO medicicalLetter);

        [Get("/api/skd/current-numbers")]
        Task<KlinikAPIResponse<CurrentNumbers>> GetCurrentNumbers();

        [Get("/api/skd/detail")]
        Task<KlinikAPIResponse<MedicalLetter>> GetMedicalLetter([AliasAs("no_surat_full")] string noSuratFull);
    }
}
