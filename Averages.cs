using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Student_Average_Calculation
{
    public class Averages
    {
        public double average(int not1, int not2, int not3)
        {
            return (double)(not1 + not2 + not3) / 3.0;

        }

        public string averageLetter(double average)
        {
            if (average >= 90)
                return "AA";
            else if (average >= 80)
                return "BA";
            else if (average >= 70)
                return "BB";
            else if (average >= 60)
                return "CB";
            else if (average >= 50)
                return "CC";
            else
                return "FF";
        }
    }

    public struct Student
    {
        public string Name { get; set; }
        public string Surname { get; set; }
        public int StudentNumber { get; set; }
        public int Not1 { get; set; }
        public int Not2 { get; set; }
        public int Not3 { get; set; }
        public Student(string name, string surname, int studentNumber, int not1, int not2, int not3)
        {
            Name = name;
            Surname = surname;
            StudentNumber = studentNumber;
            Not1 = not1;
            Not2 = not2;
            Not3 = not3;

           
        }
    }
}
