using EngineeringPMS.Domain.Entities;
using System;
using System.Collections.Generic;
using System.Text;

namespace EngineeringPMS.Application.Interfaces
{
    public interface IUserRepository
    {
        Task<User> GetByIdAsync(int userId);

        Task<User> GetByUserNameAsync(string username);

        Task<User> EmailExistsAsync(string email);

        Task<User> UserNameExistsAsync(string username);

        Task<User> AddAsync(User user);


    }
}
