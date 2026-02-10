using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace VizsgaTancStudio
{
    public class Course
    {
        public Course(long id, string name, string type, int length, string instructor)
        {
            Id = id;
            Name = name;
            Type = type;
            Length = length;
            Instructor = instructor;
        }

        public long Id { get; set; }
        public string Name { get; set; }
        public string Type { get; set; }
        public int Length { get; set; }
        public string Instructor { get; set; }

        public override string ToString()
        => $"{Name} | {Type} | {Length} perc | Oktató: {Instructor}";
    }
}

