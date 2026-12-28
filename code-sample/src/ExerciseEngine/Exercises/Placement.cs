namespace ExerciseEngine.Exercises
{
    /// <summary>Where one item ended up, and whether it belongs there.</summary>
    public readonly struct Placement<TItem, TPlace>
    {
        public Placement(TItem item, TPlace place, bool isRight)
        {
            Item = item;
            Place = place;
            IsRight = isRight;
        }

        public TItem Item { get; }

        public TPlace Place { get; }

        public bool IsRight { get; }
    }
}
