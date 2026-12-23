using System;
using System.Collections.Generic;
using System.Text;

namespace EngineeringPMS.Infrastructure.Settings
{
    public sealed class JwtSettings
    {
        public string Issuer { get; set; } = "";
        public string Audience { get; set; } = "";
        public string Key { get; set; } = "";
        public int ExpiresMinutes { get; set; } = 5;
    }
}
