using attendance.Domain.Enum;
using System;
using System.Collections.Generic;
using System.Text;

namespace attendance.Domain.Enities
{
    public class User
    {
        public int Id { get; set; }                         // Primary key
        public string Username { get; set; } = string.Empty;
        public string Password { get; set; } = string.Empty; // plain text for learning only
        public UserRole Role { get; set; }
    }
}
