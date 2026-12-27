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

namespace go.k8s.io.client_go.tools;

using sync = sync_package;

partial class cache_package {

partial interface GaugeMetric {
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
internal static void Observe⁔(/*this*/ noopMetric _Δp0, float64 _Δp1) { }
internal static void Set⁔(/*this*/ noopMetric _Δp0, float64 _Δp1) { }

partial interface MetricsProvider {
    CounterMetric NewListsMetric(@string name);
    SummaryMetric NewListDurationMetric(@string name);
    SummaryMetric NewItemsInListMetric(@string name);
    CounterMetric NewWatchesMetric(@string name);
    CounterMetric NewShortWatchesMetric(@string name);
    SummaryMetric NewWatchDurationMetric(@string name);
    SummaryMetric NewItemsInWatchMetric(@string name);
    GaugeMetric NewLastResourceVersionMetric(@string name);
}

partial struct noopMetricsProvider {
}

internal static CounterMetric NewListsMetric⁔(/*this*/ noopMetricsProvider _, @string name) { return new noopMetric(); }
internal static SummaryMetric NewListDurationMetric⁔(/*this*/ noopMetricsProvider _, @string name) { return new noopMetric(); }
internal static SummaryMetric NewItemsInListMetric⁔(/*this*/ noopMetricsProvider _, @string name) { return new noopMetric(); }
internal static CounterMetric NewWatchesMetric⁔(/*this*/ noopMetricsProvider _, @string name) { return new noopMetric(); }
internal static CounterMetric NewShortWatchesMetric⁔(/*this*/ noopMetricsProvider _, @string name) { return new noopMetric(); }
internal static SummaryMetric NewWatchDurationMetric⁔(/*this*/ noopMetricsProvider _, @string name) { return new noopMetric(); }
internal static SummaryMetric NewItemsInWatchMetric⁔(/*this*/ noopMetricsProvider _, @string name) { return new noopMetric(); }
internal static GaugeMetric NewLastResourceVersionMetric⁔(/*this*/ noopMetricsProvider _, @string name) {
    return new noopMetric();
}


partial struct metricsFactoryᴛ1 /*dyn*/ {
    internal MetricsProvider metricsProvider;
    internal sync.Once setProviders;
}
internal static readonly ж<metricsFactoryᴛ1> ᏑmetricsFactory = new StaticBox<metricsFactoryᴛ1>(new metricsFactoryᴛ1(
    metricsProvider: new noopMetricsProvider()
));
internal static ref metricsFactoryᴛ1 metricsFactory => ref ((StaticBox<metricsFactoryᴛ1>)ᏑmetricsFactory).ValueSlot;

public static void SetReflectorMetricsProvider(MetricsProvider metricsProvider) {
    ᏑmetricsFactory.of(metricsFactoryᴛ1.ᏑsetProviders).Do([GoFunc("SetReflectorMetricsProvider.func1")] () => {
        metricsFactory.metricsProvider = metricsProvider;
    });
}

} // end cache_package
