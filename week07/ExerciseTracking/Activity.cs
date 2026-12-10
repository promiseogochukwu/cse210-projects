
using System;
using System.Globalization;

namespace ExerciseTracking
{
    public abstract class Activity
    {
        private DateTime _date;
        private int _length;

        public Activity(DateTime date, int length)
        {
            _date = date;
            _length = length;
        }

        protected int GetLength()
        {
            return _length;
        }

        public abstract double GetDistance();

        public abstract double GetSpeed();

        public abstract double GetPace();

        public virtual string GetSummary()
        {
            return $"{_date.ToString("dd MMM yyyy", CultureInfo.InvariantCulture)} " +
                   $"{GetType().Name} ({_length} min): " +
                   $"Distance {GetDistance():0.0} km, " +
                   $"Speed: {GetSpeed():0.0} kph, " +
                   $"Pace: {GetPace():0.0#} min per km";
        }
    }
}
