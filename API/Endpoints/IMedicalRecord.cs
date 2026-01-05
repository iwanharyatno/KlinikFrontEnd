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
    internal interface IMedicalRecord
    {
        [Get("/api/medical-records")]
        Task<KlinikAPIResponse<List<MedicalRecord>>> GetAllMedicalRecords();

        [Get("/api/medical-records/{recordId}")]
        Task<KlinikAPIResponse<MedicalRecord>> GetFullMedicalRecord(int recordId);

        [Delete("/api/medical-records/{recordId}")]
        Task<KlinikAPIResponse<MedicalRecord>> DeleteRecord(int recordId);

        [Put("/api/medical-records/{recordId}/change-status")]
        Task<KlinikAPIResponse<MedicalRecord>> ChangeStatus(int recordId, [Query] string status);

        [Post("/api/patients/{patientId}/records")]
        Task<KlinikAPIResponse<MedicalRecord>> InsertRecord([Body] MedicalRecordDTO record, int patientId);

        [Put("/api/patients/{patientId}/records/{recordId}")]
        Task<KlinikAPIResponse<MedicalRecord>> UpdateRecord([Body] MedicalRecordDTO record, int patientId, int recordId);

        [Get("/api/patients/{patientId}/records/{recordId}")]
        Task<KlinikAPIResponse<MedicalRecord>> GetRecord(int patientId, int recordId);

        [Get("/api/patients/{patientId}/records")]
        Task<KlinikAPIResponse<List<MedicalRecord>>> GetPatientRecords(int patientId);

        [Get("/api/patients/{patientId}/records")]
        Task<KlinikAPIResponse<List<MedicalRecord>>> GetPatientRecords(int patientId, [Query] PatientRecordsQuery query);
    }
}
