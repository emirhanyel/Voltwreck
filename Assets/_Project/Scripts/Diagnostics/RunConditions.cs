namespace Game.Diagnostics
{
    /// <summary>What a run was measured on, and its values that are not frame times.</summary>
    public struct RunConditions
    {
        /// <summary>The app version, with "-perf" in a test build.</summary>
        public string Version { get; set; }

        /// <summary>True in a Development Build, whose numbers are too low.</summary>
        public bool IsDevelopmentBuild { get; set; }

        /// <summary>IL2CPP or Mono.</summary>
        public string Backend { get; set; }

        /// <summary>The device model.</summary>
        public string Device { get; set; }

        /// <summary>The screen's refresh rate.</summary>
        public double RefreshRate { get; set; }

        /// <summary>True if the run was won.</summary>
        public bool Won { get; set; }

        /// <summary>Highest memory use of the app in bytes. 0 if unknown.</summary>
        public long PeakMemory { get; set; }

        /// <summary>Highest use of the C# heap in bytes. 0 if unknown.</summary>
        public long PeakManagedMemory { get; set; }

        /// <summary>Garbage collections during the counted frames.</summary>
        public int Collections { get; set; }
    }
}
