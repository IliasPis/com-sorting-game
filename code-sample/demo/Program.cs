using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using System.Text;
using ExerciseEngine.Exercises;
using ExerciseEngine.Forms;
using ExerciseEngine.Saving;

CultureInfo.CurrentCulture = CultureInfo.InvariantCulture;
Console.OutputEncoding = Encoding.UTF8;

var advice = new Advice((0, "Listen to the instruments again."), (0.7, "Well done."));

Console.WriteLine("1. Objects into groups: every instrument belongs to a family");
var families = new Dictionary<string, string>
{
    ["violin"] = "strings",
    ["harp"] = "strings",
    ["flute"] = "wind",
    ["trumpet"] = "wind",
    ["drum"] = "percussion",
};
Target<string>[] groups = { new("strings"), new("wind"), new("percussion") };
var sorting = new Exercise<string, string>(
    families.Keys.ToArray(), groups, (instrument, family) => families[instrument] == family);
Drop(sorting, "violin", groups[0]);
Drop(sorting, "harp", groups[1]);
Drop(sorting, "flute", groups[1]);
Drop(sorting, "trumpet", groups[1]);
Drop(sorting, "drum", groups[2]);
Finish(sorting);

Console.WriteLine();
Console.WriteLine("2. Groups into places: every row of the orchestra has room for one family");
Target<int>[] rows = { new(1, capacity: 1), new(2, capacity: 1), new(3, capacity: 1) };
string[] seating = { "strings", "wind", "percussion" };
var placing = new Exercise<string, int>(seating, rows, (family, row) => seating[row - 1] == family);
Drop(placing, "strings", rows[0]);
Drop(placing, "wind", rows[0]);
Drop(placing, "wind", rows[1]);
Drop(placing, "percussion", rows[2]);
Finish(placing);

Console.WriteLine();
Console.WriteLine("3. Words into a sentence");
var text = new GapText("The [violin] has four [strings] and is played with a [bow].");
Exercise<int, int> sentence = text.ToExercise();
Console.WriteLine($"   {string.Join("____", text.Parts)}");
Drop(sentence, 0, sentence.Targets[0], text.Word);
Drop(sentence, 2, sentence.Targets[1], text.Word);
Drop(sentence, 1, sentence.Targets[2], text.Word);
Finish(sentence, text.Word);

Console.WriteLine();
Console.WriteLine("4. What a player types, and the name of the file");

foreach (string typed in new[] { "Μαρία / 4β", "../../secret", "🎻 Ada", "CON", string.Empty })
{
    Console.WriteLine($"   {$"\"{typed}\"",-16} {SafeFileName.From(typed, fallback: "report", ".png")}");
}

static void Drop<TItem, TPlace>(
    Exercise<TItem, TPlace> exercise, TItem item, Target<TPlace> target, Func<TItem, string>? name = null)
    where TItem : notnull
{
    DropResult result = exercise.Drop(item, target);
    Console.WriteLine($"   {name?.Invoke(item) ?? item.ToString(),-10} to {target.Place,-10}  {result}");
}

void Finish<TItem, TPlace>(Exercise<TItem, TPlace> exercise, Func<TItem, string>? name = null)
    where TItem : notnull
{
    Result<TItem, TPlace> result = exercise.Result!;
    IEnumerable<string?> mistakes = result.Mistakes.Select(mistake => name?.Invoke(mistake.Item) ?? mistake.Item.ToString());
    Console.WriteLine($"   {result.Right} of {result.Placements.Count} right. Mistakes: "
        + $"{string.Join(", ", mistakes.DefaultIfEmpty("none"))}. {advice.For(result.Share)}");
}
