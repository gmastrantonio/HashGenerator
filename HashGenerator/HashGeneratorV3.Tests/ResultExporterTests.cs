using System.Text.Json;
using HashGeneratorV3.Core.Export;
using HashGeneratorV3.Core.Hashing;
using HashGeneratorV3.Core.Models;
using HashGeneratorV3.Tests.Helpers;

namespace HashGeneratorV3.Tests;

public class ResultExporterTests
{
    private static readonly DateTime Stamp = new(2026, 11, 12, 10, 30, 0, DateTimeKind.Utc);

    private static FolderHashResult SampleHashes(params FileHashResult[] items) =>
        new("C:\\root", HashAlgorithmKind.Sha256, items, TimeSpan.FromSeconds(1));

    private static FileHashResult Ok(string path, string hash, long size = 10) =>
        new(path, "C:\\root\\" + path, size, Stamp, hash, null);

    private static string[] Lines(string text) =>
        text.Split('\n', StringSplitOptions.RemoveEmptyEntries).Select(l => l.TrimEnd('\r')).ToArray();

    [Theory]
    [InlineData("out.csv", ExportFormat.Csv)]
    [InlineData("OUT.CSV", ExportFormat.Csv)]
    [InlineData("out.json", ExportFormat.Json)]
    [InlineData("out.txt", ExportFormat.Text)]
    [InlineData("out", ExportFormat.Text)]
    public void FormatFromPath_UsesExtension(string path, ExportFormat expected) =>
        Assert.Equal(expected, ResultExporter.FormatFromPath(path));

    [Fact]
    public void Csv_Hashes_HasHeaderAndRows()
    {
        var result = SampleHashes(Ok("a.txt", "abc123", 5));
        var writer = new StringWriter();

        ResultExporter.WriteHashes(result, ExportFormat.Csv, writer);

        string[] lines = Lines(writer.ToString());
        Assert.Equal("RelativePath;SizeBytes;LastWriteUtc;Algorithm;Hash;Error", lines[0]);
        Assert.Equal("a.txt;5;2026-11-12T10:30:00Z;SHA-256;abc123;", lines[1]);
    }

    [Fact]
    public void Csv_EscapesDelimiterQuotesAndNewlines()
    {
        var result = SampleHashes(Ok("we;ird \"name\".txt", "h"));
        var writer = new StringWriter();

        ResultExporter.WriteHashes(result, ExportFormat.Csv, writer);

        Assert.Contains("\"we;ird \"\"name\"\".txt\"", writer.ToString());
    }

    [Fact]
    public void Csv_NeutralizesFormulaInjection()
    {
        var result = SampleHashes(Ok("=cmd|calc.txt", "h"));
        var writer = new StringWriter();

        ResultExporter.WriteHashes(result, ExportFormat.Csv, writer);

        Assert.Contains("'=cmd|calc.txt", writer.ToString());
    }

    [Fact]
    public void Csv_ErrorRows_CarryMessageAndNoHash()
    {
        var failed = new FileHashResult("x.bin", "C:\\root\\x.bin", 3, Stamp, null, "Accesso negato");
        var writer = new StringWriter();

        ResultExporter.WriteHashes(SampleHashes(failed), ExportFormat.Csv, writer);

        Assert.EndsWith(";SHA-256;;Accesso negato", Lines(writer.ToString())[1]);
    }

    [Fact]
    public void Text_Hashes_UsesChecksumFormatWithForwardSlashes_AndSkipsErrors()
    {
        var result = SampleHashes(
            Ok("sub\\a.txt", "aaa"),
            new FileHashResult("bad.bin", "C:\\root\\bad.bin", 1, Stamp, null, "err"));
        var writer = new StringWriter();

        ResultExporter.WriteHashes(result, ExportFormat.Text, writer);

        Assert.Equal(new[] { "aaa *sub/a.txt" }, Lines(writer.ToString()));
    }

    [Fact]
    public void Json_Hashes_IsValidAndContainsItems()
    {
        var result = SampleHashes(Ok("a.txt", "abc"));
        var writer = new StringWriter();

        ResultExporter.WriteHashes(result, ExportFormat.Json, writer);

        using JsonDocument doc = JsonDocument.Parse(writer.ToString());
        Assert.Equal("Sha256", doc.RootElement.GetProperty("algorithm").GetString());
        Assert.Equal("abc", doc.RootElement.GetProperty("items")[0].GetProperty("hash").GetString());
    }

    private static ComparisonResult SampleComparison() => new(
        "C:\\old", "C:\\new", HashAlgorithmKind.Sha256,
        new[]
        {
            new ComparisonItem("same.txt", ComparisonStatus.Identical, "h1", "h1", 1, 1, Stamp, Stamp, null),
            new ComparisonItem("mod.txt", ComparisonStatus.Modified, null, null, 1, 2, Stamp, Stamp, null),
            new ComparisonItem("new.txt", ComparisonStatus.Added, null, null, null, 4, null, Stamp, null),
            new ComparisonItem("old.txt", ComparisonStatus.Removed, null, null, 5, null, Stamp, null, null)
        },
        TimeSpan.FromSeconds(2), 2, 2);

    [Fact]
    public void Csv_Comparison_ContainsStatusNamesAndEmptyCellsForMissingSide()
    {
        var writer = new StringWriter();

        ResultExporter.WriteComparison(SampleComparison(), ExportFormat.Csv, writer);

        string[] lines = Lines(writer.ToString());
        Assert.StartsWith("Status;RelativePath;OldSizeBytes", lines[0]);
        Assert.Equal("Identical;same.txt;1;1;2026-11-12T10:30:00Z;2026-11-12T10:30:00Z;h1;h1;", lines[1]);
        Assert.Equal("Added;new.txt;;4;;2026-11-12T10:30:00Z;;;", lines[3]);
        Assert.Equal(5, lines.Length);
    }

    [Fact]
    public void Text_Comparison_UsesSymbolsAndSummaryHeader()
    {
        var writer = new StringWriter();

        ResultExporter.WriteComparison(SampleComparison(), ExportFormat.Text, writer);

        string text = writer.ToString();
        Assert.Contains("# Identici 1, modificati 1, aggiunti 1, rimossi 1, errori 0", text);
        Assert.Contains("= same.txt", text);
        Assert.Contains("M mod.txt", text);
        Assert.Contains("+ new.txt", text);
        Assert.Contains("- old.txt", text);
    }

    [Fact]
    public void Json_Comparison_UsesStringEnumsAndOmitsNulls()
    {
        var writer = new StringWriter();

        ResultExporter.WriteComparison(SampleComparison(), ExportFormat.Json, writer);

        using JsonDocument doc = JsonDocument.Parse(writer.ToString());
        JsonElement added = doc.RootElement.GetProperty("items")[2];
        Assert.Equal("Added", added.GetProperty("status").GetString());
        Assert.False(added.TryGetProperty("oldHash", out _));
    }

    [Fact]
    public void SaveHashes_Csv_WritesUtf8BomForExcel()
    {
        using var dir = new TempDirectory();
        string path = dir.Combine("out.csv");

        ResultExporter.SaveHashes(path, SampleHashes(Ok("a.txt", "abc")));

        byte[] bytes = File.ReadAllBytes(path);
        Assert.Equal(new byte[] { 0xEF, 0xBB, 0xBF }, bytes.Take(3).ToArray());
    }

    [Fact]
    public void SaveHashes_Json_WritesNoBom()
    {
        using var dir = new TempDirectory();
        string path = dir.Combine("out.json");

        ResultExporter.SaveHashes(path, SampleHashes(Ok("a.txt", "abc")));

        Assert.Equal((byte)'{', File.ReadAllBytes(path)[0]);
    }
}
