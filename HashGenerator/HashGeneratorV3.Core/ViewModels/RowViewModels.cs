using System.Globalization;
using HashGeneratorV3.Core.Models;
using HashGeneratorV3.Core.Utilities;

namespace HashGeneratorV3.Core.ViewModels;

/// <summary>Riga della tabella "Genera hash".</summary>
public sealed class HashRowViewModel
{
    public HashRowViewModel(FileHashResult item)
    {
        Item = item;
        SizeText = ByteSize.Format(item.Size);
        LastWriteText = item.LastWriteUtc.ToLocalTime().ToString("g", CultureInfo.CurrentCulture);
    }

    public FileHashResult Item { get; }
    public string RelativePath => Item.RelativePath;
    public string FullPath => Item.FullPath;
    public long Size => Item.Size;
    public string SizeText { get; }
    public string LastWriteText { get; }
    public string? Hash => Item.Hash;
    public bool HasError => !Item.IsSuccess;
    public string HashText => Item.Hash ?? ("Errore: " + Item.Error);
}

/// <summary>Riga della tabella "Confronta cartelle".</summary>
public sealed class ComparisonRowViewModel
{
    public ComparisonRowViewModel(ComparisonItem item)
    {
        Item = item;
        OldSizeText = item.OldSize is long o ? ByteSize.Format(o) : string.Empty;
        NewSizeText = item.NewSize is long n ? ByteSize.Format(n) : string.Empty;
        Note = item.Error
               ?? (item.Status == ComparisonStatus.Modified && item.OldSize != item.NewSize
                   ? "Dimensione diversa"
                   : string.Empty);
    }

    public ComparisonItem Item { get; }
    public ComparisonStatus Status => Item.Status;
    public string RelativePath => Item.RelativePath;
    public string OldSizeText { get; }
    public string NewSizeText { get; }
    public string OldHash => Item.OldHash ?? string.Empty;
    public string NewHash => Item.NewHash ?? string.Empty;
    public string OldHashShort => Shorten(Item.OldHash);
    public string NewHashShort => Shorten(Item.NewHash);
    public string Note { get; }

    public string StatusText => Item.Status switch
    {
        ComparisonStatus.Identical => "Identico",
        ComparisonStatus.Modified => "Modificato",
        ComparisonStatus.Added => "Aggiunto",
        ComparisonStatus.Removed => "Rimosso",
        _ => "Errore"
    };

    private static string Shorten(string? hash) =>
        string.IsNullOrEmpty(hash) ? string.Empty : hash.Length <= 16 ? hash : hash.Substring(0, 16) + "…";
}
