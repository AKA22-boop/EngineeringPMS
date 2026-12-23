using EngineeringPMS.Application.DTOs;
using System;
using System.Collections.Generic;
using System.Text;

namespace EngineeringPMS.Application.Interfaces
{
    public interface IUserService
    {
        Task<UserResponseDto> RegisterAsync(string username, RegisterRequestDto request);

        Task<AuthResponseDto> LoginAsync(LoginRequestDto request);
    }
}
