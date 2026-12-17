using System;
using System.Collections.Generic;
using System.Text;

namespace attendance.Domain.Enities
{
    public class Mark
    {
        public int Id { get; set; }
        public int StudentId { get; set; }
        public Student Student { get; set; } = null!;
        public string Subject { get; set; } = string.Empty;
        public int MarksObtained { get; set; }
        public int MaxMarks { get; set; }
    }
}
