using System.IO.Compression;
using System.Text;
using System.Xml;
using System.Xml.Linq;
using HashGeneratorV3.Core.Hashing;
using HashGeneratorV3.Core.Models;

namespace HashGeneratorV3.Core.Export;

/// <summary>Riga del foglio "Processi Utente": percorso di esecuzione, nome file, SHA-256.</summary>
public sealed record CsaRow(string ExecutionPath, string FileName, string Sha256, bool PathMapped);

/// <summary>
/// Esporta i file aggiunti e modificati di un confronto nel documento CSA (xlsx),
/// scheda "Processi Utente", colonne C (Path di esecuzione), D (Nome file), E (Hash SHA256).
/// La riga 5 è riservata alla patch e non viene toccata: si scrive dalla riga 6 in giù.
/// </summary>
/// <remarks>
/// Il file xlsx viene modificato direttamente a livello di pacchetto (zip + XML): si riscrive
/// solo il foglio interessato, così controlli ActiveX, commenti, grafici e stili restano intatti.
/// </remarks>
public static class CsaExporter
{
    public const string SheetName = "Processi Utente";

    /// <summary>Prima riga dati (la 5 è della patch).</summary>
    public const int FirstDataRow = 6;

    private static readonly string[] Columns = { "C", "D", "E" };

    /// <summary>Cartella del confronto → percorso reale sulla macchina (confronto case-insensitive).</summary>
    private static readonly (string Folder, string Target)[] PathRules =
    {
        ("app_vassallo", @"C:\Vassallo"),
        ("app_temp", @"C:\temp")
    };

    private static readonly XNamespace Main = "http://schemas.openxmlformats.org/spreadsheetml/2006/main";
    private static readonly XNamespace OfficeRel = "http://schemas.openxmlformats.org/officeDocument/2006/relationships";
    private static readonly XNamespace PackageRel = "http://schemas.openxmlformats.org/package/2006/relationships";
    private static readonly XNamespace ContentTypes = "http://schemas.openxmlformats.org/package/2006/content-types";

    /// <summary>
    /// Converte il percorso relativo del confronto nel percorso di esecuzione:
    /// <c>data\app_Vassallo\X.exe</c> → <c>C:\Vassallo\X.exe</c>, <c>app_temp\a.cmd</c> → <c>C:\temp\a.cmd</c>.
    /// Le sottocartelle successive vengono mantenute. Restituisce null se nessuna regola si applica.
    /// </summary>
    public static string? MapExecutionPath(string relativePath)
    {
        string[] parts = relativePath.Split(new[] { '\\', '/' }, StringSplitOptions.RemoveEmptyEntries);
        for (int i = 0; i < parts.Length - 1; i++)
        {
            foreach ((string folder, string target) in PathRules)
            {
                if (string.Equals(parts[i], folder, StringComparison.OrdinalIgnoreCase))
                    return target + "\\" + string.Join('\\', parts, i + 1, parts.Length - i - 1);
            }
        }
        return null;
    }

    /// <summary>
    /// Righe da esportare: file aggiunti e modificati, nell'ordine del confronto.
    /// Se il confronto non ha già lo SHA-256 del file nuovo, lo calcola dalla cartella nuova.
    /// </summary>
    public static IReadOnlyList<CsaRow> BuildRows(ComparisonResult result, CancellationToken cancellationToken = default)
    {
        var rows = new List<CsaRow>();
        foreach (ComparisonItem item in result.Items)
        {
            if (item.Status is not (ComparisonStatus.Added or ComparisonStatus.Modified)) continue;
            cancellationToken.ThrowIfCancellationRequested();

            string hash = result.Algorithm == HashAlgorithmKind.Sha256 && item.NewHash is not null
                ? item.NewHash
                : FileHasher.ComputeHex(Path.Combine(result.NewFolder, item.RelativePath), HashAlgorithmKind.Sha256, cancellationToken);

            string? mapped = MapExecutionPath(item.RelativePath);
            rows.Add(new CsaRow(mapped ?? item.RelativePath, Path.GetFileName(item.RelativePath), hash, mapped is not null));
        }
        return rows;
    }

    /// <summary>
    /// Scrive le righe nel documento CSA, dalla riga 6. I valori già presenti in C:E dalla riga 6
    /// in giù vengono cancellati (la formattazione resta). Il file viene sostituito solo a scrittura riuscita.
    /// </summary>
    public static void WriteToWorkbook(string workbookPath, IReadOnlyList<CsaRow> rows)
    {
        string temp = Path.Combine(Path.GetTempPath(), "HashGeneratorV3_" + Guid.NewGuid().ToString("N") + ".xlsx");
        try
        {
            File.Copy(workbookPath, temp);
            using (ZipArchive zip = OpenPackage(temp, workbookPath))
                UpdatePackage(zip, rows);

            try
            {
                File.Copy(temp, workbookPath, overwrite: true);
            }
            catch (IOException ex)
            {
                throw new IOException(
                    $"Impossibile salvare il documento: probabilmente è aperto in Excel. Chiudilo e riprova.\n{workbookPath}", ex);
            }
        }
        finally
        {
            try { File.Delete(temp); } catch (IOException) { } catch (UnauthorizedAccessException) { }
        }
    }

    private static ZipArchive OpenPackage(string path, string originalPath)
    {
        try
        {
            return ZipFile.Open(path, ZipArchiveMode.Update);
        }
        catch (InvalidDataException ex)
        {
            throw new InvalidDataException($"Il file non è un documento Excel (.xlsx) valido:\n{originalPath}", ex);
        }
    }

    private static void UpdatePackage(ZipArchive zip, IReadOnlyList<CsaRow> rows)
    {
        string sheetPart = FindSheetPart(zip, SheetName);
        XDocument sheet = Load(zip, sheetPart);

        bool removedFormulas = FillSheet(sheet, rows);
        Save(zip, sheetPart, sheet);

        // Una formula cancellata lascerebbe calcChain incoerente (Excel segnalerebbe il file come danneggiato):
        // calcChain è facoltativo e Excel lo ricostruisce.
        if (removedFormulas)
            RemoveCalcChain(zip);
    }

    /// <summary>Applica le righe al foglio. Restituisce true se ha cancellato delle formule.</summary>
    private static bool FillSheet(XDocument sheet, IReadOnlyList<CsaRow> rows)
    {
        XElement sheetData = sheet.Root?.Element(Main + "sheetData")
            ?? throw new InvalidDataException($"Il foglio \"{SheetName}\" non ha dati.");

        // Lo stile delle celle di riga 6 fa da modello per tutte le righe scritte.
        XElement? templateRow = FindRow(sheetData, FirstDataRow);
        var styles = Columns.ToDictionary(
            c => c,
            c => templateRow is null ? null : FindCell(templateRow, c + FirstDataRow)?.Attribute("s")?.Value);

        bool removedFormulas = false;

        // Pulisce i valori precedenti (dalla riga 6), mantenendo la formattazione.
        foreach (XElement row in sheetData.Elements(Main + "row"))
        {
            if (RowNumber(row) < FirstDataRow) continue;
            foreach (string column in Columns)
            {
                XElement? cell = FindCell(row, column + RowNumber(row));
                if (cell is null) continue;
                removedFormulas |= cell.Element(Main + "f") is not null;
                ClearValue(cell);
            }
        }

        for (int i = 0; i < rows.Count; i++)
        {
            int rowNumber = FirstDataRow + i;
            XElement row = GetOrCreateRow(sheetData, rowNumber);
            string[] values = { rows[i].ExecutionPath, rows[i].FileName, rows[i].Sha256 };

            for (int c = 0; c < Columns.Length; c++)
            {
                XElement cell = GetOrCreateCell(row, Columns[c], rowNumber);
                ClearValue(cell);
                if (styles[Columns[c]] is { } style) cell.SetAttributeValue("s", style);
                cell.SetAttributeValue("t", "inlineStr");
                cell.Add(new XElement(Main + "is",
                    new XElement(Main + "t", new XAttribute(XNamespace.Xml + "space", "preserve"), values[c])));
            }
        }

        if (rows.Count > 0)
            ExtendDimension(sheet.Root!, FirstDataRow + rows.Count - 1);

        return removedFormulas;
    }

    private static void ClearValue(XElement cell)
    {
        cell.Elements().Where(e => e.Name == Main + "v" || e.Name == Main + "f" || e.Name == Main + "is").Remove();
        cell.Attribute("t")?.Remove();
    }

    private static XElement? FindRow(XElement sheetData, int number) =>
        sheetData.Elements(Main + "row").FirstOrDefault(r => RowNumber(r) == number);

    private static XElement? FindCell(XElement row, string reference) =>
        row.Elements(Main + "c").FirstOrDefault(c => string.Equals((string?)c.Attribute("r"), reference, StringComparison.OrdinalIgnoreCase));

    private static int RowNumber(XElement row) => int.TryParse((string?)row.Attribute("r"), out int n) ? n : 0;

    private static XElement GetOrCreateRow(XElement sheetData, int number)
    {
        XElement? existing = FindRow(sheetData, number);
        if (existing is not null) return existing;

        var row = new XElement(Main + "row", new XAttribute("r", number));
        XElement? next = sheetData.Elements(Main + "row").FirstOrDefault(r => RowNumber(r) > number);
        if (next is null) sheetData.Add(row);
        else next.AddBeforeSelf(row);
        return row;
    }

    private static XElement GetOrCreateCell(XElement row, string column, int rowNumber)
    {
        string reference = column + rowNumber;
        XElement? existing = FindCell(row, reference);
        if (existing is not null) return existing;

        // Le celle di una riga devono restare in ordine di colonna.
        var cell = new XElement(Main + "c", new XAttribute("r", reference));
        int index = ColumnIndex(column);
        XElement? next = row.Elements(Main + "c").FirstOrDefault(c => ColumnIndex((string?)c.Attribute("r")) > index);
        if (next is null) row.Add(cell);
        else next.AddBeforeSelf(cell);

        // "spans" è solo un suggerimento di ottimizzazione: se non copre più la riga va tolto.
        row.Attribute("spans")?.Remove();
        return cell;
    }

    private static int ColumnIndex(string? reference)
    {
        int index = 0;
        foreach (char ch in reference ?? string.Empty)
        {
            if (!char.IsLetter(ch)) break;
            index = index * 26 + (char.ToUpperInvariant(ch) - 'A' + 1);
        }
        return index;
    }

    private static void ExtendDimension(XElement worksheet, int lastRow)
    {
        XElement? dimension = worksheet.Element(Main + "dimension");
        string? reference = (string?)dimension?.Attribute("ref");
        if (dimension is null || reference is null) return;

        string[] parts = reference.Split(':');
        if (parts.Length != 2) return;

        string endColumn = new string(parts[1].TakeWhile(char.IsLetter).ToArray());
        if (int.TryParse(parts[1].AsSpan(endColumn.Length), out int endRow) && endRow < lastRow)
            dimension.SetAttributeValue("ref", $"{parts[0]}:{endColumn}{lastRow}");
    }

    private static string FindSheetPart(ZipArchive zip, string sheetName)
    {
        XDocument workbook = Load(zip, "xl/workbook.xml");
        XElement? sheet = workbook.Root?.Element(Main + "sheets")?.Elements(Main + "sheet")
            .FirstOrDefault(s => string.Equals((string?)s.Attribute("name"), sheetName, StringComparison.OrdinalIgnoreCase));
        string? relId = (string?)sheet?.Attribute(OfficeRel + "id");
        if (relId is null)
            throw new InvalidDataException($"Il documento non contiene la scheda \"{sheetName}\".");

        XDocument rels = Load(zip, "xl/_rels/workbook.xml.rels");
        string? target = rels.Root?.Elements(PackageRel + "Relationship")
            .Where(r => (string?)r.Attribute("Id") == relId)
            .Select(r => (string?)r.Attribute("Target"))
            .FirstOrDefault();
        if (target is null)
            throw new InvalidDataException($"Scheda \"{sheetName}\" non trovata nel pacchetto.");

        return target.StartsWith('/') ? target.TrimStart('/') : "xl/" + target;
    }

    private static void RemoveCalcChain(ZipArchive zip)
    {
        zip.GetEntry("xl/calcChain.xml")?.Delete();

        XDocument rels = Load(zip, "xl/_rels/workbook.xml.rels");
        rels.Root?.Elements(PackageRel + "Relationship")
            .Where(r => ((string?)r.Attribute("Type"))?.EndsWith("/calcChain", StringComparison.Ordinal) == true)
            .Remove();
        Save(zip, "xl/_rels/workbook.xml.rels", rels);

        XDocument types = Load(zip, "[Content_Types].xml");
        types.Root?.Elements(ContentTypes + "Override")
            .Where(o => string.Equals((string?)o.Attribute("PartName"), "/xl/calcChain.xml", StringComparison.OrdinalIgnoreCase))
            .Remove();
        Save(zip, "[Content_Types].xml", types);
    }

    private static XDocument Load(ZipArchive zip, string entryName)
    {
        ZipArchiveEntry entry = zip.GetEntry(entryName)
            ?? throw new InvalidDataException($"Parte mancante nel documento: {entryName}");
        using Stream stream = entry.Open();
        return XDocument.Load(stream, LoadOptions.PreserveWhitespace);
    }

    private static void Save(ZipArchive zip, string entryName, XDocument document)
    {
        zip.GetEntry(entryName)?.Delete();
        ZipArchiveEntry entry = zip.CreateEntry(entryName, CompressionLevel.Optimal);
        using Stream stream = entry.Open();
        using var writer = XmlWriter.Create(stream, new XmlWriterSettings
        {
            Encoding = new UTF8Encoding(false),
            Indent = false
        });
        document.Save(writer);
    }
}
