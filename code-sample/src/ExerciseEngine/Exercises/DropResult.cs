namespace ExerciseEngine.Exercises
{
    /// <summary>What happened to an item when the player let go of it.</summary>
    public enum DropResult
    {
        Placed,

        /// <summary>The target has no free place, so the item returns to where it came from.</summary>
        TargetIsFull,

        /// <summary>The result is already on the screen. Only a new attempt accepts items again.</summary>
        ExerciseIsOver,
    }
}
