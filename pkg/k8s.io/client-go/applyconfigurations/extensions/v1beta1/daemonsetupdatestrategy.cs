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

namespace go.k8s.io.client_go.applyconfigurations.extensions;

using extensionsv1beta1 = global::go.k8s.io.api.extensions.v1beta1_package;
using v1beta1 = global::go.k8s.io.api.extensions.v1beta1_package;

partial class v1beta1_package {

partial struct DaemonSetUpdateStrategyApplyConfiguration {
    public ж<extensionsv1beta1.DaemonSetUpdateStrategyType> Type; /*`json:"type,omitempty"`*/
    public ж<RollingUpdateDaemonSetApplyConfiguration> RollingUpdate; /*`json:"rollingUpdate,omitempty"`*/
}

public static ж<DaemonSetUpdateStrategyApplyConfiguration> DaemonSetUpdateStrategy() {
    return Ꮡ(new DaemonSetUpdateStrategyApplyConfiguration());
}

internal static ж<DaemonSetUpdateStrategyApplyConfiguration> WithType⁔(/*this*/ ж<DaemonSetUpdateStrategyApplyConfiguration> Ꮡb, extensionsv1beta1.DaemonSetUpdateStrategyType valueʗp) {
    ref var b = ref Ꮡb.DerefOrNull();
    ref var value = ref heap(valueʗp, out var Ꮡvalue);

    b.Type = Ꮡvalue;
    return Ꮡb;
}

internal static ж<DaemonSetUpdateStrategyApplyConfiguration> WithRollingUpdate⁔(/*this*/ ж<DaemonSetUpdateStrategyApplyConfiguration> Ꮡb, ж<RollingUpdateDaemonSetApplyConfiguration> value) {
    ref var b = ref Ꮡb.DerefOrNull();

    b.RollingUpdate = value;
    return Ꮡb;
}

} // end v1beta1_package
