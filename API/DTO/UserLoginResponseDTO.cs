using KlinikFrontEnd.API.Models;
using Refit;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace KlinikFrontEnd.API.DTO
{
    internal class UserLoginResponseDTO
    {
        [AliasAs("user")]
        public User User { get; set; }

        [AliasAs("token")]
        public string Token {  get; set; }
    }
}
