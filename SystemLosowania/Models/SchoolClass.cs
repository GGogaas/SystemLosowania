using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SystemLosowania.Models
{
    public class SchoolClass
    {
        public string ClassName { get; set; } = string.Empty;
        public int LuckyNumber { get; set; } = 0;
        public DateTime LuckyNumberDate { get; set; } = DateTime.MinValue;
        public List<Student> Students { get; set; } = new();
        

    }
}
