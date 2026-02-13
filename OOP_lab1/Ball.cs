using System;

namespace Lab1_OOP
{
    public class Ball : SportsEquipment
    {
        public double Diameter { get; set; }
        public string BallType { get; set; }

        public Ball(double weight, string material, double diameter, string ballType)
            : base(weight, material)
        {
            Diameter = diameter;
            BallType = ballType;
        }

        public override void Use()
        {
            Console.WriteLine($"Мяч ({BallType}) используют для игры: броски, удары, пасы.");
        }

        public override string GetInfo()
        {
            return base.GetInfo() + $", Диаметр: {Diameter} см, Тип мяча: {BallType}";
        }
        public override int GetLoadPoints()
        {
            return 10;
        }

    }
}
