using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Text;

namespace Attendance.Application.DTOs
{
    public class MarkCreateDto
    {
        [Required] public int StudentId { get; set; }
        [Required] public string Subject { get; set; } = string.Empty;
        [Range(0, 1000)] public int MarksObtained { get; set; }
        [Range(1, 1000)] public int MaxMarks { get; set; }
    }
}
