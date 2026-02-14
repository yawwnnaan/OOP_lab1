using Lab1_OOP;
using System.Collections.Generic;
using System.Linq;

namespace OOP_lab1
{
    public static class SportsEquipmentExtensions
    {
        public static List<T> SortByWeight<T>(this IEnumerable<T> source, bool ascending = true)
            where T : SportsEquipment
        {
            if (source == null) return new List<T>();

            return ascending
                ? source.OrderBy(x => x.Weight).ToList()
                : source.OrderByDescending(x => x.Weight).ToList();
        }
    }
}