using System;
using System.Collections.Generic;
using System.Text;

namespace attendance.Domain.Enities
{
    public class Fee
    {
        public int Id { get; set; }
        public int StudentId { get; set; }
        public Student Student { get; set; } = null!;
        public string Description { get; set; } = string.Empty; // e.g. "Semester 1 Tuition"
        public decimal TotalAmount { get; set; }
        public decimal PaidAmount { get; set; }
        public DateTime DueDate { get; set; }
    }
}
