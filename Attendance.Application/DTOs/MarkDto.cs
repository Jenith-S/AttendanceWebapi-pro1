using System;
using System.Collections.Generic;
using System.Text;

namespace Attendance.Application.DTOs
{
    public class MarkDto
    {
        public int Id { get; set; }
        public int StudentId { get; set; }
        public string StudentName { get; set; } = string.Empty;
        public string Subject { get; set; } = string.Empty;
        public int MarksObtained { get; set; }
        public int MaxMarks { get; set; }
        public double Percentage { get; set; }
    }
}
