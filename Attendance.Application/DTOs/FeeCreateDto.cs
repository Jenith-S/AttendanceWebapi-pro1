using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Text;

namespace Attendance.Application.DTOs
{
    public class FeeCreateDto
    {
        [Required] public int StudentId { get; set; }
        [Required] public string Description { get; set; } = string.Empty;
        [Range(0, 10000000)] public decimal TotalAmount { get; set; }
        [Range(0, 10000000)] public decimal PaidAmount { get; set; }
        [Required] public DateTime DueDate { get; set; }
    }
}
