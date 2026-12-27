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

namespace go.k8s.io.client_go.applyconfigurations.lifecycle;

using v1 = global::go.k8s.io.client_go.applyconfigurations.meta.v1_package;
using ꓸꓸꓸжRequesterApplyConfiguration = variadic<ж<v1alpha1_package.RequesterApplyConfiguration>>;
using ꓸꓸꓸжResponderStatusApplyConfiguration = variadic<ж<v1alpha1_package.ResponderStatusApplyConfiguration>>;
using ꓸꓸꓸжTargetResponderApplyConfiguration = variadic<ж<v1alpha1_package.TargetResponderApplyConfiguration>>;
using ꓸꓸꓸжv1ꓸConditionApplyConfiguration = variadic<ж<global::go.k8s.io.client_go.applyconfigurations.meta.v1_package.ConditionApplyConfiguration>>;

partial class v1alpha1_package {

partial struct EvictionStatusApplyConfiguration {
    public slice<v1.ConditionApplyConfiguration> Conditions; /*`json:"conditions,omitempty"`*/
    public ж<int64> ObservedGeneration; /*`json:"observedGeneration,omitempty"`*/
    public slice<RequesterApplyConfiguration> Requesters; /*`json:"requesters,omitempty"`*/
    public slice<TargetResponderApplyConfiguration> TargetResponders; /*`json:"targetResponders,omitempty"`*/
    public slice<ResponderStatusApplyConfiguration> Responders; /*`json:"responders,omitempty"`*/
}

public static ж<EvictionStatusApplyConfiguration> EvictionStatus() {
    return Ꮡ(new EvictionStatusApplyConfiguration());
}

internal static ж<EvictionStatusApplyConfiguration> WithConditions⁔(/*this*/ ж<EvictionStatusApplyConfiguration> Ꮡb, params ꓸꓸꓸжv1ꓸConditionApplyConfiguration valuesʗp) {
    var values = valuesʗp.sslice();
    ref var b = ref Ꮡb.DerefOrNull();

    foreach (var i in range(len(values))) {
        if (values[i] == nil) {
            throw panic("nil value passed to WithConditions");
        }
        b.Conditions = append(b.Conditions, values[i].Value);
    }
    return Ꮡb;
}

internal static ж<EvictionStatusApplyConfiguration> WithObservedGeneration⁔(/*this*/ ж<EvictionStatusApplyConfiguration> Ꮡb, int64 valueʗp) {
    ref var b = ref Ꮡb.DerefOrNull();
    ref var value = ref heap(valueʗp, out var Ꮡvalue);

    b.ObservedGeneration = Ꮡvalue;
    return Ꮡb;
}

internal static ж<EvictionStatusApplyConfiguration> WithRequesters⁔(/*this*/ ж<EvictionStatusApplyConfiguration> Ꮡb, params ꓸꓸꓸжRequesterApplyConfiguration valuesʗp) {
    var values = valuesʗp.sslice();
    ref var b = ref Ꮡb.DerefOrNull();

    foreach (var i in range(len(values))) {
        if (values[i] == nil) {
            throw panic("nil value passed to WithRequesters");
        }
        b.Requesters = append(b.Requesters, values[i].Value);
    }
    return Ꮡb;
}

internal static ж<EvictionStatusApplyConfiguration> WithTargetResponders⁔(/*this*/ ж<EvictionStatusApplyConfiguration> Ꮡb, params ꓸꓸꓸжTargetResponderApplyConfiguration valuesʗp) {
    var values = valuesʗp.sslice();
    ref var b = ref Ꮡb.DerefOrNull();

    foreach (var i in range(len(values))) {
        if (values[i] == nil) {
            throw panic("nil value passed to WithTargetResponders");
        }
        b.TargetResponders = append(b.TargetResponders, values[i].Value);
    }
    return Ꮡb;
}

internal static ж<EvictionStatusApplyConfiguration> WithResponders⁔(/*this*/ ж<EvictionStatusApplyConfiguration> Ꮡb, params ꓸꓸꓸжResponderStatusApplyConfiguration valuesʗp) {
    var values = valuesʗp.sslice();
    ref var b = ref Ꮡb.DerefOrNull();

    foreach (var i in range(len(values))) {
        if (values[i] == nil) {
            throw panic("nil value passed to WithResponders");
        }
        b.Responders = append(b.Responders, values[i].Value);
    }
    return Ꮡb;
}

} // end v1alpha1_package
