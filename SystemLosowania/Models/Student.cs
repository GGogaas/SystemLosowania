using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SystemLosowania.Models
{
    public class Student
    {
        public string Name { get; set; } = string.Empty;
        public bool IsPresent { get; set; } = true;
        public int Cooldown { get; set; } 
        public Student() { }
        public Student(string name) => Name = name;

         }
}
