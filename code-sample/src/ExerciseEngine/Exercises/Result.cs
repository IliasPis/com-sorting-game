using System.Collections.Generic;
using System.Linq;

namespace ExerciseEngine.Exercises
{
    /// <summary>The result of a finished attempt, with every item, so the game can show each mistake.</summary>
    public sealed class Result<TItem, TPlace>
    {
        public Result(IReadOnlyList<Placement<TItem, TPlace>> placements)
        {
            Placements = placements;
        }

        public IReadOnlyList<Placement<TItem, TPlace>> Placements { get; }

        public int Right => Placements.Count(placement => placement.IsRight);

        public double Share => (double)Right / Placements.Count;

        public IEnumerable<Placement<TItem, TPlace>> Mistakes => Placements.Where(placement => !placement.IsRight);
    }
}
