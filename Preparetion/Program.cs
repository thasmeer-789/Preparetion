using Preparetion;
using System;


class Program
{
    static void Main()
    {
        Manager students = new Manager();

    while (true)
        {
            Console.WriteLine("1.Add");
            Console.WriteLine("2.View");
            Console.WriteLine("3.Search");
            Console.WriteLine("4.Update");
            Console.WriteLine("5.Delete");
            Console.WriteLine("6.Exit");

            int choice = Convert.ToInt32(Console.ReadLine());

            switch (choice)
            {
                case 1:
                    students.AddStudent();

                    break;

                case 2:
                    students.View();

                    break;

                case 3:

                    students.Search();

                    break;

                case 4:

                    students.Update();

                    break;

                case 5:

                    students.Delete();

                    break;

                case 6:

                    return;
            }
        }


    }
}