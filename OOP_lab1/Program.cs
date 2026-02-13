using System;

namespace lab1_OOP
{
    class Program
    {
        static void Main()
        {
            Workout w1 = new Workout();
            w1.InputData();

            int checkedDuration = w1.DurationMinutes;
            w1.SetDuration(ref checkedDuration);

            w1.CalculateCalories(out double c);

            Console.WriteLine("\nТренировка 1");
            w1.PrintInfo();

            w1.PrintNotes("Выпила воды", "Сделала растяжку");

            Console.WriteLine($"Сожженные калории: {c}");

            Workout w2 = new Workout(DateTime.Today, "фитнес", 30);
            w2.CalculateCalories(out double c2);

            Console.WriteLine("\nТренировка 2");
            w2.PrintInfo();

            Console.WriteLine($"Сожженные калории: {c2}");
        }
    }
}