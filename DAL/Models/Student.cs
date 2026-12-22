using System;
using System.Collections.Generic;
using System.Text;

namespace DAL.Models
{
    public class Student
    {
        public int Id { get; set; }
        public required string FullName { get; set; }
        public double Grade { get; set; }
        public int ClassId { get; set; }
        public Class? Class { get; set; }

        public override string ToString()
        {
            return $"{Id} - {FullName} - {Grade}";
        }
    }
}