using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace KlinikFrontEnd.API.Models
{
    public class MedicalCertificate
    {
        public string CertificateNumber { get; set; }
        public string PatientName { get; set; }
        public string PatientAge { get; set; }
        public string PatientAddress { get; set; }
        public string PatientOccupation { get; set; }
        public string SickDuration { get; set; }
        public string StartDate { get; set; }
        public string EndDate { get; set; }
        public string DoctorName { get; set; }
        public string IssueDate { get; set; }

        // Render the content into a formatted string
        public string RenderContent()
        {
            return $@"

Dengan ini menerangkan bahwa berdasarkan hasil pemeriksaan yang telah dilakukan kepada pasien :
    Nama          : {PatientName}
    Umur          : {PatientAge}
    Alamat        : {PatientAddress}
    Pekerjaan     : {PatientOccupation}
    
Tidak bisa mengikuti kegiatan seperti biasa dikarenakan SAKIT selama : {SickDuration} hari mulai dari tanggal {StartDate} sampai dengan tanggal {EndDate}.
Terima kasih.
";
        }
    }
}
