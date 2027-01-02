using PrintLog.SlicerSettings.OrcaSlicer;
using PrintLog.SlicerSettings.PrusaSlicer;
using System.Text.Json.Nodes;

namespace PrintLog.SlicerSettings.Tests;

[TestClass]
public sealed class FilamentUsageSlotsTests
{
    [TestMethod]
    [DataRow(false)]
    [DataRow(true)]
    public void WireRowsKeepZeroBasedSlotsWhenUnusedToolsAreSkipped(bool prusa)
    {
        GcodeParserBase parser = prusa ? new PrusaParser("") : new OrcaParser("");
        var dto = parser.ParseGcode("""
            ; filament used [mm] = 1200, 0, 2300, 0
            """);

        var rows = JsonNode.Parse(dto.ToJSON())!["settings"]!["filamentUsage"]!.AsArray();

        Assert.HasCount(2, rows);
        Assert.AreEqual(0, (int?)rows[0]!["slot"]);
        Assert.AreEqual(2, (int?)rows[1]!["slot"]);
        Assert.AreEqual(1.2, (double?)rows[0]!["estimatedLengthInM"]);
        Assert.AreEqual(2.3, (double?)rows[1]!["estimatedLengthInM"]);
    }
}
