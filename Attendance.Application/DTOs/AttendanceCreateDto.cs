using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Text;

namespace Attendance.Application.DTOs
{
    public class AttendanceCreateDto
    {
        [Required] public int StudentId { get; set; }
        [Required] public DateTime Date { get; set; }
        public bool IsPresent { get; set; }
    }
}
