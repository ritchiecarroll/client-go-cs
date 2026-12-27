/*
Copyright 2016 The Kubernetes Authors.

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

global using DelayingInterface = go.k8s.io.client_go.util.workqueue_package.TypedDelayingInterface<object>;
global using DelayingQueueConfig = go.k8s.io.client_go.util.workqueue_package.TypedDelayingQueueConfig<object>;

namespace go.k8s.io.client_go.util;

using heap = container.heap_package;
using sync = sync_package;
using time = time_package;
using utilruntime = go.k8s.io.apimachinery.pkg.util.runtime_package;
using klog = go.k8s.io.klog.v2.klog_package;
using clock = go.k8s.io.utils.clock_package;
using container;
using context = context_package;
using go.k8s.io.klog.v2;
using go.k8s.io.utils;
using logr = github.com.go_logr.logr_package;

partial class workqueue_package {

partial interface TypedDelayingInterface<T> :
    TypedInterface<T>
{
    void AddAfter(T item, time.Duration duration);
}

partial struct TypedDelayingQueueConfig<T> {
    public ж<logr.Logger> Logger;
    public @string Name;
    public MetricsProvider MetricsProvider;
    public clock.WithTicker Clock;
    public TypedInterface<T> Queue;
}

public static DelayingInterface NewDelayingQueue() {
    return NewDelayingQueueWithConfig(new DelayingQueueConfig());
}

public static TypedDelayingInterface<T> NewTypedDelayingQueue<T>() {
    return NewTypedDelayingQueueWithConfig<T>(new TypedDelayingQueueConfig<T>());
}

public static DelayingInterface NewDelayingQueueWithConfig(DelayingQueueConfig config) {
    return NewTypedDelayingQueueWithConfig<any>(config);
}

public static TypedDelayingInterface<T> TypedNewDelayingQueue<T>() {
    return NewTypedDelayingQueue<T>();
}

public static TypedDelayingInterface<T> NewTypedDelayingQueueWithConfig<T>(TypedDelayingQueueConfig<T> config) {
    var logger = klog.Background();
    if (config.Logger != nil) {
        logger = config.Logger.Value;
    }
    if (config.Clock == nil) {
        config.Clock = new clock_RealClockᴠWithTicker(new clock.RealClock());
    }

    if (config.Queue == nil) {
        config.Queue = new TypedжTypedInterface<T>(NewTypedWithConfig<T>(new TypedQueueConfig<T>(
            Name: config.Name,
            MetricsProvider: config.MetricsProvider,
            Clock: config.Clock
        )));
    }

    return new delayingTypeжTypedDelayingInterface<T>(newDelayingQueue(logger, config.Clock, config.Queue, config.Name, config.MetricsProvider));
}

public static DelayingInterface NewDelayingQueueWithCustomQueue(Interface q, @string name) {
    return NewDelayingQueueWithConfig(new DelayingQueueConfig(
        Name: name,
        Queue: q
    ));
}

public static DelayingInterface NewNamedDelayingQueue(@string name) {
    return NewDelayingQueueWithConfig(new DelayingQueueConfig(Name: name));
}

public static DelayingInterface NewDelayingQueueWithCustomClock(clock.WithTicker clockΔ1, @string name) {
    return NewDelayingQueueWithConfig(new DelayingQueueConfig(
        Name: name,
        Clock: clockΔ1
    ));
}

internal static partial ж<delayingType<T>> newDelayingQueue<T>(logr.Logger logger, clock.WithTicker clockΔ1, TypedInterface<T> q, @string name, MetricsProvider provider) {
    var ret = Ꮡ(new delayingType<T>(
        TypedInterface: q,
        clock: clockΔ1,
        heartbeat: clockΔ1.NewTicker(maxWait),
        stopCh: new channel<EmptyStruct>(0),
        waitingForAddCh: new channel<ж<waitFor<T>>>(1000),
        metrics: newRetryMetrics(name, provider)
    ));

    var retʗ1 = ret;
    goǃ(retʗ1.waitingLoop, logger);
    return ret;
}

partial struct delayingType<T> {
    /*embed*/ public TypedInterface<T> TypedInterface;
    internal clock.Clock clock;
    internal channel<EmptyStruct> stopCh;
    internal sync.Once stopOnce;
    internal clock.Ticker heartbeat;
    internal channel<ж<waitFor<T>>> waitingForAddCh;
    internal retryMetrics metrics;
}

// Go method set entry for the promoted 'TypedInterface.Add()' - provided ONLY by the embedded
// interface field in *delayingType's method set; see the pointer-only satisfaction record.
internal static void Add⁔<T>(/*this*/ delayingType<T> recvᴛ, T item) => recvᴛ.TypedInterface.Add(item);

// Go method set entry for the promoted 'TypedInterface.Done()' - provided ONLY by the embedded
// interface field in *delayingType's method set; see the pointer-only satisfaction record.
internal static void Done⁔<T>(/*this*/ delayingType<T> recvᴛ, T item) => recvᴛ.TypedInterface.Done(item);

// Go method set entry for the promoted 'TypedInterface.Get()' - provided ONLY by the embedded
// interface field in *delayingType's method set; see the pointer-only satisfaction record.
internal static (T, bool) Get⁔<T>(/*this*/ delayingType<T> recvᴛ) => recvᴛ.TypedInterface.Get();

// Go method set entry for the promoted 'TypedInterface.Len()' - provided ONLY by the embedded
// interface field in *delayingType's method set; see the pointer-only satisfaction record.
internal static nint Len⁔<T>(/*this*/ delayingType<T> recvᴛ) => recvᴛ.TypedInterface.Len();

// Go method set entry for the promoted 'TypedInterface.ShutDownWithDrain()' - provided ONLY by the embedded
// interface field in *delayingType's method set; see the pointer-only satisfaction record.
internal static void ShutDownWithDrain⁔<T>(/*this*/ delayingType<T> recvᴛ) => recvᴛ.TypedInterface.ShutDownWithDrain();

// Go method set entry for the promoted 'TypedInterface.ShuttingDown()' - provided ONLY by the embedded
// interface field in *delayingType's method set; see the pointer-only satisfaction record.
internal static bool ShuttingDown⁔<T>(/*this*/ delayingType<T> recvᴛ) => recvᴛ.TypedInterface.ShuttingDown();

partial struct waitFor<T> {
    internal T data;
    internal time.Time readyAt;
    internal nint index;
}

partial struct waitForPriorityQueue<T> /*[]ж<waitFor<T>>*/;

internal static nint Len⁔<T>(/*this*/ waitForPriorityQueue<T> pq) {
    return len(pq);
}
internal static bool Less⁔<T>(/*this*/ waitForPriorityQueue<T> pq, nint i, nint j) {
    return pq[i].readyAt.Before(pq[j].readyAt);
}
internal static void Swap⁔<T>(/*this*/ waitForPriorityQueue<T> pq, nint i, nint j) {
    (pq[i], pq[j]) = (pq[j], pq[i]);
    pq[i].index = i;
    pq[j].index = j;
}

internal static void Push⁔<T>(/*this*/ ref waitForPriorityQueue<T> pq, any x) {
    nint n = len(pq);
    var item = x._<ж<waitFor<T>>>();
    item.index = n;
    pq = append(pq, item);
}

internal static any Pop⁔<T>(/*this*/ ref waitForPriorityQueue<T> pq) {
    nint n = len(pq);
    var item = (pq)[n - 1];
    item.index = -1;
    pq = (pq).slice(0, (n - 1));
    return item.OrTypedNil();
}

internal static any Peek⁔<T>(/*this*/ waitForPriorityQueue<T> pq) {
    return pq[0].OrTypedNil();
}

internal static void ShutDown⁔<T>(/*this*/ ж<delayingType<T>> Ꮡq) {
    Ꮡq.ᏑstopOnce.Do([GoFunc("(*delayingType[...]).ShutDown.func1")] () => {
        Ꮡq.Value.TypedInterface.ShutDown();
        close(Ꮡq.Value.stopCh);
        Ꮡq.Value.heartbeat.Stop();
    });
}

internal static void AddAfter⁔<T>(/*this*/ ref delayingType<T> q, T item, time.Duration duration) {
    item = item.ΔCopy();

    if (q.TypedInterface.ShuttingDown()) {
        return;
    }

    q.metrics.retry();

    if (duration <= 0) {
        q.TypedInterface.Add(item);
        return;
    }

    var selᴛ1 = q.stopCh;
    var evalᴛ1 = q.clock.Now();
    var evalᴛ2 = evalᴛ1.Add(duration);
    var selᴛ2 = q.waitingForAddCh.ᐸꟷ(Ꮡ(new waitFor<T>(data: item.ΔCopy(), readyAt: evalᴛ2)), ꓸꓸꓸ);
    switch (select(ᐸꟷ(selᴛ1, ꓸꓸꓸ), selᴛ2)) {
    case 0 when selᴛ1.ꟷᐳ(out _): {
        break;
    }
    case 1: {
        break;
    }}
}

internal static time.Duration maxWait => /* 10 * time.Second */ 10000000000;

internal static void waitingLoop⁔<T>(/*this*/ ж<delayingType<T>> Ꮡq, logr.Logger logger) { GoFrame ᒐ = default; try {
    ref var q = ref Ꮡq.DerefOrNull();

    defer(ᴛ1 => utilruntime.HandleCrashWithLogger(ᴛ1), logger, ref ᒐ);

    var never = new /*<-*/channel<time.Time>(0, GoChanDir.Recv);

    clock.Timer nextReadyAtTimer = default;

    var waitingForQueue = Ꮡ(new waitForPriorityQueue<T>(new ж<waitFor<T>>[]{}.slice()));
    heap.Init(new waitForPriorityQueueжInterface<T>(waitingForQueue));

    var waitingEntryByData = new map<T, ж<waitFor<T>>>{};

    for (;;) {
        if (q.TypedInterface.ShuttingDown()) {
            return;
        }

        var now = q.clock.Now();

        while (waitingForQueue.Len() > 0) {
            var entry = waitingForQueue.Peek()._<ж<waitFor<T>>>();
            if (entry.readyAt.After(now)) {
                break;
            }

            entry = heap.Pop(new waitForPriorityQueueжInterface<T>(waitingForQueue))._<ж<waitFor<T>>>();
            q.TypedInterface.Add(entry.data);
            delete(waitingEntryByData, entry.data);
        }

        var nextReadyAt = never;
        if (waitingForQueue.Len() > 0) {
            if (nextReadyAtTimer != nil) {
                nextReadyAtTimer.Stop();
            }
            var entry = waitingForQueue.Peek()._<ж<waitFor<T>>>();
            var evalᴛ1 = entry.readyAt.Sub(now);
            nextReadyAtTimer = q.clock.NewTimer(evalᴛ1);
            nextReadyAt = nextReadyAtTimer.C();
        }

        var selᴛ3 = q.stopCh;
        var selᴛ4 = q.heartbeat.C();
        var nextReadyAtᴛ1 = nextReadyAt;
        var selᴛ6 = q.waitingForAddCh;
        switch (select(ᐸꟷ(selᴛ3, ꓸꓸꓸ), ᐸꟷ(selᴛ4, ꓸꓸꓸ), ᐸꟷ(nextReadyAtᴛ1, ꓸꓸꓸ), ᐸꟷ(selᴛ6, ꓸꓸꓸ))) {
        case 0 when selᴛ3.ꟷᐳ(out _): {
            return;
        }
        case 1 when selᴛ4.ꟷᐳ(out _): {
            break;
        }
        case 2 when nextReadyAtᴛ1.ꟷᐳ(out _): {
            break;
        }
        case 3 when selᴛ6.ꟷᐳ(out var waitEntry): {
            var evalᴛ2 = q.clock.Now();
            if (waitEntry.readyAt.After(evalᴛ2)) {
                insert(waitingForQueue, waitingEntryByData, waitEntry);
            } else {
                q.TypedInterface.Add(waitEntry.data);
            }

            var drained = false;
            while (!drained) {
                var selᴛ7 = q.waitingForAddCh;
                switch (builtin.trySelect(ᐸꟷ(selᴛ7, ꓸꓸꓸ))) {
                case 0 when selᴛ7.ꟷᐳ(out var waitEntryΔ1): {
                    var evalᴛ3 = q.clock.Now();
                    if (waitEntryΔ1.readyAt.After(evalᴛ3)) {
                        insert(waitingForQueue, waitingEntryByData, waitEntryΔ1);
                    } else {
                        q.TypedInterface.Add(waitEntryΔ1.data);
                    }
                    break;
                }
                default: {
                    drained = true;
                    break;
                }}
            }
            break;
        }}
    }
} catch (Exception ᒐe) when (ᒐ.Is(ᒐe)) { ᒐ.Capture(); } finally { ᒐ.Run(); } }

internal static void insert<T>(ж<waitForPriorityQueue<T>> q, map<T, ж<waitFor<T>>> knownEntries, ж<waitFor<T>> Ꮡentry) {
    ref var entry = ref Ꮡentry.DerefOrNull();

    var (existing, exists) = knownEntries[entry.data, ꟷ];
    if (exists) {
        if (existing.readyAt.After(entry.readyAt)) {
            existing.readyAt = entry.readyAt;
            heap.Fix(new waitForPriorityQueueжInterface<T>(q), existing.index);
        }

        return;
    }

    heap.Push(new waitForPriorityQueueжInterface<T>(q), Ꮡentry.OrTypedNil());
    knownEntries[entry.data] = Ꮡentry;
}

} // end workqueue_package
