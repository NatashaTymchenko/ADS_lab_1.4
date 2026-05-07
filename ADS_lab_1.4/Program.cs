using System;

namespace SortingLab
{
    class Program
    {
        static void Main(string[] args)
        {
            Console.OutputEncoding = System.Text.Encoding.UTF8;

            Student[] students = new Student[]
            {
                new Student("Шевченко", "Олександр", 302, "ФКНТ"),
                new Student("Коваленко", "Марія", 101, "ФПМВ"),
                new Student("Бойко", "Іван", 205, "ФТЛ"),
                new Student("Мельник", "Анна", 101, "ФПМВ"),
                new Student("Кравченко", "Петро", 401, "АКФ")
            };

            Console.WriteLine("Масив до сортування:");
            PrintArray(students);

            Sorter.InsertionSort(students);

            Console.WriteLine("\nМасив після сортування (алгоритм вставкою, за зростанням номера групи):");
            PrintArray(students);

            Console.ReadLine();
        }

        static void PrintArray(Student[] array)
        {
            Console.WriteLine(new string('-', 64));
            Console.WriteLine(string.Format("{0,-10} | {1,-15} | {2,-15} | {3,-15}", "Група", "Прізвище", "Ім'я", "Факультет"));
            Console.WriteLine(new string('-', 64));

            foreach (var student in array)
            {
                Console.WriteLine(student.ToString());
            }
        }
    }
}