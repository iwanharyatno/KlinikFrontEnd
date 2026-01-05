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
    internal interface IMedicineUnit
    {
        [Get("/api/medicine-units")]
        Task<KlinikAPIResponse<List<MedicineUnit>>> GetMedicineUnits();

        [Post("/api/medicine-units")]
        Task<KlinikAPIResponse<MedicineUnit>> CreateUnit([Body] CreateMedicineUnitDTO payload);

        [Put("/api/medicine-units/{id}")]
        Task<KlinikAPIResponse<MedicineUnit>> UpdateUnit([Body] CreateMedicineUnitDTO payload, int id);

        [Delete("/api/medicine-units/{id}")]
        Task<KlinikAPIResponse<MedicineUnit>> DeleteUnit(int id);
    }
}
