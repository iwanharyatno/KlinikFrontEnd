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
    internal interface IAuthenticate
    {
        [Get("/api/user")]
        Task<User> GetCurrentUser();

        [Post("/api/login")]
        Task<KlinikAPIResponse<UserLoginResponseDTO>> Login([Body] UserLoginDTO data);

        [Post("/api/logout")]
        Task<KlinikAPIResponse<string>> Logout();
    }
}
