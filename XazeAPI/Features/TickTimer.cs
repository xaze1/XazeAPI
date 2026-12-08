// // Copyright (c) 2025 xaze_
// //
// // This source code is licensed under the MIT license found in the
// // LICENSE file in the root directory of this source tree.
// //
// // I <3 🦈s :3c

using System;
using System.Threading;
using System.Threading.Tasks;
using LabApi.Events;

namespace XazeAPI.Features;

public sealed class TickTimer()
{
    public event LabEventHandler Tick;

    public TimeSpan Interval
    {
        get;
        set
        {
            if (value <= TimeSpan.Zero)
                throw new ArgumentOutOfRangeException(nameof(value));
            field = value;
        }
    } = TimeSpan.FromSeconds(1);

    public bool IsEnabled
    {
        get
        {
            lock (_lock)
                return _cts != null;
        }
    }
    
    private CancellationTokenSource _cts;
    private readonly object _lock = new();
    
    public void Start()
    {
        lock (_lock)
        {
            if (_cts != null)
                return;
            
            _cts = new CancellationTokenSource();
            _ = RunTimerAsync(_cts);
        }
    }

    public void Stop()
    {
        CancellationTokenSource? cts;
        lock (_lock)
        {
            cts = _cts;
            _cts = null;
        }
        cts?.Cancel();
    }

    private async Task RunTimerAsync(CancellationTokenSource cts)
    {
        try
        {
            while (!cts.IsCancellationRequested)
            {
                await Task.Delay(Interval, cts.Token);

                cts.Token.ThrowIfCancellationRequested();

                Tick?.InvokeEvent();
            }
        }
        catch (OperationCanceledException)
            when (cts.IsCancellationRequested)
        {
            // Expected
        }
        finally
        {
            lock (_lock)
            {
                if (ReferenceEquals(_cts, cts))
                    _cts = null;
            }
            cts.Dispose();
        }
    }
    
    public TickTimer(TimeSpan interval) : this()
        => Interval = interval;
}