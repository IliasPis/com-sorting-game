using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using System.Text;

namespace ExerciseEngine.Saving
{
    /// <summary>
    /// Turns the name that a player has typed into a file name that every system accepts. Letters of all alphabets
    /// stay. Everything that could mean something else, such as a path, is removed.
    /// </summary>
    public static class SafeFileName
    {
        private const int LongestName = 60;

        // Windows does not accept these names, whatever the extension is.
        private static readonly HashSet<string> Reserved = new HashSet<string>(
            new[] { "CON", "PRN", "AUX", "NUL" }
                .Concat(Enumerable.Range(1, 9).SelectMany(number => new[] { $"COM{number}", $"LPT{number}" })),
            StringComparer.OrdinalIgnoreCase);

        public static string From(string typed, string fallback, string extension)
        {
            var name = new StringBuilder();

            // Normalize refuses text with half a character, for example of an emoji. The way through UTF-8 replaces it.
            string valid = Encoding.UTF8.GetString(Encoding.UTF8.GetBytes(typed));
            TextElementEnumerator characters = StringInfo.GetTextElementEnumerator(valid.Normalize());

            while (characters.MoveNext())
            {
                string character = characters.GetTextElement();

                if (name.Length + character.Length > LongestName)
                {
                    break;
                }

                if (char.IsLetterOrDigit(character, 0))
                {
                    name.Append(character);
                }
                else if (name.Length > 0 && name[^1] != '-')
                {
                    name.Append('-');
                }
            }

            string result = name.ToString().TrimEnd('-');
            return (result.Length == 0 || Reserved.Contains(result) ? fallback : result) + extension;
        }
    }
}
