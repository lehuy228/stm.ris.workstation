using STM.MedicalWorkstation.Domain.Entities;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace STM.MedicalWorkstation.Application.Interfaces
{
    public interface ISessionService
    {
        void SetToken(string accessToken, string refreshToken, DateTime expiresAt);
        UserInfo GetCurrentUser();
        bool IsLoggedIn { get; }
    }
}
