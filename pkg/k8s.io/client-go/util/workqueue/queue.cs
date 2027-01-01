/*
Copyright 2015 The Kubernetes Authors.

Licensed under the Apache License, Version 2.0 (the "License");
you may not use this file except in compliance with the License.
You may obtain a copy of the License at

    http://www.apache.org/licenses/LICENSE-2.0

Unless required by applicable law or agreed to in writing, software
distributed under the License is distributed on an "AS IS" BASIS,
WITHOUT WARRANTIES OR CONDITIONS OF ANY KIND, either express or implied.
See the License for the specific language governing permissions and
limitations under the License.
*/

global using Interface = go.k8s.io.client_go.util.workqueue_package.TypedInterface<object>;
global using QueueConfig = go.k8s.io.client_go.util.workqueue_package.TypedQueueConfig<object>;
global using Type = go.k8s.io.client_go.util.workqueue_package.Typed<object>;

namespace go.k8s.io.client_go.util;

using sync = sync_package;
using time = time_package;
using sets = go.k8s.io.apimachinery.pkg.util.sets_package;
using clock = go.k8s.io.utils.clock_package;
using go.k8s.io.apimachinery.pkg.util;
using go.k8s.io.utils;

partial class workqueue_package {

partial interface TypedInterface<T> {
    void Add(T item);
    nint Len();
    (T item, bool shutdown) Get();
    void Done(T item);
    void ShutDown();
    void ShutDownWithDrain();
    bool ShuttingDown();
}

partial interface Queue<T> {
    void Touch(T item);
    void Push(T item);
    nint Len();
    T /*item*/ Pop();
}

public static Queue<T> DefaultQueue<T>() {
    return new queueжQueue<T>(@new<queue<T>>());
}

partial struct queue<T> /*[]T*/;

internal static void Touch⁔<T>(/*this*/ ref queue<T> q, T item) { }

internal static void Push⁔<T>(/*this*/ ref queue<T> q, T item) {
    q = append(q, item.ΔCopy());
}

internal static nint Len⁔<T>(/*this*/ ref queue<T> q) {
    return len(q);
}

internal static T /*item*/ Pop⁔<T>(/*this*/ ref queue<T> q) {
    T item = default!;

    item = (q)[0].ΔCopy();

    assign(ref (q)[0], @new<T>().ValueSlot);
    q = (q)[1..];

    return item;
}

partial struct TypedQueueConfig<T> {
    public @string Name;
    public MetricsProvider MetricsProvider;
    public clock.WithTicker Clock;
    public Queue<T> Queue;
}

public static ж<Type> New() {
    return NewWithConfig(new QueueConfig(
        Name: ""
    ));
}

public static ж<Typed<T>> NewTyped<T>() {
    return NewTypedWithConfig(new TypedQueueConfig<T>(
        Name: ""
    ));
}

public static ж<Type> NewWithConfig(QueueConfig config) {
    return NewTypedWithConfig(config);
}

public static ж<Typed<T>> NewTypedWithConfig<T>(TypedQueueConfig<T> config) {
    return newQueueWithConfig(config, defaultUnfinishedWorkUpdatePeriod);
}

public static ж<Type> NewNamed(@string name) {
    return NewWithConfig(new QueueConfig(
        Name: name
    ));
}

internal static ж<Typed<T>> newQueueWithConfig<T>(TypedQueueConfig<T> config, time.Duration updatePeriod) {
    var metricsProvider = globalMetricsProvider;
    if (config.MetricsProvider != nil) {
        metricsProvider = config.MetricsProvider;
    }

    if (config.Clock == nil) {
        config.Clock = new clock_RealClockᴠWithTicker(new clock.RealClock());
    }

    if (config.Queue == nil) {
        config.Queue = DefaultQueue<T>();
    }

    return newQueue(
        config.Clock,
        config.Queue,
        newQueueMetrics<T>(metricsProvider, config.Name, config.Clock),
        updatePeriod);
}

internal static ж<Typed<T>> newQueue<T>(clock.WithTicker c, Queue<T> queue, queueMetrics<T> metrics, time.Duration updatePeriod) {
    var t = Ꮡ(new Typed<T>(
        clock: c,
        queue: queue,
        dirty: new sets.Set<T>(new map<T, sets.Empty>{}),
        processing: new sets.Set<T>(new map<T, sets.Empty>{}),
        cond: sync.NewCond(new sync.MutexжLocker(Ꮡ(new sync.Mutex()))),
        metrics: metrics,
        unfinishedWorkUpdatePeriod: updatePeriod,
        stopCh: new channel<EmptyStruct>(0)
    ));

    {
        var (_, ok) = metrics._<noMetrics<T>>(ᐧ); if (!ok) {
            t.Ꮡwg.Go(t.updateUnfinishedWorkLoop);
        }
    }

    return t;
}

internal static time.Duration defaultUnfinishedWorkUpdatePeriod => /* 500 * time.Millisecond */ 500000000;

partial struct Typed<t> {
    internal Queue<t> queue;
    internal sets.Set<t> dirty;
    internal sets.Set<t> processing;
    internal ж<sync.Cond> cond;
    internal bool shuttingDown;
    internal bool drain;
    internal queueMetrics<t> metrics;
    internal time.Duration unfinishedWorkUpdatePeriod;
    internal clock.WithTicker clock;
    internal sync.WaitGroup wg;
    internal channel<EmptyStruct> stopCh;
    internal sync.Once stopOnce;
}

internal static void Add⁔<T>(/*this*/ ж<Typed<T>> Ꮡq, T item) { GoFrame ᒐ = default; try {
    item = item.ΔCopy();
    ref var q = ref Ꮡq.DerefOrNull();

    q.cond.L.Lock();
    defer(Ꮡq.Value.cond.L.Unlock, ref ᒐ);
    if (q.shuttingDown) {
        return;
    }
    if (q.dirty.Has(item)) {
        if (!q.processing.Has(item)) {
            q.queue.Touch(item);
        }
        return;
    }

    q.metrics.add(item);

    q.dirty.Insert(item.ΔCopy());
    if (q.processing.Has(item)) {
        return;
    }

    q.queue.Push(item);
    q.cond.Signal();
} catch (Exception ᒐe) when (ᒐ.Is(ᒐe)) { ᒐ.Capture(); } finally { ᒐ.Run(); } }

internal static nint Len⁔<T>(/*this*/ ж<Typed<T>> Ꮡq) { GoFrame ᒐ = default; try {
    ref var q = ref Ꮡq.DerefOrNull();

    q.cond.L.Lock();
    defer(Ꮡq.Value.cond.L.Unlock, ref ᒐ);
    return q.queue.Len();
} catch (Exception ᒐe) when (ᒐ.Is(ᒐe)) { ᒐ.Capture(); return default; } finally { ᒐ.Run(); } }

internal static (T item, bool shutdown) Get⁔<T>(/*this*/ ж<Typed<T>> Ꮡq) { T item = builtin.GoZero<T>(); bool shutdown = default; GoFrame ᒐ = default; try {
    ref var q = ref Ꮡq.DerefOrNull();

    q.cond.L.Lock();
    defer(Ꮡq.Value.cond.L.Unlock, ref ᒐ);
    while (q.queue.Len() == 0 && !q.shuttingDown) {
        q.cond.Wait();
    }
    if (q.queue.Len() == 0) {
        (item, shutdown) = (@new<T>().ValueSlot, true); goto ᒐdone;
    }

    item = q.queue.Pop();

    q.metrics.get(item);

    q.processing.Insert(item.ΔCopy());
    q.dirty.Delete(item.ΔCopy());

    (item, shutdown) = (item, false);
} catch (Exception ᒐe) when (ᒐ.Is(ᒐe)) { ᒐ.Capture(); } finally { ᒐ.Run(); } ᒐdone: return (item, shutdown); }

internal static void Done⁔<T>(/*this*/ ж<Typed<T>> Ꮡq, T item) { GoFrame ᒐ = default; try {
    item = item.ΔCopy();
    ref var q = ref Ꮡq.DerefOrNull();

    q.cond.L.Lock();
    defer(Ꮡq.Value.cond.L.Unlock, ref ᒐ);

    q.metrics.done(item);

    q.processing.Delete(item.ΔCopy());
    if (q.dirty.Has(item)) {
        q.queue.Push(item);
        q.cond.Signal();
    } else if (q.processing.Len() == 0) {
        q.cond.Signal();
    }
} catch (Exception ᒐe) when (ᒐ.Is(ᒐe)) { ᒐ.Capture(); } finally { ᒐ.Run(); } }

internal static void ShutDown⁔<T>(/*this*/ ж<Typed<T>> Ꮡq) { GoFrame ᒐ = default; try {
    ref var q = ref Ꮡq.DerefOrNull();

    defer(Ꮡq.Ꮡwg.Wait, ref ᒐ);
    Ꮡq.ᏑstopOnce.Do([GoFunc("(*Typed[...]).ShutDown.func1")] () => { GoFrame ᒐ = default; try {
        defer(ᴛ1 => close(ᴛ1), Ꮡq.Value.stopCh, ref ᒐ);
    } catch (Exception ᒐe) when (ᒐ.Is(ᒐe)) { ᒐ.Capture(); } finally { ᒐ.Run(); } });

    q.cond.L.Lock();
    defer(Ꮡq.Value.cond.L.Unlock, ref ᒐ);

    q.drain = false;
    q.shuttingDown = true;
    q.cond.Broadcast();
} catch (Exception ᒐe) when (ᒐ.Is(ᒐe)) { ᒐ.Capture(); } finally { ᒐ.Run(); } }

internal static void ShutDownWithDrain⁔<T>(/*this*/ ж<Typed<T>> Ꮡq) { GoFrame ᒐ = default; try {
    ref var q = ref Ꮡq.DerefOrNull();

    defer(Ꮡq.Ꮡwg.Wait, ref ᒐ);
    Ꮡq.ᏑstopOnce.Do([GoFunc("(*Typed[...]).ShutDownWithDrain.func1")] () => { GoFrame ᒐ = default; try {
        defer(ᴛ1 => close(ᴛ1), Ꮡq.Value.stopCh, ref ᒐ);
    } catch (Exception ᒐe) when (ᒐ.Is(ᒐe)) { ᒐ.Capture(); } finally { ᒐ.Run(); } });
    q.cond.L.Lock();
    defer(Ꮡq.Value.cond.L.Unlock, ref ᒐ);

    q.drain = true;
    q.shuttingDown = true;
    q.cond.Broadcast();

    while (q.processing.Len() != 0 && q.drain) {
        q.cond.Wait();
    }
} catch (Exception ᒐe) when (ᒐ.Is(ᒐe)) { ᒐ.Capture(); } finally { ᒐ.Run(); } }

internal static bool ShuttingDown⁔<T>(/*this*/ ж<Typed<T>> Ꮡq) { GoFrame ᒐ = default; try {
    ref var q = ref Ꮡq.DerefOrNull();

    q.cond.L.Lock();
    defer(Ꮡq.Value.cond.L.Unlock, ref ᒐ);

    return q.shuttingDown;
} catch (Exception ᒐe) when (ᒐ.Is(ᒐe)) { ᒐ.Capture(); return default; } finally { ᒐ.Run(); } }

internal static void updateUnfinishedWork⁔<T>(/*this*/ ж<Typed<T>> Ꮡq) { GoFrame ᒐ = default; try {
    ref var q = ref Ꮡq.DerefOrNull();

    q.cond.L.Lock();
    defer(Ꮡq.Value.cond.L.Unlock, ref ᒐ);
    if (!q.shuttingDown) {
        q.metrics.updateUnfinishedWork();
    }
} catch (Exception ᒐe) when (ᒐ.Is(ᒐe)) { ᒐ.Capture(); } finally { ᒐ.Run(); } }

internal static void updateUnfinishedWorkLoop⁔<T>(/*this*/ ж<Typed<T>> Ꮡq) { GoFrame ᒐ = default; try {
    ref var q = ref Ꮡq.DerefOrNull();

    var t = q.clock.NewTicker(q.unfinishedWorkUpdatePeriod);
    defer(t.Stop, ref ᒐ);
    for (;;) {
        var selᴛ9 = t.C();
        var selᴛ10 = q.stopCh;
        switch (select(ᐸꟷ(selᴛ9, ꓸꓸꓸ), ᐸꟷ(selᴛ10, ꓸꓸꓸ))) {
        case 0 when selᴛ9.ꟷᐳ(out _): {
            Ꮡq.updateUnfinishedWork();
            break;
        }
        case 1 when selᴛ10.ꟷᐳ(out _): {
            return;
        }}
    }
} catch (Exception ᒐe) when (ᒐ.Is(ᒐe)) { ᒐ.Capture(); } finally { ᒐ.Run(); } }

} // end workqueue_package
