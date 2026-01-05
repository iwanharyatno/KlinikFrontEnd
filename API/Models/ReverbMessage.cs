using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace KlinikFrontEnd.API.Models
{
    internal class ReverbMessage
    {
        public string Event { get; set; }
        public string Data { get; set; }
        public string Channel { get; set; }
    }

    internal class ReverbMessageData
    {
        public string Message { get; set; }
    }
}
