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
    internal interface IPrescription
    {
        [Get("/api/medical-records/{recordId}/prescriptions")]
        Task<KlinikAPIResponse<Prescription>> GetPrescriptionList(int recordId);

        [Post("/api/medical-records/{recordId}/prescriptions")]
        Task<KlinikAPIResponse<PrescriptionDetail>> InsertNewPrescription([Body] PrescriptionDTO prescription, int recordId);

        [Get("/api/medical-records/{recordId}/prescriptions/{prescriptionId}")]
        Task<KlinikAPIResponse<PrescriptionDetail>> GetPrescriptionById(int recordId, int prescriptionId);

        [Put("/api/medical-records/{recordId}/prescriptions/{prescriptionId}")]
        Task<KlinikAPIResponse<PrescriptionDetail>> UpdatePrescription([Body] PrescriptionDTO prescription, int recordId, int prescriptionId);

        [Delete("/api/medical-records/{recordId}/prescriptions/{prescriptionId}")]
        Task<KlinikAPIResponse<PrescriptionDetail>> DeletePrescription(int recordId, int prescriptionId);

        [Put("/api/medical-records/{recordId}/prescriptions/pay")]
        Task<KlinikAPIResponse<PrescriptionDetail>> PayPrescription([Body] PrescriptionPaymentDTO payload, int recordId);
    }
}
