using System;
using System.Linq;
using ExerciseEngine.Exercises;
using NUnit.Framework;

namespace ExerciseEngine.Tests
{
    public class ExerciseTests
    {
        private static readonly string[] Numbers = { "two", "three", "four" };

        private readonly Target<string> _even = new Target<string>("even", capacity: 2);
        private readonly Target<string> _odd = new Target<string>("odd");
        private Exercise<string, string> _exercise = null!;

        [SetUp]
        public void Prepare_an_exercise_about_even_and_odd_numbers()
        {
            _exercise = new Exercise<string, string>(
                Numbers, new[] { _even, _odd }, (number, place) => (number == "three") == (place == "odd"));
        }

        [Test]
        public void The_result_appears_only_after_the_last_item()
        {
            _exercise.Drop("two", _odd);
            _exercise.Drop("three", _odd);
            Assert.That(_exercise.Result, Is.Null);

            _exercise.Drop("four", _even);
            Assert.That(_exercise.Result!.Right, Is.EqualTo(2));
            Assert.That(_exercise.Result.Mistakes.Single().Item, Is.EqualTo("two"));
        }

        [Test]
        public void An_item_that_is_dropped_outside_returns_to_its_place()
        {
            _exercise.Drop("two", _even);
            _exercise.Drop("three", _even);
            Assert.That(_exercise.Waiting, Is.EqualTo(new[] { "four" }));

            _exercise.DropOutside("two");
            Assert.That(_exercise.Waiting, Is.EqualTo(new[] { "two", "four" }));
        }

        [Test]
        public void A_full_target_refuses_an_item_until_a_place_is_free()
        {
            _exercise.Drop("two", _even);
            _exercise.Drop("three", _even);
            Assert.That(_exercise.Drop("four", _even), Is.EqualTo(DropResult.TargetIsFull));

            _exercise.Drop("three", _odd);
            Assert.That(_exercise.Drop("four", _even), Is.EqualTo(DropResult.Placed));
            Assert.That(_exercise.Result!.Share, Is.EqualTo(1));
        }

        [Test]
        public void An_item_can_be_dropped_again_on_the_full_target_where_it_lies()
        {
            _exercise.Drop("two", _even);
            _exercise.Drop("three", _even);

            Assert.That(_exercise.Drop("two", _even), Is.EqualTo(DropResult.Placed));
        }

        [Test]
        public void After_the_result_nothing_moves_until_a_new_attempt()
        {
            foreach (string number in Numbers)
            {
                _exercise.Drop(number, _odd);
            }

            Assert.That(_exercise.Drop("two", _even), Is.EqualTo(DropResult.ExerciseIsOver));
            _exercise.DropOutside("two");
            Assert.That(_exercise.Result!.Right, Is.EqualTo(1));

            _exercise.Restart();
            Assert.That(_exercise.Result, Is.Null);
            Assert.That(_exercise.Waiting, Is.EqualTo(Numbers));
        }

        [Test]
        public void An_impossible_exercise_is_refused_when_it_is_created()
        {
            Assert.That(Create(items: Array.Empty<string>(), _odd), Throws.ArgumentException);
            Assert.That(Create(items: new[] { "two", "two" }, _odd), Throws.ArgumentException);
            Assert.That(Create(items: Numbers, _even), Throws.ArgumentException);
        }

        private static Action Create(string[] items, Target<string> target)
        {
            return () => _ = new Exercise<string, string>(items, new[] { target }, (_, _) => true);
        }
    }
}
