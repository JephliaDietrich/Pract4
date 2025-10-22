using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Pract4._3
{
    public partial class facultet4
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


        public partial class Cafedra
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
                set
                {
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

           
        }
    }
}
