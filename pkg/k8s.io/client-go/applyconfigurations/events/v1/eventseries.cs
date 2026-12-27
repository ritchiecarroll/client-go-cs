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

namespace go.k8s.io.client_go.applyconfigurations.events;

using metav1 = global::go.k8s.io.apimachinery.pkg.apis.meta.v1_package;
using v1 = global::go.k8s.io.apimachinery.pkg.apis.meta.v1_package;

partial class v1_package {

partial struct EventSeriesApplyConfiguration {
    public ж<int32> Count; /*`json:"count,omitempty"`*/
    public ж<metav1.MicroTime> LastObservedTime; /*`json:"lastObservedTime,omitempty"`*/
}

public static ж<EventSeriesApplyConfiguration> EventSeries() {
    return Ꮡ(new EventSeriesApplyConfiguration());
}

internal static ж<EventSeriesApplyConfiguration> WithCount⁔(/*this*/ ж<EventSeriesApplyConfiguration> Ꮡb, int32 valueʗp) {
    ref var b = ref Ꮡb.DerefOrNull();
    ref var value = ref heap(valueʗp, out var Ꮡvalue);

    b.Count = Ꮡvalue;
    return Ꮡb;
}

internal static ж<EventSeriesApplyConfiguration> WithLastObservedTime⁔(/*this*/ ж<EventSeriesApplyConfiguration> Ꮡb, metav1.MicroTime valueʗp) {
    ref var b = ref Ꮡb.DerefOrNull();
    ref var value = ref heap(valueʗp, out var Ꮡvalue);

    b.LastObservedTime = Ꮡvalue;
    return Ꮡb;
}

} // end v1_package
