// Copyright (c) 2026 First Mate Labs LLC
// SPDX-License-Identifier: GPL-3.0-only. See LICENSE and NOTICE.md at the top of the repository.
using System.Net;

namespace LabMate;

sealed class FmAddress(HttpMessageHandler inner) : DelegatingHandler(inner)
{
    public const string Front = "firstmate.gg", Back = "labmate.gg";
    static readonly Lock gate = new();
    static Task<bool>? asked;
    static DateTime askedAt;
    static volatile bool front;
    public static Action<string>? Log;

        public static async Task<string> Open(string address) => new Uri(address).Host == Front && !await Ready() ? Swap(new Uri(address)).AbsoluteUri : address;

    static Uri Swap(Uri u) => new UriBuilder(u) { Host = Back }.Uri;

    static Task<bool> Ready()
    {
        lock (gate)
        {
            if (asked is null || (asked.IsCompleted && DateTime.UtcNow - askedAt > TimeSpan.FromMinutes(10)))
            {
                askedAt = DateTime.UtcNow;
                var first = asked is null;
                var now = Ask();
                asked = now;
                return first ? now : Task.FromResult(front);
            }
            return asked.IsCompleted ? Task.FromResult(front) : askedOnce ? Task.FromResult(front) : asked;
        }
    }

    static volatile bool askedOnce;

    static async Task<bool> Ask()
    {
        var ok = false;
        try
        {
            using var http = new HttpClient(FastConnect.Plain(), true) { Timeout = TimeSpan.FromSeconds(4) };
            ok = (await http.GetStringAsync($"https://{Front}/healthz").ConfigureAwait(false)).Replace(" ", "", StringComparison.Ordinal).Contains("\"worker\":true", StringComparison.Ordinal);
        }
        catch (Exception e) when (e is HttpRequestException or TaskCanceledException or InvalidOperationException)
        {
        }
        if (!askedOnce || ok != front)
        {
            Log?.Invoke("Server address: " + (ok ? Front : Back + " (" + Front + " doesn't answer as ours)"));
        }
        front = ok;
        askedOnce = true;
        return ok;
    }

    protected override async Task<HttpResponseMessage> SendAsync(HttpRequestMessage request, CancellationToken cancel)
    {
        if (request.RequestUri is not { Host: Front } to)
        {
            return await base.SendAsync(request, cancel).ConfigureAwait(false);
        }
        if (!await Ready().ConfigureAwait(false))
        {
            request.RequestUri = Swap(to);
            return await base.SendAsync(request, cancel).ConfigureAwait(false);
        }
        try
        {
            return await base.SendAsync(request, cancel).ConfigureAwait(false);
        }

        catch (HttpRequestException e) when (e.HttpRequestError is HttpRequestError.NameResolutionError or HttpRequestError.ConnectionError or HttpRequestError.SecureConnectionError)
        {
            front = false;
            Log?.Invoke($"Server address: {Front} can't be reached ({e.HttpRequestError}), {Back} for now");
            request.RequestUri = Swap(to);
            return await base.SendAsync(request, cancel).ConfigureAwait(false);
        }
    }
}

public static partial class FastConnect
{
    static partial void Door(ref HttpMessageHandler handler) => handler = new FmAddress(handler);
}
