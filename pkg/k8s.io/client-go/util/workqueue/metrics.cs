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

namespace go.k8s.io.client_go.util;

using sync = sync_package;
using time = time_package;
using clock = go.k8s.io.utils.clock_package;
using go.k8s.io.utils;

partial class workqueue_package {

partial interface queueMetrics<T> {
    void add(T item);
    void get(T item);
    void done(T item);
    void updateUnfinishedWork();
}

partial interface GaugeMetric {
    void Inc();
    void Dec();
}

partial interface SettableGaugeMetric {
    void Set(float64 _);
}

partial interface CounterMetric {
    void Inc();
}

partial interface SummaryMetric {
    void Observe(float64 _);
}

partial interface HistogramMetric {
    void Observe(float64 _);
}

partial struct noopMetric {
}

internal static void Inc⁔(/*this*/ noopMetric _) { }
internal static void Dec⁔(/*this*/ noopMetric _) { }
internal static void Set⁔(/*this*/ noopMetric _Δp0, float64 _Δp1) { }
internal static void Observe⁔(/*this*/ noopMetric _Δp0, float64 _Δp1) { }

partial struct defaultQueueMetrics<T> {
    internal clock.Clock clock;
    internal GaugeMetric depth;
    internal CounterMetric adds;
    internal HistogramMetric latency;
    internal HistogramMetric workDuration;
    internal map<T, time.Time> addTimes;
    internal map<T, time.Time> processingStartTimes;
    internal SettableGaugeMetric unfinishedWorkSeconds;
    internal SettableGaugeMetric longestRunningProcessor;
}

internal static partial void add⁔<T>(/*this*/ ж<defaultQueueMetrics<T>> Ꮡm, T item) {
    item = item.ΔCopy();
    ref var m = ref Ꮡm.DerefOrNull();

    if (Ꮡm == nil) {
        return;
    }

    m.adds.Inc();
    m.depth.Inc();
    var (_, exists) = m.addTimes[item, ꟷ]; if (!exists) {
        var evalᴛ1 = m.clock.Now();
        m.addTimes[item] = evalᴛ1;
    }
}

internal static partial void get⁔<T>(/*this*/ ж<defaultQueueMetrics<T>> Ꮡm, T item) {
    item = item.ΔCopy();
    ref var m = ref Ꮡm.DerefOrNull();

    if (Ꮡm == nil) {
        return;
    }

    m.depth.Dec();
    var evalᴛ1 = m.clock.Now();
    m.processingStartTimes[item] = evalᴛ1;
    var (startTime, exists) = m.addTimes[item, ꟷ]; if (exists) {
        var evalᴛ2 = m.sinceInSeconds(startTime);
        m.latency.Observe(evalᴛ2);
        delete(m.addTimes, item);
    }
}

internal static partial void done⁔<T>(/*this*/ ж<defaultQueueMetrics<T>> Ꮡm, T item) {
    item = item.ΔCopy();
    ref var m = ref Ꮡm.DerefOrNull();

    if (Ꮡm == nil) {
        return;
    }

    var (startTime, exists) = m.processingStartTimes[item, ꟷ]; if (exists) {
        var evalᴛ1 = m.sinceInSeconds(startTime);
        m.workDuration.Observe(evalᴛ1);
        delete(m.processingStartTimes, item);
    }
}

internal static void updateUnfinishedWork⁔<T>(/*this*/ ref defaultQueueMetrics<T> m) {
    float64 total = default;
    float64 oldest = default;
    foreach (var (_, t) in m.processingStartTimes) {
        var age = m.sinceInSeconds(t);
        total += age;
        if (age > oldest) {
            oldest = age;
        }
    }
    m.unfinishedWorkSeconds.Set(total);
    m.longestRunningProcessor.Set(oldest);
}

partial struct noMetrics<T> {
}

internal static void add⁔<T>(/*this*/ noMetrics<T> _, T item) { }
internal static void get⁔<T>(/*this*/ noMetrics<T> _, T item) { }
internal static void done⁔<T>(/*this*/ noMetrics<T> _, T item) { }
internal static void updateUnfinishedWork⁔<T>(/*this*/ noMetrics<T> _) { }

internal static partial float64 sinceInSeconds⁔<T>(/*this*/ ref defaultQueueMetrics<T> m, time.Time start) {
    return m.clock.Since(start).Seconds();
}

partial interface retryMetrics {
    void retry();
}

partial struct defaultRetryMetrics {
    internal CounterMetric retries;
}

internal static partial void retry⁔(/*this*/ ж<defaultRetryMetrics> Ꮡm) {
    ref var m = ref Ꮡm.DerefOrNull();

    if (Ꮡm == nil) {
        return;
    }

    m.retries.Inc();
}

partial interface MetricsProvider {
    GaugeMetric NewDepthMetric(@string name);
    CounterMetric NewAddsMetric(@string name);
    HistogramMetric NewLatencyMetric(@string name);
    HistogramMetric NewWorkDurationMetric(@string name);
    SettableGaugeMetric NewUnfinishedWorkSecondsMetric(@string name);
    SettableGaugeMetric NewLongestRunningProcessorSecondsMetric(@string name);
    CounterMetric NewRetriesMetric(@string name);
}

partial struct noopMetricsProvider {
}

internal static GaugeMetric NewDepthMetric⁔(/*this*/ noopMetricsProvider _, @string name) {
    return new noopMetric();
}

internal static CounterMetric NewAddsMetric⁔(/*this*/ noopMetricsProvider _, @string name) {
    return new noopMetric();
}

internal static HistogramMetric NewLatencyMetric⁔(/*this*/ noopMetricsProvider _, @string name) {
    return new noopMetric();
}

internal static HistogramMetric NewWorkDurationMetric⁔(/*this*/ noopMetricsProvider _, @string name) {
    return new noopMetric();
}

internal static SettableGaugeMetric NewUnfinishedWorkSecondsMetric⁔(/*this*/ noopMetricsProvider _, @string name) {
    return new noopMetric();
}

internal static SettableGaugeMetric NewLongestRunningProcessorSecondsMetric⁔(/*this*/ noopMetricsProvider _, @string name) {
    return new noopMetric();
}

internal static CounterMetric NewRetriesMetric⁔(/*this*/ noopMetricsProvider _, @string name) {
    return new noopMetric();
}

internal static MetricsProvider globalMetricsProvider = new noopMetricsProvider();

internal static readonly ж<sync.Once> ᏑsetGlobalMetricsProviderOnce = new StaticBox<sync.Once>(default(sync.Once));
internal static ref sync.Once setGlobalMetricsProviderOnce => ref ((StaticBox<sync.Once>)ᏑsetGlobalMetricsProviderOnce).ValueSlot;

internal static partial queueMetrics<T> newQueueMetrics<T>(MetricsProvider mp, @string name, clock.Clock clockΔ1) {
    if (len(name) == 0 || AreEqual(mp, (new noopMetricsProvider()))) {
        return new noMetrics<T>();
    }
    return new defaultQueueMetricsжqueueMetrics<T>(Ꮡ(new defaultQueueMetrics<T>(
        clock: clockΔ1,
        depth: mp.NewDepthMetric(name),
        adds: mp.NewAddsMetric(name),
        latency: mp.NewLatencyMetric(name),
        workDuration: mp.NewWorkDurationMetric(name),
        unfinishedWorkSeconds: mp.NewUnfinishedWorkSecondsMetric(name),
        longestRunningProcessor: mp.NewLongestRunningProcessorSecondsMetric(name),
        addTimes: new map<T, time.Time>{},
        processingStartTimes: new map<T, time.Time>{}
    )));
}

internal static partial retryMetrics newRetryMetrics(@string name, MetricsProvider provider) {
    ж<defaultRetryMetrics> ret = default;
    if (len(name) == 0) {
        return new defaultRetryMetricsжretryMetrics(ret);
    }

    if (provider == nil) {
        provider = globalMetricsProvider;
    }

    return new defaultRetryMetricsжretryMetrics(Ꮡ(new defaultRetryMetrics(
        retries: provider.NewRetriesMetric(name)
    )));
}

public static void SetProvider(MetricsProvider metricsProvider) {
    ᏑsetGlobalMetricsProviderOnce.Do([GoFunc("SetProvider.func1")] () => {
        globalMetricsProvider = metricsProvider;
    });
}

} // end workqueue_package
