using System;
using System.Collections.Generic;
using System.Linq;
using ExerciseEngine.Exercises;
using ExerciseEngine.Forms;
using NUnit.Framework;

namespace ExerciseEngine.Tests
{
    /// <summary>Three exercises that look different to the player and are the same class.</summary>
    public class FormsTests
    {
        [Test]
        public void Objects_into_groups()
        {
            var families = new Dictionary<string, string>
            {
                ["violin"] = "strings",
                ["harp"] = "strings",
                ["flute"] = "wind",
            };
            Target<string>[] targets = { new Target<string>("strings"), new Target<string>("wind") };
            var exercise = new Exercise<string, string>(
                families.Keys.ToArray(), targets, (instrument, family) => families[instrument] == family);

            exercise.Drop("violin", targets[0]);
            exercise.Drop("harp", targets[1]);
            exercise.Drop("flute", targets[1]);

            Assert.That(exercise.Result!.Right, Is.EqualTo(2));
        }

        [Test]
        public void Groups_into_places_with_room_for_one()
        {
            Target<int>[] rows = { new Target<int>(1, capacity: 1), new Target<int>(2, capacity: 1) };
            var exercise = new Exercise<string, int>(
                new[] { "strings", "percussion" }, rows, (family, row) => (family == "strings") == (row == 1));

            exercise.Drop("strings", rows[0]);
            Assert.That(exercise.Drop("percussion", rows[0]), Is.EqualTo(DropResult.TargetIsFull));

            exercise.Drop("percussion", rows[1]);
            Assert.That(exercise.Result!.Share, Is.EqualTo(1));
        }

        [Test]
        public void Words_into_a_sentence()
        {
            var text = new GapText("A [violin] has four [strings].");
            Exercise<int, int> exercise = text.ToExercise();
            Assert.That(text.Parts, Is.EqualTo(new[] { "A ", " has four ", "." }));

            exercise.Drop(0, exercise.Targets[0]);
            exercise.Drop(1, exercise.Targets[1]);

            Assert.That(exercise.Result!.Share, Is.EqualTo(1));
            Assert.That(text.Word(1), Is.EqualTo("strings"));
        }

        [Test]
        public void Two_gaps_with_the_same_word_accept_either_copy()
        {
            Exercise<int, int> exercise = new GapText("Step by [step], [step] by step.").ToExercise();

            exercise.Drop(0, exercise.Targets[1]);
            exercise.Drop(1, exercise.Targets[0]);

            Assert.That(exercise.Result!.Share, Is.EqualTo(1));
        }

        [Test]
        public void A_text_without_a_gap_is_refused()
        {
            Assert.That(() => new GapText("Nothing to drag here."), Throws.TypeOf<FormatException>());
        }

        [TestCase(0.0, "Look at the lesson again.")]
        [TestCase(0.69, "Look at the lesson again.")]
        [TestCase(0.7, "Well done.")]
        [TestCase(1.0, "Well done.")]
        public void The_advice_follows_from_the_share_of_right_answers(double share, string text)
        {
            var advice = new Advice((0.7, "Well done."), (0, "Look at the lesson again."));

            Assert.That(advice.For(share), Is.EqualTo(text));
        }

        [Test]
        public void Advice_that_leaves_out_the_weakest_players_is_refused()
        {
            Assert.That(() => new Advice((0.5, "Well done.")), Throws.ArgumentException);
        }
    }
}
