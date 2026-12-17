using System;
using System.Collections.Generic;
using System.Text;

namespace attendance.Domain.Enities
{
    public class Attendance
    {
        public int Id { get; set; }
        public int StudentId { get; set; }
        public Student Student { get; set; } = null!;
        public DateTime Date { get; set; }
        public bool IsPresent { get; set; }   // true = Present, false = Absent
    }
}
