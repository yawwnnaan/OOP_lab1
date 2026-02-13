using System;

namespace Lab1_OOP
{
    public class TrainingMachine : SportsEquipment, ITrainable
    {
        public int Load { get; set; }
        public string MuscleGroups { get; set; }

        public TrainingMachine(double weight, string material, int load, string muscleGroups)
            : base(weight, material)
        {
            Load = load;
            MuscleGroups = muscleGroups;
        }

        public override void Use()
        {
            Console.WriteLine(
                $"Тренажёр используют с нагрузкой {Load}. Мышцы: {MuscleGroups}."
            );
        }

        public void Train()
        {
            Console.WriteLine("Выполняется подход на тренажёре.");
        }

        public override string GetInfo()
        {
            return base.GetInfo() + $", Нагрузка: {Load}, Группы мышц: {MuscleGroups}";
        }
        public override int GetLoadPoints()
        {
            return 30 + Load;
        }

    }
}
