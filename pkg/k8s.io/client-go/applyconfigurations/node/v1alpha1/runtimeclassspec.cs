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

partial class v1alpha1_package {

partial struct RuntimeClassSpecApplyConfiguration {
    public ж<@string> RuntimeHandler; /*`json:"runtimeHandler,omitempty"`*/
    public ж<OverheadApplyConfiguration> Overhead; /*`json:"overhead,omitempty"`*/
    public ж<SchedulingApplyConfiguration> Scheduling; /*`json:"scheduling,omitempty"`*/
}

public static ж<RuntimeClassSpecApplyConfiguration> RuntimeClassSpec() {
    return Ꮡ(new RuntimeClassSpecApplyConfiguration());
}

internal static ж<RuntimeClassSpecApplyConfiguration> WithRuntimeHandler⁔(/*this*/ ж<RuntimeClassSpecApplyConfiguration> Ꮡb, @string valueʗp) {
    ref var b = ref Ꮡb.DerefOrNull();
    ref var value = ref heap(valueʗp, out var Ꮡvalue);

    b.RuntimeHandler = Ꮡvalue;
    return Ꮡb;
}

internal static ж<RuntimeClassSpecApplyConfiguration> WithOverhead⁔(/*this*/ ж<RuntimeClassSpecApplyConfiguration> Ꮡb, ж<OverheadApplyConfiguration> value) {
    ref var b = ref Ꮡb.DerefOrNull();

    b.Overhead = value;
    return Ꮡb;
}

internal static ж<RuntimeClassSpecApplyConfiguration> WithScheduling⁔(/*this*/ ж<RuntimeClassSpecApplyConfiguration> Ꮡb, ж<SchedulingApplyConfiguration> value) {
    ref var b = ref Ꮡb.DerefOrNull();

    b.Scheduling = value;
    return Ꮡb;
}

} // end v1alpha1_package
