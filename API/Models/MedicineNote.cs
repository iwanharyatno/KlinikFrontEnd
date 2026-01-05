using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace KlinikFrontEnd.API.Models
{
    internal class MedicineNote
    {
        public string MedicineName { get; set; }
        public string PatientName { get; set; }
        public string Note { get; set; }
        public DateTime Date { get; set; }
        public int NoteId { get; set; }
    }
}
