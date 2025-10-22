using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Xml.Linq;
using static Pract4._1.Person4;

namespace Pract4._1
{
    internal class Person4
    {
        private string name;
        private int age;
        private int course;

        public Person4(string name, int age, int course)
        {
            this.name = name;
            this.age = age;
            this.course = course;
        }

        public virtual void MyRating() { return; }


        public string Name
        {
            get { return name; }

            set
            {

                if (string.IsNullOrWhiteSpace(value))
                {
                    Console.WriteLine($"The name cannot be empty.");
                    name = "nothing";
                }
                else
                {
                    name = value;
                }

            }
        }

        public int Age
        {
            get { return age; }
            set
            {

                if (value < 0)
                {
                    Console.WriteLine($"Age cannot be negative.");
                    age = 0;
                }
                else
                {
                    age = value;
                }

            }
        }

        public int Course
        {
            get { return course; }
            set
            {

                if (value < 1)
                {
                    Console.WriteLine($"You are not enrolled.");
                }
                else if (value > 7)
                {
                    Console.WriteLine($"You have already completed your studies.");
                }
                else
                {
                    course = value;
                }

            }
        }

        public virtual void GetStudentInfo()
        {
            Console.WriteLine($"Student name: {name}, age {age}, course {course}");
        }

        public virtual void EditStudent()
        {

            Console.WriteLine($"Enter updated information for the student.");
            Console.WriteLine();
            Console.Write($"Name: ");
            string? nameStud = Console.ReadLine();
            this.Name = nameStud;

            Console.WriteLine();
            Console.Write($"Age: ");
            string? ageStud = Console.ReadLine();
            int age1 = int.Parse(ageStud);
            this.Age = age1;

            Console.WriteLine();
            Console.Write($"Course: ");
            string? courseStud = Console.ReadLine();
            int course1 = int.Parse(courseStud);
            this.Course = course1;
            Console.WriteLine();

        }

        public string CourseStud()
        {
            if (course > 0 && course <= 4)
                return "Your course: Bachelor's degree.";
            else if (4 < course && course <= 7)
                return "Your course: Master's degree.";
            else
                return "Invalid course.";
        }
    }

    public class StudentAssesment
    {
        private const int Disciplines = 10;
        private const int Marks = 10;

        public string[] subjects = new string[Disciplines];
        private int[,] grades = new int[Disciplines, Marks];

        private static Random random = new Random();

        public void InputSubjects() // уводить 10 дисціплин
        {
            Console.WriteLine($"Enter the {Disciplines} disciplines you have: ");
            for (int i = 0; i < Disciplines; i++)
            {
                Console.Write($"{1 + i}.");
                string input = Console.ReadLine();
                subjects[i] = input;
            }

        }
        public void RandomGrades()
        {
            for (int i = 0; i < Disciplines; i++)
            {
                for (int j = 0; j < Marks; j++)
                {
                    grades[i, j] = random.Next(56, 101);
                }
            }
        } // уводить 10 цінок для кожної дисціплини

        public double Calculate()
        {
            double sum = 0;
            for (int i = 0; i < Disciplines; i++)
            {
                for (int j = 0; j < Marks; j++)
                {
                    sum += grades[i, j];
                }
            }

            double average = sum / (Disciplines * Marks);
            return average;
        } // обчислює середнє арифметичне з усіх предметів

        public void ShowDisciplinMark()
        {
            Console.WriteLine($"_You have the following grades in the next subjects_");
            Console.WriteLine();
            for (int i = 0; i < Disciplines; i++)
            {
                string subjectName = string.IsNullOrEmpty(subjects[i]) ? $"subject {i + 1}" : subjects[i];
                Console.Write($"{subjectName,-15}: ");

                for (int j = 0; j < Marks; j++)
                {
                    Console.Write($"{grades[i, j],3}");
                    if (j < Marks - 1)
                    {
                        Console.Write(" ");
                    }
                }

                Console.WriteLine();

            }
        }

    }

    class Student : Person4
    {
        private string faculty;
        private string group;

        public Student(string name, int age, string faculty, string group, int course)
            : base(name, age, course)
        {                
            this.faculty = faculty;
            this.group = group;
        }

        public string Faculty
        {
            get { return faculty; }
            set {
                if (string.IsNullOrWhiteSpace(value))
                {
                    Console.WriteLine($"The faculty cannot be empty.");
                    faculty = "nothing";
                }
                else
                {
                    faculty = value;
                }
            }
        }

        public string Group
        {
            get { return group; }
            set
            {
                if (string.IsNullOrWhiteSpace(value))
                {
                    Console.WriteLine($"The group cannot be empty.");
                    group = "nothing";
                }
                else
                {
                    group = value;
                }
            }
        }
        public override void EditStudent()
        {
            base.EditStudent();

            Console.WriteLine();
            Console.Write($"Group: ");
            string? groupStud = Console.ReadLine();     
            this.Group = groupStud;

            Console.WriteLine();
            Console.Write($"Faculty: ");
            string? facultyStud = Console.ReadLine();
            this.Faculty = facultyStud;
        }

        public override void GetStudentInfo()
        {
            base.GetStudentInfo();
            Console.WriteLine($"Faculty: {Faculty}, Group: {Group}.");
        }

        public StudentAssesment strating1 = new StudentAssesment();
        public StudentAssesment strating2 = new StudentAssesment();


        public override void MyRating()
        {
            strating1.RandomGrades();
            strating2.RandomGrades();

            double RatingforfirstModul = strating1.Calculate();
            Console.WriteLine($"Student rating for the first module = {RatingforfirstModul:F2}");

            Console.WriteLine();

            double RatingforSecondModul = strating2.Calculate();
            Console.WriteLine($"Student rating for the second module = {RatingforSecondModul:F2}");

            Console.WriteLine();

            double RatingSemestr = (RatingforfirstModul + RatingforSecondModul) / 2.0;
            Console.WriteLine();


            switch (RatingSemestr)
            {
                case >= 82:
                    Console.WriteLine("Your rating is excellent.");
                    break;
                case < 60:
                    Console.WriteLine("You don't have enough points, retake the exam.");
                    break;
                default:
                    Console.WriteLine("Average result, could be better.");
                    break;
            }
        }

    }


}
