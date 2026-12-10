// Copyright (c) 2026 First Mate Labs LLC
// SPDX-License-Identifier: GPL-3.0-only. See LICENSE and NOTICE.md at the top of the repository.
using System.Security.Cryptography;
using System.Text;
using System.Text.Json;

namespace LabMate;

public static class FmGuideMaster
{
    public const int Most = 2_000_000;

    public static string Statement(int n, string guide) => "First Mate master guide\n" + n + "\n" + guide;

        public static (int N, string? Guide, string Why) Read(string text, string publicKey)
    {
        if (text.Length is < 20 or > Most)
        {
            return (0, null, "wrong size");
        }
        try
        {
            using var doc = JsonDocument.Parse(text);
            var r = doc.RootElement;
            var n = r.GetProperty("n").GetInt32();
            var guide = r.GetProperty("guide").GetString() ?? "";
            using var key = ECDsa.Create();
            key.ImportSubjectPublicKeyInfo(Convert.FromBase64String(publicKey), out _);
            if (n < 1 || !key.VerifyData(Encoding.UTF8.GetBytes(Statement(n, guide)), Convert.FromBase64String(r.GetProperty("sig").GetString() ?? ""), HashAlgorithmName.SHA256))
            {
                return (0, null, "wrong signature");
            }
            using var inside = JsonDocument.Parse(guide);
            return inside.RootElement.ValueKind == JsonValueKind.Object ? (n, guide, "") : (0, null, "not a guide");
        }
        catch (Exception e) when (e is JsonException or FormatException or CryptographicException or KeyNotFoundException or InvalidOperationException)
        {
            return (0, null, "not readable (" + e.GetType().Name + ")");
        }
    }

        public static string Mark(string text) => Convert.ToHexString(SHA256.HashData(Encoding.UTF8.GetBytes(text)))[..16].ToLowerInvariant();
}
