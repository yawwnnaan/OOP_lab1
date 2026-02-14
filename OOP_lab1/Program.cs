using Lab1_OOP;
using System;
using System.Collections.Generic;

namespace OOP_lab1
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

            int checkedDuration = minutes;
            FixDuration(ref checkedDuration);

            Workout w = new Workout();
            w.SetData(DateTime.Today, type, checkedDuration);
            w.CalculateCalories(out double calories);

            Console.WriteLine();
            var gym = new Gym<SportsEquipment>("Универсальный зал");
            gym.Add(new Ball(0.45, "кожа", 22, "футбольный"));
            gym.Add(new Ball(0.60, "резина", 24, "баскетбольный"));
            gym.Add(new Racket(0.30, "карбон", 4.2, 26));
            gym.Add(new TrainingMachine(80, "сталь", 50, "спина и бицепс"));

            gym.PrintInventory();

            Console.WriteLine();
            Console.WriteLine("Сортировка по весу");
            List<SportsEquipment> sorted = gym.Inventory.SortByWeight(ascending: true);

            for (int i = 0; i < sorted.Count; i++)
            {
                SportsEquipment item = sorted[i];
                Console.WriteLine($"{i + 1}. {item.GetInfo()}");
            }

            Console.WriteLine();
            Console.WriteLine("Выберите инвентарь для тренировки (0 закончить выбор)");

            List<SportsEquipment> selected = new List<SportsEquipment>();

            while (true)
            {
                Console.Write("Номер: ");
                int.TryParse(Console.ReadLine(), out int choice);

                if (choice == 0) break;

                if (choice >= 1 && choice <= sorted.Count)
                {
                    selected.Add(sorted[choice - 1]);
                    Console.WriteLine("Добавлено");
                }
                else
                {
                    Console.WriteLine("Предмет не найден");
                }
            }

            Console.WriteLine();
            Console.WriteLine("ОТЧЁТ ПО ТРЕНИРОВКЕ");
            Console.WriteLine($"Дата занятия: {w.Date:dd.MM.yyyy}");
            Console.WriteLine($"Вид спорта: {w.Type}");
            Console.WriteLine($"Длительность: {w.DurationMinutes} мин.");
            Console.WriteLine($"Сожжённые калории: {calories} ккал");

            Console.WriteLine();
            Console.WriteLine("Использованный инвентарь");

            if (selected.Count == 0)
            {
                Console.WriteLine("Инвентарь не использовался");
            }
            else
            {
                foreach (var item in selected)
                {
                    Console.WriteLine(item.GetInfo());
                    item.Use();

                    if (item is ITrainable trainable)
                    {
                        trainable.Train();
                    }
                }
            }

            Console.WriteLine();
            Console.WriteLine("СТАТИСТИКА ЗАЛА");
            Console.WriteLine($"Общий вес инвентаря: {gym.TotalWeight} кг");
            Console.WriteLine($"Добавлено предметов в этот тип зала: {Gym<SportsEquipment>.ItemsAdded}");

            Console.WriteLine();
            Console.WriteLine("ПРИВЕДЕНИЕ ТИПОВ");

            List<SportsEquipment> baseList = gym.AsBaseList();
            Console.WriteLine($"Получили список базового типа, элементов: {baseList.Count}");

            var mixed = new List<SportsEquipment>
            {
                new Ball(0.50, "кожа", 23, "волейбольный"),
                new Racket(0.20, "алюминий", 3.9, 24)
            };

            var onlyBalls = Gym<Ball>.FilterToT(mixed);
            Console.WriteLine($"Из смешанного списка выбрано мячей: {onlyBalls.Count}");

            try
            {
                SportsEquipment eq = new Racket(0.30, "карбон", 4.2, 26);
                Ball forced = Gym<Ball>.ForceCast(eq);
                Console.WriteLine(forced.GetInfo());
            }
            catch (InvalidCastException)
            {
                Console.WriteLine("Нельзя привести ракетку к мячу");
            }
        }

        static void FixDuration(ref int minutes)
        {
            if (minutes < 0)
                minutes = Math.Abs(minutes);
        }
    }
}