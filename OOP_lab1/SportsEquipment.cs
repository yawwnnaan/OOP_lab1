using System;

namespace Lab1_OOP
{
    public abstract class SportsEquipment
    {
        protected double _weight;

        private string _material;

        public double Weight
        {
            get { return _weight; }
            set { _weight = value < 0 ? 0 : value; }
        }

        public string Material
        {
            get { return _material; }
            set { _material = string.IsNullOrWhiteSpace(value) ? "неизвестно" : value.Trim(); }
        }

        protected SportsEquipment(double weight, string material)
        {
            Weight = weight;
            Material = material;
        }

        public virtual string GetInfo()
        {
            return $"Вес: {Weight} кг, Материал: {Material}";
        }

        public abstract void Use();

        public abstract int GetLoadPoints();


    }
}
