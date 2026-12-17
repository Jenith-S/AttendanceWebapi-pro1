using System;
using System.Collections.Generic;
using System.Text;

namespace attendance.Domain.Enities
{
    public class Student
    {
        public int Id { get; set; }
        public string Name { get; set; } = string.Empty;
        public string Email { get; set; } = string.Empty;
        public string Phone { get; set; } = string.Empty;
        public string RollNumber { get; set; } = string.Empty;
        public string Department { get; set; } = string.Empty;
        public int Year { get; set; }

        public int UserId { get; set; }
        public User User { get; set; } = null!;

        // One student has many at

        public ICollection<Attendance> Attendances { get; set; } = new List<Attendance>();
        public ICollection<Mark> Marks { get; set; } = new List<Mark>();
        public ICollection<Fee> Fees { get; set; } = new List<Fee>();
    }
}
