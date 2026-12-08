using System;

namespace ExerciseTrackingApp
{
    public class Activity
    {
        private string _date;
        private int _minutes;

        public Activity(string date, int minutes)
        {
            _date = date;
            _minutes = minutes;
        }


        public string Date => _date;
        public string Minutes => _minutes;

        public virtual string GetActivityName()
        {
            return "Activity";
        }


        public virtual double GetDistance()
        {
            return 0.0;
        }


        public virtual double GetSpeed()
        {
            return 0.0;
        }


        public virtual double GetPace()
        {
            return 0.0;
        }


        public virtual string GetSummary()
        {
            double distance = GetDistance();
            double speed = GetSpeed();
            double pace = GetPace();

            return string.Format(
                CultureInfo.InvariantCulture,
                "{0} {1} ({2} min) - Distance {3:0.0} miles, Speed {4:0.0} mph, Pace: {5:0.0} min per mile",
                _date,
                GetActivityName(),
                _minutes,
                distance,
                speed,
                pace
            );
        }
    }


    public class Running : Activity
    {
        private double _distance;

        public Running(string date, int minutes, double distance) : base(date, minutes)
        {
            _distance = distance;
        }

        public override string GetActivityName()
        {
            return "Running";
        }


        public override double GetDistance()
        {
            return _distance;
        }


        public override double GetSpeed()
        {
            if (Minutes <= 0)
            {
                return 0.0;
            }
            return (_distance / Minutes) * 60.0;
        }


        public override double GetPace()
        {
            if (_distance <= 0)
            {
                return 0.0;
            }
            return Minutes / _distance;
        }
    }


    public class Cycling : Activity
    {
        private double _speed;
        public Cycling(string date, int minutes, double speed) : base(date, minutes)
        {
            _speed = speed;
        }

        public override string GetActivityName()
        {
            return "Stationary Bicycle";
        }


        public override double GetDistance()
        {
            return _speed * Minutes / 60.0;
        }


        public override double GetSpeed()
        {
            return _speed;
        }


        public override double GetPace()
        {
            if (_speed <= 0)
            {
                return 0.0;
            }
            return 60.0 / _speed;
        }
    }


    public class Swimming : Activity
    {
        private int _laps;

        public Swimming(string date, int minutes, int laps) : base(date, minutes)
        {
            _laps = laps;
        }


        public override string GetActivityName()
        {
            return "Swimming";
        }


        public override double GetDistance()
        {
            return _laps * 50.0 / 1000.0 * 0.62;
        }


        public override double GetSpeed()
        {
            if (Minutes <= 0)
            {
                return 0.0;
            }
            return GetDistance() / Minutes * 60.0;
        }


        public override double GetPace()
        {
            double distance = GetDistance();
            if (distance <= 0)
            {
                return 0.0;
            }
            return Minutes / distance;
        }
    }


    class Program
    {
        static void Main()
        {
            List<Activity> activities = new List<Activity>
            {
                new Running("03 Nov 2022", 30, 3.0),
                new Cycling("03 Nov 2022", 45, 12.0),
                new Swimming("03 Nov 2022", 30, 20)
            };

            foreach (Activity activity in activities)
            {
                Console.WriteLine(activity.GetSummary());
            }
        }
    }
}