using Lab1_OOP;
using System;
using System.Collections.Generic;
using System.Linq;

namespace OOP_lab1
{
    public class Gym<T> where T : SportsEquipment
    {
        private readonly List<T> _inventory = new List<T>();

        public static int ItemsAdded { get; private set; }

        public string Name { get; }

        public Gym(string name)
        {
            Name = string.IsNullOrWhiteSpace(name) ? "Зал" : name.Trim();
        }
        public IReadOnlyList<T> Inventory => _inventory;

        public void Add(T item)
        {
            if (item == null) return;
            _inventory.Add(item);
            ItemsAdded++;
        }

        public double TotalWeight => _inventory.Sum(x => x.Weight);

        public void PrintInventory()
        {
            Console.WriteLine("Инвентарь зала");
            if (_inventory.Count == 0)
            {
                Console.WriteLine("Инвентаря нет");
                return;
            }

            for (int i = 0; i < _inventory.Count; i++)
            {
                var item = _inventory[i];
                Console.WriteLine($"{i + 1}. {item.GetInfo()}");
            }
        }
        public void UseAll()
        {
            if (_inventory.Count == 0)
            {
                Console.WriteLine("Инвентаря нет");
                return;
            }

            for (int i = 0; i < _inventory.Count; i++)
            {
                var item = _inventory[i];
                Console.WriteLine($"{item.GetType().Name} {item.GetInfo()}");
                item.Use();
            }
        }

        public List<SportsEquipment> AsBaseList()
        {
            return _inventory.Cast<SportsEquipment>().ToList();
        }
        public static List<T> FilterToT(IEnumerable<SportsEquipment> items)
        {
            var result = new List<T>();
            foreach (var it in items)
            {
                if (it is T typed)
                    result.Add(typed);
            }
            return result;
        }

        public static T ForceCast(SportsEquipment item)
        {
            return (T)item;
        }

    }
}