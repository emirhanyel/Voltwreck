using System;

namespace Game.Core.Collections
{
    /// <summary>
    /// A first-in, first-out queue with a fixed capacity. Used to cap how many of something exist:
    /// when <see cref="IsFull"/>, dequeue the oldest item before adding a new one.
    /// </summary>
    /// <remarks>Allocates only its array, at construction.</remarks>
    /// <typeparam name="T">The item type.</typeparam>
    public sealed class RingBuffer<T>
    {
        private readonly T[] _items;
        private int _head;

        /// <summary>Creates an empty buffer.</summary>
        /// <param name="capacity">Maximum number of items; at least 1.</param>
        public RingBuffer(int capacity)
        {
            if (capacity < 1)
            {
                throw new ArgumentOutOfRangeException(nameof(capacity), capacity, "Capacity must be at least 1.");
            }

            _items = new T[capacity];
        }

        /// <summary>Maximum number of items.</summary>
        public int Capacity => _items.Length;

        /// <summary>Items currently stored.</summary>
        public int Count { get; private set; }

        /// <summary>True when no more items fit.</summary>
        public bool IsFull => Count == _items.Length;

        /// <summary>Adds an item as the newest.</summary>
        /// <param name="item">The item to add.</param>
        /// <exception cref="InvalidOperationException">The buffer is full.</exception>
        public void Enqueue(T item)
        {
            if (IsFull)
            {
                throw new InvalidOperationException("The ring buffer is full; dequeue the oldest item first.");
            }

            _items[(_head + Count) % _items.Length] = item;
            Count++;
        }

        /// <summary>Returns the oldest item without removing it.</summary>
        /// <exception cref="InvalidOperationException">The buffer is empty.</exception>
        public T Peek()
        {
            ThrowIfEmpty();
            return _items[_head];
        }

        /// <summary>Removes and returns the oldest item.</summary>
        /// <exception cref="InvalidOperationException">The buffer is empty.</exception>
        public T Dequeue()
        {
            ThrowIfEmpty();
            T item = _items[_head];
            _items[_head] = default; // don't keep a removed object alive
            _head = (_head + 1) % _items.Length;
            Count--;
            return item;
        }

        private void ThrowIfEmpty()
        {
            if (Count == 0)
            {
                throw new InvalidOperationException("The ring buffer is empty.");
            }
        }
    }
}
