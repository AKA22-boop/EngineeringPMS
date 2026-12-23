using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Text;

namespace EngineeringPMS.Application.DTOs
{
    public sealed class RegisterRequestDto
    {
        [Required(ErrorMessage = "Enter a username.")]
        [StringLength(100, MinimumLength = 3)]
        public string Username { get; set; } = string.Empty;

        [Required(ErrorMessage = "Enter an email.")]
        [EmailAddress(ErrorMessage = "Enter a valid email.")]
        [StringLength(256)]
        public string Email { get; set; } = string.Empty;

        [Required(ErrorMessage = "Enter a password.")]
        [MinLength(8, ErrorMessage = "Use at least 8 characters for the password.")]
        public string Password { get; set; } = string.Empty;

    }
}
