using System.Runtime.CompilerServices;

// Lets the EditMode tests build sound libraries in memory and read the audio engine's state.
[assembly: InternalsVisibleTo("Game.Tests.EditMode")]
