// Copyright (c) 2026 First Mate Labs LLC
// SPDX-License-Identifier: GPL-3.0-only. See LICENSE and NOTICE.md at the top of the repository.
using System.Net;
using System.Net.Http.Headers;
using System.Net.Sockets;

namespace LabMate;

public static partial class FastConnect
{
    static readonly TimeSpan Stagger = TimeSpan.FromMilliseconds(250);
    static readonly TimeSpan TryFor = TimeSpan.FromSeconds(8);

        public static HttpMessageHandler Handler()
    {
        HttpMessageHandler handler = Plain();
        Door(ref handler);
        return handler;
    }

        static partial void Door(ref HttpMessageHandler handler);

    public static SocketsHttpHandler Plain() => new()
    {
        ConnectCallback = Connect,
        ConnectTimeout = TimeSpan.FromSeconds(12),
        PooledConnectionLifetime = TimeSpan.FromMinutes(5),
        AutomaticDecompression = DecompressionMethods.All,
    };

        public static HttpClient Client(TimeSpan timeout) => new(Handler(), true) { Timeout = timeout };

        public static List<IPAddress> Order(IEnumerable<IPAddress> found)
    {
        var all = found.Where(a => a.AddressFamily is AddressFamily.InterNetwork or AddressFamily.InterNetworkV6).ToList();
        if (all.Count == 0)
        {
            return all;
        }
        var first = all[0].AddressFamily;
        var a = all.Where(x => x.AddressFamily == first).ToList();
        var b = all.Where(x => x.AddressFamily != first).ToList();
        var order = new List<IPAddress>();
        for (var i = 0; i < Math.Max(a.Count, b.Count); i++)
        {
            if (i < a.Count) order.Add(a[i]);
            if (i < b.Count) order.Add(b[i]);
        }
        return order;
    }

        public static async Task<Socket> Race(string host, int port, CancellationToken cancel,
        Func<string, CancellationToken, Task<IPAddress[]>>? resolve = null, Func<IPEndPoint, CancellationToken, Task<Socket>>? open = null)
    {
        resolve ??= (h, c) => Dns.GetHostAddressesAsync(h, c);
        open ??= OpenSocket;
        var order = IPAddress.TryParse(host, out var literal) ? [literal] : Order(await resolve(host, cancel).ConfigureAwait(false));
        if (order.Count == 0)
        {
            throw new SocketException((int)SocketError.HostNotFound);
        }
        using var stop = CancellationTokenSource.CreateLinkedTokenSource(cancel);
        var tries = order.Select((address, i) => Try(new IPEndPoint(address, port), Stagger * i, open, stop.Token)).ToList();
        var pending = new List<Task<Socket>>(tries);
        Exception? last = null;
        while (pending.Count > 0)
        {
            var done = await Task.WhenAny(pending).ConfigureAwait(false);
            pending.Remove(done);
            if (done.IsCompletedSuccessfully)
            {
                stop.Cancel();

                foreach (var other in pending)
                {
                    _ = other.ContinueWith(t => { if (t.IsCompletedSuccessfully) t.Result.Dispose(); else _ = t.Exception; }, TaskScheduler.Default);
                }
                return done.Result;
            }
            last = done.Exception?.GetBaseException() ?? last;
        }
        cancel.ThrowIfCancellationRequested();
        throw last ?? new SocketException((int)SocketError.TimedOut);
    }

    static async Task<Socket> Try(IPEndPoint to, TimeSpan after, Func<IPEndPoint, CancellationToken, Task<Socket>> open, CancellationToken cancel)
    {
        if (after > TimeSpan.Zero)
        {
            await Task.Delay(after, cancel).ConfigureAwait(false);
        }
        using var limit = CancellationTokenSource.CreateLinkedTokenSource(cancel);
        limit.CancelAfter(TryFor);
        return await open(to, limit.Token).ConfigureAwait(false);
    }

    static async Task<Socket> OpenSocket(IPEndPoint to, CancellationToken cancel)
    {
        var socket = new Socket(to.AddressFamily, SocketType.Stream, ProtocolType.Tcp) { NoDelay = true };
        try
        {
            await socket.ConnectAsync(to, cancel).ConfigureAwait(false);
            return socket;
        }
        catch
        {
            socket.Dispose();
            throw;
        }
    }

    static async ValueTask<Stream> Connect(SocketsHttpConnectionContext context, CancellationToken cancel)
    {
        var socket = await Race(context.DnsEndPoint.Host, context.DnsEndPoint.Port, cancel).ConfigureAwait(false);
        return new NetworkStream(socket, ownsSocket: true);
    }

        public sealed class Downloader : Velopack.Sources.HttpClientFileDownloader
    {
        protected override HttpClient CreateHttpClient(IDictionary<string, string>? headers, double timeout)
        {
            var client = new HttpClient(Handler(), true) { Timeout = TimeSpan.FromMinutes(timeout) };
            client.DefaultRequestHeaders.UserAgent.Add(UserAgent);
            foreach (var (k, v) in headers ?? new Dictionary<string, string>())
            {
                client.DefaultRequestHeaders.TryAddWithoutValidation(k, v);
            }
            return client;
        }
    }
}
