using AdventOfLemon.Framework;

var catalog = PuzzleCatalog.FromAssembly(typeof(Puzzle).Assembly);
return PuzzleApp.Run(args, catalog, Console.Out, Console.Error);
