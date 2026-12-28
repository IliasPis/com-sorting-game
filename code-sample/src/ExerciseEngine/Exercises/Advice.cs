using System;
using System.Linq;

namespace ExerciseEngine.Exercises
{
    /// <summary>Chooses a text by the share of right answers, for example one from 0% on and another from 70% on.</summary>
    public sealed class Advice
    {
        private readonly (double From, string Text)[] _levels;

        public Advice(params (double From, string Text)[] levels)
        {
            _levels = levels.OrderByDescending(level => level.From).ToArray();

            if (_levels.Length == 0 || _levels[^1].From > 0)
            {
                throw new ArgumentException("One level has to begin at zero, or some players get no advice.");
            }
        }

        public string For(double share)
        {
            return _levels.First(level => share >= level.From).Text;
        }
    }
}
