using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Text;


namespace EngineeringPMS.Application.DTOs
{
    public sealed class LoginRequestDto
    {


        [Required(ErrorMessage = "Enter a username.")]
        public string Username { get; set; } = string.Empty;

        [Required(ErrorMessage = "Enter a password.")]
        public string Password { get; set; } = string.Empty;


    }
}
