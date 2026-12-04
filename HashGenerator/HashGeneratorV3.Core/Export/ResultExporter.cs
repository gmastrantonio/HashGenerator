using System.Globalization;
using System.Text;
using System.Text.Json;
using System.Text.Json.Serialization;
using HashGeneratorV3.Core.Hashing;
using HashGeneratorV3.Core.Models;

namespace HashGeneratorV3.Core.Export;

public enum ExportFormat
{
    /// <summary>CSV con separatore ';' (apribile direttamente in Excel italiano).</summary>
    Csv,
    /// <summary>JSON indentato.</summary>
    Json,
    /// <summary>Testo: per gli hash formato "hash *percorso" compatibile con sha256sum -c.</summary>
    Text
}

/// <summary>Esporta i risultati su un <see cref="TextWriter"/> o su file.</summary>
public static class ResultExporter
{
    private const char Delimiter = ';';

    private static readonly JsonSerializerOptions JsonOptions = new()
    {
        WriteIndented = true,
        PropertyNamingPolicy = JsonNamingPolicy.CamelCase,
        DefaultIgnoreCondition = JsonIgnoreCondition.WhenWritingNull,
        Converters = { new JsonStringEnumConverter() }
    };

    /// <summary>Deduce il formato dall'estensione (.csv, .json, altrimenti testo).</summary>
    public static ExportFormat FormatFromPath(string path) =>
        Path.GetExtension(path).ToLowerInvariant() switch
        {
            ".csv" => ExportFormat.Csv,
            ".json" => ExportFormat.Json,
            _ => ExportFormat.Text
        };

    public static void SaveHashes(string path, FolderHashResult result)
    {
        ExportFormat format = FormatFromPath(path);
        using var writer = new StreamWriter(path, false, new UTF8Encoding(format == ExportFormat.Csv));
        WriteHashes(result, format, writer);
    }

    public static void SaveComparison(string path, ComparisonResult result)
    {
        ExportFormat format = FormatFromPath(path);
        using var writer = new StreamWriter(path, false, new UTF8Encoding(format == ExportFormat.Csv));
        WriteComparison(result, format, writer);
    }

    public static void WriteHashes(FolderHashResult result, ExportFormat format, TextWriter writer)
    {
        switch (format)
        {
            case ExportFormat.Csv:
                writer.WriteLine(string.Join(Delimiter, "RelativePath", "SizeBytes", "LastWriteUtc", "Algorithm", "Hash", "Error"));
                foreach (FileHashResult item in result.Items)
                {
                    writer.WriteLine(string.Join(Delimiter,
                        Csv(item.RelativePath),
                        item.Size.ToString(CultureInfo.InvariantCulture),
                        Iso(item.LastWriteUtc),
                        result.Algorithm.DisplayName(),
                        Csv(item.Hash),
                        Csv(item.Error)));
                }
                break;

            case ExportFormat.Json:
                writer.Write(JsonSerializer.Serialize(result, JsonOptions));
                break;

            default:
                // Formato "hash *percorso", verificabile con: sha256sum -c file.txt (dalla cartella radice).
                // I file in errore non hanno hash e vengono omessi.
                foreach (FileHashResult item in result.Items)
                {
                    if (item.Hash is null) continue;
                    writer.WriteLine($"{item.Hash} *{item.RelativePath.Replace('\\', '/')}");
                }
                break;
        }
    }

    public static void WriteComparison(ComparisonResult result, ExportFormat format, TextWriter writer)
    {
        switch (format)
        {
            case ExportFormat.Csv:
                writer.WriteLine(string.Join(Delimiter,
                    "Status", "RelativePath", "OldSizeBytes", "NewSizeBytes",
                    "OldLastWriteUtc", "NewLastWriteUtc", "OldHash", "NewHash", "Note"));
                foreach (ComparisonItem item in result.Items)
                {
                    writer.WriteLine(string.Join(Delimiter,
                        item.Status.ToString(),
                        Csv(item.RelativePath),
                        item.OldSize?.ToString(CultureInfo.InvariantCulture) ?? "",
                        item.NewSize?.ToString(CultureInfo.InvariantCulture) ?? "",
                        Iso(item.OldLastWriteUtc),
                        Iso(item.NewLastWriteUtc),
                        Csv(item.OldHash),
                        Csv(item.NewHash),
                        Csv(item.Error)));
                }
                break;

            case ExportFormat.Json:
                writer.Write(JsonSerializer.Serialize(result, JsonOptions));
                break;

            default:
                writer.WriteLine($"# Confronto {result.Algorithm.DisplayName()} - {Iso(result.GeneratedAtUtc)}");
                writer.WriteLine($"# Vecchia: {result.OldFolder}");
                writer.WriteLine($"# Nuova:   {result.NewFolder}");
                writer.WriteLine($"# Identici {result.IdenticalCount}, modificati {result.ModifiedCount}, " +
                                 $"aggiunti {result.AddedCount}, rimossi {result.RemovedCount}, errori {result.ErrorCount}");
                writer.WriteLine("# Legenda: = identico, M modificato, + aggiunto, - rimosso, ! errore");
                foreach (ComparisonItem item in result.Items)
                {
                    string symbol = item.Status switch
                    {
                        ComparisonStatus.Identical => "=",
                        ComparisonStatus.Modified => "M",
                        ComparisonStatus.Added => "+",
                        ComparisonStatus.Removed => "-",
                        _ => "!"
                    };
                    writer.WriteLine(item.Error is null
                        ? $"{symbol} {item.RelativePath}"
                        : $"{symbol} {item.RelativePath}  ({item.Error})");
                }
                break;
        }
    }

    private static string Iso(DateTime? value) =>
        value?.ToString("yyyy-MM-dd'T'HH:mm:ss'Z'", CultureInfo.InvariantCulture) ?? "";

    /// <summary>
    /// Escaping CSV (RFC 4180) con protezione dalla "CSV injection": i valori che iniziano con
    /// = + - @ vengono preceduti da un apice, così Excel non li interpreta come formule.
    /// </summary>
    private static string Csv(string? value)
    {
        if (string.IsNullOrEmpty(value)) return "";

        if (value[0] is '=' or '+' or '-' or '@')
            value = "'" + value;

        bool mustQuote = value.IndexOfAny(new[] { Delimiter, '"', '\r', '\n' }) >= 0;
        return mustQuote ? "\"" + value.Replace("\"", "\"\"") + "\"" : value;
    }
}
