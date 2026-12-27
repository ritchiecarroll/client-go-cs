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

namespace go.k8s.io.client_go.applyconfigurations.node;

using corev1 = global::go.k8s.io.client_go.applyconfigurations.core.v1_package;
using v1 = global::go.k8s.io.client_go.applyconfigurations.core.v1_package;
using ꓸꓸꓸжv1ꓸTolerationApplyConfiguration = variadic<ж<global::go.k8s.io.client_go.applyconfigurations.core.v1_package.TolerationApplyConfiguration>>;

partial class v1_package {

partial struct SchedulingApplyConfiguration {
    public map<@string, @string> NodeSelector; /*`json:"nodeSelector,omitempty"`*/
    public slice<corev1.TolerationApplyConfiguration> Tolerations; /*`json:"tolerations,omitempty"`*/
}

public static ж<SchedulingApplyConfiguration> Scheduling() {
    return Ꮡ(new SchedulingApplyConfiguration());
}

internal static ж<SchedulingApplyConfiguration> WithNodeSelector⁔(/*this*/ ж<SchedulingApplyConfiguration> Ꮡb, map<@string, @string> entries) {
    ref var b = ref Ꮡb.DerefOrNull();

    if (b.NodeSelector == nil && len(entries) > 0) {
        b.NodeSelector = new map<@string, @string>(len(entries));
    }
    foreach (var (k, v) in entries) {
        b.NodeSelector[k] = v;
    }
    return Ꮡb;
}

internal static ж<SchedulingApplyConfiguration> WithTolerations⁔(/*this*/ ж<SchedulingApplyConfiguration> Ꮡb, params ꓸꓸꓸжv1ꓸTolerationApplyConfiguration valuesʗp) {
    var values = valuesʗp.sslice();
    ref var b = ref Ꮡb.DerefOrNull();

    foreach (var i in range(len(values))) {
        if (values[i] == nil) {
            throw panic("nil value passed to WithTolerations");
        }
        b.Tolerations = append(b.Tolerations, values[i].Value);
    }
    return Ꮡb;
}

} // end v1_package
