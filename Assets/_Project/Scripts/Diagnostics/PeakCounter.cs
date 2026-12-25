using System;
using Unity.Profiling;

namespace Game.Diagnostics
{
    /// <summary>Remembers the highest value of one of Unity's memory counters.</summary>
    /// <remarks>
    /// The two counters below also work in release builds, unlike most others. If a device doesn't have one, the peak
    /// stays 0.
    /// </remarks>
    public sealed class PeakCounter : IDisposable
    {
        /// <summary>All memory of the app, as the operating system sees it.</summary>
        public const string AppMemory = "System Used Memory";

        /// <summary>The used part of the C# heap.</summary>
        public const string ManagedMemory = "GC Used Memory";

        private ProfilerRecorder _recorder;

        /// <summary>Starts the counter.</summary>
        public PeakCounter(string counter)
        {
            _recorder = ProfilerRecorder.StartNew(ProfilerCategory.Memory, counter);
        }

        /// <summary>The highest value that <see cref="Sample"/> saw, in bytes.</summary>
        public long Peak { get; private set; }

        /// <summary>Reads the current value.</summary>
        public void Sample()
        {
            if (_recorder.Valid)
            {
                Peak = Math.Max(Peak, _recorder.LastValue);
            }
        }

        /// <summary>Stops the counter. It holds memory that C# doesn't clean up by itself.</summary>
        public void Dispose()
        {
            _recorder.Dispose();
        }
    }
}
