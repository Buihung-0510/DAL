using DAL.Models;
using System;
using System.Collections.Generic;
using System.Text;

namespace DAL.Models
{
    public class Class
    {
        public int Id { get; set; }
        public required string Name { get; set; }
        public List<Student> Student { get; set; } = new();
        public override string ToString()
        {
            return Name;
        }
    }
}