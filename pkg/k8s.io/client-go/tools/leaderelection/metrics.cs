/*
Copyright 2018 The Kubernetes Authors.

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

partial class leaderelection_package {

partial interface leaderMetricsAdapter {
    void leaderOn(@string name);
    void leaderOff(@string name);
    void slowpathExercised(@string name);
}

partial interface LeaderMetric {
    void On(@string name);
    void Off(@string name);
    void SlowpathExercised(@string name);
}

partial struct noopMetric {
}

internal static void On⁔(/*this*/ noopMetric _, @string name) { }
internal static void Off⁔(/*this*/ noopMetric _, @string name) { }
internal static void SlowpathExercised⁔(/*this*/ noopMetric _, @string name) { }

partial struct defaultLeaderMetrics {
    internal LeaderMetric leader;
}

internal static partial void leaderOn⁔(/*this*/ ж<defaultLeaderMetrics> Ꮡm, @string name) {
    ref var m = ref Ꮡm.DerefOrNull();

    if (Ꮡm == nil) {
        return;
    }
    m.leader.On(name);
}

internal static partial void leaderOff⁔(/*this*/ ж<defaultLeaderMetrics> Ꮡm, @string name) {
    ref var m = ref Ꮡm.DerefOrNull();

    if (Ꮡm == nil) {
        return;
    }
    m.leader.Off(name);
}

internal static partial void slowpathExercised⁔(/*this*/ ж<defaultLeaderMetrics> Ꮡm, @string name) {
    ref var m = ref Ꮡm.DerefOrNull();

    if (Ꮡm == nil) {
        return;
    }
    m.leader.SlowpathExercised(name);
}

partial struct noMetrics {
}

internal static void leaderOn⁔(/*this*/ noMetrics _, @string name) { }
internal static void leaderOff⁔(/*this*/ noMetrics _, @string name) { }
internal static void slowpathExercised⁔(/*this*/ noMetrics _, @string name) { }

partial interface MetricsProvider {
    LeaderMetric NewLeaderMetric();
}

partial struct noopMetricsProvider {
}

internal static LeaderMetric NewLeaderMetric⁔(/*this*/ noopMetricsProvider _) {
    return new noopMetric();
}

internal static readonly ж<leaderMetricsFactory> ᏑglobalMetricsFactory = new StaticBox<leaderMetricsFactory>(new leaderMetricsFactory(
    metricsProvider: new noopMetricsProvider()
));
internal static ref leaderMetricsFactory globalMetricsFactory => ref ((StaticBox<leaderMetricsFactory>)ᏑglobalMetricsFactory).ValueSlot;

partial struct leaderMetricsFactory {
    internal MetricsProvider metricsProvider;
    internal sync.Once onlyOnce;
}

internal static void setProvider⁔(/*this*/ ж<leaderMetricsFactory> Ꮡf, MetricsProvider mp) {
    Ꮡf.ᏑonlyOnce.Do([GoFunc("(*leaderMetricsFactory).setProvider.func1")] () => {
        Ꮡf.Value.metricsProvider = mp;
    });
}

internal static partial leaderMetricsAdapter newLeaderMetrics⁔(/*this*/ ref leaderMetricsFactory f) {
    var mp = f.metricsProvider;
    if (AreEqual(mp, (new noopMetricsProvider()))) {
        return new noMetrics();
    }
    return new defaultLeaderMetricsжleaderMetricsAdapter(Ꮡ(new defaultLeaderMetrics(
        leader: mp.NewLeaderMetric()
    )));
}

public static void SetProvider(MetricsProvider metricsProvider) {
    ᏑglobalMetricsFactory.setProvider(metricsProvider);
}

} // end leaderelection_package
