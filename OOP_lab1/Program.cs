using System;
using System.Collections.Generic;

namespace Lab1_OOP
{
    class Program
    {
        static void Main()
        {
            Console.WriteLine("НОВАЯ ТРЕНИРОВКА");

            Console.Write("Тип активности (бег/фитнес/йога): ");
            string type = (Console.ReadLine() ?? "").Trim().ToLower();

            Console.Write("Продолжительность в минутах: ");
            int.TryParse(Console.ReadLine(), out int minutes);

            Workout w = new Workout();

            int checkedDuration = minutes;
            w.SetDuration(ref checkedDuration);

            w.SetData(DateTime.Today, type, checkedDuration);

            w.CalculateCalories(out double calories);

            Console.WriteLine("\nДОСТУПНЫЙ ИНВЕНТАРЬ");

            List<SportsEquipment> inventory = new List<SportsEquipment>
            {
                new Ball(0.45, "кожа", 22, "футбольный"),
                new Ball(0.60, "резина", 24, "баскетбольный"),
                new Racket(0.30, "карбон", 4.2, 26),
                new TrainingMachine(80, "сталь", 50, "спина и бицепс")
            };

            for (int i = 0; i < inventory.Count; i++)
            {
                string kind = inventory[i] switch
                {
                    Ball => "Мяч",
                    Racket => "Ракетка",
                    TrainingMachine => "Тренажёр",
                    _ => "Инвентарь"
                };
                Console.WriteLine($"{i + 1}. {kind} — {inventory[i].GetInfo()}");
            }
            Console.WriteLine("0. Подтвердить выбор");

            List<SportsEquipment> selected = new List<SportsEquipment>();

            while (true)
            {
                Console.Write("\nДобавить инвентарь (введите цифру): ");
                int.TryParse(Console.ReadLine(), out int choice);

                if (choice == 0) break;

                if (choice >= 1 && choice <= inventory.Count)
                {
                    selected.Add(inventory[choice - 1]);
                    Console.WriteLine("Добавлено.");
                }
                else
                {
                    Console.WriteLine("Предмет не найден.");
                }
            }

            Console.WriteLine("\nОТЧЕТ ПО ТРЕНИРОВКЕ");
            Console.WriteLine($"Дата занятия: {w.Date:dd.MM.yyyy}");
            Console.WriteLine($"Вид спорта:   {w.Type}");
            Console.WriteLine($"Длительность: {w.DurationMinutes} мин.");
            Console.WriteLine($"Сожжённые калории: {calories} ккал");

            Console.WriteLine();
            w.PrintNotes("Выпита вода", "Выполнена растяжка");

            Console.WriteLine("\nИспользованное оборудование:");

            if (selected.Count == 0)
            {
                Console.WriteLine("  — инвентарь не использовался");
            }
            else
            {
                foreach (SportsEquipment item in selected)
                {
                    string kind = item is Ball ? "Мяч" : item is Racket ? "Ракетка" : "Тренажёр";

                    Console.WriteLine($"\n{kind}: {item.GetInfo()}");
                    Console.WriteLine($"Нагрузка: {item.GetLoadPoints()}");

                    Console.Write("Применение: ");
                    item.Use();

                    var maybeBall = item as Ball;
                    if (maybeBall != null)
                    {
                        Console.WriteLine($"Диаметр мяча: {maybeBall.Diameter} см");
                    }

                    if (item is ITrainable trainable)
                    {
                        Console.Write("Прогресс: ");
                        trainable.Train();
                    }
                }
            }
        }
    }
}