using System;
using System.Collections.Generic;
using System.Text;

namespace attendance.Domain.Enities
{
    public class Staff
    {
        public int Id { get; set; }
        public string Name { get; set; } = string.Empty;
        public string Email { get; set; } = string.Empty;
        public string Phone { get; set; } = string.Empty;
        public string Department { get; set; } = string.Empty;

        public int UserId { get; set; }       // Foreign key -> Users table
        public User User { get; set; } = null!; // Navigation property
    }
}
