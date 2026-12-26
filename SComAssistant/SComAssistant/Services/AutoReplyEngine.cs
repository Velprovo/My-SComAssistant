using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading;
using System.Threading.Tasks;
using SComAssistant.Models;
using SComAssistant.Utils;

namespace SComAssistant.Services
{
    public sealed class AutoReplyEngine : IDisposable
    {
        private sealed class CompiledFrame
        {
            public int DelayMilliseconds { get; set; }
            public byte[] Data { get; set; }
        }

        private sealed class CompiledRule
        {
            public int TemplateIndex { get; set; }
            public string TemplateName { get; set; }
            public byte?[] TriggerMask { get; set; }
            public CompiledFrame[] Frames { get; set; }
            public List<byte> Window { get; set; }
            public long HitCount { get; set; }
        }

        private sealed class PendingSequence
        {
            public string TemplateName { get; set; }
            public CompiledFrame[] Frames { get; set; }
            public CancellationToken Token { get; set; }
        }

        private readonly object sync = new object();
        private readonly SemaphoreSlim sequenceGate = new SemaphoreSlim(1, 1);
        private readonly List<CompiledRule> activeRules = new List<CompiledRule>();
        private CancellationTokenSource runCts = new CancellationTokenSource();
        private Action<byte[]> writeAction;
        private bool disposed;

        public event Action<string, byte[]> FrameSent;
        public event Action<string> SendError;
        public event Action<int, long> RuleMatched;

        public bool IsRunning
        {
            get
            {
                lock (sync)
                    return activeRules.Count > 0;
            }
        }

        public void Start(IEnumerable<AutoReplyTemplateConfig> templates, Action<byte[]> writer, Encoding textEncoding = null)
        {
            if (writer == null)
                throw new ArgumentNullException("writer");

            var encoding = textEncoding ?? Encoding.UTF8;
            var compiled = new List<CompiledRule>();
            if (templates != null)
            {
                var idx = 0;
                foreach (var template in templates)
                {
                    var currentIndex = idx++;
                    if (template == null || !template.Enabled)
                        continue;

                    byte?[] triggerMask;
                    if (template.IsAscii)
                    {
                        if (string.IsNullOrEmpty(template.TriggerText))
                            throw new FormatException("模板“" + template.Name + "”尚未填写触发文本。");
                        var triggerBytes = encoding.GetBytes(template.TriggerText);
                        triggerMask = new byte?[triggerBytes.Length];
                        for (var b = 0; b < triggerBytes.Length; b++)
                            triggerMask[b] = triggerBytes[b];
                    }
                    else
                    {
                        triggerMask = HexCodec.ParseMask(template.TriggerText);
                        if (triggerMask.Length == 0)
                            throw new FormatException("模板“" + template.Name + "”尚未填写触发数据帧。");
                    }

                    if (template.Frames == null || template.Frames.Count == 0)
                        throw new FormatException("模板“" + template.Name + "”至少需要一条应答数据帧。");

                    var frames = new List<CompiledFrame>(template.Frames.Count);
                    foreach (var frame in template.Frames)
                    {
                        if (frame == null)
                            continue;
                        if (frame.DelayMilliseconds < 0)
                            throw new FormatException("模板“" + template.Name + "”存在小于 0 的等待时间。");

                        byte[] data;
                        if (template.IsAscii)
                        {
                            if (string.IsNullOrEmpty(frame.HexData))
                                throw new FormatException("模板“" + template.Name + "”存在空的应答文本。");
                            data = encoding.GetBytes(frame.HexData);
                        }
                        else
                        {
                            data = HexCodec.Parse(frame.HexData);
                            if (data.Length == 0)
                                throw new FormatException("模板“" + template.Name + "”存在空的应答数据帧。");
                        }

                        frames.Add(new CompiledFrame
                        {
                            DelayMilliseconds = frame.DelayMilliseconds,
                            Data = data
                        });
                    }

                    if (frames.Count == 0)
                        throw new FormatException("模板“" + template.Name + "”至少需要一条有效应答数据帧。");

                    compiled.Add(new CompiledRule
                    {
                        TemplateIndex = currentIndex,
                        TemplateName = string.IsNullOrWhiteSpace(template.Name) ? "未命名模板" : template.Name,
                        TriggerMask = triggerMask,
                        Frames = frames.ToArray(),
                        Window = new List<byte>(triggerMask.Length),
                        HitCount = 0
                    });
                }
            }

            if (compiled.Count == 0)
                throw new FormatException("请至少启用一个自动应答模板。");

            CancellationTokenSource previousCts;
            lock (sync)
            {
                previousCts = runCts;
                runCts = new CancellationTokenSource();
                writeAction = writer;
                activeRules.Clear();
                activeRules.AddRange(compiled);
            }

            CancelAndDispose(previousCts);
        }

        public void Stop()
        {
            CancellationTokenSource previousCts;
            lock (sync)
            {
                previousCts = runCts;
                runCts = new CancellationTokenSource();
                activeRules.Clear();
                writeAction = null;
            }

            CancelAndDispose(previousCts);
        }

        public void ResetWindows()
        {
            lock (sync)
            {
                foreach (var rule in activeRules)
                    rule.Window.Clear();
            }
        }

        public void ResetHitCounts()
        {
            lock (sync)
            {
                foreach (var rule in activeRules)
                    rule.HitCount = 0;
            }
        }

        public void CancelPending()
        {
            CancellationTokenSource previousCts;
            lock (sync)
            {
                previousCts = runCts;
                runCts = new CancellationTokenSource();
                foreach (var rule in activeRules)
                    rule.Window.Clear();
            }

            CancelAndDispose(previousCts);
        }

        public void Feed(byte[] received)
        {
            if (received == null || received.Length == 0)
                return;

            var sequences = new List<PendingSequence>();
            var matches = new List<KeyValuePair<int, long>>();

            lock (sync)
            {
                if (activeRules.Count == 0)
                    return;

                var token = runCts.Token;
                foreach (var rule in activeRules)
                {
                    var triggerLen = rule.TriggerMask.Length;
                    for (var i = 0; i < received.Length; i++)
                    {
                        rule.Window.Add(received[i]);
                        if (rule.Window.Count > triggerLen)
                            rule.Window.RemoveAt(0);

                        if (rule.Window.Count == triggerLen && IsMaskMatch(rule.Window, rule.TriggerMask))
                        {
                            rule.Window.Clear();
                            rule.HitCount++;
                            matches.Add(new KeyValuePair<int, long>(rule.TemplateIndex, rule.HitCount));
                            sequences.Add(new PendingSequence
                            {
                                TemplateName = rule.TemplateName,
                                Frames = rule.Frames.Select(f => new CompiledFrame
                                {
                                    DelayMilliseconds = f.DelayMilliseconds,
                                    Data = (byte[])f.Data.Clone()
                                }).ToArray(),
                                Token = token
                            });
                        }
                    }
                }
            }

            var matchHandler = RuleMatched;
            if (matchHandler != null)
            {
                for (var i = 0; i < matches.Count; i++)
                    matchHandler(matches[i].Key, matches[i].Value);
            }

            foreach (var sequence in sequences)
                QueueSequence(sequence);
        }

        private static bool IsMaskMatch(List<byte> window, byte?[] mask)
        {
            for (var i = 0; i < mask.Length; i++)
            {
                if (mask[i].HasValue && window[i] != mask[i].Value)
                    return false;
            }
            return true;
        }

        private void QueueSequence(PendingSequence sequence)
        {
            var token = sequence.Token;
            Task.Run(async delegate
            {
                var gateEntered = false;
                try
                {
                    await sequenceGate.WaitAsync(token).ConfigureAwait(false);
                    gateEntered = true;

                    foreach (var frame in sequence.Frames)
                    {
                        if (frame.DelayMilliseconds > 0)
                            await Task.Delay(frame.DelayMilliseconds, token).ConfigureAwait(false);

                        if (token.IsCancellationRequested)
                            return;

                        Action<byte[]> writer;
                        lock (sync)
                            writer = writeAction;

                        if (writer == null)
                            return;

                        writer(frame.Data);

                        var sentHandler = FrameSent;
                        if (sentHandler != null)
                            sentHandler(sequence.TemplateName, frame.Data);
                    }
                }
                catch (OperationCanceledException)
                {
                }
                catch (ObjectDisposedException)
                {
                }
                catch (Exception ex)
                {
                    var errorHandler = SendError;
                    if (errorHandler != null)
                        errorHandler("自动应答发送失败：" + ex.Message);
                }
                finally
                {
                    if (gateEntered)
                    {
                        try { sequenceGate.Release(); } catch (ObjectDisposedException) { }
                    }
                }
            });
        }

        private static void CancelAndDispose(CancellationTokenSource cts)
        {
            if (cts == null)
                return;

            try { cts.Cancel(); } catch { }
            try { cts.Dispose(); } catch { }
        }

        public void Dispose()
        {
            if (disposed)
                return;
            disposed = true;
            Stop();
            try
            {
                runCts.Dispose();
            }
            catch
            {
            }
            sequenceGate.Dispose();
        }
    }
}
