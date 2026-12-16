using EngineeringPMS.Domain.Entities;
using System;
using System.Collections.Generic;
using System.Text;


namespace EngineeringPMS.Application.Interfaces
{
    public interface IUserRepository
    {
        Task<User?> GetByIdAsync(int userId);

        Task<User?> GetByUsernameAsync(string username);

        Task<bool> EmailExistsAsync(string email);

        Task<bool> UserNameExistsAsync(string username);

        Task<int> AddAsync(User user);
    }
}
