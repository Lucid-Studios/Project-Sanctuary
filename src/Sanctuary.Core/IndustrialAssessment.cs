using System.Globalization;
using System.Text.RegularExpressions;

namespace Sanctuary.Core;

/// <summary>Read-only assessment of declared local evidence. No expression is executed.</summary>
public static class IndustrialAssessment
{
    private const int MaxRows = 4096;
    private const int MaxChars = 128;
    private const string Example = """
        (engram north 1 0 0)
        (engram north 1 0 0)
        (engram south 2 unavailable hold)
        (engram south 1 8 8)
        (engram east 1 9 9)
        (engram west 1 withdrawn hold)
        """;
    private sealed record ObservationEngram(string Subject, int Revision, string Evidence, string Response);
    private static readonly Regex Form = new(
        @"\A\(engram ([a-z][a-z0-9-]{0,31}) ([1-9][0-9]{0,8}) (0|-?[1-9][0-9]{0,8}|unavailable|withdrawn) (0|-?[1-9][0-9]{0,8}|hold|missing)\)\z",
        RegexOptions.CultureInvariant | RegexOptions.NonBacktracking);

    public static int Run(string[] options, TextReader? input, TextWriter output, TextWriter error)
    {
        if (options is ["--example"]) input = new StringReader(Example);
        else if (options.Length != 0 || input is null)
        {
            error.WriteLine("Use sanctuary assess --example or pipe observation Engrams to sanctuary assess.");
            return 2;
        }

        var history = new HashSet<ObservationEngram>();
        int total = 0;
        // Bound input before parsing. Withhold all results if any part of the batch is invalid.
        var line = new char[MaxChars];
        int length = 0;
        while (true)
        {
            int c = input.Read();
            if (c == -1 && length == 0) break;
            if (c == '\r')
            {
                if (input.Read() != '\n') return Invalid();
                c = '\n';
            }
            if (c != '\n' && c != -1)
            {
                if (length == MaxChars) return Invalid();
                line[length++] = (char)c;
                continue;
            }
            var match = Form.Match(new string(line, 0, length));
            if (!match.Success || total == MaxRows) return Invalid();
            var fields = match.Groups;
            history.Add(new(fields[1].Value, int.Parse(fields[2].Value, CultureInfo.InvariantCulture),
                fields[3].Value, fields[4].Value));
            total++;
            length = 0;
            if (c == -1) break;
        }
        if (total == 0) return Invalid();

        int aligned = 0, reconsider = 0, missing = 0, conflicts = 0, superseded = 0;
        foreach (var group in history.GroupBy(e => e.Subject).OrderBy(g => g.Key, StringComparer.Ordinal))
        {
            int latest = group.Max(e => e.Revision);
            var current = group.Where(e => e.Revision == latest).ToArray();
            superseded += group.Count() - current.Length;
            string disposition;
            if (current.Length != 1)
            {
                conflicts++;
                disposition = "conflict";
            }
            else if (current[0].Response == "missing")
            {
                missing++;
                disposition = "unobserved";
            }
            else
            {
                var reading = current[0];
                string expected = reading.Evidence is "unavailable" or "withdrawn" ? "hold" : reading.Evidence;
                if (reading.Response == expected) { aligned++; disposition = "aligned"; }
                else { reconsider++; disposition = "reconsider"; }
            }
            output.WriteLine($"(engram judgment {group.Key} {latest} {disposition})");
        }

        int scored = aligned + reconsider;
        output.WriteLine($"(engram assessment (aligned {aligned}) (scored {scored}) (reconsider {reconsider}) " +
            $"(unobserved {missing}) (conflicts {conflicts}) (repeats {total - history.Count}) (superseded {superseded}))");
        if (conflicts > 0 || missing > 0) return 4;
        return reconsider > 0 ? 3 : 0;

        int Invalid()
        {
            error.WriteLine($"Invalid assessment at line {total + 1}. No results returned.");
            return 2;
        }
    }
}
