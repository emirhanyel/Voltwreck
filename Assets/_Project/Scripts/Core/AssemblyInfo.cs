using System.Runtime.CompilerServices;

// Lets the EditMode tests read internal diagnostics (e.g. Stat.RecalculationCount)
// without making them part of the public API.
[assembly: InternalsVisibleTo("Game.Tests.EditMode")]
