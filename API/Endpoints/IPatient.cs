using KlinikFrontEnd.API.DTO;
using KlinikFrontEnd.API.Models;
using Newtonsoft.Json;
using Refit;
using System;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace KlinikFrontEnd.API.Endpoints
{
    internal interface IPatient
    {
        [Get("/api/patients")]
        Task<KlinikAPIResponse<List<Patient>>> GetAllPatients();

        [Post("/api/patients")]
        Task<KlinikAPIResponse<Patient>> InsertNewPatient([Body] PatientDTO patient);

        [Put("/api/patients/{id}")]
        Task<KlinikAPIResponse<Patient>> Update([Body] PatientDTO patient, int id);

        [Delete("/api/patients/{id}")]
        Task<KlinikAPIResponse<Patient>> Delete(int id);
    }
}