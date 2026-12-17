using System;
using System.Collections.Generic;
using System.Text;

namespace Attendance.Application.DTOs
{
    public class LoginResponseDto
    {
        public int UserId { get; set; }
        public string Username { get; set; } = string.Empty;
        public string Role { get; set; } = string.Empty;
        public string Name { get; set; } = string.Empty;
        public int ProfileId { get; set; }
        public string Message { get; set; } = string.Empty;

        public string Token { get; set; } = string.Empty;   // NEW
        public DateTime ExpiresAt { get; set; }             // NEW
    }
}
