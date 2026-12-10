// Copyright (c) 2026 First Mate Labs LLC
// SPDX-License-Identifier: GPL-3.0-only. See LICENSE and NOTICE.md at the top of the repository.
using System.Runtime.InteropServices;
using Windows.Media.Audio;
using Windows.Media.Capture;
using Windows.Media.Render;
using WinRT;

namespace LabMate;

sealed class MicRecorder : IDisposable
{
    [ComImport, Guid("5B0D3235-4DBA-4D44-865E-8F1D0E4FD04D"), InterfaceType(ComInterfaceType.InterfaceIsIUnknown)]
    interface IMemoryBufferByteAccess
    {
        void GetBuffer(out IntPtr buffer, out uint capacity);
    }

    AudioGraph? graph;
    AudioDeviceInputNode? input;
    AudioFrameOutputNode? output;
    readonly List<float> raw = [];
    readonly object gate = new();
    int rate = 48000;

    readonly List<double> frameLevels = [];
    int framed;
    public double Floor { get; private set; } = double.MaxValue;
    public double Loudest { get; private set; }
        public double Current { get; private set; }
    public int VoiceMs { get; private set; }
    public DateTime LastVoice { get; private set; } = DateTime.MinValue;
    public string? Error { get; private set; }

    public async Task<bool> Start()
    {
        try
        {
            var made = await AudioGraph.CreateAsync(new AudioGraphSettings(AudioRenderCategory.Speech));
            if (made.Status != AudioGraphCreationStatus.Success)
            {
                Error = "audio engine: " + made.Status;
                return false;
            }
            graph = made.Graph;
            var inMade = await graph.CreateDeviceInputNodeAsync(MediaCategory.Speech);
            if (inMade.Status != AudioDeviceNodeCreationStatus.Success)
            {
                Error = "microphone: " + inMade.Status;
                return false;
            }
            input = inMade.DeviceInputNode;
            output = graph.CreateFrameOutputNode();
            input.AddOutgoingConnection(output);
            rate = (int)graph.EncodingProperties.SampleRate;
            graph.QuantumStarted += OnQuantum;
            graph.Start();
            return true;
        }
        catch (Exception e) when (e is COMException or InvalidOperationException or UnauthorizedAccessException or ArgumentException)
        {
            Error = e.Message;
            return false;
        }
    }

    void OnQuantum(AudioGraph sender, object args) => Pull();

        void Pull()
    {
        var o = output;
        var g = graph;
        if (o is null || g is null)
        {
            return;
        }
        try
        {
            using var frame = o.GetFrame();
            using var buffer = frame.LockBuffer(Windows.Media.AudioBufferAccessMode.Read);
            using var reference = buffer.CreateReference();
            reference.As<IMemoryBufferByteAccess>().GetBuffer(out var data, out var capacity);
            var channels = Math.Max(1, (int)g.EncodingProperties.ChannelCount);
            var count = (int)(capacity / 4);
            if (count == 0)
            {
                return;
            }
            var samples = new float[count];
            Marshal.Copy(data, samples, 0, count);
            lock (gate)
            {
                for (var i = 0; i + channels - 1 < count; i += channels)
                {
                    var sum = 0f;
                    for (var c = 0; c < channels; c++)
                    {
                        sum += samples[i + c];
                    }
                    raw.Add(sum / channels);
                }
            }
        }
        catch (Exception e) when (e is COMException or InvalidOperationException or ObjectDisposedException or NullReferenceException)
        {
        }
    }

        public void Update(DateTime now, int heardMs)
    {
        var per = Math.Max(1, rate / 50);
        lock (gate)
        {
            while (framed + per <= raw.Count)
            {
                double sum = 0;
                for (var i = framed; i < framed + per; i++)
                {
                    sum += raw[i] * raw[i];
                }
                framed += per;
                var level = Math.Sqrt(sum / per);
                Current = level;
                frameLevels.Add(level);
                Loudest = Math.Max(Loudest, level);

                if (frameLevels.Count > 15 && level > 0.0003)
                {
                    Floor = Floor == double.MaxValue || level < Floor ? level : Floor * 1.002;
                }
                if (frameLevels.Count > 15 && Floor != double.MaxValue && level > Math.Max(Floor * 3.5, 0.004))
                {
                    VoiceMs += 20;
                    LastVoice = now;
                }
            }
        }
    }

        public bool StopAndSave(string file, bool lift = false)
    {
        try
        {
            if (graph is not null)
            {
                graph.QuantumStarted -= OnQuantum;
                graph.Stop();
            }
        }
        catch (Exception e) when (e is COMException or InvalidOperationException)
        {
        }
        float[] mono;
        lock (gate)
        {
            mono = [.. raw];
        }
        Dispose();
        if (mono.Length < rate / 4)
        {
            return false;
        }

        var outCount = (int)((long)mono.Length * 16000 / rate);
        var pcm = new short[outCount];
        var gain = lift ? Math.Clamp(0.7 / Math.Max(mono.Max(Math.Abs), 0.001), 1, 12) : 1;
        for (var i = 0; i < outCount; i++)
        {
            var at = (double)i * rate / 16000;
            var j = (int)at;
            var f = at - j;
            var v = j + 1 < mono.Length ? (mono[j] * (1 - f)) + (mono[j + 1] * f) : mono[Math.Min(j, mono.Length - 1)];
            pcm[i] = (short)Math.Clamp(v * gain * 32767, short.MinValue, short.MaxValue);
        }
        using var w = new BinaryWriter(File.Create(file));
        var bytes = pcm.Length * 2;
        w.Write("RIFF"u8);
        w.Write(36 + bytes);
        w.Write("WAVEfmt "u8);
        w.Write(16);
        w.Write((short)1);
        w.Write((short)1);
        w.Write(16000);
        w.Write(32000);
        w.Write((short)2);
        w.Write((short)16);
        w.Write("data"u8);
        w.Write(bytes);
        foreach (var s in pcm)
        {
            w.Write(s);
        }
        return true;
    }

    public void Dispose()
    {
        try
        {
            input?.Dispose();
            output?.Dispose();
            graph?.Dispose();
        }
        catch (Exception e) when (e is COMException or InvalidOperationException)
        {
        }
        input = null;
        output = null;
        graph = null;
    }
}
