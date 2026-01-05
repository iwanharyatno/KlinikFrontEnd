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
    internal interface IMedicineType
    {
        [Get("/api/medicine-types")]
        Task<KlinikAPIResponse<List<MedicineType>>> GetMedicineTypes();

        [Post("/api/medicine-types")]
        Task<KlinikAPIResponse<MedicineType>> CreateType([Body] CreateMedicineTypeDTO payload);

        [Put("/api/medicine-types/{id}")]
        Task<KlinikAPIResponse<MedicineType>> UpdateType([Body] CreateMedicineTypeDTO payload, int id);

        [Delete("/api/medicine-types/{id}")]
        Task<KlinikAPIResponse<MedicineType>> DeleteType(int id);
    }
}
