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

namespace go.k8s.io.client_go.applyconfigurations.resource;

partial class v1beta2_package {

partial struct CounterSetApplyConfiguration {
    public ж<@string> Name; /*`json:"name,omitempty"`*/
    public map<@string, CounterApplyConfiguration> Counters; /*`json:"counters,omitempty"`*/
}

public static ж<CounterSetApplyConfiguration> CounterSet() {
    return Ꮡ(new CounterSetApplyConfiguration());
}

internal static ж<CounterSetApplyConfiguration> WithName⁔(/*this*/ ж<CounterSetApplyConfiguration> Ꮡb, @string valueʗp) {
    ref var b = ref Ꮡb.DerefOrNull();
    ref var value = ref heap(valueʗp, out var Ꮡvalue);

    b.Name = Ꮡvalue;
    return Ꮡb;
}

internal static ж<CounterSetApplyConfiguration> WithCounters⁔(/*this*/ ж<CounterSetApplyConfiguration> Ꮡb, map<@string, CounterApplyConfiguration> entries) {
    ref var b = ref Ꮡb.DerefOrNull();

    if (b.Counters == nil && len(entries) > 0) {
        b.Counters = new map<@string, CounterApplyConfiguration>(len(entries));
    }
    foreach (var (k, v) in entries) {
        b.Counters[k] = v;
    }
    return Ꮡb;
}

} // end v1beta2_package
