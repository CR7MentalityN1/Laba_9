using System;

namespace GenericLab
{
    class Program
    {
        static void Main(string[] args)
        {
            // 1. Тест Box
            Console.WriteLine("--- Задание 1: Box ---");
            var intBox = new Box<int>();
            intBox.Put(42);
            intBox.ShowContent();

            // 2. Тест Pair
            Console.WriteLine("\n--- Задание 2: Pair ---");
            var strPair = new Pair<string>("Hello", "World");
            strPair.Print();
            strPair.Swap();
            strPair.Print();

            // 3. Тест Triple
            Console.WriteLine("\n--- Задание 3: Triple ---");
            var triple = new Triple<string>();
            triple.Add("Первый");
            triple.Add("Второй");
            triple.Add("Третий");
            triple.PrintAll();

            // 4. Тест Calculator
            Console.WriteLine("\n--- Задание 4: Calculator ---");
            var calc = new Calculator<int>();
            Console.WriteLine($"5 больше 3? {calc.IsGreater(5, 3)}");

            // 5. Тест Storage
            Console.WriteLine("\n--- Задание 5: Storage ---");
            var studentStorage = new Storage<string>();
            studentStorage.Add("Алексей");
            studentStorage.Add("Мария");
            Console.WriteLine($"Количество студентов: {studentStorage.Count()}");
            
            foreach (var student in studentStorage.GetAll())
            {
                Console.WriteLine($"Студент: {student}");
            }

            // Ожидание нажатия клавиши, чтобы консоль не закрылась сразу
            Console.WriteLine("\nНажмите любую клавишу для выхода...");
            Console.ReadKey();
        }
    }
}