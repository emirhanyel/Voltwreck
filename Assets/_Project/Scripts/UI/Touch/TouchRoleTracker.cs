using System;
using UnityEngine;

namespace Game.UI.Touch
{
    /// <summary>
    /// Pure logic that gives each finger a <see cref="TouchRole"/> and keeps it until the finger is lifted.
    /// At most one finger moves and one aims. Never allocates after construction.
    /// </summary>
    /// <remarks>
    /// Per frame: <see cref="BeginFrame"/>, <see cref="TryUpdate"/> for every finger on the screen,
    /// <see cref="RemoveLifted"/>, then <see cref="Add"/> for the fingers TryUpdate did not know.
    /// Lifted fingers go first, so a finger landing in the same frame can take over their role.
    /// </remarks>
    public sealed class TouchRoleTracker
    {
        private struct Finger
        {
            public int Id;
            public TouchRole Role;
            public Vector2 Start;
            public Vector2 Position;
            public bool IsSeen;
        }

        private readonly Finger[] _fingers;
        private int _count;

        /// <param name="capacity">Most fingers tracked at once. Further ones do nothing.</param>
        public TouchRoleTracker(int capacity)
        {
            if (capacity <= 0)
            {
                throw new ArgumentOutOfRangeException(nameof(capacity));
            }

            _fingers = new Finger[capacity];
        }

        /// <summary>Starts a frame: every known finger counts as lifted until it is updated.</summary>
        public void BeginFrame()
        {
            for (int i = 0; i < _count; i++)
            {
                _fingers[i].IsSeen = false;
            }
        }

        /// <summary>Updates a known finger. Returns false if the finger is new.</summary>
        public bool TryUpdate(int id, Vector2 position)
        {
            for (int i = 0; i < _count; i++)
            {
                if (_fingers[i].Id == id)
                {
                    _fingers[i].Position = position;
                    _fingers[i].IsSeen = true;
                    return true;
                }
            }

            return false;
        }

        /// <summary>Forgets the fingers that were not updated this frame, freeing their roles.</summary>
        public void RemoveLifted()
        {
            for (int i = _count - 1; i >= 0; i--)
            {
                if (!_fingers[i].IsSeen)
                {
                    _count--;
                    _fingers[i] = _fingers[_count];
                }
            }
        }

        /// <summary>Adds a new finger and decides its role.</summary>
        /// <param name="id">Unique id of this touch.</param>
        /// <param name="start">Where the finger went down, in pixels.</param>
        /// <param name="position">Where it is now, in pixels.</param>
        /// <param name="isOnMoveSide">Whether it went down on the move half of the screen.</param>
        /// <param name="canControl">False if it started on UI or while the game is frozen.</param>
        public void Add(int id, Vector2 start, Vector2 position, bool isOnMoveSide, bool canControl)
        {
            if (_count == _fingers.Length)
            {
                return;
            }

            _fingers[_count] = new Finger
            {
                Id = id,
                Role = canControl ? PickRole(isOnMoveSide) : TouchRole.Ignored,
                Start = start,
                Position = position,
                IsSeen = true,
            };
            _count++;
        }

        /// <summary>Takes the role away from every held finger. They do nothing until lifted.</summary>
        public void ReleaseAll()
        {
            for (int i = 0; i < _count; i++)
            {
                _fingers[i].Role = TouchRole.Ignored;
            }
        }

        /// <summary>Finds the finger that moves or aims.</summary>
        /// <param name="role"><see cref="TouchRole.Move"/> or <see cref="TouchRole.Aim"/>.</param>
        /// <param name="start">Where it went down, in pixels.</param>
        /// <param name="position">Where it is now, in pixels.</param>
        /// <returns>False if no finger has that role.</returns>
        public bool TryGet(TouchRole role, out Vector2 start, out Vector2 position)
        {
            for (int i = 0; i < _count; i++)
            {
                if (_fingers[i].Role == role)
                {
                    start = _fingers[i].Start;
                    position = _fingers[i].Position;
                    return true;
                }
            }

            start = default;
            position = default;
            return false;
        }

        private TouchRole PickRole(bool isOnMoveSide)
        {
            if (isOnMoveSide && !TryGet(TouchRole.Move, out _, out _))
            {
                return TouchRole.Move;
            }

            return TryGet(TouchRole.Aim, out _, out _) ? TouchRole.Ignored : TouchRole.Aim;
        }
    }
}
