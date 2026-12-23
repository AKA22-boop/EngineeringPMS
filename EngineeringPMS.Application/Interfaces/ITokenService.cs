using EngineeringPMS.Domain.Entities;
using System;
using System.Collections.Generic;
using System.Text;

namespace EngineeringPMS.Application.Interfaces
{
    public interface ITokenService
    {
        (string Token, DateTime ExpiresAtUtc) CreateToken(User user);
        
    }
}
