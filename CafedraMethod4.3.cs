using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Pract4._3
{
        public partial class facultet4
        {
            public partial class Cafedra
            {
                public void InputNamecafedra()
                {
                    Console.Write($"Enter the name of your department: ");
                    string? nameDep = Console.ReadLine();
                    this.NameCafedra = nameDep;
                    Console.WriteLine();

                }

                public void InputNumberTeachers()
                {
                    Console.WriteLine($"Enter the number of lecturers teaching at your department: ");
                    string? numbLect = Console.ReadLine();
                    int numb = int.Parse(numbLect);
                    this.NumberTeachers = numb;
                    Console.WriteLine();
                }

                public void ShowInfo()
                {
                    Console.WriteLine($"_Available information_");
                    Console.WriteLine($"Name: {this.NameCafedra}");
                    Console.WriteLine($"Number of lecturers: {this.NumberTeachers}");

                    Console.WriteLine($"Discipline: {this.disciplin[0]}");
                }
            }
        }
    
}
