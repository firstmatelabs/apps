// Copyright (c) 2026 First Mate Labs LLC
// SPDX-License-Identifier: GPL-3.0-only. See LICENSE and NOTICE.md at the top of the repository.
using System.Security.Cryptography;
using System.Text;
using Velopack;

namespace LabMate;

public static class FmUpdateTrust
{
    public const string Key = "MFkwEwYHKoZIzj0CAQYIKoZIzj0DAQcDQgAEwtvGfKyPfpDBz1rwfeOgsFMm7xOiJ7m5dGBDehKatbl76OARIerVmYZQGsHIhypMb9LZydCDBjFJXd07Doe5Bg==";

#if FIRSTMATE_BETA
    const string Package = "FirstMateBeta";
#else
    const string Package = "LabMate";
#endif

        public static string? Check(VelopackAsset a, string channel, string? signature)
    {
        if (string.IsNullOrWhiteSpace(signature))
        {
            return "no signature";
        }
        if (a.PackageId != Package || a.FileName != Path.GetFileName(a.FileName) || a.SHA256 is not { Length: 64 } || a.Size <= 0)
        {
            return "the release list is not whole";
        }
        try
        {
            using var key = ECDsa.Create();
            key.ImportSubjectPublicKeyInfo(Convert.FromBase64String(Key), out _);
            var text = FmUpdateStatement.Text(a.PackageId, channel, a.Version.ToString(), a.Type == VelopackAssetType.Delta, a.FileName, a.Size, a.SHA256);
            return key.VerifyData(Encoding.UTF8.GetBytes(text), Convert.FromBase64String(signature.Trim()), HashAlgorithmName.SHA256) ? null : "wrong signature";
        }
        catch (Exception e) when (e is FormatException or CryptographicException)
        {
            return "wrong signature (" + e.GetType().Name + ")";
        }
    }

    static string Note(string file) => file + ".fmok";

    public static void Passed(string file) => File.WriteAllText(Note(file), Hash(file));

    public static bool DidPass(string file)
    {
        try
        {
            return File.Exists(file) && File.Exists(Note(file)) && File.ReadAllText(Note(file)).Trim() == Hash(file);
        }
        catch (Exception e) when (e is IOException or UnauthorizedAccessException)
        {
            return false;
        }
    }

    static string Hash(string file)
    {
        using var s = File.OpenRead(file);
        return Convert.ToHexString(SHA256.HashData(s));
    }
}
