using AdventOfLemon.Framework;
using Xunit.Abstractions;

namespace AdventOfLemon.Test.Framework;

/// <summary>Writes puzzle logs, including debug ones, to the output of the running test.</summary>
public sealed class TestPuzzleLog(ITestOutputHelper output) : IPuzzleLog
{
    public bool IsDebugEnabled => true;

    public void Info(string message) => output.WriteLine(message);

    public void Debug(string message) => output.WriteLine(message);
}
