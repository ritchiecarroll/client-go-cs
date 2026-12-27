/*
Copyright The Kubernetes Authors.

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

internal static InformerMetricsProvider globalInformerMetricsProvider = new noopInformerMetricsProvider();
internal static readonly ж<sync.Once> ᏑsetInformerMetricsProviderOnce = new StaticBox<sync.Once>(default(sync.Once));
internal static ref sync.Once setInformerMetricsProviderOnce => ref ((StaticBox<sync.Once>)ᏑsetInformerMetricsProviderOnce).ValueSlot;

partial struct noopInformerMetricsProvider {
}

partial interface InformerMetricsProvider {
    GaugeMetric NewQueuedItemMetric(InformerNameAndResource id);
    HistogramMetric NewProcessingLatencyMetric(InformerNameAndResource id);
    GaugeMetric NewStoreResourceVersionMetric(InformerNameAndResource id);
}

partial struct fifoMetrics {
    internal GaugeMetric numberOfQueuedItem;
    internal HistogramMetric processingLatency;
}

partial struct storeMetrics {
    internal GaugeMetric storeResourceVersion;
}

public static void SetInformerMetricsProvider(InformerMetricsProvider metricsProvider) {
    ᏑsetInformerMetricsProviderOnce.Do([GoFunc("SetInformerMetricsProvider.func1")] () => {
        globalInformerMetricsProvider = metricsProvider;
    });
}

internal static partial ж<fifoMetrics> newFIFOMetrics(InformerNameAndResource id, InformerMetricsProvider metricsProvider) {
    if (metricsProvider == nil) {
        metricsProvider = globalInformerMetricsProvider;
    }
    var metrics = Ꮡ(new fifoMetrics(
        numberOfQueuedItem: new noopMetric(),
        processingLatency: new noopMetric()
    ));

    if (id.Reserved()) {
        metrics.numberOfQueuedItem = metricsProvider.NewQueuedItemMetric(id);
        metrics.processingLatency = metricsProvider.NewProcessingLatencyMetric(id);
    }

    return metrics;
}

internal static partial ж<storeMetrics> newStoreMetrics(InformerNameAndResource id, InformerMetricsProvider metricsProvider) {
    if (metricsProvider == nil) {
        metricsProvider = globalInformerMetricsProvider;
    }
    var metrics = Ꮡ(new storeMetrics(
        storeResourceVersion: new noopMetric()
    ));

    if (id.Reserved()) {
        metrics.storeResourceVersion = metricsProvider.NewStoreResourceVersionMetric(id);
    }

    return metrics;
}

internal static GaugeMetric NewQueuedItemMetric⁔(/*this*/ noopInformerMetricsProvider _Δp0, InformerNameAndResource _Δp1) {
    return new noopMetric();
}

internal static HistogramMetric NewProcessingLatencyMetric⁔(/*this*/ noopInformerMetricsProvider _Δp0, InformerNameAndResource _Δp1) {
    return new noopMetric();
}

internal static GaugeMetric NewStoreResourceVersionMetric⁔(/*this*/ noopInformerMetricsProvider _Δp0, InformerNameAndResource _Δp1) {
    return new noopMetric();
}

} // end cache_package
