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

partial class v1_package {

partial struct LifecycleApplyConfiguration {
    public ж<LifecycleHandlerApplyConfiguration> PostStart; /*`json:"postStart,omitempty"`*/
    public ж<LifecycleHandlerApplyConfiguration> PreStop; /*`json:"preStop,omitempty"`*/
    public ж<corev1.Signal> StopSignal; /*`json:"stopSignal,omitempty"`*/
}

public static ж<LifecycleApplyConfiguration> Lifecycle() {
    return Ꮡ(new LifecycleApplyConfiguration());
}

internal static ж<LifecycleApplyConfiguration> WithPostStart⁔(/*this*/ ж<LifecycleApplyConfiguration> Ꮡb, ж<LifecycleHandlerApplyConfiguration> value) {
    ref var b = ref Ꮡb.DerefOrNull();

    b.PostStart = value;
    return Ꮡb;
}

internal static ж<LifecycleApplyConfiguration> WithPreStop⁔(/*this*/ ж<LifecycleApplyConfiguration> Ꮡb, ж<LifecycleHandlerApplyConfiguration> value) {
    ref var b = ref Ꮡb.DerefOrNull();

    b.PreStop = value;
    return Ꮡb;
}

internal static ж<LifecycleApplyConfiguration> WithStopSignal⁔(/*this*/ ж<LifecycleApplyConfiguration> Ꮡb, corev1.Signal valueʗp) {
    ref var b = ref Ꮡb.DerefOrNull();
    ref var value = ref heap(valueʗp, out var Ꮡvalue);

    b.StopSignal = Ꮡvalue;
    return Ꮡb;
}

} // end v1_package
