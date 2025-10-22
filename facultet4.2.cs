using System;
using System.Collections.Generic;
using System.Linq;
using System.Reflection;
using System.Text;
using System.Threading.Tasks;
using System.Xml.Linq;

namespace Pract4._2
{
    public class facultet4
    {
        

        Cafedra FirstCafedra = new Cafedra();
        Cafedra SecondCafedra = new Cafedra();


        public void CallMethods()
        {
            Console.WriteLine($"_Information about the first department_");
            Console.WriteLine();
            FirstCafedra.InputNamecafedra();
            FirstCafedra.InputNumberTeachers();
            FirstCafedra[0] = "Programing";
            FirstCafedra.ShowInfo();

            Console.WriteLine($"_Information about the second department_");
            Console.WriteLine();
            SecondCafedra.InputNamecafedra();
            SecondCafedra.InputNumberTeachers();
            SecondCafedra[0] = "OOP";
            SecondCafedra.ShowInfo();
        }


        public class Cafedra
        {
            public string? nameCafedra;
            public int numberTeachers;
            private string[] disciplin = new string[10];

            public string this[int index]
            {
                get { return disciplin[index]; }
                set
                {
                    disciplin[index] = value;
                }
            }
            public string? NameCafedra
            {
                get { return nameCafedra; }
                set {
                    if (string.IsNullOrWhiteSpace(value))
                    {
                        Console.WriteLine($"The name cannot be empty.");
                        nameCafedra = "nothing";
                    }
                    else
                    {
                        nameCafedra = value;
                    }
                }
            }

            public int NumberTeachers
            {
                get { return numberTeachers; }
                set
                {
                    if (value < 0)
                    {
                        Console.WriteLine($"Amount cannot be negative.");
                        numberTeachers = 0;
                    }
                    else
                    {
                        numberTeachers = value;
                    }
                }
            }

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
