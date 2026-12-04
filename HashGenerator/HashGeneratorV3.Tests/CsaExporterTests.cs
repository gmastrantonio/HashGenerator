using System.IO.Compression;
using System.Text;
using System.Xml.Linq;
using HashGeneratorV3.Core.Export;
using HashGeneratorV3.Core.Hashing;
using HashGeneratorV3.Core.Models;
using HashGeneratorV3.Tests.Helpers;

namespace HashGeneratorV3.Tests;

public sealed class CsaExporterTests : IDisposable
{
    private static readonly XNamespace Main = "http://schemas.openxmlformats.org/spreadsheetml/2006/main";

    private readonly string _dir = Path.Combine(Path.GetTempPath(), "hg3-csa-" + Guid.NewGuid().ToString("N"));

    public CsaExporterTests() => Directory.CreateDirectory(_dir);

    public void Dispose()
    {
        try { Directory.Delete(_dir, true); } catch (IOException) { }
    }

    [Theory]
    [InlineData(@"data\app_Vassallo\AACS_AurigaAtmControlService.exe", @"C:\Vassallo\AACS_AurigaAtmControlService.exe")]
    [InlineData(@"app_vassallo\H21.exe", @"C:\Vassallo\H21.exe")]
    [InlineData(@"x\APP_VASSALLO\sub\dir\a.dll", @"C:\Vassallo\sub\dir\a.dll")]
    [InlineData(@"\app_temp\addPci.cmd", @"C:\temp\addPci.cmd")]
    [InlineData(@"data/app_temp/Config_APP.cmd", @"C:\temp\Config_APP.cmd")]
    public void MapExecutionPath_MapsKnownFolders(string relative, string expected) =>
        Assert.Equal(expected, CsaExporter.MapExecutionPath(relative));

    [Theory]
    [InlineData(@"data\other\a.exe")]
    [InlineData(@"data\app_vassallo")]
    [InlineData(@"my_app_vassallo\a.exe")]
    public void MapExecutionPath_ReturnsNullWhenNoRuleApplies(string relative) =>
        Assert.Null(CsaExporter.MapExecutionPath(relative));

    [Fact]
    public void BuildRows_TakesAddedAndModified_AndComputesMissingSha256()
    {
        string newFolder = Path.Combine(_dir, "new");
        Directory.CreateDirectory(Path.Combine(newFolder, "app_temp"));
        File.WriteAllText(Path.Combine(newFolder, "app_temp", "added.cmd"), "echo hi");
        string expectedHash = FileHasher.ComputeHex(Path.Combine(newFolder, "app_temp", "added.cmd"), HashAlgorithmKind.Sha256);

        var items = new[]
        {
            Item(@"app_vassallo\same.exe", ComparisonStatus.Identical, "aa"),
            Item(@"app_vassallo\changed.exe", ComparisonStatus.Modified, "bb"),
            Item(@"app_temp\added.cmd", ComparisonStatus.Added, null),
            Item(@"app_vassallo\gone.exe", ComparisonStatus.Removed, null),
            Item(@"other\x.exe", ComparisonStatus.Added, "cc")
        };
        var result = new ComparisonResult(Path.Combine(_dir, "old"), newFolder, HashAlgorithmKind.Sha256, items, TimeSpan.Zero, 0, 0);

        IReadOnlyList<CsaRow> rows = CsaExporter.BuildRows(result);

        Assert.Equal(3, rows.Count);
        Assert.Equal(new CsaRow(@"C:\Vassallo\changed.exe", "changed.exe", "bb", true), rows[0]);
        Assert.Equal(new CsaRow(@"C:\temp\added.cmd", "added.cmd", expectedHash, true), rows[1]);
        Assert.Equal(new CsaRow(@"other\x.exe", "x.exe", "cc", false), rows[2]);
    }

    [Fact]
    public void BuildRows_RecomputesSha256WhenCompareUsedAnotherAlgorithm()
    {
        string newFolder = Path.Combine(_dir, "new");
        Directory.CreateDirectory(Path.Combine(newFolder, "app_vassallo"));
        string file = Path.Combine(newFolder, "app_vassallo", "a.exe");
        File.WriteAllText(file, "content");

        var result = new ComparisonResult(_dir, newFolder, HashAlgorithmKind.Sha1,
            new[] { Item(@"app_vassallo\a.exe", ComparisonStatus.Modified, "sha1-value") }, TimeSpan.Zero, 0, 0);

        CsaRow row = Assert.Single(CsaExporter.BuildRows(result));
        Assert.Equal(FileHasher.ComputeHex(file, HashAlgorithmKind.Sha256), row.Sha256);
    }

    [Fact]
    public void WriteToWorkbook_WritesFromRow6_KeepsRow5AndStyles_ClearsOldValues()
    {
        string path = CreateWorkbook(withFormulaInOldRows: false);
        var rows = new[]
        {
            new CsaRow(@"C:\Vassallo\A.exe", "A.exe", "hash-a", true),
            new CsaRow(@"C:\temp\B.cmd", "B.cmd", "hash-b", true)
        };

        CsaExporter.WriteToWorkbook(path, rows);

        XElement sheetData = ReadSheet(path).Root!.Element(Main + "sheetData")!;
        Assert.Equal("PATCH.EXE", CellText(sheetData, "D5"));
        Assert.Equal(@"C:\Vassallo\A.exe", CellText(sheetData, "C6"));
        Assert.Equal("A.exe", CellText(sheetData, "D6"));
        Assert.Equal("hash-a", CellText(sheetData, "E6"));
        Assert.Equal(@"C:\temp\B.cmd", CellText(sheetData, "C7"));
        Assert.Equal("hash-b", CellText(sheetData, "E7"));

        // Riga 8 aveva un valore vecchio: il valore sparisce, lo stile resta.
        XElement oldCell = Cell(sheetData, "C8")!;
        Assert.Null(oldCell.Attribute("t"));
        Assert.Empty(oldCell.Elements());
        Assert.Equal("9", (string?)oldCell.Attribute("s"));

        // Le celle scritte prendono lo stile della riga 6; la colonna G non viene toccata.
        Assert.Equal("7", (string?)Cell(sheetData, "E7")!.Attribute("s"));
        Assert.Equal("legenda", CellText(sheetData, "G6"));

        // Le altre parti del pacchetto restano invariate.
        using var zip = ZipFile.OpenRead(path);
        Assert.Equal("keep-me", new StreamReader(zip.GetEntry("xl/other.bin")!.Open()).ReadToEnd());
        Assert.NotNull(zip.GetEntry("xl/calcChain.xml"));
    }

    [Fact]
    public void WriteToWorkbook_CreatesRowsBeyondTemplate_InOrder_AndExtendsDimension()
    {
        string path = CreateWorkbook(withFormulaInOldRows: false);
        CsaRow[] rows = Enumerable.Range(1, 6)
            .Select(i => new CsaRow($@"C:\Vassallo\f{i}.exe", $"f{i}.exe", $"h{i}", true))
            .ToArray();

        CsaExporter.WriteToWorkbook(path, rows);

        XDocument sheet = ReadSheet(path);
        XElement sheetData = sheet.Root!.Element(Main + "sheetData")!;
        Assert.Equal("h6", CellText(sheetData, "E11"));
        int[] numbers = sheetData.Elements(Main + "row").Select(r => (int)r.Attribute("r")!).ToArray();
        Assert.Equal(numbers.OrderBy(n => n), numbers);
        string[] cellsOfRow11 = sheetData.Elements(Main + "row").Single(r => (int)r.Attribute("r")! == 11)
            .Elements(Main + "c").Select(c => (string)c.Attribute("r")!).ToArray();
        Assert.Equal(new[] { "C11", "D11", "E11" }, cellsOfRow11);
        Assert.Equal("C1:G11", (string?)sheet.Root!.Element(Main + "dimension")!.Attribute("ref"));
    }

    [Fact]
    public void WriteToWorkbook_RemovesCalcChainWhenAFormulaIsCleared()
    {
        string path = CreateWorkbook(withFormulaInOldRows: true);

        CsaExporter.WriteToWorkbook(path, new[] { new CsaRow("p", "n", "h", true) });

        using var zip = ZipFile.OpenRead(path);
        Assert.Null(zip.GetEntry("xl/calcChain.xml"));
        string rels = new StreamReader(zip.GetEntry("xl/_rels/workbook.xml.rels")!.Open()).ReadToEnd();
        string types = new StreamReader(zip.GetEntry("[Content_Types].xml")!.Open()).ReadToEnd();
        Assert.DoesNotContain("calcChain", rels);
        Assert.DoesNotContain("calcChain", types);
    }

    [Fact]
    public void WriteToWorkbook_FailsWithoutTheSheet_AndLeavesTheFileUntouched()
    {
        string path = CreateWorkbook(withFormulaInOldRows: false, sheetName: "Altro");
        byte[] before = File.ReadAllBytes(path);

        var ex = Assert.Throws<InvalidDataException>(() =>
            CsaExporter.WriteToWorkbook(path, new[] { new CsaRow("p", "n", "h", true) }));

        Assert.Contains("Processi Utente", ex.Message);
        Assert.Equal(before, File.ReadAllBytes(path));
    }

    [Fact]
    public void WriteToWorkbook_ReportsAFileLockedByAnotherProgram()
    {
        string path = CreateWorkbook(withFormulaInOldRows: false);
        using var lockStream = new FileStream(path, FileMode.Open, FileAccess.Read, FileShare.Read);

        var ex = Assert.Throws<IOException>(() =>
            CsaExporter.WriteToWorkbook(path, new[] { new CsaRow("p", "n", "h", true) }));

        Assert.Contains("Excel", ex.Message);
    }

    private static ComparisonItem Item(string path, ComparisonStatus status, string? newHash) =>
        new(path, status, null, newHash, null, null, null, null, null);

    private string CreateWorkbook(bool withFormulaInOldRows, string sheetName = CsaExporter.SheetName) =>
        CsaTestWorkbook.Create(_dir, withFormulaInOldRows, sheetName);

    internal static XDocument ReadSheet(string path)
    {
        using var zip = ZipFile.OpenRead(path);
        using Stream stream = zip.GetEntry("xl/worksheets/sheet2.xml")!.Open();
        return XDocument.Load(stream);
    }

    private static XElement? Cell(XElement sheetData, string reference) =>
        sheetData.Descendants(Main + "c").FirstOrDefault(c => (string?)c.Attribute("r") == reference);

    internal static string? CellText(XElement sheetData, string reference) =>
        Cell(sheetData, reference)?.Element(Main + "is")?.Element(Main + "t")?.Value;
}

/// <summary>Documento xlsx minimo con la struttura del CSA (scheda "Processi Utente", riga 5 della patch).</summary>
internal static class CsaTestWorkbook
{
    public static string Create(string dir, bool withFormulaInOldRows = false, string sheetName = CsaExporter.SheetName)
    {
        string path = Path.Combine(dir, Guid.NewGuid().ToString("N") + ".xlsx");
        string oldValue = withFormulaInOldRows
            ? "<c r=\"C8\" s=\"9\"><f>1+1</f><v>2</v></c>"
            : "<c r=\"C8\" s=\"9\" t=\"s\"><v>0</v></c>";

        var parts = new Dictionary<string, string>
        {
            ["[Content_Types].xml"] =
                "<?xml version=\"1.0\" encoding=\"UTF-8\" standalone=\"yes\"?>" +
                "<Types xmlns=\"http://schemas.openxmlformats.org/package/2006/content-types\">" +
                "<Default Extension=\"rels\" ContentType=\"application/vnd.openxmlformats-package.relationships+xml\"/>" +
                "<Default Extension=\"xml\" ContentType=\"application/xml\"/>" +
                "<Override PartName=\"/xl/workbook.xml\" ContentType=\"application/vnd.openxmlformats-officedocument.spreadsheetml.sheet.main+xml\"/>" +
                "<Override PartName=\"/xl/worksheets/sheet1.xml\" ContentType=\"application/vnd.openxmlformats-officedocument.spreadsheetml.worksheet+xml\"/>" +
                "<Override PartName=\"/xl/worksheets/sheet2.xml\" ContentType=\"application/vnd.openxmlformats-officedocument.spreadsheetml.worksheet+xml\"/>" +
                "<Override PartName=\"/xl/calcChain.xml\" ContentType=\"application/vnd.openxmlformats-officedocument.spreadsheetml.calcChain+xml\"/>" +
                "</Types>",
            ["xl/workbook.xml"] =
                "<?xml version=\"1.0\" encoding=\"UTF-8\" standalone=\"yes\"?>" +
                "<workbook xmlns=\"http://schemas.openxmlformats.org/spreadsheetml/2006/main\" xmlns:r=\"http://schemas.openxmlformats.org/officeDocument/2006/relationships\">" +
                $"<sheets><sheet name=\"Cover\" sheetId=\"1\" r:id=\"rId1\"/><sheet name=\"{sheetName}\" sheetId=\"2\" r:id=\"rId2\"/></sheets></workbook>",
            ["xl/_rels/workbook.xml.rels"] =
                "<?xml version=\"1.0\" encoding=\"UTF-8\" standalone=\"yes\"?>" +
                "<Relationships xmlns=\"http://schemas.openxmlformats.org/package/2006/relationships\">" +
                "<Relationship Id=\"rId1\" Type=\"http://schemas.openxmlformats.org/officeDocument/2006/relationships/worksheet\" Target=\"worksheets/sheet1.xml\"/>" +
                "<Relationship Id=\"rId2\" Type=\"http://schemas.openxmlformats.org/officeDocument/2006/relationships/worksheet\" Target=\"worksheets/sheet2.xml\"/>" +
                "<Relationship Id=\"rId3\" Type=\"http://schemas.openxmlformats.org/officeDocument/2006/relationships/calcChain\" Target=\"calcChain.xml\"/>" +
                "</Relationships>",
            ["xl/worksheets/sheet1.xml"] =
                "<worksheet xmlns=\"http://schemas.openxmlformats.org/spreadsheetml/2006/main\"><sheetData/></worksheet>",
            ["xl/worksheets/sheet2.xml"] =
                "<?xml version=\"1.0\" encoding=\"UTF-8\" standalone=\"yes\"?>" +
                "<worksheet xmlns=\"http://schemas.openxmlformats.org/spreadsheetml/2006/main\"><dimension ref=\"C1:G9\"/><sheetData>" +
                "<row r=\"4\"><c r=\"C4\" t=\"inlineStr\"><is><t>Path</t></is></c></row>" +
                "<row r=\"5\"><c r=\"C5\" s=\"5\"/><c r=\"D5\" s=\"5\" t=\"inlineStr\"><is><t>PATCH.EXE</t></is></c></row>" +
                "<row r=\"6\" spans=\"3:7\"><c r=\"C6\" s=\"6\"/><c r=\"D6\" s=\"6\"/><c r=\"E6\" s=\"7\"/><c r=\"G6\" t=\"inlineStr\"><is><t>legenda</t></is></c></row>" +
                $"<row r=\"8\">{oldValue}<c r=\"D8\" s=\"9\"/></row>" +
                "<row r=\"9\"><c r=\"C9\" s=\"9\"/></row>" +
                "</sheetData></worksheet>",
            ["xl/calcChain.xml"] =
                "<calcChain xmlns=\"http://schemas.openxmlformats.org/spreadsheetml/2006/main\"><c r=\"C8\" i=\"2\"/></calcChain>",
            ["xl/other.bin"] = "keep-me"
        };

        using (var zip = ZipFile.Open(path, ZipArchiveMode.Create))
        {
            foreach ((string name, string content) in parts)
            {
                using var writer = new StreamWriter(zip.CreateEntry(name).Open(), new UTF8Encoding(false));
                writer.Write(content);
            }
        }
        return path;
    }
}
