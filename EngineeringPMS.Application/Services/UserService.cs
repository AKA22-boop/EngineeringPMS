using EngineeringPMS.Application.DTOs;
using EngineeringPMS.Application.Interfaces;
using EngineeringPMS.Domain.Entities;
using Microsoft.AspNetCore.Identity;
using System;
using System.Collections.Generic;
using System.Text;

namespace EngineeringPMS.Application.Services
{
    public class UserService : IUserService
    {
        private readonly IUserRepository _userRepository;
        private readonly IPasswordHasher<User> _passwordHasher;
        private readonly ITokenService _tokenService;

        public UserService(
            IUserRepository userRepository,
            IPasswordHasher<User> passwordHasher,
            ITokenService tokenService)
        {
            _userRepository = userRepository;
            _passwordHasher = passwordHasher;
            _tokenService = tokenService;
        }

        // Register method
        public async Task<UserResponseDto> RegisterAsync(string username, RegisterRequestDto request)
        {
            // Check if the username already exists
            if (await _userRepository.UserNameExistsAsync(request.Username))
            {
                throw new InvalidOperationException("Username already exists.");
            }

            // Check if the email already exists
            if (await _userRepository.EmailExistsAsync(request.Email))
            {
                throw new InvalidOperationException("Email already exists.");
            }

            // Create a new user
            var user = new User
            {
                Username = request.Username,
                Email = request.Email,
                Role = "Employee",
                IsActive = true
            };

            // Hash the password
            user.PasswordHash = _passwordHasher.HashPassword(
                user,
                request.Password);

            // Save the user
            await _userRepository.AddAsync(user);

            // Return safe user information
            return new UserResponseDto
            {
                Id = user.Id,
                Username = user.Username,
                Email = user.Email,
                Role = user.Role
            };
        }



        // Login method
        public async Task<AuthResponseDto> LoginAsync(LoginRequestDto request)
        {
            // Find user by username
            var user = await _userRepository.GetByUsernameAsync(request.Username);

            // Check if user exists and is active
            if (user == null || !user.IsActive)
            {
                throw new UnauthorizedAccessException("Invalid username or password.");
            }

            // Verify password
            var passwordResult = _passwordHasher.VerifyHashedPassword(
                user,
                user.PasswordHash,
                request.Password);

            if (passwordResult == PasswordVerificationResult.Failed)
            {
                throw new UnauthorizedAccessException("Invalid username or password.");
            }

            // Generate JWT token
            var (token, expiresAtUtc) = _tokenService.CreateToken(user);

            // Return authentication response
            return new AuthResponseDto
            {

                Token = token,
                ExpiresAt = expiresAtUtc,
                User = new UserResponseDto
                {
                    Id = user.Id,
                    Username = user.Username,
                    Email = user.Email,
                    Role = user.Role
                }


            };
        }

     
    }
}

    



