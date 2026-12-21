using System.Runtime.CompilerServices;

// Lets the EditMode tests set up components without the Inspector (e.g. EnemyNavigator.Configure)
// without making that part of the public API.
[assembly: InternalsVisibleTo("Game.Tests.EditMode")]
