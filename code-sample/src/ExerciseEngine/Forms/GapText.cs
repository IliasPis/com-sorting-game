using System;
using System.Collections.Generic;
using System.Linq;
using System.Text.RegularExpressions;
using ExerciseEngine.Exercises;

namespace ExerciseEngine.Forms
{
    /// <summary>
    /// A sentence with gaps, written the way an author would write it: "A [kettle] boils [water]". The words in
    /// brackets become the items, and their places become the targets.
    /// </summary>
    public sealed class GapText
    {
        private static readonly Regex Gap = new Regex(@"\[(?<word>[^\[\]]+)\]", RegexOptions.CultureInvariant);

        private readonly string[] _solution;

        public GapText(string source)
        {
            _solution = Gap.Matches(source).Cast<Match>().Select(match => match.Groups["word"].Value).ToArray();

            if (_solution.Length == 0)
            {
                throw new FormatException("The text has no gap. Write the words to drag in [brackets].");
            }

            // Split returns the fixed parts and the words in turn.
            Parts = Gap.Split(source).Where((_, index) => index % 2 == 0).ToArray();
        }

        /// <summary>The fixed parts of the sentence. There is one gap between each part and the next one.</summary>
        public IReadOnlyList<string> Parts { get; }

        /// <summary>
        /// Creates the exercise. An item is the number of a word and a place is the number of a gap. Two gaps with the
        /// same word accept either copy of it.
        /// </summary>
        public Exercise<int, int> ToExercise()
        {
            int[] numbers = Enumerable.Range(0, _solution.Length).ToArray();

            return new Exercise<int, int>(
                numbers,
                numbers.Select(gap => new Target<int>(gap, capacity: 1)).ToArray(),
                (word, gap) => _solution[word] == _solution[gap]);
        }

        public string Word(int number)
        {
            return _solution[number];
        }
    }
}
