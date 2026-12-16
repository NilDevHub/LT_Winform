using Lab04_01.Models;
using System;
using System.Collections.Generic;
using System.Text;

namespace Lab04_01.Models
{
    public class Class
    {
        public int Id { get; set; }
        public required string Name { get; set; }

        public List<Student> Students { get; set; }
    }
}
