using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Text;

namespace Attendance.Application.DTOs
{
    public class StudentUpdateDto
    {
        [Required] public string Name { get; set; } = string.Empty;
        [Required, EmailAddress] public string Email { get; set; } = string.Empty;
        [Required] public string Phone { get; set; } = string.Empty;
        [Required] public string RollNumber { get; set; } = string.Empty;
        [Required] public string Department { get; set; } = string.Empty;
        [Range(1, 5)] public int Year { get; set; }
    }
}

