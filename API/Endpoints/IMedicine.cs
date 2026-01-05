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
    internal interface IMedicine
    {
        [Get("/api/medicines")]
        Task<KlinikAPIResponse<List<Medicine>>> GetMedicineList();

        [Post("/api/medicines")]
        Task<KlinikAPIResponse<Medicine>> CreateMedicine([Body] CreateMedicineDTO payload);

        [Put("/api/medicines/{medicineId}")]
        Task<KlinikAPIResponse<Medicine>> UpdateMedicine([Body] CreateMedicineDTO payload, int medicineId);

        [Delete("/api/medicines/{medicineId}")]
        Task<KlinikAPIResponse<Medicine>> DeleteMedicine(int medicineId);
    }
}
