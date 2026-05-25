using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Preparetion
{
    internal class Manager
    {
        List<Student> students = new List<Student>();

        public void AddStudent()
        {
            students.Add(
                new Student()
                {
                    Id = 1,
                    Name = "Thasmeer",
                    Department = ".NET"
                });

            students.Add(
                new Student()
                {
                    Id = 2,
                    Name = "Irfad",
                    Department = "MERN"
                });
            students.Add(
                new Student()
                {
                    Id = 3,
                    Name = "Mahsook",
                    Department = "GO"
                });

        }

        public void View()
        {
            foreach (Student details in students)
            {
                Console.WriteLine($"ID : {details.Id}");
                Console.WriteLine($"Name : {details.Name}");
                Console.WriteLine($"Department : {details.Department}");

            }
        }

        public void Search()
        {
            Console.WriteLine("enter id");
            int id = Convert.ToInt32(Console.ReadLine());

            var result = students.FirstOrDefault(n => n.Id == id);

            if(result != null)
            {
                Console.WriteLine(result.Name);
            }
        }

        public void Update()
        {
            foreach(Student updates in students)
            {
                if(updates.Id == 2)
                {
                    updates.Department = "Fastest GO";
                }
            }
        }

        public void Delete()
        {
            students.RemoveAt(2);
        }
    }
}
