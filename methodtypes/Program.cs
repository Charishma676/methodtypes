using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace methodtypes
{
    class student
    {
        static string college = "abc college";
        public void GetDetails()
        {
            Console.WriteLine("Enter student id");
            int sid = int.Parse(Console.ReadLine());
            Console.WriteLine("Enter student name:");
            string name = Console.ReadLine();
            Console.WriteLine("Enter Student age:");
            int age = int.Parse(Console.ReadLine());

        }
        public static void DisplayCollege()
        {
            Console.WriteLine("College name:" + college);
        }
        public void DisplayDetails()

        {
            Console.WriteLine("Student  id is:" + sid);
            Console.WriteLine("Student name is:" + name);
            Console.WriteLine("Student age is:" + age);
            Console.WriteLine("College name is:" + college);
        }




        internal class Program
        {
            static void Main(string[] args)
            {
                student[] students = new student[3];
                for (int i = 0; i <= students.Length; i++)
                {
                    students[i] = new student();
                    students[i].GetDetails();
                }
                for (int i = 0; i <= students.Length; i++)
                {
                    students[i].DisplayDetails();
                }
                student.DisplayCollege();
            }
        }
    }
}
