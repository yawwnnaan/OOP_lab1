using System;

namespace Lab1_OOP
{
    public class Workout
    {
        private DateTime _date;
        private string _type;
        private int _durationMinutes;
        private double _calories;

        public DateTime Date
        {
            get { return _date; }
            set { _date = value; }
        }
        public string Type
        {
            get { return _type; }
            set { _type = value; }
        }
        public int DurationMinutes
        {
            get { return _durationMinutes; }
            set { _durationMinutes = value; }
        }

        public double Calories
        {
            get { return _calories; }
            private set { _calories = value; }
        }

        public Workout()
        {
            _date = DateTime.Today;
            _type = "run";
            _durationMinutes = 0;
            _calories = 0;
        }

        public Workout(DateTime date, string type, int durationMinutes)
        {
            _date = date;
            _type = type;
            _durationMinutes = durationMinutes;
            _calories = 0;
        }

        public void InputData()
        {
            Console.Write("Введите тип (бег/фитнес/йога): ");
            _type = (Console.ReadLine() ?? "").Trim().ToLower();

            Console.Write("Введите продолжительность тренировки (мин): ");
            int.TryParse(Console.ReadLine(), out _durationMinutes);

            _date = DateTime.Today;
        }

        public void PrintInfo()
        {
            Console.WriteLine($"Дата: {Date:yyyy-MM-dd}");
            Console.WriteLine($"Тип: {Type}");
            Console.WriteLine($"Длительность: {DurationMinutes} мин");
        }

        public void PrintNotes(params string[] notes)
        {
            Console.WriteLine("Заметки:");
            for (int i = 0; i < notes.Length; i++)
            {
                Console.WriteLine("- " + notes[i]);
            }
        }
        public void CalculateCalories(out double calories)
        {
            double kcalPerMinute;

            if (_type == "бег")
                kcalPerMinute = 10;
            else if (_type == "фитнес")
                kcalPerMinute = 8;
            else if (_type == "йога")
                kcalPerMinute = 4;
            else
                kcalPerMinute = 6;

            calories = kcalPerMinute * _durationMinutes;
            Calories = calories;
        }

        public void SetDuration(ref int durationMinutes)
        {
            if (durationMinutes < 0)
                durationMinutes = Math.Abs(durationMinutes);

            _durationMinutes = durationMinutes;
            CalculateCalories(out _);
        }
        public void SetData(DateTime date, string type, int duration)
        {
            this.Date = date;
            this.Type = type;
            this.DurationMinutes = duration;
        }
    }
}
