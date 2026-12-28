using System;
using System.Collections.Generic;
using System.Linq;

namespace ExerciseEngine.Exercises
{
    /// <summary>
    /// A drag-and-drop exercise without any graphics. The type of the items, the type of the places and the rule come
    /// from outside, so the same class sorts objects into bins, puts words into sentences and assigns bins to rooms.
    /// </summary>
    public sealed class Exercise<TItem, TPlace>
        where TItem : notnull
    {
        private readonly IReadOnlyList<TItem> _items;
        private readonly IReadOnlyList<Target<TPlace>> _targets;
        private readonly Func<TItem, TPlace, bool> _belongs;
        private readonly Dictionary<TItem, Target<TPlace>> _placed = new Dictionary<TItem, Target<TPlace>>();

        /// <param name="items">What the player drags.</param>
        /// <param name="targets">Where the items can be dropped.</param>
        /// <param name="belongs">The rule that decides whether an item is right at a place.</param>
        public Exercise(
            IReadOnlyList<TItem> items, IReadOnlyList<Target<TPlace>> targets, Func<TItem, TPlace, bool> belongs)
        {
            if (items.Count == 0)
            {
                throw new ArgumentException("An exercise needs at least one item.", nameof(items));
            }

            if (items.Distinct().Count() < items.Count)
            {
                throw new ArgumentException("Two items are equal, so nobody could tell them apart.", nameof(items));
            }

            if (targets.Sum(target => (long)target.Capacity) < items.Count)
            {
                throw new ArgumentException("The targets have no room for all the items.", nameof(targets));
            }

            _items = items;
            _targets = targets;
            _belongs = belongs;
        }

        public IReadOnlyList<Target<TPlace>> Targets => _targets;

        /// <summary>The items that still have to be placed, in their original order.</summary>
        public IEnumerable<TItem> Waiting => _items.Where(item => !_placed.ContainsKey(item));

        /// <summary>Null until the last item has been placed, so no mistake is revealed too early.</summary>
        public Result<TItem, TPlace>? Result { get; private set; }

        /// <summary>Puts an item on a target. An item that already lies on another target moves.</summary>
        public DropResult Drop(TItem item, Target<TPlace> target)
        {
            if (!_items.Contains(item) || !_targets.Contains(target))
            {
                throw new ArgumentException("The item and the target have to be part of this exercise.");
            }

            if (Result is not null)
            {
                return DropResult.ExerciseIsOver;
            }

            if (_placed.Count(pair => pair.Value == target && !pair.Key.Equals(item)) == target.Capacity)
            {
                return DropResult.TargetIsFull;
            }

            _placed[item] = target;

            if (_placed.Count == _items.Count)
            {
                Result = new Result<TItem, TPlace>(_items.Select(Evaluate).ToArray());
            }

            return DropResult.Placed;
        }

        /// <summary>The player let go of the item outside every target, so it returns to its place.</summary>
        public void DropOutside(TItem item)
        {
            if (Result is null)
            {
                _placed.Remove(item);
            }
        }

        public void Restart()
        {
            _placed.Clear();
            Result = null;
        }

        private Placement<TItem, TPlace> Evaluate(TItem item)
        {
            TPlace place = _placed[item].Place;
            return new Placement<TItem, TPlace>(item, place, _belongs(item, place));
        }
    }
}
