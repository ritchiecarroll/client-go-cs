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

namespace go.k8s.io.client_go.applyconfigurations.apps;

using intstr = global::go.k8s.io.apimachinery.pkg.util.intstr_package;

partial class v1beta1_package {

partial struct RollingUpdateStatefulSetStrategyApplyConfiguration {
    public ж<int32> Partition; /*`json:"partition,omitempty"`*/
    public ж<intstr.IntOrString> MaxUnavailable; /*`json:"maxUnavailable,omitempty"`*/
}

public static ж<RollingUpdateStatefulSetStrategyApplyConfiguration> RollingUpdateStatefulSetStrategy() {
    return Ꮡ(new RollingUpdateStatefulSetStrategyApplyConfiguration());
}

internal static ж<RollingUpdateStatefulSetStrategyApplyConfiguration> WithPartition⁔(/*this*/ ж<RollingUpdateStatefulSetStrategyApplyConfiguration> Ꮡb, int32 valueʗp) {
    ref var b = ref Ꮡb.DerefOrNull();
    ref var value = ref heap(valueʗp, out var Ꮡvalue);

    b.Partition = Ꮡvalue;
    return Ꮡb;
}

internal static ж<RollingUpdateStatefulSetStrategyApplyConfiguration> WithMaxUnavailable⁔(/*this*/ ж<RollingUpdateStatefulSetStrategyApplyConfiguration> Ꮡb, intstr.IntOrString valueʗp) {
    ref var b = ref Ꮡb.DerefOrNull();
    ref var value = ref heap(valueʗp, out var Ꮡvalue);

    b.MaxUnavailable = Ꮡvalue;
    return Ꮡb;
}

} // end v1beta1_package
