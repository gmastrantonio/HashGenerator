using System.Security.Cryptography;

namespace HashGeneratorV3.Core.Hashing;

/// <summary>Algoritmi di hash supportati.</summary>
public enum HashAlgorithmKind
{
    Md5,
    Sha1,
    Sha256,
    Sha384,
    Sha512
}

public static class HashAlgorithmKindExtensions
{
    public static HashAlgorithmName ToAlgorithmName(this HashAlgorithmKind kind) => kind switch
    {
        HashAlgorithmKind.Md5 => HashAlgorithmName.MD5,
        HashAlgorithmKind.Sha1 => HashAlgorithmName.SHA1,
        HashAlgorithmKind.Sha256 => HashAlgorithmName.SHA256,
        HashAlgorithmKind.Sha384 => HashAlgorithmName.SHA384,
        HashAlgorithmKind.Sha512 => HashAlgorithmName.SHA512,
        _ => throw new ArgumentOutOfRangeException(nameof(kind), kind, "Algoritmo non supportato.")
    };

    /// <summary>Nome leggibile (es. "SHA-256").</summary>
    public static string DisplayName(this HashAlgorithmKind kind) => kind switch
    {
        HashAlgorithmKind.Md5 => "MD5",
        HashAlgorithmKind.Sha1 => "SHA-1",
        HashAlgorithmKind.Sha256 => "SHA-256",
        HashAlgorithmKind.Sha384 => "SHA-384",
        HashAlgorithmKind.Sha512 => "SHA-512",
        _ => kind.ToString()
    };
}
