using System;

namespace ExerciseEngine.Exercises
{
    /// <summary>A place that accepts items, such as a bin, a gap in a sentence or a point on a map.</summary>
    public sealed class Target<TPlace>
    {
        public Target(TPlace place, int capacity = int.MaxValue)
        {
            Place = place;
            Capacity = capacity > 0 ? capacity : throw new ArgumentOutOfRangeException(nameof(capacity));
        }

        public TPlace Place { get; }

        public int Capacity { get; }
    }
}
