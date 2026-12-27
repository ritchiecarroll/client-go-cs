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

using ꓸꓸꓸstring = variadic<@string>;

partial class v1beta2_package {

partial struct DeviceCounterConsumptionApplyConfiguration {
    public ж<@string> CounterSet; /*`json:"counterSet,omitempty"`*/
    public map<@string, CounterApplyConfiguration> Counters; /*`json:"counters,omitempty"`*/
    public slice<@string> CompatibilityGroups; /*`json:"compatibilityGroups,omitempty"`*/
}

public static ж<DeviceCounterConsumptionApplyConfiguration> DeviceCounterConsumption() {
    return Ꮡ(new DeviceCounterConsumptionApplyConfiguration());
}

internal static ж<DeviceCounterConsumptionApplyConfiguration> WithCounterSet⁔(/*this*/ ж<DeviceCounterConsumptionApplyConfiguration> Ꮡb, @string valueʗp) {
    ref var b = ref Ꮡb.DerefOrNull();
    ref var value = ref heap(valueʗp, out var Ꮡvalue);

    b.CounterSet = Ꮡvalue;
    return Ꮡb;
}

internal static ж<DeviceCounterConsumptionApplyConfiguration> WithCounters⁔(/*this*/ ж<DeviceCounterConsumptionApplyConfiguration> Ꮡb, map<@string, CounterApplyConfiguration> entries) {
    ref var b = ref Ꮡb.DerefOrNull();

    if (b.Counters == nil && len(entries) > 0) {
        b.Counters = new map<@string, CounterApplyConfiguration>(len(entries));
    }
    foreach (var (k, v) in entries) {
        b.Counters[k] = v;
    }
    return Ꮡb;
}

internal static ж<DeviceCounterConsumptionApplyConfiguration> WithCompatibilityGroups⁔(/*this*/ ж<DeviceCounterConsumptionApplyConfiguration> Ꮡb, params ꓸꓸꓸstring valuesʗp) {
    var values = valuesʗp.sslice();
    ref var b = ref Ꮡb.DerefOrNull();

    foreach (var i in range(len(values))) {
        b.CompatibilityGroups = append(b.CompatibilityGroups, values[i]);
    }
    return Ꮡb;
}

} // end v1beta2_package
