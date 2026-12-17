using System;
using System.Collections.Generic;
using System.Text;

namespace Attendance.Application.DTOs
{
    public class StudentFullDetailsDto
    {
        public int Id { get; set; }
        public string Name { get; set; } = string.Empty;
        public string Email { get; set; } = string.Empty;
        public string Phone { get; set; } = string.Empty;
        public string RollNumber { get; set; } = string.Empty;
        public string Department { get; set; } = string.Empty;
        public int Year { get; set; }
        public string Username { get; set; } = string.Empty;
        public double AttendancePercentage { get; set; }

        public List<AttendanceDto> Attendances { get; set; } = new();
        public List<MarkDto> Marks { get; set; } = new();
        public List<FeeDto> Fees { get; set; } = new();
    }
}
