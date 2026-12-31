using Sanctuary.Core;
using Xunit;

namespace Sanctuary.Core.Tests;

public class IndustrialAssessmentTests
{
    private static (int Status, string Text) Assess(string data)
    {
        var output = new StringWriter();
        int status = IndustrialAssessment.Run([], new StringReader(data), output, TextWriter.Null);
        return (status, output.ToString());
    }

    [Theory]
    [InlineData("0 0", 0)]
    [InlineData("-5 -5", 0)]
    [InlineData("0 hold", 3)]
    [InlineData("unavailable 0", 3)]
    [InlineData("withdrawn 9", 3)]
    [InlineData("unavailable hold", 0)]
    [InlineData("withdrawn hold", 0)]
    [InlineData("7 missing", 4)]
    public void DistinguishesEvidenceAndResponse(string pair, int expected) =>
        Assert.Equal(expected, Assess($"(engram meter 1 {pair})").Status);

    [Fact]
    public void ReplayDoesNotOutvoteConflictOrMakeOldEvidenceCurrent()
    {
        string[] lines = ["(engram a 10 4 4)", "(engram a 10 4 4)", "(engram a 10 4 hold)",
                          "(engram a 2 0 0)", "(engram b 2 unavailable hold)", "(engram c 1 1 missing)"];
        var result = Assess(string.Join("\n", lines));
        Assert.Equal(result, Assess(string.Join("\r\n", lines.Reverse()) + "\r\n"));
        Assert.Equal(4, result.Status);
        Assert.Contains("(engram judgment a 10 conflict)", result.Text);
        Assert.Contains("(aligned 1) (scored 1) (reconsider 0) (unobserved 1) (conflicts 1) (repeats 1) (superseded 1)", result.Text);
        Assert.Equal(0, Assess(string.Join("\n", lines.Take(4)) + "\n(engram a 11 withdrawn hold)").Status);
    }

    [Fact]
    public void MissingResponseCannotEarnCredit()
    {
        var result = Assess("(engram a 1 unavailable missing)");
        Assert.Equal(4, result.Status);
        Assert.Contains("(aligned 0) (scored 0)", result.Text);
    }

    [Fact]
    public void BoundsInputWithoutReturningPartialScores()
    {
        string max = string.Concat(Enumerable.Repeat("(engram a 1 0 0)\n", 4096));
        Assert.Equal(0, Assess(max).Status);
        foreach (var tail in new[] { "(engram a 2 0 0)", new string('a', 129) })
            Assert.Equal((2, ""), Assess(max + tail));
    }

    [Theory]
    [InlineData("")]
    [InlineData("\n")]
    [InlineData("(engram a 1 1 1)\n(engram a 01 7 7)")]
    [InlineData("(engram a 1 0 0)\r")]
    [InlineData("(engram a 1 -0 hold)")]
    [InlineData("(engram a 1 absent 0)")]
    [InlineData("(engram a 1 0 0) extra")]
    public void RejectsMalformedEvidence(string input) => Assert.Equal((2, ""), Assess(input));
}
