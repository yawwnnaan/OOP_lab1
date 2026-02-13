using System;

namespace Lab1_OOP
{
    public class Racket : SportsEquipment
    {
        public double HandleSize { get; set; }
        public double Tension { get; set; }

        public Racket(double weight, string material, double handleSize, double tension)
            : base(weight, material)
        {
            HandleSize = handleSize;
            Tension = tension;
        }

        public override void Use()
        {
            Console.WriteLine("Ракетку используют для ударов по мячу/волану.");
        }

        public override string GetInfo()
        {
            return base.GetInfo() + $", Размер ручки: {HandleSize}, Натяжение: {Tension}";
        }
        public override int GetLoadPoints()
        {
            return 20;
        }

    }
}
