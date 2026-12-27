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

namespace go.k8s.io.client_go.applyconfigurations.core;

using corev1 = global::go.k8s.io.api.core.v1_package;
using v1 = global::go.k8s.io.api.core.v1_package;
using ꓸꓸꓸжNamespaceConditionApplyConfiguration = variadic<ж<v1_package.NamespaceConditionApplyConfiguration>>;

partial class v1_package {

partial struct NamespaceStatusApplyConfiguration {
    public ж<corev1.NamespacePhase> Phase; /*`json:"phase,omitempty"`*/
    public slice<NamespaceConditionApplyConfiguration> Conditions; /*`json:"conditions,omitempty"`*/
}

public static ж<NamespaceStatusApplyConfiguration> NamespaceStatus() {
    return Ꮡ(new NamespaceStatusApplyConfiguration());
}

internal static ж<NamespaceStatusApplyConfiguration> WithPhase⁔(/*this*/ ж<NamespaceStatusApplyConfiguration> Ꮡb, corev1.NamespacePhase valueʗp) {
    ref var b = ref Ꮡb.DerefOrNull();
    ref var value = ref heap(valueʗp, out var Ꮡvalue);

    b.Phase = Ꮡvalue;
    return Ꮡb;
}

internal static ж<NamespaceStatusApplyConfiguration> WithConditions⁔(/*this*/ ж<NamespaceStatusApplyConfiguration> Ꮡb, params ꓸꓸꓸжNamespaceConditionApplyConfiguration valuesʗp) {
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

} // end v1_package
