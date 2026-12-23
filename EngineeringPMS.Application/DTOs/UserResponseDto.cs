using System;
using System.Collections.Generic;
using System.Text;
using EngineeringPMS.Domain.Entities;
namespace EngineeringPMS.Application.DTOs
{
    public sealed class UserResponseDto
    {
        public int Id { get; set; }

        public string Username { get; set; } = string.Empty;

        public string Email { get; set; } = string.Empty;

        public string Role { get; set; } = string.Empty;


    }



}
