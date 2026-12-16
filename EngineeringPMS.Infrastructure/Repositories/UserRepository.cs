using EngineeringPMS.Application.Interfaces;
using EngineeringPMS.Infrastructure.Data;
using EngineeringPMS.Domain.Entities;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Text;

namespace EngineeringPMS.Infrastructure.Repositories;

public class UserRepository : IUserRepository
{

    public UserRepository(ApplicationDbContext context)
{
    _context = context;
}


    private readonly ApplicationDbContext _context;


 
    Task<User?> IUserRepository.GetByIdAsync(int userId)
    {
        return _context.Users.FirstOrDefaultAsync(u => u.Id == userId);
    }

    Task<User?> IUserRepository.GetByUsernameAsync(string username)
    {
        return _context.Users.FirstOrDefaultAsync(u => u.Username == username);
    }


    Task<bool> IUserRepository.EmailExistsAsync(string email)
    {
        return _context.Users.AnyAsync(u => u.Email == email);
    }

    Task<bool> IUserRepository.UserNameExistsAsync(string username)
    {
        return _context.Users.AnyAsync(u => u.Username == username);
    }

    async Task<int> IUserRepository.AddAsync(User user)
    {
        _context.Users.Add(user);
        await _context.SaveChangesAsync();
        return user.Id;
    }


}
