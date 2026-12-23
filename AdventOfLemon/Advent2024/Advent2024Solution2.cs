using AdventOfLemon.Data;
using AdventOfLemon.Framework;
using AdventOfLemon.Utilities;

namespace AdventOfLemon.Advent2024;

[Puzzle(2024, 2, "Safe Reports")]
public class Advent2024Solution2 : Puzzle
{
    public override object? PartOne() => LoadReports().Count(IsSafeReportBasic);

    public override object? PartTwo() => LoadReports().Count(IsSafeReport);

    private static List<List<int>> LoadReports() =>
        DataParser.ParseDataIntoIntLists(AdventData2024.PuzzleTwoReportData);

    public bool IsSafeReportBasic(List<int> report)
    {
        if (report.Count < 2)
            return true;
        if (report[1] == report[0])
            return false;

        var isValid = IsAscendingReportBasic(report, report[1] > report[0]);

        return isValid;
    }

    public bool IsSafeReport(List<int> report)
    {
        var isValid = IsAscendingReport(report, true) || IsAscendingReport(report, false);

        return isValid;
    }

    public bool IsAscendingReport(List<int> report, bool ascending)
    {
        if (report.Count < 3)
            return true;

        bool usedSafety = false;
        for (int i = 0; i < report.Count - 2; i++)
        {
            if (ValidNumbers(report[i + 1], report[i], ascending))
                continue;
            if (usedSafety)
                return false;
            usedSafety = true;
            if (ValidNumbers(report[i + 2], report[i], ascending))
            {
                i++; // skip next number
                if (i + 2 == report.Count)
                    return true;
            }
            else if (i > 0 && !ValidNumbers(report[i + 1], report[i - 1], ascending))
            {
                return false;
            }
        }

        return !usedSafety
            || ValidNumbers(report[report.Count - 1], report[report.Count - 2], ascending);
    }

    public bool IsAscendingReportBasic(List<int> report, bool ascending)
    {
        int? prevNumber = null;
        foreach (var reportNum in report)
        {
            if (prevNumber.HasValue && !ValidNumbers(reportNum, prevNumber.Value, ascending))
                return false;
            prevNumber = reportNum;
        }
        return true;
    }

    public bool ValidNumbers(int current, int previous, bool ascending)
    {
        if (ascending)
            return previous + 3 >= current && current > previous;
        else
            return previous - 3 <= current && current < previous;
    }
}
